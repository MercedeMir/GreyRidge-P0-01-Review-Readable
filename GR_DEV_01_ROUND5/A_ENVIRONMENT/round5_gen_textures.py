#!/usr/bin/env python3
"""GR-DEV-01 ROUND 5 — V7 biome ground, road shoulder, bark, needle spray textures.
Deterministic; numpy + zlib only, runs under Blender bundled Python.
Does NOT overwrite V5/V6 or any earlier asset.
"""
import os, zlib, struct, math
import numpy as np

ROOT = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
OUT = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Resources", "P1Battlefield")
os.makedirs(OUT, exist_ok=True)


def write_png(path, arr):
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


def fbm(x, y, seed, octaves=4, lac=2.0, gain=0.5):
    rs = np.random.RandomState(seed)
    table = rs.rand(256, 256).astype(np.float32)
    out = np.zeros_like(x, dtype=np.float32)
    amp, norm = 0.5, 0.0
    fx, fy = x.astype(np.float32), y.astype(np.float32)
    for _ in range(octaves):
        xi = np.floor(fx).astype(np.int32)
        yi = np.floor(fy).astype(np.int32)
        tx, ty = fx - xi, fy - yi
        sx = tx * tx * (3 - 2 * tx)
        sy = ty * ty * (3 - 2 * ty)
        x0, x1 = xi & 255, (xi + 1) & 255
        y0, y1 = yi & 255, (yi + 1) & 255
        a, b = table[y0, x0], table[y0, x1]
        c, d = table[y1, x0], table[y1, x1]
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


def colmix(dst, col, mask):
    return dst * (1.0 - mask[..., None]) + np.asarray(col, np.float32)[None, None, :] * mask[..., None]


def height_to_normal(h, strength=1.0):
    dx = (np.roll(h, -1, axis=1) - np.roll(h, 1, axis=1)) * strength
    dy = (np.roll(h, -1, axis=0) - np.roll(h, 1, axis=0)) * strength
    nx, ny, nz = -dx, -dy, np.ones_like(dx)
    ln = np.sqrt(nx * nx + ny * ny + nz * nz)
    return np.stack([nx / ln, ny / ln, nz / ln], axis=-1) * 0.5 + 0.5


def save_rgb(name, arr):
    arr = np.clip(arr, 0, 255)
    rgba = np.concatenate([arr[..., :3], np.ones(arr.shape[:2] + (1,), np.float32) * 255], axis=-1)
    n = write_png(os.path.join(OUT, name), rgba)
    print("WROTE", name, arr.shape[1], "x", arr.shape[0], n)


def save_rgba(name, arr):
    n = write_png(os.path.join(OUT, name), np.clip(arr, 0, 255))
    print("WROTE", name, arr.shape[1], "x", arr.shape[0], n)


def polyline_dist(px, pz, pts):
    """min distance from grid (px,pz) to a polyline in world metres."""
    dmin = np.full(px.shape, 1e9, np.float32)
    for (ax, az), (bx, bz) in zip(pts[:-1], pts[1:]):
        vx, vz = bx - ax, bz - az
        L2 = vx * vx + vz * vz
        t = np.clip(((px - ax) * vx + (pz - az) * vz) / L2, 0.0, 1.0)
        dx, dz = px - (ax + vx * t), pz - (az + vz * t)
        dmin = np.minimum(dmin, np.sqrt(dx * dx + dz * dz))
    return dmin


