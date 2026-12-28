# -*- coding: utf-8 -*-
"""GR-DEV-01 ROUND 3 — V14 ArmorFactory R5.2 rework (Blender 4.2 background).
Z-up, meters, main facade +Y. Builds LOD0/LOD1/LOD2 FBX + manifest.
R5.1 keeps the R5 footprint / functional interfaces and adds credible industrial structure:
left-gable layering, braced annex east wall, boiler-annex frame & pipework, eave/foundation
transitions, loading-bay equipment and a rebalanced roof equipment silhouette.
"""
import bpy, bmesh, os, sys, json, math, argparse, datetime, hashlib
import numpy as np
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
OUT_DIR = os.path.join(ROOT, "out", "R5_2", "Models")
TILE = 2.0

# material names (exact Unity remap contract)
BODY = "M_BldBody"; ROOF = "M_BldRoof"; STRIPE = "M_BldStripe"; CONC = "M_BldConcrete"; GALV = "M_BldGalv"
METAL = "M_BldMetal"; DARK = "M_BldDark"; WOOD = "M_BldWood"; GLASS = "M_BldGlass"; CANVAS = "M_BldCanvas"
MATS = [BODY, ROOF, STRIPE, CONC, METAL, DARK, WOOD, GLASS, CANVAS, GALV]
BASE_COLORS = {
    BODY: (0.16, 0.25, 0.36, 1), ROOF: (0.12, 0.17, 0.24, 1), STRIPE: (0.10, 0.28, 0.52, 1),
    CONC: (0.46, 0.45, 0.41, 1), METAL: (0.40, 0.42, 0.42, 1), DARK: (0.045, 0.05, 0.055, 1),
    WOOD: (0.42, 0.31, 0.18, 1), GLASS: (0.03, 0.07, 0.10, 1), CANVAS: (0.28, 0.30, 0.18, 1), GALV: (0.58, 0.60, 0.61, 1),
}

# ------------------------------------------------------------------ layout constants
HALL_X0, HALL_X1 = -3.55, 1.95
HALL_Y0, HALL_Y1 = -1.80, 1.90
HALL_YC = 0.05
EAVE, RIDGE = 3.15, 4.12
ROOF_X0, ROOF_X1 = -3.72, 2.12
ROOF_YF, ROOF_YB = 2.02, -1.92
ANNEX_X0, ANNEX_X1 = 1.95, 3.78
ANNEX_Y0, ANNEX_Y1 = -2.20, 1.35
ANNEX_TOP = 3.00
PAD_X0, PAD_X1 = -3.90, 3.90
PAD_Y0, PAD_Y1 = -2.46, 2.56
FLOOR_Z = 0.16


def unit(v):
    v = np.asarray(v, dtype=np.float64)
    n = np.linalg.norm(v)
    return v / n if n > 1e-9 else v


def roof_z(y):
    if y >= HALL_YC:
        t = (y - HALL_YC) / (ROOF_YF - HALL_YC)
    else:
        t = (HALL_YC - y) / (HALL_YC - ROOF_YB)
    return RIDGE + (EAVE - RIDGE) * t


class B:
    def __init__(self, lod):
        self.lod = int(lod)
        self.detail = self.lod == 0
        self.mid = self.lod <= 1
        self.v = []
        self.f = []
        self.fm = []
        self.fs = []

    def add(self, verts, faces, mat, smooth=False):
        off = len(self.v)
        for p in verts:
            self.v.append((float(p[0]), float(p[1]), float(p[2])))
        mi = MATS.index(mat)
        for fc in faces:
            self.f.append(tuple(off + int(i) for i in fc))
            self.fm.append(mi)
            self.fs.append(smooth)

    def box(self, center, size, mat):
        c = np.asarray(center, float); s = np.asarray(size, float)
        x, y, z = s[0] / 2, s[1] / 2, s[2] / 2
        cx, cy, cz = c
        vs = [(cx - x, cy - y, cz - z), (cx + x, cy - y, cz - z), (cx + x, cy + y, cz - z), (cx - x, cy + y, cz - z),
              (cx - x, cy - y, cz + z), (cx + x, cy - y, cz + z), (cx + x, cy + y, cz + z), (cx - x, cy + y, cz + z)]
        fs = [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]
        self.add(vs, fs, mat)

    def obox(self, center, ex, ey, ez, sx, sy, sz, mat):
        c = np.asarray(center, float)
        ex = unit(ex) * (sx / 2); ey = unit(ey) * (sy / 2); ez = unit(ez) * (sz / 2)
        signs = [(-1, -1, -1), (1, -1, -1), (1, 1, -1), (-1, 1, -1), (-1, -1, 1), (1, -1, 1), (1, 1, 1), (-1, 1, 1)]
        vs = [c + ex * a + ey * b + ez * d for a, b, d in signs]
        fs = [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]
        self.add(vs, fs, mat)

    def slab(self, pts, thickness, mat):
        pts = [np.asarray(p, float) for p in pts]
        n = np.cross(pts[1] - pts[0], pts[2] - pts[0])
        if n[2] < 0:
            pts = pts[::-1]
            n = -n
        n = unit(n)
        top = pts
        bot = [p - n * thickness for p in pts]
        k = len(pts)
        vs = top + bot
        fs = [tuple(range(k)), tuple(range(2 * k - 1, k - 1, -1))]
        for i in range(k):
            j = (i + 1) % k
            fs.append((i, j, k + j, k + i))
        self.add(vs, fs, mat)

    def prism_x(self, yz_pts, x0, x1, mat):
        k = len(yz_pts)
        vs = [(x0, y, z) for y, z in yz_pts] + [(x1, y, z) for y, z in yz_pts]
        fs = [tuple(range(k)), tuple(range(2 * k - 1, k - 1, -1))]
        for i in range(k):
            j = (i + 1) % k
            fs.append((i, j, k + j, k + i))
        self.add(vs, fs, mat)

    def cyl(self, p0, p1, r1, r2, mat, segs=16):
        p0 = np.asarray(p0, float); p1 = np.asarray(p1, float)
        axis = p1 - p0; L = np.linalg.norm(axis)
        if L < 1e-6:
            return
        u = axis / L
        helper = np.array([0., 0., 1.]) if abs(u[2]) < 0.95 else np.array([1., 0., 0.])
        a = unit(np.cross(u, helper)); b = np.cross(u, a)
        ang = np.linspace(0, 2 * np.pi, segs, endpoint=False)
        ring0 = [p0 + a * math.cos(t) * r1 + b * math.sin(t) * r1 for t in ang]
        ring1 = [p1 + a * math.cos(t) * r2 + b * math.sin(t) * r2 for t in ang]
        vs = ring0 + ring1
        side = [(i, (i + 1) % segs, segs + (i + 1) % segs, segs + i) for i in range(segs)]
        self.add(vs, side, mat, smooth=True)
        caps = [tuple(range(segs - 1, -1, -1)), tuple(range(segs, 2 * segs))]
        self.add(vs, caps, mat, smooth=False)

    def beam(self, p0, p1, width, height, mat):
        p0 = np.asarray(p0, float); p1 = np.asarray(p1, float)
        d = p1 - p0; L = np.linalg.norm(d)
        if L < 1e-6:
            return
        ex = d / L
        up = np.array([0., 0., 1.]) if abs(ex[2]) < 0.92 else np.array([1., 0., 0.])
        ey = unit(np.cross(up, ex))
        ez = np.cross(ex, ey)
        self.obox((p0 + p1) / 2, ex, ey, ez, L, width, height, mat)

    def build_object(self, name):
        me = bpy.data.meshes.new(name + "_mesh")
        me.from_pydata(self.v, [], self.f)
        me.update()
        for m in MATS:
            mat = bpy.data.materials.get(m) or bpy.data.materials.new(m)
            mat.use_nodes = True
            bsdf = next((n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None)
            if bsdf:
                bsdf.inputs['Base Color'].default_value = BASE_COLORS[m]
                bsdf.inputs['Metallic'].default_value = 0.0 if m in (CONC, WOOD, GLASS, CANVAS) else 0.82
                bsdf.inputs['Roughness'].default_value = 0.65
            me.materials.append(mat)
        for p, mi, sm in zip(me.polygons, self.fm, self.fs):
            p.material_index = mi
            p.use_smooth = sm
        ob = bpy.data.objects.new(name, me)
        bpy.context.scene.collection.objects.link(ob)
        # fix normals & create UV box projection in world-scale 2m tile
        bm = bmesh.new(); bm.from_mesh(me)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        uv = bm.loops.layers.uv.verify()
        for f in bm.faces:
            n = f.normal
            ax = max(range(3), key=lambda i: abs(n[i]))
            for loop in f.loops:
                co = loop.vert.co
                if ax == 0:
                    u, v = co.y / TILE, co.z / TILE
                elif ax == 1:
                    u, v = co.x / TILE, co.z / TILE
                else:
                    u, v = co.x / TILE, co.y / TILE
                loop[uv].uv = (u, v)
        bm.to_mesh(me); bm.free()
        me.update()
        return ob


# ================================================================== components
def add_base(b):
    # cast concrete pad + front apron / rear concrete skirt
    b.box(((PAD_X0 + PAD_X1) / 2, (PAD_Y0 + PAD_Y1) / 2, 0.08), (PAD_X1 - PAD_X0, PAD_Y1 - PAD_Y0, 0.16), CONC)
    # subtle perimeter curb blocks (not on loading dock side)
    if b.mid:
        b.box((3.86, -0.35, 0.13), (0.10, 4.1, 0.10), CONC)
        b.box((-3.86, -0.35, 0.13), (0.10, 4.1, 0.10), CONC)
    if b.detail:
        # expansion joints raised strips across pad front edge
        for x in (-2.9, -1.4, 0.2, 1.9):
            b.box((x, 2.36, 0.163), (0.035, 0.32, 0.006), DARK)


def add_main_hall_walls(b):
    t = 0.10
    # --- front wall y center 1.90 ---
    fy = HALL_Y1 - t / 2
    # concrete plinth pieces
    b.box(((-3.55 - 2.98) / 2, fy, (0.16 + 0.95) / 2), (-2.98 + 3.55, 0.16, 0.79), CONC)
    b.box(((-0.42 + 1.95) / 2, fy, (0.16 + 0.95) / 2), (1.95 + 0.42, 0.16, 0.79), CONC)
    # door threshold plinth segment (personnel door x 0.55..1.42)
    b.box((0.065, fy, 0.27), (0.97, 0.16, 0.22), CONC)
    b.box(((1.42 + 1.95) / 2, fy, (0.16 + 0.95) / 2), (0.53, 0.16, 0.79), CONC)
    # upper cladding panels around big roller door
    b.box(((-3.55 - 2.98) / 2, fy, (0.95 + 3.15) / 2), (0.57, t, 2.20), BODY)
    b.box(((-2.98 - 0.42) / 2, fy, (2.72 + 3.15) / 2), (2.56, t, 0.43), BODY)   # header above roller door
    # right of roller door with personnel door opening x 0.55..1.42 z 0.34..2.26
    b.box((0.065, fy, (0.95 + 3.15) / 2), (0.97, t, 2.20), BODY)
    b.box(((1.42 + 1.95) / 2, fy, (0.95 + 3.15) / 2), (0.53, t, 2.20), BODY)
    b.box(((0.55 + 1.42) / 2, fy, (2.26 + 3.15) / 2), (0.87, t, 0.89), BODY)
    # --- back wall ---
    by = HALL_Y0 + t / 2
    b.box(((HALL_X0 + HALL_X1) / 2, by, (0.16 + 0.95) / 2), (HALL_X1 - HALL_X0, 0.16, 0.79), CONC)
    b.box(((HALL_X0 + HALL_X1) / 2, by, (0.95 + 3.15) / 2), (HALL_X1 - HALL_X0, t, 2.20), BODY)
    # --- left gable wall x center -3.60 ---
    lx = HALL_X0 - t / 2
    b.box((lx, (HALL_Y0 + HALL_Y1) / 2, (0.16 + 0.95) / 2), (0.16, HALL_Y1 - HALL_Y0, 0.79), CONC)
    b.box((lx, (HALL_Y0 + HALL_Y1) / 2, (0.95 + 3.15) / 2), (t, HALL_Y1 - HALL_Y0, 2.20), BODY)
    b.prism_x([(HALL_Y0, 3.15), (HALL_Y1, 3.15), (HALL_YC, RIDGE)], lx - t / 2, lx + t / 2, BODY)
    # --- right gable wall x center 2.00 ---
    rx = HALL_X1 + t / 2
    b.box((rx, (HALL_Y0 + HALL_Y1) / 2, (0.16 + 0.95) / 2), (0.16, HALL_Y1 - HALL_Y0, 0.79), CONC)
    b.box((rx, (HALL_Y0 + HALL_Y1) / 2, (0.95 + 3.15) / 2), (t, HALL_Y1 - HALL_Y0, 2.20), BODY)
    b.prism_x([(HALL_Y0, 3.15), (HALL_Y1, 3.15), (HALL_YC, RIDGE)], rx - t / 2, rx + t / 2, BODY)
    # --- corner steel pilasters on front facade ---
    if b.mid:
        for x in (-3.53, 1.93):
            b.box((x, HALL_Y1 + 0.04, 1.65), (0.18, 0.12, 2.95), METAL)
        # horizontal girts segmented around the roller shutter and personnel door
        for z in (1.18, 2.18):
            b.box((-3.29, HALL_Y1 + 0.025, z), (0.52, 0.05, 0.07), METAL)
            b.box((0.065, HALL_Y1 + 0.025, z), (0.84, 0.05, 0.07), METAL)
            b.box((1.705, HALL_Y1 + 0.025, z), (0.49, 0.05, 0.07), METAL)
    if b.detail:
        # vertical cladding battens
        for x in (-3.20, -3.05, -0.25, -0.08, 0.10, 0.28, 0.45, 1.58, 1.76):
            if -3.02 < x < -0.38:
                continue
            b.box((x, HALL_Y1 + 0.025, 2.02), (0.04, 0.04, 2.12), METAL)
        # front facade faction stripe band
    b.box(((-3.35 + 1.80) / 2, HALL_Y1 + 0.035, 3.035), (5.15, 0.05, 0.11), STRIPE)
    # left gable stripe band
    b.box((lx - 0.03, (HALL_Y0 + HALL_Y1) / 2, 2.86), (0.05, 3.62, 0.11), STRIPE)
    # corner trims / plinth cap strip
    if b.mid:
        b.box(((-3.55 + 1.95) / 2, HALL_Y1 + 0.035, 0.96), (5.5, 0.07, 0.06), CONC)
        b.box((lx - 0.025, (HALL_Y0 + HALL_Y1) / 2, 0.96), (0.07, 3.7, 0.06), CONC)


def add_main_roof(b):
    # roof slabs (top surface on ideal plane)
    b.slab([(ROOF_X0, HALL_YC, RIDGE), (ROOF_X1, HALL_YC, RIDGE), (ROOF_X1, ROOF_YF, EAVE), (ROOF_X0, ROOF_YF, EAVE)], 0.10, ROOF)
    b.slab([(ROOF_X0, HALL_YC, RIDGE), (ROOF_X0, ROOF_YB, EAVE), (ROOF_X1, ROOF_YB, EAVE), (ROOF_X1, HALL_YC, RIDGE)], 0.10, ROOF)
    # standing-seam ribs on both slopes
    if b.mid:
        xs = np.linspace(ROOF_X0 + 0.16, ROOF_X1 - 0.16, 19 if b.detail else 9)
        for x in xs:
            for ysign in (1, -1):
                ye = ROOF_YF if ysign > 0 else ROOF_YB
                p_r = np.array([x, HALL_YC, RIDGE + 0.018])
                p_e = np.array([x, ye, EAVE + 0.018])
                d = p_e - p_r; L = np.linalg.norm(d)
                ey = d / L
                ez = unit(np.cross(np.array([1., 0., 0.]), ey))
                if ez[2] < 0: ez = -ez
                b.obox((p_r + p_e) / 2 + ez * 0.014, (1, 0, 0), ey, ez, 0.032, L - 0.02, 0.038, METAL)
    # eaves fascia + gable bargeboards
    b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YF + 0.015, EAVE - 0.035), (ROOF_X1 - ROOF_X0, 0.055, 0.14), METAL)
    b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YB - 0.015, EAVE - 0.035), (ROOF_X1 - ROOF_X0, 0.055, 0.14), METAL)
    for x in (ROOF_X0 + 0.025, ROOF_X1 - 0.025):
        for ye in (ROOF_YF, ROOF_YB):
            b.beam((x, HALL_YC, RIDGE - 0.02), (x, ye, EAVE - 0.02), 0.07, 0.15, METAL)
    # ridge cap
    b.box(((ROOF_X0 + ROOF_X1) / 2, HALL_YC, RIDGE + 0.035), (ROOF_X1 - ROOF_X0 + 0.04, 0.30, 0.07), METAL)


