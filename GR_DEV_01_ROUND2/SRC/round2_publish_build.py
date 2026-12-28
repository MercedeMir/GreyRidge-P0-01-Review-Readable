#!/usr/bin/env python3
"""GR-DEV-01 ROUND 2 — assemble the public evidence folder, manifest and hashes."""
import csv, hashlib, json, os, re, shutil, sys
import xml.etree.ElementTree as ET
from datetime import datetime, timezone

ROOT = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01"
OUT = os.path.join(ROOT, "out")
DEV = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
STAGE = os.path.join(OUT, "round2_public", "GR_DEV_01_ROUND2")

if os.path.exists(os.path.dirname(STAGE)):
    shutil.rmtree(os.path.dirname(STAGE))
os.makedirs(STAGE, exist_ok=True)


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def cp(src, dst_rel):
    dst = os.path.join(STAGE, dst_rel.replace("/", os.sep))
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.copy2(src, dst)
    return dst


def copy_dir(src_dir, dst_rel, pattern=None):
    n = 0
    for name in sorted(os.listdir(src_dir)):
        p = os.path.join(src_dir, name)
        if not os.path.isfile(p):
            continue
        if pattern and not re.search(pattern, name):
            continue
        cp(p, dst_rel + "/" + name)
        n += 1
    return n

# ---------- A track ----------
for sub, dst in [("unity_lab_r51", "A_V14_R51/lab"), ("round2_play", "A_V14_R51/playmode")]:
    n = copy_dir(os.path.join(OUT, sub), dst)
    print("copied", sub, n)
for name in ["A6_LOD2_investigation.md", "A7_scene_overlap_investigation.md", "A8_NRE_investigation.md"]:
    cp(os.path.join(OUT, "round2_evidence", name), "A_V14_R51/verdicts/" + name)
cp(os.path.join(DEV, r"Docs\Evidence\GR_DEV_01_ROUND2\V14_R5_1\setup_verification.json"), "A_V14_R51/setup_verification.json")
cp(os.path.join(DEV, r"Assets\GreyRidge\Art\Scenes\GRDev01_R51_Lab.unity"), "A_V14_R51/GRDev01_R51_Lab.unity")

asset_dirs = [
    (r"Assets\GreyRidge\Art\Resources\P1Buildings\R5_1", r"\.(prefab|fbx|json)$"),
    (r"Assets\GreyRidge\Art\Resources\P1Buildings\Materials\R5_1\V14", r"\.mat$"),
    (r"Assets\GreyRidge\Art\Textures\Buildings\R5_1\V14", r"\.(png|json)$"),
]
files = []
for rel_dir, pat in asset_dirs:
    d = os.path.join(DEV, rel_dir)
    for name in sorted(os.listdir(d)):
        if re.search(pat, name, re.I):
            p = os.path.join(d, name)
            files.append({
                "path": (rel_dir + "\\" + name).replace("\\", "/"),
                "bytes": os.path.getsize(p),
                "sha256": sha256(p),
            })
r51_manifest = {
    "generated_at_utc": datetime.now(timezone.utc).isoformat(),
    "asset_root": "Assets/GreyRidge/Art/Resources/P1Buildings/R5_1/ArmorFactory_R5_1",
    "note": "Isolated candidate R5.1; R5->R4->R3->R2 rollback chain preserved; historical R5 assets not modified.",
    "counts": {
        "prefab": sum(1 for f in files if f["path"].endswith(".prefab")),
        "fbx": sum(1 for f in files if f["path"].endswith(".fbx")),
        "lod_json": sum(1 for f in files if f["path"].endswith(".json") and "Resources" in f["path"]),
        "materials": sum(1 for f in files if f["path"].endswith(".mat")),
        "textures_png": sum(1 for f in files if f["path"].endswith(".png")),
        "texture_manifest_json": sum(1 for f in files if f["path"].endswith("texture_manifest_source.json")),
    },
    "files": files,
}
with open(os.path.join(STAGE, "A_V14_R51", "R51_ASSET_MANIFEST.json"), "w", encoding="utf-8") as f:
    json.dump(r51_manifest, f, ensure_ascii=False, indent=2)
print("R51 manifest counts", r51_manifest["counts"])

# ---------- B track ----------
n_pc = copy_dir(os.path.join(OUT, "round2_ui_pc"), "B_UI/PC")
n_and = copy_dir(os.path.join(OUT, "round2_ui_android"), "B_UI/Android")
print("ui pc", n_pc, "android", n_and)
cp(os.path.join(OUT, "round2_metrics", "ui_metrics.json"), "B_UI/ui_metrics.json")
cp(os.path.join(OUT, "round2_metrics", "ui_metrics.md"), "B_UI/ui_metrics.md")