# ============================================================
# 1. Ground V7 — coherent steppe biome map, world-aligned road dust & yards
# ============================================================
def gen_ground_v7(w=2048, h=1536):
    """V7.1: layered natural steppe ground (deep grass / dry grass / exposed soil / gravel / compacted mud / roadside dust).
    Rich coherent mid+fine detail (3m tussock drifts, 1.3m clumps, 0.6m/0.27m grain, clustered pebbles) with NO salt-pepper noise."""
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    X0, X1, Z0, Z1 = -60.0, 180.0, -52.0, 132.0
    x = X0 + (xx + 0.5) / w * (X1 - X0)
    z = Z0 + (yy + 0.5) / h * (Z1 - Z0)
    u, v = x / 30.0, z / 30.0

    # --- coherent biome fields (domain-warped) ---
    wx = fbm(u * 0.72 + 3.1, v * 0.72 + 1.7, 3101, 3) - 0.5
    wz = fbm(u * 0.72 + 9.2, v * 0.72 + 6.4, 3102, 3) - 0.5
    uw, vw = u + wx * 0.48, v + wz * 0.48
    m_moist = fbm(uw * 0.45 + 11.0, vw * 0.45 + 7.0, 3103, 4)
    m_dry = fbm(uw * 0.70 + 21.0, vw * 0.70 + 2.0, 3104, 4)
    m_soil = fbm(uw * 1.00 + 31.0, vw * 1.00 + 13.0, 3105, 4)
    m_gravel = fbm(uw * 1.30 + 3.0, vw * 1.30 + 11.0, 3106, 4)
    m_low = fbm(u * 0.28 + 5.0, v * 0.28 + 9.0, 3107, 3)

    # --- multi-scale coherent surface detail ---
    d1 = fbm(uw * 8.5 + 5.0, vw * 8.5 + 8.0, 3107, 4)      # ~3.5 m tussock / clump drifts
    d2 = fbm(uw * 21.0 + 2.0, vw * 21.0 + 17.0, 3108, 3)   # ~1.4 m clumps
    d3 = fbm(u * 46.0 + 4.0, v * 46.0 + 9.0, 3109, 2)      # ~0.65 m grain
    d4 = fbm(u * 104.0 + 7.0, v * 104.0 + 1.0, 3113, 2)    # ~0.29 m micro grain
    pebA = sstep(0.58, 0.67, fbm(u * 30.0 + 3.0, v * 30.0 + 8.0, 3122, 2))
    pebB = sstep(0.61, 0.70, fbm(u * 43.0 + 13.0, v * 43.0 + 2.0, 3123, 2))

    def tune(base, dark, light, shade_amt=1.0):
        c = np.empty((h, w, 3), np.float32)
        c[:] = np.asarray(base, np.float32)
        t_l = np.clip(sstep(0.50, 0.70, d1) * 0.52 + sstep(0.54, 0.72, d2) * 0.30, 0.0, 0.85)
        t_d = np.clip(sstep(0.50, 0.30, d1) * 0.52 + sstep(0.46, 0.30, d2) * 0.32, 0.0, 0.85)
        c = lerp(c, np.asarray(light, np.float32), (t_l * shade_amt)[..., None])
        c = lerp(c, np.asarray(dark, np.float32), (t_d * shade_amt)[..., None])
        return c

    # palettes: desaturated late-autumn steppe, natural earth tones with real chroma separation
    gcol = tune((101, 111, 80), (76, 90, 64), (128, 128, 94), 0.95)
    # dry straw tussock islands inside grass
    tus = sstep(0.58, 0.72, d1 * 0.58 + d2 * 0.42) * sstep(0.44, 0.60, m_dry)
    gcol = lerp(gcol, np.asarray((148, 135, 96), np.float32), (tus * 0.58)[..., None])
    gcol *= (1.0 + (d3[..., None] - 0.5) * 0.17 + (d4[..., None] - 0.5) * 0.09)

    dcol = tune((143, 128, 95), (115, 103, 77), (166, 148, 108), 1.0)
    dcol *= (1.0 + (d3[..., None] - 0.5) * 0.20 + (d4[..., None] - 0.5) * 0.11)

    scol = tune((124, 103, 80), (94, 77, 60), (148, 126, 99), 1.0)
    # embedded pebbles / clods in soil
    soil_peb = pebA * sstep(0.42, 0.62, d1)
    scol = lerp(scol, np.asarray((152, 141, 124), np.float32), (soil_peb * 0.62)[..., None])
    scol = lerp(scol, np.asarray((82, 68, 54), np.float32), (np.clip((1.0 - pebA) * 0.18 + sstep(0.44, 0.33, d2) * 0.30, 0, 0.55))[..., None])
    scol *= (1.0 + (d3[..., None] - 0.5) * 0.18 + (d4[..., None] - 0.5) * 0.10)

    xcol = tune((137, 127, 110), (104, 96, 84), (156, 146, 129), 0.95)
    xcol = lerp(xcol, np.asarray((168, 158, 141), np.float32), (np.clip(pebA * 0.48 + pebB * 0.30, 0, 0.7))[..., None])
    xcol = lerp(xcol, np.asarray((88, 82, 72), np.float32), (np.clip((1.0 - pebA) * 0.22 + (1.0 - pebB) * 0.14, 0, 0.42))[..., None])
    xcol *= (1.0 + (d4[..., None] - 0.5) * 0.14)

    mcol = tune((112, 97, 79), (86, 73, 59), (132, 113, 90), 0.85)
    mcol *= (1.0 + (d3[..., None] - 0.5) * 0.14 + (d4[..., None] - 0.5) * 0.07)

    # --- biome blending: grass -> dry -> exposed soil -> gravel, with coherent edges ---
    dry_m = sstep(0.49, 0.65, m_dry) * 0.88
    col = lerp(gcol, dcol, dry_m[..., None])

    soil_edge = m_soil + (d1 - 0.5) * 0.10 + (d2 - 0.5) * 0.04
    soil_core = sstep(0.585, 0.675, soil_edge) * (0.36 + 0.56 * sstep(0.40, 0.58, m_dry))
    soil_core = np.clip(soil_core, 0.0, 0.92)
    col = lerp(col, scol, soil_core[..., None])

    grav_zone = sstep(0.63, 0.72, m_gravel + (d2 - 0.5) * 0.08) * sstep(0.47, 0.61, m_dry)
    grav_zone = np.clip(grav_zone * 0.82, 0.0, 0.74)
    col = lerp(col, xcol, grav_zone[..., None])

    # wet / compacted mud pockets in low moist areas (sparse coherent)
    wet = sstep(0.66, 0.76, m_moist) * sstep(0.52, 0.66, m_low) * 0.55
    col = lerp(col, mcol, wet[..., None])

    # --- local road dust halo: only a narrow ragged ledge beyond the road mesh edge ---
    roads = [
        [(2, 40), (118, 40)], [(34, 26), (86, 26)], [(34, 54), (86, 54)],
        [(34, 23.9), (34, 56.1)], [(60, 23.9), (60, 56.1)], [(86, 23.9), (86, 56.1)],
    ]
    d_road = np.full((h, w), 1e9, np.float32)
    for r in roads:
        d_road = np.minimum(d_road, polyline_dist(x, z, r))
    edge_n = (fbm(u * 2.4, v * 2.4, 3110, 3) - 0.5) * 1.5 + (d2 - 0.5) * 0.55
    d_r = d_road + edge_n
    dirt_halo = 1.0 - sstep(2.2, 4.3, d_r)
    col = lerp(col, np.asarray((146, 131, 108), np.float32), (dirt_halo * 0.58)[..., None])
    mud_halo = 1.0 - sstep(1.9, 3.1, d_r)
    col = lerp(col, mcol, (mud_halo * 0.30)[..., None])

    # --- worn yards near bases / center plaza (compact, smaller than before so grass is not swallowed) ---
    yard = np.zeros((h, w), np.float32)
    for (cx, cz, R, strg) in [(13, 40, 13.5, 0.40), (107, 40, 13.5, 0.40), (60, 40, 9.5, 0.30)]:
        d = np.sqrt((x - cx) ** 2 + (z - cz) ** 2) + edge_n * 0.8
        ym = 1.0 - sstep(R * 0.45, R * 1.05, d)
        yard = np.maximum(yard, ym)
        col = lerp(col, mcol, (ym * strg)[..., None])
        col = lerp(col, np.asarray((150, 134, 110), np.float32), ((1.0 - sstep(R * 0.25, R * 0.72, d)) * strg * 0.65)[..., None])

    # large tonal drift (very soft)
    col *= (1.0 + 0.055 * (m_low[..., None] - 0.5) + 0.045 * (m_moist[..., None] - 0.5))
    col = np.clip(col, 0, 255)
    save_rgb("Tex_P1GroundPBR_Base_V7.png", col)

    # --- height / normal: turf micro-relief + stronger clumps in soil/gravel ---
    zone_w = np.clip(soil_core + grav_zone + dirt_halo * 0.6 + wet * 0.5, 0, 1)
    hgt = (0.55 + 0.26 * (d1 - 0.5) * (0.30 + zone_w) + 0.17 * (d2 - 0.5) * (0.28 + zone_w)
           + 0.11 * (d3 - 0.5) * (0.30 + zone_w) + 0.08 * (d4 - 0.5) * (grav_zone + soil_core * 0.6 + 0.15))
    hgt = np.clip(hgt, 0, 1)
    save_rgb("Tex_P1GroundPBR_Normal_V7.png", height_to_normal(hgt, 5.4))

    # --- AO: gentle concavity only (no black stains) ---
    blur = (np.roll(hgt, 2, 0) + np.roll(hgt, -2, 0) + np.roll(hgt, 2, 1) + np.roll(hgt, -2, 1)) * 0.25
    ao = np.clip(0.975 + (hgt - blur) * 1.25, 0.90, 1.0)
    save_rgb("Tex_P1GroundPBR_AO_V7.png", np.repeat((ao * 255.0)[..., None], 3, axis=-1))

    # --- roughness: material-differentiated ---
    rough = np.full((h, w), 0.93, np.float32)
    rough = lerp(rough, 0.90, sstep(0.5, 0.7, m_dry) * 0.8)
    rough = lerp(rough, 0.86, soil_core * 0.85)
    rough = lerp(rough, 0.78, grav_zone * 0.85)
    rough = lerp(rough, 0.67, dirt_halo * 0.85)
    rough = lerp(rough, 0.64, wet * 0.85)
    rough = lerp(rough, 0.70, yard * 0.75)
    rough = np.clip(rough + (d2 - 0.5) * 0.05 + (d3 - 0.5) * 0.03, 0.52, 0.97)
    save_rgb("Tex_P1GroundPBR_Rough_V7.png", np.repeat((rough * 255.0)[..., None], 3, axis=-1))

    # --- MS packed for URP Lit: R metallic=0, G AO, B=1, A smoothness(1-rough) ---
    ms = np.stack([np.zeros_like(rough), ao, np.ones_like(rough), 1.0 - rough], axis=-1)
    save_rgba("Tex_P1GroundPBR_MS_V7.png", ms * 255.0)

    print("GROUND_V7_MEAN_SRGB", [round(float(a), 1) for a in col.reshape(-1, 3).mean(0)],
          "zone_frac grass/dry/soil/gravel/roadhalo",
          round(float(np.clip(1 - (soil_core + grav_zone + dirt_halo), 0, 1).mean()), 3),
          round(float((sstep(0.5, 0.7, m_dry) * 0.8).mean()), 3),
          round(float(soil_core.mean()), 3), round(float(grav_zone.mean()), 3), round(float(dirt_halo.mean()), 3))

