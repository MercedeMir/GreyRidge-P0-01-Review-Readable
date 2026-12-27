# -*- coding: utf-8 -*-
"""GR-P0-03 Task C: build R2 buildings (V14 ArmorFactory, V15A ArtilleryFactory, V15B ResearchCenter).

Creates continuous, beveled, multi-material R2 meshes with real structural detail.
Coordinates: Blender X=width, Y=depth (front = +Y -> Unity -Z camera side), Z=up. Units = meters.
Outputs: blend + FBX into Tools/Blender/P0_03_R2/models and Unity Assets/GreyRidge/Art/Resources/P1Buildings/R2.
Run: blender.exe -b --python build_r2_buildings.py -- [--only V14] [--render]
"""
import bpy, bmesh, math, os, sys, json, datetime
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
MODEL_DIR = os.path.join(HERE, "models")
PREVIEW_DIR = os.path.join(HERE, "preview")
UNITY_FBX_DIR = r"E:\Game_AI_Agent\GreyRidgeGame\Assets\GreyRidge\Art\Resources\P1Buildings\R3"
for d in (MODEL_DIR, PREVIEW_DIR, UNITY_FBX_DIR):
    os.makedirs(d, exist_ok=True)

MAT_DEF = {
    "M_BldBody": (0.32, 0.44, 0.56, 0.55, 0.35),
    "M_BldRoof": (0.24, 0.29, 0.34, 0.60, 0.35),
    "M_BldStripe": (0.86, 0.68, 0.22, 0.20, 0.45),
    "M_BldConcrete": (0.55, 0.56, 0.55, 0.02, 0.82),
    "M_BldMetal": (0.50, 0.53, 0.55, 0.88, 0.42),
    "M_BldDark": (0.12, 0.14, 0.16, 0.45, 0.55),
    "M_BldGlass": (0.10, 0.22, 0.28, 0.25, 0.15),
    "M_BldWood": (0.42, 0.30, 0.18, 0.00, 0.78),
}
PI = math.pi
OBJECTS = []
MATS = {}
DO_RENDER = False


def get_mat(name):
    if name in MATS:
        return MATS[name]
    r, g, b, metallic, rough = MAT_DEF[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = (r, g, b, 1.0)
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = rough
    MATS[name] = m
    return m


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    OBJECTS.clear()
    MATS.clear()


def _activate(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj


def box(name, center, size, mat, bevel=0.03, rot=None, smooth=False, seg=1):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=center)
    o = bpy.context.active_object
    o.name = name
    o.scale = size
    _activate(o)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel and min(size) > 0.05:
        bw = min(bevel, min(size) * 0.24)
        md = o.modifiers.new("bev", "BEVEL")
        md.width = bw
        md.segments = seg
        md.limit_method = "ANGLE"
        md.angle_limit = math.radians(28)
        bpy.ops.object.modifier_apply(modifier=md.name)
    if rot:
        o.rotation_euler = rot
    o.data.materials.append(get_mat(mat))
    if smooth:
        for p in o.data.polygons:
            p.use_smooth = True
    OBJECTS.append(o)
    return o


def cyl(name, center, r, h, mat, axis="Z", seg=24, r2=None, rot=None, bevel=0.0):
    bpy.ops.mesh.primitive_cone_add(vertices=seg, radius1=r, radius2=(r if r2 is None else r2),
                                    depth=h, location=center)
    o = bpy.context.active_object
    o.name = name
    if axis == "X":
        o.rotation_euler = (0.0, PI / 2, 0.0)
    elif axis == "Y":
        o.rotation_euler = (PI / 2, 0.0, 0.0)
    if rot:
        o.rotation_euler = rot
    if bevel and bevel > 0:
        _activate(o)
        md = o.modifiers.new("bev", "BEVEL")
        md.width = min(bevel, r * 0.3, h * 0.3)
        md.segments = 1
        md.limit_method = "ANGLE"
        md.angle_limit = math.radians(40)
        bpy.ops.object.modifier_apply(modifier=md.name)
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


def prism(name, pts2d, axis, a0, a1, mat, bevel=0.03):
    """Extrude 2D profile along axis. axis='X': pts are (y,z); axis='Y': pts are (x,z)."""
    n = len(pts2d)
    verts = []
    if axis == "X":
        for a in (a0, a1):
            for (p, q) in pts2d:
                verts.append((a, p, q))
    else:
        for a in (a0, a1):
            for (p, q) in pts2d:
                verts.append((p, a, q))
    faces = [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))]
    for i in range(n):
        j = (i + 1) % n
        faces.append((i, j, n + j, n + i))
    me = bpy.data.meshes.new(name)
    me.from_pydata(verts, [], faces)
    me.update()
    bm = bmesh.new(); bm.from_mesh(me)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.collection.objects.link(o)
    if bevel and bevel > 0:
        _activate(o)
        md = o.modifiers.new("bev", "BEVEL")
        md.width = bevel
        md.segments = 1
        md.limit_method = "ANGLE"
        md.angle_limit = math.radians(28)
        bpy.ops.object.modifier_apply(modifier=md.name)
    o.data.materials.append(get_mat(mat))
    OBJECTS.append(o)
    return o


def tube(name, pts, radius, mat, cyclic=False, res=6):
    cu = bpy.data.curves.new(name, "CURVE")
    cu.dimensions = "3D"
    cu.bevel_depth = radius
    cu.bevel_resolution = 1
    cu.resolution_u = 1
    sp = cu.splines.new("POLY")
    sp.points.add(len(pts) - 1)
    for i, p in enumerate(pts):
        sp.points[i].co = (p[0], p[1], p[2], 1.0)
    sp.use_cyclic_u = cyclic
    o = bpy.data.objects.new(name, cu)
    bpy.context.collection.objects.link(o)
    _activate(o)
    bpy.ops.object.convert(target="MESH")
    o = bpy.context.active_object
    for p in o.data.polygons:
        p.use_smooth = True
    o.data.materials.append(get_mat(mat))
    OBJECTS.append(o)
    return o


def arc_pts(center, r, a0, a1, n=10, axis="Z", plane="XY"):
    out = []
    cx, cy, cz = center
    for i in range(n + 1):
        a = a0 + (a1 - a0) * i / n
        if plane == "XY":
            out.append((cx + r * math.cos(a), cy + r * math.sin(a), cz))
        elif plane == "XZ":
            out.append((cx + r * math.cos(a), cy, cz + r * math.sin(a)))
        else:
            out.append((cx, cy + r * math.cos(a), cz + r * math.sin(a)))
    return out


def railing(name, pts, h, mat="M_BldMetal", spacing=0.45, r=0.022, base_z=None):
    """Rail along polyline points (x,y) or 3D; vertical posts + top/mid rails."""
    P = [(p[0], p[1], p[2] if len(p) > 2 else base_z) for p in pts]
    tube(name + "_top", [(x, y, z + h) for (x, y, z) in P], r, mat, res=4)
    tube(name + "_mid", [(x, y, z + h * 0.52) for (x, y, z) in P], r * 0.8, mat, res=4)
    for i in range(len(P) - 1):
        a = Vector(P[i]); b = Vector(P[i + 1])
        L = (b - a).length
        n = max(1, int(L / spacing))
        for k in range(n + 1):
            t = k / n
            q = a.lerp(b, t)
            box(name + "_post", (q.x, q.y, q.z + h * 0.5), (0.045, 0.045, h), mat, bevel=0.008)


def ladder(name, base, height, facing="Y", mat="M_BldMetal"):
    x, y, z0 = base
    for dx in (-0.18, 0.18):
        box(name + "_rail", (x + dx, y, z0 + height * 0.5), (0.045, 0.045, height), mat, bevel=0.008)
    n = int(height / 0.28)
    for i in range(1, n):
        box(name + "_rung", (x, y, z0 + i * 0.28), (0.40, 0.035, 0.035), mat, bevel=0.006)


def window_grid(name, center, width, height, cols, rows, normal="Y", frame=0.06, depth=0.09,
                glass_mat="M_BldGlass", frame_mat="M_BldDark", mullion=0.045):
    """Rectangular window panel with frame & mullions. center = panel center on wall surface."""
    cx, cy, cz = center
    sx, sy, sz = (width, depth, height) if normal in ("Y", "YN") else (depth, width, height)
    box(name + "_glass", (cx, cy, cz), (sx, sy, sz), glass_mat, bevel=0.01)
    ox = 0.0 if normal in ("Y", "YN") else depth * 0.55
    oy = depth * 0.55 if normal in ("Y", "YN") else 0.0
    # outer frame
    if normal in ("Y", "YN"):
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


def roll_door(name, cx, y_surface, z_bottom, width, height, normal_sign=1.0, slats=9, mat_slat="M_BldMetal"):
    """Recessed roll-up shutter door on a +Y facing wall (normal_sign=1) or -Y."""
    ys = y_surface
    d = 0.10 * normal_sign
    box(name + "_recess", (cx, ys + d * 0.35, z_bottom + height / 2), (width, 0.12, height), "M_BldDark", bevel=0.02)
    # slats
    sh = height / slats
    for i in range(slats):
        zz = z_bottom + sh * (i + 0.5)
        box(name + "_slat", (cx, ys + d * 0.95, zz), (width - 0.14, 0.055, sh * 0.84), mat_slat, bevel=0.012)
    # side guides + header
    box(name + "_gl", (cx - width / 2 - 0.06, ys + d * 1.05, z_bottom + height / 2), (0.14, 0.22, height + 0.16), "M_BldDark", bevel=0.025)
    box(name + "_gr", (cx + width / 2 + 0.06, ys + d * 1.05, z_bottom + height / 2), (0.14, 0.22, height + 0.16), "M_BldDark", bevel=0.025)
    box(name + "_hd", (cx, ys + d * 1.25, z_bottom + height + 0.11), (width + 0.36, 0.30, 0.22), "M_BldMetal", bevel=0.03)


def gable_roof(name, cx, cy, x0, x1, eave_z, ridge_z, half_d, overhang=0.32, thick=0.14, mat="M_BldRoof", ribs=6):
    ridge_x0 = x0 - overhang; ridge_x1 = x1 + overhang
    width = ridge_x1 - ridge_x0
    rise = ridge_z - eave_z
    y_eave = half_d + overhang
    z_eave = eave_z - overhang * rise / half_d
    run = y_eave
    drop = ridge_z - z_eave
    ang = math.atan2(drop, run)
    slen = math.hypot(run, drop)
    for side in (1, -1):
        mid_y = cy + side * run / 2
        mid_z = (ridge_z + z_eave) / 2
        rotx = -ang if side == 1 else ang
        box(name + "_slab", (cx, mid_y, mid_z), (width, slen, thick), mat, bevel=0.04, rot=(rotx, 0, 0))
        # standing seam ribs / panel battens
        for k in range(ribs + 1):
            xx = ridge_x0 + width * k / ribs
            # offset along roof normal
            nrm = Vector((0, side * math.sin(ang), math.cos(ang)))
            p = Vector((xx, mid_y, mid_z)) + nrm * (thick * 0.5 + 0.018)
            box(name + "_rib", p, (0.045, slen - 0.16, 0.032), mat, bevel=0.008, rot=(rotx, 0, 0))
        # deep closed eave: fascia + gutter trough, reads as a real roof edge at RTS distance
        box(name + "_fascia", ((x0 + x1) / 2, cy + side * (half_d + 0.10), eave_z - 0.12),
            (x1 - x0 + 0.22, 0.10, 0.26), mat, bevel=0.022)
        box(name + "_gutter", ((x0 + x1) / 2, cy + side * (half_d + 0.17), eave_z - 0.205),
            (x1 - x0 + 0.14, 0.14, 0.075), "M_BldDark", bevel=0.018)
        # rafter tails visible under the eave
        for k in range(0, 11, 2):
            rx = ridge_x0 + 0.16 + (width - 0.32) * k / 10
            box(name + "_tail", (rx, cy + side * (half_d + 0.13), eave_z - 0.27),
                (0.09, 0.34, 0.11), "M_BldDark", bevel=0.012)
    # ridge cap: dark painted steel cap rather than a bright cylinder highlight
    box(name + "_ridge", (cx, cy, ridge_z + 0.045), (width + 0.04, 0.28, 0.10), mat, bevel=0.028)
    # gable trim boards
    for xx in (x0 - 0.04, x1 + 0.04):
        box(name + "_gt0", (xx, cy, eave_z - 0.12), (0.10, 0.12, 0.26), "M_BldMetal", bevel=0.02)


