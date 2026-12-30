"""GR-DEV-01-R6-ART-REWORK-02 — bake a photoreal 88m x 74m golden-sample ground material set
from CC0 Poly Haven 2K photo textures, using a hand-authored world-space terrain layout:
natural meadow/soil/leaf-litter mosaic, forest floor, rock dust halo, worn house yard, blast scorch/crater,
gravel factory yard with oil stains, driveway, and a rutted dirt road with muddy tracks and grass centre strip.
Outputs: albedo / normal(GL) / ARM (R=AO,G=Roughness,B=Metallic) + metadata. No AI imagery.
World rect: x in [-16, 72], z in [-22, 52]. PNG top row = world z max.
"""
import os, json, math
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter

ROOT = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets"
SRC = os.path.join(ROOT, "polyhaven_tex")
OUT = os.path.join(ROOT, "unity_export", "ground")
os.makedirs(OUT, exist_ok=True)
X0, Z0, W_M, H_M = -16.0, -22.0, 88.0, 74.0
X1, Z1 = X0 + W_M, Z0 + H_M
W, H = 4096, int(round(4096 * H_M / W_M))  # 4096 x 3444
PX = W / W_M
print("bake res", W, H, "px/m", round(PX, 2), flush=True)

def sm(e0, e1, x):
    t = np.clip((x - e0) / (e1 - e0 + 1e-9), 0.0, 1.0)
    return t * t * (3 - 2 * t)

def norm01(a):
    lo, hi = np.quantile(a, 0.005), np.quantile(a, 0.995)
    return np.clip((a - lo) / (hi - lo + 1e-9), 0.0, 1.0).astype(np.float32)

rng = np.random.default_rng(20261230)
def noise_field(sigma_px):
    n = gaussian_filter(rng.standard_normal((H, W)).astype(np.float32), sigma=sigma_px, mode="reflect")
    return norm01(n)

print("noise fields...", flush=True)
NB = noise_field(155)   # ~4.4m
NB2 = noise_field(88)   # ~2.5m
NM = noise_field(32)    # ~0.9m
NM2 = noise_field(17)   # ~0.5m
NS = noise_field(6.5)   # ~0.19m
NF = noise_field(2.2)   # ~6cm
xs = X0 + (np.arange(W, dtype=np.float32) + 0.5) / PX
zs = Z1 - (np.arange(H, dtype=np.float32) + 0.5) / PX
X, Z = np.meshgrid(xs, zs)

def load_layer(asset, grade=(1.0, 1.0, 1.0), sat=1.0, contrast=1.0, bright=1.0):
    def P(key):
        p = os.path.join(SRC, asset, f"{asset}_{key}_2k.jpg")
        if not os.path.exists(p): raise FileNotFoundError(p)
        return Image.open(p).convert("RGB")
    alb = P("Diffuse")
    a = np.asarray(alb).astype(np.float32) / 255.0
    lum = a[..., 0:1] * 0.299 + a[..., 1:2] * 0.587 + a[..., 2:3] * 0.114
    a = lum + (a - lum) * sat
    a = (a - 0.5) * contrast + 0.5
    a = np.clip(a, 0, 1) * np.array(grade, dtype=np.float32) * bright
    alb = Image.fromarray((np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8))
    return {"alb": alb, "nor": P("nor_gl"), "arm": P("arm")}

print("loading & grading layers...", flush=True)
L = {
    "grass_a": load_layer("grass_ground", grade=(0.82, 1.06, 0.90), sat=1.10, contrast=1.06, bright=1.08),
    "grass_b": load_layer("grass_path_2", grade=(0.81, 0.99, 0.84), sat=1.05, contrast=1.0, bright=1.00),
    "moss":    load_layer("aerial_grass_rock", grade=(0.84, 1.02, 0.86), sat=0.95, contrast=1.0, bright=1.00),
    "sparse":  load_layer("sparse_grass", grade=(1.18, 1.12, 0.96), sat=0.90, contrast=0.95, bright=1.25),
    "worn":    load_layer("grass_path_3", grade=(1.00, 1.02, 0.90), sat=1.00, contrast=1.0, bright=1.10),
    "forest":  load_layer("forest_floor", grade=(0.86, 0.90, 0.82), sat=0.88, contrast=1.0, bright=0.90),
    "dry":     load_layer("dry_ground_01", grade=(1.00, 0.97, 0.90), sat=0.75, contrast=1.02, bright=1.00),
    "mud":     load_layer("brown_mud_leaves_01", grade=(0.95, 0.92, 0.86), sat=0.80, contrast=1.0, bright=1.04),
    "soil":    load_layer("farm_soil", grade=(1.00, 0.96, 0.90), sat=0.80, contrast=1.0, bright=1.28),
    "mudfield": load_layer("dry_mud_field_001", grade=(1.00, 0.97, 0.90), sat=0.75, contrast=1.0, bright=1.10),
    "stony":   load_layer("stony_dirt_path", grade=(1.05, 1.00, 0.92), sat=0.75, contrast=1.0, bright=1.28),
    "gravel":  load_layer("gravel_road", grade=(1.00, 0.98, 0.92), sat=0.68, contrast=1.0, bright=1.02),
    "tracks":  load_layer("muddy_tracks", grade=(0.95, 0.92, 0.86), sat=0.80, contrast=1.0, bright=1.02),
    "concrete": load_layer("concrete_floor_worn_001", grade=(1.00, 1.00, 0.98), sat=0.55, contrast=1.0, bright=1.06),
}

def tile_rgb(pil, period, phase=(0.0, 0.0)):
    tp = max(8, int(round(period * PX)))
    arr = np.asarray(pil.resize((tp, tp), Image.LANCZOS)).astype(np.float32) / 255.0
    ix = (np.arange(W, dtype=np.int32) + int(round(phase[0] * tp))) % tp
    iy = (np.arange(H, dtype=np.int32) + int(round(phase[1] * tp))) % tp
    return arr[iy[:, None], ix[None, :]]

def layer_rgb(name, period=7.2, period2=19.5, mix2=0.32, phase_a=(0.0, 0.0), phase_b=(0.37, 0.61)):
    a = tile_rgb(L[name]["alb"], period, phase_a)
    if mix2 > 0:
        a = a * (1 - mix2) + tile_rgb(L[name]["alb"], period2, phase_b) * mix2
    return a