# ============================================================
# 2. Road shoulder / gravel tileable texture (512, world tiled)
# ============================================================
def gen_road_shoulder(s=512):
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32)
    u, v = xx / s, yy / s
    # periodic table fbm (frequencies 4,8,16,... keep tileable)
    base = fbm(u * 4.0, v * 4.0, 3301, 4)
    mid = fbm(u * 8.0 + 13.0, v * 8.0 + 7.0, 3302, 3)
    peb = fbm(u * 16.0 + 3.0, v * 16.0 + 11.0, 3303, 3)
    # pebble blobs: cellular-ish threshold on high-frequency warped noise (clustered)
    stones = sstep(0.68, 0.79, peb) * 0.85
    c_dirt = np.array([134, 124, 108], np.float32)
    c_dirt_d = np.array([112, 104, 92], np.float32)
    c_stone = np.array([164, 158, 145], np.float32)
    c_stone_d = np.array([132, 127, 118], np.float32)
    col = np.empty((s, s, 3), np.float32); col[:] = c_dirt
    col = colmix(col, c_dirt_d, sstep(0.44, 0.62, mid) * 0.50)
    col = colmix(col, c_stone_d, sstep(0.48, 0.64, peb) * 0.32)
    col = colmix(col, c_stone, stones * 0.72)
    col *= (0.94 + 0.12 * (base[..., None] - 0.5))
    save_rgb("Tex_RoadShoulder_V7.png", np.clip(col, 0, 255))
    h = 0.5 + 0.30 * (peb - 0.5) + 0.22 * stones + 0.12 * (base - 0.5)
    save_rgb("Tex_RoadShoulder_Normal_V7.png", height_to_normal(h, 5.0))
    print("ROAD_SHOULDER_MEAN", [round(float(a), 1) for a in col.reshape(-1, 3).mean(0)])


