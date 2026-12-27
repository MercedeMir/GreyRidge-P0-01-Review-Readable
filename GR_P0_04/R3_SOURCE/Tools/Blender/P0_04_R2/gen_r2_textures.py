# -*- coding: utf-8 -*-
"""GR-P0-03 Task C: R2 dedicated PBR texture generator (512px, numpy only, custom PNG writer).
Generates 11 texture sets x 4 maps per building variant (V14 / V15A / V15B) with distinct palettes and
controlled roughness (no over-glossy hack). Outputs Tools/Blender/P0_03_R2/textures/<Variant>/.
Run: <blender-python> gen_r2_textures.py
"""
import os, math, zlib, struct, json, datetime
import numpy as np

RES = 512
HERE = os.path.dirname(os.path.abspath(__file__))
ROOT_OUT = os.path.join(HERE, "textures")
u = np.linspace(0.0, 1.0, RES, endpoint=False, dtype=np.float64)[None, :].repeat(RES, axis=0)
v = np.linspace(0.0, 1.0, RES, endpoint=False, dtype=np.float64)[:, None].repeat(RES, axis=1)


def clamp(x, a=0.0, b=1.0):
    return np.clip(x, a, b)


def smoothstep(a, b, x):
    t = clamp((x - a) / (b - a + 1e-12))
    return t * t * (3.0 - 2.0 * t)


def mix(a, b, t):
    if np.ndim(t) == 2 and np.ndim(a) == 3:
        t = t[..., None]
    return a * (1.0 - t) + b * t


def rgb(r, g, b):
    return np.array([r, g, b], dtype=np.float64) / 255.0


def overlay(base, col, mask):
    m = clamp(mask)[..., None]
    return base * (1.0 - m) + col[None, None, :] * m


def fbm(seed, beta=2.0, ax=1.0, ay=1.0, lo=0.0, hi=1e9):
    rng = np.random.default_rng(seed)
    W = np.fft.fft2(rng.standard_normal((RES, RES)))
    fy = np.fft.fftfreq(RES)[:, None] * ay
    fx = np.fft.fftfreq(RES)[None, :] * ax
    f = np.sqrt(fy ** 2 + fx ** 2)
    f[0, 0] = 1.0
    H = 1.0 / (f ** beta)
    H[f < lo] = 0.0
    H[f > hi] = 0.0
    out = np.real(np.fft.ifft2(W * H))
    return (out - out.mean()) / (out.std() + 1e-9)


def n01(z, s=0.28, c=0.5):
    return clamp(c + z * s)


def write_png(path, arr):
    a = (clamp(arr) * 255.0 + 0.5).astype(np.uint8)
    if a.ndim == 2:
        a = a[..., None]
    h, w, c = a.shape
    ctype = {1: 0, 2: 4, 3: 2, 4: 6}[c]
    a = a[::-1]
    rows = np.concatenate([np.zeros((h, 1), dtype=np.uint8), a.reshape(h, w * c)], axis=1)
    raw = rows.tobytes()

    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xffffffff)

    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, ctype, 0, 0, 0)) \
        + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b"")
    with open(path, "wb") as f:
        f.write(png)


def normal_from_height(h, strength):
    du = (np.roll(h, -1, axis=1) - np.roll(h, 1, axis=1)) * 0.5
    dv = (np.roll(h, -1, axis=0) - np.roll(h, 1, axis=0)) * 0.5
    nx = -du * strength; ny = -dv * strength; nz = np.ones_like(h)
    l = np.sqrt(nx * nx + ny * ny + nz * nz)
    return np.stack([nx / l, ny / l, nz / l], axis=-1) * 0.5 + 0.5


def cavity_ao(h, k=2.0, cap=0.5):
    nb = (np.roll(h, 1, 0) + np.roll(h, -1, 0) + np.roll(h, 1, 1) + np.roll(h, -1, 1)) * 0.25
    cav = np.maximum(0.0, nb - h)
    return clamp(1.0 - np.minimum(cap, cav * k), 0.4, 1.0)


def save_set(outdir, name, base, height, metal, smooth, ao_extra=None, nstr=2.4):
    base = np.stack([clamp(base[..., i]) for i in range(3)], axis=-1)
    height = clamp(height)
    nm = normal_from_height(height, nstr)
    metal = clamp(metal); smooth = clamp(smooth, 0.05, 0.9)
    ao = cavity_ao(height)
    if ao_extra is not None:
        ao = ao * clamp(ao_extra)
    ao = clamp(ao)
    write_png(os.path.join(outdir, name + "_Base.png"), base)
    write_png(os.path.join(outdir, name + "_Normal.png"), nm)
    write_png(os.path.join(outdir, name + "_MetalSmooth.png"), np.stack([metal, ao, 1.0 - smooth, smooth], axis=-1))
    write_png(os.path.join(outdir, name + "_AO.png"), ao)
    return base


