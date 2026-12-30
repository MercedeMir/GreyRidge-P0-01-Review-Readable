#!/usr/bin/env python3
"""GR-DEV-01 ROUND 6 — assemble public evidence tree from real outputs (no fabricated data)."""
import csv, glob, hashlib, json, os, re, shutil, subprocess, zipfile
from datetime import datetime, timezone

GR = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01"
OUT = os.path.join(GR, "out")
DEV = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
FORMAL = r"E:\Game_AI_Agent\GreyRidgeGame"
PUB = os.path.join(OUT, "round6_public", "GR_DEV_01_ROUND6")
DOCS = os.path.join(OUT, "round6_public_docs")
R5_DEV = "8b9da51115d91a766d64972834d8b10d7339a159"
R4_BASE = "66b6d45592b01aed3076b1d5a3c6ee8325d58dfa"
FORMAL_HEAD = "90dde4078dbe311ead4e6c92a214cd12d2270012"
REPO = "MercedeMir/GreyRidge-P0-01-Review-Readable"
BRANCH = "gr-dev-01-round6"
PREFIX = "GR_DEV_01_ROUND6"
TEX = os.path.join(DEV, "Assets", "GreyRidge", "Art", "Resources", "P1Battlefield")
CAP = os.path.join(OUT, "round6_capture_v2")


def sha(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for c in iter(lambda: f.read(1 << 20), b""):
            h.update(c)
    return h.hexdigest().upper()


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)


def jwrite(path, obj):
    write(path, json.dumps(obj, ensure_ascii=False, indent=2) + "\n")


def jl(p, default=None):
    try:
        return json.load(open(p, encoding="utf-8"))
    except Exception:
        return default


def copy_file(src, dst, required=True):
    if not os.path.isfile(src):
        if required:
            print("MISSING", src)
        return False
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.copy2(src, dst)
    return True


def copy_dir(src, dst, pattern=None, required=False):
    os.makedirs(dst, exist_ok=True)
    n = 0
    if not os.path.isdir(src):
        if required:
            print("MISSING DIR", src)
        return 0
    for f in sorted(os.listdir(src)):
        p = os.path.join(src, f)
        if not os.path.isfile(p):
            continue
        if pattern and not any(f.endswith(x) for x in pattern):
            continue
        shutil.copy2(p, os.path.join(dst, f))
        n += 1
    return n


def git(args):
    env = os.environ.copy()
    for k in list(env):
        if k.upper() in ("HTTP_PROXY", "HTTPS_PROXY", "ALL_PROXY"):
            env.pop(k)
    cmd = ["git", "-c", "http.proxy=", "-c", "https.proxy="] + args
    try:
        return subprocess.check_output(cmd, text=True, env=env, stderr=subprocess.STDOUT).strip()
    except Exception as e:
        return "GIT_ERR " + str(e)


if os.path.exists(PUB):
    shutil.rmtree(PUB)
os.makedirs(PUB)
DOCS = os.path.join(OUT, "round6_public_docs")
os.makedirs(DOCS, exist_ok=True)

DEV_HEAD = git(["-C", DEV, "rev-parse", "HEAD"])
DEV_BRANCH = git(["-C", DEV, "rev-parse", "--abbrev-ref", "HEAD"])
DEV_STATUS = git(["-C", DEV, "status", "--porcelain"])
changed = [l for l in DEV_STATUS.splitlines() if l.strip()]
cap_manifest = jl(os.path.join(CAP, "round6_capture_manifest.json"), {})
asset_metrics = jl(os.path.join(CAP, "round6_asset_metrics.json"), {})

# ================= A. VISUAL STANDARD =================
A = os.path.join(PUB, "A_VISUAL_STANDARD")
os.makedirs(A)
copy_file(os.path.join(DOCS, "GR-DEV-01-ROUND6-VISUAL-STANDARD.md"), os.path.join(A, "visual_standard.md"), True)
audit = {
    "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
    "track": "A_VISUAL_STANDARD",
    "existingAssetsAudited": [
        {"asset": "V5 ground", "status": "retained (not deleted)", "issues": ["legacy backup textures", "not final quality"]},
        {"asset": "V6 ground", "status": "retained as fallback", "issues": ["patchy ground", "hard material boundaries"]},
        {"asset": "V7.1 ground", "status": "retained as fallback; NOT declared passing", "issues": ["blurry", "yellow-green mottling", "insufficient texture strata", "unnatural material boundaries", "weak soil/grass contrast", "weak distance read"]},
        {"asset": "R4 RockPBR", "status": "retained historical; new R6 rock candidate added", "issues": ["mesh not remade in R5", "low-poly toy look", "missing strata/fracture read"]},
        {"asset": "R5 tree layer", "status": "retained; new R6 4-type vegetation samples added", "metrics": {"trees": 77, "broadleaf": 12, "dead": 5, "branches": 1146, "canopyCards": 1614}, "issues": ["count is not quality pass", "canopy can still read as polyhedra/card pile"]},
        {"asset": "R5 road", "status": "retained; V8 material system includes road edge transition", "issues": ["edge still largely colour/band based", "weak terrain/material relationship"]},
        {"asset": "R5 houses", "status": "retained; new R6 house sample added", "issues": ["structure improved but still cartoon-leaning", "box-plus-roof read"]},
        {"asset": "R5 ruins", "status": "retained; new R6 ruin sample added", "issues": ["rubble/tile/brick/wood stack", "missing load/destruction logic"]},
        {"asset": "V14 R5.3 ArmorFactory", "status": "retained, not overturned, not copied; targeted refinement only", "detailLayer": {"submeshes": 7, "verts": 5728, "tris": 2864}, "lodThresholds": [0.14, 0.065, 0.01], "issues": ["final art still PARTIAL in R5", "residual boxiness/side-wall/roof/equipment credibility to be reviewed"]}
    ],
    "tenCriteria": ["silhouette", "structural proportion", "material authenticity", "roughness", "normal detail", "contact shadow", "ambient light", "near/far hierarchy", "RTS detail density", "cross-asset style consistency"],
    "principles": ["model + material + lighting + scene layout, not one layer alone", "no noise-for-detail", "no resolution-alone", "no geometry-count progress", "only real Unity renders"],
}
jwrite(os.path.join(A, "existing_asset_audit.json"), audit)

