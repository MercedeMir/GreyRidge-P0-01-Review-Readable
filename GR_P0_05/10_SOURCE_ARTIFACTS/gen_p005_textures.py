# -*- coding: utf-8 -*-
"""GR-P0-05 original texture generator (numpy via Blender Python, no external assets).
Generates:
  - Tex_P1GroundPBR_Base_V4.png  (2048x1536, world-mapped natural ground, shoulder blending, scorch patches)
  - Tex_RoadDirt_V2.png          (1024 tileable compacted dirt/gravel road)
  - Tex_PlazaSlabs_V2.png        (1024 tileable worn concrete slabs)
  - Tex_HouseBrick_V2.png / _Normal_V2
  - Tex_RoofTiles_V2.png / _Normal_V2
Deterministic and repeatable.
"""
import bpy, numpy as np, os, hashlib, re, time

ROOT = r"E:\Game_AI_Agent\GreyRidgeGame"
OUT = os.path.join(ROOT, "Assets", "_Project", "Resources", "P1Battlefield")
META_BASE_T = os.path.join(OUT, "Tex_RoadDirt.png.meta")
META_NRM_T = os.path.join(OUT, "Tex_RoadDirt_Normal.png.meta")


def guid_for(rel):
    return hashlib.md5(("GreyRidge/GR_P0_05_TEX/" + rel).encode("utf-8")).hexdigest()


def write_meta(png_path, is_normal=False, max_size=1024):
    tpl = open(META_NRM_T if is_normal else META_BASE_T, "r", encoding="utf-8", newline="").read()
    g = guid_for(os.path.basename(png_path))
    t = re.sub(r"guid: [0-9a-f]{32}", "guid: " + g, tpl, count=1)
    t = re.sub(r"maxTextureSize: \d+", "maxTextureSize: %d" % max_size, t, count=1)
    # P0-05: keep NPOT (2048x1536 V4) exact; Do not rescale to nearest power of two (avoids vertical stretch).
    t = re.sub(r"nPOTScale: \d+", "nPOTScale: 0", t)
    with open(png_path + ".meta", "w", encoding="utf-8", newline="\n") as f:
        f.write(t)


def save_png(name, arr, is_normal=False, max_size=1024):
    h, w = arr.shape[0], arr.shape[1]
    if arr.shape[2] == 3:
        rgba = np.ones((h, w, 4), dtype=np.float32)
        rgba[..., :3] = arr
    else:
        rgba = arr.astype(np.float32)
    rgba = np.clip(rgba, 0.0, 1.0).astype(np.float32)
    img = bpy.data.images.new(name, w, h, alpha=False, float_buffer=False)
    img.pixels.foreach_set(rgba.ravel())
    p = os.path.join(OUT, name + ".png")
    img.filepath_raw = p
    img.file_format = "PNG"
    img.save()
    bpy.data.images.remove(img)
    write_meta(p, is_normal=is_normal, max_size=max_size)
    print("TEX_DONE", name, w, h)


