"""Stage GR-DEV-01-R6-ART-REWORK-02 CC0 scan models / PBR textures / baked ground maps into DEV01 Unity project."""
import os, shutil, json, hashlib
from PIL import Image
import numpy as np

SRC_ROOT = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets"
EXPORT = os.path.join(SRC_ROOT, "unity_export")
PH_TEX = os.path.join(SRC_ROOT, "polyhaven_tex")
DST = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01\Assets\GreyRidge\Art\Rework02"
DIRS = {k: os.path.join(DST, k) for k in ("Models", "Textures", "Ground")}
for d in DIRS.values(): os.makedirs(d, exist_ok=True)

def sha(p):
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""): h.update(b)
    return h.hexdigest()

records = {"models": [], "textures": []}

def make_ms_ao(arm_path, ms_path, ao_path):
    im = Image.open(arm_path).convert("RGB")
    a = np.asarray(im).astype(np.float32) / 255.0
    ao = Image.fromarray((np.clip(a[..., 0], 0, 1) * 255 + 0.5).astype(np.uint8)).convert("L")
    ao.save(ao_path, quality=90)
    # URP/Lit metallic-smoothness map: R=metallic, A=smoothness (1-roughness)
    smooth = np.clip(1.0 - a[..., 1], 0, 1)
    metal = np.clip(a[..., 2], 0, 1) if a[..., 2].std() > 0.01 else np.zeros_like(a[..., 0])
    rgba = np.zeros(a.shape[:2] + (4,), dtype=np.uint8)
    rgba[..., 0] = (metal * 255 + 0.5).astype(np.uint8)
    rgba[..., 3] = (smooth * 255 + 0.5).astype(np.uint8)
    Image.fromarray(rgba, "RGBA").save(ms_path)

# 1) models
mc = 0
for f in sorted(os.listdir(os.path.join(EXPORT, "models"))):
    if not f.endswith(".fbx"): continue
    src = os.path.join(EXPORT, "models", f); dst = os.path.join(DIRS["Models"], f)
    shutil.copy2(src, dst)
    records["models"].append({"file": f, "bytes": os.path.getsize(dst), "sha256": sha(dst)})
    mc += 1

# 2) poly haven model textures already packed in unity_export/tex
tc = 0
tex_src = os.path.join(EXPORT, "tex")
for f in sorted(os.listdir(tex_src)):
    if not f.endswith(".jpg"): continue
    src = os.path.join(tex_src, f); dst = os.path.join(DIRS["Textures"], f)
    shutil.copy2(src, dst)
    if f.endswith("_arm.jpg"):
        base = f[:-8]
        make_ms_ao(src, os.path.join(DIRS["Textures"], base + "_ms.png"), os.path.join(DIRS["Textures"], base + "_ao.jpg"))
    records["textures"].append({"file": f, "bytes": os.path.getsize(dst), "sha256": sha(dst)}); tc += 1

# 3) additional CC0 PBR textures for house / factory / props / ground detail
EXTRA = ["damaged_plaster", "worn_cracked_plaster", "broken_brick_wall", "worn_brick_wall", "clay_roof_tiles_02",
         "grey_roof_tiles_02", "rusty_corrugated_iron", "worn_corrugated_iron", "concrete_floor_worn_001",
         "weathered_brown_planks", "old_stone_wall", "rusty_metal_02", "metal_plate_02"]
for asset in EXTRA:
    for key, suffix in (("Diffuse", "diff"), ("nor_gl", "nor_gl"), ("arm", "arm")):
        src = os.path.join(PH_TEX, asset, f"{asset}_{key}_2k.jpg")
        if not os.path.exists(src): raise FileNotFoundError(src)
        dst = os.path.join(DIRS["Textures"], f"PH_{asset}_{suffix}.jpg")
        shutil.copy2(src, dst)
        if suffix == "arm":
            make_ms_ao(src, os.path.join(DIRS["Textures"], f"PH_{asset}_ms.png"), os.path.join(DIRS["Textures"], f"PH_{asset}_ao.jpg"))
        records["textures"].append({"file": os.path.basename(dst), "bytes": os.path.getsize(dst), "sha256": sha(dst)}); tc += 1

# 4) ground detail layer textures (macro ground maps come from unity_export/ground)
DETAIL = {"Detail_Grass": "grass_path_2", "Detail_Gravel": "gravel_road", "Detail_Mud": "muddy_tracks", "Detail_Litter": "forest_floor"}
for prefix, asset in DETAIL.items():
    for key, suffix in (("Diffuse", "diff"), ("nor_gl", "nor_gl")):
        src = os.path.join(PH_TEX, asset, f"{asset}_{key}_2k.jpg")
        dst = os.path.join(DIRS["Textures"], f"{prefix}_{suffix}.jpg")
        shutil.copy2(src, dst)
        records["textures"].append({"file": os.path.basename(dst), "bytes": os.path.getsize(dst), "sha256": sha(dst)}); tc += 1

# 5) ground macro maps
for f in ("GroundR2_Albedo.jpg", "GroundR2_NormalGL.jpg", "GroundR2_ARM.jpg", "GroundR2_Control.png", "ground_bake_meta.json"):
    src = os.path.join(EXPORT, "ground", f); dst = os.path.join(DIRS["Ground"], f)
    shutil.copy2(src, dst)
    if f != "ground_bake_meta.json":
        records["textures"].append({"file": "Ground/" + f, "bytes": os.path.getsize(dst), "sha256": sha(dst)}); tc += 1

# 6) copies of provenance registries into project folder (plain reference data, not runtime)
prov_dir = os.path.join(DST, "Provenance"); os.makedirs(prov_dir, exist_ok=True)
for f in ("polyhaven/asset_registry.json", "polyhaven_tex/texture_registry.json", "unity_export/assets_manifest.json", "unity_export/ground/ground_bake_meta.json"):
    src = os.path.join(SRC_ROOT, f)
    if os.path.exists(src): shutil.copy2(src, os.path.join(prov_dir, os.path.basename(f)))

summary = {"models": mc, "textures_staged": tc, "models_dir": DIRS["Models"], "records": records}
open(os.path.join(SRC_ROOT, "stage_manifest.json"), "w", encoding="utf-8").write(json.dumps(summary, indent=2))
print("staged models", mc, "textures", tc, "total tex bytes MB", round(sum(t["bytes"] for t in records["textures"]) / 1e6, 1), flush=True)