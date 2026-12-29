#!/usr/bin/env python3
"""GR-DEV-01 ROUND 4 — deterministic PBR / foliage / contact texture generator.
Runs under Blender's bundled Python (numpy + zlib only, no PIL).
Outputs into Assets/GreyRidge/Art/Resources/P1Battlefield and Assets/GreyRidge/Art/Textures/Buildings/R5_3/V14.
"""
import os, sys, zlib, struct, json, hashlib
import numpy as np

ROOT = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
ENV_OUT = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Resources", "P1Battlefield")
R53_OUT = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Textures", "Buildings", "R5_3", "V14")
os.makedirs(ENV_OUT, exist_ok=True)
os.makedirs(R53_OUT, exist_ok=True)


def write_png(path, arr):
    """arr: HxWx3 or HxWx4 uint8."""
    arr = np.ascontiguousarray(arr.astype(np.uint8))
    h, w, c = arr.shape
    ctype = {3: 2, 4: 6}[c]
    raw = bytearray()
    for y in range(h):
        raw.append(0)
        raw.extend(arr[y].tobytes())

    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xffffffff)

    png = b"\x89PNG\r\n\x1a\n"
    png += chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, ctype, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(bytes(raw), 6))
    png += chunk(b"IEND", b"")
    with open(path, "wb") as f:
        f.write(png)
    return len(png)


def fbm(x, y, seed, octaves=5, lac=2.03, gain=0.5):
    """Numpy value-noise fBM. x,y arrays same shape."""
    rs = np.random.RandomState(seed)
    # tileable enough via lookup grid of 256; coordinate mod 256
    table = rs.rand(256, 256).astype(np.float32)
    out = np.zeros_like(x, dtype=np.float32)
    amp = 0.5
    norm = 0.0
    fx, fy = x.astype(np.float32), y.astype(np.float32)
    for _ in range(octaves):
        xi = np.floor(fx).astype(np.int32)
        yi = np.floor(fy).astype(np.int32)
        tx = fx - xi
        ty = fy - yi
        sx = tx * tx * (3 - 2 * tx)
        sy = ty * ty * (3 - 2 * ty)
        x0 = xi & 255; x1 = (xi + 1) & 255; y0 = yi & 255; y1 = (yi + 1) & 255
        a = table[y0, x0]; b = table[y0, x1]; c = table[y1, x0]; d = table[y1, x1]
        v = (a + (b - a) * sx) + ((c + (d - c) * sx) - (a + (b - a) * sx)) * sy
        out += v * amp
        norm += amp
        fx = fx * lac + 17.31
        fy = fy * lac + 9.17
        amp *= gain
    return out / norm


def sstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0.0, 1.0)
    return t * t * (3 - 2 * t)


def lerp(a, b, t):
    return a + (b - a) * t


def colorize(mask, col):
    return mask[..., None] * np.asarray(col, dtype=np.float32)[None, None, :]


def save_rgb(name, arr, target=ENV_OUT):
    arr = np.clip(arr, 0, 255)
    out = np.concatenate([arr[..., :3], np.ones(arr.shape[:2] + (1,), dtype=np.float32) * 255], axis=-1)
    p = os.path.join(target, name)
    n = write_png(p, out)
    print("WROTE", p, arr.shape[1], "x", arr.shape[0], n)


def height_to_normal(h, strength=1.0):
    # h float [0..1]; returns RGB float 0..255
    dx = np.roll(h, -1, axis=1) - np.roll(h, 1, axis=1)
    dy = np.roll(h, -1, axis=0) - np.roll(h, 1, axis=0)
    nx = -dx * strength
    ny = -dy * strength
    nz = np.ones_like(nx)
    ln = np.sqrt(nx * nx + ny * ny + nz * nz)
    out = np.stack([nx / ln, ny / ln, nz / ln], axis=-1)
    return (out * 0.5 + 0.5) * 255.0