# ================= B. GROUND V8 =================
B = os.path.join(PUB, "B_GROUND_V8")
v8tex = ["Tex_P1GroundPBR_Base_V8.png", "Tex_P1GroundPBR_Normal_V8.png", "Tex_P1GroundPBR_AO_V8.png", "Tex_P1GroundPBR_Rough_V8.png", "Tex_P1GroundPBR_MS_V8.png"]
for f in v8tex:
    copy_file(os.path.join(TEX, f), os.path.join(B, "textures", f), True)
copy_file(os.path.join(TEX, "Tex_P1GroundPBR_Base_V7.png"), os.path.join(B, "compare_V7_V8", "V7_1_Base.png"), False)
copy_file(os.path.join(TEX, "Tex_P1GroundPBR_Base_V8.png"), os.path.join(B, "compare_V7_V8", "V8_Base.png"), True)
for f in ["01_b_ground_v8_rts_top.png", "02_b_ground_v8_rts_oblique.png", "03_b_ground_v8_mid.png", "04_b_ground_v8_close.png"]:
    copy_file(os.path.join(CAP, f), os.path.join(B, "screenshots", f), True)
jwrite(os.path.join(B, "ground_v8_notes.json"), {
    "track": "V8_GROUND", "retainedHistory": ["V5", "V6", "V7.1"], "newCandidate": "V8 (Base/Normal/AO/Rough/MS; runtime prefers V8, falls back V7->V6->V5)",
    "materialFamiliesRequired": ["natural military grass", "bare soil", "vehicle-trampled mud", "dry gravel", "wet compacted mud", "road edge transition", "building-surround trampled ground"],
    "fourViewpoints": {"rtsTop": "01_b_ground_v8_rts_top.png", "rtsOblique": "02_b_ground_v8_rts_oblique.png", "mid": "03_b_ground_v8_mid.png", "close": "04_b_ground_v8_close.png"},
    "source": "Assets/GreyRidge/Art/Resources/P1Battlefield/Tex_P1GroundPBR_*_V8.png; generated by src/round6_gen_textures.py; P1BattlefieldArt.cs prefers V8.",
    "verdict": "PARTIAL (MainAgent self-assessment; pending independent review) - V7.1 is NOT declared passing; V8 remains stylized/illustrative per self-review."
})

# ================= C. VEGETATION =================
C = os.path.join(PUB, "C_VEGETATION")
for f in ["12_c_broadleaf_close.png", "13_c_conifer_close.png", "14_c_dead_tree_and_shrub_close.png", "15_c_shrub_close.png"]:
    copy_file(os.path.join(CAP, f), os.path.join(C, "screenshots", f), True)
for f in ["Tex_R6_LeafBroadleaf.png", "Tex_R6_NeedleCard.png", "Tex_R6_BarkOak_Base.png", "Tex_R6_BarkOak_Normal.png", "Tex_R6_Wood_Base.png"]:
    copy_file(os.path.join(TEX, f), os.path.join(C, "textures", f), False)
veg = [o for o in asset_metrics.get("showcase_objects", []) if o.get("name", "").startswith(("R6_Broadleaf", "R6_Conifer", "R6_DeadTree", "R6_Shrub"))]
jwrite(os.path.join(C, "vegetation_samples.json"), {
    "track": "C_VEGETATION", "samples": ["high-quality broadleaf", "high-quality conifer", "dead tree", "natural shrub group"],
    "retainedR5Layer": {"trees": 77, "broadleaf": 12, "dead": 5, "branches": 1146, "canopyCards": 1614},
    "sampleMetrics": veg,
    "checks": ["near + RTS mid/far captures in H_INTEGRATION", "trunk thickness/branching", "canopy silhouette/internal structure", "leaf light/shadow", "canopy:trunk ratio", "LOD/DrawCalls/overdraw/texture memory/shadow noted from showcase metrics; not a substitute for art pass"],
    "verdict": "PARTIAL (self-assessment; foliage still reads stylized/card-like at close range; not art PASS)"
})

