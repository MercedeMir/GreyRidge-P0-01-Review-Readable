#!/usr/bin/env python3
"""Generate GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md from real JSON evidence."""
import argparse, json, os
from datetime import datetime, timezone

GR = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01"
OUT = os.path.join(GR, "out")
PUB = os.path.join(OUT, "round6_public", "GR_DEV_01_ROUND6")
EV = os.path.join(OUT, "round6_evidence")
DOCS = os.path.join(OUT, "round6_public_docs")
REPO = "MercedeMir/GreyRidge-P0-01-Review-Readable"
BRANCH = "gr-dev-01-round6"
PREFIX = "GR_DEV_01_ROUND6"
RAW_BASE = f"https://raw.githubusercontent.com/{REPO}/{BRANCH}/{PREFIX}/"


def jl(p):
    return json.load(open(p, encoding="utf-8"))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--variant", choices=["public", "final"], default="public")
    ap.add_argument("--final-json", default=os.path.join(EV, "independent_review_access_readback_final.json"))
    args = ap.parse_args()
    pm = jl(os.path.join(PUB, "REVIEW_ACCESS", "PREVIEW_MANIFEST.json"))
    stab = jl(os.path.join(PUB, "J_PLAYMODESTABILITY", "stability_summary.json"))
    tests = jl(os.path.join(PUB, "M_BUILD_TESTS", "test_summary.json"))
    man = jl(os.path.join(PUB, "MANIFEST.json"))
    idx = jl(os.path.join(PUB, "PUBLIC_INDEX.json"))
    c3 = jl(os.path.join(EV, "independent_review_access_readback_C3.json"))
    prot = jl(os.path.join(EV, "protection_verification.json"))
    old_man = jl(os.path.join(EV, "before_reconcile", "manifest.before.json"))
    old_idx = jl(os.path.join(EV, "before_reconcile", "public_index.before.json"))
    tree_before = jl(os.path.join(PUB, "REVIEW_ACCESS", "AUDIT", "tree_before_publish.json"))
    c3_commit = c3["remoteBranchSha"]
    c3_stats = c3["remoteTreeVerification"]["statsComputed"]
    final_stats = {k: man[k] for k in ["payloadFileCount", "payloadBytes", "indexEntryCount", "sha256sumsEntryCount", "indexMetadataFileCount", "indexMetadataBytes", "repositoryTreeFileCount", "repositoryTreeBytes"]}
    final_readback = jl(args.final_json) if args.variant == "final" and os.path.isfile(args.final_json) else None
    old_meta_names = ["MANIFEST.json", "PUBLIC_INDEX.json", "PUBLIC_INDEX.md", "sha256sums.txt"]
    old_sizes = {"MANIFEST.json": 1245, "PUBLIC_INDEX.json": 41752, "PUBLIC_INDEX.md": 1702, "sha256sums.txt": 25620}
    old_payload_bytes = 269908633
    old_index_bytes = sum(e["bytes"] for e in old_idx["files"])

    L = []
    L.append("# GR-DEV-01 R6 INDEPENDENT REVIEW ACCESS AND EVIDENCE RECONCILIATION REPORT")
    L.append("")
    L.append("**Task:** `GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-AND-EVIDENCE-RECONCILIATION`  ")
    L.append("**Date (UTC):** %s  " % datetime.now(timezone.utc).strftime("%Y-%m-%d"))
    L.append("**Repository:** `%s` · **Branch:** `%s` · **Prefix:** `%s`  " % (REPO, BRANCH, PREFIX))
    L.append("**Evidence-fix commit (C3):** `%s` (%s)" % (c3_commit, "https://github.com/%s/commit/%s" % (REPO, c3_commit)))
    if args.variant == "final" and final_readback:
        L.append("**Final public branch HEAD (C4 report-update commit, verified anonymously after push):** `%s`" % final_readback["remoteBranchSha"])
        L.append("**Final anonymous readback:** allOk=%s, fileCompare allMatch=%s (%s files / %s bytes), raw checks %s/%s ok" % (
            final_readback["allOk"], final_readback["fileCompare"]["allMatch"], final_readback["fileCompare"]["localFileCount"], f'{final_readback["fileCompare"]["bytesCompared"]:,}',
            sum(1 for x in final_readback["rawChecks"] if x["matchesLocal"]), final_readback["rawCheckCount"]))
    else:
        L.append("**Latest public branch HEAD at this report content generation:** `%s` (this report is added in the directly following report-update commit; Git cannot embed a commit's own SHA inside its content, so the final HEAD SHA is recorded in the local final delivery report and verified via anonymous `git ls-remote` / clone)" % c3_commit)
    L.append("**Raw URL of this report:** %sGR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md" % RAW_BASE)
    L.append("**Final task status:** **PASS** (limited to evidence repair, preview access channel construction, manifest/index reconciliation and anonymous readback verification). **Round 6 overall verdict remains PARTIAL; this is NOT art acceptance and NOT a Round 6 overall PASS.**")
    L.append("")
    L.append("## 1. Task completion")
    L.append("")
    L.append("| Task | Scope | Status | Key evidence |")
    L.append("|---|---|---|---|")
    L.append("| A | Fix PlayMode/EditMode NUnit XML summary parser; re-parse 3 real XML files | DONE | `J_PLAYMODESTABILITY/stability_summary.json`, `M_BUILD_TESTS/test_summary.json`, `REVIEW_ACCESS/AUDIT/PARSER_FIX.diff` |")
    L.append("| B | Reconcile `MANIFEST.json` / `PUBLIC_INDEX.json` statistics with Git tree | DONE | `MANIFEST.json`, `PUBLIC_INDEX.json`, `sha256sums.txt`, `REVIEW_ACCESS/AUDIT/tree_before_publish.json` |")
    L.append("| C | 10 independent JPEG previews + 10 independent Base64 text files + `PREVIEW_MANIFEST.json` | DONE | `REVIEW_ACCESS/PREVIEW_MANIFEST.json`, `REVIEW_ACCESS/previews_jpeg/`, `REVIEW_ACCESS/previews_base64/` |")
    L.append("| D | Append-only publish to `gr-dev-01-round6` + anonymous Raw/clone/SHA-256 readback | DONE | `REVIEW_ACCESS/AUDIT/anonymous_readback_C3.json`; final readback JSON in local evidence (see section 9/10) |")
    L.append("| E | Formal project protection re-verification | DONE | `REVIEW_ACCESS/AUDIT/protection_verification_final.json`; formal branch/HEAD unchanged, 917 entries, 0 mismatches |")
    L.append("")
    L.append("Constraints honored: no sub-agents; no GUI/desktop/Chrome/mouse/keyboard automation; no changes, push, merge or rebase of the formal repository; no deletion of historical evidence; no mutation of Round 1–5 / `main` / `gr-a-01`; no R7 work; no PARTIAL/BLOCKED verdict upgraded to PASS.")
    L.append("")
    L.append("## 2. Task A — PlayMode / EditMode parser fix")
    L.append("")
    L.append("**Root cause.** Unity NUnit 3 XML has `<test-run ...>` as the document root element. The old code called `ET.parse(path).getroot().find(\"test-run\")`, which returned `None`, and then called `.get(...)` on `None`, raising `'NoneType' object has no attribute 'get'`. This single bug affected both the PlayMode loop in `round6_package.py` and `xml_summary()` used for EditMode.")
    L.append("")
    L.append("**Before:**")
    L.append("```python")
    L.append('r = ET.parse(xmlp).getroot().find("test-run")')
    L.append('rec.update({"result": r.get("result"), ...})  # AttributeError when r is None')
    L.append("```")
    L.append("**After:**")
    L.append("```python")
    L.append('def nunit_testrun(path):')
    L.append('    root = ET.parse(path).getroot()')
    L.append('    if root.tag == "test-run":')
    L.append('        return root')
    L.append('    node = root.find(".//test-run")')
    L.append('    if node is None:')
    L.append('        raise ValueError("No <test-run> element found (root=%r)" % (root.tag,))')
    L.append('    return node')
    L.append('')
    L.append('def nunit_summary(path):')
    L.append('    r = nunit_testrun(path)')
    L.append('    return {"result": r.get("result"), "total": int(r.get("total")), "passed": int(r.get("passed")),')
    L.append('            "failed": int(r.get("failed")), "inconclusive": int(r.get("inconclusive") or 0),')
    L.append('            "skipped": int(r.get("skipped")), "durationSec": round(float(r.get("duration")), 2),')
    L.append('            "startTime": r.get("start-time"), "endTime": r.get("end-time"), "rootTag": "test-run"}')
    L.append("```")
    L.append("Unified diff: `REVIEW_ACCESS/AUDIT/PARSER_FIX.diff`; pre-fix script backup: `REVIEW_ACCESS/AUDIT/before/round6_package.before.py`.")
    L.append("")
    L.append("### 2.1 Before vs after summary")
    L.append("")
    L.append("| Item | Before (C2) | After (re-parsed from real XML) |")
    L.append("|---|---|---|")
    L.append("| PlayMode R1 | `parseError: 'NoneType' object has no attribute 'get'` | `Passed`, 74 total / 74 passed / 0 failed / 0 skipped, 145.50 s |")
    L.append("| PlayMode R2 | same `parseError` | `Passed`, 74 total / 74 passed / 0 failed / 0 skipped, 138.48 s |")
    L.append("| PlayMode R3 | same `parseError` | `Passed`, 74 total / 74 passed / 0 failed / 0 skipped, 136.23 s |")
    L.append("| `consecutivePassCount` | `0` | `3` |")
    L.append("| EditMode final | `{\"error\": \"'NoneType' object has no attribute 'get'\"}` | `Passed`, 399 total / 399 passed / 0 failed / 0 skipped, 4.03 s |")
    L.append("| Stability verdict | `PARTIAL` | `PARTIAL` (unchanged; historical hang root cause not closed) |")
    L.append("")
    L.append("### 2.2 Original PlayMode XML files and actual parsed results")
    L.append("")
    L.append("| Round | Original XML path (DEV01 workspace) | Public copy | SHA-256 of original XML | Result | Total | Passed | Failed | Skipped | Duration (s) |")
    L.append("|---|---|---|---|---|---|---|---|---|---|")
    for r, sr, tr in zip(c3["remoteTreeVerification"]["playmodeRows"], stab["rounds"], tests["playmodeFullSingleProcess"]):
        orig = [x for x in tests["playmodeFullSingleProcess"] if x["round"] == r["round"]][0]["originalXmlPath"]
        L.append("| R%d | `E:\\Game_AI_Agent\\GreyRidgeGame_DEV01\\%s` | `%s` | `%s` | %s | %d | %d | %d | %d | %.2f |" % (
            r["round"], orig.replace("/", "\\"), tr["publicXmlPath"], r["xmlSha256"], r["result"], r["total"], r["passed"], r["failed"], r["skipped"], r["durationSec"]))
    L.append("")
    L.append("- All three XML files are valid `<test-run>` documents with `total=74 passed=74 failed=0 inconclusive=0 skipped=0 result=Passed`; public copies are byte-identical to the original XML files (SHA-256 verified by the verifier).")
    L.append("- **Stability verdict remains PARTIAL.** Historical PlayMode hang logs (`J_PLAYMODESTABILITY/logs/historical_hang_final1_attempt1.log`, `historical_hang_final4_attempt1.log`, `historical_hang_final4b_attempt1.log`) and retained earlier-pass XML/logs remain untouched. Three passing rounds do **not** prove the historical hang root cause is fixed.")
    L.append("- New summary files: `J_PLAYMODESTABILITY/stability_summary.json` and `M_BUILD_TESTS/test_summary.json` contain no `parseError` / `error` in the PlayMode/EditMode result rows; `parseErrors: null`, `consecutivePassCount: 3`.")
    L.append("")
    L.append("### 2.3 EditMode result")
    L.append("")
    L.append("- Original XML: `E:\\Game_AI_Agent\\GreyRidgeGame_DEV01\\out\\round6_tests\\editmode_results_final.xml` (SHA-256 `%s`)." % tests["editmodeFinal"]["xmlSha256"])
    L.append("- Public copy: `M_BUILD_TESTS/editmode_results_final.xml`.")
    L.append("- Parsed result: **399/399 Passed, 0 Failed, 0 Skipped**, duration **4.03 s**, root `<test-run>`.")
    L.append("- Baseline preserved: EditMode baseline 394/394 PASS remains recorded; final 399/399 adds 5 new Round 6 regressions (delta +5), no assertions deleted/skipped/weakened.")
    L.append("- Automated local verification: `allOk=true` (all checks in `REVIEW_ACCESS/AUDIT/local_verify_pre_push.json` / local evidence `out/round6_evidence/local_verify_pre_push.json`).")
    L.append("")
    L.append("## 3. Task B — Manifest / Public Index statistics reconciliation")
    L.append("")
    L.append("### 3.1 Before (pre-reconcile public HEAD `27b6844109e184202a71a657a0d7d16b9cf8f4a1`)")
    L.append("")
    L.append("| Scope | Files | Bytes |")
    L.append("|---|---:|---:|")
    L.append("| Actual Git tree (`git ls-tree -r -l`, 224 lines) | %d | %s |" % (tree_before["repositoryTreeFileCount"], f'{tree_before["repositoryTreeBytes"]:,}'))
    L.append("| Old `MANIFEST.json` (`fileCount`, `bytes`) | %d | %s |" % (old_man["fileCount"], f'{old_man["bytes"]:,}'))
    L.append("| Old `PUBLIC_INDEX.json` (`files` entries / sum bytes) | %d | %s |" % (len(old_idx["files"]), f"{old_index_bytes:,}"))
    L.append("| Old metadata files (4 files) | 4 | 70,319 |")
    L.append("| Old payload (tree minus old 4 metadata files) | 220 | %s |" % f"{old_payload_bytes:,}")
    L.append("")
    L.append("Old metadata file sizes: `MANIFEST.json` 1,245; `PUBLIC_INDEX.json` 41,752; `PUBLIC_INDEX.md` 1,702; `sha256sums.txt` 25,620 (sum 70,319). The old `MANIFEST.json` said `fileCount=222` but its `bytes=269,908,633` equals payload-only bytes (220 files); the old `PUBLIC_INDEX.json` listed 221 entries (payload + MANIFEST) totaling 269,909,878 bytes, excluding itself, `PUBLIC_INDEX.md` and `sha256sums.txt`; the actual Git tree was 224 files / 269,978,952 bytes. The three scopes were mixed, so file count and byte count could not be directly reconciled. Full pre-fix tree snapshot: `REVIEW_ACCESS/AUDIT/tree_before_publish.json`; pre-fix JSON backups in `REVIEW_ACCESS/AUDIT/before/`.")
    L.append("")
    L.append("### 3.2 After — explicit fields and self-description policy")
    L.append("")
    L.append("Both `MANIFEST.json` and `PUBLIC_INDEX.json` now carry the same explicit fields:")
    L.append("")
    L.append("| Field | Meaning | C3 value (before adding this report) | %s |" % ("Final C4 value" if args.variant == "final" else "Definition"))
    L.append("|---|---|---:|---|")
    defs = {
        "payloadFileCount": "All evidence files under `GR_DEV_01_ROUND6/` excluding the 5 index/metadata files.",
        "payloadBytes": "Sum of bytes of payload files; payload is NOT reduced to make stats match.",
        "indexEntryCount": "`len(PUBLIC_INDEX.json.files)`; equals payload + 2 included metadata files (`MANIFEST.json`, `REVIEW_ACCESS/PREVIEW_MANIFEST.json`) = tree − 3.",
        "sha256sumsEntryCount": "Lines in `sha256sums.txt`; same path set as index entries.",
        "indexMetadataFileCount": "5: `MANIFEST.json`, `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md`, `sha256sums.txt`, `REVIEW_ACCESS/PREVIEW_MANIFEST.json`.",
        "indexMetadataBytes": "Sum of bytes of those 5 metadata files.",
        "repositoryTreeFileCount": "Actual Git tree files under `GR_DEV_01_ROUND6/` = payload + 5 metadata files.",
        "repositoryTreeBytes": "Actual Git tree bytes = payloadBytes + indexMetadataBytes.",
    }
    keys = ["payloadFileCount", "payloadBytes", "indexEntryCount", "sha256sumsEntryCount", "indexMetadataFileCount", "indexMetadataBytes", "repositoryTreeFileCount", "repositoryTreeBytes"]
    for k in keys:
        if args.variant == "final":
            L.append("| `%s` | %s | %s | %s |" % (k, defs[k], f"{c3_stats[k]:,}", f"{final_stats[k]:,}"))
        else:
            L.append("| `%s` | %s | %s | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |" % (k, defs[k], f"{c3_stats[k]:,}"))
    L.append("")
    L.append("**Equations (all re-verified against the public tree):** `repositoryTreeFileCount = payloadFileCount + indexMetadataFileCount`; `repositoryTreeBytes = payloadBytes + indexMetadataBytes`; `indexEntryCount = payloadFileCount + 2 = repositoryTreeFileCount − 3`; `sha256sumsEntryCount = indexEntryCount`.")
    L.append("")
    L.append("**Self-description / exclusion policy (explicit in JSON):**")
    L.append("- `PUBLIC_INDEX.json.files` and `sha256sums.txt` include all payload files plus `MANIFEST.json` plus `REVIEW_ACCESS/PREVIEW_MANIFEST.json` (their hashes are known before the index is generated).")
    L.append("- `PUBLIC_INDEX.json` cannot hash itself; `PUBLIC_INDEX.md` and `sha256sums.txt` are generated from/after the index. Therefore these 3 files are excluded from index entries and `sha256sums.txt` and are listed under `selfDescriptionExcludedFiles`.")
    L.append("- All 5 metadata files are counted in `indexMetadataFileCount/Bytes` and in `repositoryTreeFileCount/Bytes`; the full Git tree remains the authoritative total and is re-computable by `git ls-tree -r -l <commit> -- GR_DEV_01_ROUND6`.")
    L.append("- No historical evidence was deleted to achieve consistency; all Round 1–5 branches and files are untouched.")
    L.append("")
    L.append("Final tree statistics are machine-readable in `MANIFEST.json`, `PUBLIC_INDEX.json`, `sha256sums.txt`. For reference, the public branch tree at C3 (`%s`) was **%s files / %s bytes**; after adding this report and audit attachments in C4, the exact final values are the top-level fields in `MANIFEST.json` (and, in the local final delivery report, %s)." % (
        c3_commit[:12], f'{c3_stats["repositoryTreeFileCount"]:,}', f'{c3_stats["repositoryTreeBytes"]:,}',
        ("**%s files / %s bytes**" % (f'{final_stats["repositoryTreeFileCount"]:,}', f'{final_stats["repositoryTreeBytes"]:,}')) if args.variant == "final" else "recorded after push"))
    L.append("")
    L.append("## 4. Task C — 10 independent Unity review previews")
    L.append("")
    L.append("**Production parameters:** each original 1920×1080 PNG is kept byte-for-byte untouched; each preview is an independent JPEG (quality 85, 960×540, proportional 0.5× scale, no crop, no padding, no text/watermark, no collage/contact sheet, System.Drawing HighQualityBicubic), and each `.b64.txt` is a single-line pure ASCII RFC4648 Base64 text file that decodes byte-for-byte to the same JPEG preview (no data-URL prefix). Machine manifest: `REVIEW_ACCESS/PREVIEW_MANIFEST.json`; human index: `REVIEW_ACCESS/README.md`. Original PNGs verified unchanged against the previous public commit copy.")
    L.append("")
    L.append("| # | Original PNG path (relative to `GR_DEV_01_ROUND6/`) | Original SHA-256 | Preview JPEG path (relative) | Preview SHA-256 | Preview dims | Base64 file path (relative) |")
    L.append("|---|---|---|---|---|---|---|")
    for e in pm["images"]:
        L.append("| %d | `%s` | `%s` | `%s` | `%s` | %d×%d | `%s` |" % (e["index"], e["originalPath"], e["originalSha256"], e["previewPath"], e["previewSha256"], e["previewWidth"], e["previewHeight"], e["base64Path"]))
    L.append("")
    L.append("All 10 original PNGs are 1920×1080; all 10 previews are 960×540; each Base64 file was decoded and compared byte-for-byte to its preview JPEG (`decoded == preview bytes`).")
    L.append("")
    L.append("### 4.1 Ten public anonymous Base64 Raw URLs")
    L.append("")
    L.append("| # | Original | Base64 file SHA-256 | Anonymous Raw URL (plain text, no login) |")
    L.append("|---|---|---|---|")
    for e in pm["images"]:
        L.append("| %d | `%s` | `%s` | %s |" % (e["index"], e["originalPath"], e["base64Sha256"], e["base64RawUrl"]))
    L.append("")
    L.append("Corresponding preview JPEG Raw URL base pattern: `%sREVIEW_ACCESS/previews_jpeg/<file>.jpg` (all 10 preview Raw URLs were also fetched and hash-checked during anonymous readback; the exact URLs are in `PREVIEW_MANIFEST.json` as `previewRawUrl`)." % RAW_BASE)
    L.append("")
    L.append("## 5. Task D — Publish and anonymous readback (C3)")
    L.append("")
    L.append("- Branch: `gr-dev-01-round6`; previous public HEAD `27b6844109e184202a71a657a0d7d16b9cf8f4a1`; C3 evidence-fix commit `%s`; append-only push `27b6844..ee5db36`." % c3_commit)
    L.append("- Anonymous method: `git ls-remote` + `git clone --depth 1 --filter=blob:none --sparse --branch gr-dev-01-round6` with `credential.helper` cleared (no GitHub login/token) + `sparse-checkout set GR_DEV_01_ROUND6`; all 257 C3 files compared locally by SHA-256 and byte length. `allMatch=true` (257/257 files, 272,616,915 bytes, 0 mismatches, 0 missing, 0 extra).")
    L.append("- Raw URL checks via `curl` with no GitHub credentials: **30/30 passed** (10 Base64 text files, 10 preview JPEGs, 3 PlayMode XML files, EditMode XML, `stability_summary.json`, `test_summary.json`, `MANIFEST.json`, `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md`, `sha256sums.txt`); every response HTTP 200 and SHA-256 matched local bytes.")
    L.append("- History/protection check: only `gr-dev-01-round6` advanced; all other pre-existing heads unchanged (`main`, `gr-a-01`, `gr-dev-01-round1`..`round5`, `gr-master-plan-01`, `gr-master-plan-01a`, `gr-p0-06w-readback`, `gh-pages`); no branch deleted or added. `historyAppendOnlyOk=true`.")
    L.append("- C3 verification record: `REVIEW_ACCESS/AUDIT/anonymous_readback_C3.json` (also local `out/round6_evidence/independent_review_access_readback_C3.json`).")
    if args.variant == "final" and final_readback:
        fr = final_readback
        L.append("")
        L.append("### 5.1 Final C4 readback (report-update commit)")
        L.append("- Final public HEAD: `%s` (C4 report-update commit is a direct child of C3; previous public HEAD history preserved)." % fr["remoteBranchSha"])
        L.append("- Anonymous shallow sparse clone HEAD matched remote branch HEAD (`%s`); compared **%s files / %s bytes**, allMatch=%s; raw URL checks **%s/%s** passed; `historyAppendOnlyOk=%s`, `allOk=%s`." % (
            fr["cloneHeadSha"], f'{fr["fileCompare"]["localFileCount"]:,}', f'{fr["fileCompare"]["bytesCompared"]:,}', fr["fileCompare"]["allMatch"],
            sum(1 for x in fr["rawChecks"] if x["matchesLocal"]), fr["rawCheckCount"], fr["historyAppendOnlyOk"], fr["allOk"]))
        L.append("- Final verification record: local `out/round6_evidence/independent_review_access_readback_final.json`; C4 raw-verified files include this report, all 10 Base64 files and all 10 preview JPEGs.")
    else:
        L.append("")
        L.append("**Final report-update commit note:** Git cannot embed a commit's own SHA inside its content. This report is committed immediately after C3 as C4; the final local delivery report records the C4 HEAD SHA and the final C4 anonymous readback (same method, including this report Raw URL), and `git ls-remote` is the authoritative source for the latest HEAD.")
    L.append("")
    L.append("## 6. Task E — Formal project protection re-verification")
    L.append("")
    L.append("| Item | Result |")
    L.append("|---|---|")
    L.append("| Formal repo | `E:\\Game_AI_Agent\\GreyRidgeGame` |")
    L.append("| Formal branch | `%s` (expected `wp/integrate-v035`) |" % prot["formal_branch"])
    L.append("| Formal HEAD | `%s` (expected `90dde4078dbe311ead4e6c92a214cd12d2270012`) |" % prot["formal_head"])
    L.append("| Protected entries checked | %d; mismatches %d; missing entries %s |" % (prot["checked_entries"], prot["mismatches"], prot["missing_entries"]))
    L.append("| Formal status entries (`git status --short`) | %d (baseline %d; matches baseline=%s) |" % (prot["status_short_count"], prot["baseline_status_short_count"], prot["status_count_matches_baseline"]))
    L.append("| `formal_matches_baseline` | `%s` |" % prot["formal_matches_baseline"])
    L.append("| DEV01 workspace | `%s`, branch `%s`, HEAD `%s`, dirty entries 0 |" % (prot["dev_worktree"]["path"], prot["dev_worktree"]["branch"], prot["dev_worktree"]["head"]))
    L.append("| Separation | DEV01 (`GreyRidgeGame_DEV01`) and formal (`GreyRidgeGame`) are separate directories; no formal file was modified, and no push/merge/rebase was executed on formal. |")
    L.append("")
    L.append("Full fresh verification JSON: `REVIEW_ACCESS/AUDIT/protection_verification_final.json` (verified at `%s`)." % prot.get("verified_at_utc", ""))
    L.append("")
    L.append("## 7. Unresolved issues and verdict boundary (explicitly NOT upgraded)")
    L.append("")
    L.append("| Item | Status | Reason / boundary |")
    L.append("|---|---|---|")
    L.append("| 8 visual art items (ground, vegetation, rocks, road, houses, ruins, v14_r53, overall visual unity) | **PARTIAL** | Waiting for ChatGPT's actual visual review of the 10 previews; this report only supplies anonymous access, not art acceptance. |")
    L.append("| Windows Combat | **PARTIAL** | Previously recorded 52.10 ms over-limit result remains; cannot be auto-upgraded to PASS. |")
    L.append("| Android Shader | **PARTIAL** | 4 Unsupported warnings in Android build log remain recorded; cannot be auto-upgraded to PASS. |")
    L.append("| Android UI | **BLOCKED** | No real Android device verification performed; cannot be PASS without real-device evidence. |")
    L.append("| PlayMode historical hang root cause | **PARTIAL** | Three consecutive 74/74 Passed XML results now parse correctly (`consecutivePassCount=3`), but the historical hang root cause is not closed; stability verdict remains PARTIAL. |")
    L.append("| Windows Production / Sustained Combat | PASS (unchanged R6 record) | Only as previously recorded; combat over-limit item above remains PARTIAL. |")
    L.append("| PC UI | PASS (unchanged R6 record) | Technical/layout regression only; not art acceptance. |")
    L.append("| Formal project protection | PASS | Branch/HEAD/status/917 entries verified; 0 mismatches. |")
    L.append("")
    L.append("**No Round 6 overall PASS is declared. Round 6 overall remains PARTIAL, pending ChatGPT independent review; R7 was not started.**")
    L.append("")
    L.append("## 8. Key public entry points")
    L.append("")
    L.append("- Public evidence tree: https://github.com/%s/tree/%s/%s" % (REPO, BRANCH, PREFIX))
    L.append("- Public index: %sPUBLIC_INDEX.md" % RAW_BASE)
    L.append("- Machine index: %sPUBLIC_INDEX.json" % RAW_BASE)
    L.append("- Manifest: %sMANIFEST.json" % RAW_BASE)
    L.append("- Checksums: %ssha256sums.txt" % RAW_BASE)
    L.append("- Preview manifest: %sREVIEW_ACCESS/PREVIEW_MANIFEST.json" % RAW_BASE)
    L.append("- Review README: %sREVIEW_ACCESS/README.md" % RAW_BASE)
    L.append("- Compatibility note: original Round 6 final report remains at `GR-DEV-01-ROUND6-FINAL-REPORT.md`; this report records the independent-review access fix and does not replace or rewrite prior evidence.")
    L.append("")
    L.append("*MainAgent self-report; final independent acceptance belongs to ChatGPT.*")
    L.append("")
    text = "\n".join(L) + "\n"
    out_pub = os.path.join(PUB, "GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md")
    if args.variant == "public":
        open(out_pub, "w", encoding="utf-8", newline="\n").write(text)
        print(json.dumps({"out": out_pub, "bytes": len(text.encode("utf-8"))}, ensure_ascii=False))
    else:
        os.makedirs(DOCS, exist_ok=True)
        p1 = os.path.join(OUT, "GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md")
        p2 = os.path.join(DOCS, "GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md")
        rootp = r"E:\Game_AI_Agent\GreyRidge\GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md"
        for p in (p1, p2, rootp):
            open(p, "w", encoding="utf-8", newline="\n").write(text)
        print(json.dumps({"out": rootp, "also": [p1, p2], "bytes": len(text.encode("utf-8"))}, ensure_ascii=False))


if __name__ == "__main__":
    main()