# ============================================================
# 1. Ground V6 (2048x1536 full-world, non-tiling, natural patchwork)
# ============================================================
def gen_ground(w=2048, h=1536):
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    u = xx / w
    v = yy / h
    asp = 0.75  # terrain 240x184m
    # domain warp to break visible tiling / grid artifacts
    wx = fbm(u * 5.0 + 3.1, v * 5.0 * asp + 1.7, 101, 4) - 0.5
    wy = fbm(u * 5.0 + 9.2, v * 5.0 * asp + 6.4, 102, 4) - 0.5
    uu = u + wx * 0.085
    vv = v * asp + wy * 0.085

    macro = fbm(uu * 3.2, vv * 3.2, 201, 5)
    moisture = fbm(uu * 2.4 + 11.0, vv * 2.4 + 7.0, 202, 4)
    patch = fbm(uu * 11.0 + 5.0, vv * 11.0 + 2.0, 203, 5)
    fine = fbm(uu * 46.0 + 1.0, vv * 46.0 + 3.0, 204, 4)
    micro = fbm(uu * 170.0, vv * 170.0, 205, 3)
    grain = fbm(uu * 420.0, vv * 420.0, 206, 2)

    # Palette (sRGB 0-255): muted late-autumn olive steppe, NOT flat bright green
    c_grass_dark = np.array([64, 78, 46], np.float32)
    c_grass_mid = np.array([92, 102, 62], np.float32)
    c_grass_dry = np.array([128, 118, 80], np.float32)
    c_straw = np.array([142, 128, 88], np.float32)
    c_moss = np.array([52, 70, 44], np.float32)
    c_soil = np.array([110, 92, 68], np.float32)
    c_soil_dark = np.array([82, 68, 51], np.float32)
    c_gravel = np.array([126, 120, 104], np.float32)

    # base grass gradient: green -> dry by moisture/patch
    dry = np.clip((patch - 0.42) * 2.0 + (0.48 - moisture) * 0.9 + (macro - 0.5) * 0.7, 0.0, 1.0)
    green_v = np.clip((moisture - 0.42) * 1.8 + (patch - 0.45) * 0.5, 0.0, 1.0)
    col = lerp(c_grass_mid[None, None, :], c_grass_dark[None, None, :], green_v[..., None] * 0.85)
    col = lerp(col, c_grass_dry[None, None, :], dry[..., None] * 0.85)
    # moss patches in low wet spots
    moss_m = sstep(0.56, 0.72, fbm(uu * 7.0 + 21.0, vv * 7.0 + 3.0, 207, 4)) * sstep(0.48, 0.68, moisture)
    col = lerp(col, c_moss[None, None, :], moss_m[..., None] * 0.65)
    # bare soil / eroded patches
    soil_m = sstep(0.60, 0.75, fbm(uu * 6.2 + 31.0, vv * 6.2 + 13.0, 208, 5)) * (0.55 + 0.45 * sstep(0.35, 0.65, patch))
    col = lerp(col, c_soil[None, None, :], soil_m[..., None] * 0.85)
    soil_dark_m = sstep(0.68, 0.80, fbm(uu * 9.0 + 4.0, vv * 9.0 + 17.0, 209, 4)) * soil_m
    col = lerp(col, c_soil_dark[None, None, :], soil_dark_m[..., None] * 0.7)
    # gravel / scree scatter (clustered, not uniform noise dots)
    grav_field = fbm(uu * 15.0 + 3.0, vv * 15.0 + 11.0, 210, 4)
    grav_m = sstep(0.72, 0.82, grav_field) * sstep(0.46, 0.58, fbm(uu * 60.0, vv * 60.0, 211, 3))
    col = lerp(col, c_gravel[None, None, :], grav_m[..., None] * 0.72)

    # dry straw tufts / grass blade clump variation (multi-scale, no uniform salt-pepper)
    tuft = sstep(0.52, 0.70, fbm(uu * 28.0 + 7.0, vv * 28.0 + 9.0, 212, 4)) * sstep(0.35, 0.65, dry)
    col = lerp(col, c_straw[None, None, :], tuft[..., None] * 0.42)
    clump = fbm(uu * 95.0, vv * 95.0, 213, 3) - 0.5
    col *= (1.0 + 0.20 * clump[..., None] + 0.08 * (fine[..., None] - 0.5) + 0.05 * (micro[..., None] - 0.5) + 0.03 * (grain[..., None] - 0.5))
    # gentle macro light/shadow variation (drainage + canopies) but never a checker pattern
    shade = 0.90 + 0.16 * (macro[..., None] - 0.5) + 0.10 * (moisture[..., None] - 0.5)
    col *= shade
    # fine dark organic specks / leaf litter sparse
    litter = (np.random.RandomState(214).rand(h, w) < 0.0018).astype(np.float32)
    col *= (1.0 - 0.33 * litter[..., None])
    col = np.clip(col, 0, 255)

    save_rgb("Tex_P1GroundPBR_Base_V6.png", col)

    # height field for normal/AO: micro clumps + gravel + soil compaction
    hgt = 0.55 * fbm(uu * 34.0, vv * 34.0, 215, 4) + 0.30 * fbm(uu * 110.0, vv * 110.0, 216, 3) + 0.15 * grav_m
    hgt = (hgt - hgt.min()) / max(1e-6, (hgt.max() - hgt.min()))
    nrm = height_to_normal(hgt, 5.5)
    save_rgb("Tex_P1GroundPBR_Normal_V6.png", nrm)

    # AO: subtle concavity darkening
    blur = (np.roll(hgt, 3, 0) + np.roll(hgt, -3, 0) + np.roll(hgt, 3, 1) + np.roll(hgt, -3, 1)) * 0.25
    ao = np.clip(0.88 + (hgt - blur) * 2.4, 0.68, 1.0)
    save_rgb("Tex_P1GroundPBR_AO_V6.png", np.repeat((ao * 255.0)[..., None], 3, axis=-1))

    # optional roughness variation map packed as RGB (R=roughness) for documentation; ground stays matte
    rough = np.clip(0.90 + (patch - 0.5) * 0.10 - grav_m * 0.08, 0.72, 0.98)
    save_rgb("Tex_P1GroundPBR_Rough_V6.png", np.repeat((rough * 255.0)[..., None], 3, axis=-1))
    return col.mean(axis=(0, 1))


