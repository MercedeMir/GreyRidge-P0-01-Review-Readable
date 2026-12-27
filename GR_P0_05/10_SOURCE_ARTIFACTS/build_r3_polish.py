# -*- coding: utf-8 -*-
"""GR-P0-05 R4 targeted polish on top of frozen R3 models (R3/R2/legacy assets untouched).
- Opens each R3 .blend read-only, appends a small number of purposeful architectural details
  using the existing 8 material slots, joins into one mesh, cube-projects UVs, saves R4 .blend,
  exports R4 FBX into Assets/GreyRidge/Art/Resources/P1Buildings/R4/.
"""
import bpy, bmesh, math, json, os, time
from mathutils import Vector

ROOT = r"E:\Game_AI_Agent\GreyRidgeGame"
SRC_MODELS = os.path.join(ROOT, "Tools", "Blender", "P0_04_R2", "models")
DST_MODELS = os.path.join(ROOT, "Tools", "Blender", "P0_05", "models")
FBX_DIR = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "R4")
MANIFEST = r"E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE\r4_models_manifest.json"
PI = math.pi
OBJECTS = []
MATS = {}


def _activate(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj


def get_mat(name):
    m = MATS.get(name) or bpy.data.materials.get(name)
    if m is None:
        raise RuntimeError("missing material " + name)
    return m


def box(name, center, size, mat, bevel=0.025, rot=None):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=center)
    o = bpy.context.active_object
    o.name = name
    o.scale = size
    _activate(o)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel and min(size) > 0.045:
        md = o.modifiers.new("bev", "BEVEL")
        md.width = min(bevel, min(size) * 0.24)
        md.segments = 1
        md.limit_method = "ANGLE"
        md.angle_limit = math.radians(28)
        bpy.ops.object.modifier_apply(modifier=md.name)
    if rot:
        o.rotation_euler = rot
    o.data.materials.append(get_mat(mat))
    OBJECTS.append(o)
    return o


def cyl(name, center, r, h, mat, seg=20):
    bpy.ops.mesh.primitive_cone_add(vertices=seg, radius1=r, radius2=r, depth=h, location=center)
    o = bpy.context.active_object
    o.name = name
    for p in o.data.polygons:
        p.use_smooth = len(p.vertices) <= 4
    o.data.materials.append(get_mat(mat))
    OBJECTS.append(o)
    return o


def beam(name, p1, p2, w, d, mat, bevel=0.012):
    p1 = Vector(p1); p2 = Vector(p2)
    v = p2 - p1
    L = v.length
    if L < 1e-4:
        return None
    mid = (p1 + p2) * 0.5
    quat = Vector((0, 0, 1)).rotation_difference(v.normalized())
    return box(name, mid, (w, d, L), mat, bevel=bevel, rot=quat.to_euler())


def window_grid(name, center, width, height, cols, rows, normal="Y", frame=0.06, depth=0.09,
                glass_mat="M_BldGlass", frame_mat="M_BldDark", mullion=0.045):
    cx, cy, cz = center
    if normal in ("Y", "YN"):
        box(name + "_glass", (cx, cy, cz), (width, depth, height), glass_mat, bevel=0.01)
        box(name + "_ft", (cx, cy, cz + height / 2), (width + frame * 2, depth * 1.25, frame), frame_mat, bevel=0.012)
        box(name + "_fb", (cx, cy, cz - height / 2), (width + frame * 2, depth * 1.25, frame), frame_mat, bevel=0.012)
        box(name + "_fl", (cx - width / 2, cy, cz), (frame, depth * 1.25, height), frame_mat, bevel=0.012)
        box(name + "_fr", (cx + width / 2, cy, cz), (frame, depth * 1.25, height), frame_mat, bevel=0.012)
        for i in range(1, cols):
            xx = cx - width / 2 + width * i / cols
            box(name + "_mv", (xx, cy, cz), (mullion, depth * 1.1, height), frame_mat, bevel=0.008)
        for j in range(1, rows):
            zz = cz - height / 2 + height * j / rows
            box(name + "_mh", (cx, cy, zz), (width, depth * 1.1, mullion), frame_mat, bevel=0.008)
    else:
        box(name + "_glass", (cx, cy, cz), (depth, width, height), glass_mat, bevel=0.01)
        box(name + "_ft", (cx, cy, cz + height / 2), (depth * 1.25, width + frame * 2, frame), frame_mat, bevel=0.012)
        box(name + "_fb", (cx, cy, cz - height / 2), (depth * 1.25, width + frame * 2, frame), frame_mat, bevel=0.012)
        box(name + "_fl", (cx, cy - width / 2, cz), (depth * 1.25, frame, height), frame_mat, bevel=0.012)
        box(name + "_fr", (cx, cy + width / 2, cz), (depth * 1.25, frame, height), frame_mat, bevel=0.012)
        for i in range(1, cols):
            yy = cy - width / 2 + width * i / cols
            box(name + "_mv", (cx, yy, cz), (depth * 1.1, mullion, height), frame_mat, bevel=0.008)
        for j in range(1, rows):
            zz = cz - height / 2 + height * j / rows
            box(name + "_mh", (cx, cy, zz), (depth * 1.1, width, mullion), frame_mat, bevel=0.008)


