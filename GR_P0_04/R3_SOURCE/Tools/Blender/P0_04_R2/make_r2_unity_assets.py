# -*- coding: utf-8 -*-
"""GR-P0-03 Task C: copy R2 PBR textures into Unity + write deterministic .meta + URP/Lit .mat assets.
Never modifies V14/V15A/V15B originals. Output dirs:
  Assets/GreyRidge/Art/Textures/Buildings/R2/<V>/
  Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R2/<V>/
"""
import os, re, shutil, hashlib, json, datetime

ROOT = r"E:\Game_AI_Agent\GreyRidgeGame"
SRC_ROOT = os.path.join(ROOT, "Tools", "Blender", "P0_04_R2", "textures")
DST_TEX_ROOT = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Textures", "Buildings", "R3")
DST_MAT_ROOT = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "Materials", "R3")
V14_TEX = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Textures", "Buildings", "V14")
V14_MAT = os.path.join(ROOT, "Assets", "GreyRidge", "Art", "Resources", "P1Buildings", "Materials", "V14")

SETS = ["M_BldBody_Blue", "M_BldBody_Red", "M_BldRoof_Blue", "M_BldRoof_Red",
        "M_BldStripe_Blue", "M_BldStripe_Red", "M_BldConcrete", "M_BldMetal",
        "M_BldDark", "M_BldGlass", "M_BldWood"]
MATS = [
    ("M_BldBody_Blue", "M_BldBody_Blue", (1.00, 1.00, 1.00), 1.15, {}),
    ("M_BldBody_Red", "M_BldBody_Red", (1.00, 1.00, 1.00), 1.15, {}),
    ("M_BldRoof_Blue", "M_BldRoof_Blue", (1.00, 1.00, 1.00), 0.65, {}),
    ("M_BldRoof_Red", "M_BldRoof_Red", (1.00, 1.00, 1.00), 0.65, {}),
    ("M_BldStripe_Blue", "M_BldStripe_Blue", (1.00, 1.00, 1.00), 0.75, {}),
    ("M_BldStripe_Red", "M_BldStripe_Red", (1.00, 1.00, 1.00), 0.75, {}),
    ("M_BldConcrete", "M_BldConcrete", (1.00, 1.00, 1.00), 0.95, {}),
    ("M_BldConcrete_Red", "M_BldConcrete", (1.00, 0.975, 0.94), 0.95, {}),
    ("M_BldMetal", "M_BldMetal", (1.00, 1.00, 1.00), 0.85, {}),
    ("M_BldDark", "M_BldDark", (1.00, 1.00, 1.00), 0.70, {}),
    ("M_BldGlass", "M_BldGlass", (0.86, 0.93, 0.97), 0.55, {"glass": True}),
    ("M_BldWood", "M_BldWood", (1.00, 0.98, 0.95), 1.00, {}),
]
V14G = {"base": "4bf9361a1cbaa7249929c5b9f43de8f8", "bump": "2c422e2a465919e4f98ce56b7cbeefee",
        "metal": "613f1cf0271b8ec42b77c2f545b6d682", "ao": "78d8edccfd9928846a35b6cf1692fd8f",
        "g_base": "731c9d7ab8f0a6743afd0fb0870164a4", "g_bump": "2b51fb1cf05356c46a4460c22e0315d3",
        "g_metal": "003c2782d07d98a429c009e4d26e54b9"}
SMOOTH_SCALE = {"M_BldBody": 0.55, "M_BldRoof": 0.40, "M_BldStripe": 0.48, "M_BldConcrete": 0.48,
                "M_BldMetal": 0.52, "M_BldDark": 0.46, "M_BldWood": 0.50}


def guid_for(rel):
    return hashlib.md5(("GreyRidge/GR_P0_04_R2/" + rel).encode("utf-8")).hexdigest()


def read(p):
    with open(p, "r", encoding="utf-8", newline="") as f:
        return f.read()


def write(p, s):
    os.makedirs(os.path.dirname(p), exist_ok=True)
    with open(p, "w", encoding="utf-8", newline="\n") as f:
        f.write(s)


def rep(text, old, new):
    if old not in text:
        raise RuntimeError("pattern not found: " + old[:90])
    return text.replace(old, new)