def add_gable_frames_and_windows(b):
    # exposed gable triangle steel frames on both ends (partly visible above annex on right)
    for x in (HALL_X0 - 0.10, HALL_X1 + 0.10):
        if b.mid:
            b.beam((x, HALL_YC, 3.15), (x, HALL_YC, RIDGE - 0.05), 0.08, 0.08, METAL)
            b.beam((x, HALL_Y0 + 0.05, 3.18), (x, HALL_YC, RIDGE - 0.10), 0.08, 0.08, METAL)
            b.beam((x, HALL_Y1 - 0.05, 3.18), (x, HALL_YC, RIDGE - 0.10), 0.08, 0.08, METAL)
    # left gable window band: 5 panes y -1.25..1.25 z 2.05..2.68
    if b.mid:
        wx = HALL_X0 - 0.115
        y0w, y1w, z0w, z1w = -1.25, 1.25, 2.05, 2.68
        b.box((wx, (y0w + y1w) / 2, (z0w + z1w) / 2), (0.025, y1w - y0w, z1w - z0w), GLASS)
        # frame
        b.box((wx - 0.035, (y0w + y1w) / 2, z0w), (0.08, y1w - y0w + 0.10, 0.07), METAL)
        b.box((wx - 0.035, (y0w + y1w) / 2, z1w), (0.08, y1w - y0w + 0.10, 0.07), METAL)
        for y in np.linspace(y0w, y1w, 6):
            b.box((wx - 0.035, float(y), (z0w + z1w) / 2), (0.07, 0.055, z1w - z0w), METAL)
        if b.detail:
            # gable vent louver
            vy = -0.05
            b.box((HALL_X0 - 0.11, vy, 3.42), (0.03, 0.50, 0.30), DARK)
            for k in range(5):
                b.box((HALL_X0 - 0.135, vy, 3.31 + k * 0.055), (0.035, 0.52, 0.025), METAL)
    # rear personnel door and louver vents on back wall
    if b.mid:
        by = HALL_Y0 - 0.045
        b.box((0.80, by, 1.28), (0.82, 0.04, 1.90), DARK)
        b.box((0.80, by - 0.025, 1.08), (0.70, 0.035, 0.62), BODY)  # lower door leaf
        b.box((0.42, by - 0.03, 1.28), (0.07, 0.07, 2.02), METAL)
        b.box((1.18, by - 0.03, 1.28), (0.07, 0.07, 2.02), METAL)
        b.box((0.80, by - 0.03, 2.27), (0.83, 0.07, 0.07), METAL)
        b.box((0.80, by - 0.06, 1.25), (0.05, 0.05, 0.16), METAL)
        if b.detail:
            lx = -2.55
            b.box((lx, by - 0.015, 2.18), (1.25, 0.04, 0.78), DARK)
            for k in range(6):
                b.box((lx, by - 0.04, 1.86 + k * 0.115), (1.28, 0.04, 0.045), METAL)