def slope_panel(name, cx, cy, ridge_z, eave_z, half_d, x, side, along_len, slope_frac, mat, thick=0.05, lift=0.10):
    """Panel placed on gable roof slope. slope_frac = (0 ridge .. 1 eave) center position along slope."""
    rise = ridge_z - eave_z
    ang = math.atan2(rise, half_d)
    slen = math.hypot(rise, half_d)
    nrm = Vector((0, side * math.sin(ang), math.cos(ang)))
    # vector down slope
    down = Vector((0, side * math.cos(ang), -math.sin(ang)))
    ridge_pt = Vector((x, cy, ridge_z))
    c = ridge_pt + down * (slen * slope_frac) + nrm * (lift + thick * 0.5)
    rotx = -ang if side == 1 else ang
    box(name, c, (along_len, slen * 0.22, thick), mat, bevel=0.025, rot=(rotx, 0, 0))


def hemisphere(name, center, r, mat, seg_u=32, seg_v=9, smooth=True):
    cx, cy, cz = center
    verts = []
    faces = []
    rings = seg_v
    for iv in range(rings):
        phi = (iv / rings) * (PI / 2)
        rr = math.cos(phi) * r
        zz = math.sin(phi) * r
        for iu in range(seg_u):
            th = 2 * PI * iu / seg_u
            verts.append((cx + rr * math.cos(th), cy + rr * math.sin(th), cz + zz))
    apex = len(verts)
    verts.append((cx, cy, cz + r))
    for iv in range(rings):
        for iu in range(seg_u):
            a = iv * seg_u + iu
            b = iv * seg_u + (iu + 1) % seg_u
            if iv == rings - 1:
                faces.append((a, b, apex))
            else:
                c = (iv + 1) * seg_u + (iu + 1) % seg_u
                d = (iv + 1) * seg_u + iu
                faces.append((a, b, c, d))
    me = bpy.data.meshes.new(name)
    me.from_pydata(verts, [], faces)
    me.update()
    o = bpy.data.objects.new(name, me)
    bpy.context.collection.objects.link(o)
    for p in o.data.polygons:
        p.use_smooth = smooth
    o.data.materials.append(get_mat(mat))
    OBJECTS.append(o)
    return o


def dome_ribs(prefix, center, r, nribs=12, mat="M_BldMetal", rib_r=0.045, rings=(0.45, 0.95)):
    cx, cy, cz = center
    for k in range(nribs):
        th = 2 * PI * k / nribs
        pts = []
        for i in range(13):
            phi = (i / 12) * (PI / 2) * 0.995
            rr = (r + 0.035) * math.cos(phi)
            pts.append((cx + rr * math.cos(th), cy + rr * math.sin(th), cz + (r + 0.035) * math.sin(phi)))
        tube(prefix + "_rib", pts, rib_r, mat, res=4)
    for phi in rings:
        rr = (r + 0.045) * math.cos(phi)
        zz = cz + (r + 0.045) * math.sin(phi)
        tube(prefix + "_ring", arc_pts((cx, cy, zz), rr, 0, 2 * PI, n=nribs * 2), rib_r * 0.8, mat, cyclic=True, res=4)
    # equator ring band
    cyl(prefix + "_eq", (cx, cy, cz + 0.02), r + 0.07, 0.16, mat, seg=32)
    # apex lantern
    cyl(prefix + "_lantern", (cx, cy, cz + r + 0.10), 0.16, 0.26, mat, seg=16)
    cyl(prefix + "_cap", (cx, cy, cz + r + 0.25), 0.24, 0.06, mat, seg=16)


def finish(name, export=True, render=False):
    bpy.ops.object.select_all(action="DESELECT")
    meshes = [o for o in OBJECTS if o and o.name in bpy.data.objects and o.type == "MESH"]
    for o in meshes:
        o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    bpy.ops.object.join()
    o = bpy.context.active_object
    o.name = name
    o.data.name = name + "_Mesh"
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    # cube projection UV, 2m tile
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.cube_project(cube_size=2.0, correct_aspect=True, clip_to_bounds=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    # bounds / stats
    mn = Vector((1e9, 1e9, 1e9)); mx = Vector((-1e9, -1e9, -1e9))
    for v in o.data.vertices:
        for i in range(3):
            mn[i] = min(mn[i], v.co[i]); mx[i] = max(mx[i], v.co[i])
    o.data.calc_loop_triangles()
    info = {
        "name": name, "tris": len(o.data.loop_triangles), "verts": len(o.data.vertices),
        "materials": [m.name for m in o.data.materials if m],
        "boundsBlender": {"min": [round(x, 3) for x in mn], "max": [round(x, 3) for x in mx],
                          "size": [round(mx[i] - mn[i], 3) for i in range(3)]},
    }
    blend = os.path.join(MODEL_DIR, name + ".blend")
    bpy.ops.wm.save_as_mainfile(filepath=blend)
    if export:
        fbx = os.path.join(UNITY_FBX_DIR, name + ".fbx")
        bpy.ops.object.select_all(action="DESELECT")
        o.select_set(True); bpy.context.view_layer.objects.active = o
        bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={"MESH"},
                                 axis_forward="-Z", axis_up="Y", apply_scale_options="FBX_SCALE_ALL",
                                 mesh_smooth_type="FACE", use_mesh_modifiers=True,
                                 add_leaf_bones=False, bake_space_transform=False)
        info["fbx"] = fbx; info["fbxBytes"] = os.path.getsize(fbx)
    if render or DO_RENDER:
        try:
            render_preview(name, mn, mx)
        except Exception as e:
            print("PREVIEW_RENDER_FAILED", name, e)
    print("R2_MODEL_DONE", json.dumps(info))
    return info


def render_preview(name, mn, mx):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE_NEXT"
    sc.render.resolution_x = 960; sc.render.resolution_y = 560
    sc.render.film_transparent = False
    world = bpy.data.worlds.new("W"); sc.world = world
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.32, 0.40, 0.48, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 1.0
    center = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, (mn.z + mx.z) / 2))
    cam_data = bpy.data.cameras.new("Cam"); cam = bpy.data.objects.new("Cam", cam_data)
    bpy.context.collection.objects.link(cam); sc.camera = cam
    cam_data.type = "ORTHO"
    cam_data.ortho_scale = max(mx.x - mn.x, mx.y - mn.y, mx.z - mn.z) * 1.55
    for view, pos in (("front34", Vector((7.5, 13.0, 8.5))), ("back34", Vector((-7.5, -13.0, 7.0)))):
        cam.location = pos
        d = (center - pos)
        cam.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
        # sun
        sd = bpy.data.lights.new("Sun", "SUN"); sd.energy = 4.0
        so = bpy.data.objects.new("Sun", sd); bpy.context.collection.objects.link(so)
        so.rotation_euler = (math.radians(48), math.radians(8), math.radians(35))
        sd2 = bpy.data.lights.new("Fill", "SUN"); sd2.energy = 1.4
        so2 = bpy.data.objects.new("Fill", sd2); bpy.context.collection.objects.link(so2)
        so2.rotation_euler = (math.radians(55), 0, math.radians(-130))
        # ground
        bpy.ops.mesh.primitive_plane_add(size=40, location=(0, 0, 0))
        gp = bpy.context.active_object
        gm = bpy.data.materials.new("g"); gm.diffuse_color = (0.28, 0.30, 0.28, 1); gp.data.materials.append(gm)
        sc.render.filepath = os.path.join(PREVIEW_DIR, "%s_%s.png" % (name, view))
        bpy.ops.render.render(write_still=True)
        bpy.data.objects.remove(so, do_unlink=True); bpy.data.objects.remove(so2, do_unlink=True)
        bpy.data.objects.remove(gp, do_unlink=True)