# ------------------------------------------------------------------ palettes per variant
PAL = {
    "V14": {  # Armor Factory: muted cold mill-steel blue + oxide red, heavy concrete, low-sheen weathered roof
        "body_blue": dict(base=rgb(78, 96, 112), light=rgb(108, 124, 136), dark=rgb(52, 68, 82), rust=rgb(104, 72, 50),
                          chip=rgb(132, 136, 136), chalk=rgb(140, 154, 164), grime=rgb(38, 42, 46)),
        "body_red": dict(base=rgb(132, 80, 66), light=rgb(160, 106, 90), dark=rgb(92, 54, 44), rust=rgb(88, 54, 38),
                         chip=rgb(150, 142, 130), chalk=rgb(168, 128, 110), grime=rgb(50, 36, 30)),
        "roof_blue": dict(base=rgb(78, 88, 98), light=rgb(108, 118, 126), dark=rgb(58, 66, 74), rust=rgb(98, 68, 46),
                          grime=rgb(38, 42, 46), edge=rgb(118, 128, 134)),
        "roof_red": dict(base=rgb(94, 82, 74), light=rgb(118, 104, 94), dark=rgb(68, 58, 52), rust=rgb(104, 66, 44),
                         grime=rgb(42, 36, 32), edge=rgb(124, 112, 102)),
        "ware": 1.0, "clean": 0.0, "hazard": "blue_yellow", "rib": 0.62, "lap": 0.55,
    },
    "V15A": {  # Artillery Factory: weathered desaturated teal-steel + brick red, matte gunmetal sawtooth, worn concrete
        "body_blue": dict(base=rgb(68, 94, 104), light=rgb(98, 124, 132), dark=rgb(46, 66, 76), rust=rgb(110, 72, 46),
                          chip=rgb(140, 140, 136), chalk=rgb(122, 146, 152), grime=rgb(34, 40, 42)),
        "body_red": dict(base=rgb(134, 78, 62), light=rgb(164, 104, 86), dark=rgb(94, 54, 40), rust=rgb(88, 52, 34),
                         chip=rgb(152, 142, 128), chalk=rgb(172, 132, 112), grime=rgb(50, 34, 28)),
        "roof_blue": dict(base=rgb(66, 74, 78), light=rgb(92, 100, 104), dark=rgb(48, 56, 60), rust=rgb(104, 68, 44),
                          grime=rgb(34, 38, 40), edge=rgb(108, 116, 118)),
        "roof_red": dict(base=rgb(82, 72, 66), light=rgb(108, 96, 88), dark=rgb(58, 50, 46), rust=rgb(110, 68, 42),
                         grime=rgb(38, 34, 30), edge=rgb(114, 102, 92)),
        "ware": 1.15, "clean": 0.0, "hazard": "hazard", "rib": 0.40, "lap": 0.45,
    },
    "V15B": {  # Research Center: pale architectural panels, muted teal-blue / warm sand-red, clean pale concrete
        "body_blue": dict(base=rgb(138, 156, 166), light=rgb(176, 190, 198), dark=rgb(108, 128, 138), rust=rgb(128, 102, 82),
                          chip=rgb(196, 202, 206), chalk=rgb(208, 218, 224), grime=rgb(80, 90, 96)),
        "body_red": dict(base=rgb(184, 158, 142), light=rgb(214, 192, 176), dark=rgb(148, 120, 106), rust=rgb(128, 96, 76),
                         chip=rgb(212, 204, 194), chalk=rgb(228, 210, 196), grime=rgb(98, 84, 76)),
        "roof_blue": dict(base=rgb(128, 140, 146), light=rgb(160, 170, 176), dark=rgb(102, 114, 122), rust=rgb(122, 98, 80),
                          grime=rgb(80, 88, 92), edge=rgb(166, 176, 180)),
        "roof_red": dict(base=rgb(142, 132, 122), light=rgb(174, 162, 150), dark=rgb(114, 104, 96), rust=rgb(124, 96, 78),
                         grime=rgb(86, 78, 70), edge=rgb(178, 168, 156)),
        "ware": 0.30, "clean": 0.60, "hazard": "clean_accent", "rib": 0.42, "lap": 0.40,
    },
}
SETS = ["M_BldBody_Blue", "M_BldBody_Red", "M_BldRoof_Blue", "M_BldRoof_Red", "M_BldStripe_Blue",
        "M_BldStripe_Red", "M_BldConcrete", "M_BldMetal", "M_BldDark", "M_BldGlass", "M_BldWood"]


