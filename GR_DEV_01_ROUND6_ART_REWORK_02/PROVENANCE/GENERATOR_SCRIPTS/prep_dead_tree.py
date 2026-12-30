"""Create a standing dead/bare tree FBX from the CC0 Poly Haven tree_small_02 scan:
copy tree_acacia.fbx geometry, delete all faces assigned to the leaves material, keep branches + trunk,
export dead_tree_standing.fbx. No new geometry is invented: it is the real scanned trunk/branch structure."""
import bpy, os, sys
ROOT = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets\unity_export\models"
SRC = os.path.join(ROOT, sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else os.path.join(ROOT, "tree_acacia.fbx")
DST = os.path.join(ROOT, sys.argv[sys.argv.index("--") + 2]) if "--" in sys.argv else os.path.join(ROOT, "dead_tree_standing.fbx")
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=SRC)
meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
print("imported", [(o.name, len(o.data.polygons), [m.name for m in o.data.materials]) for o in meshes], flush=True)
for o in meshes:
    bpy.context.view_layer.objects.active = o
    o.select_set(True)
    leaf_idx = [i for i, m in enumerate(o.data.materials) if m and ('leaves' in m.name.lower())]
    print("leaf slots", leaf_idx, flush=True)
    if leaf_idx:
        bpy.ops.object.mode_set(mode='EDIT')
        bpy.ops.mesh.select_all(action='DESELECT')
        bpy.ops.object.mode_set(mode='OBJECT')
        for p in o.data.polygons:
            p.select = p.material_index in leaf_idx
        bpy.ops.object.mode_set(mode='EDIT')
        bpy.ops.mesh.delete(type='FACE')
        bpy.ops.object.mode_set(mode='OBJECT')
        # remove unused slots
        bpy.ops.object.material_slot_remove_unused()
    tris = sum(len(p.vertices) - 2 for p in o.data.polygons)
    print("after delete", o.name, "polys", len(o.data.polygons), "tris", tris, "slots", [m.name for m in o.data.materials], flush=True)
    # recenter origin to base? keep as exported from tree_acacia (already normalized height, Z=0 base)
    o.select_set(False)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=DST, use_selection=True, apply_scale_options='FBX_SCALE_UNITS', axis_forward='-Z', axis_up='Y', object_types={'MESH'}, bake_space_transform=False, mesh_smooth_type='FACE', add_leaf_bones=False, path_mode='AUTO', embed_textures=False)
print("exported", DST, os.path.getsize(DST), flush=True)