# ============================================================
# 3. Bark texture (512 tileable vertically)
# ============================================================
def gen_bark(s=512):
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32)
    u, v = xx / s, yy / s
    furrow = fbm(u * 8.0 + fbm(u * 4.0, v * 4.0, 3401, 2) * 0.25, v * 2.0, 3402, 4)
    ridge = np.abs(furrow - 0.5) * 2.0
    ridge = sstep(0.08, 0.55, ridge)
    c1 = np.array([96, 82, 66], np.float32)
    c2 = np.array([64, 54, 44], np.float32)
    c3 = np.array([122, 108, 88], np.float32)
    col = lerp(c2[None, None, :], c1[None, None, :], ridge[..., None])
    col = lerp(col, c3[None, None, :], sstep(0.62, 0.86, furrow)[..., None] * 0.35)
    save_rgb("Tex_Bark_V7.png", np.clip(col, 0, 255))
    h = 0.45 + 0.40 * ridge + 0.15 * furrow
    save_rgb("Tex_Bark_Normal_V7.png", height_to_normal(h, 4.0))
    print("BARK_MEAN", [round(float(a), 1) for a in col.reshape(-1, 3).mean(0)])


# ============================================================
# 4. Conifer needle spray card (256 RGBA, sprays radiating from bottom-center)
# ============================================================
def gen_needle_card(s=256):
    rs = np.random.RandomState(3501)
    yy, xx = np.mgrid[0:s, 0:s].astype(np.float32)
    img = np.zeros((s, s, 4), np.float32)
    # main twig + side twigs with dense needle fans
    twigs = [(128, 250, 128, 38, 3.2, 0.9)]
    for k in range(9):
        t = (k + 0.5) / 9.0
        y0 = 238 - t * 190
        half = 86 * (0.35 + 0.65 * t) * (0.78 + 0.3 * rs.rand())
        for sgn in (-1, 1):
            twigs.append((128, y0, 128 + sgn * half, y0 - 28 - rs.rand() * 18, 2.0, 0.8))
    # draw twigs
    for (x0, y0, x1, y1, w0, w1) in twigs:
        n = 24
        for i in range(n + 1):
            t = i / n
            cx, cy = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            r = w0 + (w1 - w0) * t
            d = np.sqrt((xx - cx) ** 2 + (yy - cy) ** 2)
            m = d < r
            img[..., :3] = np.where(m[..., None], np.array([72, 56, 42], np.float32), img[..., :3])
            img[..., 3] = np.maximum(img[..., 3], np.where(m, 255.0, 0.0))
    pal = [(42, 62, 42), (52, 72, 46), (64, 82, 52), (36, 54, 38), (72, 86, 56), (56, 70, 46)]
    # needles along each side twig: short lines fanning upward/outward
    count = 0
    for ti, (x0, y0, x1, y1, w0, w1) in enumerate(twigs):
        vx, vy = x1 - x0, y1 - y0
        L = math.sqrt(vx * vx + vy * vy) + 1e-3
        ux, uy = vx / L, vy / L
        n = max(10, int(L * 0.9))
        for i in range(n):
            t = (i + 0.5) / n
            bx, by = x0 + vx * t, y0 + vy * t
            for sgn in (-1, 1):
                ang = math.atan2(uy, ux) + sgn * (0.72 + 0.35 * rs.rand())
                nl = 9 + rs.rand() * 10
                ex, ey = bx + math.cos(ang) * nl, by + math.sin(ang) * nl
                # rasterize a thin needle segment
                steps = 12
                base = np.array(pal[rs.randint(0, len(pal))], np.float32) * (0.82 + 0.35 * rs.rand())
                for q in range(steps + 1):
                    f = q / steps
                    px, py = bx + (ex - bx) * f, by + (ey - by) * f
                    r = 1.35 * (1.0 - 0.55 * f)
                    ix0, ix1 = max(0, int(px - r - 1)), min(s - 1, int(px + r + 1))
                    iy0, iy1 = max(0, int(py - r - 1)), min(s - 1, int(py + r + 1))
                    if ix1 < ix0 or iy1 < iy0:
                        continue
                    sub = (xx[iy0:iy1 + 1, ix0:ix1 + 1] - px) ** 2 + (yy[iy0:iy1 + 1, ix0:ix1 + 1] - py) ** 2 < r * r
                    img[iy0:iy1 + 1, ix0:ix1 + 1, :3] = np.where(sub[..., None], base[None, None, :], img[iy0:iy1 + 1, ix0:ix1 + 1, :3])
                    img[iy0:iy1 + 1, ix0:ix1 + 1, 3] = np.where(sub, 255.0, img[iy0:iy1 + 1, ix0:ix1 + 1, 3])
                    count += 1
    # soften alpha edge 1px via simple average where partial
    save_rgba("Tex_FoliageNeedleCard_V7.png", img)
    print("NEEDLE_CARD opaque_frac", round(float((img[..., 3] > 100).mean()), 3))


if __name__ == "__main__":
    gen_ground_v7()
    gen_road_shoulder()
    gen_bark()
    gen_needle_card()