# ---------------------------------------------------------------- V14 ArmorFactory
def polish_armor():
    cx, cy = -0.6, -0.2
    hall_x0, hall_x1, hall_d = -3.0, 1.8, 4.2
    eave, ridge = 3.36, 5.18
    # 1) continuous eave gutters + downspouts (break the hard roof/wall junction, readable in RTS)
    gy_f = cy + hall_d / 2 + 0.42   # outer eave front y=2.32
    gy_b = cy - hall_d / 2 - 0.44   # outer eave rear y=-2.74
    gx0, gx1 = hall_x0 - 0.44, hall_x1 + 0.44
    gcx, glen = (gx0 + gx1) / 2, (gx1 - gx0)
    for yy, tag in ((gy_f, "f"), (gy_b, "b")):
        box("r4_gutter_" + tag, (gcx, yy, eave - 0.055), (glen, 0.13, 0.14), "M_BldMetal", bevel=0.03)
        box("r4_gutter_lip_" + tag, (gcx, yy + (0.045 if tag == "f" else -0.045), eave + 0.005), (glen, 0.055, 0.045), "M_BldDark", bevel=0.01)
    for xx in (gx1 - 0.22, gx0 + 0.15):
        box("r4_downpipe_f", (xx, gy_f - 0.12, (eave - 0.55) / 2 + 0.15), (0.085, 0.085, eave - 0.55), "M_BldMetal", bevel=0.015)
        box("r4_downpipe_f_shoe", (xx, gy_f - 0.20, 0.34), (0.14, 0.24, 0.09), "M_BldMetal", bevel=0.02)
    for xx in (gx1 - 0.22, -1.9):
        box("r4_downpipe_b", (xx, gy_b + 0.12, (eave - 0.55) / 2 + 0.15), (0.085, 0.085, eave - 0.55), "M_BldMetal", bevel=0.015)
    # 2) ridge cap segments on unobstructed ridge stretches
    for xa, xb in ((-2.92, -2.14), (-0.44, 2.16)):
        box("r4_ridge_cap", ((xa + xb) / 2, cy, ridge + 0.075), (xb - xa, 0.30, 0.08), "M_BldMetal", bevel=0.025)
    # 3) east facade structural piers at window band edges + concrete base plinth wrap
    for yy in (-1.22, 1.02):
        box("r4_east_pier", (hall_x1 + 0.085, yy, 1.72), (0.20, 0.24, 2.70), "M_BldConcrete", bevel=0.03)
        box("r4_east_pier_foot", (hall_x1 + 0.10, yy, 0.42), (0.28, 0.32, 0.36), "M_BldConcrete", bevel=0.03)
    # rear annex (x 1.8..3.9) horizontal concrete band
    box("r4_annex_band", (2.85, -2.40, 1.74), (2.05, 0.06, 0.16), "M_BldConcrete", bevel=0.02)
    box("r4_annex_plinth", (2.85, -2.40, 0.34), (2.10, 0.10, 0.38), "M_BldConcrete", bevel=0.025)
    # 4) left wing roof edge coping (turns flat slab into finished parapet)
    wcx, wcy = -3.625, 0.0
    for yy in (-2.50, 2.50):
        box("r4_wing_coping_y", (wcx, yy, 2.57), (1.68, 0.10, 0.09), "M_BldMetal", bevel=0.02)
    for xx in (-4.43, -2.82):
        box("r4_wing_coping_x", (xx, wcy, 2.57), (0.10, 5.10, 0.09), "M_BldMetal", bevel=0.02)
    # 5) front office facade: rain hood/cornice over windows + wall-mounted lamp conduit (clean)
    box("r4_front_cornice", (1.15, cy + hall_d / 2 + 0.07, 2.94), (1.15, 0.22, 0.10), "M_BldConcrete", bevel=0.02)


