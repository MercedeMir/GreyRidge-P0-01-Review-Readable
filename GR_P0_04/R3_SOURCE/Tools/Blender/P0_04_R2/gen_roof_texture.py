# -*- coding: utf-8 -*-
"""GR-P0-04: weathered roof tile texture (512px seamless, numpy only) for battlefield village houses."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import numpy as np
from gen_r2_textures import RES, u, v, fbm, n01, clamp, smoothstep, rgb, overlay, mix, write_png, normal_from_height

OUT = os.path.join(HERE, "battlefield_textures")
os.makedirs(OUT, exist_ok=True)

COLS, ROWS = 8.0, 10.0
ri = np.floor(v * ROWS)
u2 = (u + 0.5 * (ri % 2.0) / COLS) % 1.0
ci = np.floor(u2 * COLS)
fu = (u2 * COLS) % 1.0
fv = (v * ROWS) % 1.0

# per-tile deterministic variation
h = np.sin((ri * 12.9898 + ci * 78.233)) * 43758.5453
h = h - np.floor(h)
n_l = fbm(8201, 2.1)
n_f = fbm(8202, 1.1, lo=18)

base = np.empty((RES, RES, 3)); base[:] = rgb(78, 82, 88)
tile_tone = 0.80 + 0.36 * h + 0.10 * n01(n_l, 0.22)
base *= tile_tone[..., None]
# weathered brown / moss tinted tiles
base = overlay(base, rgb(104, 88, 76), smoothstep(0.72, 0.92, h) * 0.62)
base = overlay(base, rgb(66, 82, 70), smoothstep(0.55, 0.95, n01(n_l, 0.22)) * smoothstep(0.35, 0.95, fv) * 0.28)
# shadowed tile gaps (vertical joints + horizontal laps)
gap_u = np.minimum(fu, 1.0 - fu)
gap_v = np.minimum(fv, 1.0 - fv)
seam = np.maximum(smoothstep(0.075, 0.015, gap_u), smoothstep(0.085, 0.02, gap_v))
base *= (1.0 - 0.52 * seam)[..., None]
# top highlight on each tile lower edge (overlap lip)
lip = smoothstep(0.70, 0.92, fv) * (1.0 - smoothstep(0.92, 0.99, fv))
base = overlay(base, rgb(128, 130, 132), lip * 0.22)
# fine grain + rain streaks
streak = fbm(8203, 1.8, ax=0.45, ay=1.4)
base *= (0.94 + 0.12 * n01(streak, 0.25) + 0.05 * n_f)[..., None]
rng = np.random.default_rng(8204)
base = np.clip(base + rng.normal(0, 0.012, (RES, RES, 1)), 0.0, 1.0)

height = 0.55 + 0.30 * fv - 0.55 * seam + 0.08 * (h - 0.5) + 0.04 * n_f
nrm = normal_from_height(height, 2.4)

write_png(os.path.join(OUT, "Tex_RoofTiles.png"), base)
write_png(os.path.join(OUT, "Tex_RoofTiles_Normal.png"), nrm)

# copy to Resources
proj = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
res_dir = os.path.join(proj, "Assets", "_Project", "Resources", "P1Battlefield")
os.makedirs(res_dir, exist_ok=True)
import shutil
for fn in ("Tex_RoofTiles.png", "Tex_RoofTiles_Normal.png"):
    shutil.copyfile(os.path.join(OUT, fn), os.path.join(res_dir, fn))
print("ROOF_TEX_OK", base.shape, float(base.mean()), float(nrm.mean()))