# ---------- C track ----------
# tests
tests_summary = {}
for label, xml_name in [("editmode", "editmode_results.xml"), ("playmode", "playmode_results.xml")]:
    src = os.path.join(OUT, "tests", xml_name)
    cp(src, "C_TECH/tests/" + xml_name)
    tree = ET.parse(src)
    root = tree.getroot()
    suites = root.findall(".//test-suite")
    cases = root.findall(".//test-case")
    res = {}
    for c in cases:
        res[c.attrib.get("result", "unknown")] = res.get(c.attrib.get("result", "unknown"), 0) + 1
    tests_summary[label] = {
        "xml": xml_name,
        "root_attrs": dict(root.attrib),
        "total_cases": len(cases),
        "result_counts": res,
        "suites": [s.attrib.get("name") for s in suites if s.attrib.get("type") == "TestFixture"][:80],
        "xml_bytes": os.path.getsize(src),
        "xml_sha256": sha256(src),
    }
with open(os.path.join(STAGE, "C_TECH", "tests", "test_summary.json"), "w", encoding="utf-8") as f:
    json.dump(tests_summary, f, ensure_ascii=False, indent=2)
print("test totals", {k: (v["total_cases"], v["result_counts"]) for k, v in tests_summary.items()})

# build pc + verify
cp(os.path.join(OUT, "build", "pc_build_record.json"), "C_TECH/build_pc/pc_build_record.json")
verify_dir = os.path.join(OUT, "round2_pc_verify")
copy_dir(verify_dir, "C_TECH/build_pc/runtime_verify")
pcv = json.load(open(os.path.join(verify_dir, "pc_verify.json"), encoding="utf-8"))
perf = {
    "captured_at_utc": datetime.now(timezone.utc).isoformat(),
    "source": "C_TECH/build_pc/runtime_verify/pc_verify.json (GRDev01Round2Verify in Windows Player)",
    "platform": pcv.get("platform"), "unityVersion": pcv.get("unityVersion"),
    "graphicsDevice": pcv.get("graphicsDevice"), "graphicsApi": pcv.get("graphicsApi"),
    "screen": pcv.get("screen"), "quality": pcv.get("quality"), "lodBias": pcv.get("lodBias"),
    "metric_notes": {
        "fps": "frames / wallSec during 3s sample window",
        "mainThreadMs": "ProfilerRecorder Internal/Main Thread (ms)",
        "cpuFrameTimeMs": "FrameTimingManager CPU frame time; unavailable (-1) in non-Development Mono player",
        "gpuFrameTimeMs": "FrameTimingManager GPU frame time; unavailable (-1) in non-Development Mono player",
        "drawCalls": "ProfilerRecorder Render/Draw Calls Count (average per frame)",
        "setPassCalls": "ProfilerRecorder Render/SetPass Calls Count (average per frame)",
        "triangles": "ProfilerRecorder Render/Triangles Count (average per frame; engine renderer triangle counter, not LOD mesh sum)",
        "textureMemoryBytes": "ProfilerRecorder Memory/Texture Memory; returns -1 in this non-Development player build",
        "totalReservedBytes": "Profiler.GetTotalReservedMemoryLong()",
    },
    "scenarios": pcv.get("perf", []),
}
os.makedirs(os.path.join(STAGE, "C_TECH", "perf"), exist_ok=True)
with open(os.path.join(STAGE, "C_TECH", "perf", "pc_perf.json"), "w", encoding="utf-8") as f:
    json.dump(perf, f, ensure_ascii=False, indent=2)
md = ["# GR-DEV-01 Round 2 — Windows PC 性能实测", "",
      f"- 平台: {perf['platform']} / Unity {perf['unityVersion']} / {perf['graphicsDevice']} / {perf['graphicsApi']}",
      f"- 分辨率: {perf['screen']} / Quality: {perf['quality']} / lodBias: {perf['lodBias']}",
      "- 数据源: `C_TECH/build_pc/runtime_verify/pc_verify.json`（Windows Player 内 `GRDev01Round2Verify` 3 秒采样）", "",
      "| 场景 | 帧数 | FPS | 帧均 ms | 帧最大 ms | 主线程 ms | CPU帧 ms | GPU帧 ms | DrawCalls | SetPass | 三角形 | 纹理内存 | 常驻/保留内存 B | Renderer | 材质 |",
      "|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|"]
