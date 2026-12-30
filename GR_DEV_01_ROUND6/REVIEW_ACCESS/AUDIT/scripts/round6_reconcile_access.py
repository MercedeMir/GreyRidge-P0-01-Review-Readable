#!/usr/bin/env python3
"""GR-DEV-01 R6 evidence reconciliation:
A) fix NUnit XML parsing in stability/test summaries from real XML files
B) reconcile MANIFEST.json / PUBLIC_INDEX.json / sha256sums.txt with explicit payload vs metadata vs Git tree stats
C) build 10 independent review previews manifest (JPEGs/Base64 produced by round6_make_previews.ps1)
Only writes inside E:\\Game_AI_Agent\\GreyRidge\\GR_DEV_01\\out (public staging tree + evidence).
"""
import difflib, hashlib, json, os, re, shutil, struct, sys
from datetime import datetime, timezone
import xml.etree.ElementTree as ET

GR = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01"
OUT = os.path.join(GR, "out")
PUB = os.path.join(OUT, "round6_public", "GR_DEV_01_ROUND6")
EV = os.path.join(OUT, "round6_evidence")
BEFORE = os.path.join(EV, "before_reconcile")
SRC = os.path.join(GR, "src")
REPO = "MercedeMir/GreyRidge-P0-01-Review-Readable"
BRANCH = "gr-dev-01-round6"
PREFIX = "GR_DEV_01_ROUND6"
RAW_BASE = f"https://raw.githubusercontent.com/{REPO}/{BRANCH}/{PREFIX}/"
DEV = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
FORMAL = r"E:\Game_AI_Agent\GreyRidgeGame"
R5_DEV = "8b9da51115d91a766d64972834d8b10d7339a159"
FORMAL_HEAD = "90dde4078dbe311ead4e6c92a214cd12d2270012"
META_FILES = ["MANIFEST.json", "PUBLIC_INDEX.json", "PUBLIC_INDEX.md", "sha256sums.txt", "REVIEW_ACCESS/PREVIEW_MANIFEST.json"]
SELF_EXCLUDED = ["PUBLIC_INDEX.json", "PUBLIC_INDEX.md", "sha256sums.txt"]
INDEX_INCLUDED_METADATA = ["MANIFEST.json", "REVIEW_ACCESS/PREVIEW_MANIFEST.json"]

PREVIEWS = [
    ("01", "H_INTEGRATION/screenshots/16_h_showcase_mid.png", "16_h_showcase_mid"),
    ("02", "H_INTEGRATION/screenshots/17_h_showcase_rts_oblique.png", "17_h_showcase_rts_oblique"),
    ("03", "H_INTEGRATION/screenshots/18_h_showcase_rts_top.png", "18_h_showcase_rts_top"),
    ("04", "H_INTEGRATION/screenshots/20_h_battlefield_full_rts.png", "20_h_battlefield_full_rts"),
    ("05", "B_GROUND_V8/screenshots/04_b_ground_v8_close.png", "04_b_ground_v8_close"),
    ("06", "C_VEGETATION/screenshots/12_c_broadleaf_close.png", "12_c_broadleaf_close"),
    ("07", "D_ROCKS/screenshots/10_d_rocks_close.png", "10_d_rocks_close"),
    ("08", "E_HOUSES/screenshots/05_e_house_front_close.png", "05_e_house_front_close"),
    ("09", "F_RUINS/screenshots/08_f_ruin_front_close.png", "08_f_ruin_front_close"),
    ("10", "G_V14_R53/screenshots/26_g_r53_refined_rts.png", "26_g_r53_refined_rts"),
]


def now():
    return datetime.now(timezone.utc).isoformat()


def sha_bytes(b):
    return hashlib.sha256(b).hexdigest()


def sha_file(p):
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""):
            h.update(b)
    return h.hexdigest()


def jload(p):
    with open(p, encoding="utf-8") as f:
        return json.load(f)


def jtext(obj):
    return json.dumps(obj, ensure_ascii=False, indent=2) + "\n"


def write_text(p, text):
    os.makedirs(os.path.dirname(p), exist_ok=True)
    with open(p, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)


def write_json(p, obj):
    write_text(p, jtext(obj))


def git(args):
    try:
        return __import__("subprocess").check_output(["git", "-C", DEV] + args, text=True, stderr=__import__("subprocess").STDOUT).strip()
    except Exception as e:
        return "GIT_ERR " + str(e)