def add_loading_bay(b):
    # recess back panel and roller shutter
    b.box((-1.70, 1.82, 1.54), (2.56, 0.04, 2.42), DARK)
    if b.detail:
        n_slats = 17
        for i in range(n_slats):
            z = 0.42 + i * 0.134
            b.box((-1.70, 1.865, z), (2.48, 0.035, 0.112), BODY)
            b.box((-1.70, 1.888, z - 0.053), (2.48, 0.025, 0.014), DARK)
    else:
        b.box((-1.70, 1.865, 1.54), (2.48, 0.035, 2.32), BODY)
    # door tracks / frames
    b.box((-2.99, 1.93, 1.52), (0.11, 0.16, 2.50), METAL)
    b.box((-0.41, 1.93, 1.52), (0.11, 0.16, 2.50), METAL)
    b.box((-1.70, 1.95, 2.80), (2.72, 0.22, 0.18), DARK)             # shutter housing
    b.box((-1.70, 1.975, 2.92), (2.85, 0.20, 0.12), STRIPE)          # team stripe header
    if b.detail:
        # roller shutter bottom rubber seal + small lift handles
        b.box((-1.70, 1.89, 0.38), (2.46, 0.045, 0.045), DARK)
        for x in (-2.25, -1.15):
            b.box((x, 1.905, 0.55), (0.26, 0.04, 0.045), METAL)
        # bolts on door tracks
        for x in (-2.99, -0.41):
            for z in (0.45, 1.15, 1.85, 2.55):
                b.cyl((x, 1.98, z), (x, 2.02, z), 0.028, 0.028, METAL, 8)
    # loading dock platform
    b.box((-1.67, 2.22, 0.24), (2.90, 0.62, 0.17), CONC)
    if b.detail:
        # dock edge steel angle + bollards
        b.box((-1.67, 2.53, 0.305), (2.90, 0.045, 0.03), METAL)
    for x in (-3.10, -0.23):
        if b.mid:
            b.cyl((x, 2.40, 0.24), (x, 2.40, 0.98), 0.070, 0.070, METAL, 12)
            b.cyl((x, 2.40, 0.84), (x, 2.40, 0.95), 0.078, 0.078, STRIPE, 12)
            b.cyl((x, 2.40, 0.98), (x, 2.40, 1.04), 0.082, 0.082, DARK, 12)
        else:
            b.box((x, 2.40, 0.62), (0.12, 0.12, 0.74), METAL)
    # canopy
    if b.mid:
        b.slab([(-3.18, 2.04, 3.04), (-0.22, 2.04, 3.04), (-0.22, 2.54, 2.90), (-3.18, 2.54, 2.90)], 0.07, ROOF)
        # canopy frame beams and tie rods
        b.beam((-3.10, 1.96, 2.98), (-3.10, 2.51, 2.85), 0.07, 0.09, METAL)
        b.beam((-0.32, 1.96, 2.98), (-0.32, 2.51, 2.85), 0.07, 0.09, METAL)
        b.beam((-3.18, 2.51, 2.86), (-0.22, 2.51, 2.86), 0.06, 0.10, METAL)
        if b.detail:
            # under-canopy diagonal brackets (stay below canopy, never pierce roof)
            for x in (-2.85, -1.70, -0.55):
                b.beam((x, HALL_Y1 + 0.02, 2.70), (x, HALL_Y1 + 0.53, 2.88), 0.05, 0.05, METAL)
            # underside canopy lights
            for x in (-2.45, -0.95):
                b.box((x, 2.28, 2.945), (0.18, 0.18, 0.035), DARK)
                b.box((x, 2.28, 2.925), (0.14, 0.14, 0.015), GLASS)
            # loading platform crates & pallet
            add_crates(b, -0.82, 2.18, 0.325)
    # personnel entrance front right
    px = (0.55 + 1.42) / 2; pz = (0.34 + 2.26) / 2
    b.box((px, 1.83, pz), (0.87, 0.035, 1.92), DARK)
    b.box((px, 1.875, pz), (0.79, 0.04, 1.84), BODY)
    b.box((px, 1.91, 1.78), (0.42, 0.025, 0.48), GLASS)
    b.box((0.41, 1.96, pz), (0.095, 0.16, 2.06), METAL)
    b.box((1.56, 1.96, pz), (0.095, 0.16, 2.06), METAL)
    b.box((px, 1.96, 2.31), (1.24, 0.16, 0.10), METAL)
    if b.detail:
        b.box((0.92, 1.93, 1.22), (0.045, 0.05, 0.22), METAL)  # handle
        b.box((px, 2.14, 2.48), (1.18, 0.36, 0.05), ROOF)      # small door hood
        b.beam((0.43, 1.96, 2.44), (0.43, 2.31, 2.40), 0.05, 0.06, METAL)
        b.beam((1.54, 1.96, 2.44), (1.54, 2.31, 2.40), 0.05, 0.06, METAL)
    b.box((px, 2.12, 0.25), (1.05, 0.32, 0.20), CONC)          # step


def add_crates(b, cx, cy, base_z):
    # pallet + two weathered wooden crates + tarp
    b.box((cx, cy, base_z + 0.05), (0.58, 0.48, 0.10), WOOD)
    for xo in (-0.25, 0.0, 0.25):
        b.box((cx + xo, cy, base_z + 0.12), (0.07, 0.44, 0.035), DARK)
    z1 = base_z + 0.15
    b.box((cx, cy, z1 + 0.20), (0.52, 0.44, 0.40), WOOD)
    if b.detail:
        for xo in (-0.205, 0.205):
            b.box((cx + xo, cy, z1 + 0.20), (0.035, 0.455, 0.405), DARK)
        for zo in (0.04, 0.36):
            b.box((cx, cy, z1 + zo), (0.535, 0.455, 0.032), METAL)
    z2 = z1 + 0.40
    if b.mid:
        b.box((cx + 0.04, cy - 0.01, z2 + 0.17), (0.44, 0.38, 0.34), WOOD)
        if b.detail:
            b.box((cx + 0.04, cy - 0.01, z2 + 0.17), (0.455, 0.395, 0.025), DARK)
            b.box((cx + 0.04, cy - 0.01, z2 + 0.33), (0.45, 0.39, 0.05), CANVAS)


def add_roof_monitor_and_hvac(b):
    x0, x1, yc = -2.60, -0.35, HALL_YC
    w = 0.34; z0 = RIDGE + 0.02
    b.box(((x0 + x1) / 2, yc, z0 + 0.14), (x1 - x0, w * 2 - 0.08, 0.28), DARK)
    # glass side strips
    for side in (1, -1):
        gy = yc + side * (w - 0.01)
        b.box(((x0 + x1) / 2, gy, z0 + 0.16), (x1 - x0 - 0.16, 0.025, 0.17), GLASS)
        if b.mid:
            b.box(((x0 + x1) / 2, gy + side * 0.035, z0 + 0.065), (x1 - x0 + 0.04, 0.07, 0.05), METAL)
            b.box(((x0 + x1) / 2, gy + side * 0.035, z0 + 0.255), (x1 - x0 + 0.04, 0.07, 0.05), METAL)
            for x in np.linspace(x0 + 0.04, x1 - 0.04, 7):
                b.box((float(x), gy + side * 0.035, z0 + 0.16), (0.05, 0.065, 0.25), METAL)
    # monitor little gable roof
    b.slab([(x0 - 0.06, yc, z0 + 0.42), (x1 + 0.06, yc, z0 + 0.42), (x1 + 0.06, yc + w + 0.14, z0 + 0.27), (x0 - 0.06, yc + w + 0.14, z0 + 0.27)], 0.07, ROOF)
    b.slab([(x0 - 0.06, yc, z0 + 0.42), (x0 - 0.06, yc - w - 0.14, z0 + 0.27), (x1 + 0.06, yc - w - 0.14, z0 + 0.27), (x1 + 0.06, yc, z0 + 0.42)], 0.07, ROOF)
    if b.detail:
        for x in (x0 - 0.06, x1 + 0.06):
            b.prism_x([(yc - w - 0.14, z0 + 0.27), (yc + w + 0.14, z0 + 0.27), (yc, z0 + 0.42)], x - 0.015, x + 0.015, METAL)
            b.box((x, yc, z0 + 0.42), (0.08, 0.12, 0.07), METAL)
    # skylights on front slope (right of monitor)
    if b.mid:
        for sx in (0.42, 1.18):
            cy = 1.02
            z = roof_z(cy)
            ey = unit(np.array([0, ROOF_YF - HALL_YC, EAVE - RIDGE]))
            ez = unit(np.cross(np.array([1., 0., 0.]), ey)); ez = -ez if ez[2] < 0 else ez
            m = np.array([sx, cy, z + 0.055])
            b.obox(m, (1, 0, 0), ey, ez, 0.58, 0.84, 0.045, GLASS)
            if b.detail:
                for dx in (-0.30, 0.30):
                    b.obox(m + np.array([dx, 0, -0.005]), (1, 0, 0), ey, ez, 0.045, 0.90, 0.07, METAL)
                for dv in (-0.43, 0.43):
                    b.obox(m + ey * dv + np.array([0, 0, -0.005]), (1, 0, 0), ey, ez, 0.64, 0.045, 0.07, METAL)
                b.obox(m, (1, 0, 0), ey, ez, 0.05, 0.86, 0.065, METAL)
    # rooftop HVAC on front slope right side
    hx, hy = 1.33, 0.93
    hz = roof_z(hy) + 0.25
    b.box((hx, hy, hz), (0.72, 0.56, 0.36), METAL)
    if b.mid:
        b.box((hx, hy + 0.292, hz), (0.60, 0.03, 0.24), DARK)
        for k in range(4):
            b.box((hx, hy + 0.315, hz - 0.09 + k * 0.06), (0.58, 0.025, 0.028), METAL)
    if b.detail:
        b.cyl((hx, hy, hz + 0.18), (hx, hy, hz + 0.215), 0.21, 0.21, DARK, 16)
        b.cyl((hx, hy, hz + 0.215), (hx, hy, hz + 0.235), 0.16, 0.16, METAL, 16)
        for dx in (-0.22, 0.22):
            b.box((hx + dx, hy, hz + 0.18), (0.04, 0.52, 0.05), METAL)
    # turbine vents on roof
    if b.mid:
        for vx, vy in ((-2.85, 1.28), (-1.40, -1.22), (0.18, -1.22)):
            bz = roof_z(vy)
            b.cyl((vx, vy, bz), (vx, vy, bz + 0.34), 0.08, 0.08, METAL, 12)
            b.cyl((vx, vy, bz + 0.34), (vx, vy, bz + 0.43), 0.17, 0.06, METAL, 12)
            if b.detail:
                b.cyl((vx, vy, bz + 0.02), (vx, vy, bz + 0.09), 0.115, 0.115, DARK, 12)