# ------------------------------------------------------------------ texture builders
def tex_body(P, team, sd):
    w = P["ware"]
    clean = P["clean"]
    P = P["body_" + team.lower()]
    NU, NV = 8, 2
    du_m = np.abs(((u * NU + 0.5) % 1.0) - 0.5) / NU * 2.0
    dv_m = np.abs(((v * NV + 0.5) % 1.0) - 0.5) / NV * 2.0
    seam_v = smoothstep(0.026, 0.005, du_m)
    seam_h = smoothstep(0.024, 0.004, dv_m)
    seam_edge = smoothstep(0.10, 0.03, du_m) * (1.0 - seam_v)
    rng = np.random.default_rng(sd + (1 if team == "Blue" else 2))
    panel_var = rng.normal(0, 0.07, NU)[np.floor(u * NU).astype(int) % NU] + rng.normal(0, 0.04, NV)[np.floor(v * NV).astype(int) % NV]
    n_l = fbm(sd + 11, 2.2); n_m = fbm(sd + 12, 1.6); n_f = fbm(sd + 13, 1.0, lo=25)
    n_v = fbm(sd + 14, 1.8, ax=5.0, ay=0.6, lo=2)
    micro = 0.5 + 0.5 * np.cos(2.0 * np.pi * (u * NU * 4.0 + 0.15))
    rv = np.abs((((v * 8.0 + 0.5) % 1.0) - 0.5) / 8.0 * 2.0)
    dr = np.sqrt((du_m - 0.05) ** 2 + rv ** 2)
    rivet = smoothstep(0.016, 0.007, dr); rivet_halo = smoothstep(0.034, 0.015, dr) * (1.0 - rivet)
    base = np.empty((RES, RES, 3)); base[:] = P["base"]
    # research clean panels get brighter large panels, fine seams only
    lum = 0.90 + 0.22 * n01(n_l, 0.14) + 0.07 * panel_var + 0.025 * (micro - 0.5)
    base *= lum[..., None]
    fade = smoothstep(0.55, 1.6, n_l * 0.7 + n_m * 0.5)
    base = overlay(base, P["chalk"], fade * (0.28 + 0.14 * clean))
    dirt = smoothstep(0.6, 1.9, n_m + 0.4 * n_v) * (0.28 + 0.35 * seam_edge) * (0.30 + 0.7 * w)
    base = overlay(base, P["grime"], dirt * 0.32)
    streak = smoothstep(0.55, 1.8, n_v) * smoothstep(0.45, 0.02, du_m) * smoothstep(0.2, 0.9, n01(n_m, 0.25)) * w
    base = overlay(base, P["grime"], streak * 0.40)
    rust = clamp(streak * 0.65 + rivet_halo * 0.3 * smoothstep(0.2, 1.2, n_m) + smoothstep(1.55, 2.1, n_f + 0.6 * n_m) * 0.28) * w
    base = overlay(base, P["rust"], rust * 0.70)
    chip = smoothstep(1.45, 2.05, n_m * 0.8 + n_f * 0.55 + 0.8 * seam_edge + 0.6 * rivet_halo) * (0.35 + 0.65 * w)
    base = overlay(base, P["chip"], chip * 0.80)
    base = overlay(base, P["light"], smoothstep(1.9, 2.4, n_f + 0.4 * n_m) * 0.28)
    base *= (1.0 - 0.36 * seam_v[..., None] - 0.24 * seam_h[..., None] - 0.20 * rivet_halo[..., None])
    base += 0.09 * rivet[..., None]
    h = 0.55 + 0.06 * (micro - 0.5) - 0.40 * seam_v - 0.30 * seam_h + 0.22 * seam_edge + 0.32 * rivet \
        - 0.07 * rivet_halo + 0.045 * n_m + 0.02 * n_f - 0.18 * chip
    metal = 0.10 + 0.42 * chip - 0.06 * rust
    smooth = 0.26 + 0.04 * n_m - 0.10 * dirt - 0.08 * rust - 0.06 * seam_v + 0.14 * chip
    if clean > 0:
        smooth = smooth + 0.04 * clean
    return save_set(OUT, "M_BldBody_" + team, base, h, clamp(metal, 0.03, 0.7),
                    clamp(smooth, 0.09, 0.48), clamp(1.0 - 0.30 * seam_v - 0.22 * seam_h - 0.18 * rivet_halo), 2.7)