# =====================================================================================
# V14 ArmorFactory R2
# =====================================================================================
def build_armor():
    reset()
    BASE = 0.24
    # --- foundation plinth & aprons
    box("plinth", (0, 0, BASE / 2), (8.6, 5.4, BASE), "M_BldConcrete", bevel=0.07)
    box("apron", (-0.8, 2.95, 0.10), (3.5, 1.1, 0.20), "M_BldConcrete", bevel=0.05)
    box("apron2", (2.8, 2.82, 0.08), (1.8, 0.85, 0.16), "M_BldConcrete", bevel=0.05)

    # --- main hall: x[-3.0,1.8], y[-2.3,1.9], eave 3.32 ridge 5.15
    cx, cy = -0.6, -0.2
    hall_x0, hall_x1, hall_d = -3.0, 1.8, 4.2
    eave, ridge = 3.36, 5.18
    box("hall_wall", (cx, cy, BASE + 1.56), (4.8, hall_d, 3.12), "M_BldBody", bevel=0.05)
    box("hall_wainscot", (cx, cy, BASE + 0.38), (4.88, hall_d + 0.08, 0.76), "M_BldConcrete", bevel=0.05)
    # frieze accent stripe
    box("hall_stripe", (cx, cy, 3.14), (4.86, hall_d + 0.06, 0.16), "M_BldStripe", bevel=0.02)
    # corner pilasters
    for xx in (hall_x0 - 0.02, hall_x1 + 0.02):
        for yy in (cy - hall_d / 2 - 0.02, cy + hall_d / 2 + 0.02):
            box("hall_pilaster", (xx, yy, BASE + 1.56), (0.26, 0.26, 3.12), "M_BldConcrete", bevel=0.035)
    # steel wall columns front/back
    for i in range(5):
        xx = hall_x0 + 0.1 + i * (4.6 / 4)
        for yy in (cy - hall_d / 2 - 0.04, cy + hall_d / 2 + 0.04):
            box("hall_col", (xx, yy, BASE + 1.68), (0.16, 0.12, 2.36), "M_BldMetal", bevel=0.02)
    # gable attic
    prism("hall_attic", [(-hall_d / 2, eave), (hall_d / 2, eave), (0, ridge)], "X", hall_x0, hall_x1, "M_BldBody", bevel=0.04)
    # gable end trim boards (vertical edges of triangle)
    for xx in (hall_x0 - 0.03, hall_x1 + 0.03):
        beam("gable_trim_f", (xx, cy + hall_d / 2, eave), (xx, cy, ridge), 0.10, 0.12, "M_BldMetal")
        beam("gable_trim_b", (xx, cy - hall_d / 2, eave), (xx, cy, ridge), 0.10, 0.12, "M_BldMetal")
    gable_roof("hall_roof", cx, cy, hall_x0, hall_x1, eave, ridge, hall_d / 2, overhang=0.40, thick=0.15, ribs=4)

    # roof skylights (front slope + back) — subdued roof-tone frames, only two large monitors on the front slope
    for k, xx in enumerate((-1.55, 0.55)):
        slope_panel("sky_frame", cx, cy, ridge, eave, hall_d / 2, xx, 1, 0.92, 0.50, "M_BldRoof", thick=0.08, lift=0.20)
        slope_panel("sky_glass", cx, cy, ridge, eave, hall_d / 2, xx, 1, 0.74, 0.50, "M_BldGlass", thick=0.05, lift=0.26)
    # ridge ventilator
    box("ridge_vent", (-1.3, cy, 5.38), (1.6, 0.5, 0.34), "M_BldMetal", bevel=0.05)
    box("ridge_vent_cap", (-1.3, cy, 5.59), (1.78, 0.66, 0.08), "M_BldRoof", bevel=0.03)
    for i in range(6):
        box("rv_slat", (-1.98 + i * 0.27, cy + 0.255, 5.38), (0.14, 0.03, 0.22), "M_BldDark", bevel=0.008)
    # rear roof exhaust vent + antenna
    box("roof_hvac", (0.7, -1.35, 4.85), (1.0, 0.75, 0.5), "M_BldMetal", bevel=0.05)
    for dx in (-0.25, 0.25):
        cyl("hvac_fan", (0.7 + dx, -1.35, 5.12), 0.22, 0.08, "M_BldDark", seg=18)
        box("hvac_grille", (0.7 + dx, -1.35, 5.17), (0.40, 0.04, 0.025), "M_BldMetal", bevel=0.005)

    # front assembly portal (on y = cy + d/2 = 1.9)
    front_y = cy + hall_d / 2
    port_x = -0.75; port_w = 2.15; port_h = 2.36; port_z = BASE + 0.04
    roll_door("main_door", port_x, front_y + 0.01, port_z, port_w, port_h, slats=10, mat_slat="M_BldMetal")
    # hazard portal columns + header
    for sx in (-1, 1):
        xx = port_x + sx * (port_w / 2 + 0.16)
        box("portal_col", (xx, front_y + 0.13, 1.44), (0.34, 0.34, 2.40), "M_BldConcrete", bevel=0.035)
        box("portal_col_base", (xx, front_y + 0.22, 0.54), (0.36, 0.18, 0.62), "M_BldStripe", bevel=0.025)
        box("portal_col_cap", (xx, front_y + 0.14, 2.68), (0.42, 0.40, 0.14), "M_BldDark", bevel=0.03)
    box("portal_head", (port_x, front_y + 0.16, 2.80), (port_w + 0.95, 0.42, 0.30), "M_BldBody", bevel=0.04)
    box("portal_head_trim", (port_x, front_y + 0.34, 2.66), (port_w + 0.80, 0.08, 0.08), "M_BldStripe", bevel=0.02)
    # canopy over loading door: cantilevered shed roof with concrete deck & one downstand beam
    box("canopy", (port_x, front_y + 0.56, 3.12), (3.2, 1.12, 0.14), "M_BldRoof", bevel=0.04)
    box("canopy_beam", (port_x, front_y + 1.05, 2.98), (3.24, 0.14, 0.22), "M_BldDark", bevel=0.03)
    box("canopy_edge", (port_x, front_y + 1.12, 3.12), (3.22, 0.08, 0.09), "M_BldStripe", bevel=0.02)
    for sx in (-1, 1):
        xx = port_x + sx * 1.42
        beam("canopy_strut", (xx, front_y + 0.04, 2.35), (xx, front_y + 1.02, 3.03), 0.07, 0.07, "M_BldMetal")
        box("canopy_post", (xx, front_y + 1.0, 1.83), (0.09, 0.09, 2.36), "M_BldMetal", bevel=0.015)
    # canopy lights
    for dx in (-0.85, 0.0, 0.85):
        box("canopy_lamp", (port_x + dx, front_y + 0.58, 3.00), (0.36, 0.16, 0.045), "M_BldGlass", bevel=0.01)

    # loading ramp wedge (front of door)
    prism("ramp", [(front_y + 0.01, BASE), (front_y + 1.30, 0.05), (front_y + 1.30, 0.0), (front_y + 0.01, 0.0)],
          "X", port_x - port_w / 2 - 0.08, port_x + port_w / 2 + 0.08, "M_BldConcrete", bevel=0.025)
    for sx in (-1, 1):
        xx = port_x + sx * (port_w / 2 + 0.10)
        box("ramp_cheek", (xx, front_y + 0.65, BASE * 0.55), (0.16, 1.26, 0.32), "M_BldConcrete", bevel=0.03)
        box("bollard", (xx + sx * 0.42, front_y + 1.32, 0.46), (0.16, 0.16, 0.92), "M_BldStripe", bevel=0.03)
        cyl("bollard_cap", (xx + sx * 0.42, front_y + 1.32, 0.94), 0.11, 0.10, "M_BldDark", seg=12)

    # front wall right: office windows + personnel door; left: tall narrow windows
    window_grid("front_win_r", (1.15, front_y + 0.05, 2.25), 0.85, 1.15, 1, 2, normal="Y")
    box("front_win_sill_r", (1.15, front_y + 0.10, 1.62), (1.0, 0.18, 0.08), "M_BldMetal", bevel=0.015)
    box("side_door", (0.95, front_y + 0.055, 1.18), (0.72, 0.11, 1.86), "M_BldMetal", bevel=0.025)
    box("side_door_glass", (0.95, front_y + 0.115, 1.62), (0.42, 0.04, 0.55), "M_BldGlass", bevel=0.01)
    box("side_door_canopy", (0.95, front_y + 0.35, 2.22), (1.1, 0.62, 0.08), "M_BldDark", bevel=0.025)
    window_grid("front_win_l", (-2.55, front_y + 0.05, 2.25), 0.55, 1.25, 1, 2, normal="Y")
    box("front_lamp_arm", (-1.95, front_y + 0.20, 2.92), (0.08, 0.38, 0.08), "M_BldMetal", bevel=0.015)
    box("front_lamp", (-1.95, front_y + 0.40, 2.87), (0.20, 0.24, 0.10), "M_BldDark", bevel=0.03)
    box("front_lamp_glow", (-1.95, front_y + 0.40, 2.81), (0.14, 0.18, 0.03), "M_BldGlass", bevel=0.008)

    # side (east, x=1.8) wall: horizontal window band + pipes
    window_grid("east_win", (hall_x1 + 0.06, -0.1, 2.35), 1.7, 0.95, 3, 1, normal="X")
    window_grid("east_win2", (hall_x1 + 0.06, -0.1, 1.25), 1.7, 0.65, 3, 1, normal="X")
    # west gable side (faces left wing) not visible; rear wall pipes & vents
    rear_y = cy - hall_d / 2
    for xx in (-1.7, -0.6, 0.5):
        cyl("rear_pipe", (xx, rear_y - 0.14, 2.55), 0.07, 2.0, "M_BldMetal", seg=12)
        box("rear_pipe_clamp", (xx, rear_y - 0.08, 2.0), (0.16, 0.10, 0.06), "M_BldDark", bevel=0.01)
    box("rear_box", (1.05, rear_y - 0.20, 1.35), (0.65, 0.32, 0.85), "M_BldMetal", bevel=0.04)
    box("rear_vent", (-2.2, rear_y - 0.10, 2.25), (0.5, 0.18, 0.55), "M_BldDark", bevel=0.03)
    for i in range(4):
        box("rear_vent_slat", (-2.2, rear_y - 0.20, 2.05 + i * 0.13), (0.42, 0.04, 0.045), "M_BldMetal", bevel=0.008)

    # --- left wing: x[-4.25,-3.0], y[-2.35,2.35], height to 2.46
    wx0, wx1 = -4.25, -3.0
    wcx = (wx0 + wx1) / 2; wcy = 0.0; wd = 4.7; weave = 2.40
    box("wing_wall", (wcx, wcy, BASE + (weave - BASE) / 2), (wx1 - wx0, wd, weave - BASE), "M_BldBody", bevel=0.05)
    box("wing_base", (wcx, wcy, BASE + 0.32), (wx1 - wx0 + 0.08, wd + 0.08, 0.64), "M_BldConcrete", bevel=0.05)
    box("wing_roof", (wcx, wcy, weave + 0.07), (wx1 - wx0 + 0.34, wd + 0.36, 0.15), "M_BldRoof", bevel=0.04)
    # wing roof ribs: three broad seams only
    for i in range(3):
        yy = -wd / 2 + wd * (i + 0.5) / 3.0
        box("wing_roof_rib", (wcx, yy, weave + 0.162), (wx1 - wx0 + 0.20, 0.045, 0.030), "M_BldRoof", bevel=0.008)
    # wing front: loading shutter + window
    roll_door("wing_door", -3.55, 2.35 + 0.01, BASE + 0.04, 0.85, 1.55, slats=7)
    box("wing_door_frame", (-3.55, 2.42, BASE + 1.62), (1.12, 0.18, 0.14), "M_BldDark", bevel=0.025)
    window_grid("wing_win", (-3.98, 2.40, 1.85), 0.30, 0.75, 1, 1, normal="Y")
    # wing rooftop: clerestory skylights + vents
    for k, yy in enumerate((-1.35, 0.0, 1.35)):
        prism("wing_clere", [(-0.26, 0.0), (0.26, 0.0), (0.09, 0.38), (-0.09, 0.38)], "X", -3.88, -3.38, "M_BldRoof", bevel=0.025)
        box("wing_clere_glass", (-3.63, yy + 0.265, weave + 0.24), (0.46, 0.04, 0.27), "M_BldGlass", bevel=0.01)
    box("wing_hvac", (-3.62, 1.85, weave + 0.40), (0.55, 0.62, 0.34), "M_BldMetal", bevel=0.04)
    cyl("wing_vent", (-3.62, -1.9, weave + 0.46), 0.10, 0.55, "M_BldMetal", seg=14)
    cyl("wing_vent_cap", (-3.62, -1.9, weave + 0.76), 0.16, 0.08, "M_BldDark", seg=14)
    # wing outer side windows + pipes
    for yy in (-1.2, 0.2, 1.3):
        window_grid("wing_side_win", (wx0 - 0.05, yy, 1.72), 0.55, 0.62, 1, 1, normal="X")
    tube("pipe_left", [(wx0 - 0.10, -2.2, 2.62), (wx0 - 0.10, -2.2, 0.55), (wx0 - 0.10, 1.9, 0.55)], 0.06, "M_BldMetal")
    # wing rear door/lamp
    box("wing_rear_vent", (-3.6, -2.44, 1.7), (0.65, 0.14, 0.5), "M_BldDark", bevel=0.025)

    # --- right annex/bunker: x[1.8,4.25], y[-2.45,1.3], height 2.15
    ax0, ax1 = 1.8, 4.25; ay0, ay1 = -2.45, 1.35; acx = (ax0 + ax1) / 2; acy = (ay0 + ay1) / 2
    ah = 2.05
    box("annex_wall", (acx, acy, BASE + (ah - BASE) / 2), (ax1 - ax0, ay1 - ay0, ah - BASE), "M_BldConcrete", bevel=0.06)
    box("annex_band", (acx, acy, 1.62), (ax1 - ax0 + 0.06, ay1 - ay0 + 0.06, 0.14), "M_BldStripe", bevel=0.02)
    # annex roof: single-pitch shed roof tucked under the main hall wall (instead of a detached flat box)
    prism("annex_roof", [(ax0 - 0.08, 2.58), (ax1 + 0.16, 2.08), (ax1 + 0.16, 1.94), (ax0 - 0.08, 2.44)],
          "Y", ay0 - 0.12, ay1 + 0.12, "M_BldRoof", bevel=0.03)
    box("annex_eave_fascia", (ax1 + 0.15, acy, 2.00), (0.12, ay1 - ay0 + 0.30, 0.20), "M_BldRoof", bevel=0.028)
    box("annex_eave_gutter", (ax1 + 0.21, acy, 1.89), (0.10, ay1 - ay0 + 0.24, 0.08), "M_BldDark", bevel=0.02)
    # steel transition brackets tying annex roof into main hall
    for yy in (ay0 + 0.25, ay1 - 0.25):
        beam("annex_roof_tie", (ax0 + 0.05, yy, 2.42), (ax0 + 1.15, yy, 2.22), 0.10, 0.08, "M_BldDark")
    # annex front parapet only on the forward entrance bay
    box("annex_parapet", (acx, ay1 + 0.06, ah + 0.23), (ax1 - ax0 + 0.26, 0.10, 0.26), "M_BldConcrete", bevel=0.025)
    # annex front shutter + personnel door
    roll_door("annex_door", 2.75, ay1 + 0.01, BASE + 0.04, 1.05, 1.42, slats=6)
    box("annex_step", (2.75, ay1 + 0.55, 0.18), (1.3, 0.8, 0.36), "M_BldConcrete", bevel=0.04)
    window_grid("annex_win", (3.75, ay1 + 0.05, 1.22), 0.5, 0.65, 1, 1, normal="Y")
    # annex roof equipment: transformer + stacks
    box("transformer", (2.65, -0.6, ah + 0.56), (0.95, 0.65, 0.72), "M_BldMetal", bevel=0.05)
    for i in range(5):
        box("trans_fin", (2.18 + i * 0.23, -0.6, ah + 0.56), (0.045, 0.74, 0.58), "M_BldDark", bevel=0.008)
    box("trans_top", (2.65, -0.6, ah + 0.95), (0.55, 0.42, 0.10), "M_BldDark", bevel=0.02)
    for dx in (-0.32, 0.32):
        cyl("trans_bushing", (2.65 + dx, -0.6, ah + 1.10), 0.07, 0.26, "M_BldGlass", seg=12)
    cyl("annex_stack", (3.85, -1.85, ah + 0.85), 0.24, 1.55, "M_BldMetal", r2=0.20, seg=18)
    cyl("annex_stack_rim", (3.85, -1.85, ah + 1.66), 0.27, 0.12, "M_BldDark", seg=18)
    box("annex_duct", (3.55, 0.2, ah + 0.35), (0.24, 1.8, 0.22), "M_BldMetal", bevel=0.03)
    # side east wall details
    window_grid("annex_east_win", (ax1 + 0.05, -0.7, 1.25), 0.85, 0.62, 2, 1, normal="X")
    tube("annex_pipe_e", [(ax1 + 0.10, 1.05, 2.05), (ax1 + 0.10, 1.05, 0.5), (ax1 + 0.10, -2.2, 0.5)], 0.055, "M_BldMetal")

    # --- tall crane/gantry tower on right rear, with jib extending left
    tx, ty = 3.45, -1.55
    box("tower_base", (tx, ty, BASE + 1.05), (1.15, 1.15, 2.1), "M_BldConcrete", bevel=0.06)
    box("tower_shaft", (tx, ty, 3.55), (0.9, 0.9, 1.9), "M_BldBody", bevel=0.05)
    box("tower_stripe", (tx, ty, 3.30), (0.94, 0.94, 0.16), "M_BldStripe", bevel=0.02)
    # steel head frame
    for dx in (-0.42, 0.42):
        for dy in (-0.42, 0.42):
            box("tower_leg", (tx + dx, ty + dy, 5.25), (0.11, 0.11, 1.6), "M_BldMetal", bevel=0.018)
    for zz in (4.62, 5.18, 5.72):
        box("tower_ring_x", (tx, ty - 0.42, zz), (0.92, 0.08, 0.08), "M_BldMetal", bevel=0.015)
        box("tower_ring_x2", (tx, ty + 0.42, zz), (0.92, 0.08, 0.08), "M_BldMetal", bevel=0.015)
        box("tower_ring_y", (tx - 0.42, ty, zz), (0.08, 0.92, 0.08), "M_BldMetal", bevel=0.015)
        box("tower_ring_y2", (tx + 0.42, ty, zz), (0.08, 0.92, 0.08), "M_BldMetal", bevel=0.015)
    beam("tower_x1", (tx - 0.42, ty - 0.42, 4.62), (tx + 0.42, ty - 0.42, 5.18), 0.055, 0.055, "M_BldMetal")
    beam("tower_x2", (tx + 0.42, ty + 0.42, 4.62), (tx - 0.42, ty + 0.42, 5.18), 0.055, 0.055, "M_BldMetal")
    beam("tower_y1", (tx - 0.42, ty + 0.42, 5.18), (tx - 0.42, ty - 0.42, 5.72), 0.055, 0.055, "M_BldMetal")
    box("tower_cab", (tx, ty + 0.48, 4.32), (0.76, 0.44, 0.62), "M_BldGlass", bevel=0.04)
    box("tower_cab_roof", (tx, ty + 0.50, 4.66), (0.86, 0.56, 0.07), "M_BldMetal", bevel=0.02)
    box("tower_cab_base", (tx, ty + 0.50, 3.98), (0.80, 0.52, 0.08), "M_BldDark", bevel=0.02)
    # jib beam extending left across front of roof (z=5.35), plus counter-jib right
    jib_z = 5.42
    box("jib_beam", (1.62, ty, jib_z), (3.75, 0.24, 0.30), "M_BldMetal", bevel=0.035)
    box("jib_beam_bottom", (1.62, ty, jib_z - 0.22), (3.75, 0.14, 0.12), "M_BldDark", bevel=0.02)
    # triangular truss webs along jib top
    for i in range(8):
        xx = -0.15 + i * 0.48
        beam("jib_diag", (xx, ty, jib_z + 0.12), (xx + 0.24, ty, jib_z + 0.42), 0.06, 0.06, "M_BldMetal")
        beam("jib_diag2", (xx + 0.24, ty, jib_z + 0.42), (xx + 0.48, ty, jib_z + 0.12), 0.06, 0.06, "M_BldMetal")
    box("jib_top_chord", (1.62, ty, jib_z + 0.45), (3.75, 0.10, 0.10), "M_BldMetal", bevel=0.015)
    beam("jib_tie", (tx, ty, 5.82), (-0.10, ty, jib_z + 0.42), 0.055, 0.055, "M_BldMetal")
    beam("jib_tie2", (tx, ty, 5.82), (2.45, ty, jib_z + 0.42), 0.055, 0.055, "M_BldMetal")
    # counterweight
    box("jib_back", (3.72, ty, jib_z), (0.75, 0.36, 0.42), "M_BldDark", bevel=0.04)
    box("counterweight", (4.02, ty, jib_z - 0.40), (0.55, 0.55, 0.56), "M_BldConcrete", bevel=0.04)
    # hoist trolley + cable + hook
    box("trolley", (1.05, ty, jib_z - 0.30), (0.42, 0.40, 0.18), "M_BldDark", bevel=0.03)
    box("trolley_wheel", (0.88, ty, jib_z - 0.14), (0.14, 0.34, 0.14), "M_BldMetal", bevel=0.025)
    box("trolley_wheel2", (1.22, ty, jib_z - 0.14), (0.14, 0.34, 0.14), "M_BldMetal", bevel=0.025)
    tube("hoist_cable", [(1.05, ty - 0.06, jib_z - 0.40), (1.05, ty - 0.06, 3.72)], 0.025, "M_BldDark", res=4)
    tube("hoist_cable2", [(1.05, ty + 0.06, jib_z - 0.40), (1.05, ty + 0.06, 3.72)], 0.025, "M_BldDark", res=4)
    box("hook_block", (1.05, ty, 3.66), (0.34, 0.26, 0.30), "M_BldStripe", bevel=0.04)
    tube("hook", arc_pts((1.05, ty, 3.44), 0.15, math.radians(200), math.radians(470), n=10, plane="XZ"), 0.045, "M_BldDark", res=5)
    # top beacon + antenna
    cyl("tower_beacon", (tx, ty, 5.90), 0.12, 0.16, "M_BldStripe", seg=12)
    tube("tower_antenna", [(tx + 0.3, ty - 0.3, 5.72), (tx + 0.3, ty - 0.3, 6.35)], 0.022, "M_BldDark", res=4)

    # --- smokestack at rear-left of main hall
    sx0, sy0 = -2.45, -2.42
    cyl("stack_base", (sx0, sy0, BASE + 0.35), 0.48, 0.7, "M_BldConcrete", seg=20)
    cyl("stack", (sx0, sy0, 3.25), 0.38, 5.3, "M_BldConcrete", r2=0.30, seg=20)
    for zz in (1.55, 3.05, 4.55, 5.82):
        cyl("stack_band", (sx0, sy0, zz), 0.385 - (zz - 0.95) * 0.015, 0.13, "M_BldMetal", seg=20)
    cyl("stack_top", (sx0, sy0, 6.0), 0.34, 0.30, "M_BldDark", seg=20)
    cyl("stack_top_cap", (sx0, sy0, 6.17), 0.38, 0.06, "M_BldMetal", seg=20)
    ladder("stack_ladder", (sx0 + 0.02, sy0 + 0.44, 0.8), 4.9, "M_BldMetal")
    beam("stack_stay", (sx0 + 0.2, sy0 + 0.1, 3.9), (-1.9, -2.2, 3.15), 0.05, 0.05, "M_BldMetal")

    # --- ground props: crates (wood), pipes, drum, pallet
    def crate(cx, cy, cz, sx, sy, sz, rotz=0.0):
        box("crate", (cx, cy, cz + sz / 2), (sx, sy, sz), "M_BldWood", bevel=0.03, rot=(0, 0, rotz))
        # frame battens
        for ex in (-sx / 2 + 0.035, sx / 2 - 0.035):
            dx = math.cos(rotz) * ex; dy = math.sin(rotz) * ex
            box("crate_b", (cx + dx, cy + dy, cz + sz / 2), (0.075, sy + 0.03, sz + 0.03), "M_BldDark", bevel=0.015, rot=(0, 0, rotz))
        for ee in (0.04, sz - 0.04):
            box("crate_h", (cx, cy, cz + ee), (sx + 0.03, sy + 0.03, 0.08), "M_BldDark", bevel=0.015, rot=(0, 0, rotz))

    crate(-3.45, 2.92, 0.20, 0.75, 0.62, 0.62)
    crate(-2.52, 3.02, 0.20, 0.62, 0.58, 0.52)

    # pipe stack on left front side
    for i, (dx, dz) in enumerate(((-0.15, 0.0), (0.15, 0.0), (0.0, 0.27))):
        cyl("pipe_ground", (-4.15 + 0.12, 2.75 + dx, 0.22 + dz), 0.14, 1.35, "M_BldMetal", axis="X", seg=14)
    box("pipe_chock", (-4.05, 2.75, 0.14), (0.90, 0.55, 0.14), "M_BldWood", bevel=0.03)
    # drums near annex
    for i, (dx, dy) in enumerate(((0.0, 0.0), (0.42, 0.10), (0.18, 0.40))):
        cyl("drum", (4.02 + dx - 0.3, 1.95 + dy, 0.45), 0.20, 0.62, "M_BldStripe", seg=16)
        cyl("drum_band", (4.02 + dx - 0.3, 1.95 + dy, 0.45), 0.21, 0.05, "M_BldDark", seg=16)
    # perimeter concrete bollards
    for xx in (-4.1, -2.0, 2.1, 4.1):
        cyl("bollard2", (xx, 2.62, 0.42), 0.12, 0.72, "M_BldConcrete", seg=12)
    return finish("ArmorFactory_R3")