def add_chimneys(b):
    # main tall stack at rear-left
    b.box((-3.15, -2.05, 0.32), (0.64, 0.64, 0.32), CONC)
    seg = 20 if b.detail else (14 if b.mid else 8)
    b.cyl((-3.15, -2.05, 0.48), (-3.15, -2.05, 4.94), 0.27, 0.165, METAL, seg)
    b.cyl((-3.15, -2.05, 4.94), (-3.15, -2.05, 5.00), 0.195, 0.195, DARK, seg)
    if b.mid:
        for z, rr in ((1.35, 0.246), (2.55, 0.213), (3.75, 0.185), (4.62, 0.176)):
            b.cyl((-3.15, -2.05, z - 0.045), (-3.15, -2.05, z + 0.045), rr + 0.025, rr + 0.025, DARK, seg)
    if b.detail:
        # maintenance rungs on stack rear-left side
        for k in range(9):
            z = 0.9 + k * 0.36
            b.box((-3.15, -2.355, z), (0.24, 0.03, 0.035), METAL)
        # small warning plate
        b.box((-3.15, -2.305, 1.05), (0.24, 0.025, 0.18), STRIPE)
    # secondary boiler stack
    b.cyl((-2.38, -2.12, 0.45), (-2.38, -2.12, 4.32), 0.185, 0.125, METAL, seg)
    b.cyl((-2.38, -2.12, 4.32), (-2.38, -2.12, 4.38), 0.155, 0.155, DARK, seg)
    if b.mid:
        for z, rr in ((1.8, 0.168), (3.05, 0.142), (4.05, 0.131)):
            b.cyl((-2.38, -2.12, z - 0.04), (-2.38, -2.12, z + 0.04), rr + 0.022, rr + 0.022, DARK, seg)


def add_boiler_annex(b):
    x0, x1, y0, y1 = -3.50, -1.00, -2.34, -1.80
    b.box(((x0 + x1) / 2, (y0 + y1) / 2, 0.47), (x1 - x0, y1 - y0, 0.62), CONC)
    b.box(((x0 + x1) / 2, (y0 + y1) / 2, 1.56), (x1 - x0, y1 - y0 - 0.02, 1.56), BODY)
    # lean-to roof
    b.slab([(x0 - 0.08, y1 - 0.05, 2.52), (x1 + 0.08, y1 - 0.05, 2.52), (x1 + 0.08, y0 - 0.05, 2.28), (x0 - 0.08, y0 - 0.05, 2.28)], 0.08, ROOF)
    if b.mid:
        # rear/left louver vents
        lx = x0 - 0.025
        b.box((lx, -2.07, 1.55), (0.04, 0.38, 0.62), DARK)
        for k in range(5):
            b.box((lx - 0.028, -2.07, 1.32 + k * 0.11), (0.04, 0.40, 0.04), METAL)
        # steel pipe exiting boiler to stack base
        b.cyl((-2.38, -2.12, 2.05), (-2.38, -2.12, 2.55), 0.085, 0.085, METAL, 12)
        if b.detail:
            # service door on left wall
            b.box((lx - 0.02, -2.06, 0.95), (0.035, 0.36, 0.58), DARK)
            b.box((lx - 0.045, -2.06, 1.10), (0.03, 0.22, 0.06), METAL)


def add_annex(b):
    # main volume: concrete base + body walls
    b.box(((ANNEX_X0 + ANNEX_X1) / 2, (ANNEX_Y0 + ANNEX_Y1) / 2, 0.52), (ANNEX_X1 - ANNEX_X0, ANNEX_Y1 - ANNEX_Y0, 0.72), CONC)
    b.box(((ANNEX_X0 + ANNEX_X1) / 2, (ANNEX_Y0 + ANNEX_Y1) / 2, (0.88 + ANNEX_TOP) / 2), (ANNEX_X1 - ANNEX_X0 - 0.02, ANNEX_Y1 - ANNEX_Y0 - 0.02, ANNEX_TOP - 0.88), BODY)
    # roof slab with overhang
    b.box(((ANNEX_X0 + ANNEX_X1) / 2, (ANNEX_Y0 + ANNEX_Y1) / 2, ANNEX_TOP + 0.07), (ANNEX_X1 - ANNEX_X0 + 0.16, ANNEX_Y1 - ANNEX_Y0 + 0.16, 0.14), ROOF)
    # concrete parapet + metal coping
    if b.mid:
        ph = 0.16; px0, px1, py0, py1 = ANNEX_X0 + 0.02, ANNEX_X1 - 0.02, ANNEX_Y0 + 0.02, ANNEX_Y1 - 0.02
        zc = ANNEX_TOP + 0.14 + ph / 2
        b.box((px0, (py0 + py1) / 2, zc), (0.10, py1 - py0, ph), CONC)
        b.box((px1, (py0 + py1) / 2, zc), (0.10, py1 - py0, ph), CONC)
        b.box(((px0 + px1) / 2, py1, zc), (px1 - px0, 0.10, ph), CONC)
        b.box(((px0 + px1) / 2, py0, zc), (px1 - px0, 0.10, ph), CONC)
        b.box(((px0 + px1) / 2, py1 + 0.015, zc + ph / 2 + 0.015), (px1 - px0 + 0.04, 0.14, 0.035), METAL)
        b.box(((px0 + px1) / 2, py0 - 0.015, zc + ph / 2 + 0.015), (px1 - px0 + 0.04, 0.14, 0.035), METAL)
    # front facade stripe / trimming band above belt
    b.box(((ANNEX_X0 + ANNEX_X1) / 2, ANNEX_Y1 + 0.04, 0.92), (ANNEX_X1 - ANNEX_X0, 0.08, 0.09), METAL)
    b.box(((ANNEX_X0 + ANNEX_X1) / 2, ANNEX_Y1 + 0.04, 2.96), (ANNEX_X1 - ANNEX_X0, 0.08, 0.12), STRIPE)
    # corner trims
    if b.mid:
        for x in (ANNEX_X0 + 0.06, ANNEX_X1 - 0.06):
            b.box((x, ANNEX_Y1 + 0.035, 1.92), (0.12, 0.07, 2.12), METAL)
    # annex door x 2.15..2.95 z 0.30..2.26
    dx = (2.15 + 2.95) / 2; dz = (0.30 + 2.26) / 2
    b.box((dx, ANNEX_Y1 + 0.04, dz), (0.80, 0.04, 1.96), DARK)
    b.box((dx, ANNEX_Y1 + 0.065, dz), (0.72, 0.035, 1.88), BODY)
    b.box((dx, ANNEX_Y1 + 0.09, 1.72), (0.36, 0.025, 0.56), GLASS)
    b.box((2.11, ANNEX_Y1 + 0.085, dz), (0.09, 0.15, 2.06), METAL)
    b.box((2.99, ANNEX_Y1 + 0.085, dz), (0.09, 0.15, 2.06), METAL)
    b.box((dx, ANNEX_Y1 + 0.085, 2.30), (0.96, 0.15, 0.09), METAL)
    if b.detail:
        b.box((2.72, ANNEX_Y1 + 0.105, 1.20), (0.04, 0.05, 0.20), METAL)
        # door side lamp
        b.box((2.03, ANNEX_Y1 + 0.065, 2.38), (0.12, 0.09, 0.10), DARK)
        b.box((2.03, ANNEX_Y1 + 0.12, 2.38), (0.09, 0.025, 0.07), GLASS)
    b.box((dx, ANNEX_Y1 + 0.17, 0.25), (0.94, 0.28, 0.18), CONC)
    # front window x 3.05..3.63 z 1.22..2.54 (two panes)
    wx0, wx1, wz0, wz1 = 3.05, 3.63, 1.22, 2.54
    b.box(((wx0 + wx1) / 2, ANNEX_Y1 + 0.04, (wz0 + wz1) / 2), (wx1 - wx0, 0.03, wz1 - wz0), GLASS)
    if b.mid:
        b.box(((wx0 + wx1) / 2, ANNEX_Y1 + 0.075, wz0), (wx1 - wx0 + 0.10, 0.09, 0.07), METAL)
        b.box(((wx0 + wx1) / 2, ANNEX_Y1 + 0.075, wz1), (wx1 - wx0 + 0.10, 0.09, 0.07), METAL)
        b.box(((wx0 + wx1) / 2, ANNEX_Y1 + 0.075, (wz0 + wz1) / 2), (wx1 - wx0 + 0.10, 0.08, 0.06), METAL)
        for x in (wx0, wx1):
            b.box((x, ANNEX_Y1 + 0.075, (wz0 + wz1) / 2), (0.07, 0.09, wz1 - wz0), METAL)
        b.box(((wx0 + wx1) / 2, ANNEX_Y1 + 0.11, wz0 - 0.06), (wx1 - wx0 + 0.18, 0.16, 0.045), METAL)
    # right wall window band x=ANNEX_X1, y -1.15..0.55 z 1.30..2.40
    sx = ANNEX_X1 + 0.035
    b.box((sx, -0.30, 1.85), (0.025, 1.70, 1.10), GLASS)
    if b.mid:
        b.box((sx + 0.03, -0.30, 1.30), (0.07, 1.80, 0.07), METAL)
        b.box((sx + 0.03, -0.30, 2.40), (0.07, 1.80, 0.07), METAL)
        for y in (-1.15, -0.575, 0.0, 0.55):
            b.box((sx + 0.03, y, 1.85), (0.07, 0.055, 1.10), METAL)
    # downpipe at front-right
    b.cyl((3.70, ANNEX_Y1 + 0.085, 0.28), (3.70, ANNEX_Y1 + 0.085, 3.22), 0.045, 0.045, METAL, 10)
    if b.detail:
        for z in (0.65, 1.55, 2.45, 3.10):
            b.box((3.70, ANNEX_Y1 + 0.065, z), (0.12, 0.08, 0.05), DARK)
    # rear annex door + louver
    if b.mid:
        b.box((2.75, ANNEX_Y0 - 0.03, 1.30), (0.82, 0.04, 1.92), BODY)
        b.box((2.75, ANNEX_Y0 - 0.055, 1.30), (0.68, 0.03, 0.80), DARK) if b.detail else None
        b.box((2.32, ANNEX_Y0 - 0.05, 1.30), (0.07, 0.09, 2.02), METAL)
        b.box((3.18, ANNEX_Y0 - 0.05, 1.30), (0.07, 0.09, 2.02), METAL)
        b.box((2.75, ANNEX_Y0 - 0.05, 2.30), (0.93, 0.09, 0.08), METAL)
    # roof HVAC
    hx, hy, hz = 2.85, -0.95, ANNEX_TOP + 0.14 + 0.24
    b.box((hx, hy, hz), (0.80, 0.62, 0.42), METAL)
    if b.mid:
        b.box((hx, hy + 0.32, hz), (0.68, 0.03, 0.28), DARK)
        for k in range(4):
            b.box((hx, hy + 0.345, hz - 0.10 + k * 0.066), (0.64, 0.025, 0.03), METAL)
    if b.detail:
        b.cyl((hx, hy, hz + 0.21), (hx, hy, hz + 0.25), 0.23, 0.23, DARK, 16)
        b.cyl((hx, hy, hz + 0.25), (hx, hy, hz + 0.27), 0.17, 0.17, METAL, 16)
        for dx in (-0.36, 0.36):
            b.box((hx + dx, hy, hz - 0.23), (0.06, 0.66, 0.06), DARK)
    # roof vent pipes + antenna mast
    if b.mid:
        b.cyl((3.42, -1.65, ANNEX_TOP + 0.14), (3.42, -1.65, ANNEX_TOP + 0.80), 0.06, 0.06, METAL, 10)
        b.cyl((3.42, -1.65, ANNEX_TOP + 0.80), (3.42, -1.65, ANNEX_TOP + 0.86), 0.11, 0.05, METAL, 10)
    ax, ay = 3.55, -1.98
    b.cyl((ax, ay, ANNEX_TOP + 0.14), (ax, ay, 5.02), 0.026, 0.016, METAL, 8)
    if b.mid:
        b.box((ax, ay, 4.40), (0.62, 0.025, 0.025), METAL)
        b.box((ax, ay, 4.74), (0.42, 0.025, 0.025), METAL)
        b.beam((ax, ay, 3.95), (ax - 0.25, ay, ANNEX_TOP + 0.16), 0.022, 0.022, METAL)
        b.beam((ax, ay, 3.95), (ax + 0.25, ay, ANNEX_TOP + 0.16), 0.022, 0.022, METAL)
    if b.detail:
        b.box((ax, ay, 4.55), (0.18, 0.08, 0.26), DARK)
    # wall ladder front-right corner
    if b.detail:
        lx0, lx1 = 3.58, 3.78
        ly = ANNEX_Y1 + 0.16
        for x in (lx0, lx1):
            b.cyl((x, ly, 0.35), (x, ly, 3.52), 0.022, 0.022, METAL, 8)
        for k in range(11):
            z = 0.48 + k * 0.285
            b.cyl((lx0, ly, z), (lx1, ly, z), 0.018, 0.018, METAL, 8)
        # landing hoop
        for z in (3.24, 3.48):
            b.cyl((lx0 - 0.02, ly, z), (lx1 + 0.02, ly, z), 0.022, 0.022, METAL, 8)
        b.beam((lx0, ly, 3.5), (lx0, ANNEX_Y1 + 0.03, 3.36), 0.035, 0.035, METAL)
        b.beam((lx1, ly, 3.5), (lx1, ANNEX_Y1 + 0.03, 3.36), 0.035, 0.035, METAL)
    # roof access hatch
    if b.detail:
        b.box((2.12, 0.55, ANNEX_TOP + 0.19), (0.42, 0.42, 0.10), METAL)
        b.box((2.12, 0.55, ANNEX_TOP + 0.25), (0.36, 0.36, 0.025), ROOF)