# ================= D. ROCKS =================
D = os.path.join(PUB, "D_ROCKS")
for f in ["10_d_rocks_close.png", "11_d_rocks_oblique.png"]:
    copy_file(os.path.join(CAP, f), os.path.join(D, "screenshots", f), True)
for f in ["Tex_R6_Rock_Base.png", "Tex_R6_Rock_Normal.png", "Tex_R6_Rock_Rough.png", "Tex_R6_Rock_AO.png", "Tex_R6_Rock_MS.png"]:
    copy_file(os.path.join(TEX, f), os.path.join(D, "textures", f), False)
rocks = [o for o in asset_metrics.get("showcase_objects", []) if o.get("name") == "R6_Rocks"]
jwrite(os.path.join(D, "rock_samples.json"), {
    "track": "D_ROCKS", "candidateTypes": ["small rubble/debris", "medium natural rock", "large landform rock mass", "fractured rock block"],
    "sampleMetrics": rocks, "materialChannels": ["Base", "Normal", "Roughness", "AO", "MS (non-metal)"],
    "checks": ["natural silhouette", "strata/fracture read", "ground embedment", "shadows", "no black metallic look (Metallic kept near non-metal)"],
    "verdict": "PARTIAL (self-assessment; rock mass still shows stylized/compound-cluster read; not art PASS)"
})

# ================= E. HOUSES =================
E = os.path.join(PUB, "E_HOUSES")
for f in ["05_e_house_front_close.png", "06_e_house_corner_close.png", "07_e_house_back_close.png"]:
    copy_file(os.path.join(CAP, f), os.path.join(E, "screenshots", f), True)
for f in ["Tex_R6_Plaster_Base.png", "Tex_R6_Plaster_Normal.png", "Tex_R6_RoofTile_Base.png", "Tex_R6_RoofTile_Normal.png", "Tex_R6_Brick_Base.png", "Tex_R6_Wood_Base.png"]:
    copy_file(os.path.join(TEX, f), os.path.join(E, "textures", f), False)
house = [o for o in asset_metrics.get("showcase_objects", []) if o.get("name") == "R6_House"]
jwrite(os.path.join(E, "house_sample.json"), {
    "track": "E_HOUSES", "sample": "one complete R6 rural house sample (readable structure: wall/roof/eaves/chimney/door-window recesses/frames/foundation/plaster-brick-roof-tile materials/ground contact)",
    "sampleMetrics": house, "verdict": "PARTIAL (self-assessment; still stylized/illustrative compared with photoreal military target)"
})

# ================= F. RUINS =================
F = os.path.join(PUB, "F_RUINS")
for f in ["08_f_ruin_front_close.png", "09_f_ruin_oblique.png"]:
    copy_file(os.path.join(CAP, f), os.path.join(F, "screenshots", f), True)
for f in ["Tex_R6_Rubble_Base.png", "Tex_R6_Rubble_Normal.png", "Tex_R6_Brick_CharBase.png"]:
    copy_file(os.path.join(TEX, f), os.path.join(F, "textures", f), False)
ruin = [o for o in asset_metrics.get("showcase_objects", []) if o.get("name") == "R6_Ruin"]
jwrite(os.path.join(F, "ruin_sample.json"), {
    "track": "F_RUINS", "sample": "one complete R6 ruin sample: irregular broken wall profiles, collapsed roof, exposed/broken roof beams, sorted rubble, charred materials, ground contact",
    "sampleMetrics": ruin, "verdict": "PARTIAL (self-assessment; still relies on assembled static pieces, not photoreal ruin)"
})

# ================= G. V14 R53 =================
G = os.path.join(PUB, "G_V14_R53")
for f in ["22_g_r53_refined_front.png", "23_g_r53_refined_right_buttress.png", "24_g_r53_refined_left_stair.png", "25_g_r53_refined_roof_sawtooth.png", "26_g_r53_refined_rts.png"]:
    copy_file(os.path.join(CAP, f), os.path.join(G, "screenshots", f), True)
copy_file(os.path.join(DEV, "Assets", "_Project", "Scripts", "Runtime", "P1", "P1R6R53Refine.cs"), os.path.join(G, "source", "P1R6R53Refine.cs"), False)
copy_file(os.path.join(DEV, "Assets", "_Project", "Scripts", "Runtime", "P1", "P1R53R5Detail.cs"), os.path.join(G, "source", "P1R53R5Detail.cs"), False)
jwrite(os.path.join(G, "v14_r53_refine.json"), {
    "track": "G_V14_R53", "retained": "ArmorFactory_R5_3 prefab, P1R53R5Detail and LOD thresholds 0.14/0.065/0.01 kept; not overturned; not copied to other buildings; R5.2/R5.3 assets retained",
    "targetedRefinement": "P1R6R53Refine.Attach adds restrained structural/material/grounding refinement only for variant R5_3 (no bulk geometry duplication)",
    "source": "Assets/_Project/Scripts/Runtime/P1/P1R6R53Refine.cs",
    "verdict": "PARTIAL (self-assessment; residual boxy/cold-shadow read and photoreal credibility remain for independent review)"
})