# =====================================================================================
# V15A ArtilleryFactory R2
# =====================================================================================
def build_artillery():
    reset()
    BASE = 0.26
    box("plinth", (0, 0, BASE / 2), (8.8, 5.5, BASE), "M_BldConcrete", bevel=0.07)
    # front loading dock (runs across main hall) + steps
    box("dock", (-0.4, 2.55, 0.42), (6.2, 1.1, 0.34), "M_BldConcrete", bevel=0.05)
    box("dock_stripe", (-0.4, 3.075, 0.55), (6.2, 0.06, 0.10), "M_BldStripe", bevel=0.015)
    for i in range(3):
        box("dock_step", (-0.4, 3.18 + i * 0.24, 0.30 - i * 0.085), (2.6, 0.26, 0.14 + i * 0.02), "M_BldConcrete", bevel=0.03)
    # dock ramp right
    prism("dock_ramp", [(2.45, BASE), (3.25, 0.06), (3.25, 0.0), (2.45, 0.0)], "X", 1.55, 2.55, "M_BldConcrete", bevel=0.025)

    # --- main sawtooth hall: x[-3.3,2.5], y[-2.25,2.25], wall 3.20
    hx0, hx1 = -3.3, 2.5; hcx = (hx0 + hx1) / 2; hcy = -0.05; hd = 4.5
    eave = 3.28; top = 4.92
    box("hall_wall", (hcx, hcy, BASE + (eave - BASE) / 2), (hx1 - hx0, hd, eave - BASE), "M_BldBody", bevel=0.05)
    # heavy concrete base + buttresses
    box("hall_base", (hcx, hcy, BASE + 0.38), (hx1 - hx0 + 0.10, hd + 0.10, 0.76), "M_BldConcrete", bevel=0.05)
    for i in range(6):
        xx = hx0 + 0.1 + i * (hx1 - hx0 - 0.2) / 5
        for yy in (hcy + hd / 2 + 0.08, hcy - hd / 2 - 0.08):
            box("buttress", (xx, yy, BASE + 0.48), (0.30, 0.26, 0.96), "M_BldConcrete", bevel=0.04)
            box("buttress_cap", (xx, yy, BASE + 0.99), (0.36, 0.32, 0.10), "M_BldConcrete", bevel=0.03)
    # external steel columns full height front/back
    for i in range(6):
        xx = hx0 + 0.02 + i * (hx1 - hx0 - 0.04) / 5
        box("front_col", (xx, hcy + hd / 2 + 0.07, eave / 2 + 0.45), (0.18, 0.16, eave + 0.3), "M_BldMetal", bevel=0.025)
    # frieze stripe
    box("hall_stripe", (hcx, hcy, eave - 0.22), (hx1 - hx0 + 0.08, hd + 0.08, 0.15), "M_BldStripe", bevel=0.02)

    # sawtooth roof: 3 bays
    bays = 3
    bw = (hx1 - hx0) / bays
    hd2 = hd / 2
    for b in range(bays):
        bx0 = hx0 + b * bw + 0.04; bx1 = hx0 + (b + 1) * bw - 0.04
        bcx = (bx0 + bx1) / 2
        # wedge roof profile: high vertical glazed face at front (+hd2) facing +Y, slope descends to rear eave
        prism("saw_roof", [(-hd2 - 0.20, eave), (hd2 + 0.12, eave), (hd2 + 0.12, top)], "X", bx0 - 0.02, bx1 + 0.02, "M_BldRoof", bevel=0.035)
        # glazed North-light vertical face at front high side facing +Y (visible in front/elevated/RTS views)
        gy = hcy + hd2 + 0.13
        window_grid("saw_glass", (bcx, gy, (eave + top) / 2 + 0.06), bw - 0.36, (top - eave) * 0.72, 4, 2, normal="Y")
        # top cap / ridge beam at high edge
        box("saw_cap", (bcx, hcy + hd2 + 0.14, top + 0.05), (bw + 0.06, 0.28, 0.12), "M_BldMetal", bevel=0.025)
        # rear eave gutter
        box("saw_gutter", (bcx, hcy - hd2 - 0.18, eave - 0.03), (bw + 0.02, 0.14, 0.14), "M_BldMetal", bevel=0.03)
        # single broad panel seam per bay (was three battens per bay -> visually noisy at RTS distance)
        ang = math.atan2(top - eave, hd + 0.32)
        slen = math.hypot(top - eave, hd + 0.32)
        my = hcy + (-hd2 - 0.20 + hd2 + 0.12) / 2
        mz = (top + eave) / 2
        box("saw_seam", (bcx, my, mz + 0.075), (0.055, slen - 0.16, 0.035), "M_BldRoof", bevel=0.01, rot=(ang, 0, 0))
        # structural divider beam between sawtooth bays, tying roof to wall top
        if b > 0:
            beam("saw_divider", (bx0 - 0.04, hcy - hd2 - 0.18, eave + 0.04), (bx0 - 0.04, hcy + hd2 + 0.10, top - 0.04), 0.13, 0.16, "M_BldDark", bevel=0.02)
    # triangular gable ends of sawtooth volume
    prism("saw_end_l", [(-hd2 - 0.20, eave), (hd2 + 0.12, eave), (hd2 + 0.12, top)], "X", hx0 - 0.06, hx0, "M_BldBody", bevel=0.03)
    prism("saw_end_r", [(-hd2 - 0.20, eave), (hd2 + 0.12, eave), (hd2 + 0.12, top)], "X", hx1, hx1 + 0.06, "M_BldBody", bevel=0.03)

    # front bay doors (2 large)
    fy = hcy + hd2
    roll_door("bay_door_l", -1.9, fy + 0.01, 0.42, 1.55, 2.25, slats=10, mat_slat="M_BldMetal")
    roll_door("bay_door_r", 0.05, fy + 0.01, 0.42, 1.55, 2.25, slats=10, mat_slat="M_BldMetal")
    # concrete portal frames around doors with hazard base
    for xx, ww in ((-1.9, 1.55), (0.05, 1.55)):
        for sx in (-1, 1):
            pxx = xx + sx * (ww / 2 + 0.16)
            box("door_pil", (pxx, fy + 0.13, 1.80), (0.28, 0.30, 2.72), "M_BldConcrete", bevel=0.035)
            box("door_pil_guard", (pxx, fy + 0.29, 0.75), (0.30, 0.10, 0.66), "M_BldStripe", bevel=0.02)
        box("door_header", (xx, fy + 0.12, 3.0), (ww + 0.62, 0.28, 0.26), "M_BldMetal", bevel=0.035)
    # rail tracks on dock & ramp
    for dx in (-0.45, 0.45):
        box("rail_track", (0.05 + dx, 2.98, 0.485), (0.07, 1.9, 0.035), "M_BldMetal", bevel=0.008)
    # heavy overhead gantry truss across front facade at z=3.95
    gz = 3.95
    box("gantry_bot", (-0.35, fy + 0.62, gz), (5.9, 0.20, 0.22), "M_BldMetal", bevel=0.03)
    box("gantry_top", (-0.35, fy + 0.62, gz + 0.62), (5.9, 0.16, 0.18), "M_BldMetal", bevel=0.03)
    for i in range(6):
        xx = -3.2 + i * (5.8 / 6.0)
        beam("gantry_diag", (xx, fy + 0.62, gz + 0.08), (xx + 0.483, fy + 0.62, gz + 0.56), 0.075, 0.075, "M_BldMetal")
        beam("gantry_diag2", (xx + 0.483, fy + 0.62, gz + 0.56), (xx + 0.967, fy + 0.62, gz + 0.08), 0.075, 0.075, "M_BldMetal")
        box("gantry_vert", (xx, fy + 0.62, gz + 0.32), (0.06, 0.06, 0.54), "M_BldMetal", bevel=0.012)
    # gantry support posts with concrete bases
    for xx in (-3.28, 2.58):
        box("gantry_post_base", (xx, fy + 0.62, 0.72), (0.42, 0.42, 1.0), "M_BldConcrete", bevel=0.04)
        box("gantry_post", (xx, fy + 0.62, 2.75), (0.22, 0.22, 3.3), "M_BldMetal", bevel=0.03)
        box("gantry_guard", (xx, fy + 0.82, 0.86), (0.28, 0.06, 0.42), "M_BldStripe", bevel=0.015)
        beam("gantry_knee", (xx, fy + 0.62, 3.35), (xx + (0.55 if xx < 0 else -0.55), fy + 0.62, gz + 0.2), 0.10, 0.10, "M_BldMetal")
    # hoist trolley + chains + hook on gantry
    box("gantry_trolley", (-0.45, fy + 0.62, gz + 0.12), (0.48, 0.42, 0.30), "M_BldDark", bevel=0.04)
    box("gantry_trolley_w", (-0.68, fy + 0.62, gz + 0.30), (0.15, 0.28, 0.15), "M_BldMetal", bevel=0.03)
    box("gantry_trolley_w2", (-0.22, fy + 0.62, gz + 0.30), (0.15, 0.28, 0.15), "M_BldMetal", bevel=0.03)
    tube("chain_l", [(-0.57, fy + 0.56, gz - 0.02), (-0.57, fy + 0.56, 2.32)], 0.028, "M_BldDark", res=4)
    tube("chain_r", [(-0.33, fy + 0.68, gz - 0.02), (-0.33, fy + 0.68, 2.32)], 0.028, "M_BldDark", res=4)
    box("gantry_hookblock", (-0.45, fy + 0.62, 2.22), (0.36, 0.26, 0.32), "M_BldStripe", bevel=0.04)
    tube("gantry_hook", arc_pts((-0.45, fy + 0.62, 1.98), 0.14, math.radians(200), math.radians(470), n=10, plane="XZ"), 0.045, "M_BldDark")

    # side windows on east wall (x=2.5) and west wall
    window_grid("east_win_hi", (hx1 + 0.05, -0.1, 2.55), 2.4, 0.62, 4, 1, normal="X")
    window_grid("east_win_lo", (hx1 + 0.05, -0.1, 1.55), 1.1, 0.85, 2, 1, normal="X")
    # roof ridge perimeter railing at back? small.

    # --- left tower / artillery ranging tower: compact square steel tower braced directly to the hall west wall
    tcx, tcy = -3.72, 0.0
    box("tower_base", (tcx, tcy, BASE + 1.02), (0.92, 2.05, 2.04), "M_BldConcrete", bevel=0.06)
    box("tower_base_band", (tcx, tcy, 2.10), (0.96, 2.09, 0.14), "M_BldStripe", bevel=0.02)
    # main steel legs + horizontal frames (from concrete base top 2.28 to deck 6.46)
    legs = (-0.38, 0.38); bays_y = (-0.86, 0.86)
    for dx in legs:
        for dy in bays_y:
            box("tower_leg", (tcx + dx, tcy + dy, 4.35), (0.14, 0.14, 4.15), "M_BldMetal", bevel=0.02)
    for zz in (2.42, 3.22, 4.02, 4.82, 5.62, 6.30):
        for dy in bays_y:
            box("tower_ring_f", (tcx, tcy + dy, zz), (0.92, 0.09, 0.09), "M_BldDark", bevel=0.015)
        for dx in legs:
            box("tower_ring_s", (tcx + dx, tcy, zz), (0.09, 1.80, 0.09), "M_BldDark", bevel=0.015)
    for i, zz in enumerate((2.42, 3.22, 4.02, 4.82, 5.62)):
        zn = zz + 0.80
        for dy in bays_y:
            beam("tower_brace_f", (tcx - 0.38, tcy + dy, zz), (tcx + 0.38, tcy + dy, zn), 0.058, 0.058, "M_BldMetal")
        for dx in legs:
            beam("tower_brace_s", (tcx + dx, tcy - 0.86, zz), (tcx + dx, tcy + 0.86, zn), 0.058, 0.058, "M_BldMetal")
    # direct steel ties from tower into the hall structure (no floating cross-hall jib)
    for zz in (3.46, 5.18):
        for dy in (-0.72, 0.72):
            box("tower_wall_tie", (tcx + 0.47, tcy + dy, zz), (0.34, 0.16, 0.18), "M_BldDark", bevel=0.025)
    # caged access ladder on the tower rear face
    ladder("tower_ladder", (tcx, tcy - 0.94, BASE), 6.05, "M_BldMetal")
    # tower top platform + railing + radar/sensor cab + dish
    box("tower_deck", (tcx, tcy, 6.52), (1.28, 2.24, 0.16), "M_BldMetal", bevel=0.04)
    railing("tower_rail_f", [(tcx - 0.57, tcy + 1.06, 6.60), (tcx + 0.57, tcy + 1.06, 6.60)], 0.82)
    railing("tower_rail_b", [(tcx - 0.57, tcy - 1.06, 6.60), (tcx + 0.57, tcy - 1.06, 6.60)], 0.82)
    railing("tower_rail_l", [(tcx - 0.57, tcy - 1.06, 6.60), (tcx - 0.57, tcy + 1.06, 6.60)], 0.82)
    railing("tower_rail_r", [(tcx + 0.57, tcy - 1.06, 6.60), (tcx + 0.57, tcy + 1.06, 6.60)], 0.82)
    box("radar_cab", (tcx + 0.02, tcy - 0.34, 6.94), (0.86, 1.02, 0.68), "M_BldBody", bevel=0.05)
    window_grid("radar_cab_glass", (tcx + 0.02, tcy + 0.19, 7.02), 0.72, 0.30, 3, 1, normal="Y", frame_mat="M_BldDark")
    box("radar_cab_roof", (tcx + 0.02, tcy - 0.34, 7.32), (0.98, 1.14, 0.08), "M_BldRoof", bevel=0.025)
    # radar dish on pedestal at front half of deck
    cyl("radar_ped", (tcx, tcy + 0.48, 6.92), 0.14, 0.72, "M_BldMetal", seg=14)
    rot_dish = (math.radians(58), 0, math.radians(15))
    cyl("radar_dish", (tcx + 0.05, tcy + 0.60, 7.47), 0.54, 0.15, "M_BldBody", r2=0.10, seg=22, rot=rot_dish)
    cyl("radar_dish_back", (tcx + 0.02, tcy + 0.54, 7.41), 0.19, 0.22, "M_BldDark", seg=14, rot=rot_dish)
    tube("radar_feed", [(tcx + 0.05, tcy + 0.60, 7.47), (tcx + 0.27, tcy + 1.02, 7.82)], 0.028, "M_BldDark", res=4)
    box("radar_feed_head", (tcx + 0.27, tcy + 1.02, 7.82), (0.12, 0.12, 0.16), "M_BldStripe", bevel=0.025)
    tube("tower_antenna", [(tcx, tcy - 0.88, 6.60), (tcx, tcy - 0.88, 8.22)], 0.03, "M_BldMetal")
    tube("tower_antenna_cross", [(tcx - 0.30, tcy - 0.88, 7.72), (tcx + 0.30, tcy - 0.88, 7.72)], 0.025, "M_BldMetal")

    # --- right annex (loading/boiler house): x[2.5,4.35], y[-2.3,1.05], height 2.35
    ax0, ax1 = 2.5, 4.35; ay0, ay1 = -2.3, 1.05; acx = (ax0 + ax1) / 2; acy = (ay0 + ay1) / 2
    ah = 2.25
    box("annex_wall", (acx, acy, BASE + (ah - BASE) / 2), (ax1 - ax0, ay1 - ay0, ah - BASE), "M_BldBody", bevel=0.05)
    box("annex_base", (acx, acy, BASE + 0.37), (ax1 - ax0 + 0.08, ay1 - ay0 + 0.08, 0.74), "M_BldConcrete", bevel=0.05)
    box("annex_stripe", (acx, acy, 1.92), (ax1 - ax0 + 0.06, ay1 - ay0 + 0.06, 0.14), "M_BldStripe", bevel=0.02)
    # flat roof with slight slope
    box("annex_roof", (acx, acy, ah + 0.08), (ax1 - ax0 + 0.3, ay1 - ay0 + 0.3, 0.15), "M_BldRoof", bevel=0.04, rot=(math.radians(2.5), 0, 0))
    # boiler annex roof: two clean seams only
    for i in range(2):
        yy = ay0 + 0.35 + i * 1.35
        box("annex_roof_rib", (acx, yy, ah + 0.17), (ax1 - ax0 + 0.20, 0.045, 0.03), "M_BldRoof", bevel=0.008)
    # annex front: steel double door + window
    box("annex_door", (3.42, ay1 + 0.05, BASE + 1.02), (1.05, 0.12, 1.85), "M_BldMetal", bevel=0.03)
    box("annex_door_seam", (3.42, ay1 + 0.115, BASE + 1.02), (0.05, 0.04, 1.75), "M_BldDark", bevel=0.008)
    box("annex_door_win", (3.42, ay1 + 0.12, 1.88), (0.55, 0.035, 0.32), "M_BldGlass", bevel=0.01)
    box("annex_door_canopy", (3.42, ay1 + 0.36, 2.42), (1.35, 0.62, 0.09), "M_BldRoof", bevel=0.025)
    # pressure tanks on annex roof / alongside
    for k, (ty2, rr) in enumerate(((-1.35, 0.36), (-0.45, 0.36))):
        cyl("pressure_tank", (acx + 0.05, ty2, ah + 0.58 + rr), rr, 1.55, "M_BldMetal", axis="X", seg=22)
        for dx in (-0.55, 0.55):
            cyl("tank_band", (acx + 0.05 + dx, ty2, ah + 0.58 + rr), rr + 0.025, 0.10, "M_BldDark", axis="X", seg=22)
        box("tank_cradle_a", (acx - 0.45, ty2, ah + 0.42), (0.14, 0.76, 0.20), "M_BldConcrete", bevel=0.025)
        box("tank_cradle_b", (acx + 0.55, ty2, ah + 0.42), (0.14, 0.76, 0.20), "M_BldConcrete", bevel=0.025)
    tube("tank_pipe", [(acx - 0.72, -0.9, ah + 0.86), (2.55, -0.9, ah + 0.86), (2.55, -0.9, 3.35), (2.15, -0.9, 3.35)], 0.075, "M_BldMetal")
    cyl("tank_valve", (2.48, -0.9, ah + 0.86), 0.13, 0.22, "M_BldStripe", axis="X", seg=12)

    # --- twin exhaust stacks at rear of hall, in steel support frames
    for si, (sx, sy, hh) in enumerate(((-1.55, -2.45, 5.55), (0.55, -2.52, 5.15))):
        cyl("stack_base", (sx, sy, BASE + 0.35), 0.38, 0.7, "M_BldConcrete", seg=18)
        cyl("stack", (sx, sy, (BASE + hh) / 2 + 0.35), 0.26, hh - 0.7, "M_BldMetal", r2=0.20, seg=18)
        for zz in (1.95, 3.25, hh - 0.85, hh - 0.25):
            cyl("stack_ring", (sx, sy, zz), 0.275, 0.11, "M_BldDark", seg=18)
        cyl("stack_rain_cap", (sx, sy, hh + 0.22), 0.33, 0.08, "M_BldDark", seg=18)
        for dx in (-0.26, 0.26):
            box("stack_cap_post", (sx + dx, sy, hh + 0.11), (0.05, 0.05, 0.22), "M_BldMetal", bevel=0.008)
        beam("stack_brace_l", (sx, sy, 4.35), (sx - 0.42, sy + 0.62, 4.05), 0.055, 0.055, "M_BldMetal")
        beam("stack_brace_r", (sx, sy, 3.45), (sx + 0.42, sy + 0.58, 3.15), 0.055, 0.055, "M_BldMetal")
    # shared steel H-frame linking the twin exhaust stacks into one engineered assembly
    for zz in (2.65, 4.22):
        box("stack_link_beam", (-0.50, -2.48, zz), (2.42, 0.10, 0.12), "M_BldDark", bevel=0.02)
        box("stack_link_post", (-0.50, -2.48, (2.65 + 4.22) / 2), (0.10, 0.10, 1.57), "M_BldDark", bevel=0.02)
    beam("stack_link_x1", (-1.55, -2.42, 2.65), (0.55, -2.50, 4.22), 0.05, 0.05, "M_BldMetal")
    beam("stack_link_x2", (0.55, -2.50, 2.65), (-1.55, -2.42, 4.22), 0.05, 0.05, "M_BldMetal")

    # --- ground props: crates, shells, drums, blast wall
    def crate(cx, cy, cz, sx, sy, sz, rotz=0.0, mat="M_BldWood"):
        box("crate", (cx, cy, cz + sz / 2), (sx, sy, sz), mat, bevel=0.03, rot=(0, 0, rotz))
        for ex in (-sx / 2 + 0.035, sx / 2 - 0.035):
            dx = math.cos(rotz) * ex; dy = math.sin(rotz) * ex
            box("crate_b", (cx + dx, cy + dy, cz + sz / 2), (0.075, sy + 0.03, sz + 0.03), "M_BldDark", bevel=0.015, rot=(0, 0, rotz))
        for ee in (0.04, sz - 0.04):
            box("crate_h", (cx, cy, cz + ee), (sx + 0.03, sy + 0.03, 0.08), "M_BldDark", bevel=0.015, rot=(0, 0, rotz))

    crate(2.95, 1.55, 0.20, 0.9, 0.62, 0.55)
    crate(3.95, 1.62, 0.20, 0.78, 0.62, 0.50)
    crate(3.42, 1.58, 0.75, 0.65, 0.52, 0.42, rotz=0.15)
    # artillery shells on wood pallet near dock left
    box("shell_pallet", (-3.15, 2.55, 0.50), (1.05, 0.82, 0.10), "M_BldWood", bevel=0.025)
    for i in range(5):
        for j in range(2):
            xx = -3.52 + i * 0.19; yy = 2.38 + j * 0.30
            cyl("shell", (xx, yy, 0.77), 0.062, 0.48, "M_BldStripe", seg=12)
            cyl("shell_tip", (xx, yy, 1.06), 0.062, 0.12, "M_BldMetal", r2=0.012, seg=12)
    # fuel drums by annex rear
    for i, (dx, dy) in enumerate(((0, 0), (0.44, 0.05), (0.16, 0.42))):
        cyl("drum", (4.0 + dx - 0.35, -2.02 + dy, 0.46), 0.20, 0.64, "M_BldStripe", seg=16)
        cyl("drum_band", (4.0 + dx - 0.35, -2.02 + dy, 0.46), 0.21, 0.05, "M_BldDark", seg=16)
    # concrete blast barriers front corners
    for sx in (-4.15, 4.2):
        prism("blast_wall", [(-0.16, 0.0), (0.16, 0.0), (0.10, 0.92), (-0.10, 0.92)], "X", sx - 0.06, sx + 0.06, "M_BldConcrete", bevel=0.025)
        prism("blast_wall2", [(-0.16, 0.0), (0.16, 0.0), (0.10, 0.92), (-0.10, 0.92)], "X", sx - 0.5, sx + 0.5, "M_BldConcrete", bevel=0.025)
    # barrels along east wall
    cyl("side_barrel", (4.15, -0.55, 0.48), 0.22, 0.70, "M_BldMetal", seg=16)
    cyl("side_barrel2", (4.15, -0.05, 0.48), 0.22, 0.70, "M_BldMetal", seg=16)
    # ladder to annex roof
    ladder("annex_ladder", (4.18, 0.8, 0.26), 2.15, "M_BldMetal")
    return finish("ArtilleryFactory_R3")


