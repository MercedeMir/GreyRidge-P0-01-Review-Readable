# -*- coding: utf-8 -*-
"""GR-P0-06 original ground texture generator (numpy via Blender Python, no external assets).
Same 2048x1536 world mapping as V4; V5 focuses on natural multi-scale grass / dry meadow / bare soil
variation and irregular soft road shoulders. Deterministic and repeatable.
Run: blender.exe --background --python Tools/Blender/P0_06/gen_p006_ground.py
"""
import os, sys, time, numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
P005 = os.path.normpath(os.path.join(HERE, "..", "P0_05"))
sys.path.insert(0, P005)
import gen_p005_textures as g


def gen_ground_v5():
    W, H = 2048, 1536
    x = np.linspace(-60.0, 180.0, W, dtype=np.float32)[None, :]
    z = np.linspace(-52.0, 132.0, H, dtype=np.float32)[:, None]
    xx = np.broadcast_to(x, (H, W)).copy()
    zz = np.broadcast_to(z, (H, W)).copy()

    n_macro = g.tile_fbm(H, W, 6001, 2.45, 3)
    n_macro2 = g.tile_fbm(H, W, 6002, 2.25, 3)
    n_mid = g.tile_fbm(H, W, 6003, 1.85, 3)
    n_fine = g.tile_fbm(H, W, 6004, 1.20, 2)
    n_patch = g.tile_fbm(H, W, 6005, 2.55, 2)
    n_clump = g.tile_fbm(H, W, 6011, 1.50, 3)
    n_fine2 = g.tile_fbm(H, W, 6012, 0.95, 2)
    n_tuft = g.tile_fbm(H, W, 6013, 1.35, 3)
    n_dry = g.tile_fbm(H, W, 6014, 2.05, 2)

    grass = g.srgb("#5c6941")
    grass_deep = g.srgb("#465430")
    grass_warm = g.srgb("#7b7348")
    grass_sage = g.srgb("#66715a")
    grass_straw = g.srgb("#8b7c55")
    soil = g.srgb("#6e5f4a")
    dry = g.srgb("#867758")
    gravel = g.srgb("#958b79")
    scorch = g.srgb("#4a3d31")
    char = g.srgb("#382e26")

    col = np.broadcast_to(grass, (H, W, 3)).copy()
    # Broad natural drift (warm dry meadow vs cooler olive vs deep green) using soft wide transitions.
    col = g.mix(col, np.broadcast_to(grass_deep, (H, W, 3)), g.smoothstep(0.42, 0.86, n_macro2) * 0.44)
    col = g.mix(col, np.broadcast_to(grass_warm, (H, W, 3)), g.smoothstep(0.46, 0.86, n_macro) * 0.42)
    col = g.mix(col, np.broadcast_to(grass_sage, (H, W, 3)), g.smoothstep(0.52, 0.88, n_clump) * 0.34)
    # Straw / sun-dried grass drifts (low-frequency, soft, not blotchy).
    col = g.mix(col, np.broadcast_to(grass_straw, (H, W, 3)), g.smoothstep(0.56, 0.90, n_dry) * 0.30)
    col = g.mix(col, np.broadcast_to(dry, (H, W, 3)), g.smoothstep(0.66, 0.93, n_fine2) * 0.20)

    # Small-scale grass tussock mottling: keeps RTS surface from reading as a single flat green.
    col = col * (0.935 + 0.11 * n_tuft[..., None] + 0.045 * (n_fine[..., None] - 0.5))

    # Natural bare earth / worn patches (soft edges, moderate coverage).
    dirt_mask = g.smoothstep(0.62, 0.87, g.tile_fbm(H, W, 6015, 1.75, 2))
    dirt_col = g.mix(np.broadcast_to(soil, (H, W, 3)), np.broadcast_to(dry, (H, W, 3)), n_macro)
    col = g.mix(col, dirt_col, dirt_mask * 0.58)

    # Road shoulder / worn transition: same road rectangles as P1BattlefieldMap.BuildRoads.
    road_d = np.full((H, W), 99.0, dtype=np.float32)
    for (x0, z0, x1, z1) in [(2, 37.3, 118, 42.7), (34, 23.9, 86, 28.1), (34, 51.9, 86, 56.1),
                             (31.9, 23.9, 36.1, 56.1), (57.9, 23.9, 62.1, 56.1), (83.9, 23.9, 88.1, 56.1)]:
        road_d = np.minimum(road_d, g.box_dist(xx, zz, x0, z0, x1, z1))
    pl_d = np.maximum(np.sqrt((xx - 60.0) ** 2 + (zz - 40.0) ** 2) - 8.0, 0.0)
    road_d = np.minimum(road_d, pl_d)
    # Irregular, wider soft shoulders: several noise scales break the straight rectangle edge.
    s_noise = (2.1 * (n_mid - 0.5) + 1.25 * (n_fine - 0.5) + 0.85 * (n_clump - 0.5)
               + 0.55 * (n_dry - 0.5) + 0.30 * (n_fine2 - 0.5))
    sh_mask = 1.0 - g.smoothstep(0.35, 4.9, road_d + s_noise * 2.2)
    sh_col = g.mix(np.broadcast_to(soil, (H, W, 3)), np.broadcast_to(gravel, (H, W, 3)), 0.22 + 0.56 * n_fine)
    # Fine gravelly wear right next to the road (soft, no sharp band).
    near_grit = (1.0 - g.smoothstep(0.0, 1.9, road_d + 0.55 * (n_fine - 0.5))) * (0.62 + 0.30 * n_fine2)
    col = g.mix(col, sh_col, np.clip(sh_mask * 0.70 + near_grit * 0.22, 0.0, 0.90))

    # Compacted wear around base pads (subtle).
    pad_d = np.minimum(g.box_dist(xx, zz, 2, 25, 24, 55), g.box_dist(xx, zz, 96, 25, 118, 55))
    col = g.mix(col, np.broadcast_to(soil, (H, W, 3)), (1.0 - g.smoothstep(0.0, 6.2, pad_d + 1.1 * (n_mid - 0.5))) * 0.24)

    # Scorch / disturbed soil patches under the crater sites (soft earth-toned gradient + irregular outer throw).
    for (cx, cz, rx, rz, rot) in g.CRATERS:
        dx = xx - cx
        dz = zz - cz
        ca, sa = np.cos(rot), np.sin(rot)
        u = (dx * ca + dz * sa) / rx
        v = (-dx * sa + dz * ca) / rz
        rr = np.sqrt(u * u + v * v) + 0.24 * (n_mid - 0.5) + 0.14 * (n_fine - 0.5) + 0.10 * (n_dry - 0.5)
        outer = 1.0 - g.smoothstep(0.55, 1.95, rr)
        inner = 1.0 - g.smoothstep(0.12, 0.84, rr)
        col = g.mix(col, np.broadcast_to(soil, (H, W, 3)), outer * 0.62)
        col = g.mix(col, np.broadcast_to(scorch, (H, W, 3)), inner * 0.74)
        col = g.mix(col, np.broadcast_to(char, (H, W, 3)), (1.0 - g.smoothstep(0.0, 0.46, rr)) * 0.42)

    # Fine grain + sparse dry flecks / small stones.
    mott = (n_fine - 0.5) * 0.075 + (n_fine2 - 0.5) * 0.040 + (g.tile_noise(H, W, 0.42, 6016) - 0.5) * 0.035
    col = col + mott[..., None]
    rng = np.random.default_rng(6017)
    fleck = rng.random((H, W), dtype=np.float32)
    col[fleck > 0.9964] *= 0.80
    col[fleck < 0.0036] = np.clip(col[fleck < 0.0036] * 1.16 + 0.024, 0, 0.95)
    col = np.clip(col * 1.035 + 0.008, 0.02, 0.94)
    g.save_png("Tex_P1GroundPBR_Base_V5", col, is_normal=False, max_size=2048)
    print("V5_STATS mean=%.4f std=%.4f" % (float(col.mean()), float(col.std())))


if __name__ == "__main__":
    t0 = time.time()
    os.makedirs(g.OUT, exist_ok=True)
    gen_ground_v5()
    print("P006_GROUND_DONE sec=%.2f" % (time.time() - t0))