# ---------------- geometry helpers ----------------
def polyline_dist(points):
    pts = np.array(points, dtype=np.float32)
    seglen = np.sqrt(((pts[1:] - pts[:-1]) ** 2).sum(axis=1))
    cum = np.concatenate([[0], np.cumsum(seglen)])
    total = cum[-1]
    best_d = np.full((H, W), 1e9, dtype=np.float32)
    best_v = np.zeros((H, W), dtype=np.float32)
    best_s = np.zeros((H, W), dtype=np.float32)
    for i in range(len(pts) - 1):
        ax, az = pts[i]; bx, bz = pts[i + 1]
        dx, dz = bx - ax, bz - az
        l2 = dx * dx + dz * dz + 1e-9
        t = np.clip(((X - ax) * dx + (Z - az) * dz) / l2, 0.0, 1.0)
        px = ax + t * dx; pz = az + t * dz
        ddx = X - px; ddz = Z - pz
        d = np.sqrt(ddx * ddx + ddz * ddz)
        cross = dx * (Z - pz) - dz * (X - px)
        v = cross / math.sqrt(l2)
        closer = d < best_d
        best_d[closer] = d[closer]; best_v[closer] = v[closer]
        best_s[closer] = ((cum[i] + t[closer] * seglen[i]) / total).astype(np.float32)
    return best_d, best_v, best_s

def box_dist(cx, cz, hx, hz, yaw_deg=0.0):
    a = math.radians(yaw_deg)
    ca, sa = math.cos(a), math.sin(a)
    dx = X - cx; dz = Z - cz
    lx = dx * ca - dz * sa; lz = dx * sa + dz * ca
    qx = np.abs(lx) - hx; qz = np.abs(lz) - hz
    return np.sqrt(np.maximum(qx, 0) ** 2 + np.maximum(qz, 0) ** 2) + np.minimum(np.maximum(qx, qz), 0)

ROAD = [(-18.0, 21.2), (-6.0, 20.6), (5.0, 21.4), (15.5, 22.5), (24.5, 22.0), (33.5, 21.0), (43.0, 22.2),
        (53.0, 23.4), (63.0, 22.8), (74.0, 23.8)]
DRIVEWAY = [(37.8, 21.4), (38.1, 25.0), (37.6, 28.6), (37.9, 34.0)]
HOUSE_PATH = [(15.35, 16.1), (15.55, 18.3), (16.1, 20.2), (16.25, 21.8)]
RUIN_PATH = [(29.0, 15.4), (28.5, 18.0), (26.5, 20.2), (25.0, 21.9)]
print("layout distances...", flush=True)
ROAD_D, ROAD_V, ROAD_S = polyline_dist(ROAD)
DRIVE_D, DRIVE_V, DRIVE_S = polyline_dist(DRIVEWAY)
HPATH_D, _, _ = polyline_dist(HOUSE_PATH)
RPATH_D, _, _ = polyline_dist(RUIN_PATH)
HOUSE_X, HOUSE_Z, HOUSE_YAW = 15.5, 11.0, 8.0
HOUSE_BOX = box_dist(HOUSE_X, HOUSE_Z, 4.45, 3.55, HOUSE_YAW)   # actual masonry footprint (9.2 x 7.2 minus corners)
RUIN_X, RUIN_Z = 29.2, 11.8
RUIN_R = np.sqrt((X - RUIN_X) ** 2 + ((Z - RUIN_Z) * 1.18) ** 2)
CR_X, CR_Z, CR_R = 32.85, 16.35, 1.75
CR_D = np.sqrt((X - CR_X) ** 2 + (Z - CR_Z) ** 2)
ROCK_X, ROCK_Z = 42.0, 8.8
ROCK_R = np.sqrt(((X - ROCK_X) * 0.85) ** 2 + ((Z - ROCK_Z) * 1.05) ** 2)
TREE_X, TREE_Z = 46.8, 15.8
FACT_X, FACT_Z = 37.8, 31.0
FACT_D = box_dist(FACT_X, FACT_Z, 4.15, 2.85, 0.0)
YARD_D = box_dist(FACT_X, 31.6, 7.4, 5.8, 0.0)

# tree belts / cluster (must match P1GoldSampleR2.cs)
def forest_mask():
    m = np.zeros((H, W), dtype=np.float32)
    m = np.maximum(m, sm(-2.0, -9.5, Z + 2.0 * (NM - 0.5) + 1.1 * (NB2 - 0.5)))
    m = np.maximum(m, sm(2.5, -5.5, X + 1.8 * (NM - 0.5) + 0.9 * (NB2 - 0.5)))
    m = np.maximum(m, sm(55.0, 61.0, X + 2.0 * (NM - 0.5) + 1.0 * (NB2 - 0.5)))
    m = np.maximum(m, sm(44.5, 47.5, Z + 1.8 * (NM - 0.5)) * sm(45.5, 38.5, X + 1.5 * (NB2 - 0.5)))
    dcl = np.sqrt((X - TREE_X) ** 2 + (Z - TREE_Z) ** 2)
    m = np.maximum(m, sm(10.5, 5.8, dcl + 2.2 * (NM - 0.5) + 1.1 * (NB2 - 0.5)))
    return np.clip(m, 0, 1)
FOREST = forest_mask()

# ---------------- meadow mosaic weights ----------------
print("meadow mosaic...", flush=True)
def norm_score(s):
    s = (s - np.quantile(s, 0.02)) / (np.quantile(s, 0.98) - np.quantile(s, 0.02) + 1e-6)
    return np.clip(s, 0, 1)

scores = np.stack([
    0.50 + 0.75 * (NB - 0.5) + 0.35 * (NM - 0.5) + 0.15 * (NM2 - 0.5),          # short turf
    0.42 + 0.55 * (NB2 - 0.5) + 0.45 * (NM2 - 0.5) + 0.25 * (NS - 0.5),         # lighter patchy grass
    0.35 + 0.60 * (1 - NB2) + 0.35 * (NM - 0.5) + 0.20 * (NS - 0.5),            # mossy rough
    0.25 + 0.65 * (1 - NB) + 0.30 * (NM2 - 0.5) - 0.15 * (NM - 0.5),            # dry/warm sparse
], axis=0)
scores = np.stack([norm_score(s) for s in scores], axis=0) * 2.3
ew = np.exp(scores - scores.max(axis=0, keepdims=True)); ew /= ew.sum(axis=0, keepdims=True)
w_ga, w_gb, w_moss, w_sp = ew[0], ew[1], ew[2], ew[3]
alb = (layer_rgb("grass_a", 7.6, 21.5, 0.34, (0.00, 0.00), (0.37, 0.61)) * w_ga[..., None]
       + layer_rgb("grass_b", 6.6, 18.5, 0.34, (0.21, 0.33), (0.63, 0.17)) * w_gb[..., None]
       + layer_rgb("moss", 8.8, 25.0, 0.30, (0.44, 0.52), (0.11, 0.79)) * w_moss[..., None]
       + layer_rgb("sparse", 5.8, 16.0, 0.30, (0.72, 0.06), (0.29, 0.48)) * w_sp[..., None]).astype(np.float32)