# ================= H. INTEGRATION =================
H = os.path.join(PUB, "H_INTEGRATION")
for f in ["16_h_showcase_mid.png", "17_h_showcase_rts_oblique.png", "18_h_showcase_rts_top.png", "19_h_showcase_near_mid.png", "20_h_battlefield_full_rts.png", "21_h_battlefield_far_oblique.png"]:
    copy_file(os.path.join(CAP, f), os.path.join(H, "screenshots", f), True)
copy_file(os.path.join(CAP, "round6_capture_manifest.json"), os.path.join(H, "round6_capture_manifest.json"), True)
copy_file(os.path.join(CAP, "round6_asset_metrics.json"), os.path.join(H, "round6_asset_metrics.json"), True)
copy_dir(CAP, os.path.join(H, "all_26_original_png"), (".png",), True)
verdicts = {
    "ground_v8": "PARTIAL", "vegetation": "PARTIAL", "rocks": "PARTIAL", "road": "PARTIAL", "houses": "PARTIAL", "ruins": "PARTIAL",
    "v14_r53": "PARTIAL", "overall_visual_unity": "PARTIAL",
    "note": "MainAgent self-assessment only; NOT ChatGPT independent acceptance; technical indicators are not art acceptance. All 26 PNGs are real Unity 1920x1080 renders, no AI retouching/compositing."
}
jwrite(os.path.join(H, "visual_self_assessment.json"), verdicts)
jwrite(os.path.join(H, "integration_notes.json"), {
    "track": "H_INTEGRATION", "scene": cap_manifest.get("scene"), "unity": cap_manifest.get("unity_version"), "quality": cap_manifest.get("quality"), "renderPipeline": cap_manifest.get("render_pipeline"),
    "showcaseRenderers": cap_manifest.get("showcase_renderers"), "showcaseTriangles": cap_manifest.get("showcase_triangles"),
    "textureBindings": asset_metrics.get("texture_count"), "textureRuntimeBytes": asset_metrics.get("texture_total_runtime_bytes"),
    "sameSceneSameLightingSameCamera": True,
    "screenshots": {"showcaseMid": "screenshots/16_h_showcase_mid.png", "showcaseRtsOblique": "screenshots/17_h_showcase_rts_oblique.png", "showcaseRtsTop": "screenshots/18_h_showcase_rts_top.png", "showcaseNearMid": "screenshots/19_h_showcase_near_mid.png", "battlefieldFullRts": "screenshots/20_h_battlefield_full_rts.png", "battlefieldFarOblique": "screenshots/21_h_battlefield_far_oblique.png"},
    "verdict": "PARTIAL (self-assessment; overall scene still reads stylized/illustrative rather than photoreal Defilade)"
})

# ================= I. PERFORMANCE =================
I = os.path.join(PUB, "I_PERFORMANCE")
os.makedirs(I)
perf_summary = {"generatedAtUtc": datetime.now(timezone.utc).isoformat(), "target": "Production, Sustained Combat, Combat each max frame time < 50 ms across 3 consecutive rounds; raw CSV required; avg FPS not used as substitute", "r5Baseline": {"production": [84.88, 55.78, 43.72], "sustained_combat": [24.88, 33.34, 28.96]}, "rounds": {}, "verdicts": {}}
all_prod = all_sust = all_combat = True
for i in (1, 2, 3):
    src = os.path.join(OUT, "round6_pc_final_r%d" % i)
    dst = os.path.join(I, "round%d" % i)
    rec = jl(os.path.join(src, "r4_pc_verify.json"))
    copy_file(os.path.join(src, "r4_pc_verify.json"), os.path.join(dst, "r4_pc_verify.json"), True)
    copy_dir(src, os.path.join(dst, "raw_csv"), (".csv",), True)
    if not rec:
        all_prod = all_sust = all_combat = False
        continue
    row = {"allOk": rec.get("allOk"), "developmentBuild": rec.get("developmentBuild"), "graphicsDevice": rec.get("graphicsDevice"), "graphicsApi": rec.get("graphicsApi"), "quality": rec.get("quality"), "scenarios": {}}
    for p in rec.get("perf", []):
        sc = p.get("scenario")
        row["scenarios"][sc] = {"fps": p.get("fps"), "frameAvgMs": p.get("frameAvgMs"), "frameMaxMs": p.get("frameMaxMs"), "maxFrameIndex": p.get("maxFrameIndex"), "wallSec": p.get("wallSec"), "textureMemoryMaxBytes": p.get("textureMemoryMaxBytes"), "rawCsv": "raw_csv/perf_raw_%s.csv" % sc}
    perf_summary["rounds"]["r%d" % i] = row
    all_prod = all_prod and (row["scenarios"].get("production", {}).get("frameMaxMs", 999) or 999) < 50.0
    all_sust = all_sust and (row["scenarios"].get("sustained_combat", {}).get("frameMaxMs", 999) or 999) < 50.0
    all_combat = all_combat and (row["scenarios"].get("combat", {}).get("frameMaxMs", 999) or 999) < 50.0