def add_equipment_yard(b):
    # low service apron along annex front (keeps door / window clear)
    b.box((2.91, 1.58, 0.18), (1.82, 0.46, 0.04), CONC)
    # two oil drums tucked to the right of the personnel door, below the window sill
    if b.mid:
        for cx in (3.18, 3.52):
            cy = 1.58
            b.cyl((cx, cy, 0.20), (cx, cy, 0.76), 0.16, 0.16, METAL, 16 if b.detail else 10)
            b.cyl((cx, cy, 0.56), (cx, cy, 0.66), 0.166, 0.166, STRIPE, 16 if b.detail else 10)
            if b.detail:
                b.cyl((cx, cy, 0.76), (cx, cy, 0.78), 0.168, 0.168, DARK, 16)
                b.cyl((cx, cy, 0.78), (cx, cy, 0.80), 0.04, 0.04, DARK, 8)
    # electrical transformer cabinet against the annex right wall (under side window)
    tx, ty = 3.922, 0.55
    b.box((3.90, ty, 0.22), (0.36, 0.44, 0.12), CONC)
    if b.mid:
        b.box((tx, ty, 0.74), (0.26, 0.34, 0.94), METAL)
        b.box((tx + 0.02, ty, 1.23), (0.32, 0.38, 0.05), DARK)
        for k in range(5):
            b.box((tx + 0.145, ty, 0.40 + k * 0.15), (0.04, 0.28, 0.06), DARK)
        if b.detail:
            b.box((tx + 0.14, ty, 0.88), (0.02, 0.20, 0.12), STRIPE)
            b.cyl((tx + 0.04, ty, 1.25), (tx + 0.04, ty, 1.52), 0.04, 0.04, METAL, 8)
            b.cyl((tx + 0.04, ty, 1.52), (ANNEX_X1 + 0.02, ty, 1.52), 0.04, 0.04, METAL, 8)
    # two vertical fuel day-tanks on the annex roof (clear of HVAC / hatch / mast)
    rtop = ANNEX_TOP + 0.14
    for cx in (2.22, 2.90):
        cy = -1.62
        if b.mid:
            b.box((cx, cy, rtop + 0.035), (0.54, 0.44, 0.07), DARK)
            b.cyl((cx, cy, rtop + 0.07), (cx, cy, rtop + 0.96), 0.255, 0.255, METAL, 20 if b.detail else 12)
            b.cyl((cx, cy, rtop + 0.96), (cx, cy, rtop + 1.04), 0.255, 0.11, METAL, 20 if b.detail else 12)
            for z in (rtop + 0.30, rtop + 0.62, rtop + 0.90):
                b.cyl((cx, cy, z - 0.026), (cx, cy, z + 0.026), 0.268, 0.268, DARK, 16 if b.detail else 10)
            if b.detail:
                b.cyl((cx, cy, rtop + 1.06), (cx, cy, rtop + 1.16), 0.045, 0.045, METAL, 8)
                # small access ladder rungs facing the front
                for k in range(4):
                    b.box((cx - 0.30, cy, rtop + 0.25 + k * 0.20), (0.04, 0.24, 0.028), DARK)
    if b.mid:
        # connecting fuel line between the two roof day-tanks
        b.cyl((2.475, -1.62, rtop + 1.12), (2.645, -1.62, rtop + 1.12), 0.032, 0.032, METAL, 8)
    # two bollards in front of annex door corners
    if b.detail:
        for x, y in ((2.02, 1.82), (3.05, 1.82)):
            if abs(x - 2.02) < 0.07 or True:
                b.cyl((x, y, 0.16), (x, y, 0.80), 0.055, 0.055, METAL, 10)
                b.cyl((x, y, 0.68), (x, y, 0.77), 0.06, 0.06, STRIPE, 10)
    if b.detail:
        # steel pipe rack along left gable wall, routed below the window band
        lx = -3.79
        for z in (1.52, 1.70):
            b.cyl((lx, -1.55, z), (lx, 1.60, z), 0.050, 0.050, METAL, 12)
            for y in (-1.35, 0.05, 1.40):
                b.box((HALL_X0 - 0.20, y, z), (0.22, 0.06, 0.06), DARK)
        # riser + elbows at front end of pipe rack
        b.cyl((lx, 1.60, 1.52), (lx, 1.60, 1.70), 0.050, 0.050, METAL, 12)
        b.cyl((lx, 1.60, 1.52), (lx, 1.60, 0.95), 0.050, 0.050, METAL, 12)
        b.cyl((lx, 1.60, 0.95), (HALL_X0 - 0.20, 1.60, 0.82), 0.050, 0.050, METAL, 12)
        # valve wheel on pipe run
        b.box((lx - 0.07, 0.05, 1.61), (0.12, 0.12, 0.035), STRIPE)
        # front-left drainage downpipe
        b.cyl((-3.48, HALL_Y1 + 0.08, 0.22), (-3.48, HALL_Y1 + 0.08, 3.08), 0.045, 0.045, METAL, 10)
        for z in (0.6, 1.65, 2.7):
            b.box((-3.48, HALL_Y1 + 0.06, z), (0.12, 0.08, 0.05), DARK)
    elif b.mid:
        lx = -3.79
        b.cyl((lx, -1.55, 1.61), (lx, 1.60, 1.61), 0.055, 0.055, METAL, 10)
        b.cyl((-3.48, HALL_Y1 + 0.08, 0.22), (-3.48, HALL_Y1 + 0.08, 3.08), 0.045, 0.045, METAL, 8)


def add_roof_anchor_smoke(b):
    # no geometry; anchor metadata only
    return