print("dbg meadow weights", [float(w.mean()) for w in (w_ga, w_gb, w_moss, w_sp)], "at55", [float(w[1641, 733]) for w in (w_ga, w_gb, w_moss, w_sp)])
def dbg(tag):
    r, c = 1641, 733
    print("DBG", tag, "alb55", (alb[r, c] * 255).round(1), "forest", round(float(FOREST[r, c]), 2), "bare", round(float(bare[r, c]), 2) if 'bare' in globals() else None)
dbg("init")
# scattered natural bare/worn soil patches in the meadow (grass <-> soil transitions without hard borders)
patch_n = NB2 * 0.50 + NM * 0.34 + NM2 * 0.16
bare = sm(0.70, 0.88, patch_n + 0.10 * (NS - 0.5)) * sm(0.58, 0.32, NB) * (1 - 0.8 * FOREST)
bare_col = layer_rgb("worn", 6.2, 17.5, 0.30, (0.14, 0.42), (0.58, 0.18)) * 0.50 + layer_rgb("dry", 6.8, 19.0, 0.32, (0.33, 0.12), (0.79, 0.55)) * 0.35 + layer_rgb("soil", 6.0, 16.5, 0.30, (0.55, 0.27), (0.13, 0.69)) * 0.15
alb = alb * (1 - 0.55 * bare[..., None]) + bare_col * (0.55 * bare[..., None])
dbg("bare")

# forest floor leaf litter under trees
f_alb = (layer_rgb("forest", 6.8, 19.5, 0.34, (0.22, 0.44), (0.71, 0.13)) * 0.58
         + layer_rgb("mud", 6.2, 18.0, 0.34, (0.52, 0.31), (0.19, 0.77)) * 0.24
         + layer_rgb("worn", 5.8, 16.0, 0.30, (0.61, 0.21), (0.31, 0.83)) * 0.18)
alb = alb * (1 - 0.78 * FOREST[..., None]) + f_alb * (0.78 * FOREST[..., None])
alb *= (0.84 + 0.16 * (1 - FOREST))[..., None]
dbg("forest")

# reusable material composites
dry_alb = layer_rgb("dry", 6.4, 18.5, 0.34, (0.13, 0.27), (0.57, 0.73))
mud_alb = layer_rgb("mud", 6.2, 17.5, 0.34, (0.41, 0.07), (0.83, 0.49))
soil_alb = layer_rgb("soil", 6.0, 16.5, 0.32, (0.55, 0.27), (0.13, 0.69))
mf_alb = layer_rgb("mudfield", 6.8, 18.0, 0.32, (0.44, 0.37), (0.17, 0.77))
stony_alb = layer_rgb("stony", 5.6, 16.5, 0.30, (0.31, 0.66), (0.73, 0.19))
gravel_alb = layer_rgb("gravel", 5.2, 15.0, 0.30, (0.17, 0.49), (0.61, 0.23))
tracks_alb = layer_rgb("tracks", 5.2, 14.0, 0.28, (0.07, 0.81), (0.47, 0.29))
worn_alb = layer_rgb("worn", 5.8, 16.0, 0.30, (0.61, 0.21), (0.31, 0.83))
conc_alb = layer_rgb("concrete", 5.0, 15.0, 0.25, (0.23, 0.11), (0.67, 0.43))

# 1) rock dust / gravel halo around rock cluster
rock_halo = sm(6.2, 2.4, ROCK_R + 2.6 * (NM - 0.5) + 1.2 * (NM2 - 0.5))
rock_core = sm(3.3, 0.6, ROCK_R + 1.5 * (NM2 - 0.5))
rock_mix = np.clip(rock_halo * (0.42 + 0.24 * NM) + rock_core * 0.32, 0, 0.86)
rock_col = mf_alb * 0.30 + stony_alb * 0.26 + gravel_alb * 0.24 + dry_alb * 0.20
alb = alb * (1 - rock_mix[..., None]) + rock_col * rock_mix[..., None]
# edging around rock halo: scattered worn grass
rock_edge = sm(7.6, 5.4, ROCK_R + 2.2 * (NM - 0.5)) * (1 - sm(5.6, 3.6, ROCK_R))
alb = alb * (1 - 0.28 * rock_edge[..., None]) + worn_alb * (0.28 * rock_edge[..., None])

# 2) house yard: organically worn soil around footprint, damp foundation band, paths
h_oval = np.sqrt(((X - HOUSE_X) / 7.2) ** 2 + ((Z - HOUSE_Z) / 5.6) ** 2)
h_wear = sm(1.05, 0.52, h_oval + 0.24 * (NM - 0.5) + 0.11 * (NM2 - 0.5))
h_wear *= (0.68 + 0.26 * NB2)
h_col = soil_alb * 0.34 + dry_alb * 0.30 + mud_alb * 0.20 + mf_alb * 0.16
alb = alb * (1 - 0.72 * h_wear[..., None]) + h_col * (0.72 * h_wear[..., None])
dbg("house")
# footprint-hugging runoff / splash zone (soft irregular band, no speckle)
splash = sm(1.45, 0.05, HOUSE_BOX + 0.55 * (NM - 0.5) + 0.25 * (NM2 - 0.5)) * (0.55 + 0.35 * NM2)
alb = alb * (1 - 0.40 * splash[..., None]) + (soil_alb * 0.55 + mud_alb * 0.45) * (0.40 * splash[..., None])
alb *= (1 - 0.12 * splash)[..., None]

