# -*- coding: utf-8 -*-
"""GR-DEV-01 V14 ArmorFactory R5.1 — procedural PBR texture generator (reworked material separation & lower noise) (numpy only).
Outputs sRGB BaseColor, OpenGL (+Y) tangent Normal, and RGBA Mask:
R=Metallic, G=AO, B=1.0, A=Smoothness (= 1 - Roughness, linear, stored as byte/255).
"""
import os, json, zlib, struct, hashlib
import numpy as np

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "out", "R5_2", "Textures")
os.makedirs(OUT, exist_ok=True)


def write_png(path, arr):
    arr = np.ascontiguousarray(arr)
    if arr.ndim == 2:
        arr = np.repeat(arr[:, :, None], 3, axis=2)
    h, w, c = arr.shape
    ctype = {3: 2, 4: 6}[c]
    raw = bytearray()
    for y in range(h):
        raw.append(0)
        raw.extend(arr[y].tobytes())
    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xffffffff)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, ctype, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(bytes(raw), 6)) + chunk(b"IEND", b"")
    with open(path, "wb") as f:
        f.write(png)


def f32(a):
    return np.asarray(a, dtype=np.float32)


def pnoise(h, w, gy, gx, seed):
    rng = np.random.default_rng(seed)
    grid = rng.random((gy, gx), dtype=np.float32)
    yy = np.arange(h, dtype=np.float32) * (gy / h)
    xx = np.arange(w, dtype=np.float32) * (gx / w)
    y0 = yy.astype(np.int32); x0 = xx.astype(np.int32)
    fy = yy - y0; fx = xx - x0
    fy = fy * fy * (3.0 - 2.0 * fy); fx = fx * fx * (3.0 - 2.0 * fx)
    y0 %= gy; y1 = (y0 + 1) % gy; x0 %= gx; x1 = (x0 + 1) % gx
    a = grid[np.ix_(y0, x0)]; b = grid[np.ix_(y0, x1)]
    c = grid[np.ix_(y1, x0)]; d = grid[np.ix_(y1, x1)]
    return (a * (1 - fx)[None, :] + b * fx[None, :]) * (1 - fy)[:, None] + (c * (1 - fx)[None, :] + d * fx[None, :]) * fy[:, None]