# ================================================================== R5.1 structural rework
def add_r52_structure(b):
    """R5.1: credible industrial structure layered onto the R5 massing.

    Everything here is attached to a load path or a real service route:
    - concrete footing / plinth blocks -> steel columns -> girts -> eave corbels -> gutter/downpipe
    - left gable: posts below window sill, full-height jamb columns, intake louver, cable riser
    - annex east wall: concrete dado, steel piers, service door, high louver, cable tray, conduits
    - boiler annex: rear steel frame, feed-water tank, manifold, flue duct, control cabinet
    - loading bay: dock leveler plate, hazard edge, bumpers, signal lamps, hose reel, handrails
    """
    # ---------------------------------------------------------- A. foundation / eaves
    if b.mid:
        # water-table / plinth cap on left gable & rear wall (transition concrete -> cladding)
        b.box((-3.60, HALL_YC, 0.985), (0.22, 3.72, 0.055), CONC)
        b.box(((-3.55 + 1.95) / 2, HALL_Y0 - 0.055, 0.985), (5.50, 0.16, 0.055), CONC)
        b.box((-3.60, HALL_YC, 1.02), (0.05, 3.72, 0.035), METAL)
        # concrete footing buttresses under gable columns
        for y in (-1.56, 1.56):
            b.box((-3.72, y, 0.40), (0.22, 0.30, 0.48), CONC)
        # gutters under both eaves (front and rear overhang)
        b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YF + 0.055, EAVE - 0.105), (ROOF_X1 - ROOF_X0 + 0.06, 0.12, 0.09), METAL)
        b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YB - 0.055, EAVE - 0.105), (ROOF_X1 - ROOF_X0 + 0.06, 0.12, 0.09), METAL)
        # eave corbels / rafter tails closing the wall-to-roof gap
        for x in np.linspace(-3.40, 1.80, 8):
            b.box((float(x), HALL_Y1 + 0.075, 3.02), (0.10, 0.24, 0.13), METAL)
            b.box((float(x), HALL_Y0 - 0.075, 3.02), (0.10, 0.24, 0.13), METAL)
        # rear downpipes (front-left / annex front-right already exist)
        for dx, dy, topz in ((1.86, -1.94, 3.03), (-0.84, -1.94, 3.03)):
            b.cyl((dx, dy, 0.26), (dx, dy, topz), 0.045, 0.045, METAL, 10)
            b.box((dx, dy + 0.025, topz - 0.02), (0.28, 0.10, 0.08), METAL)
    # ---------------------------------------------------------- B. left gable
    if b.mid:
        # full-height jamb columns and sill posts under the window band
        for y in (-1.56, -1.24, 1.24, 1.56):
            b.box((-3.725, y, 2.05), (0.12, 0.13, 2.16), METAL)
            b.box((-3.745, y, 0.55), (0.18, 0.24, 0.80), CONC)
        for y in (-0.60, 0.60):
            b.box((-3.725, y, 1.50), (0.10, 0.11, 1.04), METAL)
        # girts: belt rail, window sill beam, head rail, eave rail
        b.box((-3.705, HALL_YC, 1.14), (0.07, 3.14, 0.08), METAL)
        b.box((-3.705, HALL_YC, 2.02), (0.10, 3.14, 0.09), METAL)
        b.box((-3.705, HALL_YC, 2.74), (0.08, 3.16, 0.08), METAL)
        b.box((-3.705, HALL_YC, 3.045), (0.09, 3.22, 0.08), METAL)
        # lower cladding panel joints (between posts)
        for y in (-0.92, -0.28, 0.28, 0.92):
            b.box((-3.695, y, 1.56), (0.025, 0.030, 0.80), DARK)
        # lower-zone intake louver in the left bay
        b.box((-3.702, -1.12, 1.52), (0.045, 0.58, 0.58), DARK)
        for k in range(5):
            b.box((-3.73, -1.12, 1.30 + k * 0.105), (0.05, 0.62, 0.045), METAL)
        # vertical cable riser / service duct in the right bay, turning under the eave
        b.box((-3.735, 1.10, 2.00), (0.085, 0.22, 2.04), METAL)
        b.box((-3.735, 1.10, 1.02), (0.10, 0.30, 0.10), DARK)
        for z in (1.42, 2.02, 2.64):
            b.box((-3.72, 1.10, z), (0.10, 0.30, 0.05), DARK)
        b.box((-3.61, 1.10, 3.09), (0.30, 0.16, 0.08), METAL)
        # gable steel end-frame brackets at eave level
        for y in (-1.32, 1.32):
            b.beam((-3.70, y, 2.78), (-3.70, y, 3.12), 0.07, 0.10, METAL)
    # ---------------------------------------------------------- C. annex east wall (x = +3.78)
    if b.mid:
        ex = ANNEX_X1 + 0.055
        # concrete piers + steel piers: divide the 3.55 m east elevation into bays
        for y in (-2.02, -1.28, 0.68, 1.26):
            b.box((ex + 0.015, y, 0.52), (0.20, 0.25, 0.72), CONC)
            b.box((ex + 0.005, y, 1.98), (0.12, 0.13, 2.20), METAL)
        # concrete dado band (plinth -> cladding) + steel belt / top rails
        b.box((ANNEX_X1 + 0.035, (ANNEX_Y0 + ANNEX_Y1) / 2, 1.00), (0.055, 3.52, 0.16), CONC)
        b.box((ex, (ANNEX_Y0 + ANNEX_Y1) / 2, 1.22), (0.06, 3.50, 0.07), METAL)
        b.box((ex, (ANNEX_Y0 + ANNEX_Y1) / 2, 2.82), (0.07, 3.50, 0.08), METAL)
        # lower cladding panel joints
        for y in (-0.92, -0.28, 0.32):
            b.box((ANNEX_X1 + 0.045, y, 1.10), (0.03, 0.035, 0.16), DARK)
        # east service door (concrete step, dark frame, painted leaf, vision slit, handle)
        sy = -1.65
        b.box((ANNEX_X1 + 0.03, sy, 1.18), (0.045, 0.62, 1.84), DARK)
        b.box((ANNEX_X1 + 0.058, sy, 1.18), (0.035, 0.54, 1.76), BODY)
        b.box((ANNEX_X1 + 0.078, sy, 1.76), (0.02, 0.28, 0.32), GLASS)
        b.box((ANNEX_X1 + 0.082, sy + 0.21, 1.10), (0.035, 0.04, 0.18), METAL)
        b.box((ANNEX_X1 + 0.085, sy, 0.215), (0.22, 0.76, 0.12), CONC)
        # high extract louver above the door
        b.box((ANNEX_X1 + 0.03, sy, 2.44), (0.04, 0.54, 0.44), DARK)
        for k in range(3):
            b.box((ANNEX_X1 + 0.06, sy, 2.30 + k * 0.12), (0.05, 0.58, 0.045), METAL)
        # cable tray under the parapet with brackets; vertical drop above transformer cabinet
        b.box((ex + 0.01, -0.38, 2.70), (0.055, 3.18, 0.10), METAL)
        for y in (-1.92, -1.05, -0.18, 0.70, 1.18):
            b.box((ex - 0.01, y, 2.65), (0.10, 0.05, 0.16), DARK)
        for y in (0.42, 0.50):
            b.cyl((ANNEX_X1 + 0.065, y, 1.26), (ANNEX_X1 + 0.065, y, 2.66), 0.022, 0.022, METAL, 8)
        b.box((ANNEX_X1 + 0.07, 0.46, 2.64), (0.075, 0.24, 0.16), DARK)
        # rear-right corner downpipe
        b.cyl((ANNEX_X1 + 0.04, ANNEX_Y0 + 0.06, 0.26), (ANNEX_X1 + 0.04, ANNEX_Y0 + 0.06, 3.05), 0.042, 0.042, METAL, 10)
        b.box((ANNEX_X1 + 0.04, ANNEX_Y0 + 0.04, 3.07), (0.24, 0.12, 0.08), METAL)
    # ---------------------------------------------------------- D. boiler annex / rear service
    if b.mid:
        # rear steel frame around the boiler lean-to
        for x in (-3.42, -2.82, -2.22, -1.62, -1.06):
            b.box((x, -2.365, 1.24), (0.10, 0.10, 2.16), METAL)
        for z in (1.12, 2.14):
            b.box((-2.24, -2.365, z), (2.44, 0.075, 0.075), METAL)
        # concrete kerb under the boiler plant
        b.box((-2.25, -2.42, 0.23), (2.66, 0.15, 0.14), CONC)
        # feed-water tank at the right end of the boiler bay
        tx, ty = -1.34, -2.09
        b.cyl((tx, ty, 0.56), (tx, ty, 2.08), 0.20, 0.20, METAL, 16 if b.detail else 12)
        b.cyl((tx, ty, 2.08), (tx, ty, 2.14), 0.22, 0.20, DARK, 16 if b.detail else 12)
        b.cyl((tx, ty, 0.50), (tx, ty, 0.62), 0.23, 0.23, DARK, 16 if b.detail else 10)
        for z in (1.02, 1.84):
            b.cyl((tx, ty, z - 0.03), (tx, ty, z + 0.03), 0.212, 0.212, DARK, 12)
        # manifold pipes tank -> boiler/stack
        b.cyl((tx - 0.20, ty, 1.42), (-2.36, ty, 1.42), 0.052, 0.052, METAL, 10)
        b.cyl((tx - 0.20, ty, 1.64), (-2.36, ty, 1.64), 0.042, 0.042, METAL, 10)
        b.cyl((-2.36, ty, 1.42), (-2.36, ty, 1.86), 0.052, 0.052, METAL, 10)
        b.cyl((-2.36, ty, 1.64), (-2.36, ty, 1.86), 0.042, 0.042, METAL, 10)
        for x in (-1.86, -2.36):
            for z in (1.42, 1.64):
                b.box((x, ty, z), (0.08, 0.11, 0.13), STRIPE)
        # flue duct from main hall back wall to the stack base
        b.box((-2.86, -2.15, 2.36), (1.05, 0.17, 0.24), DARK)
        b.box((-3.15, -2.11, 2.24), (0.34, 0.34, 0.12), DARK)
        # relief pipe on boiler roof
        b.cyl((-1.12, -2.04, 2.36), (-1.12, -2.04, 2.82), 0.04, 0.04, METAL, 8)
        b.cyl((-1.12, -2.04, 2.82), (-1.12, -1.98, 2.90), 0.04, 0.04, METAL, 8)
        # electrical control cabinet on the back wall right of the boiler
        bx = -0.72
        b.box((bx, HALL_Y0 - 0.075, 1.55), (0.40, 0.13, 0.58), METAL)
        b.box((bx, HALL_Y0 - 0.15, 1.55), (0.32, 0.025, 0.46), DARK)
        b.box((bx, HALL_Y0 - 0.165, 1.68), (0.16, 0.02, 0.10), GLASS)
        b.cyl((bx, HALL_Y0 - 0.08, 1.84), (bx, HALL_Y0 - 0.08, 3.00), 0.028, 0.028, METAL, 8)
        b.box((bx, HALL_Y0 - 0.06, 3.00), (0.14, 0.14, 0.08), DARK)
    # ---------------------------------------------------------- E. front loading zone
    if b.mid:
        # dock leveler plate + hinge + hazard edge markers on dock platform
        b.box((-1.67, 2.25, 0.345), (2.08, 0.50, 0.035), METAL)
        b.box((-1.67, 1.985, 0.35), (2.12, 0.06, 0.05), DARK)
        for i in range(6):
            x = -2.87 + i * 0.44
            mat = STRIPE if i % 2 == 0 else DARK
            b.box((x, 2.535, 0.345), (0.44, 0.055, 0.028), mat)
        # rubber wall bumpers beside the shutter
        for x in (-3.12, -0.29):
            b.box((x, 2.00, 1.05), (0.14, 0.11, 0.88), DARK)
        # dock signal lamps flanking the shutter header
        for x in (-3.20, -0.20):
            b.box((x, HALL_Y1 + 0.085, 2.62), (0.19, 0.10, 0.30), DARK)
            b.box((x, HALL_Y1 + 0.145, 2.62), (0.11, 0.025, 0.15), GLASS)
        # fire hose reel on the left bay of the front wall
        b.cyl((-3.24, 1.95, 1.76), (-3.24, 2.10, 1.76), 0.205, 0.205, METAL, 16 if b.detail else 12)
        b.cyl((-3.24, 2.10, 1.76), (-3.24, 2.14, 1.76), 0.065, 0.065, DARK, 10)
        b.box((-3.24, 1.92, 1.76), (0.14, 0.04, 0.42), DARK)
        # front-wall control / junction box right of the personnel door with riser conduit
        b.box((1.70, HALL_Y1 + 0.075, 1.58), (0.24, 0.11, 0.36), METAL)
        b.box((1.70, HALL_Y1 + 0.14, 1.58), (0.17, 0.025, 0.26), DARK)
        b.cyl((1.70, HALL_Y1 + 0.06, 1.76), (1.70, HALL_Y1 + 0.06, 3.05), 0.028, 0.028, METAL, 8)
        # canopy front fascia + outlet
        b.box((-1.70, 2.55, 2.875), (3.02, 0.06, 0.11), METAL)
        b.cyl((-3.08, 2.50, 2.88), (-3.08, 2.50, 2.72), 0.04, 0.04, METAL, 8)
        # personnel door handrails on the step
        for x in (0.47, 1.46):
            b.cyl((x, 2.25, 0.35), (x, 2.25, 1.04), 0.026, 0.026, METAL, 8)
        b.cyl((0.47, 2.25, 1.04), (1.46, 2.25, 1.04), 0.026, 0.026, METAL, 8)
        b.beam((0.47, 2.25, 0.98), (0.47, 1.97, 0.98), 0.03, 0.03, METAL)
    # ---------------------------------------------------------- F. roof lifeline + drainage
    if b.mid:
        # safety lifeline posts along the ridge (small, purposeful)
        xs = (-2.30, -1.55, -0.80, -0.05, 0.70, 1.45)
        for x in xs:
            b.cyl((x, HALL_YC - 0.14, RIDGE + 0.04), (x, HALL_YC - 0.14, RIDGE + 0.22), 0.018, 0.018, METAL, 6)
        b.beam((xs[0], HALL_YC - 0.14, RIDGE + 0.20), (xs[-1], HALL_YC - 0.14, RIDGE + 0.20), 0.022, 0.022, METAL)
        # gutter outlets joining the downpipes
        b.box((-3.48, ROOF_YF + 0.04, EAVE - 0.105), (0.15, 0.24, 0.11), METAL)
        b.box((1.86, ROOF_YB - 0.04, EAVE - 0.105), (0.15, 0.24, 0.11), METAL)
        b.box((-0.84, ROOF_YB - 0.04, EAVE - 0.105), (0.15, 0.24, 0.11), METAL)
    # ---------------------------------------------------------- G. LOD0-only fine hardware
    if b.detail:
        # gutter hangers
        for x in np.linspace(-3.55, 2.00, 9):
            b.box((float(x), ROOF_YF + 0.055, EAVE - 0.062), (0.035, 0.135, 0.04), DARK)
            b.box((float(x), ROOF_YB - 0.055, EAVE - 0.062), (0.035, 0.135, 0.04), DARK)
        # pilaster base plates + anchor bolts (left gable & east annex)
        for y in (-1.56, -1.24, 1.24, 1.56):
            b.box((-3.735, y, 0.98), (0.17, 0.21, 0.045), DARK)
        for y in (-2.02, -1.28, 0.68, 1.26):
            b.box((ANNEX_X1 + 0.07, y, 0.90), (0.20, 0.21, 0.045), DARK)
        # downpipe clamps
        for dx, dy in ((1.86, -1.94), (-0.84, -1.94), (ANNEX_X1 + 0.04, ANNEX_Y0 + 0.06)):
            for z in (0.85, 1.75, 2.65):
                b.box((dx, dy, z), (0.14, 0.14, 0.05), DARK)
        # boiler tank sight-glass + feed line valve stems
        b.cyl((-1.535, -2.09, 1.15), (-1.535, -2.09, 1.72), 0.022, 0.022, GLASS, 8)
        # loading bay floor guide strips on apron
        for x in (-2.95, -0.40):
            b.box((x, 2.22, 0.166), (0.045, 0.62, 0.008), DARK)
        # dock control box beside roller door (left side) with cable to signal lamp
        b.box((-3.28, HALL_Y1 + 0.08, 1.35), (0.16, 0.09, 0.24), METAL)
        b.box((-3.28, HALL_Y1 + 0.135, 1.38), (0.08, 0.02, 0.07), GLASS)
        # stack ladder rails on main chimney
        for x in (-3.295, -3.005):
            b.cyl((x, -2.36, 0.62), (x, -2.36, 4.76), 0.020, 0.020, METAL, 8)