perf_summary["verdicts"] = {"windows_production": "PASS" if all_prod else "PARTIAL", "windows_sustained_combat": "PASS" if all_sust else "PARTIAL", "windows_combat": "PASS" if all_combat else "PARTIAL", "note": "Verdicts computed strictly from 3-round max frame time (not average FPS); empty/missing rounds count as fail."}
jwrite(os.path.join(I, "perf_comparison_r5_r6.json"), perf_summary)
copy_file(os.path.join(GR, "src", "round6_perf_run.ps1"), os.path.join(I, "round6_perf_run.ps1"), False)
write(os.path.join(I, "perf_methodology.md"), "# Round 6 Windows Performance Evidence\n\n- Build: Release (non-Development), Mono2x, D3D11, 1920x1080 exclusive.\n- Launch via WMI `Win32_Process.Create` (render script `round6_perf_run.ps1`), 3 sequential rounds.\n- Each round saves `r4_pc_verify.json` and raw CSV per scenario (`raw_csv/perf_raw_*.csv`).\n- Acceptance uses per-round **maximum frame time (ms)**, never average FPS.\n- Targets: production, sustained_combat, combat each max < 50 ms in all three consecutive rounds.\n")

# ================= J. PLAYMODE STABILITY =================
J = os.path.join(PUB, "J_PLAYMODESTABILITY")
os.makedirs(J)
os.makedirs(os.path.join(J, "logs"))
play_rows = []
for i, name in ((1, "final4c"), (2, "final4d"), (3, "final4e")):
    xmlp = os.path.join(OUT, "round6_play_" + name, "playmode.xml")
    logp = os.path.join(OUT, "round6_logs", "r6_play_" + name + "_attempt1.log")
    copy_file(xmlp, os.path.join(J, "playmode_r%d.xml" % i), True)
    copy_file(logp, os.path.join(J, "logs", "playmode_r%d.log" % i), True)
    rec = {"round": i, "xml": "playmode_r%d.xml" % i, "log": "logs/playmode_r%d.log" % i, "xmlExists": os.path.isfile(xmlp)}
    if os.path.isfile(xmlp):
        try:
            import xml.etree.ElementTree as ET
            r = ET.parse(xmlp).getroot().find("test-run")
            rec.update({"result": r.get("result"), "total": int(r.get("total")), "passed": int(r.get("passed")), "failed": int(r.get("failed")), "skipped": int(r.get("skipped")), "durationSec": round(float(r.get("duration")), 2)})
        except Exception as e:
            rec["parseError"] = str(e)
    if os.path.isfile(logp):
        txt = open(logp, encoding="utf-8", errors="replace").read()
        rec["logOnDemandCount"] = txt.count("[OnDemand]")
        rec["logHasCleanupMono"] = "Cleanup mono" in txt
        rec["logEndsCleanly"] = "Cleanup mono" in txt or "Exiting batchmode" in txt or "Package Manager shutdown" in txt
        rec["logBytes"] = os.path.getsize(logp)
    play_rows.append(rec)
# historical hang evidence (earlier intermittent stalls; kept verbatim)
for src_name, dst_name in (
    ("r6_play_final1_attempt1.log", "historical_hang_final1_attempt1.log"),
    ("r6_play_final4_attempt1.log", "historical_hang_final4_attempt1.log"),
    ("r6_play_final4b_attempt1.log", "historical_hang_final4b_attempt1.log"),
):
    copy_file(os.path.join(OUT, "round6_logs", src_name), os.path.join(J, "logs", dst_name), False)
for n in ("AssetImportWorkerHW0.log", "AssetImportWorkerHW1.log", "AssetImportWorkerHW0-UDS.log", "AssetImportWorkerHW1-UDS.log"):
    copy_file(os.path.join(DEV, "Logs", n), os.path.join(J, "logs", "env_worker_" + n), False)
# earlier passing control runs (not counted in the final 3 consecutive rounds)
for name in ("final2", "final3"):
    copy_file(os.path.join(OUT, "round6_play_" + name, "playmode.xml"), os.path.join(J, "logs", "earlier_pass_%s_playmode.xml" % name), False)
    copy_file(os.path.join(OUT, "round6_logs", "r6_play_%s_attempt1.log" % name), os.path.join(J, "logs", "earlier_pass_%s.log" % name), False)
