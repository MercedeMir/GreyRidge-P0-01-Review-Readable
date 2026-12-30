"""Blender headless: convert CC0 Poly Haven glTF assets into decimated, normalized Unity-ready FBX + manifest.
Run: blender -b --factory-startup --python prep_models.py -- [export names...]
"""
import bpy, sys, os, json, math, shutil, time, re
from mathutils import Vector

ROOT = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets"
SRC = os.path.join(ROOT, "polyhaven")
OUT = os.path.join(ROOT, "unity_export")
MDIR = os.path.join(OUT, "models"); TDIR = os.path.join(OUT, "tex")
os.makedirs(MDIR, exist_ok=True); os.makedirs(TDIR, exist_ok=True)

# helpers
def tex(asset, stem):
    return f"{asset}_{stem}_2k.jpg" if stem else f"{asset}_2k.jpg"

def slot(asset, name, kind, stem_prefix=""):
    # stem_prefix like 'leaves' -> file {asset}_leaves_diff_2k.jpg; '' -> {asset}_diff_2k.jpg
    p = (stem_prefix + "_") if stem_prefix else ""
    return {
        "slot": name, "kind": kind,
        "diff": f"{asset}_{p}diff_2k.jpg",
        "nor": f"{asset}_{p}nor_gl_2k.jpg",
        "arm": f"{asset}_{p}arm_2k.jpg",
    }

