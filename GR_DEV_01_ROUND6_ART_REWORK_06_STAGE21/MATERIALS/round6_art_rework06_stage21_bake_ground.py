"""GR-DEV-01-ROUND6-ART-REWORK-06-STAGE21 : offline bake of ground layering masks + detail textures.
Outputs into Assets/GreyRidge/Art/Resources/P1Battlefield/ :
  Tex_R7_GroundMask.png  (1024x768 RGBA, linear-data; stored gamma-encoded so sRGB decode ~ desired value)
      R = road halo (dust / compacted bare strip beside carriageway)
      G = roadside ditch / drain line (wet dark soil)
      B = scorch / burnt ground (craters + ruins)
      A = forest floor litter (outside playable rectangle, in tree bands)
  Tex_R7_ZoneMask.png    (1024x768 RGBA)
      R = compacted / gravel yard patches
      G = damp mud / low wet patches
      B = natural bare soil patches
      A = dry grass / straw patches
  Tex_R7_Noise.png       (512x512 RGBA tileable: R low fbm, G mid fbm, B high fbm, A cell/voronoi clump)
  Tex_R7_DryGrass_Color.jpg (512 sRGB)
  Tex_R7_Litter_Color.jpg   (512 sRGB)
Pure offline synthesis (numpy + PIL). No external assets.
"""
import os, numpy as np
from PIL import Image

OUT = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01\Assets\GreyRidge\Art\Resources\P1Battlefield"
rng = np.random.default_rng(20270101)

W, H = 1024, 768
X0, X1, Z0, Z1 = -60.0, 180.0, -52.0, 132.0
xs = np.linspace(X0 + (X1 - X0) / W * 0.5, X1 - (X1 - X0) / W * 0.5, W, dtype=np.float32)
zs = np.linspace(Z0 + (Z1 - Z0) / H * 0.5, Z1 - (Z1 - Z0) / H * 0.5, H, dtype=np.float32)
XX, ZZ = np.meshgrid(xs, zs)   # row = z, col = x