def add_r52_lod2(b):
    """R5.1 LOD2: massing kept; add only silhouette-critical structure."""
    # annex side piers + concrete dado (reads at far distance)
    for y in (-2.02, -1.28, 0.68, 1.26):
        b.box((ANNEX_X1 + 0.07, y, 1.95), (0.14, 0.15, 2.18), METAL)
    b.box((ANNEX_X1 + 0.05, (ANNEX_Y0 + ANNEX_Y1) / 2, 1.0), (0.07, 3.5, 0.16), CONC)
    # roof gutters
    b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YF + 0.055, EAVE - 0.105), (ROOF_X1 - ROOF_X0 + 0.06, 0.12, 0.09), METAL)
    b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YB - 0.055, EAVE - 0.105), (ROOF_X1 - ROOF_X0 + 0.06, 0.12, 0.09), METAL)
    # left gable jamb columns
    for y in (-1.56, -1.24, 1.24, 1.56):
        b.box((-3.72, y, 2.05), (0.12, 0.13, 2.16), METAL)
    # boiler feed tank (tall cylinder silhouette behind main hall)
    b.cyl((-1.34, -2.09, 0.56), (-1.34, -2.09, 2.12), 0.20, 0.20, METAL, 8)
    # dock leveler / bumper hints
    b.box((-1.67, 2.25, 0.345), (2.08, 0.50, 0.035), METAL)
    b.box((1.70, HALL_Y1 + 0.08, 1.58), (0.24, 0.11, 0.36), METAL)


# ================================================================== R5.2 refinements
def add_r52_refinements(b):
    """R5.2: galvanized roof trim/cowl vents, rear-wall cladding ribs, annex sun-shade fins,
    weighted ground skirting, pad drain grates and dock bollards. Additive only: footprint,
    collider envelope, functional anchors and the R5.1 structure are preserved."""
    if b.mid:
        # GALV roof trim: distinct galvanized material vs painted dark roof sheets
        b.box(((ROOF_X0 + ROOF_X1) / 2, HALL_YC, RIDGE + 0.03), (ROOF_X1 - ROOF_X0 + 0.08, 0.22, 0.055), GALV)
        b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YF - 0.025, EAVE + 0.012), (ROOF_X1 - ROOF_X0 + 0.06, 0.11, 0.036), GALV)
        b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YB + 0.025, EAVE + 0.012), (ROOF_X1 - ROOF_X0 + 0.06, 0.11, 0.036), GALV)
        # two galvanized roof cowl vents on clear bays
        for vx, vy in ((1.35, -1.15), (1.35, 1.22)):
            vz = roof_z(vy) - 0.02
            b.cyl((vx, vy, vz), (vx, vy, vz + 0.36), 0.12, 0.12, GALV, 12 if b.detail else 8)
            b.cyl((vx, vy, vz + 0.36), (vx, vy, vz + 0.46), 0.19, 0.11, GALV, 12 if b.detail else 8)
            b.box((vx, vy, vz + 0.47), (0.42, 0.42, 0.025), DARK)
        # rear wall right bay: vertical cladding ribs + girts
        ry = HALL_Y0 - 0.035
        for x in np.linspace(-0.34, 1.84, 10):
            b.box((float(x), ry, 2.02), (0.055, 0.045, 1.86), BODY)
        b.box((0.75, ry - 0.015, 1.07), (2.42, 0.075, 0.075), METAL)
        b.box((0.75, ry - 0.015, 2.97), (2.42, 0.075, 0.075), METAL)
        # annex east window: galvanized sun-shade fins with brackets
        sx = ANNEX_X1 + 0.045
        for k in range(4):
            b.box((sx + 0.10, -0.30, 1.38 + k * 0.31), (0.22, 1.80, 0.035), GALV)
        for y in (-1.10, -0.30, 0.50):
            b.box((sx + 0.05, y, 1.855), (0.055, 0.05, 1.16), GALV)
        # annex east lower/upper cladding seams outside the window band
        for y in np.linspace(-1.95, 1.25, 15):
            if -1.28 <= y <= 0.68:
                b.box((ANNEX_X1 + 0.048, float(y), 1.16), (0.035, 0.05, 0.14), BODY)
            b.box((ANNEX_X1 + 0.048, float(y), 2.59), (0.035, 0.05, 0.34), BODY)
        # weighted ground contact: concrete skirting, pad drain grates and dock bollards
        b.box((-3.60, HALL_YC, 0.28), (0.18, 3.74, 0.24), CONC)
        b.box(((HALL_X0 + HALL_X1) / 2, HALL_Y0 - 0.08, 0.27), (5.46, 0.16, 0.22), CONC)
        b.box((0.97, HALL_Y1 + 0.065, 0.255), (1.92, 0.13, 0.19), CONC)
        b.box((-3.29, HALL_Y1 + 0.065, 0.255), (0.46, 0.13, 0.19), CONC)
        for x in np.linspace(-3.30, 3.20, 9):
            b.box((float(x), 2.43, 0.166), (0.42, 0.075, 0.012), DARK)
            b.box((float(x), -2.37, 0.166), (0.42, 0.075, 0.012), DARK)
        for bx in (-3.42, 0.10):
            b.cyl((bx, 2.43, 0.16), (bx, 2.43, 0.96), 0.055, 0.055, GALV, 12 if b.detail else 8)
            b.cyl((bx, 2.43, 0.78), (bx, 2.43, 0.86), 0.062, 0.062, DARK, 12 if b.detail else 8)
            b.box((bx, 2.43, 0.172), (0.19, 0.19, 0.025), DARK)
    if b.detail:
        for x in np.linspace(-3.52, 2.20, 11):
            b.box((float(x), HALL_YC, RIDGE + 0.062), (0.075, 0.25, 0.022), DARK)
        for x in (-3.0, -1.6, 0.0, 1.4, 2.8):
            b.box((float(x), 0.0, 0.163), (0.08, 4.92, 0.008), DARK)