def tex_roof(P, team, sd):
    w = P["ware"]
    P = P["roof_" + team.lower()]
    NU = 6
    cu = np.abs(((u * NU + 0.5) % 1.0) - 0.5) / NU * 2.0
    cv = np.abs((((v * 4.0 + 0.5) % 1.0) - 0.5) / 4.0 * 2.0)
    rib_k = float(P.get("rib", 1.0)); lap_k = float(P.get("lap", 1.0))
    rib = smoothstep(0.078, 0.020, cu) * rib_k; rib_core = smoothstep(0.038, 0.012, cu) * rib_k
    lap = smoothstep(0.026, 0.005, cv) * lap_k; lap_edge = smoothstep(0.10, 0.03, cv) * (1.0 - lap) * lap_k
    spangle = fbm(sd + 31, 1.15, lo=18, hi=90); spangle2 = fbm(sd + 32, 1.3, lo=8, hi=40)
    n_l = fbm(sd + 33, 2.2); n_m = fbm(sd + 34, 1.6); n_v = fbm(sd + 35, 1.7, ax=6.0, ay=0.55, lo=2)
    base = np.empty((RES, RES, 3)); base[:] = P["base"]
    # large-scale colour drift + chalky oxidation patches (breaks flat sheets, adds realistic weathering)
    lum = 0.80 + 0.28 * n01(n_l, 0.16) + 0.10 * (n01(spangle, 0.25) - 0.5) + 0.07 * (n01(spangle2, 0.22) - 0.5)
    base *= lum[..., None]
    base = overlay(base, P["light"], smoothstep(0.3, 1.7, spangle) * 0.20)
    base = overlay(base, P["dark"], smoothstep(0.4, 1.8, -spangle2) * 0.24)
    base = overlay(base, P["edge"], clamp(rib_core * 0.34 + 0.14 * rib))
    base *= (1.0 - 0.09 * smoothstep(0.12, 0.075, cu) * (1.0 - rib))[..., None]
    streak = smoothstep(0.5, 1.8, n_v) * smoothstep(0.45, 0.02, cu) * w
    dirt = smoothstep(0.5, 1.7, n_m + 0.4 * n_v) * 0.45 * (0.35 + 0.65 * w) + streak * 0.8 + smoothstep(0.10, 0.0, cv) * 0.5
    base = overlay(base, P["grime"], clamp(dirt) * 0.40)
    rust = clamp(smoothstep(0.25, 1.2, n_m + 0.5 * n_v) * smoothstep(0.22, 0.0, cv + 0.05) * 0.95
                 + smoothstep(1.35, 2.0, n_m + 0.7 * n_v) * 0.50
                 + smoothstep(0.12, 0.0, cu) * smoothstep(0.0, 1.0, n_m) * 0.25) * w
    base = overlay(base, P["rust"], rust * 0.68)
    base *= (1.0 - 0.26 * lap[..., None] * (1.0 - rib[..., None] * 0.5) - 0.12 * lap_edge[..., None])
    h = 0.44 + 0.40 * rib + 0.10 * rib_core - 0.24 * lap - 0.07 * lap_edge + 0.05 * n_m + 0.03 * fbm(sd + 37, 1.0, lo=30) + 0.03 * spangle2 * 0.2 - 0.06 * rust
    metal = 0.26 + 0.08 * rib - 0.10 * rust - 0.08 * dirt
    smooth = 0.20 + 0.05 * rib - 0.10 * rust - 0.08 * dirt - 0.04 * lap
    return save_set(OUT, "M_BldRoof_" + team, base, h, clamp(metal, 0.05, 0.65), clamp(smooth, 0.07, 0.42),
                    clamp(1.0 - 0.22 * lap - 0.08 * lap_edge), 2.2)


def tex_stripe(P, team, sd):
    hz = P["hazard"]
    if hz == "clean_accent":
        # research center: clean team accent with fine white pin-line (no hazard stripes)
        c1 = rgb(56, 126, 176) if team == "Blue" else rgb(178, 74, 56)
        c2 = rgb(226, 236, 242) if team == "Blue" else rgb(242, 224, 212)
        band = ((v * 2.0) % 1.0)
        m = smoothstep(0.40, 0.44, band) * (1.0 - smoothstep(0.88, 0.92, band))
        base = mix(np.broadcast_to(c1, (RES, RES, 3)), np.broadcast_to(c2, (RES, RES, 3)), m * 0.92)
        w = P["ware"]; chip = rgb(210, 214, 214); grime = rgb(86, 92, 96)
    else:
        if P["hazard"] == "blue_yellow":
            c1, c2 = rgb(232, 182, 56), rgb(30, 48, 68) if team == "Blue" else rgb(148, 44, 34)
        else:
            c1, c2 = rgb(232, 180, 48), rgb(28, 32, 36) if team == "Blue" else rgb(232, 222, 202)
            if team == "Red":
                c1, c2 = rgb(232, 214, 184), rgb(166, 54, 40)
        s = ((u + v) * 4.0 + 0.5) % 1.0
        m = (s > 0.5).astype(np.float64)
        m = (np.roll(m, 1, 1) + m + np.roll(m, -1, 1)) / 3.0
        base = mix(np.broadcast_to(c1, (RES, RES, 3)), np.broadcast_to(c2, (RES, RES, 3)), m)
        w = P["ware"]; chip = rgb(136, 132, 118); grime = rgb(26, 28, 30)
    n_l = fbm(sd + 41, 2.1); n_m = fbm(sd + 42, 1.5); n_f = fbm(sd + 43, 1.0, lo=22)
    n_v = fbm(sd + 44, 1.7, ax=5.0, ay=0.7, lo=2)
    base *= (0.88 + 0.20 * n01(n_l, 0.14))[..., None]
    chipm = smoothstep(1.85, 2.35, n_m * 0.9 + n_f * 0.55) * (0.25 + 0.75 * w)
    base = overlay(base, chip, chipm * 0.75)
    dirt = clamp(smoothstep(0.5, 1.8, n_v + 0.3 * n_m) * 0.7) * (0.3 + 0.7 * w)
    base = overlay(base, grime, dirt * 0.18)
    h = 0.55 + 0.05 * n_m + 0.02 * n_f - 0.28 * chipm + 0.03 * dirt
    metal = 0.12 + 0.60 * chipm
    smooth = clamp(0.34 + 0.04 * n_m - 0.14 * dirt + 0.18 * chipm, 0.12, 0.62)
    return save_set(OUT, "M_BldStripe_" + team, base, h, clamp(metal, 0.05, 0.9), smooth, None, 2.2)