def path_masks(dist, base_w):
    ww = base_w + 0.34 * (NM - 0.5) + 0.20 * (NS - 0.5)
    core = sm(ww, ww * 0.42, dist + 0.0)
    shoulder = sm(ww * 2.5, ww * 0.95, dist + 0.75 * (NM - 0.5) + 0.3 * (NM2 - 0.5))
    return core, shoulder

# house -> road path
p_m, p_sh = path_masks(HPATH_D, 0.80)
p_col = mf_alb * 0.44 + dry_alb * 0.24 + conc_alb * 0.10 + stony_alb * 0.22
alb = alb * (1 - 0.42 * p_sh[..., None]) + (worn_alb * 0.55 + dry_alb * 0.45) * (0.42 * p_sh[..., None])
alb = alb * (1 - 0.88 * p_m[..., None]) + p_col * (0.88 * p_m[..., None])
alb *= (1 - 0.08 * p_m * NM2)[..., None]
# ruin -> road path
p_m2, p_sh2 = path_masks(RPATH_D, 0.92)
p_col2 = mf_alb * 0.36 + dry_alb * 0.24 + stony_alb * 0.22 + soil_alb * 0.18
alb = alb * (1 - 0.42 * p_sh2[..., None]) + (worn_alb * 0.48 + dry_alb * 0.34 + soil_alb * 0.18) * (0.42 * p_sh2[..., None])
alb = alb * (1 - 0.86 * p_m2[..., None]) + p_col2 * (0.86 * p_m2[..., None])

# 3) ruin blast zone: dust ring, charred broken soot (texture preserved), ash/brick-dust patches, crater + ejecta
ruin_halo = sm(9.0, 4.6, RUIN_R + 2.8 * (NM - 0.5) + 1.3 * (NM2 - 0.5))
ruin_mid = sm(6.2, 3.2, RUIN_R + 2.2 * (NM - 0.5) + 1.0 * (NS - 0.5))
r_col = dry_alb * 0.30 + mf_alb * 0.26 + stony_alb * 0.20 + gravel_alb * 0.14 + soil_alb * 0.10
alb = alb * (1 - 0.68 * ruin_halo[..., None]) + r_col * (0.68 * ruin_halo[..., None])
dbg("ruin_halo")
# charred core broken up by noise (not a flat painted blob)
soot = ruin_mid * sm(0.26, 0.70, NM * 0.55 + NM2 * 0.30 + NS * 0.15) * (0.55 + 0.30 * (1 - CR_D / (CR_R * 2)))
soot = np.clip(soot, 0, 0.88)
alb = alb * (1 - 0.72 * soot[..., None]) + (mud_alb * 0.55 + dry_alb * 0.45) * np.array([0.30, 0.29, 0.27], dtype=np.float32) * (0.72 * soot[..., None])
alb = alb * (1 - 0.30 * soot[..., None]) + (soil_alb * 0.5 + mud_alb * 0.5) * (0.30 * soot[..., None])
# ash & brick dust pale patches in mid ring
ash = ruin_mid * sm(0.58, 0.84, NM2 * 0.55 + NS * 0.25 + NM * 0.20)
ash_col = np.array([0.265, 0.238, 0.208], dtype=np.float32) * (0.85 + 0.35 * NS[..., None])
alb = alb * (1 - 0.46 * ash[..., None]) + ash_col * (0.46 * ash[..., None])
# bomb crater (ragged warped outline, no bullseye)
cr_ratio = CR_D / (CR_R + 0.42 * (NM - 0.5) + 0.26 * (NM2 - 0.5))
cr_rim = sm(1.95, 1.02, cr_ratio) * sm(0.42, 0.90, cr_ratio)
cr_core = sm(1.02, 0.18, cr_ratio + 0.06 * (NS - 0.5))
cr_col = tracks_alb * 0.44 + soil_alb * 0.32 + dry_alb * 0.24
alb = alb * (1 - 0.72 * cr_rim[..., None]) + cr_col * (0.72 * cr_rim[..., None])
alb *= (1 - 0.56 * cr_core)[..., None]
alb = alb * (1 - 0.34 * cr_core[..., None]) + (soil_alb * 0.6 + mud_alb * 0.4) * np.array([0.34, 0.31, 0.27], dtype=np.float32) * (0.34 * cr_core[..., None])
ejecta = sm(2.7, 1.15, cr_ratio + 0.08 * (NM - 0.5)) * (1 - cr_core) * (1 - 0.55 * cr_rim)
alb = alb * (1 - 0.26 * ejecta[..., None]) + (dry_alb * 0.55 + mf_alb * 0.45) * (0.26 * ejecta[..., None])

# 4) factory gravel yard + compacted apron + oil/soot stains + driveway
yard_mask = sm(2.8, -0.2, YARD_D + 2.6 * (NM - 0.5) + 1.2 * (NM2 - 0.5))
yard_col = gravel_alb * 0.42 + mf_alb * 0.26 + stony_alb * 0.22 + dry_alb * 0.10
yard_col = yard_col * (0.90 + 0.22 * (NM - 0.5)[..., None])
alb = alb * (1 - 0.88 * yard_mask[..., None]) + yard_col * (0.88 * yard_mask[..., None])
dbg("yard")
# worn grass fringe around yard boundary
yard_fringe = sm(4.6, 1.8, YARD_D + 2.2 * (NM - 0.5)) * (1 - yard_mask)
alb = alb * (1 - 0.34 * yard_fringe[..., None]) + (worn_alb * 0.6 + dry_alb * 0.4) * (0.34 * yard_fringe[..., None])
apron = sm(2.7, -0.2, FACT_D + 0.9 * (NM - 0.5))
apron_col = conc_alb * 0.36 + stony_alb * 0.30 + gravel_alb * 0.22 + mf_alb * 0.12
alb = alb * (1 - 0.68 * apron[..., None]) + apron_col * (0.68 * apron[..., None])
oil_n = sm(0.56, 0.84, NM * 0.62 + NM2 * 0.38)
oil_zone = sm(9.5, 2.5, np.sqrt((X - 37.8) ** 2 + (Z - 33.6) ** 2))
oil = np.clip(oil_n * oil_zone * 0.80, 0, 0.8)
alb *= (1 - 0.60 * oil)[..., None]
alb = alb * (1 - 0.16 * oil[..., None]) + (mud_alb * 0.55 + soil_alb * 0.45) * (0.16 * oil[..., None])
# driveway from road into yard, with twin compacted ruts
drive_half = 2.55 + 0.55 * (NM - 0.5) + 0.25 * (NM2 - 0.5)
drive_mask = sm(drive_half + 0.3, drive_half - 0.85, DRIVE_D)
drive_base = gravel_alb * 0.40 + mf_alb * 0.26 + dry_alb * 0.20 + stony_alb * 0.14
alb = alb * (1 - 0.92 * drive_mask[..., None]) + drive_base * (0.92 * drive_mask[..., None])
d_rut = np.exp(-((np.abs(DRIVE_V) - 0.92) / 0.32) ** 2) * drive_mask * sm(0.30, 0.62, NM2 * 0.6 + NS * 0.4)
d_rut_col = tracks_alb * 0.72 + soil_alb * 0.28
alb = alb * (1 - 0.62 * d_rut[..., None]) + d_rut_col * (0.62 * d_rut[..., None])

