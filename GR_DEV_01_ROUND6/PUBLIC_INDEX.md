# GR_DEV_01_ROUND6 Public Index

Repository: `MercedeMir/GreyRidge-P0-01-Review-Readable` · Branch: `gr-dev-01-round6` · DEV HEAD: `85eca1c944b894749c5a226c69a52797d4e4b160` · Formal HEAD (unchanged): `90dde4078dbe311ead4e6c92a214cd12d2270012`

## Reconciled statistics

| Metric | Value |
|---|---|
| payloadFileCount | 252 |
| payloadBytes | 272508167 |
| indexEntryCount | 254 |
| sha256sumsEntryCount | 254 |
| indexMetadataFileCount | 5 |
| indexMetadataBytes | 108748 |
| repositoryTreeFileCount | 257 |
| repositoryTreeBytes | 272616915 |

Metadata files (not payload): `MANIFEST.json`, `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md`, `sha256sums.txt`, `REVIEW_ACCESS/PREVIEW_MANIFEST.json`.

`PUBLIC_INDEX.json.files` / `sha256sums.txt` include payload + `MANIFEST.json` + `REVIEW_ACCESS/PREVIEW_MANIFEST.json`; they exclude `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md` and `sha256sums.txt` because these three are derived/self-description files. `repositoryTreeFileCount/Bytes` is the actual Git tree total and equals payload + all 5 metadata files.

## Review access

- Independent review report: `GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md`
- Preview manifest: `REVIEW_ACCESS/PREVIEW_MANIFEST.json`
- JPEG previews: `REVIEW_ACCESS/previews_jpeg/*.jpg` (10 separate files)
- Base64 text previews: `REVIEW_ACCESS/previews_base64/*.b64.txt` (10 separate Raw-readable text files)

## Tracks

| Track | Entry | What |
|---|---|---|
| Report | `GR-DEV-01-ROUND6-FINAL-REPORT.md` | Round 6 final report and verdicts |
| Independent review | `GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md` | Parser fix, stats reconciliation, preview access report |
| A | `A_VISUAL_STANDARD/visual_standard.md` | Unified visual standard + existing asset audit |
| B | `B_GROUND_V8/screenshots/` | V8 ground viewpoints + textures |
| C | `C_VEGETATION/screenshots/` | Broadleaf / conifer / dead tree / shrub samples |
| D | `D_ROCKS/screenshots/` | R6 rock samples |
| E | `E_HOUSES/screenshots/` | R6 house sample |
| F | `F_RUINS/screenshots/` | R6 ruin sample |
| G | `G_V14_R53/screenshots/` | V14 R5.3 refinement |
| H | `H_INTEGRATION/screenshots/` | Same-scene RTS integration |
| I | `I_PERFORMANCE/` | Performance CSVs and verdicts (Combat round 3 52.10ms remains PARTIAL) |
| J | `J_PLAYMODESTABILITY/stability_summary.json` | 3 consecutive full single-process PlayMode 74/74 XML; verdict remains PARTIAL (historical hang root cause unresolved) |
| K | `K_ANDROID_SHADER/` | Android build + shader verification (4 Unsupported warnings remain; PARTIAL) |
| L | `L_UI/` | PC UI PASS; Android real-device UI BLOCKED |
| M | `M_BUILD_TESTS/` | PC/Android build records, EditMode 399/399 XML, corrected test summary |
| N | `N_PROTECTION_GIT/` | Formal project protection + DEV Git commit report |

All 26 visual PNGs are real Unity renders; visual verdicts remain PARTIAL pending independent review. Publication/statistics fixes do not change Round 6 verdicts.