def tex_concrete(P, sd):
    w = P["ware"]; clean = P["clean"]
    if clean > 0:
        base_c = rgb(198, 202, 204); light = rgb(220, 224, 226); dark = rgb(158, 164, 168); stain = rgb(150, 156, 160)
    else:
        base_c = rgb(170, 174, 174); light = rgb(198, 202, 200); dark = rgb(122, 126, 126); stain = rgb(112, 116, 116)
    moss = rgb(104, 110, 100); rustc = rgb(132, 104, 82); groove = rgb(74, 78, 80)
    NU, NV = 2, 2
    cu = np.abs(((u * NU + 0.5) % 1.0) - 0.5) / NU * 2.0
    cv = np.abs(((v * NV + 0.5) % 1.0) - 0.5) / NV * 2.0
    pseam = smoothstep(0.028, 0.006, cu); bseam = smoothstep(0.020, 0.004, cv)
    p_edge = smoothstep(0.09, 0.03, cu) * (1.0 - pseam)
    n_l = fbm(sd + 51, 2.2); n_m = fbm(sd + 52, 1.6); n_f = fbm(sd + 53, 0.9, lo=30)
    n_grain = fbm(sd + 54, 1.4, ax=0.45, ay=7.0, lo=4); n_v = fbm(sd + 55, 1.8, ax=5.5, ay=0.6, lo=2)
    n_crack = fbm(sd + 56, 1.2, lo=10, hi=60)
    rng = np.random.default_rng(sd + 510)
    tab = rng.normal(0, 0.028, NV)[np.floor(v * NV).astype(int) % NV] + rng.normal(0, 0.02, NU)[np.floor(u * NU).astype(int) % NU]
    base = np.empty((RES, RES, 3)); base[:] = base_c
    base *= (0.86 + 0.20 * n01(n_l, 0.15) + 0.07 * n01(n_m, 0.2) + tab)[..., None]
    base *= (0.96 + 0.08 * n01(n_grain, 0.25))[..., None]
    speck = smoothstep(1.2, 2.2, n_f)
    base = overlay(base, dark, speck * 0.30)
    base = overlay(base, light, smoothstep(1.3, 2.2, -n_f) * 0.20)
    damp = smoothstep(0.4, 1.7, n_l * 0.7 + n_v * 0.5) * (0.35 + 0.65 * w)
    base = overlay(base, stain, damp * 0.12)
    base = overlay(base, moss, smoothstep(1.1, 1.9, n_m + 0.5 * n_v) * 0.06 * w)
    base *= (1.0 - 0.20 * bseam[..., None] - 0.18 * pseam[..., None] - 0.06 * p_edge[..., None])
    hu = np.abs((((u * 4.0 + 0.5) % 1.0) - 0.5) / 4.0 * 2.0)
    hv = np.abs((((v * 4.0 + 0.5) % 1.0) - 0.5) / 4.0 * 2.0)
    hr = np.sqrt(hu ** 2 + hv ** 2)
    hole = smoothstep(0.022, 0.010, hr); hole_rim = smoothstep(0.042, 0.020, hr) * (1.0 - hole)
    drip = np.zeros_like(hr)
    for k in range(1, 40):
        drip += np.roll(hole, -k, axis=0) * ((1.0 - k / 40.0) ** 2.0) * 0.3
    drip = clamp(drip) * smoothstep(0.2, 1.0, n01(n_v, 0.3)) * (0.3 + 0.7 * w)
    base = overlay(base, rustc, clamp(drip * 0.24 + hole_rim * 0.18))
    base = overlay(base, groove, hole * 0.85)
    crack = smoothstep(0.045, 0.008, np.abs(n_crack)) * smoothstep(0.1, 1.2, n_l + 0.4 * n_m) * (0.25 + 0.6 * w)
    base = overlay(base, groove, crack * 0.26)
    h = 0.55 + 0.045 * n_m + 0.02 * n_f + 0.05 * n_grain - 0.20 * bseam - 0.18 * pseam - 0.26 * hole - 0.05 * hole_rim - 0.09 * crack + 0.035 * speck
    metal = np.full((RES, RES), 0.02) + 0.08 * drip
    smooth = clamp(0.14 + 0.04 * n_m - 0.03 * damp - 0.03 * speck - 0.02 * crack + 0.03 * clean, 0.06, 0.30)
    return save_set(OUT, "M_BldConcrete", base, h, metal, smooth, clamp(1.0 - 0.20 * bseam - 0.18 * pseam - 0.16 * hole_rim), 2.2)


