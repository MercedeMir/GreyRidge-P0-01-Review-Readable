# -*- coding: utf-8 -*-
"""GR-P0-04: battlefield surface detail textures (512px seamless, numpy only).
Outputs to Tools/Blender/P0_04_R2/battlefield_textures/; copied into Resources/P1Battlefield/.
Run with Blender Python (numpy available).
"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import numpy as np
from gen_r2_textures import RES, u, v, fbm, n01, clamp, smoothstep, rgb, overlay, mix, write_png, normal_from_height

OUT = os.path.join(HERE, "battlefield_textures")
os.makedirs(OUT, exist_ok=True)


def tex_road(sd=7101):
    n_l = fbm(sd + 1, 2.15)
    n_m = fbm(sd + 2, 1.5)
    n_f = fbm(sd + 3, 0.9, lo=24)
    n_g = fbm(sd + 4, 0.6, lo=45)
    base = np.empty((RES, RES, 3)); base[:] = rgb(104, 91, 74)
    lum = 0.86 + 0.22 * n01(n_l, 0.17) + 0.070 * n01(n_m, 0.22) + 0.045 * n01(n_g, 0.25)
    base *= lum[..., None]
    # damp dark soil patches and dry dusty crowns
    base = overlay(base, rgb(64, 55, 46), smoothstep(0.35, 1.65, n_m * 0.7 + n_l * 0.4) * 0.52)
    base = overlay(base, rgb(156, 139, 111), smoothstep(0.45, 1.75, -n_m + 0.4 * n_l) * 0.40)
    # wheel-compacted subtle longitudinal bands along U (non-directional enough with soft variation)
    band = 0.5 + 0.5 * np.cos(2.0 * np.pi * (v * 2.0 + 0.12))
    base *= (0.955 + 0.045 * band)[..., None]
    # scattered pale pebbles / dark clods
    peb = smoothstep(1.55, 2.05, n_f + 0.45 * n_g)
    peb_shadow = smoothstep(1.25, 1.75, n_f + 0.45 * n_g) * (1.0 - peb)
    base = overlay(base, rgb(162, 152, 134), peb * 0.62)
    base = overlay(base, rgb(52, 46, 40), peb_shadow * 0.38)
    base = overlay(base, rgb(48, 42, 37), smoothstep(1.55, 2.05, -n_f - 0.35 * n_g) * 0.36)
    # fine grit
    rng = np.random.default_rng(sd + 9)
    grain = rng.normal(0, 0.018, (RES, RES))[..., None]
    base = clamp(base + grain)
    h = 0.50 + 0.05 * n_m + 0.035 * n_f + 0.16 * peb + 0.05 * n_g - 0.08 * peb_shadow
    write_png(os.path.join(OUT, "Tex_RoadDirt.png"), base)
    write_png(os.path.join(OUT, "Tex_RoadDirt_Normal.png"), normal_from_height(clamp(h), 2.4))


def tex_plaza(sd=7202):
    # periodic jittered Worley cells -> worn irregular flagstones with mossy joints
    G = 5
    rng = np.random.default_rng(sd)
    jx = (np.arange(G)[None, :] + rng.uniform(-0.32, 0.32, (G, G))) / G
    jy = (np.arange(G)[:, None] + rng.uniform(-0.32, 0.32, (G, G))) / G
    d1 = np.full((RES, RES), 9.0); d2 = np.full((RES, RES), 9.0); cid = np.zeros((RES, RES), dtype=int)
    for j in range(G):
        for i in range(G):
            cx = jx[j, i]; cy = jy[j, i]
            dx = np.abs(u - cx); dx = np.minimum(dx, 1.0 - dx)
            dy = np.abs(v - cy); dy = np.minimum(dy, 1.0 - dy)
            d = np.sqrt(dx * dx + dy * dy)
            closer = d < d1
            d2 = np.where(closer, d1, np.minimum(d2, d))
            cid = np.where(closer, j * G + i, cid)
            d1 = np.where(closer, d, d1)
    edge = d2 - d1
    joint = smoothstep(0.030, 0.010, edge)
    n_l = fbm(sd + 1, 2.2); n_m = fbm(sd + 2, 1.5); n_f = fbm(sd + 3, 0.95, lo=22)
    cell_tone = rng.normal(0, 0.075, G * G)[cid]
    cell_tint = rng.normal(0, 0.035, G * G)[cid]
    base = np.empty((RES, RES, 3)); base[:] = rgb(124, 116, 102)
    base *= (1.0 + cell_tone + 0.12 * (n01(n_l, 0.16) - 0.5) + 0.06 * (n01(n_m, 0.2) - 0.5))[..., None]
    base[..., 0] += cell_tint * 0.55; base[..., 2] -= cell_tint * 0.35
    # slab wear, stains, dark damp; joints with moss/dirt
    base = overlay(base, rgb(86, 82, 72), smoothstep(0.4, 1.6, n_m * 0.8 + n_l * 0.3) * 0.42)
    base = overlay(base, rgb(168, 158, 138), smoothstep(0.5, 1.7, -n_m + 0.4 * n_l) * 0.34)
    base = overlay(base, rgb(76, 45, 34), smoothstep(1.55, 2.1, n_f + 0.4 * n_m) * 0.35)   # iron/rust flecks
    base = overlay(base, rgb(52, 58, 38), joint * (0.55 + 0.25 * smoothstep(0.3, 1.5, n_l)))
    base *= (1.0 - 0.30 * joint)[..., None]
    # cracks across a few slabs
    crack = smoothstep(0.014, 0.002, np.abs(n_f * 0.05 + 0.035 * np.sin(u * 22.0 + v * 11.0))) * 0.10
    base *= (1.0 - crack)[..., None]
    h = 0.58 - 0.46 * joint + 0.03 * n_m + 0.025 * n_f
    write_png(os.path.join(OUT, "Tex_PlazaSlabs.png"), clamp(base))
    write_png(os.path.join(OUT, "Tex_PlazaSlabs_Normal.png"), normal_from_height(clamp(h), 2.8))


def tex_concrete(sd=7303):
    n_l = fbm(sd + 1, 2.2); n_m = fbm(sd + 2, 1.55); n_f = fbm(sd + 3, 0.9, lo=24)
    n_v = fbm(sd + 4, 1.9, ax=5.0, ay=0.55, lo=2)
    su = np.abs(((u * 2.0 + 0.5) % 1.0) - 0.5) * 2.0
    sv = np.abs(((v * 2.0 + 0.5) % 1.0) - 0.5) * 2.0
    seam = smoothstep(0.016, 0.004, su) + smoothstep(0.016, 0.004, sv)
    seam_edge = smoothstep(0.10, 0.035, su) * (1.0 - smoothstep(0.016, 0.004, su)) + smoothstep(0.10, 0.035, sv) * (1.0 - smoothstep(0.016, 0.004, sv))
    base = np.empty((RES, RES, 3)); base[:] = rgb(138, 134, 124)
    base *= (0.88 + 0.20 * n01(n_l, 0.16) + 0.08 * n01(n_m, 0.2) + 0.04 * n01(n_f, 0.24))[..., None]
    base = overlay(base, rgb(96, 94, 88), smoothstep(0.40, 1.7, n_m + 0.4 * n_v) * 0.45)
    base = overlay(base, rgb(170, 165, 152), smoothstep(0.5, 1.8, -n_m + 0.3 * n_l) * 0.36)
    dirt = smoothstep(0.5, 1.9, n_v) * 0.65 + seam_edge * 0.65 + seam * 0.7
    base = overlay(base, rgb(74, 70, 60), clamp(dirt) * 0.46)
    # vertical damp streaks
    streak = smoothstep(0.65, 1.8, n_v * (0.6 + 0.4 * np.cos(2 * np.pi * u * 7.0))) * 0.18
    base *= (1.0 - streak[..., None])
    base *= (1.0 - 0.34 * clamp(seam)[..., None])
    h = 0.56 - 0.38 * seam + 0.04 * n_m + 0.025 * n_f
    write_png(os.path.join(OUT, "Tex_ConcreteStain.png"), clamp(base))
    write_png(os.path.join(OUT, "Tex_ConcreteStain_Normal.png"), normal_from_height(clamp(h), 2.6))


if __name__ == "__main__":
    tex_road(); tex_plaza(); tex_concrete()
    print("BF_TEX_DONE", sorted(os.listdir(OUT)))