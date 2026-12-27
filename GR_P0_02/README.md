# GreyRidge GR-P0-02 Independent Review — Readable Evidence (`GR_P0_02/`)

Public, read-only, text-first evidence package for ChatGPT independent review of `GR-P0-02 — CORE DEFECT CLOSURE & QUALITY RECOVERY` in **Grey Ridge Frontline (`灰脊战线`)**.

- This repository is an **evidence access mirror**, not an independent review.
- MainAgent **does not declare P0 final PASS** and does not sign visual PASS; final ruling belongs to ChatGPT.
- No passwords, tokens, private keys, signing keys or private credentials are published here.
- Original evidence under `E:\Game_AI_Agent\GreyRidgeGame\Docs\Evidence\GR_P0_02\` and local work logs under `E:\Game_AI_Agent\GreyRidge\P0_02_EVIDENCE\` were not modified for publication; all text/JSON/XML/CSV/log/PNG files in this directory are byte-identical copies unless noted in `REVIEW_ACCESS_INDEX.md`.

## Direct entry points

- Review repository: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable
- P0-02 directory: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_02
- Closeout report: [GR_P0_02_CLOSEOUT_REPORT.md](GR_P0_02_CLOSEOUT_REPORT.md) — [Raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_02/GR_P0_02_CLOSEOUT_REPORT.md)
- Defect register: [GR_P0_02_DEFECT_REGISTER.md](GR_P0_02_DEFECT_REGISTER.md) — [Raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_02/GR_P0_02_DEFECT_REGISTER.md)
- Test report: [GR_P0_02_TEST_REPORT.md](GR_P0_02_TEST_REPORT.md) — [Raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_02/GR_P0_02_TEST_REPORT.md)
- Visual report: [GR_P0_02_VISUAL_REPORT.md](GR_P0_02_VISUAL_REPORT.md) — [Raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_02/GR_P0_02_VISUAL_REPORT.md)
- Git protection report: [GR_P0_02_GIT_PROTECTION_REPORT.md](GR_P0_02_GIT_PROTECTION_REPORT.md) — [Raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_02/GR_P0_02_GIT_PROTECTION_REPORT.md)
- Source-to-mirror index: [REVIEW_ACCESS_INDEX.md](REVIEW_ACCESS_INDEX.md) — [Raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_02/REVIEW_ACCESS_INDEX.md)
- SHA-256 checksum list: [REVIEW_ACCESS_SHA256SUMS.txt](REVIEW_ACCESS_SHA256SUMS.txt) — [Raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_02/REVIEW_ACCESS_SHA256SUMS.txt)

## Recommended review order

1. [GR_P0_02_CLOSEOUT_REPORT.md](GR_P0_02_CLOSEOUT_REPORT.md) — overall result table, status PARTIAL and incomplete items.
2. [GR_P0_02_DEFECT_REGISTER.md](GR_P0_02_DEFECT_REGISTER.md) — P0-D-01 / P0-D-02 / P0-D-04 / P0-D-05 closure and unclosed items.
3. [GR_P0_02_TEST_REPORT.md](GR_P0_02_TEST_REPORT.md) — EditMode 362/362, targeted PlayMode 20/20, full PlayMode 71/71 (pre-final HUD tweak), attempt6/7 UDS hang, Windows run, Android build/verify.
4. [GR_P0_02_VISUAL_REPORT.md](GR_P0_02_VISUAL_REPORT.md) — V14/V15A/V15B real Unity renders and MainAgent self-check (awaiting ChatGPT aesthetic ruling).
5. [GR_P0_02_GIT_PROTECTION_REPORT.md](GR_P0_02_GIT_PROTECTION_REPORT.md) — pre-existing 25 workspace states, protected files, Unity auto-rewrite and restoration, local commit `ab5d96d60985b494edba6d1c298407dad7fd90f6`.
6. Raw evidence by defect:

| Area | Entry |
|---|---|
| Preflight baseline | [00_PREFLIGHT/preflight_report.md](00_PREFLIGHT/preflight_report.md) |
| P0-D-01 | [01_P0_D01_ELIMINATION/README.md](01_P0_D01_ELIMINATION/README.md) |
| P0-D-02 | [02_P0_D02_RED_AI/README.md](02_P0_D02_RED_AI/README.md) |
| P0-D-04 | [03_P0_D04_ARTILLERY/README.md](03_P0_D04_ARTILLERY/README.md) |
| P0-D-05 HUD | [04_P0_D05_HUD/verify_attempt3.log](04_P0_D05_HUD/verify_attempt3.log) + 10 PNG |
| GDD baseline | [05_DESIGN_BASELINE/DOCS_CHANGES.diff](05_DESIGN_BASELINE/DOCS_CHANGES.diff) |
| Visual evidence | [06_VISUAL_REVIEW/verify_attempt3.log](06_VISUAL_REVIEW/verify_attempt3.log) + 15 PNG |
| EditMode | [07_EDITMODE/editmode_full_attempt2.xml](07_EDITMODE/editmode_full_attempt2.xml) |
| PlayMode | [08_PLAYMODE/playmode_targeted_attempt4_20of20.xml](08_PLAYMODE/playmode_targeted_attempt4_20of20.xml)、[playmode_full_attempt5_71of71_pre_final_hud.xml](08_PLAYMODE/playmode_full_attempt5_71of71_pre_final_hud.xml)、[job_result_attempt6_UDS_hang.json](08_PLAYMODE/job_result_attempt6_UDS_hang.json)、[job_result_attempt7_UDS_hang.json](08_PLAYMODE/job_result_attempt7_UDS_hang.json) |
| Windows build & run | [09_WINDOWS_BUILD/pc-build-record.json](09_WINDOWS_BUILD/pc-build-record.json)、[verify_attempt3.log](09_WINDOWS_BUILD/verify_attempt3.log)、[player_attempt3.log](09_WINDOWS_BUILD/player_attempt3.log) |
| Android build & verify | [10_ANDROID_BUILD/android_build_record_attempt2.json](10_ANDROID_BUILD/android_build_record_attempt2.json)、[verification/android_verify_summary.json](10_ANDROID_BUILD/verification/android_verify_summary.json)、[verification/device_check.txt](10_ANDROID_BUILD/verification/device_check.txt) |
| Git protection | [11_GIT_PROTECTION/protected_hashes_after.csv](11_GIT_PROTECTION/protected_hashes_after.csv)、[11_GIT_PROTECTION/preexisting_25_status_check.csv](11_GIT_PROTECTION/preexisting_25_status_check.csv) |
| Source diffs / hashes | [diffs/CHANGE_MANIFEST.csv](diffs/CHANGE_MANIFEST.csv)、[diffs/GR_P0_02_MODIFIED_TRACKED.patch](diffs/GR_P0_02_MODIFIED_TRACKED.patch) |

## Directory map

```
GR_P0_02/
├── README.md
├── REVIEW_ACCESS_INDEX.md
├── REVIEW_ACCESS_SHA256SUMS.txt
├── GR_P0_02_CLOSEOUT_REPORT.md
├── GR_P0_02_DEFECT_REGISTER.md
├── GR_P0_02_TEST_REPORT.md
├── GR_P0_02_VISUAL_REPORT.md
├── GR_P0_02_GIT_PROTECTION_REPORT.md
├── 00_PREFLIGHT/
├── 01_P0_D01_ELIMINATION/
├── 02_P0_D02_RED_AI/
├── 03_P0_D04_ARTILLERY/
├── 04_P0_D05_HUD/                 (10 PNG + verify json/log + pc run result)
├── 05_DESIGN_BASELINE/            (before backups, diff, after hashes)
├── 06_VISUAL_REVIEW/
│   ├── V14_ARMOR_FACTORY/         (5 PNG)
│   ├── V15A_ARTILLERY_FACTORY/    (5 PNG)
│   └── V15B_RESEARCH_CENTER/      (5 PNG)
├── 07_EDITMODE/                   (full XML, job_result, unity log)
├── 08_PLAYMODE/                   (targeted/full XML, UDS job_results, earlier failures)
├── 09_WINDOWS_BUILD/              (build record, build log, player log, verify)
├── 10_ANDROID_BUILD/              (build record/log, verification/*, device check)
├── 11_GIT_PROTECTION/             (before/after hashes, status, diff, restore records)
├── 12_HASHES/
└── diffs/                         (CHANGE_MANIFEST.csv, patch, new source snapshots)
```

## Access verification summary

See [REVIEW_ACCESS_INDEX.md](REVIEW_ACCESS_INDEX.md) for the per-file verification list (anonymous GitHub file page + Raw URL checks) and exact mirror SHA-256 list. If any entry cannot be read, the index records the specific reason rather than asking the reviewer to upload or transfer files.