def tex_metal(P, sd):
    w = P["ware"]; clean = P["clean"]
    base_c = rgb(130, 136, 140); light = rgb(168, 174, 176); dark = rgb(94, 100, 104)
    rustc = rgb(114, 70, 44); grime = rgb(42, 46, 48); oil = rgb(54, 58, 60)
    n_l = fbm(sd + 61, 2.1); n_m = fbm(sd + 62, 1.5); n_f = fbm(sd + 63, 1.0, lo=24)
    brush = fbm(sd + 64, 1.2, ax=0.4, ay=9.0, lo=4); scr1 = fbm(sd + 65, 1.2, ax=0.6, ay=8.0, lo=6)
    n_dent = fbm(sd + 66, 2.2, lo=1, hi=10)
    base = np.empty((RES, RES, 3)); base[:] = base_c
    base *= (0.86 + 0.22 * n01(n_l, 0.14) + 0.10 * n01(brush, 0.25))[..., None]
    base = overlay(base, light, smoothstep(0.5, 1.8, brush) * 0.30)
    base = overlay(base, dark, smoothstep(0.5, 1.8, -brush) * 0.30)
    cv = np.abs(((v * 2.0 + 0.5) % 1.0) - 0.5) / 2.0 * 2.0
    seam = smoothstep(0.026, 0.005, cv); seam_edge = smoothstep(0.08, 0.025, cv) * (1.0 - seam)
    hu = np.abs((((u * 8.0 + 0.5) % 1.0) - 0.5) / 8.0 * 2.0)
    hr = np.sqrt(hu ** 2 + (cv - 0.055) ** 2)
    rivet = smoothstep(0.024, 0.010, hr); rivet_halo = smoothstep(0.05, 0.022, hr) * (1.0 - rivet)
    dirt = clamp(smoothstep(0.6, 1.8, n_m + 0.4 * n_l) * 0.7 + smoothstep(0.4, 1.6, -n_l) * 0.25) * (0.3 + 0.7 * w)
    base = overlay(base, grime, dirt * 0.32)
    base = overlay(base, oil, smoothstep(1.0, 2.0, n_l + 0.4 * n_m) * 0.18)
    rustm = clamp(smoothstep(1.25, 2.0, n_m + 0.6 * n_f) * 0.6 + smoothstep(0.8, 1.8, n_m) * seam_edge * 0.6 + rivet_halo * 0.4) * w
    base = overlay(base, rustc, rustm * 0.68)
    scr = smoothstep(1.8, 2.45, scr1) * 0.7
    base = overlay(base, light, scr * 0.45)
    base *= (1.0 - 0.34 * seam[..., None] - 0.14 * seam_edge[..., None] - 0.18 * rivet_halo[..., None])
    base += 0.06 * rivet[..., None]
    h = 0.55 - 0.30 * seam - 0.10 * seam_edge + 0.28 * rivet - 0.06 * rivet_halo + 0.05 * n_dent + 0.03 * brush + 0.02 * n_f - 0.12 * rustm
    metal = 0.56 - 0.34 * rustm - 0.20 * dirt + 0.04 * rivet
    smooth = clamp(0.32 + 0.06 * n01(brush, 0.18) - 0.20 * rustm - 0.16 * dirt - 0.06 * seam + 0.05 * scr + 0.04 * clean, 0.09, 0.52)
    return save_set(OUT, "M_BldMetal", base, h, clamp(metal, 0.08, 0.78), smooth, clamp(1.0 - 0.22 * seam - 0.16 * rivet_halo), 2.1)