# 5) main dirt road: irregular edges, pale compacted crown, twin muddy ruts, puddles, sparse centre grass strip
edge_var = 0.85 * (NM - 0.5) + 0.42 * (NM2 - 0.5) + 0.22 * (NS - 0.5)
road_half = 2.15
road_mask = sm(road_half + 0.46 + edge_var, road_half - 0.40 + edge_var, ROAD_D)
shoulder = sm(road_half + 1.85 + 1.0 * edge_var, road_half + 0.10 + edge_var, ROAD_D)
shoulder_col = worn_alb * 0.40 + dry_alb * 0.26 + gravel_alb * 0.26 + layer_rgb("grass_b", 5.4, 15.0, 0.30, (0.51, 0.17), (0.23, 0.53)) * 0.08
alb = alb * (1 - 0.68 * shoulder[..., None]) + shoulder_col * (0.68 * shoulder[..., None])
road_base = mf_alb * 0.32 + dry_alb * 0.26 + gravel_alb * 0.24 + stony_alb * 0.18
road_base = road_base * (0.88 + 0.24 * (NM - 0.5)[..., None])
road_base = road_base * (1 - (0.14 * sm(0.52, 0.80, NB2 * 0.55 + NM2 * 0.45))[..., None])
alb = alb * (1 - 0.94 * road_mask[..., None]) + road_base * (0.94 * road_mask[..., None])
dbg("road")
# crown slightly lighter / drier
crown = np.exp(-(ROAD_V / 0.85) ** 2) * road_mask
alb *= (1 + (0.10 * crown * (NB2 - 0.35))[..., None])
# centre strip with sparse grass / soil, broken naturally
strip_n = NM * 0.45 + NS * 0.35 + NM2 * 0.20
strip = np.exp(-(ROAD_V / 0.58) ** 2) * road_mask * sm(0.36, 0.66, strip_n)
strip_col = layer_rgb("worn", 4.9, 13.5, 0.30, (0.12, 0.66), (0.58, 0.24)) * 0.46 + layer_rgb("grass_b", 4.6, 12.5, 0.28, (0.35, 0.45), (0.71, 0.19)) * 0.28 + dry_alb * 0.26
alb = alb * (1 - 0.76 * strip[..., None]) + strip_col * (0.76 * strip[..., None])
# twin muddy ruts (wobbling, locally broken and puddled)
rut_center = 0.88 + 0.20 * (NM - 0.5) + 0.08 * (NS - 0.5)
rut_gate = sm(0.24, 0.56, NM2 * 0.55 + NS * 0.30 + NB2 * 0.15)
rut = np.exp(-((np.abs(ROAD_V) - rut_center) / 0.30) ** 2) * road_mask * rut_gate
rut_col = tracks_alb * 0.66 + soil_alb * 0.34
alb = alb * (1 - 0.84 * rut[..., None]) + rut_col * (0.84 * rut[..., None])
# wet dark puddle streaks inside low spots of ruts
puddle = rut * sm(0.56, 0.78, NM * 0.45 + NS * 0.35 + NB2 * 0.20)
alb *= (1 - 0.42 * puddle)[..., None]
alb = alb * (1 - 0.26 * puddle[..., None]) + np.array([0.055, 0.048, 0.040], dtype=np.float32) * (0.26 * puddle[..., None])
# loose gravel/pebble scatter patches along road edges & on crown
peb = sm(0.50, 0.82, NS * 0.55 + NF * 0.45) * sm(road_half + 0.9 + 0.5 * (NM - 0.5), road_half * 0.45, ROAD_D) * road_mask
alb = alb * (1 - 0.30 * peb[..., None]) + (gravel_alb * 0.68 + dry_alb * 0.32) * (0.30 * peb[..., None])
# grass creeping onto road edges where traffic is light (noise-gated edge tufts)
tuft = sm(0.58, 0.84, NM2 * 0.5 + NS * 0.5) * sm(road_half + 0.1 + edge_var, road_half - 0.75 + edge_var, ROAD_D) * (1 - 0.7 * strip)
alb = alb * (1 - 0.42 * tuft[..., None]) + (layer_rgb("grass_b", 4.9, 14.0, 0.30, (0.18, 0.55), (0.66, 0.31)) * 0.72 + dry_alb * 0.28) * (0.42 * tuft[..., None])
# subtle dark drainage streaks crossing the road edge into grass at a few spots
drain = sm(0.64, 0.86, NM * 0.45 + NS * 0.55) * sm(road_half + 2.9, road_half + 0.25, ROAD_D) * (1 - road_mask) * sm(0.35, 0.65, NM2)
alb *= (1 - 0.20 * drain)[..., None]

# 6) global natural variation (broad tonal drift, no tiling look)
alb *= (0.94 + 0.12 * NB)[..., None]
alb *= (0.96 + 0.08 * NB2)[..., None]
warm = sm(0.52, 0.82, NB * 0.58 + NM * 0.42)
alb[..., 0] *= 1.0 + 0.040 * (warm - 0.35)
alb[..., 2] *= 1.0 - 0.045 * (warm - 0.35)
alb = np.clip(alb, 0.0, 1.0)
dbg("final")
print("albedo mean sRGB", [round(float(alb[..., i].mean() * 255), 1) for i in range(3)], flush=True)

# ---------------- detail control map (RGBA linear): R grass, G gravel/dry soil, B mud/wet, A forest litter ----------------
c_grass = ((1 - 0.80 * FOREST) * (1 - 0.55 * bare) * (1 - 0.72 * h_wear) * (1 - 0.88 * p_m) * (1 - 0.86 * p_m2)
           * (1 - 0.68 * ruin_halo) * (1 - 0.88 * yard_mask) * (1 - 0.92 * drive_mask) * (1 - 0.70 * shoulder) * (1 - 0.94 * road_mask))