def smoothstep(e0, e1, x):
    t = np.clip((x - e0) / (e1 - e0 + 1e-8), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


def norm01(a, lo=1.0, hi=99.0):
    p0, p1 = np.percentile(a, [lo, hi])
    return np.clip((a - p0) / (p1 - p0 + 1e-8), 0.0, 1.0)


def tile_noise(h, w, beta, seed):
    rng = np.random.default_rng(seed)
    white = rng.standard_normal((h, w)).astype(np.float32)
    F = np.fft.rfft2(white)
    fy = np.fft.fftfreq(h) * h
    fx = np.fft.rfftfreq(w) * w
    rad = np.sqrt(fy[:, None] ** 2 + fx[None, :] ** 2)
    rad[0, 0] = 1.0
    F /= (rad ** beta)
    F[0, 0] = 0.0
    out = np.fft.irfft2(F, s=(h, w)).astype(np.float32)
    return norm01(out)


def tile_fbm(h, w, seed, beta=2.0, octaves=3):
    out = np.zeros((h, w), dtype=np.float32)
    wsum = 0.0
    for i in range(octaves):
        amp = 1.0 / (1.45 ** i)
        out += amp * tile_noise(h, w, beta + i * 0.55, seed + i * 97)
        wsum += amp
    return norm01(out / wsum)


def mix(a, b, t):
    if t.ndim == 2:
        t = t[..., None]
    return a * (1.0 - t) + b * t


def srgb(hex_or_tuple):
    if isinstance(hex_or_tuple, str):
        s = hex_or_tuple.lstrip("#")
        return np.array([int(s[i:i + 2], 16) / 255.0 for i in (0, 2, 4)], dtype=np.float32)
    return np.array(hex_or_tuple, dtype=np.float32)


def height_to_normal(hgt, strength=2.0):
    # height array 0..1, periodic gradient
    dx = (np.roll(hgt, -1, axis=1) - np.roll(hgt, 1, axis=1)) * strength
    dy = (np.roll(hgt, -1, axis=0) - np.roll(hgt, 1, axis=0)) * strength
    nx = -dx
    ny = -dy
    nz = np.ones_like(hgt)
    l = np.sqrt(nx * nx + ny * ny + nz * nz)
    return np.stack([(nx / l) * 0.5 + 0.5, (ny / l) * 0.5 + 0.5, (nz / l) * 0.5 + 0.5], axis=-1)


# ------------------------------------------------------------------ ground V4
CRATERS = [
    (46.0, 33.0, 2.2, 1.8, 0.4), (72.0, 48.0, 2.0, 1.7, -0.6), (54.0, 48.0, 1.8, 1.5, 0.2),
    (78.0, 33.0, 1.9, 1.6, -0.3), (42.0, 49.0, 1.6, 1.4, 0.7), (68.0, 32.0, 1.5, 1.3, -0.5),
    (91.0, 49.0, 1.8, 1.5, 0.3), (50.0, 60.0, 1.8, 1.5, -0.4), (90.0, 62.0, 1.9, 1.6, 0.5),
    (28.0, 58.0, 1.6, 1.4, -0.2), (93.0, 33.0, 1.5, 1.3, 0.6), (27.0, 18.0, 1.6, 1.4, -0.7),
]


def box_dist(xx, zz, x0, z0, x1, z1):
    dx = np.maximum(np.maximum(x0 - xx, xx - x1), 0.0)
    dz = np.maximum(np.maximum(z0 - zz, zz - z1), 0.0)
    return np.sqrt(dx * dx + dz * dz)


def gen_ground():
    W, H = 2048, 1536
    x = np.linspace(-60.0, 180.0, W, dtype=np.float32)[None, :]
    z = np.linspace(-52.0, 132.0, H, dtype=np.float32)[:, None]
    xx = np.broadcast_to(x, (H, W)).copy()
    zz = np.broadcast_to(z, (H, W)).copy()

    n_macro = tile_fbm(H, W, 5001, 2.35, 3)
    n_mid = tile_fbm(H, W, 5002, 1.9, 3)
    n_fine = tile_fbm(H, W, 5003, 1.2, 2)
    n_patch = tile_fbm(H, W, 5004, 2.6, 2)

    grass = srgb("#57653a")
    grass_deep = srgb("#414f2e")
    grass_warm = srgb("#777148")
    grass_sage = srgb("#687250")
    soil = srgb("#675845")
    dry = srgb("#7e7054")
    gravel = srgb("#8b8170")
    scorch = srgb("#4a3d31")
    char = srgb("#382e26")

    n_clump = tile_fbm(H, W, 5011, 1.55, 3)
    n_fine2 = tile_fbm(H, W, 5012, 0.95, 2)

    col = np.broadcast_to(grass, (H, W, 3)).copy()
    # P0-05 refinement: avoid large flat pale blobs; use multi-scale mottled grass with clumps and dry/lush variation.
    col = mix(col, np.broadcast_to(grass_deep, (H, W, 3)), smoothstep(0.48, 0.82, n_mid) * 0.48)
    col = mix(col, np.broadcast_to(grass_sage, (H, W, 3)), smoothstep(0.52, 0.86, n_clump) * 0.40)
    col = mix(col, np.broadcast_to(grass_warm, (H, W, 3)), smoothstep(0.52, 0.82, n_patch) * 0.30)
    col = mix(col, np.broadcast_to(dry, (H, W, 3)), smoothstep(0.62, 0.90, n_fine2) * 0.22)
    # natural bare earth / dry patches (smaller, less dominant than large blobs)
    dirt_mask = smoothstep(0.68, 0.88, tile_fbm(H, W, 5005, 1.85, 2))
    dirt_col = mix(np.broadcast_to(soil, (H, W, 3)), np.broadcast_to(dry, (H, W, 3)), n_macro)
    col = mix(col, dirt_col, dirt_mask * 0.52)

    # road shoulder / worn transition: same road rectangles as P1BattlefieldMap.BuildRoads
    road_d = np.full((H, W), 99.0, dtype=np.float32)
    for (x0, z0, x1, z1) in [(2, 37.3, 118, 42.7), (34, 23.9, 86, 28.1), (34, 51.9, 86, 56.1),
                             (31.9, 23.9, 36.1, 56.1), (57.9, 23.9, 62.1, 56.1), (83.9, 23.9, 88.1, 56.1)]:
        road_d = np.minimum(road_d, box_dist(xx, zz, x0, z0, x1, z1))
    # plaza
    pl_d = np.maximum(np.sqrt((xx - 60.0) ** 2 + (zz - 40.0) ** 2) - 8.0, 0.0)
    road_d = np.minimum(road_d, pl_d)
    # irregular shoulders: noisy broken edge blending gravel / compacted soil into grass
    s_noise = 1.5 * (n_mid - 0.5) + 1.0 * (n_fine - 0.5) + 0.5 * (n_clump - 0.5)
    sh_mask = 1.0 - smoothstep(0.55, 4.1, road_d + s_noise)
    sh_col = mix(np.broadcast_to(soil, (H, W, 3)), np.broadcast_to(gravel, (H, W, 3)), 0.28 + 0.52 * n_fine)
    col = mix(col, sh_col, sh_mask * 0.74)
    # compacted wear on base pads edges (subtle)
    pad_d = np.minimum(box_dist(xx, zz, 2, 25, 24, 55), box_dist(xx, zz, 96, 25, 118, 55))
    col = mix(col, np.broadcast_to(soil, (H, W, 3)), (1.0 - smoothstep(0.0, 5.5, pad_d + 0.8 * (n_mid - 0.5))) * 0.26)

    # scorch / disturbed soil patches exactly under the 3D craters (kept soft and earth-toned)
    for (cx, cz, rx, rz, rot) in CRATERS:
        dx = xx - cx
        dz = zz - cz
        ca, sa = np.cos(rot), np.sin(rot)
        u = (dx * ca + dz * sa) / rx
        v = (-dx * sa + dz * ca) / rz
        rr = np.sqrt(u * u + v * v) + 0.20 * (n_mid - 0.5) + 0.12 * (n_fine - 0.5)
        outer = 1.0 - smoothstep(0.60, 1.85, rr)
        inner = 1.0 - smoothstep(0.15, 0.85, rr)
        col = mix(col, np.broadcast_to(soil, (H, W, 3)), outer * 0.66)
        col = mix(col, np.broadcast_to(scorch, (H, W, 3)), inner * 0.78)
        col = mix(col, np.broadcast_to(char, (H, W, 3)), (1.0 - smoothstep(0.0, 0.48, rr)) * 0.46)

    # fine mottled grass texture + subtle grain (keeps RTS detail without becoming noise)
    mott = (n_fine - 0.5) * 0.085 + (n_fine2 - 0.5) * 0.045 + (tile_noise(H, W, 0.42, 5006) - 0.5) * 0.040
    col = col + mott[..., None]
    # sparse natural flecks (dry stalks / tiny stones)
    rng = np.random.default_rng(5007)
    fleck = rng.random((H, W), dtype=np.float32)
    col[fleck > 0.9962] *= 0.80
    col[fleck < 0.0034] = np.clip(col[fleck < 0.0034] * 1.17 + 0.025, 0, 0.95)
    # gentle global lift (natural brightness, no broad flat tint)
    col = np.clip(col * 1.07 + 0.010, 0.02, 0.94)
    save_png("Tex_P1GroundPBR_Base_V4", col, is_normal=False, max_size=2048)


# ------------------------------------------------------------------ road V2
def gen_road():
    S = 1024
    n1 = tile_fbm(S, S, 5101, 2.1, 4)
    n2 = tile_fbm(S, S, 5102, 1.4, 3)
    n3 = tile_noise(S, S, 0.55, 5103)
    n4 = tile_fbm(S, S, 5104, 2.6, 2)
    dirt = srgb("#6d5f4d")
    light = srgb("#84765f")
    damp = srgb("#554a3c")
    dust = srgb("#978a73")
    col = mix(np.broadcast_to(dirt, (S, S, 3)), np.broadcast_to(light, (S, S, 3)), n1 * 0.65 + n2 * 0.35)
    col = mix(col, np.broadcast_to(damp, (S, S, 3)), smoothstep(0.55, 0.86, n4) * 0.48)
    col = mix(col, np.broadcast_to(dust, (S, S, 3)), smoothstep(0.62, 0.94, n2) * 0.28)
    # fine gravel speckles: light and dark small stones
    rng = np.random.default_rng(5105)
    peb = rng.random((S, S), dtype=np.float32)
    light_mask = peb > 0.9915
    dark_mask = peb < 0.0085
    # blur pebbles slightly with FFT low pass by mixing neighbours
    def blur(a, k=0.7):
        F = np.fft.rfft2(a)
        fy = np.fft.fftfreq(S)[:, None]
        fx = np.fft.rfftfreq(S)[None, :]
        g = np.exp(-(fx * fx + fy * fy) * 90.0) * k
        return np.fft.irfft2(F * g, s=(S, S)).astype(np.float32)
    lm = blur(light_mask.astype(np.float32), 1.3)
    dm = blur(dark_mask.astype(np.float32), 1.3)
    lm /= (lm.max() + 1e-6); dm /= (dm.max() + 1e-6)
    col = col * (1.0 + lm[..., None] * 0.55 - dm[..., None] * 0.42)
    # fine grain
    col = col + ((n3 - 0.5) * 0.075)[..., None]
    col = np.clip(col, 0.03, 0.94)
    save_png("Tex_RoadDirt_V2", col, is_normal=False, max_size=1024)


# ------------------------------------------------------------------ plaza V2
def gen_plaza():
    S = 1024
    n1 = tile_fbm(S, S, 5201, 2.0, 3)
    n2 = tile_fbm(S, S, 5202, 1.3, 2)
    n3 = tile_noise(S, S, 0.5, 5203)
    rows, cols = 6, 6
    gy, gx = np.mgrid[0:S, 0:S].astype(np.float32)
    # stagger alternate rows
    row_f = gy / S * rows
    row_i = np.floor(row_f).astype(np.int32)
    frac_y = row_f - row_i
    x_f = gx / S * cols + (row_i % 2) * 0.5
    col_i = np.floor(x_f).astype(np.int32) % cols
    frac_x = x_f - np.floor(x_f)
    rng = np.random.default_rng(5204)
    tone_tab = rng.uniform(-0.055, 0.055, size=(rows, cols)).astype(np.float32)
    hue_tab = rng.uniform(-0.012, 0.012, size=(rows, cols, 3)).astype(np.float32)
    base = srgb("#77736c")
    tone = tone_tab[row_i % rows, col_i]
    col = np.broadcast_to(base, (S, S, 3)).copy() + tone[..., None] + hue_tab[row_i % rows, col_i]
    # worn concrete variation
    col = mix(col, np.broadcast_to(srgb("#686259"), (S, S, 3)), (1.0 - n1) * 0.45)
    col = mix(col, np.broadcast_to(srgb("#89847b"), (S, S, 3)), n2 * 0.28)
    # mortar seams (wobble slightly for hand-cast feel)
    wob = (n2 - 0.5) * 0.006
    seam = np.minimum(np.minimum(frac_x, 1.0 - frac_x), np.minimum(frac_y, 1.0 - frac_y))
    seam = seam + wob
    mortar = 1.0 - smoothstep(0.012, 0.032, seam)
    col = mix(col, np.broadcast_to(srgb("#45423e"), (S, S, 3)), mortar * 0.85)
    # subtle stains and dirt accumulation near seams
    col = mix(col, np.broadcast_to(srgb("#5a544b"), (S, S, 3)),
              smoothstep(0.58, 0.90, tile_fbm(S, S, 5205, 2.3, 2)) * 0.32)
    col = col + ((n3 - 0.5) * 0.060)[..., None]
    col = np.clip(col, 0.04, 0.92)
    save_png("Tex_PlazaSlabs_V2", col, is_normal=False, max_size=1024)


# ------------------------------------------------------------------ brick V2
def gen_brick():
    S = 512
    rows, cols = 12, 5
    gy, gx = np.mgrid[0:S, 0:S].astype(np.float32)
    row_f = gy / S * rows
    row_i = np.floor(row_f).astype(np.int32)
    fy = row_f - row_i
    x_f = gx / S * cols + (row_i % 2) * 0.5
    col_i = np.floor(x_f).astype(np.int32) % cols
    fx = x_f - np.floor(x_f)
    rng = np.random.default_rng(5301)
    tone = rng.uniform(-0.055, 0.055, size=(rows, cols)).astype(np.float32)
    warm = rng.uniform(-0.025, 0.025, size=(rows, cols)).astype(np.float32)
    base = np.broadcast_to(srgb("#7b4b3c"), (S, S, 3)).copy()
    tr = tone[row_i % rows, col_i]
    tw = warm[row_i % rows, col_i]
    col = base + np.stack([tr + tw, tr * 0.7, tr * 0.5 - tw * 0.5], axis=-1)
    n1 = tile_fbm(S, S, 5302, 1.8, 3)
    n2 = tile_noise(S, S, 0.5, 5303)
    col = mix(col, np.broadcast_to(srgb("#643a2f"), (S, S, 3)), (1.0 - n1) * 0.30)
    col = mix(col, np.broadcast_to(srgb("#8e5c46"), (S, S, 3)), n1 * 0.18)
    seam = np.minimum(np.minimum(fx, 1.0 - fx) * (S / cols), np.minimum(fy, 1.0 - fy) * (S / rows))
    mortar = 1.0 - smoothstep(1.0, 2.6, seam)
    mortar_col = srgb("#8d867b")
    col = mix(col, np.broadcast_to(mortar_col, (S, S, 3)), mortar * 0.92)
    col = col + ((n2 - 0.5) * 0.075)[..., None]
    col = np.clip(col, 0.04, 0.92)
    save_png("Tex_HouseBrick_V2", col, is_normal=False, max_size=512)
    hgt = (1.0 - mortar) * 0.75 + n2 * 0.15
    nrm = height_to_normal(hgt, strength=2.2)
    save_png("Tex_HouseBrick_Normal_V2", nrm, is_normal=True, max_size=512)


# ------------------------------------------------------------------ roof tiles V2
def gen_roof():
    S = 512
    rows, cols = 10, 6
    gy, gx = np.mgrid[0:S, 0:S].astype(np.float32)
    row_f = gy / S * rows
    row_i = np.floor(row_f).astype(np.int32)
    fy = row_f - row_i
    x_f = gx / S * cols + (row_i % 2) * 0.5
    col_i = np.floor(x_f).astype(np.int32) % cols
    fx = x_f - np.floor(x_f)
    rng = np.random.default_rng(5401)
    tone = rng.uniform(-0.055, 0.055, size=(rows, cols)).astype(np.float32)
    base = np.broadcast_to(srgb("#8d9196"), (S, S, 3)).copy()
    col = base + tone[row_i % rows, col_i][..., None]
    n1 = tile_fbm(S, S, 5402, 1.8, 3)
    n2 = tile_noise(S, S, 0.55, 5403)
    # weathered variation
    col = mix(col, np.broadcast_to(srgb("#6f7377"), (S, S, 3)), (1.0 - n1) * 0.32)
    col = mix(col, np.broadcast_to(srgb("#a2a3a2"), (S, S, 3)), n1 * 0.20)
    # horizontal overlap shadow (bottom of each row), vertical tile channels
    seam_y = np.minimum(fy, 1.0 - fy) * (S / rows)
    seam_x = np.minimum(fx, 1.0 - fx) * (S / cols)
    edge = np.minimum(smoothstep(0.0, 2.6, seam_y), smoothstep(0.0, 1.4, seam_x))
    col = mix(col, np.broadcast_to(srgb("#3f4245"), (S, S, 3)), (1.0 - edge) * 0.80)
    # shaded upper lip per row: darker band right below the top edge of each tile
    lip = 1.0 - smoothstep(0.0, 0.10, fy)
    col = mix(col, np.broadcast_to(srgb("#5e6266"), (S, S, 3)), lip * 0.45)
    col = col + ((n2 - 0.5) * 0.060)[..., None]
    col = np.clip(col, 0.04, 0.92)
    save_png("Tex_RoofTiles_V2", col, is_normal=False, max_size=512)
    hgt = edge * 0.65 + (1.0 - lip) * 0.18 + n2 * 0.10
    nrm = height_to_normal(hgt, strength=2.6)
    save_png("Tex_RoofTiles_Normal_V2", nrm, is_normal=True, max_size=512)


if __name__ == "__main__":
    t0 = time.time()
    os.makedirs(OUT, exist_ok=True)
    gen_ground()
    gen_road()
    gen_plaza()
    gen_brick()
    gen_roof()
    print("ALL_P005_TEXTURES_DONE sec=%.2f" % (time.time() - t0))