# ============================================================
# 2. Rock PBR textures (512)
# ============================================================
def gen_rock(s=512):
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32)
    u = xx / s; v = yy / s
    warp = fbm(u * 3.0, v * 3.0, 301, 4) - 0.5
    strata = fbm(u * 2.0 + warp * 0.6, v * 9.0 + warp * 1.2, 302, 4)
    crack = np.abs(fbm(u * 6.0 + warp * 0.4, v * 6.0, 303, 4) - 0.5) * 2.0
    crack = sstep(0.10, 0.0, crack)
    grain = fbm(u * 60.0, v * 60.0, 304, 3)
    c1 = np.array([108, 104, 95], np.float32)
    c2 = np.array([74, 72, 67], np.float32)
    c3 = np.array([128, 114, 96], np.float32)
    col = lerp(c1[None, None, :], c2[None, None, :], sstep(0.35, 0.68, strata)[..., None])
    col = lerp(col, c3[None, None, :], sstep(0.58, 0.78, fbm(u * 4.0 + 8, v * 4.0 + 2, 305, 3))[..., None] * 0.45)
    lichen = sstep(0.62, 0.78, fbm(u * 9.0 + 4, v * 9.0 + 4, 306, 4)) * 0.28
    col = lerp(col, np.array([116, 122, 92], np.float32)[None, None, :], lichen[..., None])
    col *= (1.0 - 0.45 * crack[..., None]) * (0.86 + 0.28 * grain[..., None])
    save_rgb("Tex_RockPBR_Base.png", np.clip(col, 0, 255))
    hgt = 0.45 + 0.30 * (strata - 0.5) + 0.18 * (grain - 0.5) - 0.35 * crack
    save_rgb("Tex_RockPBR_Normal.png", height_to_normal(hgt, 7.0))
    ao = np.clip(0.92 - 0.35 * crack + 0.10 * (strata - 0.5), 0.55, 1.0)
    rough = np.clip(0.80 + 0.18 * (grain - 0.5) + 0.08 * (strata - 0.5) - 0.08 * lichen, 0.62, 0.96)
    mask = np.stack([np.zeros_like(ao), ao, np.ones_like(ao), 1.0 - rough], axis=-1)
    write_png(os.path.join(ENV_OUT, "Tex_RockPBR_Mask.png"), np.clip(mask * 255.0, 0, 255))
    print("WROTE rock PBR textures")