def add_r52_lod2_refinements(b):
    """R5.2 LOD2: silhouette-critical galvanized ridge/eave trim and ground skirting."""
    b.box(((ROOF_X0 + ROOF_X1) / 2, HALL_YC, RIDGE + 0.03), (ROOF_X1 - ROOF_X0 + 0.08, 0.22, 0.055), GALV)
    b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YF - 0.025, EAVE + 0.012), (ROOF_X1 - ROOF_X0 + 0.06, 0.11, 0.036), GALV)
    b.box(((ROOF_X0 + ROOF_X1) / 2, ROOF_YB + 0.025, EAVE + 0.012), (ROOF_X1 - ROOF_X0 + 0.06, 0.11, 0.036), GALV)
    b.box((-3.60, HALL_YC, 0.28), (0.18, 3.74, 0.24), CONC)


def build(lod, out_path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    b = B(lod)
    add_base(b)
    if b.lod == 2:
        # far LOD: simplified but structurally recognizable masses
        # main hall walls / roof
        fx = (HALL_X0 + HALL_X1) / 2; fy = (HALL_Y0 + HALL_Y1) / 2
        b.box((fx, fy, 0.16 + 1.495), (HALL_X1 - HALL_X0, HALL_Y1 - HALL_Y0, 2.99), BODY)
        b.box((fx, HALL_Y1 + 0.03, 2.90), (5.1, 0.05, 0.34), DARK)
        b.box((fx, HALL_Y1 + 0.06, 3.035), (5.15, 0.05, 0.11), STRIPE)
        b.prism_x([(ROOF_YB, EAVE), (ROOF_YF, EAVE), (HALL_YC, RIDGE)], ROOF_X0, ROOF_X1, ROOF)
        b.box(((ROOF_X0 + ROOF_X1) / 2 + 0.10, HALL_YC, RIDGE + 0.15), (2.3, 0.68, 0.30), DARK)
        b.slab([(-2.66, HALL_YC, RIDGE + 0.38), (-0.29, HALL_YC, RIDGE + 0.38), (-0.29, HALL_YC + 0.46, RIDGE + 0.24), (-2.66, HALL_YC + 0.46, RIDGE + 0.24)], 0.07, ROOF)
        b.slab([(-2.66, HALL_YC, RIDGE + 0.38), (-2.66, HALL_YC - 0.46, RIDGE + 0.24), (-0.29, HALL_YC - 0.46, RIDGE + 0.24), (-0.29, HALL_YC, RIDGE + 0.38)], 0.07, ROOF)
        # door
        b.box((-1.70, 1.92, 1.55), (2.56, 0.06, 2.34), DARK)
        b.box((-1.68, 2.22, 0.25), (2.9, 0.62, 0.17), CONC)
        b.slab([(-3.18, 2.04, 3.04), (-0.22, 2.04, 3.04), (-0.22, 2.54, 2.90), (-3.18, 2.54, 2.90)], 0.07, ROOF)
        # annex
        ax = (ANNEX_X0 + ANNEX_X1) / 2; ay = (ANNEX_Y0 + ANNEX_Y1) / 2
        b.box((ax, ay, 0.52), (ANNEX_X1 - ANNEX_X0, ANNEX_Y1 - ANNEX_Y0, 0.72), CONC)
        b.box((ax, ay, 1.94), (ANNEX_X1 - ANNEX_X0 - 0.02, ANNEX_Y1 - ANNEX_Y0 - 0.02, 2.12), BODY)
        b.box((ax, ay, 3.07), (ANNEX_X1 - ANNEX_X0 + 0.16, ANNEX_Y1 - ANNEX_Y0 + 0.16, 0.14), ROOF)
        b.box((2.55, ANNEX_Y1 + 0.045, 1.26), (0.80, 0.05, 1.96), DARK)
        b.box((3.34, ANNEX_Y1 + 0.045, 1.88), (0.58, 0.04, 1.32), GLASS)
        b.box((ANNEX_X1 + 0.04, -0.30, 1.85), (0.04, 1.70, 1.10), GLASS)
        b.box((2.85, -0.95, ANNEX_TOP + 0.38), (0.80, 0.62, 0.42), METAL)
        b.box((ax, ANNEX_Y1 + 0.05, 2.96), (ANNEX_X1 - ANNEX_X0, 0.08, 0.12), STRIPE)
        b.cyl((3.55, -1.98, ANNEX_TOP + 0.14), (3.55, -1.98, 5.02), 0.026, 0.016, METAL, 6)
        # service apron / cabinet / roof day-tanks
        b.box((2.91, 1.58, 0.18), (1.82, 0.46, 0.04), CONC)
        b.box((3.92, 0.55, 0.70), (0.26, 0.34, 0.90), METAL)
        for cx in (2.22, 2.90):
            b.cyl((cx, -1.62, ANNEX_TOP + 0.14), (cx, -1.62, ANNEX_TOP + 1.04), 0.255, 0.255, METAL, 8)
        # boiler annex and stacks
        b.box((-2.25, -2.07, 1.15), (2.5, 0.54, 1.98), BODY)
        b.slab([(-3.58, -1.85, 2.52), (-0.92, -1.85, 2.52), (-0.92, -2.39, 2.28), (-3.58, -2.39, 2.28)], 0.08, ROOF)
        b.cyl((-3.15, -2.05, 0.48), (-3.15, -2.05, 4.94), 0.27, 0.165, METAL, 8)
        b.cyl((-3.15, -2.05, 4.94), (-3.15, -2.05, 5.00), 0.195, 0.195, DARK, 8)
        b.cyl((-2.38, -2.12, 0.45), (-2.38, -2.12, 4.32), 0.185, 0.125, METAL, 8)
        # stacked crates simple
        b.box((-0.82, 2.18, 0.52), (0.72, 0.50, 0.42), WOOD)
        b.box((-0.78, 2.17, 0.87), (0.60, 0.42, 0.34), WOOD)
        add_r52_lod2(b)
        add_r52_lod2_refinements(b)
    else:
        add_main_hall_walls(b)
        add_main_roof(b)
        add_gable_frames_and_windows(b)
        add_loading_bay(b)
        add_roof_monitor_and_hvac(b)
        add_chimneys(b)
        add_boiler_annex(b)
        add_annex(b)
        add_equipment_yard(b)
        add_r52_structure(b)
        add_r52_refinements(b)

    name = f"ArmorFactory_R5_2_LOD{lod}"
    ob = b.build_object(name)

    # triangulate stats and bounds
    me = ob.data
    tris = sum(len(p.vertices) - 2 for p in me.polygons)
    lo = [min(v.co[i] for v in me.vertices) for i in range(3)]
    hi = [max(v.co[i] for v in me.vertices) for i in range(3)]
    # export FBX
    os.makedirs(OUT_DIR, exist_ok=True)
    bpy.ops.object.select_all(action='DESELECT')
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob
    bpy.ops.export_scene.fbx(filepath=out_path, use_selection=True, apply_scale_options='FBX_SCALE_UNITS',
                             object_types={'MESH'}, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
    # save blend
    blend = os.path.join(OUT_DIR, f"{name}.blend")
    bpy.ops.wm.save_as_mainfile(filepath=blend)
    meta = {
        "asset": "ArmorFactory_R5_2", "lod": lod, "blender": bpy.app.version_string,
        "fbx": out_path, "fbx_bytes": os.path.getsize(out_path),
        "fbx_sha256": hashlib.sha256(open(out_path, 'rb').read()).hexdigest().upper(),
        "tris": tris, "verts": len(me.vertices), "bounds_min": [round(x, 4) for x in lo], "bounds_max": [round(x, 4) for x in hi],
        "size_m": [round(hi[i] - lo[i], 4) for i in range(3)], "materials": MATS,
        "uv_tile_m": TILE, "generated_utc": datetime.datetime.utcnow().isoformat() + "Z",
    }
    print("BUILT", name, "tris", tris, "verts", len(me.vertices), "bounds", lo, hi)
    return meta


def main():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    ap = argparse.ArgumentParser()
    ap.add_argument("--lod", type=int, required=True)
    ap.add_argument("--out", required=True)
    a = ap.parse_args(argv)
    meta = build(a.lod, a.out)
    with open(os.path.join(OUT_DIR, f"ArmorFactory_R5_2_LOD{a.lod}.json"), "w", encoding="utf-8") as f:
        json.dump(meta, f, ensure_ascii=False, indent=2)


if __name__ == "__main__":
    main()