def periodic_value_noise(size, cells, seed):
    r = np.random.default_rng(seed)
    g = r.random((cells, cells)).astype(np.float32)
    g3 = np.tile(g, (3, 3))
    im = Image.fromarray((g3 * 255).astype(np.uint8)).resize((cells * 3 * max(1, size // cells), cells * 3 * max(1, size // cells)), Image.BICUBIC)
    a = np.asarray(im, dtype=np.float32) / 255.0
    s = cells * max(1, size // cells)
    a = a[s:2 * s, s:2 * s]
    im2 = Image.fromarray((a * 255).astype(np.uint8)).resize((size, size), Image.BILINEAR)
    return np.asarray(im2, dtype=np.float32) / 255.0


def fbm_tile(size, cells, octaves, seed, gain=0.5):
    acc = np.zeros((size, size), np.float32); amp = 1.0; tot = 0.0
    for o in range(octaves):
        acc += amp * periodic_value_noise(size, cells * (2 ** o), seed + o * 101)
        tot += amp; amp *= gain
    return acc / tot


def fbm_grid(h, w, cells_y, cells_x, octaves, seed, gain=0.55):
    """non-periodic fbm over a (h,w) grid via bilinear-upsampled random lattices."""
    acc = np.zeros((h, w), np.float32); amp = 1.0; tot = 0.0
    for o in range(octaves):
        cy = max(2, int(round(cells_y * (2 ** o)))); cx = max(2, int(round(cells_x * (2 ** o))))
        r = np.random.default_rng(seed + o * 131)
        g = r.random((cy, cx)).astype(np.float32)
        im = Image.fromarray((g * 65535).astype(np.uint16)).resize((w, h), Image.BICUBIC)
        a = np.asarray(im, dtype=np.float32) / 65535.0
        acc += amp * a; tot += amp; amp *= gain
    return acc / tot


def smoothstep(e0, e1, x):
    t = np.clip((x - e0) / (e1 - e0), 0.0, 1.0)
    return t * t * (3 - 2 * t)


def store_linear(v):
    """gamma-encode so that GPU sRGB decode returns ~v."""
    return np.clip(np.power(np.clip(v, 0, 1), 1.0 / 2.2), 0, 1)


# ---------------- noise fields (world aligned, continuous) ----------------
n_lo = fbm_grid(H, W, 5, 7, 4, 11)
n_mid = fbm_grid(H, W, 14, 19, 3, 23)
n_hi = fbm_grid(H, W, 48, 64, 2, 37)

# ---------------- roads (same 6 segments as P1EnvArt.Roads) ----------------
roads = [(2, 40, 118, 40, 2.7), (34, 26, 86, 26, 2.1), (34, 54, 86, 54, 2.1),
         (34, 23.9, 34, 56.1, 2.1), (60, 23.9, 60, 56.1, 2.1), (86, 23.9, 86, 56.1, 2.1)]

halo = np.zeros((H, W), np.float32)
ditch = np.zeros((H, W), np.float32)
for (ax, az, bx, bz, hw) in roads:
    dx, dz = bx - ax, bz - az
    L = np.hypot(dx, dz); ux, uz = dx / L, dz / L
    px, pz = XX - ax, ZZ - az
    s = px * ux + pz * uz
    lat = px * (-uz) + pz * ux
    sc = np.clip(s, 0, L)
    qx = XX - (ax + ux * sc); qz = ZZ - (az + uz * sc)
    d = np.sqrt(qx * qx + qz * qz)
    inside = (s >= 0) & (s <= L)
    # halo: from carriageway edge outward, fall-off over ~3.2 m, noisy outer edge
    edge = d - hw
    hw_w = smoothstep(3.4, 0.05, edge) * inside
    halo = np.maximum(halo, hw_w)
    # ditch line: lat band at hw+0.75 .. hw+1.55 (both sides), broken by noise, not at ends
    la = np.abs(lat)
    band = smoothstep(hw + 0.55, hw + 0.85, la) * smoothstep(hw + 1.75, hw + 1.35, la)
    along = smoothstep(4.0, 8.0, s) * smoothstep(L - 4.0, L - 8.0, s)
    # break where lat belongs to other road corridors (intersections)
    others = np.zeros((H, W), np.float32)
    for (cx, cz, ex, ez, ohw) in roads:
        if (cx, cz) == (ax, az): continue
        ddx, ddz = ex - cx, ez - cz; LL = np.hypot(ddx, ddz); vx, vz = ddx / LL, ddz / LL
        ppx, ppz = XX - cx, ZZ - cz
        ss = np.clip(ppx * vx + ppz * vz, 0, LL)
        od = np.sqrt((XX - (cx + vx * ss)) ** 2 + (ZZ - (cz + vz * ss)) ** 2)
        others = np.maximum(others, smoothstep(ohw + 2.2, ohw + 1.2, od))
    ditch = np.maximum(ditch, band * along * (1 - others) * smoothstep(0.30, 0.55, n_mid))

# break ditch in the central plaza and base pads
plaza = np.sqrt((XX - 60) ** 2 + (ZZ - 40) ** 2)
ditch *= smoothstep(10.5, 12.5, plaza)
for bxc, bzc in ((32.0, 56.5), (88.0, 56.5)):
    bd = np.sqrt((XX - bxc) ** 2 + (ZZ - bzc) ** 2)
    ditch *= smoothstep(10.0, 12.5, bd)
    halo = np.maximum(halo, smoothstep(10.5, 4.0, bd) * 0.85)

halo = np.clip(halo * (0.62 + 0.52 * n_mid), 0, 1)
ditch = np.clip(ditch * (0.55 + 0.55 * n_hi), 0, 1)

# ---------------- scorch: craters + ruins ----------------
scorch = np.zeros((H, W), np.float32)
craters = [(36, 27, 1.9), (41, 53, 2.4), (49, 17, 1.5), (58, 40, 2.6), (61, 63, 1.8),
           (71, 29, 2.1), (76, 52, 1.6), (85, 39, 2.2), (33, 41, 1.4), (88, 21, 1.7)]
for (cx, cz, r) in craters:
    d = np.sqrt((XX - cx) ** 2 + (ZZ - cz) ** 2)
    scorch = np.maximum(scorch, smoothstep(r * 2.5, r * 1.1, d))
ruins = [(-15, 29, 7, 4.5), (135, 55, 8, 5), (42, 97, 6.5, 4.5), (84, -17, 6, 4)]
for (cx, cz, hw, hd) in ruins:
    e = np.sqrt(((XX - cx) / (hw + 5.5)) ** 2 + ((ZZ - cz) / (hd + 5.5)) ** 2)
    scorch = np.maximum(scorch, smoothstep(1.05, 0.45, e))
scorch = np.clip(scorch * (0.5 + 0.62 * n_mid), 0, 1)

# ---------------- forest floor litter (outside playable rect) ----------------
dout = np.maximum(np.maximum(-4.0 - XX, XX - 124.0), np.maximum(-6.0 - ZZ, ZZ - 86.0))
litter = smoothstep(0.0, 7.0, dout + (n_mid - 0.5) * 5.0) * (0.55 + 0.5 * n_hi)
litter = np.clip(litter, 0, 1)

# ---------------- zones ----------------
# yard: compacted gravel patches (large, soft)
yard = smoothstep(0.60, 0.72, n_lo * 0.65 + n_mid * 0.35) * 0.9
# damp mud: localized low patches, complementary noise
wet = smoothstep(0.66, 0.80, (1 - n_lo) * 0.55 + n_mid * 0.45) * (0.75 + 0.3 * n_hi)
# natural bare soil
bare = smoothstep(0.62, 0.78, (0.45 + 0.55 * n_lo) * n_mid * 1.55)
# dry grass / straw
dry = smoothstep(0.50, 0.70, (0.5 + 0.5 * n_lo) * 0.7 + n_mid * 0.3)

rgba = np.dstack([store_linear(halo), store_linear(ditch), store_linear(scorch), store_linear(litter)])
Image.fromarray((rgba * 255).astype(np.uint8), 'RGBA').save(os.path.join(OUT, 'Tex_R7_GroundMask.png'))
rgba2 = np.dstack([store_linear(yard), store_linear(np.clip(wet, 0, 1)), store_linear(bare), store_linear(np.clip(dry, 0, 1))])
Image.fromarray((rgba2 * 255).astype(np.uint8), 'RGBA').save(os.path.join(OUT, 'Tex_R7_ZoneMask.png'))

# ---------------- tileable noise texture ----------------
NS = 512
nr = fbm_tile(NS, 6, 4, 501)
ng = fbm_tile(NS, 16, 3, 601)
nb = fbm_tile(NS, 48, 2, 701)
# cells (voronoi-ish) for clumping
pts = rng.random((90, 2)).astype(np.float32)
yy, xx = np.mgrid[0:NS, 0:NS].astype(np.float32)
u = xx / NS; v = yy / NS
dmin = np.full((NS, NS), 9.0, np.float32); dmin2 = np.full((NS, NS), 9.0, np.float32)
for px, pz in pts:
    dx = np.abs(u - px); dx = np.minimum(dx, 1 - dx)
    dy = np.abs(v - pz); dy = np.minimum(dy, 1 - dy)
    d = np.sqrt(dx * dx + dy * dy)
    m = d < dmin
    dmin2 = np.where(m, dmin, np.minimum(dmin2, d))
    dmin = np.where(m, d, dmin)
cell = np.clip((dmin2 - dmin) / 0.09, 0, 1)


def norm01(a):
    return (a - a.min()) / max(1e-6, a.max() - a.min())


noise = np.dstack([norm01(nr), norm01(ng), norm01(nb), norm01(cell)])
Image.fromarray((noise * 255).astype(np.uint8), 'RGBA').save(os.path.join(OUT, 'Tex_R7_Noise.png'))

# ---------------- detail colour textures ----------------
def tile_noise(size, cells, seed, octv=4):
    return fbm_tile(size, cells, octv, seed)


def make_dry_grass():
    S = 512
    a = fbm_tile(S, 4, 4, 801); b = fbm_tile(S, 24, 3, 811); c = fbm_tile(S, 96, 2, 821)
    lum = 0.55 + 0.30 * (a - 0.5) + 0.28 * (b - 0.5) + 0.22 * (c - 0.5)
    r = lum * 1.00 + 0.03 * (b - 0.5); g = lum * 0.885 + 0.015 * (a - 0.5); bl = lum * 0.60
    img = np.dstack([r * 0.62 + 0.10, g * 0.60 + 0.10, bl * 0.52 + 0.06])
    return np.clip(img, 0, 1)


def make_litter():
    S = 512
    a = fbm_tile(S, 6, 4, 851); b = fbm_tile(S, 32, 3, 861); c = fbm_tile(S, 128, 2, 871)
    # colour range: dark humus brown -> reddish needles -> pale twig flecks
    hum = 0.34 + 0.34 * (a - 0.5) + 0.30 * (b - 0.5) + 0.22 * (c - 0.5)
    r = hum * 0.60; g = hum * 0.47; bl = hum * 0.33
    twig = smoothstep(0.78, 0.92, c * 0.7 + b * 0.3)
    r = r * (1 - twig * 0.55) + twig * 0.55 * 0.62
    g = g * (1 - twig * 0.55) + twig * 0.55 * 0.52
    bl = bl * (1 - twig * 0.55) + twig * 0.55 * 0.36
    return np.clip(np.dstack([r + 0.03, g + 0.02, bl + 0.01]), 0, 1)


Image.fromarray((make_dry_grass() * 255).astype(np.uint8)).save(os.path.join(OUT, 'Tex_R7_DryGrass_Color.jpg'), quality=92)
Image.fromarray((make_litter() * 255).astype(np.uint8)).save(os.path.join(OUT, 'Tex_R7_Litter_Color.jpg'), quality=92)
print('baked ok')