def fbm(h, w, seed, gy, gx, octaves=4, gain=0.55):
    total = np.zeros((h, w), np.float32)
    norm = 0.0
    amp = 1.0
    for i in range(octaves):
        total += amp * pnoise(h, w, min(gy, h // 2), min(gx, w // 2), seed + i * 97)
        norm += amp
        gy *= 2; gx *= 2; amp *= gain
    return total / norm


def smoothstep(e0, e1, x):
    t = np.clip((x - e0) / (e1 - e0), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


def normal_from_height(H, strength=6.0):
    dx = (np.roll(H, -1, 1) - np.roll(H, 1, 1)) * 0.5
    dy = (np.roll(H, -1, 0) - np.roll(H, 1, 0)) * 0.5
    nx = -dx * strength
    ny = dy * strength          # image row increases downward; v=1-row => +dH/dr for OpenGL +Y
    inv = 1.0 / np.sqrt(nx * nx + ny * ny + 1.0)
    out = np.empty((H.shape[0], H.shape[1], 3), np.uint8)
    out[..., 0] = np.clip((nx * inv * 0.5 + 0.5) * 255.0 + 0.5, 0, 255).astype(np.uint8)
    out[..., 1] = np.clip((ny * inv * 0.5 + 0.5) * 255.0 + 0.5, 0, 255).astype(np.uint8)
    out[..., 2] = np.clip((inv * 0.5 + 0.5) * 255.0 + 0.5, 0, 255).astype(np.uint8)
    return out


def pack_mask(metallic, ao, smoothness):
    h, w = metallic.shape
    out = np.empty((h, w, 4), np.uint8)
    out[..., 0] = np.clip(metallic * 255.0 + 0.5, 0, 255).astype(np.uint8)
    out[..., 1] = np.clip(ao * 255.0 + 0.5, 0, 255).astype(np.uint8)
    out[..., 2] = 255
    out[..., 3] = np.clip(smoothness * 255.0 + 0.5, 0, 255).astype(np.uint8)
    return out


def color_from(triple, lum):
    """triple sRGB 0..255, lum float HxW scalar multiplier (1.0 neutral)."""
    h, w = lum.shape
    out = np.empty((h, w, 3), np.uint8)
    for i in range(3):
        out[..., i] = np.clip(triple[i] * lum + 0.5, 0, 255).astype(np.uint8)
    return out


def uv_grid(h, w):
    v = (np.arange(h, dtype=np.float32) + 0.5) / h
    u = (np.arange(w, dtype=np.float32) + 0.5) / w
    return np.broadcast_to(u[None, :], (h, w)), np.broadcast_to(v[:, None], (h, w))


def frac_dist(x):
    return np.abs(x - np.floor(x) - 0.5)


MANIFEST = {}


def record(name, path, arr, channel_info=None):
    h, w = arr.shape[:2]
    with open(path, "rb") as f:
        data = f.read()
    rec = {"file": os.path.basename(path), "width": int(w), "height": int(h), "bytes": len(data),
           "sha256": hashlib.sha256(data).hexdigest().upper()}
    if channel_info:
        rec.update(channel_info)
    MANIFEST.setdefault(name, []).append(rec)


def save(name, suffix, arr, channel_info=None):
    path = os.path.join(OUT, f"{name}_{suffix}.png")
    write_png(path, arr)
    record(name, path, arr, channel_info)
    print("saved", os.path.basename(path), arr.shape)


# ------------------------------------------------------------------ Body
def gen_body():
    h = w = 2048
    u, v = uv_grid(h, w)
    # R5.2: large calm panel variation + structured edge weathering; high-frequency salt/pepper reduced.
    fine = fbm(h, w, 1101, 24, 24, 2, 0.45)
    mid = fbm(h, w, 1102, 6, 6, 3, 0.50)
    big = fbm(h, w, 1103, 3, 3, 3, 0.50)
    pu = np.floor((u * 4.0) % 4.0).astype(np.int32); pv = np.floor((v * 2.0) % 2.0).astype(np.int32)
    panel_tab = np.array([[0.000, 0.020, -0.012, 0.014], [0.011, -0.015, 0.018, -0.008]], dtype=np.float32)
    panel_tone = panel_tab[pv % 2, pu % 4]
    du = frac_dist(u * 4.0) / 4.0
    dv = frac_dist(v * 2.0) / 2.0
    seam_u = np.exp(-(du / 0.0036) ** 2)
    seam_v = np.exp(-(dv / 0.0036) ** 2)
    seam = np.clip(seam_u + seam_v, 0, 1)
    ribs = 0.5 + 0.5 * np.sin(u * 2 * np.pi * 32.0)
    ru = frac_dist(u * 16.0) / 16.0
    rivet = np.exp(-((ru / 0.0024) ** 2 + ((v - (np.round(v * 2) / 2.0)) / 0.0026) ** 2))
    rivet = np.clip(rivet, 0, 1)
    H = 0.55 + (mid - 0.5) * 0.045 + (fine - 0.5) * 0.015 + (ribs - 0.5) * 0.012 - seam * 0.24 + rivet * 0.13
    # structured drainage streaks: sparser, tied to panel lower half; not free random dots
    streak = pnoise(h, w, 3, 64, 1110) * (0.55 + 0.45 * mid)
    streak = smoothstep(0.70, 0.90, streak) * smoothstep(0.38, 0.60, big) * smoothstep(0.15, 0.55, (v * 2.0) % 1.0)
    grime = smoothstep(0.60, 0.88, pnoise(h, w, 6, 6, 1111) * 0.65 + mid * 0.35)
    chip_edge = np.clip(seam * 0.70 + rivet * 0.30, 0, 1) * smoothstep(0.48, 0.82, mid * 0.6 + pnoise(h, w, 24, 24, 1112) * 0.4)
    chip = np.clip(chip_edge * 0.40, 0, 1)
    # rust only at seams, fasteners and drain paths
    rust_field = seam * 0.48 + streak * 0.34 + rivet * 0.20
    rust = smoothstep(0.56, 0.86, rust_field) * np.clip(0.18 + seam * 0.52 + streak * 0.34, 0, 1.0)
    rust = np.clip(rust * 0.46, 0, 1)
    chip = np.clip(chip + rust * 0.24, 0, 1)
    base_lum = (1.0 + panel_tone + (mid - 0.5) * 0.085 + (fine - 0.5) * 0.016 - streak * 0.085 - grime * 0.03) * (0.96 + 0.04 * big)
    # R5.2: desaturated neutral blue-grey / oxide red paint to counter cold-blue shadow cast under sky fill
    for tag, paint in (("Blue", (80, 96, 106)), ("Red", (120, 78, 65))):
        base = color_from(paint, base_lum)
        bare = color_from((130, 131, 130), 0.92 + (fine - 0.5) * 0.08)
        rustc = color_from((96, 64, 46), 0.90 + (mid - 0.5) * 0.12)
        mix_bare = np.clip(chip * 0.50 + rust * 0.18, 0, 1)
        img = base.astype(np.float32)
        for i in range(3):
            img[..., i] = img[..., i] * (1 - mix_bare) + bare[..., i] * mix_bare * (1 - rust) + rustc[..., i] * rust
        img *= (1.0 - 0.12 * seam[..., None])
        save(f"M_BldBody_{tag}", "Base", np.clip(img + 0.5, 0, 255).astype(np.uint8))
    save("M_BldBody", "Normal", normal_from_height(H, 4.2))
    metal = np.clip(0.03 + chip * 0.45, 0, 0.70)
    ao = np.clip(1.0 - 0.24 * seam - 0.06 * grime - 0.06 * rivet, 0, 1)
    smooth = np.clip(0.315 + (mid - 0.5) * 0.035, 0.27, 0.37)
    smooth = smooth * (1 - rust) + 0.20 * rust
    smooth = smooth * (1 - 0.30 * chip) + 0.34 * 0.30 * chip
    save("M_BldBody", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Roof
def gen_roof():
    h = w = 1024
    u, v = uv_grid(h, w)
    fine = fbm(h, w, 2101, 24, 24, 2, 0.50)
    mid = fbm(h, w, 2102, 6, 6, 3, 0.50)
    big = fbm(h, w, 2103, 3, 3, 3, 0.50)
    pu = np.floor((u * 4.0) % 4.0).astype(np.int32); pv = np.floor((v * 2.0) % 2.0).astype(np.int32)
    panel_tab = np.array([[0.000, 0.050, -0.038, 0.028], [-0.030, 0.022, 0.044, -0.012]], dtype=np.float32)
    panel_tone = panel_tab[pv % 2, pu % 4]
    du = frac_dist(u * 4.0) / 4.0
    seam = np.exp(-(du / 0.0055) ** 2)
    panel_dome = 0.5 + 0.5 * np.cos((u * 4.0 - np.floor(u * 4.0) - 0.5) * 2 * np.pi)
    dv = frac_dist(v * 2.0) / 2.0
    lap = np.exp(-(dv / 0.0036) ** 2)
    H = 0.5 + (mid - 0.5) * 0.05 + (fine - 0.5) * 0.02 + seam * 0.55 - lap * 0.10 + panel_dome * 0.05
    streak = pnoise(h, w, 3, 48, 2110) * (0.6 + 0.4 * mid)
    streak = smoothstep(0.72, 0.91, streak) * smoothstep(0.40, 0.62, big)
    rustf = seam * 0.58 + streak * 0.28 + smoothstep(0.78, 0.93, pnoise(h, w, 8, 8, 2111)) * 0.16
    rust = np.clip(smoothstep(0.60, 0.88, rustf) * (0.14 + seam * 0.42 + streak * 0.24), 0, 1) * 0.44
    chip = np.clip(seam * 0.24 + rust * 0.26, 0, 1)
    base_lum = (1.0 + panel_tone + (mid - 0.5) * 0.085 + (fine - 0.5) * 0.02 - streak * 0.09 - lap * 0.08) * (0.94 + 0.06 * big)
    # painted/weathered dark roof sheet: less blue, gloss clearly below galvanized trim
    for tag, paint in (("Blue", (51, 57, 62)), ("Red", (76, 57, 51))):
        base = color_from(paint, base_lum)
        bare = color_from((122, 124, 124), 0.92 + (fine - 0.5) * 0.08)
        rustc = color_from((92, 60, 44), 0.90 + (mid - 0.5) * 0.12)
        mixv = np.clip(chip * 0.48 + rust * 0.16, 0, 1)
        img = base.astype(np.float32)
        for i in range(3):
            img[..., i] = img[..., i] * (1 - mixv) + bare[..., i] * mixv * (1 - rust) + rustc[..., i] * rust
        img *= (1.0 - 0.24 * seam[..., None] - 0.10 * lap[..., None])
        save(f"M_BldRoof_{tag}", "Base", np.clip(img + 0.5, 0, 255).astype(np.uint8))
    save("M_BldRoof", "Normal", normal_from_height(H, 6.0))
    metal = np.clip(0.62 + (mid - 0.5) * 0.05 - rust * 0.26, 0.35, 0.75)
    smooth = np.clip(0.355 + (mid - 0.5) * 0.035, 0.30, 0.42)
    smooth = smooth * (1 - rust) + 0.20 * rust
    ao = np.clip(1.0 - 0.34 * seam - 0.20 * lap - 0.07 * streak, 0, 1)
    save("M_BldRoof", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Concrete
def gen_concrete():
    h = w = 1024
    u, v = uv_grid(h, w)
    fine = fbm(h, w, 3101, 32, 32, 2, 0.50)
    mid = fbm(h, w, 3102, 8, 8, 3, 0.50)
    big = fbm(h, w, 3103, 3, 3, 3, 0.50)
    board = np.exp(-(frac_dist(v * 4.0) / 0.004) ** 2)
    tie_u = frac_dist(u * 4.0 + 0.5) / 4.0
    tie_v = frac_dist(v * 3.0 + 0.5) / 3.0
    tie = np.exp(-((tie_u / 0.008) ** 2 + (tie_v / 0.008) ** 2))
    streak = smoothstep(0.64, 0.86, pnoise(h, w, 3, 64, 3110) * (0.65 + 0.35 * mid))
    cracks = np.clip(smoothstep(0.86, 0.95, pnoise(h, w, 12, 12, 3111)) * smoothstep(0.55, 0.78, mid), 0, 1)
    H = 0.55 + (mid - 0.5) * 0.12 + (fine - 0.5) * 0.04 + (big - 0.5) * 0.08 - board * 0.20 - tie * 0.30 + cracks * 0.08
    base_lum = (1.0 + (mid - 0.5) * 0.13 + (fine - 0.5) * 0.025 - streak * 0.10 - board * 0.13 - cracks * 0.11) * (0.95 + 0.05 * big)
    base = color_from((136, 132, 122), base_lum)
    save("M_BldConcrete", "Base", base)
    # red team tinted variant (warm oxidised cast concrete)
    base_r = color_from((140, 118, 106), base_lum)
    save("M_BldConcrete_Red", "Base", base_r)
    save("M_BldConcrete", "Normal", normal_from_height(H, 5.0))
    metal = np.zeros((h, w), np.float32) + 0.02
    ao = np.clip(1.0 - 0.22 * board - 0.32 * tie - 0.12 * cracks - 0.08 * streak, 0, 1)
    smooth = np.clip(0.10 + (mid - 0.5) * 0.03, 0.06, 0.15)
    save("M_BldConcrete", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Metal
def gen_metal():
    h = w = 1024
    u, v = uv_grid(h, w)
    fine = fbm(h, w, 4101, 32, 32, 2, 0.50)
    mid = fbm(h, w, 4102, 8, 8, 3, 0.50)
    big = fbm(h, w, 4103, 3, 3, 3, 0.50)
    scratches = smoothstep(0.84, 0.94, pnoise(h, w, 6, 96, 4110)) * 0.45
    streaks = smoothstep(0.66, 0.88, pnoise(h, w, 3, 48, 4112) * (0.6 + 0.4 * mid))
    rustf = streaks * 0.65 + smoothstep(0.74, 0.90, pnoise(h, w, 8, 8, 4113)) * 0.30
    rust = np.clip(smoothstep(0.58, 0.84, rustf) * 0.55, 0, 1)
    H = 0.55 + (mid - 0.5) * 0.06 - scratches * 0.10 + (fine - 0.5) * 0.03 + rust * 0.04
    base_lum = (1.0 + (mid - 0.5) * 0.13 + (fine - 0.5) * 0.03 + scratches * 0.08 - streaks * 0.16) * (0.93 + 0.07 * big)
    base = color_from((112, 116, 114), base_lum)
    rustc = color_from((112, 68, 46), 0.90 + (mid - 0.5) * 0.15)
    img = base.astype(np.float32)
    for i in range(3):
        img[..., i] = img[..., i] * (1 - rust) + rustc[..., i] * rust
    save("M_BldMetal", "Base", np.clip(img + 0.5, 0, 255).astype(np.uint8))
    save("M_BldMetal", "Normal", normal_from_height(H, 4.0))
    metal = np.clip(0.76 + (mid - 0.5) * 0.06 - rust * 0.50, 0.15, 0.88)
    smooth = np.clip(0.34 + (mid - 0.5) * 0.04 + scratches * 0.03, 0.27, 0.41) * (1 - rust) + 0.20 * rust
    ao = np.clip(1.0 - 0.10 * streaks - 0.08 * rust, 0, 1)
    save("M_BldMetal", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Galvanized steel (new in R5.2)
def gen_galv():
    h = w = 1024
    u, v = uv_grid(h, w)
    fine = fbm(h, w, 5101, 64, 64, 2, 0.50)
    mid = fbm(h, w, 5102, 8, 8, 3, 0.50)
    big = fbm(h, w, 5103, 3, 3, 2, 0.50)
    # zinc spangle: warped multi-directional crystal facets, readable at RTS mid-distance
    warp = fbm(h, w, 5211, 6, 6, 2, 0.5)
    sp1 = np.sin((u * 26.0 + 0.35 * warp) * 2 * np.pi)
    sp2 = np.sin((v * 22.0 + 0.40 * warp) * 2 * np.pi)
    sp3 = np.sin(((u + v) * 17.0 + 0.30 * mid) * 2 * np.pi)
    spangle = np.clip((sp1 * sp2 + sp3) * 0.25 + 0.5, 0, 1)
    streaks = smoothstep(0.74, 0.93, pnoise(h, w, 3, 48, 5213) * (0.6 + 0.4 * mid))
    H = 0.5 + (spangle - 0.5) * 0.10 + (fine - 0.5) * 0.02 - streaks * 0.03
    base_lum = 1.0 + (spangle - 0.5) * 0.15 + (mid - 0.5) * 0.07 + (fine - 0.5) * 0.025 - streaks * 0.11
    base = color_from((148, 153, 154), base_lum)
    save("M_BldGalv", "Base", np.clip(base + 0.5, 0, 255).astype(np.uint8))
    save("M_BldGalv", "Normal", normal_from_height(H, 2.6))
    metal = np.clip(0.88 + (mid - 0.5) * 0.05 - streaks * 0.08, 0.76, 0.94)
    smooth = np.clip(0.52 + (spangle - 0.5) * 0.12 + (mid - 0.5) * 0.035 - streaks * 0.10, 0.40, 0.64)
    ao = np.clip(1.0 - 0.08 * streaks - 0.04 * (1 - spangle), 0, 1)
    save("M_BldGalv", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Dark
def gen_dark():
    h = w = 1024
    u, v = uv_grid(h, w)
    fine = fbm(h, w, 5101, 80, 80, 3, 0.55)
    mid = fbm(h, w, 5102, 10, 10, 4, 0.55)
    # horizontal rubber/steel gasket ribs
    ribs = 0.5 + 0.5 * np.sin(v * 2 * np.pi * 16.0)
    scratches = smoothstep(0.82, 0.93, pnoise(h, w, 16, 96, 5110))
    H = 0.5 + (mid - 0.5) * 0.14 + ribs * 0.20 + (fine - 0.5) * 0.07 - scratches * 0.10
    base_lum = 0.9 + (mid - 0.5) * 0.22 + (fine - 0.5) * 0.08 + scratches * 0.15
    base = color_from((42, 46, 48), base_lum)
    save("M_BldDark", "Base", base)
    save("M_BldDark", "Normal", normal_from_height(H, 6.0))
    metal = np.clip(0.25 + (mid - 0.5) * 0.10 + scratches * 0.45, 0.05, 0.7)
    smooth = np.clip(0.24 + (mid - 0.5) * 0.06 + ribs * 0.04, 0.15, 0.32)
    ao = np.clip(1.0 - 0.25 * ribs * 0.5 - 0.15 * (1 - fine), 0, 1)
    save("M_BldDark", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Wood
def gen_wood():
    h = w = 1024
    u, v = uv_grid(h, w)
    grain = fbm(h, w, 6101, 24, 96, 4, 0.58)
    grain2 = pnoise(h, w, 48, 8, 6102)
    fine = fbm(h, w, 6103, 96, 96, 3, 0.55)
    # boards run along u, separated in v
    dv = frac_dist(v * 4.0) / 4.0
    seam = np.exp(-(dv / 0.007) ** 2)
    H = 0.55 + (grain - 0.5) * 0.22 + (fine - 0.5) * 0.10 + (grain2 - 0.5) * 0.10 - seam * 0.28
    base_lum = (1.0 + (grain - 0.5) * 0.34 + (grain2 - 0.5) * 0.16 + (fine - 0.5) * 0.08 - seam * 0.28)
    base = color_from((128, 98, 64), base_lum)
    save("M_BldWood", "Base", base)
    save("M_BldWood", "Normal", normal_from_height(H, 6.5))
    metal = np.zeros((h, w), np.float32) + 0.02
    smooth = np.clip(0.125 + (grain - 0.5) * 0.05, 0.06, 0.20)
    ao = np.clip(1.0 - 0.35 * seam - 0.18 * (1 - fine), 0, 1)
    save("M_BldWood", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Glass
def gen_glass():
    h = w = 512
    u, v = uv_grid(h, w)
    fine = fbm(h, w, 7101, 32, 32, 3, 0.55)
    mid = fbm(h, w, 7102, 5, 5, 3, 0.55)
    streaks = smoothstep(0.58, 0.82, pnoise(h, w, 4, 48, 7110) * (0.65 + 0.35 * mid))
    grime_edge = smoothstep(0.10, 0.0, np.minimum(u, np.minimum(1 - u, np.minimum(v, 1 - v)))) * 0.65
    dust = np.clip(grime_edge + streaks * 0.35, 0, 1)
    H = 0.5 + (mid - 0.5) * 0.04 - dust * 0.05
    base_lum = 1.0 + (mid - 0.5) * 0.20 - dust * 0.35
    base = color_from((28, 48, 58), base_lum)
    save("M_BldGlass", "Base", base)
    save("M_BldGlass", "Normal", normal_from_height(H, 2.0))
    metal = np.clip(0.25 - dust * 0.15, 0.05, 0.35) + np.zeros((h, w), np.float32)
    smooth = np.clip(0.88 - dust * 0.35 + (mid - 0.5) * 0.04, 0.45, 0.94)
    ao = np.clip(1.0 - dust * 0.25, 0, 1)
    save("M_BldGlass", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Stripe
def gen_stripe():
    h = w = 512
    u, v = uv_grid(h, w)
    fine = fbm(h, w, 8101, 48, 48, 3, 0.55)
    mid = fbm(h, w, 8102, 8, 8, 3, 0.55)
    chip = smoothstep(0.66, 0.78, pnoise(h, w, 24, 24, 8110) * 0.55 + fine * 0.45) * 0.55
    H = 0.55 + (mid - 0.5) * 0.08 + (fine - 0.5) * 0.05
    base_lum = 1.0 + (mid - 0.5) * 0.15 + (fine - 0.5) * 0.05
    for tag, paint in (("Blue", (32, 82, 142)), ("Red", (158, 54, 42))):
        base = color_from(paint, base_lum)
        bare = color_from((118, 120, 120), 0.95 + (fine - 0.5) * 0.15)
        img = base.astype(np.float32)
        for i in range(3):
            img[..., i] = img[..., i] * (1 - chip) + bare[..., i] * chip
        save(f"M_BldStripe_{tag}", "Base", np.clip(img + 0.5, 0, 255).astype(np.uint8))
    save("M_BldStripe", "Normal", normal_from_height(H, 3.0))
    metal = 0.08 + chip * 0.65
    smooth = np.clip(0.36 + (mid - 0.5) * 0.04, 0.28, 0.44) * (1 - chip) + 0.42 * chip
    ao = np.clip(1.0 - 0.12 * (1 - fine), 0, 1)
    save("M_BldStripe", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


# ------------------------------------------------------------------ Canvas
def gen_canvas():
    h = w = 512
    u, v = uv_grid(h, w)
    weave = 0.5 + 0.25 * np.sin(u * 2 * np.pi * 32.0) + 0.25 * np.sin(v * 2 * np.pi * 32.0)
    mid = fbm(h, w, 9101, 8, 8, 3, 0.55)
    fine = fbm(h, w, 9102, 48, 48, 3, 0.55)
    H = 0.5 + (weave - 0.5) * 0.35 + (fine - 0.5) * 0.10
    base_lum = 0.95 + (mid - 0.5) * 0.25 + (weave - 0.5) * 0.18
    base = color_from((98, 102, 74), base_lum)
    save("M_BldCanvas", "Base", base)
    save("M_BldCanvas", "Normal", normal_from_height(H, 4.5))
    metal = np.zeros((h, w), np.float32) + 0.02
    smooth = np.clip(0.10 + (mid - 0.5) * 0.04, 0.05, 0.18)
    ao = np.clip(0.86 + 0.14 * weave - 0.15 * (1 - fine), 0, 1)
    save("M_BldCanvas", "Mask", pack_mask(metal, ao, smooth), {"channels": "R=Metallic G=AO B=1.0 A=Smoothness(1-Roughness)", "smoothness_eq_1_minus_roughness": True})


def main():
    gen_body()
    gen_roof()
    gen_concrete()
    gen_metal()
    gen_galv()
    gen_dark()
    gen_wood()
    gen_glass()
    gen_stripe()
    gen_canvas()
    with open(os.path.join(OUT, "texture_manifest.json"), "w", encoding="utf-8") as f:
        json.dump({"generator": "GR-DEV-01 V14 R5.2 gen_textures.py", "equations": {"smoothness": "1 - roughness"},
                   "channel_contract": "T_PBR_Mask RGBA linear: R=Metallic, G=AO, B=1.0, A=Smoothness", "textures": MANIFEST}, f, ensure_ascii=False, indent=2)
    print("TOTAL FILES", sum(len(v) for v in MANIFEST.values()))


if __name__ == "__main__":
    main()