c_grass = np.clip(c_grass + 0.55 * tuft + 0.35 * strip * (1 - FOREST) + 0.30 * rock_edge, 0, 1)
c_gravel = np.clip(0.75 * rock_mix + 0.88 * yard_mask + 0.72 * road_mask + 0.85 * drive_mask + 0.55 * apron + 0.35 * shoulder
                   + 0.40 * ruin_halo + 0.35 * h_wear + 0.45 * bare + 0.45 * ejecta + 0.30 * peb, 0, 1)
c_mud = np.clip(0.85 * rut + 0.55 * puddle + 0.75 * d_rut + 0.72 * splash + 0.65 * cr_core + 0.35 * cr_rim + 0.45 * soot
                + 0.30 * h_wear + 0.30 * p_m + 0.30 * p_m2, 0, 1)
c_litter = np.clip(0.85 * FOREST + 0.35 * bare + 0.15 * ruin_halo, 0, 1)
ctrl = np.stack([c_grass, c_gravel, c_mud, c_litter], axis=-1)
ctrl_img = Image.fromarray((np.clip(ctrl, 0, 1) * 255 + 0.5).astype(np.uint8), "RGBA").resize((2048, int(round(2048 * H / W))), Image.LANCZOS)
ctrl_img.save(os.path.join(OUT, "GroundR2_Control.png"))
print("control saved", ctrl_img.size, "means", [round(float(c.mean()), 3) for c in (c_grass, c_gravel, c_mud, c_litter)], flush=True)

alb_img = Image.fromarray((alb * 255 + 0.5).astype(np.uint8))
alb_img.save(os.path.join(OUT, "GroundR2_Albedo.jpg"), quality=92, subsampling=0)
alb_img.resize((1280, int(1280 * H / W)), Image.LANCZOS).save(os.path.join(OUT, "GroundR2_Albedo_preview.jpg"), quality=88)
# full-res inspection crops (internal only)
def world_crop(xc, zc, half_w_m=9.0):
    cx = int((xc - X0) * PX); cy = int((Z1 - zc) * PX); hw = int(half_w_m * PX)
    return alb_img.crop((max(0, cx - hw), max(0, cy - hw), min(W, cx + hw), min(H, cy + hw)))
world_crop(24.0, 14.0, 14.0).save(os.path.join(OUT, "GroundR2_crop_center.jpg"), quality=90)
world_crop(15.5, 13.0, 12.0).save(os.path.join(OUT, "GroundR2_crop_house.jpg"), quality=90)
world_crop(40.0, 27.0, 13.0).save(os.path.join(OUT, "GroundR2_crop_factory.jpg"), quality=90)

# ---------------- normal map bake ----------------
print("baking normal map...", flush=True)
def tile_nor(name, period, phase=(0, 0), period2=None, mix2=0.3, phase_b=(0.4, 0.6)):
    a = tile_rgb(L[name]["nor"], period, phase) * 2 - 1
    if period2:
        b = tile_rgb(L[name]["nor"], period2, phase_b) * 2 - 1
        a = a * (1 - mix2) + b * mix2
    l = np.sqrt((a ** 2).sum(axis=-1, keepdims=True)) + 1e-6
    return a / l
nacc = np.zeros((3, H, W), dtype=np.float32)
for nm, period, ph, wgt, ph2 in [("grass_a", 7.6, (0, 0), w_ga, (0.37, 0.61)), ("grass_b", 6.6, (0.21, 0.33), w_gb, (0.63, 0.17)),
                                  ("moss", 8.8, (0.44, 0.52), w_moss, (0.11, 0.79)), ("sparse", 5.8, (0.72, 0.06), w_sp, (0.29, 0.48))]:
    src = tile_nor(nm, period, ph, period * 2.7, 0.32, ph2)
    for i in range(3): nacc[i] += src[..., i] * wgt
def ov_nor(name, mask, period, phase, strength=1.0):
    src = tile_nor(name, period, phase, period * 2.6, 0.32, (phase[0] + 0.31, phase[1] + 0.57))
    for i in range(3):
        nacc[i] = nacc[i] * (1 - mask) + src[..., i] * mask * strength
# shared composite normals for multi-layer blends (approximate normal of blend)
n_worn = tile_nor("worn", 6.2, (0.14, 0.42), 16.0, 0.32, (0.58, 0.18))
n_dry = tile_nor("dry", 6.8, (0.33, 0.12), 17.6, 0.32, (0.79, 0.55))
n_soil = tile_nor("soil", 6.0, (0.55, 0.27), 15.6, 0.32, (0.13, 0.69))
n_mf = tile_nor("mudfield", 6.8, (0.44, 0.37), 17.6, 0.32, (0.17, 0.77))
n_stony = tile_nor("stony", 5.6, (0.31, 0.66), 14.6, 0.32, (0.73, 0.19))
n_gravel = tile_nor("gravel", 5.2, (0.17, 0.49), 13.5, 0.32, (0.61, 0.23))
n_tracks = tile_nor("tracks", 5.2, (0.07, 0.81), 13.6, 0.32, (0.47, 0.29))
n_conc = tile_nor("concrete", 5.0, (0.23, 0.11), 13.0, 0.32, (0.67, 0.43))
def mixn(mask, *parts):
    """parts = (tx,ty,tz, weight) tuples; blend into nacc under mask"""
    tx = sum(p[0] * p[3] for p in parts); ty = sum(p[1] * p[3] for p in parts); tz = sum(p[2] * p[3] for p in parts)
    l = np.sqrt(tx * tx + ty * ty + tz * tz) + 1e-6
    tx /= l; ty /= l; tz /= l
    for arr, v in ((nacc[0], tx), (nacc[1], ty), (nacc[2], tz)):
        arr += (v - arr) * mask
