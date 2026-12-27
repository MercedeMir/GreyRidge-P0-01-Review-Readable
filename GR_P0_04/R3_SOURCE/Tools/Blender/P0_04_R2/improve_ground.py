# -*- coding: utf-8 -*-
"""GR-P0-04: tone/contrast/detail retouch of baked 2048x1536 ground PBR maps.
Writes new *_V3.png resources next to originals (originals preserved; runtime prefers V3, falls back to V2).
Run: blender -b --python improve_ground.py
"""
import bpy, os, numpy as np

RES_DIR = r"E:\Game_AI_Agent\GreyRidgeGame\Assets\_Project\Resources\P1Battlefield"
SRC_BASE = os.path.join(RES_DIR, "Tex_P1GroundPBR_Base.png")
SRC_MS = os.path.join(RES_DIR, "Tex_P1GroundPBR_MS.png")
SRC_N = os.path.join(RES_DIR, "Tex_P1GroundPBR_Normal.png")


def load_raw(path):
    img = bpy.data.images.load(path, check_existing=False)
    img.colorspace_settings.name = 'Non-Color'
    w, h = img.size
    arr = np.empty(w * h * 4, dtype=np.float32)
    img.pixels.foreach_get(arr)
    bpy.data.images.remove(img)
    return arr.reshape(h, w, 4).copy(), w, h


def save_raw(arr, w, h, path):
    img = bpy.data.images.new(os.path.basename(path), w, h, alpha=False, float_buffer=False)
    img.colorspace_settings.name = 'Non-Color'
    img.pixels.foreach_set(arr.astype(np.float32).ravel())
    img.filepath_raw = path
    img.file_format = 'PNG'
    img.save()
    bpy.data.images.remove(img)


def box_blur(a, r, passes=2):
    # a: (h,w) or (h,w,c), periodic box blur via cumulative sum
    out = a.astype(np.float32)
    one = out.ndim == 2
    if one:
        out = out[..., None]
    for _ in range(passes):
        for axis in (0, 1):
            n = out.shape[axis]
            pad = [(0, 0)] * out.ndim
            pad[axis] = (r, r)
            p = np.pad(out, pad, mode='wrap')
            cs = np.cumsum(p, axis=axis, dtype=np.float64)
            cs = np.concatenate([np.zeros_like(np.take(cs, [0], axis=axis)), cs], axis=axis)
            hi = np.take(cs, np.arange(2 * r + 1, 2 * r + 1 + n), axis=axis)
            lo = np.take(cs, np.arange(0, n), axis=axis)
            out = ((hi - lo) / (2 * r + 1)).astype(np.float32)
    return out[..., 0] if one else out


def main():
    base, w, h = load_raw(SRC_BASE)
    rgb = base[..., :3]
    print("BASE_IN mean", rgb.mean(axis=(0, 1)), "std", rgb.std(axis=(0, 1)), "min", rgb.min(), "max", rgb.max())
    lum = (rgb * np.array([0.299, 0.587, 0.114], dtype=np.float32)).sum(axis=-1, keepdims=True)
    # 1) soften hard rectangular field-patch boundaries, then restore mid-scale contrast
    soft = box_blur(rgb, 20, passes=2)
    rgb2 = rgb * 0.54 + soft * 0.46
    detail = rgb - soft
    rgb2 += detail * 0.55
    # 2) pull harsh saturated green toward natural olive-tan, lift crushed shadows
    lum2 = (rgb2 * np.array([0.299, 0.587, 0.114], dtype=np.float32)).sum(axis=-1, keepdims=True)
    rgb2 = rgb2 * 0.74 + lum2 * 0.26
    rgb2 = rgb2 * np.array([1.045, 1.00, 0.935], dtype=np.float32)
    rgb2 = rgb2 * 0.90 + 0.055
    # 3) macro tonal drift (breaks flat large areas) + fine granular micro-variation
    rng = np.random.default_rng(4404)
    low = rng.normal(0, 1, (h // 16, w // 16)).astype(np.float32)
    # bilinear upsample via einsum-free repeat + blur
    low = np.kron(low, np.ones((16, 16), dtype=np.float32))
    low = box_blur(low, 24, passes=2)
    low = (low - low.mean()) / (low.std() + 1e-6)
    macro = 1.0 + 0.075 * np.clip(low, -2.0, 2.0)
    fine = rng.normal(0, 0.016, (h, w, 1)).astype(np.float32)
    fine = box_blur(fine, 1, passes=1)
    rgb2 = rgb2 * macro[..., None] + fine
    rgb2 = np.clip(rgb2, 0.0, 1.0)
    out = base.copy(); out[..., :3] = rgb2; out[..., 3] = 1.0
    save_raw(out, w, h, os.path.join(RES_DIR, "Tex_P1GroundPBR_Base_V3.png"))
    print("BASE_OUT mean", rgb2.mean(axis=(0, 1)), "std", rgb2.std(axis=(0, 1)))

    # MS map: darken smoothness (alpha) for a matte, natural ground; keep metallic low/flat
    ms, mw, mh = load_raw(SRC_MS)
    print("MS_IN rgb mean", ms[..., :3].mean(axis=(0, 1)), "alpha mean/std", ms[..., 3].mean(), ms[..., 3].std(), "minmax", ms[..., 3].min(), ms[..., 3].max())
    ms2 = ms.copy()
    ms2[..., 0] = 0.0
    ms2[..., 1] = 1.0
    ms2[..., 2] = 1.0
    ms2[..., 3] = np.clip(0.16 + (ms[..., 3] - 0.12) * 0.34, 0.06, 0.40)
    save_raw(ms2, mw, mh, os.path.join(RES_DIR, "Tex_P1GroundPBR_MS_V3.png"))
    print("MS_OUT alpha mean/std", ms2[..., 3].mean(), ms2[..., 3].std())

    # Normal map: gently amplify micro-relief (renormalized)
    nrm, nw, nh = load_raw(SRC_N)
    xy_mean = nrm[..., :2].mean(axis=(0, 1)); xy_std = nrm[..., :2].std(axis=(0, 1))
    print("NORMAL_IN mean", nrm[..., :3].mean(axis=(0, 1)), "std", nrm[..., :3].std(axis=(0, 1)))
    n2 = nrm.copy()
    x = 0.5 + (nrm[..., 0] - 0.5) * 2.4
    y = 0.5 + (nrm[..., 1] - 0.5) * 2.4
    z = 0.5 + (nrm[..., 2] - 0.5) * 1.15
    vx = x * 2 - 1; vy = y * 2 - 1; vz = np.maximum(0.15, z * 2 - 1)
    l = np.sqrt(vx * vx + vy * vy + vz * vz) + 1e-6
    n2[..., 0] = (vx / l) * 0.5 + 0.5
    n2[..., 1] = (vy / l) * 0.5 + 0.5
    n2[..., 2] = (vz / l) * 0.5 + 0.5
    n2[..., 3] = 1.0
    save_raw(n2, nw, nh, os.path.join(RES_DIR, "Tex_P1GroundPBR_Normal_V3.png"))
    print("GROUND_V3_ALL_DONE")


if __name__ == "__main__":
    main()