def tex_dark(P, sd):
    w = P["ware"]
    base_c = rgb(46, 52, 58); light = rgb(70, 78, 84); edgec = rgb(110, 118, 124)
    rustc = rgb(90, 58, 38); dust = rgb(82, 82, 78); grime = rgb(26, 28, 32)
    n_l = fbm(sd + 71, 2.1); n_m = fbm(sd + 72, 1.5); n_f = fbm(sd + 73, 1.0, lo=24)
    brush = fbm(sd + 74, 1.2, ax=0.5, ay=8.0, lo=4)
    base = np.empty((RES, RES, 3)); base[:] = base_c
    base *= (0.88 + 0.20 * n01(n_l, 0.15) + 0.10 * n01(brush, 0.22))[..., None]
    base = overlay(base, light, smoothstep(0.4, 1.7, n_m) * 0.26)
    base = overlay(base, grime, smoothstep(0.5, 1.8, -n_l) * 0.26)
    wear = smoothstep(1.45, 2.1, n_m * 0.9 + n_f * 0.55) * (0.3 + 0.7 * w)
    base = overlay(base, edgec, wear * 0.70)
    scr = smoothstep(1.9, 2.5, fbm(sd + 75, 1.2, ax=0.6, ay=7.0, lo=8)) * 0.65 * (0.4 + 0.6 * w)
    base = overlay(base, edgec, scr * 0.50)
    dustm = smoothstep(0.3, 1.6, n_l + 0.4 * n_m) * 0.35 * (0.4 + 0.6 * w)
    base = overlay(base, dust, dustm * 0.40)
    rustm = clamp(smoothstep(1.4, 2.1, n_m + 0.5 * n_f) * 0.6) * w
    base = overlay(base, rustc, rustm * 0.65)
    h = 0.55 + 0.05 * n_m + 0.025 * n_f + 0.03 * brush - 0.14 * rustm + 0.05 * wear - 0.02 * dustm
    metal = 0.40 + 0.18 * wear + 0.10 * scr - 0.22 * rustm - 0.22 * dustm
    smooth = clamp(0.24 + 0.06 * n01(brush, 0.2) + 0.10 * wear + 0.08 * scr - 0.12 * rustm - 0.10 * dustm, 0.08, 0.50)
    return save_set(OUT, "M_BldDark", base, h, clamp(metal, 0.05, 0.9), smooth, None, 2.0)


def tex_glass(P, sd):
    clean = P["clean"]; w = P["ware"]
    base_c = rgb(40, 58, 68) if clean < 0.3 else rgb(48, 68, 80)
    light = rgb(78, 100, 112) if clean < 0.3 else rgb(96, 122, 136)
    dark = rgb(24, 36, 44); grime = rgb(62, 68, 70)
    n_l = fbm(sd + 81, 2.2); n_m = fbm(sd + 82, 1.6); n_f = fbm(sd + 83, 1.0, lo=24)
    n_v = fbm(sd + 84, 1.8, ax=5.0, ay=0.55, lo=2); n_wave = fbm(sd + 85, 2.6, lo=1, hi=6)
    base = np.empty((RES, RES, 3)); base[:] = base_c
    base *= (0.88 + 0.20 * n01(n_l, 0.16))[..., None]
    base = overlay(base, light, smoothstep(0.3, 1.7, n_l * 0.6 + n_wave * 0.7) * 0.28)
    base = overlay(base, dark, smoothstep(0.4, 1.8, -n_l * 0.6 + n_wave * 0.5) * 0.26)
    dirt = clamp(smoothstep(0.6, 1.8, n_v + 0.3 * n_m) * 0.6 + smoothstep(1.4, 2.2, n_m) * 0.25) * (0.3 + 0.7 * w)
    base = overlay(base, grime, dirt * 0.18)
    sheen = 0.5 + 0.5 * np.sin(2.0 * np.pi * (u * 2.0 + v * 2.0))
    base = overlay(base, light, clamp(sheen ** 3 * 0.30) * (1.0 - dirt * 0.6) * 0.30)
    base = overlay(base, light, smoothstep(1.9, 2.4, n_f) * 0.25)
    h = 0.55 + 0.055 * n_wave + 0.008 * n_l - 0.015 * dirt
    metal = 0.06 + 0.04 * smoothstep(1.8, 2.4, n_f)
    smooth = clamp(0.60 - 0.12 * dirt + 0.03 * n_l, 0.40, 0.68)
    return save_set(OUT, "M_BldGlass", base, h, metal, smooth, None, 1.0)