mixn(0.55 * bare, (n_worn[..., 0], n_worn[..., 1], n_worn[..., 2], 0.50), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.35), (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.15))
# forest floor
n_ff = tile_nor("forest", 6.8, (0.22, 0.44), 19.5, 0.34, (0.71, 0.13))
n_fm = tile_nor("mud", 6.2, (0.52, 0.31), 18.0, 0.34, (0.19, 0.77))
mixn(0.78 * FOREST, (n_ff[..., 0], n_ff[..., 1], n_ff[..., 2], 0.58), (n_fm[..., 0], n_fm[..., 1], n_fm[..., 2], 0.24), (n_worn[..., 0], n_worn[..., 1], n_worn[..., 2], 0.18))
mixn(rock_mix, (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.30), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.26), (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.24), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.20))
mixn(0.28 * rock_edge, (n_worn[..., 0], n_worn[..., 1], n_worn[..., 2], 1.0))
mixn(0.74 * h_wear, (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.42), (n_fm[..., 0], n_fm[..., 1], n_fm[..., 2], 0.22), (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.22), (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.14))
mixn(0.46 * splash, (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.62), (n_fm[..., 0], n_fm[..., 1], n_fm[..., 2], 0.38))
mixn(0.42 * p_sh, (n_worn[..., 0], n_worn[..., 1], n_worn[..., 2], 0.55), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.45))
mixn(0.88 * p_m, (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.44), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.24), (n_conc[..., 0], n_conc[..., 1], n_conc[..., 2], 0.10), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.22))
mixn(0.42 * p_sh2, (n_worn[..., 0], n_worn[..., 1], n_worn[..., 2], 0.48), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.34), (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.18))
mixn(0.86 * p_m2, (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.36), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.24), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.22), (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.18))
mixn(0.68 * ruin_halo, (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.30), (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.26), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.20), (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.14), (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.10))
mixn(0.82 * cr_rim, (n_tracks[..., 0], n_tracks[..., 1], n_tracks[..., 2], 0.50), (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.28), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.22))
mixn(0.88 * yard_mask, (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.42), (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.26), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.22), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.10))
mixn(0.68 * apron, (n_conc[..., 0], n_conc[..., 1], n_conc[..., 2], 0.36), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.30), (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.22), (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.12))
mixn(0.92 * drive_mask, (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.40), (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.26), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.20), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.14))
mixn(0.62 * d_rut, (n_tracks[..., 0], n_tracks[..., 1], n_tracks[..., 2], 0.72), (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.28))
mixn(0.70 * shoulder, (n_worn[..., 0], n_worn[..., 1], n_worn[..., 2], 0.44), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.28), (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.28))
mixn(0.96 * road_mask, (n_mf[..., 0], n_mf[..., 1], n_mf[..., 2], 0.34), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.28), (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.24), (n_stony[..., 0], n_stony[..., 1], n_stony[..., 2], 0.14))
mixn(0.72 * strip, (n_worn[..., 0], n_worn[..., 1], n_worn[..., 2], 0.52), (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.22), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.26))
mixn(0.86 * rut, (n_tracks[..., 0], n_tracks[..., 1], n_tracks[..., 2], 0.68), (n_soil[..., 0], n_soil[..., 1], n_soil[..., 2], 0.32))
mixn(0.30 * peb, (n_gravel[..., 0], n_gravel[..., 1], n_gravel[..., 2], 0.68), (n_dry[..., 0], n_dry[..., 1], n_dry[..., 2], 0.32))
nlen = np.sqrt((nacc ** 2).sum(axis=0, keepdims=True)) + 1e-6
nacc = nacc / nlen
# puddled / wet areas: flatten micro-normal slightly toward up
wet = np.clip(0.55 * puddle + 0.35 * d_rut * NB2 + 0.30 * cr_core, 0, 0.8)
nacc[0] *= (1 - 0.5 * wet); nacc[1] *= (1 - 0.5 * wet)
nlen = np.sqrt((nacc ** 2).sum(axis=0, keepdims=True)) + 1e-6
nacc = nacc / nlen
ns = 1.0
nenc = np.stack([nacc[0] * ns, nacc[1] * ns, np.clip(nacc[2], 0.15, 1.0)], axis=-1)
nenc = np.clip(nenc * 0.5 + 0.5, 0, 1)
nor_img = Image.fromarray((nenc * 255 + 0.5).astype(np.uint8)).resize((2048, int(round(2048 * H / W))), Image.LANCZOS)
nor_img.save(os.path.join(OUT, "GroundR2_NormalGL.jpg"), quality=93, subsampling=0)
print("normal saved", nor_img.size, flush=True)

# ---------------- ARM bake ----------------
print("baking ARM map...", flush=True)
def tile_arm(name, period, phase, period2=None, mix2=0.3, phase_b=(0.4, 0.6)):
    a = tile_rgb(L[name]["arm"], period, phase)
    if period2:
        a = a * (1 - mix2) + tile_rgb(L[name]["arm"], period2, phase_b) * mix2
    return a
aacc = np.zeros((H, W, 3), dtype=np.float32)
for nm, period, ph, wgt, ph2 in [("grass_a", 7.6, (0, 0), w_ga, (0.37, 0.61)), ("grass_b", 6.6, (0.21, 0.33), w_gb, (0.63, 0.17)),
                                  ("moss", 8.8, (0.44, 0.52), w_moss, (0.11, 0.79)), ("sparse", 5.8, (0.72, 0.06), w_sp, (0.29, 0.48))]:
    a = tile_arm(nm, period, ph, period * 2.7, 0.32, ph2)
    aacc += a * wgt[..., None]
def mixa(mask, col):
    for i in range(3):
        aacc[..., i] += (col[..., i] - aacc[..., i]) * mask