for s in perf["scenarios"]:
    md.append(f"| {s['scenario']} | {s['frames']} | {s['fps']:.2f} | {s['frameAvgMs']:.2f} | {s['frameMaxMs']:.2f} | {s['mainThreadMs']:.2f} | {s['cpuFrameTimeMs']} | {s['gpuFrameTimeMs']} | {s['drawCalls']:.1f} | {s['setPassCalls']:.1f} | {s['triangles']:,.0f} | {s['textureMemoryBytes']} | {s['totalReservedBytes']:,} | {s['activeRenderers']} | {s['distinctMaterials']} |")
md += ["", "说明:",
       "- `DrawCalls`/`SetPass`/`三角形` 来自 Unity `ProfilerRecorder` Render 类别（每帧均值），不是 LOD 网格三角形求和。",
       "- `cpuFrameTimeMs`/`gpuFrameTimeMs` 为 -1：非 Development Mono Player 中 FrameTimingManager 不可用，未伪造数据。",
       "- `textureMemoryBytes` 为 -1：ProfilerRecorder Texture Memory 在该 Player 构建中返回无效值，未伪造数据。",
       "- `totalReservedBytes` 为 Unity 分配器保留的总内存（含托管/原生），不是纹理专用内存。",
       "- 测试机为 NVIDIA Quadro K4100M，1920x1080，约 59 FPS（受 vsync/帧率上限约束）。"]
with open(os.path.join(STAGE, "C_TECH", "perf", "pc_perf.md"), "w", encoding="utf-8") as f:
    f.write("\n".join(md) + "\n")

# Android artifacts (present once build completes)
and_dir = os.path.join(STAGE, "C_TECH", "build_android")
os.makedirs(and_dir, exist_ok=True)
and_copied = []
for src, dst_name in [
    (os.path.join(OUT, "build", "android_build_record.json"), "android_build_record.json"),
    (os.path.join(OUT, "build", "r51_texture_importer_audit.json"), "r51_texture_importer_audit.json"),
    (os.path.join(OUT, "round2_evidence", "android_device_and_toolchain.txt"), "android_device_and_toolchain.txt"),
    (os.path.join(ROOT, "logs", "editor", "unity_round2_build_android.log"), "unity_round2_build_android.log"),
    (os.path.join(OUT, "build", "android_verification.md"), "android_verification.md"),
    (os.path.join(OUT, "build", "apk_verification_raw.txt"), "apk_verification_raw.txt"),
]:
    if os.path.exists(src):
        cp(src, "C_TECH/build_android/" + dst_name); and_copied.append(dst_name)
print("android files copied:", and_copied)

# protection
cp(os.path.join(OUT, "round2_evidence", "protection_verification.json"), "C_TECH/protection/protection_verification.json")

# src scripts
os.makedirs(os.path.join(STAGE, "SRC"), exist_ok=True)
for name in ["round2_ui_metrics.py", "round2_protection_verify.py", "round2_publish_build.py", "run_unity_retry.ps1"]:
    p = os.path.join(ROOT, "src", name)
    if os.path.exists(p):
        cp(p, "SRC/" + name)

# top-level docs
docs_dir = os.path.join(OUT, "round2_public_docs")
for name in ["README.md", "GR_DEV_01_ROUND2_REPORT.md"]:
    cp(os.path.join(docs_dir, name), name)

# ---------- MANIFEST.csv + sha256sums.txt ----------
rows = []
for dirpath, _, filenames in os.walk(STAGE):
    for name in sorted(filenames):
        if name in ("MANIFEST.csv", "sha256sums.txt"):
            continue
        p = os.path.join(dirpath, name)
        rows.append({"relative_path": os.path.relpath(p, STAGE).replace("\\", "/"), "bytes": os.path.getsize(p), "sha256": sha256(p)})
rows.sort(key=lambda r: r["relative_path"])
with open(os.path.join(STAGE, "MANIFEST.csv"), "w", encoding="utf-8", newline="") as f:
    w = csv.DictWriter(f, fieldnames=["relative_path", "bytes", "sha256"])
    w.writeheader(); w.writerows(rows)
with open(os.path.join(STAGE, "sha256sums.txt"), "w", encoding="utf-8", newline="\n") as f:
    for r in rows:
        f.write(f"{r['sha256']}  {r['relative_path']}\n")
print("MANIFEST rows", len(rows), "total bytes", sum(r["bytes"] for r in rows))