# =====================================================================================
# V15B ResearchCenter R2
# =====================================================================================
def build_research():
    reset()
    BASE = 0.24
    # --- podium / terraces
    box("podium", (0, 0, BASE / 2), (8.8, 5.6, BASE), "M_BldConcrete", bevel=0.07)
    box("terrace", (0.0, -0.35, BASE + 0.11), (6.6, 4.3, 0.22), "M_BldConcrete", bevel=0.05)
    # entrance steps (broad) at front +Y
    for i in range(4):
        box("ent_step", (0.85, 2.25 + i * 0.22, BASE + 0.22 - i * 0.055), (3.6, 0.26, 0.14), "M_BldConcrete", bevel=0.025)
    # planter walls flanking entrance
    for sx, cx in ((-1, -1.65), (1, 3.35)):
        box("planter_wall", (cx, 2.28, 0.42), (1.1, 0.62, 0.36), "M_BldConcrete", bevel=0.04)
        box("planter_in", (cx, 2.28, 0.58), (0.88, 0.42, 0.10), "M_BldDark", bevel=0.02)

    # --- rotunda + dome center (-1.95, -0.40)
    rcx, rcy = -1.95, -0.40
    drum_z0 = BASE + 0.22  # 0.46
    drum_h = 1.95
    drum_top = drum_z0 + drum_h  # 2.41
    R = 1.95
    # concrete circular base ring / plinth drum
    cyl("rot_base", (rcx, rcy, drum_z0 + 0.32), 2.08, 0.64, "M_BldConcrete", seg=36)
    # lower drum wall (body) & mid ring
    cyl("rot_drum_lower", (rcx, rcy, drum_z0 + 0.64 + 0.48), R, 0.96, "M_BldBody", seg=36)
    cyl("rot_band", (rcx, rcy, drum_z0 + 0.64 + 0.96), R + 0.035, 0.14, "M_BldMetal", seg=36)
    # upper drum glazing band
    glz0 = drum_z0 + 0.64 + 1.03
    cyl("rot_glass", (rcx, rcy, (glz0 + drum_top) / 2), R - 0.04, drum_top - glz0, "M_BldGlass", seg=36)
    # vertical mullions around upper drum
    for k in range(24):
        th = 2 * PI * k / 24
        x = rcx + (R - 0.01) * math.cos(th); y = rcy + (R - 0.01) * math.sin(th)
        box("rot_mullion", (x, y, (glz0 + drum_top) / 2), (0.10, 0.12, drum_top - glz0), "M_BldMetal", bevel=0.015, rot=(0, 0, th))
    # horizontal transom
    cyl("rot_transom", (rcx, rcy, (glz0 + drum_top) / 2), R + 0.01, 0.07, "M_BldMetal", seg=36)
    # lower drum vertical ribs/pilasters (12) + accent stripe band
    for k in range(12):
        th = 2 * PI * k / 12 + PI / 12
        x = rcx + (R + 0.02) * math.cos(th); y = rcy + (R + 0.02) * math.sin(th)
        box("rot_pilaster", (x, y, drum_z0 + 0.64 + 0.48), (0.14, 0.18, 0.96), "M_BldConcrete", bevel=0.02, rot=(0, 0, th))
    cyl("rot_foot_ring", (rcx, rcy, drum_z0 + 0.20), R + 0.12, 0.22, "M_BldConcrete", seg=36)
    # accent ring (team color) below deck
    cyl("rot_stripe", (rcx, rcy, drum_top - 0.05), R + 0.045, 0.09, "M_BldStripe", seg=36)
    # observatory deck ring + concrete collar seating the dome (integrates dome, drum and ribs)
    deck_z = drum_top + 0.09
    cyl("rot_deck", (rcx, rcy, deck_z), R + 0.26, 0.18, "M_BldMetal", seg=36)
    # twelve corbelled brackets under the observation deck (visual load path from drum to deck)
    for k in range(12):
        th = 2 * PI * k / 12 + PI / 12
        x = rcx + (R + 0.12) * math.cos(th); y = rcy + (R + 0.12) * math.sin(th)
        box("rot_corbel", (x, y, deck_z - 0.16), (0.30, 0.16, 0.26), "M_BldConcrete", bevel=0.025, rot=(0, 0, th))
    cyl("rot_collar", (rcx, rcy, deck_z + 0.14), R + 0.02, 0.30, "M_BldConcrete", seg=36)
    cyl("rot_collar_cap", (rcx, rcy, deck_z + 0.31), R + 0.06, 0.08, "M_BldMetal", seg=36)
    # dome sits in the collar (lower opaque curb -> glazed dome, no hard glass-on-deck intersection)
    dome_cz = deck_z + 0.34
    Rd = R - 0.10
    hemisphere("rot_dome", (rcx, rcy, dome_cz), Rd, "M_BldGlass", seg_u=36, seg_v=9)
    dome_ribs("rot_dome", (rcx, rcy, dome_cz), Rd, nribs=10, mat="M_BldDark", rib_r=0.044, rings=(0.46, 0.92))
    # deck railing (partial, front arc)
    rail_pts = arc_pts((rcx, rcy, deck_z + 0.35), R + 0.18, math.radians(205), math.radians(335), n=10)
    railing("rot_rail", rail_pts, 0.56, spacing=0.55)

    # --- structural fins radiating from rotunda to integrate with wings & ground
    fin_specs = [(math.radians(200), 0.55), (math.radians(240), 0.55), (math.radians(300), 0.50), (math.radians(340), 0.42)]
    for ang, length in fin_specs:
        # boxes rotated pointing outward
        fx = rcx + (R + length * 0.38) * math.cos(ang)
        fy = rcy + (R + length * 0.38) * math.sin(ang)
        box("rot_fin", (fx, fy, 1.45), (length + 0.25, 0.22, 2.2), "M_BldConcrete", bevel=0.04, rot=(0, 0, ang))
        box("rot_fin_cap", (fx, fy, 2.58), (length + 0.32, 0.28, 0.12), "M_BldBody", bevel=0.025, rot=(0, 0, ang))

    # --- right main laboratory wing (2 storeys): x[0.0,4.25], y[-2.35,1.15], wall z 0.46..2.95
    wx0, wx1 = 0.05, 4.25; wy0, wy1 = -2.35, 1.15
    wcx = (wx0 + wx1) / 2; wcy = (wy0 + wy1) / 2
    wbase = BASE + 0.22  # 0.46 on terrace
    wz1 = 3.02
    box("wing_wall", (wcx, wcy, (wbase + wz1) / 2), (wx1 - wx0, wy1 - wy0, wz1 - wbase), "M_BldBody", bevel=0.06)
    box("wing_base_band", (wcx, wcy, wbase + 0.35), (wx1 - wx0 + 0.08, wy1 - wy0 + 0.08, 0.70), "M_BldConcrete", bevel=0.05)
    # horizontal window bands on front (+Y y=1.15): upper ribbon & lower partial
    window_grid("wing_win_upper", (2.18, wy1 + 0.055, 2.42), 3.05, 0.64, 6, 1, normal="Y")
    window_grid("wing_win_lower", (2.35, wy1 + 0.055, 1.24), 2.15, 0.74, 5, 1, normal="Y")
    # deep structural floor band / lintel between storeys — creates real facade depth and shadow line
    box("wing_mid_band", (wcx, wy1 + 0.22, 1.86), (wx1 - wx0 + 0.10, 0.46, 0.16), "M_BldConcrete", bevel=0.03)
    # deep vertical piers projecting from the facade (replaces thin decorative fins)
    for xx in (0.24, 1.24, 2.28, 3.30, 4.14):
        box("wing_pier", (xx, wy1 + 0.19, (wbase + wz1) / 2 + 0.16), (0.20, 0.46, wz1 - wbase + 0.34), "M_BldConcrete", bevel=0.03)
        box("wing_pier_cap", (xx, wy1 + 0.20, wz1 + 0.12), (0.28, 0.52, 0.10), "M_BldBody", bevel=0.02)
    # sun shade slab over upper ribbon window, cantilevered from the pier line
    box("wing_sunshade", (wcx, wy1 + 0.38, 2.82), (wx1 - wx0 + 0.10, 0.66, 0.09), "M_BldBody", bevel=0.028)
    # flat roof slab + deep overhanging cornice (strong roof silhouette rather than flush box top)
    box("wing_roof", (wcx, wcy, wz1 + 0.09), (wx1 - wx0 + 0.62, wy1 - wy0 + 0.62, 0.18), "M_BldRoof", bevel=0.045)
    box("wing_cornice", (wcx, wcy, wz1 - 0.04), (wx1 - wx0 + 0.34, wy1 - wy0 + 0.34, 0.14), "M_BldBody", bevel=0.03)
    # roof parapet body/white band
    for oy in (wy0 - 0.10, wy1 + 0.10):
        box("wing_parapet_y", (wcx, oy, wz1 + 0.30), (wx1 - wx0 + 0.36, 0.12, 0.26), "M_BldConcrete", bevel=0.025)
    for ox in (wx0 - 0.10, wx1 + 0.10):
        box("wing_parapet_x", (ox, wcy, wz1 + 0.30), (0.12, wy1 - wy0 + 0.24, 0.26), "M_BldConcrete", bevel=0.025)
    # team accent fascia strip on roof edge front
    box("wing_fascia_stripe", (wcx, wy1 + 0.15, wz1 + 0.045), (wx1 - wx0 + 0.30, 0.04, 0.11), "M_BldStripe", bevel=0.012)
    # east gable/side facade windows & entrance
    window_grid("wing_win_east", (wx1 + 0.055, -0.65, 2.25), 2.0, 0.70, 4, 1, normal="X")
    window_grid("wing_win_east_lo", (wx1 + 0.055, -0.35, 1.15), 1.1, 1.0, 2, 2, normal="X")
    # wing roof items: skylights, HVAC, solar/thermal panels
    for k, xx in enumerate((1.0, 2.05, 3.05)):
        box("roof_skylight_frame", (xx, -0.55, wz1 + 0.25), (0.85, 1.25, 0.14), "M_BldMetal", bevel=0.03)
        box("roof_skylight_glass", (xx, -0.55, wz1 + 0.33), (0.73, 1.13, 0.06), "M_BldGlass", bevel=0.02)
    box("roof_hvac", (3.55, -1.75, wz1 + 0.42), (1.1, 0.85, 0.48), "M_BldMetal", bevel=0.05)
    for dx in (-0.26, 0.26):
        cyl("roof_hvac_fan", (3.55 + dx, -1.75, wz1 + 0.68), 0.22, 0.07, "M_BldDark", seg=18)
    # small secondary instrument dome on wing roof (rear right)
    sdx, sdy, sdz = 1.35, -1.65, wz1 + 0.20
    cyl("mini_dome_base", (sdx, sdy, sdz + 0.16), 0.62, 0.32, "M_BldConcrete", seg=24)
    hemisphere("mini_dome", (sdx, sdy, sdz + 0.32), 0.56, "M_BldMetal", seg_u=24, seg_v=6)
    dome_ribs("mini_dome", (sdx, sdy, sdz + 0.32), 0.56, nribs=6, mat="M_BldDark", rib_r=0.022, rings=(0.5,))
    # telescope tube poking out of mini dome (slanted)
    cyl("mini_telescope", (sdx + 0.15, sdy + 0.25, sdz + 0.72), 0.09, 0.9, "M_BldStripe", r2=0.11, seg=16, rot=(math.radians(55), 0, math.radians(-28)))

    # --- glass entrance atrium + floating canopy (front, x[-0.45,2.15], y[1.15,2.15])
    ex0, ex1 = -0.35, 2.25; ey0, ey1 = 0.98, 2.12; ecx = (ex0 + ex1) / 2; ecy = (ey0 + ey1) / 2
    ez1 = 2.48
    box("atrium_glass", (ecx, ecy, (wbase + ez1) / 2), (ex1 - ex0, ey1 - ey0, ez1 - wbase), "M_BldGlass", bevel=0.03)
    # atrium frame columns & mullions
    for xx in (ex0 + 0.05, ex0 + 0.66, ex0 + 1.30, ex0 + 1.95, ex1 - 0.05):
        box("atrium_mull_v", (xx, ey1 + 0.02, (wbase + ez1) / 2), (0.085, 0.10, ez1 - wbase), "M_BldMetal", bevel=0.015)
    for xx in (ex0 + 0.05, ex1 - 0.05):
        box("atrium_post_side", (xx, ecy, (wbase + ez1) / 2), (0.09, ey1 - ey0 + 0.04, ez1 - wbase), "M_BldMetal", bevel=0.015)
    for zz in (wbase + 0.06, 1.48, 2.0, ez1 - 0.03):
        box("atrium_mull_h", (ecx, ey1 + 0.02, zz), (ex1 - ex0, 0.10, 0.085), "M_BldMetal", bevel=0.015)
    # entrance double glass doors frame
    for dx in (-0.44, 0.0, 0.44):
        box("atrium_door_mull", (ecx + dx, ey1 + 0.07, 1.04), (0.07, 0.10, 1.14), "M_BldMetal", bevel=0.015)
    box("atrium_door_top", (ecx, ey1 + 0.07, 1.62), (1.1, 0.10, 0.08), "M_BldMetal", bevel=0.015)
    # floating roof canopy, extends forward +Y — two-layer concrete slab with hanger rods back to wing frame
    can_y0, can_y1 = 1.0, 2.82
    box("canopy", (ecx - 0.1, (can_y0 + can_y1) / 2, ez1 + 0.14), (3.25, can_y1 - can_y0 + 0.15, 0.16), "M_BldConcrete", bevel=0.045)
    box("canopy_soffit", (ecx - 0.1, (can_y0 + can_y1) / 2, ez1 + 0.045), (2.90, can_y1 - can_y0 - 0.28, 0.07), "M_BldBody", bevel=0.025)
    box("canopy_fascia", (ecx - 0.1, can_y1 + 0.04, ez1 + 0.14), (3.30, 0.09, 0.22), "M_BldMetal", bevel=0.02)
    box("canopy_lightstrip", (ecx - 0.1, (can_y0 + can_y1) / 2 + 0.25, ez1 + 0.00), (2.6, 0.12, 0.04), "M_BldStripe", bevel=0.01)
    # steel hanger rods from wing lintel to canopy front edge, plus back-span beams tying slab to wing
    for sx in (-1, 1):
        px = ecx - 0.1 + sx * 1.10
        beam("canopy_hanger", (px, can_y1 - 0.22, ez1 + 0.22), (px, wy1 + 0.14, 3.10), 0.045, 0.045, "M_BldMetal")
        box("canopy_backbeam", (px, (wy1 + can_y1) / 2, ez1 + 0.07), (0.13, can_y1 - wy1 + 0.25, 0.13), "M_BldMetal", bevel=0.025)
    # slender columns supporting canopy front corners
    for sx in (-1, 1):
        px = ecx - 0.1 + sx * 1.42
        cyl("canopy_col", (px, can_y1 - 0.22, (0.46 + ez1 + 0.06) / 2), 0.075, ez1 + 0.06 - 0.46, "M_BldMetal", seg=16)
        box("canopy_col_base", (px, can_y1 - 0.22, 0.48), (0.28, 0.28, 0.10), "M_BldConcrete", bevel=0.02)
    # link block between rotunda and wing behind atrium (x[-0.15,0.45], y[-1.3,0.85], height 2.25)
    box("link_block", (0.15, -0.30, (wbase + 2.35) / 2), (0.85, 2.2, 2.35 - wbase), "M_BldBody", bevel=0.04)
    box("link_roof", (0.15, -0.30, 2.42), (1.05, 2.4, 0.14), "M_BldRoof", bevel=0.035)
    window_grid("link_win", (0.15, -0.30 + 1.10 + 0.055, 1.62), 1.5, 0.8, 3, 1, normal="Y")

    # --- rear-left lab annex: x[-4.35,-3.05], y[-2.45,-0.95], height 1.85
    lx0, lx1 = -4.35, -3.05; ly0, ly1 = -2.45, -0.95; lcx = (lx0 + lx1) / 2; lcy = (ly0 + ly1) / 2
    lh = 1.95
    box("annex_wall", (lcx, lcy, (wbase + lh) / 2), (lx1 - lx0, ly1 - ly0, lh - wbase), "M_BldBody", bevel=0.05)
    box("annex_roof", (lcx, lcy, lh + 0.075), (lx1 - lx0 + 0.28, ly1 - ly0 + 0.28, 0.15), "M_BldRoof", bevel=0.04)
    box("annex_stripe", (lcx, ly1 + 0.015, lh - 0.20), (lx1 - lx0 + 0.06, 0.04, 0.10), "M_BldStripe", bevel=0.012)
    window_grid("annex_win_e", (lx1 + 0.055, lcy + 0.1, 1.40), 0.80, 0.62, 2, 1, normal="X")
    window_grid("annex_win_w", (lx0 - 0.055, lcy, 1.40), 1.0, 0.62, 2, 1, normal="X")
    # rooftop heat pump
    box("annex_hp", (lcx, lcy, lh + 0.36), (0.75, 0.85, 0.42), "M_BldMetal", bevel=0.04)
    cyl("annex_hp_fan", (lcx, lcy - 0.08, lh + 0.59), 0.24, 0.06, "M_BldDark", seg=18)

    # --- vertical instrument tower / mast between wing and rear (at x=1.25, y=-2.15)
    ix, iy = 2.95, -2.05
    box("itower_base", (ix, iy, (wbase + 3.45) / 2), (0.78, 0.78, 3.45 - wbase), "M_BldBody", bevel=0.05)
    box("itower_band", (ix, iy, 3.08), (0.82, 0.82, 0.14), "M_BldStripe", bevel=0.02)
    for zz in (1.45, 2.25):
        box("itower_win", (ix, iy + 0.395, zz), (0.48, 0.03, 0.42), "M_BldGlass", bevel=0.01)
    box("itower_roof", (ix, iy, 3.52), (0.94, 0.94, 0.12), "M_BldConcrete", bevel=0.03)
    # mast
    tube("imast", [(ix, iy, 3.58), (ix, iy, 5.35)], 0.055, "M_BldMetal", res=6)
    tube("imast2", [(ix + 0.28, iy - 0.1, 3.58), (ix + 0.12, iy - 0.04, 5.0)], 0.03, "M_BldMetal", res=4)
    tube("imast_cross", [(ix - 0.35, iy, 4.55), (ix + 0.35, iy, 4.55)], 0.026, "M_BldMetal", res=4)
    tube("imast_cross2", [(ix, iy - 0.35, 4.95), (ix, iy + 0.35, 4.95)], 0.026, "M_BldMetal", res=4)
    # sensor spheres / beacon
    for dz, rr in ((0.15, 0.12), (0.55, 0.09)):
        cyl("imast_wx", (ix, iy, 5.35 + dz - 0.1), rr, rr * 1.6, "M_BldGlass", seg=14)
    tube("imast_tip", [(ix, iy, 5.35), (ix, iy, 5.95)], 0.022, "M_BldMetal")
    # satellite dish on side of tower facing front-right
    rot_dish = (math.radians(62), 0, math.radians(-35))
    cyl("dish_back", (ix - 0.25, iy + 0.55, 4.25), 0.18, 0.24, "M_BldDark", seg=14, rot=rot_dish)
    cyl("dish", (ix - 0.30, iy + 0.62, 4.34), 0.62, 0.17, "M_BldBody", r2=0.12, seg=24, rot=rot_dish)
    tube("dish_feed", [(ix - 0.30, iy + 0.62, 4.34), (ix - 0.62, iy + 1.05, 4.65)], 0.028, "M_BldDark", res=4)
    box("dish_feed_head", (ix - 0.62, iy + 1.05, 4.65), (0.12, 0.12, 0.15), "M_BldStripe", bevel=0.025)

    # --- front-right glazed stair tower volume at wing east end: x[3.30,4.28], y[-0.95,0.55], height to 3.65
    stx0, stx1 = 3.28, 4.30; sty0, sty1 = -1.05, 0.45
    scx = (stx0 + stx1) / 2; scy = (sty0 + sty1) / 2
    st_top = 3.62
    box("stair_glass", (scx, scy, (wbase + st_top) / 2), (stx1 - stx0, sty1 - sty0, st_top - wbase), "M_BldGlass", bevel=0.035)
    for xx in (stx0 + 0.04, scx, stx1 - 0.04):
        for yy in (sty0 + 0.03, scy, sty1 - 0.03):
            box("stair_post", (xx, yy, (wbase + st_top) / 2), (0.09, 0.09, st_top - wbase), "M_BldMetal", bevel=0.018)
    for zz in (wbase + 0.06, 1.55, 2.45, st_top - 0.04):
        box("stair_beam_f", (scx, sty1 + 0.01, zz), (stx1 - stx0 + 0.06, 0.09, 0.09), "M_BldMetal", bevel=0.015)
        box("stair_beam_b", (scx, sty0 - 0.01, zz), (stx1 - stx0 + 0.06, 0.09, 0.09), "M_BldMetal", bevel=0.015)
        box("stair_beam_r", (stx1 + 0.01, scy, zz), (0.09, sty1 - sty0 + 0.06, 0.09), "M_BldMetal", bevel=0.015)
        box("stair_beam_l", (stx0 - 0.01, scy, zz), (0.09, sty1 - sty0 + 0.06, 0.09), "M_BldMetal", bevel=0.015)
    # stair interior flights (visible through opaque glass no, but hint from exterior): cap roof slab sloping
    box("stair_roof", (scx - 0.02, scy, st_top + 0.10), (stx1 - stx0 + 0.34, sty1 - sty0 + 0.30, 0.16), "M_BldRoof", bevel=0.04, rot=(0, math.radians(-4), 0))
    box("stair_fascia", (scx, sty1 + 0.16, st_top + 0.02), (stx1 - stx0 + 0.32, 0.06, 0.12), "M_BldStripe", bevel=0.015)
    # side stair on east wall: steps from terrace to roof? Add simple external metal stair on east side y [-2.1,-1.0]
    for i in range(8):
        box("ext_stair", (4.42, -2.05 + i * 0.14, 0.52 + i * 0.16), (0.36, 0.16, 0.05), "M_BldMetal", bevel=0.01)
    for dy in (-2.08, -1.0):
        tube("ext_stair_rail", [(4.58, dy, 0.70), (4.58, dy, 2.18)], 0.026, "M_BldMetal", res=4)
    # understated benches/bollards in front of entrance
    for xx in (-0.1, 2.0):
        box("bench", (xx, 2.70, 0.33), (0.9, 0.34, 0.12), "M_BldWood", bevel=0.03)
        for dx in (-0.32, 0.32):
            box("bench_leg", (xx + dx, 2.70, 0.20), (0.10, 0.28, 0.26), "M_BldDark", bevel=0.02)
    # concrete bollards along front edge
    for xx in (-2.1, -0.95, 1.95, 3.4):
        cyl("bollard", (xx, 2.95, 0.46), 0.11, 0.78, "M_BldConcrete", seg=14)
    return finish("ResearchCenter_R3")


def parse_args():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else []
    only = None; do_render = False
    if "--only" in argv:
        only = argv[argv.index("--only") + 1]
    if "--render" in argv:
        do_render = True
    return only, do_render


def main():
    global DO_RENDER
    only, do_render = parse_args()
    DO_RENDER = do_render
    infos = []
    builders = [("V14", build_armor), ("V15A", build_artillery), ("V15B", build_research)]
    for key, fn in builders:
        if only and only != key:
            continue
        info = fn()
        info["key"] = key
        infos.append(info)
        # save separate preview using current scene (render_preview is called inside finish before export? see below)
    manifest = {"task": "GR-P0-04 R2 rework models (R3 internal)", "generated": datetime.datetime.now().isoformat(timespec="seconds"),
                "models": infos}
    with open(os.path.join(MODEL_DIR, "r2rework_models_manifest.json"), "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=2, ensure_ascii=False)
    print("R2_ALL_DONE", json.dumps(manifest))


if __name__ == "__main__":
    main()