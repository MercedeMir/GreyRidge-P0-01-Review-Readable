# GR-DEV-01 R6 INDEPENDENT REVIEW ACCESS AND EVIDENCE RECONCILIATION REPORT

**Task:** `GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-AND-EVIDENCE-RECONCILIATION`  
**Date (UTC):** 2026-12-30  
**Repository:** `MercedeMir/GreyRidge-P0-01-Review-Readable` · **Branch:** `gr-dev-01-round6` · **Prefix:** `GR_DEV_01_ROUND6`  
**Evidence-fix commit (C3):** `ee5db36213e719a4189867e5c1cbf870ade718ad` (https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/commit/ee5db36213e719a4189867e5c1cbf870ade718ad)
**Latest public branch HEAD at this report content generation:** `ee5db36213e719a4189867e5c1cbf870ade718ad` (this report is added in the directly following report-update commit; Git cannot embed a commit's own SHA inside its content, so the final HEAD SHA is recorded in the local final delivery report and verified via anonymous `git ls-remote` / clone)
**Raw URL of this report:** https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md
**Final task status:** **PASS** (limited to evidence repair, preview access channel construction, manifest/index reconciliation and anonymous readback verification). **Round 6 overall verdict remains PARTIAL; this is NOT art acceptance and NOT a Round 6 overall PASS.**

## 1. Task completion

| Task | Scope | Status | Key evidence |
|---|---|---|---|
| A | Fix PlayMode/EditMode NUnit XML summary parser; re-parse 3 real XML files | DONE | `J_PLAYMODESTABILITY/stability_summary.json`, `M_BUILD_TESTS/test_summary.json`, `REVIEW_ACCESS/AUDIT/PARSER_FIX.diff` |
| B | Reconcile `MANIFEST.json` / `PUBLIC_INDEX.json` statistics with Git tree | DONE | `MANIFEST.json`, `PUBLIC_INDEX.json`, `sha256sums.txt`, `REVIEW_ACCESS/AUDIT/tree_before_publish.json` |
| C | 10 independent JPEG previews + 10 independent Base64 text files + `PREVIEW_MANIFEST.json` | DONE | `REVIEW_ACCESS/PREVIEW_MANIFEST.json`, `REVIEW_ACCESS/previews_jpeg/`, `REVIEW_ACCESS/previews_base64/` |
| D | Append-only publish to `gr-dev-01-round6` + anonymous Raw/clone/SHA-256 readback | DONE | `REVIEW_ACCESS/AUDIT/anonymous_readback_C3.json`; final readback JSON in local evidence (see section 9/10) |
| E | Formal project protection re-verification | DONE | `REVIEW_ACCESS/AUDIT/protection_verification_final.json`; formal branch/HEAD unchanged, 917 entries, 0 mismatches |

Constraints honored: no sub-agents; no GUI/desktop/Chrome/mouse/keyboard automation; no changes, push, merge or rebase of the formal repository; no deletion of historical evidence; no mutation of Round 1–5 / `main` / `gr-a-01`; no R7 work; no PARTIAL/BLOCKED verdict upgraded to PASS.

## 2. Task A — PlayMode / EditMode parser fix

**Root cause.** Unity NUnit 3 XML has `<test-run ...>` as the document root element. The old code called `ET.parse(path).getroot().find("test-run")`, which returned `None`, and then called `.get(...)` on `None`, raising `'NoneType' object has no attribute 'get'`. This single bug affected both the PlayMode loop in `round6_package.py` and `xml_summary()` used for EditMode.

**Before:**
```python
r = ET.parse(xmlp).getroot().find("test-run")
rec.update({"result": r.get("result"), ...})  # AttributeError when r is None
```
**After:**
```python
def nunit_testrun(path):
    root = ET.parse(path).getroot()
    if root.tag == "test-run":
        return root
    node = root.find(".//test-run")
    if node is None:
        raise ValueError("No <test-run> element found (root=%r)" % (root.tag,))
    return node

def nunit_summary(path):
    r = nunit_testrun(path)
    return {"result": r.get("result"), "total": int(r.get("total")), "passed": int(r.get("passed")),
            "failed": int(r.get("failed")), "inconclusive": int(r.get("inconclusive") or 0),
            "skipped": int(r.get("skipped")), "durationSec": round(float(r.get("duration")), 2),
            "startTime": r.get("start-time"), "endTime": r.get("end-time"), "rootTag": "test-run"}
```
Unified diff: `REVIEW_ACCESS/AUDIT/PARSER_FIX.diff`; pre-fix script backup: `REVIEW_ACCESS/AUDIT/before/round6_package.before.py`.

### 2.1 Before vs after summary

| Item | Before (C2) | After (re-parsed from real XML) |
|---|---|---|
| PlayMode R1 | `parseError: 'NoneType' object has no attribute 'get'` | `Passed`, 74 total / 74 passed / 0 failed / 0 skipped, 145.50 s |
| PlayMode R2 | same `parseError` | `Passed`, 74 total / 74 passed / 0 failed / 0 skipped, 138.48 s |
| PlayMode R3 | same `parseError` | `Passed`, 74 total / 74 passed / 0 failed / 0 skipped, 136.23 s |
| `consecutivePassCount` | `0` | `3` |
| EditMode final | `{"error": "'NoneType' object has no attribute 'get'"}` | `Passed`, 399 total / 399 passed / 0 failed / 0 skipped, 4.03 s |
| Stability verdict | `PARTIAL` | `PARTIAL` (unchanged; historical hang root cause not closed) |

### 2.2 Original PlayMode XML files and actual parsed results

| Round | Original XML path (DEV01 workspace) | Public copy | SHA-256 of original XML | Result | Total | Passed | Failed | Skipped | Duration (s) |
|---|---|---|---|---|---|---|---|---|---|
| R1 | `E:\Game_AI_Agent\GreyRidgeGame_DEV01\out\round6_play_final4c\playmode.xml` | `J_PLAYMODESTABILITY/playmode_r1.xml` | `f07a300dac02387d3949e56c5620ef34ba302edbab489aa497c59ff9f0f3ab9e` | Passed | 74 | 74 | 0 | 0 | 145.50 |
| R2 | `E:\Game_AI_Agent\GreyRidgeGame_DEV01\out\round6_play_final4d\playmode.xml` | `J_PLAYMODESTABILITY/playmode_r2.xml` | `af591bfbbd41b27f7dcdb2e579ae9f2c0442241d85616f61d4c7754ec30832ea` | Passed | 74 | 74 | 0 | 0 | 138.48 |
| R3 | `E:\Game_AI_Agent\GreyRidgeGame_DEV01\out\round6_play_final4e\playmode.xml` | `J_PLAYMODESTABILITY/playmode_r3.xml` | `d4aadb9473f18ff5e000c77003c45061f54540af720c34dce872f6c356242d21` | Passed | 74 | 74 | 0 | 0 | 136.23 |

- All three XML files are valid `<test-run>` documents with `total=74 passed=74 failed=0 inconclusive=0 skipped=0 result=Passed`; public copies are byte-identical to the original XML files (SHA-256 verified by the verifier).
- **Stability verdict remains PARTIAL.** Historical PlayMode hang logs (`J_PLAYMODESTABILITY/logs/historical_hang_final1_attempt1.log`, `historical_hang_final4_attempt1.log`, `historical_hang_final4b_attempt1.log`) and retained earlier-pass XML/logs remain untouched. Three passing rounds do **not** prove the historical hang root cause is fixed.
- New summary files: `J_PLAYMODESTABILITY/stability_summary.json` and `M_BUILD_TESTS/test_summary.json` contain no `parseError` / `error` in the PlayMode/EditMode result rows; `parseErrors: null`, `consecutivePassCount: 3`.

### 2.3 EditMode result

- Original XML: `E:\Game_AI_Agent\GreyRidgeGame_DEV01\out\round6_tests\editmode_results_final.xml` (SHA-256 `c4be7ceb79f7bb48895da2c0e35bcfbccaa1a721a34bc619213ff3ebb7623e53`).
- Public copy: `M_BUILD_TESTS/editmode_results_final.xml`.
- Parsed result: **399/399 Passed, 0 Failed, 0 Skipped**, duration **4.03 s**, root `<test-run>`.
- Baseline preserved: EditMode baseline 394/394 PASS remains recorded; final 399/399 adds 5 new Round 6 regressions (delta +5), no assertions deleted/skipped/weakened.
- Automated local verification: `allOk=true` (all checks in `REVIEW_ACCESS/AUDIT/local_verify_pre_push.json` / local evidence `out/round6_evidence/local_verify_pre_push.json`).

## 3. Task B — Manifest / Public Index statistics reconciliation

### 3.1 Before (pre-reconcile public HEAD `27b6844109e184202a71a657a0d7d16b9cf8f4a1`)

| Scope | Files | Bytes |
|---|---:|---:|
| Actual Git tree (`git ls-tree -r -l`, 224 lines) | 224 | 269,978,952 |
| Old `MANIFEST.json` (`fileCount`, `bytes`) | 222 | 269,908,633 |
| Old `PUBLIC_INDEX.json` (`files` entries / sum bytes) | 221 | 269,909,878 |
| Old metadata files (4 files) | 4 | 70,319 |
| Old payload (tree minus old 4 metadata files) | 220 | 269,908,633 |

Old metadata file sizes: `MANIFEST.json` 1,245; `PUBLIC_INDEX.json` 41,752; `PUBLIC_INDEX.md` 1,702; `sha256sums.txt` 25,620 (sum 70,319). The old `MANIFEST.json` said `fileCount=222` but its `bytes=269,908,633` equals payload-only bytes (220 files); the old `PUBLIC_INDEX.json` listed 221 entries (payload + MANIFEST) totaling 269,909,878 bytes, excluding itself, `PUBLIC_INDEX.md` and `sha256sums.txt`; the actual Git tree was 224 files / 269,978,952 bytes. The three scopes were mixed, so file count and byte count could not be directly reconciled. Full pre-fix tree snapshot: `REVIEW_ACCESS/AUDIT/tree_before_publish.json`; pre-fix JSON backups in `REVIEW_ACCESS/AUDIT/before/`.

### 3.2 After — explicit fields and self-description policy

Both `MANIFEST.json` and `PUBLIC_INDEX.json` now carry the same explicit fields:

| Field | Meaning | C3 value (before adding this report) | Definition |
|---|---|---:|---|
| `payloadFileCount` | All evidence files under `GR_DEV_01_ROUND6/` excluding the 5 index/metadata files. | 252 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |
| `payloadBytes` | Sum of bytes of payload files; payload is NOT reduced to make stats match. | 272,508,167 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |
| `indexEntryCount` | `len(PUBLIC_INDEX.json.files)`; equals payload + 2 included metadata files (`MANIFEST.json`, `REVIEW_ACCESS/PREVIEW_MANIFEST.json`) = tree − 3. | 254 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |
| `sha256sumsEntryCount` | Lines in `sha256sums.txt`; same path set as index entries. | 254 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |
| `indexMetadataFileCount` | 5: `MANIFEST.json`, `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md`, `sha256sums.txt`, `REVIEW_ACCESS/PREVIEW_MANIFEST.json`. | 5 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |
| `indexMetadataBytes` | Sum of bytes of those 5 metadata files. | 108,748 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |
| `repositoryTreeFileCount` | Actual Git tree files under `GR_DEV_01_ROUND6/` = payload + 5 metadata files. | 257 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |
| `repositoryTreeBytes` | Actual Git tree bytes = payloadBytes + indexMetadataBytes. | 272,616,915 | (final tree after adding this report is recorded in `MANIFEST.json` top-level fields and the local final delivery report) |

**Equations (all re-verified against the public tree):** `repositoryTreeFileCount = payloadFileCount + indexMetadataFileCount`; `repositoryTreeBytes = payloadBytes + indexMetadataBytes`; `indexEntryCount = payloadFileCount + 2 = repositoryTreeFileCount − 3`; `sha256sumsEntryCount = indexEntryCount`.

**Self-description / exclusion policy (explicit in JSON):**
- `PUBLIC_INDEX.json.files` and `sha256sums.txt` include all payload files plus `MANIFEST.json` plus `REVIEW_ACCESS/PREVIEW_MANIFEST.json` (their hashes are known before the index is generated).
- `PUBLIC_INDEX.json` cannot hash itself; `PUBLIC_INDEX.md` and `sha256sums.txt` are generated from/after the index. Therefore these 3 files are excluded from index entries and `sha256sums.txt` and are listed under `selfDescriptionExcludedFiles`.
- All 5 metadata files are counted in `indexMetadataFileCount/Bytes` and in `repositoryTreeFileCount/Bytes`; the full Git tree remains the authoritative total and is re-computable by `git ls-tree -r -l <commit> -- GR_DEV_01_ROUND6`.
- No historical evidence was deleted to achieve consistency; all Round 1–5 branches and files are untouched.

Final tree statistics are machine-readable in `MANIFEST.json`, `PUBLIC_INDEX.json`, `sha256sums.txt`. For reference, the public branch tree at C3 (`ee5db36213e7`) was **257 files / 272,616,915 bytes**; after adding this report and audit attachments in C4, the exact final values are the top-level fields in `MANIFEST.json` (and, in the local final delivery report, recorded after push).

## 4. Task C — 10 independent Unity review previews

**Production parameters:** each original 1920×1080 PNG is kept byte-for-byte untouched; each preview is an independent JPEG (quality 85, 960×540, proportional 0.5× scale, no crop, no padding, no text/watermark, no collage/contact sheet, System.Drawing HighQualityBicubic), and each `.b64.txt` is a single-line pure ASCII RFC4648 Base64 text file that decodes byte-for-byte to the same JPEG preview (no data-URL prefix). Machine manifest: `REVIEW_ACCESS/PREVIEW_MANIFEST.json`; human index: `REVIEW_ACCESS/README.md`. Original PNGs verified unchanged against the previous public commit copy.

| # | Original PNG path (relative to `GR_DEV_01_ROUND6/`) | Original SHA-256 | Preview JPEG path (relative) | Preview SHA-256 | Preview dims | Base64 file path (relative) |
|---|---|---|---|---|---|---|
| 1 | `H_INTEGRATION/screenshots/16_h_showcase_mid.png` | `612889e6ec07c094d07ab6eb6858054621177b4f3d55670320b2a0fd5d99990c` | `REVIEW_ACCESS/previews_jpeg/01_16_h_showcase_mid_960x540.jpg` | `9c2fbf9f73f3c0f65938ead047395491d154a2a4930a7e7e57e5fc4a0c243a0d` | 960×540 | `REVIEW_ACCESS/previews_base64/01_16_h_showcase_mid_960x540.jpg.b64.txt` |
| 2 | `H_INTEGRATION/screenshots/17_h_showcase_rts_oblique.png` | `3772e90f5acee9ca10273a421e189f785162650db6d76bc49336afb1e67607d0` | `REVIEW_ACCESS/previews_jpeg/02_17_h_showcase_rts_oblique_960x540.jpg` | `e3b81e2d7ebf94955d2a72b164b2bdaf7b7387063229177f43d056d858389f12` | 960×540 | `REVIEW_ACCESS/previews_base64/02_17_h_showcase_rts_oblique_960x540.jpg.b64.txt` |
| 3 | `H_INTEGRATION/screenshots/18_h_showcase_rts_top.png` | `83c56c856f5c6fc0a2f91c02e14f90ac0c9bb26f5eeeaf6158f250abce831601` | `REVIEW_ACCESS/previews_jpeg/03_18_h_showcase_rts_top_960x540.jpg` | `19d75d04a859eb6a82e7e975be36cd6f7268f6412e5fd6d02fefade73a584f8e` | 960×540 | `REVIEW_ACCESS/previews_base64/03_18_h_showcase_rts_top_960x540.jpg.b64.txt` |
| 4 | `H_INTEGRATION/screenshots/20_h_battlefield_full_rts.png` | `875f365f9de148e6424356b4fdf6e998f84c24d45c7c876b773e60f425b91c68` | `REVIEW_ACCESS/previews_jpeg/04_20_h_battlefield_full_rts_960x540.jpg` | `d2c75531d36c1c2b79173ec289d75b08f787cd20fd5af981d239c0b531db20ab` | 960×540 | `REVIEW_ACCESS/previews_base64/04_20_h_battlefield_full_rts_960x540.jpg.b64.txt` |
| 5 | `B_GROUND_V8/screenshots/04_b_ground_v8_close.png` | `98cca0c6889979d95a7021297a0a6847342e88e09c7e651fe48d6ab87cb47d82` | `REVIEW_ACCESS/previews_jpeg/05_04_b_ground_v8_close_960x540.jpg` | `f4c30b699f411c24e635817995cdbace4d8ebc6116c8b1c1eebf4610fc1874da` | 960×540 | `REVIEW_ACCESS/previews_base64/05_04_b_ground_v8_close_960x540.jpg.b64.txt` |
| 6 | `C_VEGETATION/screenshots/12_c_broadleaf_close.png` | `d9caa5477f62a1d0ea3007fcf3c522c581c6349f559de1015521e9973ec6cc9d` | `REVIEW_ACCESS/previews_jpeg/06_12_c_broadleaf_close_960x540.jpg` | `e611f674a9cd516927aff32de97e2994f893675f1903c92f3b661a5a12337df7` | 960×540 | `REVIEW_ACCESS/previews_base64/06_12_c_broadleaf_close_960x540.jpg.b64.txt` |
| 7 | `D_ROCKS/screenshots/10_d_rocks_close.png` | `d2f5e713e4c0533f6b6ca500204dd32156c174c5826d3fb1650a5f940dfeba7c` | `REVIEW_ACCESS/previews_jpeg/07_10_d_rocks_close_960x540.jpg` | `9178a6d18d38d02b9c5f0b4ff8f9c1f9d804c3b48f45613e889436d388b12bff` | 960×540 | `REVIEW_ACCESS/previews_base64/07_10_d_rocks_close_960x540.jpg.b64.txt` |
| 8 | `E_HOUSES/screenshots/05_e_house_front_close.png` | `a886f7c198468eb859d8b8782bf9315fbc76f1e435f33e4964762cb23ee7cbfd` | `REVIEW_ACCESS/previews_jpeg/08_05_e_house_front_close_960x540.jpg` | `e5fb0ff4428183e034522a988c6772a2d83b69cc20a247176ce42eee9d42a59b` | 960×540 | `REVIEW_ACCESS/previews_base64/08_05_e_house_front_close_960x540.jpg.b64.txt` |
| 9 | `F_RUINS/screenshots/08_f_ruin_front_close.png` | `0362f2954fd25e809678a7422b0097040bc127f6d8071f86a2e88ea92dd51af0` | `REVIEW_ACCESS/previews_jpeg/09_08_f_ruin_front_close_960x540.jpg` | `097d58ed6027fab5069b32045b77da17ce8090ef05dbe3b723414c5762b8401c` | 960×540 | `REVIEW_ACCESS/previews_base64/09_08_f_ruin_front_close_960x540.jpg.b64.txt` |
| 10 | `G_V14_R53/screenshots/26_g_r53_refined_rts.png` | `0738ffa4273ad981cd63910db9b677c6f47ab43709bf9d45d031498089882f76` | `REVIEW_ACCESS/previews_jpeg/10_26_g_r53_refined_rts_960x540.jpg` | `b6f06061509c1766eed92c94c802a8494abd945f18df0eb102ceaedd9e2c6811` | 960×540 | `REVIEW_ACCESS/previews_base64/10_26_g_r53_refined_rts_960x540.jpg.b64.txt` |

All 10 original PNGs are 1920×1080; all 10 previews are 960×540; each Base64 file was decoded and compared byte-for-byte to its preview JPEG (`decoded == preview bytes`).

### 4.1 Ten public anonymous Base64 Raw URLs

| # | Original | Base64 file SHA-256 | Anonymous Raw URL (plain text, no login) |
|---|---|---|---|
| 1 | `H_INTEGRATION/screenshots/16_h_showcase_mid.png` | `7183b6453c5e457c14bdcff134bec0376204cce0e9082e5462866c679e2b597e` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/01_16_h_showcase_mid_960x540.jpg.b64.txt |
| 2 | `H_INTEGRATION/screenshots/17_h_showcase_rts_oblique.png` | `74f118778eb6a590d0ecfcc2a9a8b5697d098005f4f7b7f2a274a884206d36be` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/02_17_h_showcase_rts_oblique_960x540.jpg.b64.txt |
| 3 | `H_INTEGRATION/screenshots/18_h_showcase_rts_top.png` | `5cc3467a43241aead8f0032fc9bfc44d3b97d135f6a4b77f06eff6fea73f29e2` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/03_18_h_showcase_rts_top_960x540.jpg.b64.txt |
| 4 | `H_INTEGRATION/screenshots/20_h_battlefield_full_rts.png` | `71a3cf64af2570baf8fbf58ccf1db480f596cbbe82ea5c560fefa9c12e8cf720` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/04_20_h_battlefield_full_rts_960x540.jpg.b64.txt |
| 5 | `B_GROUND_V8/screenshots/04_b_ground_v8_close.png` | `05697c768f1e3091e0be7fedc0290c0fb81b8ad0129eaa8d9309b496a4e596de` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/05_04_b_ground_v8_close_960x540.jpg.b64.txt |
| 6 | `C_VEGETATION/screenshots/12_c_broadleaf_close.png` | `26d24bbf2e711b1d891c0d5df146c0ae7839666b8ed8e4f7aeddb766fc9b6482` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/06_12_c_broadleaf_close_960x540.jpg.b64.txt |
| 7 | `D_ROCKS/screenshots/10_d_rocks_close.png` | `9fc3cc2ed9eb1901bdba66ae9580ccbe265c7223d153e88d903ada8c4d906437` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/07_10_d_rocks_close_960x540.jpg.b64.txt |
| 8 | `E_HOUSES/screenshots/05_e_house_front_close.png` | `efafd61170c6a48cad1249d4eef49af16bc052edef230db49b707850b3d3cf65` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/08_05_e_house_front_close_960x540.jpg.b64.txt |
| 9 | `F_RUINS/screenshots/08_f_ruin_front_close.png` | `8c94f53c7f35332970d8b6df2874d88b176cbd5f11ab58e097c559df0158b8eb` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/09_08_f_ruin_front_close_960x540.jpg.b64.txt |
| 10 | `G_V14_R53/screenshots/26_g_r53_refined_rts.png` | `f8a1fb19aec83df9d88245765ac5bd3335da9c40b52e113e65ab8e7a564b9736` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_base64/10_26_g_r53_refined_rts_960x540.jpg.b64.txt |

Corresponding preview JPEG Raw URL base pattern: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/previews_jpeg/<file>.jpg` (all 10 preview Raw URLs were also fetched and hash-checked during anonymous readback; the exact URLs are in `PREVIEW_MANIFEST.json` as `previewRawUrl`).

## 5. Task D — Publish and anonymous readback (C3)

- Branch: `gr-dev-01-round6`; previous public HEAD `27b6844109e184202a71a657a0d7d16b9cf8f4a1`; C3 evidence-fix commit `ee5db36213e719a4189867e5c1cbf870ade718ad`; append-only push `27b6844..ee5db36`.
- Anonymous method: `git ls-remote` + `git clone --depth 1 --filter=blob:none --sparse --branch gr-dev-01-round6` with `credential.helper` cleared (no GitHub login/token) + `sparse-checkout set GR_DEV_01_ROUND6`; all 257 C3 files compared locally by SHA-256 and byte length. `allMatch=true` (257/257 files, 272,616,915 bytes, 0 mismatches, 0 missing, 0 extra).
- Raw URL checks via `curl` with no GitHub credentials: **30/30 passed** (10 Base64 text files, 10 preview JPEGs, 3 PlayMode XML files, EditMode XML, `stability_summary.json`, `test_summary.json`, `MANIFEST.json`, `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md`, `sha256sums.txt`); every response HTTP 200 and SHA-256 matched local bytes.
- History/protection check: only `gr-dev-01-round6` advanced; all other pre-existing heads unchanged (`main`, `gr-a-01`, `gr-dev-01-round1`..`round5`, `gr-master-plan-01`, `gr-master-plan-01a`, `gr-p0-06w-readback`, `gh-pages`); no branch deleted or added. `historyAppendOnlyOk=true`.
- C3 verification record: `REVIEW_ACCESS/AUDIT/anonymous_readback_C3.json` (also local `out/round6_evidence/independent_review_access_readback_C3.json`).

**Final report-update commit note:** Git cannot embed a commit's own SHA inside its content. This report is committed immediately after C3 as C4; the final local delivery report records the C4 HEAD SHA and the final C4 anonymous readback (same method, including this report Raw URL), and `git ls-remote` is the authoritative source for the latest HEAD.

## 6. Task E — Formal project protection re-verification

| Item | Result |
|---|---|
| Formal repo | `E:\Game_AI_Agent\GreyRidgeGame` |
| Formal branch | `wp/integrate-v035` (expected `wp/integrate-v035`) |
| Formal HEAD | `90dde4078dbe311ead4e6c92a214cd12d2270012` (expected `90dde4078dbe311ead4e6c92a214cd12d2270012`) |
| Protected entries checked | 917; mismatches 0; missing entries [] |
| Formal status entries (`git status --short`) | 37 (baseline 37; matches baseline=True) |
| `formal_matches_baseline` | `True` |
| DEV01 workspace | `E:\Game_AI_Agent\GreyRidgeGame_DEV01`, branch `dev/gr-dev-01-production`, HEAD `85eca1c944b894749c5a226c69a52797d4e4b160`, dirty entries 0 |
| Separation | DEV01 (`GreyRidgeGame_DEV01`) and formal (`GreyRidgeGame`) are separate directories; no formal file was modified, and no push/merge/rebase was executed on formal. |

Full fresh verification JSON: `REVIEW_ACCESS/AUDIT/protection_verification_final.json` (verified at `2026-12-30T01:28:23.749164+00:00`).

## 7. Unresolved issues and verdict boundary (explicitly NOT upgraded)

| Item | Status | Reason / boundary |
|---|---|---|
| 8 visual art items (ground, vegetation, rocks, road, houses, ruins, v14_r53, overall visual unity) | **PARTIAL** | Waiting for ChatGPT's actual visual review of the 10 previews; this report only supplies anonymous access, not art acceptance. |
| Windows Combat | **PARTIAL** | Previously recorded 52.10 ms over-limit result remains; cannot be auto-upgraded to PASS. |
| Android Shader | **PARTIAL** | 4 Unsupported warnings in Android build log remain recorded; cannot be auto-upgraded to PASS. |
| Android UI | **BLOCKED** | No real Android device verification performed; cannot be PASS without real-device evidence. |
| PlayMode historical hang root cause | **PARTIAL** | Three consecutive 74/74 Passed XML results now parse correctly (`consecutivePassCount=3`), but the historical hang root cause is not closed; stability verdict remains PARTIAL. |
| Windows Production / Sustained Combat | PASS (unchanged R6 record) | Only as previously recorded; combat over-limit item above remains PARTIAL. |
| PC UI | PASS (unchanged R6 record) | Technical/layout regression only; not art acceptance. |
| Formal project protection | PASS | Branch/HEAD/status/917 entries verified; 0 mismatches. |

**No Round 6 overall PASS is declared. Round 6 overall remains PARTIAL, pending ChatGPT independent review; R7 was not started.**

## 8. Key public entry points

- Public evidence tree: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round6/GR_DEV_01_ROUND6
- Public index: https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/PUBLIC_INDEX.md
- Machine index: https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/PUBLIC_INDEX.json
- Manifest: https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/MANIFEST.json
- Checksums: https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/sha256sums.txt
- Preview manifest: https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/PREVIEW_MANIFEST.json
- Review README: https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/REVIEW_ACCESS/README.md
- Compatibility note: original Round 6 final report remains at `GR-DEV-01-ROUND6-FINAL-REPORT.md`; this report records the independent-review access fix and does not replace or rewrite prior evidence.

*MainAgent self-report; final independent acceptance belongs to ChatGPT.*