def main():
    base_meta_t = read(os.path.join(V14_TEX, "M_BldBody_Base.png.meta"))
    mat_meta_t = read(os.path.join(V14_MAT, "M_BldBody_Blue.mat.meta"))
    mat_std_t = read(os.path.join(V14_MAT, "M_BldBody_Blue.mat"))
    mat_glass_t = read(os.path.join(V14_MAT, "M_BldGlass.mat"))
    out = {"task": "GR-P0-04 R2 rework unity assets (R3 internal)", "generated": datetime.datetime.now().isoformat(timespec="seconds"),
           "variants": {}}
    for var in ("V14", "V15A", "V15B"):
        src = os.path.join(SRC_ROOT, var)
        dst_tex = os.path.join(DST_TEX_ROOT, var)
        dst_mat = os.path.join(DST_MAT_ROOT, var)
        os.makedirs(dst_tex, exist_ok=True)
        os.makedirs(dst_mat, exist_ok=True)
        tex_guids = {}
        copied = []
        for s in SETS:
            for ch in ("Base", "Normal", "MetalSmooth", "AO"):
                fn = "%s_%s.png" % (s, ch)
                shutil.copyfile(os.path.join(src, fn), os.path.join(dst_tex, fn))
                g = guid_for(var + "/textures/" + fn)
                tex_guids[(s, ch)] = g
                meta = rep(base_meta_t, "guid: 4bf9361a1cbaa7249929c5b9f43de8f8", "guid: " + g)
                if ch == "Base":
                    pass
                elif ch == "Normal":
                    meta = rep(meta, "    sRGBTexture: 1", "    sRGBTexture: 0")
                    meta = rep(meta, "  textureType: 0", "  textureType: 1")
                else:
                    meta = rep(meta, "    sRGBTexture: 1", "    sRGBTexture: 0")
                write(os.path.join(dst_tex, fn) + ".meta", meta)
                copied.append({"file": fn, "bytes": os.path.getsize(os.path.join(dst_tex, fn)), "guid": g})
        mat_manifest = []
        for name, tset, col, bump, extra in MATS:
            b = tex_guids[(tset, "Base")]; n = tex_guids[(tset, "Normal")]
            m = tex_guids[(tset, "MetalSmooth")]; a = tex_guids[(tset, "AO")]
            if extra.get("glass"):
                t = mat_glass_t
                t = rep(t, "m_Name: M_BldGlass", "m_Name: " + name)
                t = rep(t, V14G["g_base"], b)
                t = rep(t, V14G["g_bump"], n)
                t = rep(t, V14G["g_metal"], m)
                t = re.sub(r"- _BumpScale: [^\n]+", "- _BumpScale: %.2f" % bump, t, count=1)
                t = re.sub(r"- _Smoothness: [^\n]+", "- _Smoothness: 0.72", t, count=1)
                t = re.sub(r"- _EmissionColor: \{[^}]+\}", "- _EmissionColor: {r: 0.012, g: 0.020, b: 0.026, a: 1}", t, count=1)
            else:
                t = mat_std_t
                t = rep(t, "m_Name: M_BldBody_Blue", "m_Name: " + name)
                t = rep(t, V14G["base"], b)
                t = rep(t, V14G["bump"], n)
                t = rep(t, V14G["metal"], m)
                t = rep(t, V14G["ao"], a)
                t = re.sub(r"- _BumpScale: [^\n]+", "- _BumpScale: %.2f" % bump, t, count=1)
                base_name = next((k for k in SMOOTH_SCALE if name.startswith(k)), None)
                if base_name is not None:
                    t = re.sub(r"- _Smoothness: [^\n]+", "- _Smoothness: %.2f" % SMOOTH_SCALE[base_name], t, count=1)
            colstr = "{r: %.3f, g: %.3f, b: %.3f, a: 1}" % col
            t = re.sub(r"- _Color: \{r: [^}]+\}", "- _Color: " + colstr, t, count=1)
            t = re.sub(r"- _BaseColor: \{r: [^}]+\}", "- _BaseColor: " + colstr, t, count=1)
            mp = os.path.join(dst_mat, name + ".mat")
            write(mp, t)
            mg = guid_for(var + "/materials/" + name + ".mat")
            mm = rep(mat_meta_t, "guid: 11d59920ae77df640936a2d8d3a26c64", "guid: " + mg)
            write(mp + ".meta", mm)
            mat_manifest.append({"material": name, "textureSet": tset, "baseColor": list(col), "bumpScale": bump,
                                 "guid": mg, "glass": bool(extra.get("glass")),
                                 "textures": {"base": b, "normal": n, "metalSmooth": m, "ao": a},
                                 "dir": "Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R3/" + var})
        out["variants"][var] = {"textureDir": "Assets/GreyRidge/Art/Textures/Buildings/R3/" + var,
                                "materialDir": "Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R3/" + var,
                                "textureCount": len(copied), "materialCount": len(mat_manifest),
                                "textures": copied, "materials": mat_manifest}
        print("R2_UNITY_ASSETS_DONE", var, len(copied), "textures", len(mat_manifest), "materials")
    manifest_dir = os.path.join(ROOT, "Tools", "Blender", "P0_04_R2", "out")
    os.makedirs(manifest_dir, exist_ok=True)
    with open(os.path.join(manifest_dir, "r2rework_unity_assets_manifest.json"), "w", encoding="utf-8") as f:
        json.dump(out, f, indent=2, ensure_ascii=False)


if __name__ == "__main__":
    main()