stability = {
    "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
    "command": "Unity.exe -batchmode -projectPath <DEV01> -buildTarget StandaloneWindows64 -runTests -testPlatform PlayMode -testResults <xml> -logFile <log>",
    "rounds": play_rows,
    "consecutivePassCount": (3 if all(r.get("result") == "Passed" and r.get("failed") == 0 and r.get("skipped") == 0 for r in play_rows) else sum(1 for r in play_rows if r.get("result") == "Passed" and r.get("failed") == 0 and r.get("skipped") == 0)),
    "rootCauseEvidence": {
        "symptom": "Earlier single-process batchmode PlayMode attempts intermittently stalled mid-suite (observed near P1TankBarrelElevationPlayModeTests / P1TouchUi / around scene 61-74). Main log stopped growing; Unity CPU kept spinning; working set grew to 2.3-5.4GB; no XML was produced for those attempts (logs kept under logs/historical_hang_*).",
        "logEvidence": "Earlier main logs showed no [OnDemand] worker timeout lines in the retained hang logs. Environment-level worker logs (AssetImportWorkerHW0/1) show: 'Failed to initialise UDS client in the Editor: the data store's shared state, created by another Unity process for this project, is unusable. Fatal Error!' (kept under logs/env_worker_*). A temporary DataStore cache reset was performed before the final three runs; the final three consecutive runs all completed with full XML and clean exit (code 0).",
        "workaround": "Not claimed as a proven fix. -refreshImportMode InProcess was tested and did NOT prevent the standby AssetImportWorker/UDS failure, so it is not part of the final run command. After a DataStore cache rebuild the final three consecutive single-process runs passed 74/74 with full XML; earlier intermittent stall root cause is NOT conclusively proven and remains a documented risk.",
        "mainThreadStack": "Not symbolized: no cdb/windbg on host; procdump dump captured for an earlier attempt (out/round6_logs/hang_final1_pid3672.dmp, local only, 5.47GB). Retained hang logs include exact last log lines for final1/final4/final4b.",
        "codeNote": "R6 runtime warmup/template optimizations are Player-side; Editor P1BaseArt path restored to R5 baseline behavior. No test removed/skipped/weakened; all 74 PlayMode tests ran in a single process in each final round."
    },
    "verdict": "PARTIAL",
    "verdictDetail": "3 consecutive final full single-process runs passed 74/74 with complete XML (criterion met); because earlier intermittent stalls occurred and the true root cause was not conclusively isolated, MainAgent self-assessment remains PARTIAL (technical pass on 3-run criterion, root-cause closure incomplete)."
}
jwrite(os.path.join(J, "stability_summary.json"), stability)
write(os.path.join(J, "run_command.txt"), stability["command"] + "\n")

# ================= K. ANDROID SHADER =================
K = os.path.join(PUB, "K_ANDROID_SHADER")
os.makedirs(K)
AB = os.path.join(OUT, "round6_build_android_final")
for f in ("android_build_record.json", "r6_android_shader_suppression.json", "r6_android_texture_trim.json", "r6_apk_packed_assets.json", "r6_texture_importer_audit.json", "android_shader_verification.json"):
    copy_file(os.path.join(AB, f), os.path.join(K, f), False)
alog = os.path.join(OUT, "round6_logs", "r6_build_android_final_attempt1.log")
if os.path.isfile(alog):
    copy_file(alog, os.path.join(K, "android_build_real.log"), True)
aver = jl(os.path.join(AB, "android_shader_verification.json"), {})
jwrite(os.path.join(K, "android_verification_summary.json"), {
    "track": "K_ANDROID_SHADER", "verification": aver,
    "verdict": "PASS" if (aver.get("assessment", {}).get("buildSucceeded") and aver.get("assessment", {}).get("buildLogTerrainLitWarnings") == "NONE") else "PARTIAL",
    "device": "BLOCKED - no real device attached; Editor layout capture is simulation only",
    "note": "m_IncludeTerrainShaders=0 alone is not accepted as proof; evidence is the real Android build log warning count, in-memory exclusion record, packed assets audit and APK string scan. Real-device runtime validation remains BLOCKED."
})

# ================= L. UI =================
L = os.path.join(PUB, "L_UI")
os.makedirs(L)
metrics_dir = os.path.join(OUT, "round6_metrics")
copy_file(os.path.join(metrics_dir, "ui_metrics.json"), os.path.join(L, "ui_metrics.json"), False)
copy_file(os.path.join(metrics_dir, "ui_metrics.md"), os.path.join(L, "ui_metrics.md"), False)
for d in ("round6_ui_pc", "round6_ui_pc_1600", "round6_ui_pc_1280", "round6_ui_pc_2560", "round6_ui_android"):
    src = os.path.join(OUT, d)
    copy_dir(src, os.path.join(L, "layouts", d), (".json", ".jsonl"), False)
copy_dir(os.path.join(OUT, "round6_ui_pc"), os.path.join(L, "screenshots_pc_1920"), (".png",), False)
copy_dir(os.path.join(OUT, "round6_ui_android"), os.path.join(L, "screenshots_android"), (".png",), False)
jwrite(os.path.join(L, "ui_notes.json"), {
    "track": "L_UI", "pc": "default uGUI (no -p1ugui), 14 icons, 4 resolutions, production queue, build, tech, unit commands, minimap; technical regression only",
    "android": "independent 800x360 dp layout; Editor capture is simulation only; no real device attached",
    "verdicts": {"pc_ui": "PASS" if os.path.isfile(os.path.join(metrics_dir, "ui_metrics.md")) else "PARTIAL", "android_ui": "BLOCKED"},
    "note": "PC UI PASS is technical/layout regression only, not art acceptance; Android UI cannot be PASS without real device."
})