# ============================================================
# 3. Foliage leaf-cluster cutout cards (256 RGBA)
# ============================================================
def gen_leaf_card(name, palette, seed, branch_col):
    s = 256
    rs = np.random.RandomState(seed)
    img = np.zeros((s, s, 4), np.float32)
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32)
    # branch skeleton: from bottom-center upward fan
    def draw_stem(x0, y0, x1, y1, w0, w1):
        n = 40
        for i in range(n + 1):
            t = i / n
            cx = x0 + (x1 - x0) * t + np.sin(t * 6.0 + seed) * 3.0
            cy = y0 + (y1 - y0) * t
            r = w0 + (w1 - w0) * t
            d2 = (xx - cx) ** 2 + (yy - cy) ** 2
            m = d2 < r * r
            a = np.clip(1.0 - np.sqrt(d2) / max(r, 0.5), 0, 1)
            # write over transparent/darker
            for c in range(3):
                img[..., c] = np.where(m, img[..., c] * (1 - a * 0.8) + branch_col[c] * a * 0.8, img[..., c])
            img[..., 3] = np.maximum(img[..., 3], np.where(m, 255 * sstep(0.0, 0.6, a + 0.4), 0))

    draw_stem(128, 250, 128, 95, 4.0, 2.0)
    tips = []
    for k in range(6):
        ang = -1.15 + k * (2.3 / 5.0)
        ex = 128 + np.sin(ang) * 92 + rs.uniform(-10, 10)
        ey = 155 - np.cos(ang) * 98 + rs.uniform(-8, 8)
        draw_stem(128, 180 - k * 8, ex, ey, 3.0, 1.2)
        tips.append((ex, ey))
    tips += [(128, 76), (78, 118), (178, 118), (96, 176), (160, 176), (128, 150)]
    # leaves clustered toward branch tips and upper canopy; keep air gaps lower
    for i in range(230):
        tx, ty = tips[rs.randint(0, len(tips))]
        cx = tx + rs.uniform(-26, 26)
        cy = ty + rs.uniform(-24, 22)
        if cx < 12 or cx > s - 12 or cy < 10 or cy > s - 34:
            continue
        # keep bottom corners sparse -> organic silhouette, not square card
        if cy > 215 and abs(cx - 128) > 55 + (250 - cy) * 1.6:
            continue
        ang = rs.uniform(0, np.pi)
        L = rs.uniform(9, 20)
        W = L * rs.uniform(0.34, 0.52)
        ca, sa = np.cos(ang), np.sin(ang)
        dx = xx - cx; dy = yy - cy
        lx = dx * ca + dy * sa
        ly = -dx * sa + dy * ca
        # leaf outline: ellipse with pointed tip
        e = (lx / L) ** 2 + (ly / W) ** 2 + 0.55 * np.maximum(lx, 0) ** 3 / (L ** 3)
        m = e < 1.0
        if not m.any():
            continue
        shade = rs.uniform(0.78, 1.15) * (0.85 + 0.20 * (-(ly) / W))
        base = np.array(palette[rs.randint(0, len(palette))], np.float32)
        col = np.clip(base[None, None, :] * shade[..., None], 0, 255)
        mid = np.abs(ly) < max(0.8, W * 0.10)
        col = np.where(mid[..., None], col * 0.78, col)
        alpha = np.clip((1.0 - e) * 6.0, 0.0, 1.0)
        img[..., :3] = np.where(m[..., None], img[..., :3] * (1 - alpha[..., None]) + col[None, None, :] * alpha[..., None], img[..., :3])
        img[..., 3] = np.maximum(img[..., 3], alpha * 255.0)
        img[..., :3] = np.where(m[..., None], np.maximum(img[..., :3], col[None, None, :] * 0.82), img[..., :3])
    p = os.path.join(ENV_OUT, name)
    write_png(p, np.clip(img, 0, 255))
    frac = (img[..., 3] > 100).mean()
    print("WROTE", p, "opaque_fraction", round(float(frac), 3))