EXPORTS = [
    # ---------------- trees ----------------
    {"name": "tree_acacia", "asset": "tree_small_02", "object": "tree_small_02_LOD0", "ratio": 0.045, "target_h": 6.2,
     "slots": [slot("tree_small_02", "tree_small_02_leaves", "foliage", "leaves"),
               slot("tree_small_02", "tree_small_02_branches", "surface", "branch"),
               slot("tree_small_02", "tree_small_02_trunk", "surface", "")]},
    {"name": "tree_oak_a", "asset": "island_tree_01", "object": "island_tree_01_LOD0", "ratio": 0.070, "target_h": 8.6,
     "slots": [slot("island_tree_01", "island_tree_01_leaves", "foliage", "leaves"),
               slot("island_tree_01", "island_tree_01_branches", "surface", "branches"),
               slot("island_tree_01", "island_tree_01", "surface", "")]},
    {"name": "tree_oak_b", "asset": "island_tree_02", "object": "island_tree_02_LOD0", "ratio": 0.090, "target_h": 7.2,
     "slots": [slot("island_tree_02", "island_tree_02_leaves", "foliage", "leaves"),
               slot("island_tree_02", "island_tree_02_branches", "surface", "branches"),
               slot("island_tree_02", "island_tree_02", "surface", "")]},
    {"name": "tree_jacaranda", "asset": "jacaranda_tree", "object": "jacaranda_tree_LOD0", "ratio": 0.033, "target_h": 10.2,
     "slots": [slot("jacaranda_tree", "jacaranda_tree_leaves", "foliage", "leaves"),
               slot("jacaranda_tree", "jacaranda_tree_branches", "surface", "branches"),
               slot("jacaranda_tree", "jacaranda_tree_trunk", "surface", "trunk")]},
    {"name": "tree_fir_a", "asset": "fir_tree_01", "object": "fir_tree_01_a_LOD0", "ratio": 0.026, "target_h": 15.5,
     "slots": [slot("fir_tree_01", "fir_tree_01_twig", "foliage", "twig"),
               slot("fir_tree_01", "fir_tree_01_bark", "surface", "bark"),
               slot("fir_tree_01", "fir_tree_01_trunk_a", "surface", "trunk_a"),
               slot("fir_tree_01", "fir_tree_01_dead_branches", "surface", "bark")]},
    {"name": "tree_fir_c", "asset": "fir_tree_01", "object": "fir_tree_01_c_LOD0", "ratio": 0.22, "target_h": 12.8,
     "slots": [slot("fir_tree_01", "fir_tree_01_twig", "foliage", "twig"),
               slot("fir_tree_01", "fir_tree_01_bark", "surface", "bark"),
               slot("fir_tree_01", "fir_tree_01_dead_branches", "surface", "bark"),
               slot("fir_tree_01", "fir_tree_01_trunk_c", "surface", "trunk_b")]},
    {"name": "dead_log", "asset": "dead_tree_trunk_02", "object": "dead_tree_trunk_02", "ratio": 0.45, "target_h": None,
     "slots": [slot("dead_tree_trunk_02", "dead_tree_trunk_02", "surface", "")]},
    # ---------------- rocks ----------------
    {"name": "boulder_hero", "asset": "boulder_01", "object": "boulder_01", "ratio": 1.0, "target_h": None,
     "slots": [slot("boulder_01", "boulder_01", "surface", "")]},
    {"name": "boulder_nama_a", "asset": "namaqualand_boulder_02", "object": "boulder_02", "ratio": 0.35, "target_h": None,
     "slots": [slot("namaqualand_boulder_02", "boulder_02", "surface", "")]},
    {"name": "boulder_nama_b", "asset": "namaqualand_boulder_03", "object": "boulder_03_LOD0", "ratio": 0.40, "target_h": None,
     "slots": [slot("namaqualand_boulder_03", "boulder_03", "surface", "")]},
    {"name": "rock_face", "asset": "rock_face_01", "object": "rock_face_01", "ratio": 1.0, "target_h": None,
     "slots": [slot("rock_face_01", "rock_face_01", "surface", "")]},
    # shrubs / undergrowth
    {"name": "bush_rooibos_a", "asset": "wild_rooibos_bush", "object": "wild_rooibos_bush_a", "ratio": 0.80, "target_h": None,
     "slots": [slot("wild_rooibos_bush", "wild_rooibos_bush_twigs", "foliage", ""),
               slot("wild_rooibos_bush", "wild_rooibos_bush_leaves", "foliage", ""),
               slot("wild_rooibos_bush", "wild_rooibos_bush", "surface", "")]},
    {"name": "bush_rooibos_b", "asset": "wild_rooibos_bush", "object": "wild_rooibos_bush_b", "ratio": 0.80, "target_h": None,
     "slots": [slot("wild_rooibos_bush", "wild_rooibos_bush_twigs", "foliage", ""),
               slot("wild_rooibos_bush", "wild_rooibos_bush_leaves", "foliage", ""),
               slot("wild_rooibos_bush", "wild_rooibos_bush", "surface", "")]},
    {"name": "bush_rooibos_c", "asset": "wild_rooibos_bush", "object": "wild_rooibos_bush_c", "ratio": 0.80, "target_h": None,
     "slots": [slot("wild_rooibos_bush", "wild_rooibos_bush_twigs", "foliage", ""),
               slot("wild_rooibos_bush", "wild_rooibos_bush_leaves", "foliage", ""),
               slot("wild_rooibos_bush", "wild_rooibos_bush", "surface", "")]},
    {"name": "shrub02_a", "asset": "shrub_02", "object": "shrub_02_a", "ratio": 0.70, "target_h": None,
     "slots": [slot("shrub_02", "shrub_02", "foliage", "")]},
    {"name": "shrub02_b", "asset": "shrub_02", "object": "shrub_02_b", "ratio": 0.70, "target_h": None,
     "slots": [slot("shrub_02", "shrub_02", "foliage", "")]},
    {"name": "shrub02_c", "asset": "shrub_02", "object": "shrub_02_c", "ratio": 0.70, "target_h": None,
     "slots": [slot("shrub_02", "shrub_02", "foliage", "")]},
    {"name": "shrub03_a", "asset": "shrub_03", "object": "shrub_03_a", "ratio": 0.70, "target_h": None,
     "slots": [slot("shrub_03", "shrub_03", "foliage", "")]},
    {"name": "shrub04_a", "asset": "shrub_04", "object": "shrub_04_a", "ratio": 0.70, "target_h": None,
     "slots": [slot("shrub_04", "shrub_04", "foliage", "")]},
    {"name": "fern_a", "asset": "fern_02", "object": "fern_02_a", "ratio": 1.0, "target_h": None,
     "slots": [slot("fern_02", "fern_02", "foliage", "")]},
    {"name": "fern_b", "asset": "fern_02", "object": "fern_02_b", "ratio": 1.0, "target_h": None,
     "slots": [slot("fern_02", "fern_02", "foliage", "")]},
    {"name": "weed_a", "asset": "weed_plant_02", "object": "weed_plant_02_a_LOD0", "ratio": 1.0, "target_h": None,
     "slots": [slot("weed_plant_02", "weed_plant_02", "foliage", "")]},
]
# rock sets: export all distinct rock objects
for i in range(1, 7):
    EXPORTS.append({"name": f"rock_m01_{i:02d}", "asset": "rock_moss_set_01", "object": f"rock_moss_set_01_rock{i:02d}",
                    "ratio": 1.0, "target_h": None,
                    "slots": [slot("rock_moss_set_01", "rock_moss_set_01", "surface", "")]})
for i in range(7, 14):
    EXPORTS.append({"name": f"rock_m02_{i:02d}", "asset": "rock_moss_set_02", "object": f"rock_moss_set_02_rock{i:02d}",
                    "ratio": 1.0, "target_h": None,
                    "slots": [slot("rock_moss_set_02", "rock_moss_set_02", "surface", "")]})

def prepare_textures(exp):
    adir = os.path.join(SRC, exp["asset"], "textures")
    out_slots = []
    for s in exp["slots"]:
        rec = {"slot": s["slot"], "kind": s["kind"]}
        for key in ("diff", "nor", "arm"):
            src = os.path.join(adir, s[key])
            if not os.path.exists(src):
                if key == "arm":
                    # prebuilt ARM (R=AO 255, G=rough, B=metal 0) already prepared by system Python
                    pre = os.path.join(TDIR, f"{exp['asset']}_arm.jpg")
                    if os.path.exists(pre):
                        rec[key] = f"{exp['asset']}_arm"
                        continue
                if key == "nor":
                    rec[key] = None; continue
                raise FileNotFoundError(src)
            stem = os.path.splitext(os.path.basename(src))[0].replace("_2k", "")
            dst = os.path.join(TDIR, stem + ".jpg")
            if not os.path.exists(dst):
                shutil.copy2(src, dst)
            rec[key] = stem
        out_slots.append(rec)
    return out_slots