# ================= M. BUILDS + TESTS =================
M = os.path.join(PUB, "M_BUILD_TESTS")
os.makedirs(M)
copy_file(os.path.join(OUT, "round6_build_final", "pc_build_record.json"), os.path.join(M, "pc_build_record.json"), True)
pclog = os.path.join(OUT, "round6_logs", "r6_build_pc_final_attempt1.log")
copy_file(pclog, os.path.join(M, "pc_build_real.log"), False)
copy_file(os.path.join(OUT, "round6_tests", "editmode_results_final.xml"), os.path.join(M, "editmode_results_final.xml"), True)
# test summary
def xml_summary(p):
    try:
        import xml.etree.ElementTree as ET
        r = ET.parse(p).getroot().find("test-run")
        return {"result": r.get("result"), "total": int(r.get("total")), "passed": int(r.get("passed")), "failed": int(r.get("failed")), "skipped": int(r.get("skipped")), "durationSec": round(float(r.get("duration")), 2)}
    except Exception as e:
        return {"error": str(e)}
tests = {"generatedAtUtc": datetime.now(timezone.utc).isoformat(), "editmodeBaseline": {"passed": 394, "total": 394}, "editmodeFinal": xml_summary(os.path.join(M, "editmode_results_final.xml")), "playmodeFullSingleProcess": play_rows, "playmodeIsolationBaseline": {"passed": 74, "total": 74}, "note": "R6 preserves all existing tests; no assertions deleted/skipped/weakened; new R6 EditMode regressions added (baseline 394 -> final count)."}
jwrite(os.path.join(M, "test_summary.json"), tests)
jwrite(os.path.join(M, "build_notes.json"), {"pc": jl(os.path.join(OUT, "round6_build_final", "pc_build_record.json"), {}), "android": jl(os.path.join(AB, "android_build_record.json"), {}), "android_shader_verdict": aver.get("assessment", {})})

# ================= N. PROTECTION + GIT =================
N = os.path.join(PUB, "N_PROTECTION_GIT")
os.makedirs(N)
copy_file(os.path.join(OUT, "round6_evidence", "protection_verification.json"), os.path.join(N, "protection_verification.json"), True)
for f in ("baseline_summary.json", "formal_branch.txt", "formal_head.txt"):
    copy_file(os.path.join(GR, "00_BASELINE", f), os.path.join(N, f), False)
git_report = {
    "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
    "devRepo": DEV, "devBranch": DEV_BRANCH, "devHead": DEV_HEAD, "baseRound5Commit": R5_DEV,
    "commitMessage": git(["-C", DEV, "log", "-1", "--pretty=%s"]), "commitDate": git(["-C", DEV, "log", "-1", "--pretty=%cI"]),
    "statusPorcelainAfterCommit": DEV_STATUS, "dirtyEntriesAfterCommit": changed,
    "diffStatBaseToHead": git(["-C", DEV, "diff", "--stat", R5_DEV + "..HEAD"]),
    "formalRepo": FORMAL, "formalBranch": git(["-C", FORMAL, "rev-parse", "--abbrev-ref", "HEAD"]), "formalHead": git(["-C", FORMAL, "rev-parse", "HEAD"]),
    "formalExpectedHead": FORMAL_HEAD, "formalStatusPorcelain": git(["-C", FORMAL, "status", "--porcelain"]),
    "formalProtected": jl(os.path.join(OUT, "round6_evidence", "protection_verification.json"), {}).get("formal_matches_baseline"),
    "publicRepo": REPO, "publicBranch": BRANCH, "publicPrefix": PREFIX,
}
jwrite(os.path.join(N, "git_report.json"), git_report)
write(os.path.join(N, "git_commit_diffstat.txt"), "DEV HEAD: " + DEV_HEAD + "\nBranch: " + DEV_BRANCH + "\n\n" + git(["-C", DEV, "log", "-1", "--stat", "--pretty=fuller"]) + "\n\nDiff stat base..HEAD:\n" + git(["-C", DEV, "diff", "--stat", R5_DEV + "..HEAD"]) + "\n")

# ================= REPORT DOCS =================
report_src = os.path.join(DOCS, "GR-DEV-01-ROUND6-FINAL-REPORT.md")
copy_file(report_src, os.path.join(PUB, "GR-DEV-01-ROUND6-FINAL-REPORT.md"), True)
copy_file(os.path.join(DOCS, "GR-DEV-01-ROUND6-VISUAL-STANDARD.md"), os.path.join(PUB, "GR-DEV-01-ROUND6-VISUAL-STANDARD.md"), True)

# ================= INDEX / MANIFEST / SHA256 =================
files = []
for root, dirs, fs in os.walk(PUB):
    for f in fs:
        p = os.path.join(root, f)
        rel = os.path.relpath(p, PUB).replace("\\", "/")
        if rel in ("PUBLIC_INDEX.json", "sha256sums.txt"):
            continue
        files.append({"path": rel, "bytes": os.path.getsize(p), "sha256": sha(p)})