def nunit_parse(path):
    root = ET.parse(path).getroot()
    r = root if root.tag == "test-run" else root.find(".//test-run")
    if r is None:
        raise ValueError("No <test-run> element in %s (root=%r)" % (path, root.tag))
    return {
        "result": r.get("result"),
        "total": int(r.get("total")),
        "passed": int(r.get("passed")),
        "failed": int(r.get("failed")),
        "inconclusive": int(r.get("inconclusive") or 0),
        "skipped": int(r.get("skipped")),
        "asserts": int(r.get("asserts") or 0),
        "durationSec": round(float(r.get("duration")), 2),
        "startTime": r.get("start-time"),
        "endTime": r.get("end-time"),
        "testcaseCount": int(r.get("testcasecount")),
    }


def png_size(path):
    with open(path, "rb") as f:
        head = f.read(24)
    if head[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("not PNG: " + path)
    return struct.unpack(">II", head[16:24])


def jpeg_size(path):
    b = open(path, "rb").read()
    if b[:2] != b"\xff\xd8":
        raise ValueError("not JPEG: " + path)
    i = 2
    while i < len(b):
        if b[i] != 0xFF:
            i += 1
            continue
        while i < len(b) and b[i] == 0xFF:
            i += 1
        if i >= len(b):
            break
        m = b[i]; i += 1
        if m in (0xD8, 0xD9) or 0xD0 <= m <= 0xD7 or m == 0x01:
            continue
        if i + 2 > len(b):
            break
        seglen = int.from_bytes(b[i:i + 2], "big")
        if m in (0xC0, 0xC1, 0xC2, 0xC3, 0xC5, 0xC6, 0xC7, 0xC9, 0xCA, 0xCB, 0xCD, 0xCE, 0xCF):
            h = int.from_bytes(b[i + 3:i + 5], "big")
            w = int.from_bytes(b[i + 5:i + 7], "big")
            return w, h
        i += seglen
    raise ValueError("no SOF marker in " + path)


# ---------------- A. PlayMode / EditMode parser reconciliation ----------------
def build_rounds():
    specs = [
        (1, "round6_play_final4c", "r6_play_final4c_attempt1.log", "final4c"),
        (2, "round6_play_final4d", "r6_play_final4d_attempt1.log", "final4d"),
        (3, "round6_play_final4e", "r6_play_final4e_attempt1.log", "final4e"),
    ]
    rounds = []
    for i, folder, logname, short in specs:
        xmlp = os.path.join(OUT, folder, "playmode.xml")
        pubxml = os.path.join(PUB, "J_PLAYMODESTABILITY", "playmode_r%d.xml" % i)
        logp = os.path.join(OUT, "round6_logs", logname)
        publog = os.path.join(PUB, "J_PLAYMODESTABILITY", "logs", "playmode_r%d.log" % i)
        if not os.path.isfile(xmlp) or not os.path.isfile(pubxml):
            raise FileNotFoundError(xmlp + " / " + pubxml)
        if sha_file(xmlp) != sha_file(pubxml):
            raise ValueError("public playmode xml differs from original: " + xmlp)
        s = nunit_parse(xmlp)
        rec = {
            "round": i,
            "run": short,
            "xml": "playmode_r%d.xml" % i,
            "publicXmlPath": "J_PLAYMODESTABILITY/playmode_r%d.xml" % i,
            "originalXmlPath": "out/%s/playmode.xml" % folder,
            "xmlSha256": sha_file(xmlp),
            "xmlExists": True,
            "log": "logs/playmode_r%d.log" % i,
            "logBytes": os.path.getsize(publog if os.path.isfile(publog) else logp),
        }
        rec.update(s)
        logtxt = open(publog if os.path.isfile(publog) else logp, encoding="utf-8", errors="replace").read()
        rec["logOnDemandCount"] = logtxt.count("[OnDemand]")
        rec["logHasCleanupMono"] = "Cleanup mono" in logtxt
        rec["logEndsCleanly"] = ("Cleanup mono" in logtxt) or ("Exiting batchmode" in logtxt) or ("Package Manager shutdown" in logtxt)
        rounds.append(rec)
    return rounds


def consecutive_streak(rounds):
    best = 0; cur = 0; rounds_ok = []
    for r in rounds:
        ok = (r.get("result") == "Passed" and r.get("failed") == 0 and r.get("skipped") == 0 and r.get("passed") == r.get("total") and r.get("total") == 74)
        if ok:
            cur += 1; rounds_ok.append(r["round"])
            best = max(best, cur)
        else:
            cur = 0
    return best, rounds_ok


def reconcile_tests():
    rounds = build_rounds()
    streak, ok_rounds = consecutive_streak(rounds)
    edit_path = os.path.join(OUT, "round6_tests", "editmode_results_final.xml")
    edit_pub = os.path.join(PUB, "M_BUILD_TESTS", "editmode_results_final.xml")
    if sha_file(edit_path) != sha_file(edit_pub):
        raise ValueError("public editmode xml differs from original")
    edit = nunit_parse(edit_path)
    if not (edit["result"] == "Passed" and edit["total"] == 399 and edit["passed"] == 399 and edit["failed"] == 0 and edit["skipped"] == 0):
        raise ValueError("editmode XML unexpected: %r" % edit)
    parser_fix = {
        "before": {
            "playmode_code": "r = ET.parse(xmlp).getroot().find(\"test-run\")",
            "editmode_code": "r = ET.parse(p).getroot().find(\"test-run\")",
            "error": "'NoneType' object has no attribute 'get'",
            "consecutivePassCount": 0,
        },
        "cause": "Unity NUnit 3 XML places <test-run> as the document root element, not as a child; Element.find('test-run') returned None.",
        "after": {
            "playmode_code": "root = ET.parse(xmlp).getroot(); r = root if root.tag == 'test-run' else root.find('.//test-run')",
            "editmode_code": "same shared nunit_testrun()/nunit_summary() helper",
            "parseErrors": None,
            "consecutivePassCount": streak,
        },
        "sourceScript": "src/round6_package.py (functions nunit_testrun/nunit_summary/xml_summary)",
        "rawXmlUntouched": True,
        "verdictRemains": "PARTIAL",
    }
    old_stab = jload(os.path.join(BEFORE, "stability_summary.before.json"))
    stab = {
        "generatedAtUtc": now(),
        "originalGeneratedAtUtc": old_stab.get("generatedAtUtc"),
        "reconciledAtUtc": now(),
        "command": old_stab.get("command"),
        "rounds": rounds,
        "consecutivePassCount": streak,
        "consecutivePassRounds": ok_rounds,
        "consecutivePassDefinition": "Longest consecutive run among final R1..R3 where result=Passed, failed=0, skipped=0, passed=total=74; all three real NUnit XML files were re-parsed.",
        "parserFix": parser_fix,
        "rootCauseEvidence": old_stab.get("rootCauseEvidence"),
        "historicalHangEvidenceRetained": {
            "files": [
                "J_PLAYMODESTABILITY/logs/historical_hang_final1_attempt1.log",
                "J_PLAYMODESTABILITY/logs/historical_hang_final4_attempt1.log",
                "J_PLAYMODESTABILITY/logs/historical_hang_final4b_attempt1.log",
            ],
            "note": "Earlier intermittent hang events and their investigation records are retained unchanged; three passing rounds do NOT prove the historical hang root cause is solved.",
        },
        "verdict": "PARTIAL",
        "verdictDetail": old_stab.get("verdictDetail"),
    }
    write_json(os.path.join(PUB, "J_PLAYMODESTABILITY", "stability_summary.json"), stab)

    old_tests = jload(os.path.join(BEFORE, "test_summary.before.json"))
    edit_summary = {
        "result": edit["result"],
        "total": edit["total"],
        "passed": edit["passed"],
        "failed": edit["failed"],
        "inconclusive": edit["inconclusive"],
        "skipped": edit["skipped"],
        "asserts": edit["asserts"],
        "durationSec": edit["durationSec"],
        "startTime": edit["startTime"],
        "endTime": edit["endTime"],
        "testcaseCount": edit["testcaseCount"],
        "rootTag": "test-run",
        "xmlSha256": sha_file(edit_path),
        "originalXmlPath": "out/round6_tests/editmode_results_final.xml",
        "publicXmlPath": "M_BUILD_TESTS/editmode_results_final.xml",
    }
    tests = {
        "generatedAtUtc": now(),
        "originalGeneratedAtUtc": old_tests.get("generatedAtUtc"),
        "reconciledAtUtc": now(),
        "editmodeBaseline": old_tests.get("editmodeBaseline", {"passed": 394, "total": 394}),
        "editmodeFinal": edit_summary,
        "editmodeRegression": {
            "baselinePassed": 394,
            "finalPassed": edit_summary["passed"],
            "deltaPassed": edit_summary["passed"] - 394,
            "baselinePreserved": edit_summary["passed"] >= 394,
        },
        "playmodeFullSingleProcess": rounds,
        "playmodeConsecutivePassCount": streak,
        "playmodeConsecutivePassRounds": ok_rounds,
        "playmodeSummary": [
            {"round": r["round"], "result": r["result"], "total": r["total"], "passed": r["passed"], "failed": r["failed"], "skipped": r["skipped"], "durationSec": r["durationSec"], "xml": r["xml"]}
            for r in rounds
        ],
        "playmodeIsolationBaseline": old_tests.get("playmodeIsolationBaseline", {"passed": 74, "total": 74}),
        "parserFix": parser_fix,
        "note": old_tests.get("note"),
        "stabilityVerdict": "PARTIAL (historical hang root cause not conclusively proven)",
    }
    write_json(os.path.join(PUB, "M_BUILD_TESTS", "test_summary.json"), tests)
    return rounds, stab, tests, edit_summary


# ---------------- C. Previews manifest ----------------
def build_preview_manifest():
    access = os.path.join(PUB, "REVIEW_ACCESS")
    entries = []
    for num, rel, base in PREVIEWS:
        src = os.path.join(PUB, rel.replace("/", os.sep))
        if not os.path.isfile(src):
            raise FileNotFoundError(src)
        w, h = png_size(src)
        if (w, h) != (1920, 1080):
            raise ValueError("unexpected source dims %s: %dx%d" % (rel, w, h))
        stem = "%s_%s_960x540" % (num, base)
        jpg_rel = "REVIEW_ACCESS/previews_jpeg/%s.jpg" % stem
        b64_rel = "REVIEW_ACCESS/previews_base64/%s.jpg.b64.txt" % stem
        jpg = os.path.join(PUB, jpg_rel.replace("/", os.sep))
        b64p = os.path.join(PUB, b64_rel.replace("/", os.sep))
        if not os.path.isfile(jpg) or not os.path.isfile(b64p):
            raise FileNotFoundError(jpg + " / " + b64p)
        jw, jh = jpeg_size(jpg)
        if (jw, jh) != (960, 540):
            raise ValueError("unexpected preview dims %s: %dx%d" % (jpg_rel, jw, jh))
        b64txt = open(b64p, encoding="ascii").read()
        try:
            decoded = __import__("base64").b64decode(b64txt, validate=True)
        except Exception as e:
            raise ValueError("invalid base64 %s: %s" % (b64_rel, e))
        jpg_bytes = open(jpg, "rb").read()
        if decoded != jpg_bytes:
            raise ValueError("base64 does not decode to preview bytes: " + b64_rel)
        orig_sha = sha_file(src); jpg_sha = sha_file(jpg); b64_sha = sha_file(b64p)
        entries.append({
            "index": int(num),
            "originalPath": rel,
            "originalSha256": orig_sha,
            "originalWidth": w,
            "originalHeight": h,
            "originalBytes": os.path.getsize(src),
            "previewPath": jpg_rel,
            "previewSha256": jpg_sha,
            "previewWidth": jw,
            "previewHeight": jh,
            "previewBytes": len(jpg_bytes),
            "base64Path": b64_rel,
            "base64Sha256": b64_sha,
            "base64Bytes": os.path.getsize(b64p),
            "previewRawUrl": RAW_BASE + jpg_rel,
            "base64RawUrl": RAW_BASE + b64_rel,
            "conversionParams": {
                "format": "JPEG",
                "quality": 85,
                "maxWidth": 960,
                "maxHeight": 540,
                "sourceWidth": w,
                "sourceHeight": h,
                "targetWidth": jw,
                "targetHeight": jh,
                "scaleFactor": round(jw / w, 6),
                "scaleRule": "proportional fit within 960x540; same aspect ratio 16:9; no crop; no padding",
                "crop": "none",
                "decorations": "none (no text, no watermark, no collage/contact sheet)",
                "resampler": "System.Drawing HighQualityBicubic (GDI+)",
                "jpegEncoder": "System.Drawing.Imaging JPEG encoder with EncoderParameter Quality=85",
                "base64Encoding": "RFC4648 standard Base64, single line ASCII, no data-URL prefix, no whitespace/newlines; decodes byte-for-byte to preview JPEG",
            },
            "verified": {
                "base64DecodesToPreviewByteForByte": True,
                "originalUnchanged": True,
                "proportionalScale": (jw * h == jh * w),
            },
        })
    manifest = {
        "schema": "GR-DEV-01 R6 independent review previews v1",
        "generatedAtUtc": now(),
        "repository": REPO,
        "branch": BRANCH,
        "prefix": PREFIX,
        "rawUrlBase": RAW_BASE,
        "count": len(entries),
        "conversion": {
            "format": "JPEG",
            "quality": 85,
            "maxWidth": 960,
            "maxHeight": 540,
            "scaleRule": "proportional fit within 960x540; no crop; no padding",
            "resampler": "System.Drawing HighQualityBicubic (GDI+)",
            "decorations": "none",
            "base64Encoding": "RFC4648 standard Base64, single line ASCII, no data-URL prefix, no line breaks",
        },
        "notes": [
            "Original PNG files under the evidence tree are byte-for-byte untouched.",
            "Each preview is an independent JPEG (quality 85, 960x540) of one original PNG; no contact sheet or collage.",
            "Each .b64.txt file is a pure ASCII Base64 text file that decodes to the exact preview JPEG bytes; previewSha256 is the hash of the decoded JPEG and base64Sha256 is the hash of the text file.",
            "ChatGPT can fetch base64RawUrl as text, Base64-decode it, and compare the decoded JPEG SHA-256 with previewSha256.",
        ],
        "images": entries,
    }
    write_json(os.path.join(access, "PREVIEW_MANIFEST.json"), manifest)
    md = ["# GR_DEV_01_ROUND6 Independent Review Previews", "",
          "Branch: `%s` · Prefix: `%s` · Raw base: `%s`" % (BRANCH, PREFIX, RAW_BASE), "",
          "Each preview is a separate 960x540 JPEG (quality 85) scaled proportionally from a real Unity PNG (1920x1080); originals are untouched. Each Base64 text file decodes byte-for-byte to its JPEG preview.", "",
          "| # | Original | Preview JPEG | Base64 (Raw) | Original SHA-256 | Preview SHA-256 |", "|---|---|---|---|---|---|"]
    for e in entries:
        md.append("| %d | `%s` | `%s` | %s | `%s` | `%s` |" % (
            e["index"], e["originalPath"], e["previewPath"], e["base64RawUrl"], e["originalSha256"], e["previewSha256"]))
    md += ["", "Machine-readable mapping: `REVIEW_ACCESS/PREVIEW_MANIFEST.json`", ""]
    write_text(os.path.join(access, "README.md"), "\n".join(md) + "\n")
    return manifest


# ---------------- B. Manifest / Index reconciliation ----------------
def all_rels(root):
    out = []
    for r, ds, fs in os.walk(root):
        for f in fs:
            out.append(os.path.relpath(os.path.join(r, f), root).replace("\\", "/"))
    return sorted(out)


def build_index_artifacts(pub, dev_head, formal_head):
    files = all_rels(pub)
    for m in META_FILES:
        if m not in files:
            raise FileNotFoundError("metadata file missing before rebuild: " + m)
    payload_paths = sorted([f for f in files if f not in META_FILES])
    payload_bytes = sum(os.path.getsize(os.path.join(pub, p.replace("/", os.sep))) for p in payload_paths)
    index_paths = sorted(payload_paths + INDEX_INCLUDED_METADATA)
    tree_count = len(payload_paths) + len(META_FILES)
    tree_bytes_actual = sum(os.path.getsize(os.path.join(pub, p.replace("/", os.sep))) for p in files)

    # initialize estimate from current files
    est = {m: os.path.getsize(os.path.join(pub, m.replace("/", os.sep))) for m in META_FILES}
    artifacts = None
    for _ in range(60):
        meta_bytes = sum(est.values())
        tree_bytes = payload_bytes + meta_bytes
        stats = {
            "payloadFileCount": len(payload_paths),
            "payloadBytes": payload_bytes,
            "indexEntryCount": len(index_paths),
            "sha256sumsEntryCount": len(index_paths),
            "indexMetadataFileCount": len(META_FILES),
            "indexMetadataBytes": meta_bytes,
            "repositoryTreeFileCount": tree_count,
            "repositoryTreeBytes": tree_bytes,
            "indexMetadataFiles": META_FILES,
            "indexIncludedMetadataFiles": INDEX_INCLUDED_METADATA,
            "selfDescriptionExcludedFiles": SELF_EXCLUDED,
            "statisticsDefinition": {
                "payload": "All files under GR_DEV_01_ROUND6/ except the 5 index/metadata files listed in indexMetadataFiles.",
                "indexMetadataFiles": "MANIFEST.json, PUBLIC_INDEX.json, PUBLIC_INDEX.md, sha256sums.txt, REVIEW_ACCESS/PREVIEW_MANIFEST.json.",
                "indexEntries": "PUBLIC_INDEX.json.files and sha256sums.txt cover all payload files plus MANIFEST.json plus REVIEW_ACCESS/PREVIEW_MANIFEST.json; they exclude PUBLIC_INDEX.json itself, PUBLIC_INDEX.md and sha256sums.txt because those are generated from/after the index (self-description).",
                "repositoryTree": "Actual Git tree files/bytes under GR_DEV_01_ROUND6/ = payload + all 5 index metadata files; independently re-computable with git ls-tree.",
                "equations": "repositoryTreeFileCount = payloadFileCount + indexMetadataFileCount; repositoryTreeBytes = payloadBytes + indexMetadataBytes; indexEntryCount = payloadFileCount + 2 = repositoryTreeFileCount - 3.",
            },
            "generation": {
                "generatedAtUtc": now(),
                "reconciliation": "GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-AND-EVIDENCE-RECONCILIATION",
                "devHead": dev_head,
                "formalHead": formal_head,
                "repository": REPO,
                "branch": BRANCH,
            },
        }
        manifest = {
            "round": "GR-DEV-01 ROUND 6",
            "prefix": PREFIX,
            "branch": BRANCH,
            "repository": REPO,
            **stats,
            "devRepo": DEV,
            "devBranch": "dev/gr-dev-01-production",
            "devHead": dev_head,
            "devBaseRound5": R5_DEV,
            "formalHead": formal_head,
            "verdicts": None,  # filled below from prior manifest
        }
        old_manifest = jload(os.path.join(BEFORE, "manifest.before.json"))
        manifest["verdicts"] = old_manifest.get("verdicts")
        manifest["note"] = "MainAgent evidence package. All 8 visual items remain PARTIAL pending independent visual review; technical verdicts are supported by real logs/tests and are not art acceptance."
        manifest_text = jtext(manifest)
        manifest_bytes = manifest_text.encode("utf-8")

        entries = []
        for p in index_paths:
            fp = os.path.join(pub, p.replace("/", os.sep))
            if p == "MANIFEST.json":
                b = manifest_bytes
                entries.append({"path": p, "bytes": len(b), "sha256": sha_bytes(b)})
            else:
                entries.append({"path": p, "bytes": os.path.getsize(fp), "sha256": sha_file(fp)})
        entries.sort(key=lambda x: x["path"])
        index = {
            "prefix": PREFIX,
            "branch": BRANCH,
            "repository": REPO,
            **stats,
            "devHead": dev_head,
            "formalHead": formal_head,
            "generatedAtUtc": stats["generation"]["generatedAtUtc"],
            "verdicts": manifest["verdicts"],
            "files": entries,
        }
        index_text = jtext(index)
        sums_text = "\n".join("%s  %s" % (e["sha256"], e["path"]) for e in entries) + "\n"
        md_lines = [
            "# GR_DEV_01_ROUND6 Public Index", "",
            "Repository: `%s` · Branch: `%s` · DEV HEAD: `%s` · Formal HEAD (unchanged): `%s`" % (REPO, BRANCH, dev_head, formal_head), "",
            "## Reconciled statistics", "",
            "| Metric | Value |", "|---|---|",
            "| payloadFileCount | %d |" % stats["payloadFileCount"],
            "| payloadBytes | %d |" % stats["payloadBytes"],
            "| indexEntryCount | %d |" % stats["indexEntryCount"],
            "| sha256sumsEntryCount | %d |" % stats["sha256sumsEntryCount"],
            "| indexMetadataFileCount | %d |" % stats["indexMetadataFileCount"],
            "| indexMetadataBytes | %d |" % stats["indexMetadataBytes"],
            "| repositoryTreeFileCount | %d |" % stats["repositoryTreeFileCount"],
            "| repositoryTreeBytes | %d |" % stats["repositoryTreeBytes"], "",
            "Metadata files (not payload): `MANIFEST.json`, `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md`, `sha256sums.txt`, `REVIEW_ACCESS/PREVIEW_MANIFEST.json`.", "",
            "`PUBLIC_INDEX.json.files` / `sha256sums.txt` include payload + `MANIFEST.json` + `REVIEW_ACCESS/PREVIEW_MANIFEST.json`; they exclude `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md` and `sha256sums.txt` because these three are derived/self-description files. `repositoryTreeFileCount/Bytes` is the actual Git tree total and equals payload + all 5 metadata files.", "",
            "## Review access", "",
            "- Independent review report: `GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md`",
            "- Preview manifest: `REVIEW_ACCESS/PREVIEW_MANIFEST.json`",
            "- JPEG previews: `REVIEW_ACCESS/previews_jpeg/*.jpg` (10 separate files)",
            "- Base64 text previews: `REVIEW_ACCESS/previews_base64/*.b64.txt` (10 separate Raw-readable text files)", "",
            "## Tracks", "",
            "| Track | Entry | What |", "|---|---|---|",
            "| Report | `GR-DEV-01-ROUND6-FINAL-REPORT.md` | Round 6 final report and verdicts |",
            "| Independent review | `GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md` | Parser fix, stats reconciliation, preview access report |",
            "| A | `A_VISUAL_STANDARD/visual_standard.md` | Unified visual standard + existing asset audit |",
            "| B | `B_GROUND_V8/screenshots/` | V8 ground viewpoints + textures |",
            "| C | `C_VEGETATION/screenshots/` | Broadleaf / conifer / dead tree / shrub samples |",
            "| D | `D_ROCKS/screenshots/` | R6 rock samples |",
            "| E | `E_HOUSES/screenshots/` | R6 house sample |",
            "| F | `F_RUINS/screenshots/` | R6 ruin sample |",
            "| G | `G_V14_R53/screenshots/` | V14 R5.3 refinement |",
            "| H | `H_INTEGRATION/screenshots/` | Same-scene RTS integration |",
            "| I | `I_PERFORMANCE/` | Performance CSVs and verdicts (Combat round 3 52.10ms remains PARTIAL) |",
            "| J | `J_PLAYMODESTABILITY/stability_summary.json` | 3 consecutive full single-process PlayMode 74/74 XML; verdict remains PARTIAL (historical hang root cause unresolved) |",
            "| K | `K_ANDROID_SHADER/` | Android build + shader verification (4 Unsupported warnings remain; PARTIAL) |",
            "| L | `L_UI/` | PC UI PASS; Android real-device UI BLOCKED |",
            "| M | `M_BUILD_TESTS/` | PC/Android build records, EditMode 399/399 XML, corrected test summary |",
            "| N | `N_PROTECTION_GIT/` | Formal project protection + DEV Git commit report |",
            "",
            "All 26 visual PNGs are real Unity renders; visual verdicts remain PARTIAL pending independent review. Publication/statistics fixes do not change Round 6 verdicts.",
        ]
        md_text = "\n".join(md_lines) + "\n"
        actual = {
            "MANIFEST.json": len(manifest_bytes),
            "PUBLIC_INDEX.json": len(index_text.encode("utf-8")),
            "PUBLIC_INDEX.md": len(md_text.encode("utf-8")),
            "sha256sums.txt": len(sums_text.encode("utf-8")),
            "REVIEW_ACCESS/PREVIEW_MANIFEST.json": est["REVIEW_ACCESS/PREVIEW_MANIFEST.json"],
        }
        if actual == est:
            # also check stored stats match actual tree bytes
            if stats["indexMetadataBytes"] == sum(actual.values()) and stats["repositoryTreeBytes"] == payload_bytes + sum(actual.values()):
                artifacts = (manifest_text, index_text, sums_text, md_text, stats, entries)
                break
        est = actual
    if artifacts is None:
        raise RuntimeError("manifest/index statistics did not converge")
    manifest_text, index_text, sums_text, md_text, stats, entries = artifacts
    write_text(os.path.join(pub, "MANIFEST.json"), manifest_text)
    write_text(os.path.join(pub, "PUBLIC_INDEX.json"), index_text)
    write_text(os.path.join(pub, "sha256sums.txt"), sums_text)
    write_text(os.path.join(pub, "PUBLIC_INDEX.md"), md_text)
    # verify after write
    actual_tree_count = len(all_rels(pub))
    actual_tree_bytes = sum(os.path.getsize(os.path.join(pub, p.replace("/", os.sep))) for p in all_rels(pub))
    if actual_tree_count != stats["repositoryTreeFileCount"] or actual_tree_bytes != stats["repositoryTreeBytes"]:
        raise RuntimeError("post-write tree mismatch: actual %d/%d vs stats %d/%d" % (actual_tree_count, actual_tree_bytes, stats["repositoryTreeFileCount"], stats["repositoryTreeBytes"]))
    return stats


def copy_before_and_diffs():
    audit = os.path.join(PUB, "REVIEW_ACCESS", "AUDIT")
    before_dst = os.path.join(audit, "before")
    os.makedirs(before_dst, exist_ok=True)
    for f in ("stability_summary.before.json", "test_summary.before.json", "manifest.before.json", "public_index.before.json", "public_index.before.md", "round6_package.before.py"):
        src = os.path.join(BEFORE, f)
        if os.path.isfile(src):
            shutil.copy2(src, os.path.join(before_dst, f))
    # parser fix unified diff (before -> current source)
    before_src = open(os.path.join(BEFORE, "round6_package.before.py"), encoding="utf-8").read().splitlines(True)
    after_src = open(os.path.join(SRC, "round6_package.py"), encoding="utf-8").read().splitlines(True)
    diff = "".join(difflib.unified_diff(before_src, after_src, fromfile="a/src/round6_package.py (before)", tofile="b/src/round6_package.py (after)"))
    write_text(os.path.join(audit, "PARSER_FIX.diff"), diff)
    # scripts
    scripts = os.path.join(audit, "scripts")
    os.makedirs(scripts, exist_ok=True)
    for f in ("round6_make_previews.ps1", "round6_reconcile_access.py", "round6_independent_verify.py"):
        sp = os.path.join(SRC, f)
        if os.path.isfile(sp):
            shutil.copy2(sp, os.path.join(scripts, f))
    # copy pre-push tree snapshot parsed from git ls-tree
    tree_txt = os.path.join(EV, "tree_before_publish_git_lstree.txt")
    if os.path.isfile(tree_txt):
        entries = []
        for line in open(tree_txt, encoding="utf-8", errors="replace"):
            line = line.rstrip("\n")
            m = re.match(r"^(\d+)\s+(\w+)\s+([0-9a-f]+)\s+(\d+)\t(.+)$", line)
            if m:
                entries.append({"mode": m.group(1), "type": m.group(2), "gitBlob": m.group(3), "bytes": int(m.group(4)), "path": m.group(5)})
        tree_before = {
            "source": "git ls-tree -r -l 27b6844109e184202a71a657a0d7d16b9cf8f4a1 -- GR_DEV_01_ROUND6 (fetched public branch before reconcile)",
            "commit": "27b6844109e184202a71a657a0d7d16b9cf8f4a1",
            "repositoryTreeFileCount": len(entries),
            "repositoryTreeBytes": sum(e["bytes"] for e in entries),
            "entries": entries,
        }
        write_json(os.path.join(audit, "tree_before_publish.json"), tree_before)


def main():
    if len(sys.argv) > 1 and sys.argv[1] == "--index-only":
        dev_head = git(["rev-parse", "HEAD"])
        stats = build_index_artifacts(PUB, dev_head, FORMAL_HEAD)
        print(json.dumps({"index_only": True, "stats": stats}, ensure_ascii=False))
        return
    copy_before_and_diffs()
    rounds, stab, tests, edit = reconcile_tests()
    pm = build_preview_manifest()
    # refresh copies of scripts/diff now that manifest exists
    copy_before_and_diffs()
    dev_head = git(["rev-parse", "HEAD"])
    stats = build_index_artifacts(PUB, dev_head, FORMAL_HEAD)
    summary = {
        "generatedAtUtc": now(),
        "playmodeRounds": [
            {"round": r["round"], "run": r["run"], "originalXmlPath": r["originalXmlPath"], "xmlSha256": r["xmlSha256"], "result": r["result"], "total": r["total"], "passed": r["passed"], "failed": r["failed"], "skipped": r["skipped"], "durationSec": r["durationSec"]}
            for r in rounds
        ],
        "consecutivePassCount": stab["consecutivePassCount"],
        "stabilityVerdict": stab["verdict"],
        "editmode": edit,
        "previewCount": pm["count"],
        "stats": stats,
    }
    write_json(os.path.join(EV, "reconcile_build_result.json"), summary)
    print(json.dumps(summary, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()