def import_asset(asset):
    adir = os.path.join(SRC, asset)
    gl = [os.path.join(adir, n) for n in os.listdir(adir) if n.endswith(".gltf")][0]
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=gl)

def export_one(exp, cached_objs):
    ob = cached_objs.get(exp["object"])
    if ob is None:
        # fallback prefix search
        cands = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(exp["object"])]
        if not cands: raise RuntimeError("object missing " + exp["object"])
        ob = cands[0]
    bpy.ops.object.select_all(action='DESELECT')
    ob.hide_set(False); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    # clear modifiers and apply transforms
    for m in list(ob.modifiers): ob.modifiers.remove(m)
    # work on baked copy mesh so other exports sharing same mesh aren't affected
    ob2 = ob.copy(); ob2.data = ob.data.copy(); bpy.context.collection.objects.link(ob2)
    ob2.select_set(False); ob.select_set(False); ob2.select_set(True); bpy.context.view_layer.objects.active = ob2
    before = sum(len(p.vertices) - 2 for p in ob2.data.polygons)
    mat_names = [m.name if m else "" for m in ob2.data.materials]
    # verify slots exist
    ratio = exp["ratio"]
    if ratio < 0.999:
        mod = ob2.modifiers.new("Decimate", "DECIMATE"); mod.decimate_type = 'COLLAPSE'; mod.ratio = ratio; mod.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier=mod.name)
    # transform apply
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    after = sum(len(p.vertices) - 2 for p in ob2.data.polygons)
    # bounds in local space
    xs = [v.co.x for v in ob2.data.vertices]; ys = [v.co.y for v in ob2.data.vertices]; zs = [v.co.z for v in ob2.data.vertices]
    minx, maxx = min(xs), max(xs); miny, maxy = min(ys), max(ys); minz, maxz = min(zs), max(zs)
    cx = (minx + maxx) * 0.5; cy = (miny + maxy) * 0.5; h = maxz - minz; w = maxx - minx; d = maxy - miny
    s = 1.0
    if exp.get("target_h"):
        s = exp["target_h"] / max(1e-5, h)
    for v in ob2.data.vertices:
        v.co.x = (v.co.x - cx) * s
        v.co.y = (v.co.y - cy) * s
        v.co.z = (v.co.z - minz) * s
    ob2.data.update()
    # rename materials with export prefix? keep original names (unique across assets)
    # export FBX
    out_fbx = os.path.join(MDIR, exp["name"] + ".fbx")
    bpy.ops.export_scene.fbx(filepath=out_fbx, use_selection=True, object_types={'MESH'},
                             apply_scale_options='FBX_SCALE_UNITS', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=False, use_mesh_modifiers=False, path_mode='AUTO', embed_textures=False,
                             mesh_smooth_type='FACE', use_custom_props=False)
    # remove temp object to keep scene light
    bpy.data.objects.remove(ob2, do_unlink=True)
    slots = prepare_textures(exp)
    # verify slot order/names matches manifest
    rec = {"name": exp["name"], "fbx": exp["name"] + ".fbx", "source_asset": exp["asset"], "source_object": exp["object"],
           "source_license": "CC0 1.0 Universal (Poly Haven)",
           "decimate_ratio": ratio, "tris_before": before, "tris_after": after,
           "height_scale": s, "dimensions_m": [round(w * s, 3), round(d * s, 3), round(h * s, 3)],
           "material_order_blender": mat_names, "slots": slots}
    print(f"[EXPORT] {exp['name']} tris {before}->{after} dims={rec['dimensions_m']} slots={mat_names}", flush=True)
    return rec

if __name__ == "__main__":
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    manifest_path = os.path.join(OUT, "assets_manifest.json")
    manifest = json.loads(open(manifest_path, encoding="utf-8").read()) if os.path.exists(manifest_path) else {}
    by_asset = {}
    for e in EXPORTS:
        if argv and e["name"] not in argv: continue
        by_asset.setdefault(e["asset"], []).append(e)
    for asset, exps in by_asset.items():
        t0 = time.time()
        print(f"[IMPORT] {asset} ({len(exps)} exports)", flush=True)
        import_asset(asset)
        objs = {o.name: o for o in bpy.data.objects if o.type == "MESH"}
        for e in exps:
            try:
                rec = export_one(e, objs)
                rec["fbx_bytes"] = os.path.getsize(os.path.join(MDIR, rec["fbx"]))
                import hashlib
                rec["fbx_sha256"] = hashlib.sha256(open(os.path.join(MDIR, rec["fbx"]), "rb").read()).hexdigest()
                manifest[e["name"]] = rec
                open(manifest_path, "w", encoding="utf-8").write(json.dumps(manifest, indent=2))
            except Exception as ex:
                print("[FAIL]", e["name"], repr(ex), flush=True)
        print(f"[DONE] {asset} in {time.time()-t0:.1f}s", flush=True)
    print("manifest exports:", len(manifest), flush=True)