# ---------------------------------------------------------------- V15A ArtilleryFactory
def polish_artillery():
    # main hall: hx0=-3.3, hx1=2.5, hd=4.5, hcy=-0.05, eave 3.28
    hx0, hx1, hd, hcy, eave = -3.3, 2.5, 4.5, -0.05, 3.28
    # 1) eave cornice & gutters on east/west and front/rear
    for xx in (hx0 - 0.06, hx1 + 0.06):
        box("r4_art_cornice_x", (xx, hcy, eave - 0.06), (0.26, hd + 0.14, 0.15), "M_BldConcrete", bevel=0.03)
        box("r4_art_gutter_x", (xx + (0.10 if xx > 0 else -0.10), hcy, eave - 0.16), (0.12, hd + 0.10, 0.12), "M_BldMetal", bevel=0.025)
    # 2) east facade concrete fins / buttresses between window bays and loading doors
    for yy in (-2.12, -0.98, 0.92, 1.98):
        box("r4_art_fin", (hx1 + 0.11, yy, 1.62), (0.24, 0.22, 2.62), "M_BldConcrete", bevel=0.03)
        box("r4_art_fin_foot", (hx1 + 0.15, yy, 0.42), (0.34, 0.30, 0.44), "M_BldConcrete", bevel=0.035)
    # 3) high-level concrete frieze band under eave on east & west walls
    for xx in (hx0 - 0.04, hx1 + 0.04):
        box("r4_art_frieze", (xx, hcy, eave - 0.30), (0.10, hd - 0.06, 0.24), "M_BldStripe", bevel=0.02)
    # 4) rear wall service louver bank (adds facade depth on back side)
    window_grid("r4_art_rear_louver", ((-0.4), hcy - hd / 2 - 0.055, 2.55), 2.2, 0.62, 4, 1, normal="Y",
                glass_mat="M_BldDark", frame_mat="M_BldMetal", mullion=0.05)
    # 5) sawtooth valley rain gutter channels (3 spans, add deliberate roof rhythm without dense ribs)
    for xx in (-1.78, 0.0, 1.78):
        box("r4_art_valley_gutter", (xx, hcy, eave + 0.02), (0.16, hd + 0.05, 0.12), "M_BldMetal", bevel=0.025)
    # 6) roof walkway handrail along east sawtooth high edge? keep light: 2 roof ridge caps
    for yy in (hcy + 1.30, hcy - 1.30):
        box("r4_art_roof_seam", (hx1 - 0.55, yy, eave + 0.34), (0.09, 0.90, 0.09), "M_BldMetal", bevel=0.02)


# ---------------------------------------------------------------- V15B ResearchCenter
def polish_research():
    wx0, wx1 = 0.05, 4.25; wy0, wy1 = -2.35, 1.15
    wcx, wcy = (wx0 + wx1) / 2, (wy0 + wy1) / 2
    wbase, wz1 = 0.46, 3.02
    # 1) rear (-Y) window ribbons: break the blank rear wall and match front rhythm
    window_grid("r4_res_win_rear_hi", (wcx, wy0 - 0.055, 2.42), 3.05, 0.64, 6, 1, normal="Y")
    window_grid("r4_res_win_rear_lo", (wcx + 0.15, wy0 - 0.055, 1.30), 2.35, 0.66, 4, 1, normal="Y")
    box("r4_res_rear_band", (wcx, wy0 - 0.20, 1.86), (wx1 - wx0 + 0.08, 0.38, 0.16), "M_BldConcrete", bevel=0.03)
    box("r4_res_rear_sill", (wcx, wy0 - 0.13, 1.94), (wx1 - wx0 - 0.10, 0.14, 0.08), "M_BldConcrete", bevel=0.015)
    # 2) east facade: projecting vertical concrete fins and a full-height corner frame
    for yy in (-2.20, -1.80, 0.52, 1.00):
        box("r4_res_east_fin", (wx1 + 0.16, yy, 1.74), (0.28, 0.20, 2.56), "M_BldConcrete", bevel=0.03)
        box("r4_res_east_fin_cap", (wx1 + 0.17, yy, wz1 - 0.02), (0.34, 0.26, 0.10), "M_BldBody", bevel=0.02)
        box("r4_res_east_fin_foot", (wx1 + 0.19, yy, 0.52), (0.36, 0.28, 0.30), "M_BldConcrete", bevel=0.03)
    # horizontal concrete frame around east lower window
    box("r4_res_east_sill", (wx1 + 0.14, -0.35, 0.62), (0.26, 1.45, 0.12), "M_BldConcrete", bevel=0.025)
    # 3) dome springline ring: physically seats the glazed dome on the drum collar
    rcx, rcy = -1.95, -0.40
    Rd = 1.85
    dome_cz = 2.84
    cyl("r4_res_spring_ring", (rcx, rcy, dome_cz - 0.03), Rd + 0.19, 0.14, "M_BldConcrete", seg=36)
    cyl("r4_res_spring_band", (rcx, rcy, dome_cz + 0.055), Rd + 0.055, 0.055, "M_BldMetal", seg=36)
    # 4) wing roof edge coping (clean silhouette from RTS)
    for yy in (wy0 - 0.28, wy1 + 0.28):
        box("r4_res_coping_y", (wcx, yy, wz1 + 0.19), (wx1 - wx0 + 0.68, 0.10, 0.09), "M_BldMetal", bevel=0.02)
    for xx in (wx0 - 0.28, wx1 + 0.28):
        box("r4_res_coping_x", (xx, wcy, wz1 + 0.19), (0.10, wy1 - wy0 + 0.66, 0.09), "M_BldMetal", bevel=0.02)
    # 5) rooftop HVAC louver screen (hides boxy equipment, adds mechanical texture)
    hx, hy, hz = 3.55, -1.75, wz1 + 0.42
    for sx in (-1, 1):
        box("r4_res_hvac_fin", (hx + sx * 0.58, hy, hz + 0.04), (0.07, 0.95, 0.40), "M_BldMetal", bevel=0.02)
    box("r4_res_hvac_fin_b", (hx, hy - 0.46, hz + 0.04), (1.18, 0.07, 0.40), "M_BldMetal", bevel=0.02)
    # 6) link block transition band between rotunda and atrium/wing
    box("r4_res_link_band", (0.15, -0.30, 2.10), (0.92, 2.26, 0.12), "M_BldConcrete", bevel=0.025)
    box("r4_res_link_base", (0.15, -0.30, 0.62), (0.96, 2.28, 0.32), "M_BldConcrete", bevel=0.03)