a_worn = tile_arm("worn", 6.2, (0.14, 0.42), 16.0, 0.32, (0.58, 0.18))
a_dry = tile_arm("dry", 6.8, (0.33, 0.12), 17.6, 0.32, (0.79, 0.55))
a_soil = tile_arm("soil", 6.0, (0.55, 0.27), 15.6, 0.32, (0.13, 0.69))
a_mf = tile_arm("mudfield", 6.8, (0.44, 0.37), 17.6, 0.32, (0.17, 0.77))
a_stony = tile_arm("stony", 5.6, (0.31, 0.66), 14.6, 0.32, (0.73, 0.19))
a_gravel = tile_arm("gravel", 5.2, (0.17, 0.49), 13.5, 0.32, (0.61, 0.23))
a_tracks = tile_arm("tracks", 5.2, (0.07, 0.81), 13.6, 0.32, (0.47, 0.29))
a_conc = tile_arm("concrete", 5.0, (0.23, 0.11), 13.0, 0.32, (0.67, 0.43))
a_ff = tile_arm("forest", 6.8, (0.22, 0.44), 19.5, 0.34, (0.71, 0.13))
a_fm = tile_arm("mud", 6.2, (0.52, 0.31), 18.0, 0.34, (0.19, 0.77))
mixa(0.55 * bare, a_worn * 0.50 + a_dry * 0.35 + a_soil * 0.15)
mixa(0.78 * FOREST, a_ff * 0.58 + a_fm * 0.24 + a_worn * 0.18)
mixa(rock_mix, a_mf * 0.30 + a_stony * 0.26 + a_gravel * 0.24 + a_dry * 0.20)
mixa(0.28 * rock_edge, a_worn)
mixa(0.74 * h_wear, a_dry * 0.42 + a_fm * 0.22 + a_mf * 0.22 + a_gravel * 0.14)
mixa(0.46 * splash, a_soil * 0.62 + a_fm * 0.38)
mixa(0.42 * p_sh, a_worn * 0.55 + a_dry * 0.45)
mixa(0.88 * p_m, a_mf * 0.44 + a_dry * 0.24 + a_conc * 0.10 + a_stony * 0.22)
mixa(0.42 * p_sh2, a_worn * 0.48 + a_dry * 0.34 + a_soil * 0.18)
mixa(0.86 * p_m2, a_mf * 0.36 + a_dry * 0.24 + a_stony * 0.22 + a_soil * 0.18)
mixa(0.68 * ruin_halo, a_dry * 0.30 + a_mf * 0.26 + a_stony * 0.20 + a_gravel * 0.14 + a_soil * 0.10)
mixa(0.82 * cr_rim, a_tracks * 0.50 + a_soil * 0.28 + a_dry * 0.22)
mixa(0.88 * yard_mask, a_gravel * 0.42 + a_mf * 0.26 + a_stony * 0.22 + a_dry * 0.10)
mixa(0.68 * apron, a_conc * 0.36 + a_stony * 0.30 + a_gravel * 0.22 + a_mf * 0.12)
mixa(0.92 * drive_mask, a_gravel * 0.40 + a_mf * 0.26 + a_dry * 0.20 + a_stony * 0.14)
mixa(0.62 * d_rut, a_tracks * 0.72 + a_soil * 0.28)
mixa(0.70 * shoulder, a_worn * 0.44 + a_dry * 0.28 + a_gravel * 0.28)
mixa(0.96 * road_mask, a_mf * 0.34 + a_dry * 0.28 + a_gravel * 0.24 + a_stony * 0.14)
mixa(0.72 * strip, a_worn * 0.52 + a_gravel * 0.22 + a_dry * 0.26)
mixa(0.86 * rut, a_tracks * 0.68 + a_soil * 0.32)
mixa(0.30 * peb, a_gravel * 0.68 + a_dry * 0.32)
# roughness / AO adjustments: wet = smoother & darker AO; charred = rougher; oil = much smoother; grass = natural rough
wet_all = np.clip(0.62 * puddle + 0.40 * d_rut * sm(0.30, 0.75, NB2) + 0.34 * cr_core + 0.16 * splash, 0, 0.9)
aacc[..., 1] = aacc[..., 1] * (1 - wet_all) + (0.10 + 0.10 * NS) * wet_all
aacc[..., 0] = aacc[..., 0] * (1 - 0.55 * wet_all)
aacc[..., 1] = np.clip(aacc[..., 1] + 0.10 * soot - 0.45 * oil, 0.06, 1.0)
aacc[..., 0] = np.clip(aacc[..., 0] * (1 - 0.30 * soot - 0.18 * oil), 0, 1)
aacc[..., 2] = 0.0
arm_img = Image.fromarray((np.clip(aacc, 0, 1) * 255 + 0.5).astype(np.uint8)).resize((2048, int(round(2048 * H / W))), Image.LANCZOS)
arm_img.save(os.path.join(OUT, "GroundR2_ARM.jpg"), quality=92, subsampling=0)

meta = {
    "generated_by": "bake_ground_r2.py",
    "source_policy": "CC0 Poly Haven 2K photo textures, offline composited into one 88m x 74m terrain material; no AI imagery",
    "world_rect": {"x0": X0, "z0": Z0, "width_m": W_M, "height_m": H_M},
    "bake_resolution": {"albedo": [W, H], "normal": list(nor_img.size), "arm": list(arm_img.size)},
    "layout": {
        "house": {"x": HOUSE_X, "z": HOUSE_Z, "yaw": HOUSE_YAW},
        "ruin": {"x": RUIN_X, "z": RUIN_Z, "yaw": 172.0},
        "rocks": {"x": ROCK_X, "z": ROCK_Z},
        "trees_cluster": {"x": TREE_X, "z": TREE_Z},
        "factory": {"x": FACT_X, "z": FACT_Z, "yaw": 180.0},
        "crater": {"x": CR_X, "z": CR_Z, "radius": CR_R, "depth_m": 0.34},
        "road_polyline": ROAD, "road_width_m": round(road_half * 2, 2),
        "driveway_polyline": DRIVEWAY, "house_path": HOUSE_PATH, "ruin_path": RUIN_PATH,
    },
    "layers": {
        "meadow": "grass_ground / grass_path_2 / aerial_grass_rock / sparse_grass (softmax 4-way mosaic + scattered soil patches)",
        "forest_floor": "forest_floor / brown_mud_leaves_01 / grass_path_3",
        "worn_soil": "dry_ground_01 / dry_mud_field_001 / brown_mud_leaves_01 / farm_soil / stony_dirt_path",
        "road": "dry_mud_field_001 / dry_ground_01 / gravel_road / stony_dirt_path + muddy_tracks/farm_soil ruts + wet puddles + centre grass strip",
        "yard": "gravel_road / dry_mud_field_001 / stony_dirt_path / dry_ground_01 + concrete_floor_worn_001 apron + oil stains + driveway ruts",
        "ruin_blast": "soot, ash, brick dust, crater, ejecta ring (baked masks + geometry displacement)",
    },
    "stats": {"albedo_mean_srgb": [float(alb[..., i].mean() * 255) for i in range(3)]}
}
open(os.path.join(OUT, "ground_bake_meta.json"), "w", encoding="utf-8").write(json.dumps(meta, indent=2))
print("saved metadata. albedo=%s normal=%s arm=%s" % ((W, H), nor_img.size, arm_img.size), flush=True)