# ============================================================
# 4. Soft contact-shadow decal + URP contact AO (256 RGBA)
# ============================================================
def gen_contact_shadow():
    s = 256
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32)
    u = (xx / (s - 1)) * 2 - 1
    v = (yy / (s - 1)) * 2 - 1
    # rounded-rectangle footprint falloff
    d = np.maximum(np.abs(u) - 0.52, 0) ** 2 + np.maximum(np.abs(v) - 0.40, 0) ** 2
    d = np.sqrt(np.maximum(d, 0)) / 0.48
    alpha = np.clip(1.0 - d, 0, 1)
    alpha = alpha * alpha * (3 - 2 * alpha)
    alpha *= 0.62
    # subtle noise break-up
    n = fbm(xx / 20.0, yy / 20.0, 501, 4)
    alpha *= 0.82 + 0.30 * n
    img = np.zeros((s, s, 4), np.float32)
    img[..., :3] = 10
    img[..., 3] = np.clip(alpha * 255.0, 0, 255)
    p = os.path.join(ENV_OUT, "Tex_ContactShadow_R53.png")
    write_png(p, img)
    print("WROTE", p)


# ============================================================
# 5. V14 R5.3 Wood Mask (fixed A channel = smoothness 1-roughness, coherent)
# ============================================================
def gen_wood_mask():
    s = 512
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32)
    u = xx / s; v = yy / s
    grain = fbm(u * 6.0 + np.sin(v * 8.0) * 0.15, v * 38.0, 601, 4)
    pores = fbm(u * 12.0, v * 120.0, 602, 3)
    knots = sstep(0.80, 0.92, fbm(u * 5.0 + 2.0, v * 5.0 + 7.0, 603, 3))
    rough = np.clip(0.86 + 0.10 * (grain - 0.5) + 0.06 * (pores - 0.5) - 0.10 * knots, 0.68, 0.95)
    smooth = 1.0 - rough
    ao = np.clip(0.92 - 0.14 * sstep(0.55, 0.78, fbm(u * 14.0, v * 14.0, 604, 3)), 0.70, 1.0)
    metallic = np.zeros_like(smooth)
    b = np.ones_like(smooth)
    mask = np.stack([metallic, ao, b, smooth], axis=-1)
    p = os.path.join(R53_OUT, "M_BldWood_Mask_R53.png")
    write_png(p, np.clip(mask * 255.0, 0, 255))
    print("WROTE", p, "A_smooth_range", round(float(smooth.min()), 3), round(float(smooth.max()), 3))


if __name__ == "__main__":
    # green / dry leaf palettes in sRGB
    green = [(48, 72, 38), (62, 86, 42), (74, 94, 46), (40, 62, 34), (56, 78, 40), (86, 98, 52)]
    dry = [(120, 104, 62), (138, 118, 72), (96, 88, 52), (148, 130, 82), (104, 96, 58)]
    avg = gen_ground()
    print("GROUND_V6_MEAN_SRGB", [round(float(x), 1) for x in avg])
    gen_rock()
    gen_leaf_card("Tex_FoliageLeafCard_Green.png", green, 701, (54, 42, 28))
    gen_leaf_card("Tex_FoliageLeafCard_Dry.png", dry, 702, (64, 50, 32))
    gen_contact_shadow()
    gen_wood_mask()