def tex_wood(P, sd):
    w = P["ware"]
    base_c = rgb(140, 108, 70); light = rgb(176, 142, 96); dark = rgb(92, 64, 40); gap = rgb(38, 28, 18)
    dust = rgb(130, 116, 94); nail = rgb(58, 56, 54)
    NV = 4
    cv = np.abs(((v * NV + 0.5) % 1.0) - 0.5) / NV * 2.0
    gapm = smoothstep(0.022, 0.004, cv); gapedge = smoothstep(0.08, 0.025, cv) * (1.0 - gapm)
    grain = fbm(sd + 91, 1.5, ax=0.35, ay=11.0, lo=3); grain2 = fbm(sd + 92, 1.2, ax=0.6, ay=14.0, lo=10)
    n_l = fbm(sd + 93, 2.1); n_m = fbm(sd + 94, 1.5)
    rng = np.random.default_rng(sd + 910)
    tab = rng.normal(0, 0.07, NV)[np.floor(v * NV).astype(int) % NV]
    base = np.empty((RES, RES, 3)); base[:] = base_c
    base *= (0.84 + 0.20 * n01(n_l, 0.15) + 0.13 * n01(grain, 0.22) + tab)[..., None]
    base = overlay(base, light, smoothstep(0.3, 1.6, grain) * 0.32)
    base = overlay(base, dark, smoothstep(0.3, 1.7, -grain) * 0.32)
    base = overlay(base, dark, smoothstep(1.4, 2.1, grain2) * 0.26)
    for (kx, ky, kr) in ((0.23, 0.34, 0.048), (0.71, 0.66, 0.038), (0.52, 0.12, 0.032)):
        dx = np.minimum(np.abs(u - kx), 1.0 - np.abs(u - kx)) * 2.0
        dy = np.minimum(np.abs(v - ky), 1.0 - np.abs(v - ky)) * 2.0
        r = np.sqrt(dx * dx + (dy * 1.6) ** 2)
        base = overlay(base, dark, smoothstep(kr, kr * 0.35, r) * 0.78)
    hu = np.abs((((u * 2.0 + 0.5) % 1.0) - 0.5) / 2.0 * 2.0)
    nailm = smoothstep(0.016, 0.007, np.sqrt(hu ** 2 + (cv - 0.14) ** 2))
    base = overlay(base, nail, nailm * 0.85)
    weath = smoothstep(0.4, 1.7, n_m + 0.4 * grain) * 0.4
    base = overlay(base, dust, weath * 0.32)
    base *= (1.0 - 0.50 * gapm[..., None] - 0.12 * gapedge[..., None])
    h = 0.55 + 0.05 * grain + 0.025 * grain2 + 0.03 * n_m - 0.40 * gapm - 0.13 * gapedge + 0.14 * nailm
    metal = 0.0 + 0.70 * nailm
    smooth = clamp(0.20 + 0.04 * n01(grain, 0.2) - 0.08 * weath + 0.08 * nailm, 0.06, 0.48)
    return save_set(OUT, "M_BldWood", base, h, metal, smooth, clamp(1.0 - 0.32 * gapm - 0.14 * gapedge), 2.4)


def main():
    t0 = datetime.datetime.now()
    manifest = {"task": "GR-P0-03 R2 PBR textures", "resolution": RES, "tile_m": 2.0,
                "generated": t0.isoformat(timespec="seconds"), "variants": {}}
    for vi, var in enumerate(("V14", "V15A", "V15B")):
        global OUT, OUTDIR
        OUT = os.path.join(ROOT_OUT, var)
        os.makedirs(OUT, exist_ok=True)
        P = PAL[var]
        sd = 1000 + vi * 100
        stats = []
        seq = [("body", "Blue", lambda: tex_body(P, "Blue", sd), "M_BldBody_Blue"),
               ("body", "Red", lambda: tex_body(P, "Red", sd), "M_BldBody_Red"),
               ("roof", "Blue", lambda: tex_roof(P, "Blue", sd), "M_BldRoof_Blue"),
               ("roof", "Red", lambda: tex_roof(P, "Red", sd), "M_BldRoof_Red"),
               ("stripe", "Blue", lambda: tex_stripe(P, "Blue", sd), "M_BldStripe_Blue"),
               ("stripe", "Red", lambda: tex_stripe(P, "Red", sd), "M_BldStripe_Red"),
               ("concrete", "-", lambda: tex_concrete(P, sd), "M_BldConcrete"),
               ("metal", "-", lambda: tex_metal(P, sd), "M_BldMetal"),
               ("dark", "-", lambda: tex_dark(P, sd), "M_BldDark"),
               ("glass", "-", lambda: tex_glass(P, sd), "M_BldGlass"),
               ("wood", "-", lambda: tex_wood(P, sd), "M_BldWood")]
        for _, _, fn, name in seq:
            b = fn()
            stats.append({"set": name, "baseMean": [round(float(x), 4) for x in b.reshape(-1, 3).mean(axis=0)],
                          "baseStd": [round(float(x), 4) for x in b.reshape(-1, 3).std(axis=0)]})
        manifest["variants"][var] = {"palette": {k: v for k, v in P.items() if isinstance(v, (int, float))},
                                     "hazard": P["hazard"], "sets": stats}
        print("TEX_VARIANT_DONE", var, len(stats), "sets")
    with open(os.path.join(ROOT_OUT, "r2_texture_manifest.json"), "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=2, ensure_ascii=False)
    print("TEX_ALL_DONE", round((datetime.datetime.now() - t0).total_seconds(), 1), "s")


if __name__ == "__main__":
    main()