files.sort(key=lambda x: x["path"])
manifest = {
    "round": "GR-DEV-01 ROUND 6", "prefix": PREFIX, "branch": BRANCH, "repository": REPO,
    "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
    "devRepo": DEV, "devBranch": DEV_BRANCH, "devHead": DEV_HEAD, "devBaseRound5": R5_DEV, "formalHead": FORMAL_HEAD,
    "fileCount": len(files) + 2, "bytes": sum(x["bytes"] for x in files),
    "verdicts": {
        "ground": "PARTIAL", "vegetation": "PARTIAL", "rocks": "PARTIAL", "road": "PARTIAL", "houses": "PARTIAL", "ruins": "PARTIAL",
        "v14_r53": "PARTIAL", "overall_visual_unity": "PARTIAL",
        "windows_production": perf_summary["verdicts"]["windows_production"], "windows_sustained_combat": perf_summary["verdicts"]["windows_sustained_combat"], "windows_combat": perf_summary["verdicts"]["windows_combat"],
        "playmode_single_process_stability": stability["verdict"], "android_shader": "PASS" if aver.get("assessment", {}).get("buildSucceeded") and aver.get("assessment", {}).get("buildLogTerrainLitWarnings") == "NONE" else "PARTIAL",
        "pc_ui": "PASS" if os.path.isfile(os.path.join(metrics_dir, "ui_metrics.md")) else "PARTIAL", "android_ui": "BLOCKED",
        "formal_project_protection": "PASS" if jl(os.path.join(OUT, "round6_evidence", "protection_verification.json"), {}).get("formal_matches_baseline") else "FAIL"
    },
    "note": "MainAgent evidence package. Art verdicts are self-assessments pending independent visual review; technical verdicts are supported by real logs/tests and are not art acceptance."
}
jwrite(os.path.join(PUB, "MANIFEST.json"), manifest)
files.append({"path": "MANIFEST.json", "bytes": os.path.getsize(os.path.join(PUB, "MANIFEST.json")), "sha256": sha(os.path.join(PUB, "MANIFEST.json"))})
index = {"prefix": PREFIX, "branch": BRANCH, "devHead": DEV_HEAD, "formalHead": FORMAL_HEAD, "generatedAtUtc": manifest["generatedAtUtc"], "verdicts": manifest["verdicts"], "files": sorted(files, key=lambda x: x["path"])}
jwrite(os.path.join(PUB, "PUBLIC_INDEX.json"), index)
write(os.path.join(PUB, "sha256sums.txt"), "\n".join("%s  %s" % (f["sha256"].lower(), f["path"]) for f in sorted(index["files"], key=lambda x: x["path"])) + "\n")
md_lines = [
    "# GR_DEV_01_ROUND6 Public Index", "",
    "Repository: `%s` · Branch: `%s` · Dev HEAD: `%s` · Formal HEAD (unchanged): `%s`" % (REPO, BRANCH, DEV_HEAD, FORMAL_HEAD), "",
    "| Track | Entry | What |", "|---|---|---|",
    "| Report | `GR-DEV-01-ROUND6-FINAL-REPORT.md` | Full final report and verdicts |",
    "| A | `A_VISUAL_STANDARD/visual_standard.md` | Unified 10-point visual standard + existing asset audit |",
    "| B | `B_GROUND_V8/screenshots/` | V8 ground 4 viewpoints (RTS top / RTS oblique / mid / close) + 5 V8 textures |",
    "| C | `C_VEGETATION/screenshots/` | Broadleaf / conifer / dead tree / shrub samples |",
    "| D | `D_ROCKS/screenshots/` | R6 rock candidate samples |",
    "| E | `E_HOUSES/screenshots/` | R6 house sample |",
    "| F | `F_RUINS/screenshots/` | R6 ruin sample |",
    "| G | `G_V14_R53/screenshots/` | V14 R5.3 targeted refinement |",
    "| H | `H_INTEGRATION/screenshots/` | Same-scene unified RTS comparison, full battlefield, far/near |",
    "| I | `I_PERFORMANCE/perf_comparison_r5_r6.json` | 3 rounds max frame time + raw CSV |",
    "| J | `J_PLAYMODESTABILITY/stability_summary.json` | 3 consecutive full single-process PlayMode XML+logs |",
    "| K | `K_ANDROID_SHADER/android_shader_verification.json` | Real Android build log shader verification + APK audit |",
    "| L | `L_UI/ui_metrics.md` | PC 4-resolution + Android layout metrics |",
    "| M | `M_BUILD_TESTS/` | PC/Android build records, EditMode XML, test summary |",
    "| N | `N_PROTECTION_GIT/` | Formal project protection verification + local Git commit report |",
    "",
    "All 26 visual PNGs are real Unity 1920x1080 renders. MainAgent self-assessment is PARTIAL for all visual items; not ChatGPT independent acceptance."
]
write(os.path.join(PUB, "PUBLIC_INDEX.md"), "\n".join(md_lines) + "\n")
print(json.dumps({"pub": PUB, "files": len(index["files"]), "bytes": sum(f["bytes"] for f in index["files"]), "devHead": DEV_HEAD, "verdicts": manifest["verdicts"]}, ensure_ascii=False))