BUILDERS = [
    ("ArmorFactory_R4", "ArmorFactory_R3", polish_armor),
    ("ArtilleryFactory_R4", "ArtilleryFactory_R3", polish_artillery),
    ("ResearchCenter_R4", "ResearchCenter_R3", polish_research),
]


def run_one(name, src, fn):
    bpy.ops.wm.open_mainfile(filepath=os.path.join(SRC_MODELS, src + ".blend"))
    OBJECTS.clear()
    MATS.clear()
    MATS.update({m.name: m for m in bpy.data.materials})
    meshes = [o for o in bpy.data.objects if o.type == "MESH"]
    assert len(meshes) == 1, "expected single merged mesh, got %d" % len(meshes)
    base = meshes[0]
    base_slots_before = [s.material.name if s.material else None for s in base.material_slots]
    added = 0
    fn()
    added = len(OBJECTS)
    # select base + details, active = base, join
    bpy.ops.object.select_all(action="DESELECT")
    base.select_set(True)
    for o in OBJECTS:
        if o.name in bpy.data.objects:
            o.select_set(True)
    bpy.context.view_layer.objects.active = base
    bpy.ops.object.join()
    base = bpy.context.active_object
    base.name = name
    base.data.name = name + "_Mesh"
    # apply transforms and cube-project UV (same convention as R3: 2 m tile)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.cube_project(cube_size=2.0, correct_aspect=True, clip_to_bounds=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    base.data.calc_loop_triangles()
    mn = Vector((1e9, 1e9, 1e9)); mx = Vector((-1e9, -1e9, -1e9))
    for v in base.data.vertices:
        for i in range(3):
            mn[i] = min(mn[i], v.co[i]); mx[i] = max(mx[i], v.co[i])
    slots_after = [s.material.name if s.material else None for s in base.material_slots]
    os.makedirs(DST_MODELS, exist_ok=True); os.makedirs(FBX_DIR, exist_ok=True)
    blend = os.path.join(DST_MODELS, name + ".blend")
    bpy.ops.wm.save_as_mainfile(filepath=blend)
    fbx = os.path.join(FBX_DIR, name + ".fbx")
    bpy.ops.object.select_all(action="DESELECT")
    base.select_set(True); bpy.context.view_layer.objects.active = base
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={"MESH"},
                             axis_forward="-Z", axis_up="Y", apply_scale_options="FBX_SCALE_ALL",
                             mesh_smooth_type="FACE", use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_space_transform=False)
    info = {
        "name": name, "source": src + ".blend", "addedParts": added,
        "verts": len(base.data.vertices), "trisBlender": len(base.data.loop_triangles),
        "materials": slots_after, "slotsBefore": base_slots_before,
        "boundsBlender": {"min": [round(x, 3) for x in mn], "max": [round(x, 3) for x in mx],
                          "size": [round(mx[i] - mn[i], 3) for i in range(3)]},
        "fbx": fbx, "fbxBytes": os.path.getsize(fbx),
        "blend": blend, "blendBytes": os.path.getsize(blend),
    }
    print("R4_MODEL_DONE", json.dumps(info, ensure_ascii=False))
    return info


if __name__ == "__main__":
    t0 = time.time()
    out = []
    for nm, src, fn in BUILDERS:
        out.append(run_one(nm, src, fn))
    with open(MANIFEST, "w", encoding="utf-8") as f:
        json.dump({"generatedAt": time.strftime("%Y-%m-%d %H:%M:%S"), "models": out}, f, ensure_ascii=False, indent=2)
    print("ALL_R4_MODELS_DONE sec=%.1f" % (time.time() - t0))