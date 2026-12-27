# GreyRidge GR-P0-01 Independent Review — Readable Access Mirror

Public, read-only, text-first access mirror for ChatGPT independent review of `GR-P0-01 / FOUNDATION-STABILIZATION` in **Grey Ridge Frontline (`灰脊战线`)**.

This repository is an **access mirror only**. It is not an independent review and does not declare `GR-P0-01` PASS. The project remains **PARTIAL** pending ChatGPT independent review.

## Why this repository exists

The original evidence package was delivered as a 126 MB AES-256 encrypted GitHub Release asset:

- Original encrypted handoff repository: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Handoff
- Original Release: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Handoff/releases/tag/GR-P0-01-INDEPENDENT-REVIEW
- Original encrypted asset: `GR_P0_01_REVIEW_HANDOFF_ENCRYPTED.zip` (126,029,518 B)
- Original inner handoff ZIP: `GR_P0_01_REVIEW_HANDOFF.zip` (126,239,250 B, SHA-256 `C4B9EE9917276149044BFD7125A9014915FBA7CC74BDB92FA5E4A29B419933FA`)

This repository lets a reviewer read the core reports, evidence records, logs, XML, CSV, JSON and Windows screenshots directly through GitHub file pages and Raw URLs, without downloading the large encrypted attachment and without any chat attachment upload.

## Direct entry points

- Repository: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable
- Review index: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/REVIEW_ACCESS_INDEX.md
- Review index (Raw): https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/REVIEW_ACCESS_INDEX.md
- Checksum list: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/REVIEW_ACCESS_SHA256SUMS.txt
- Checksum list (Raw): https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/REVIEW_ACCESS_SHA256SUMS.txt
- Source-to-mirror map: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/MIRROR_FILE_MAP.csv
- Missing-in-source register: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/MISSING_FROM_SOURCE_REGISTER.csv

## Recommended review order

1. [GR_P0_01_REVIEW_HANDOFF_REPORT.md](01_CORE_REPORTS/GR_P0_01_REVIEW_HANDOFF_REPORT.md) — handoff summary and evidence entry point.
2. [GR-AUTONOMOUS-CYCLE-REPORT.md](01_CORE_REPORTS/GR-AUTONOMOUS-CYCLE-REPORT.md) — P0 cycle report.
3. [GR_P0_BASELINE_VERIFICATION.md](01_CORE_REPORTS/GR_P0_BASELINE_VERIFICATION.md) — baseline and verification record.
4. [GR_P0_DEFECT_REGISTER.md](01_CORE_REPORTS/GR_P0_DEFECT_REGISTER.md) — P0 defect register, including unresolved and unverified items.
5. [GR_DESIGN_BASELINE_DECISION.md](01_CORE_REPORTS/GR_DESIGN_BASELINE_DECISION.md) — design baseline decision, still awaiting independent ruling.
6. [GR_VALIDATION_PROTOCOL.md](01_CORE_REPORTS/GR_VALIDATION_PROTOCOL.md) — validation protocol.
7. [GR_UDS_STABILITY_PLAN.md](01_CORE_REPORTS/GR_UDS_STABILITY_PLAN.md) — UDS stability plan and unresolved root cause.
8. [GR_P0_EVIDENCE_MANIFEST.md](01_CORE_REPORTS/GR_P0_EVIDENCE_MANIFEST.md) — evidence manifest.
9. [GR_PROJECT_BASELINE_REPORT.md](01_CORE_REPORTS/GR_PROJECT_BASELINE_REPORT.md) — pre-P0 project baseline.
10. [GR_GAME_DELIVERY_ROADMAP.md](01_CORE_REPORTS/GR_GAME_DELIVERY_ROADMAP.md) — delivery roadmap.

## Directory index

| Path | Files | Contents |
|---|---:|---|
| `01_CORE_REPORTS/` | 10 | Ten required core reports, byte-for-byte copies |
| `02_EVIDENCE/01_INVENTORY/` | 5 | 379-item inventory verification, copy manifest, deliverables checksum |
| `02_EVIDENCE/02_GIT_PROTECTION/` | 31 | Git start/end state, 25-entry comparison, 8 protected-file and RPAsset hashes, protection/recovery records |
| `02_EVIDENCE/03_TESTS/` | 8 | EditMode XML/log/result, PlayMode XML/result, test verification summary |
| `02_EVIDENCE/04_WINDOWS/` | 17 | Build logs/records, player logs, `pc_verify.json`, 6 original 1280×720 PNG screenshots |
| `02_EVIDENCE/05_ANDROID/` | 11 | Release build logs/record, APK metadata, signature and zipalign verification |
| `02_EVIDENCE/06_UDS/` | 24 | UDS/Worker logs, task exit records, stability observations, historical V15B UDS root-cause report |
| `02_EVIDENCE/07_HASHES/` | 2 | Original handoff hash list and missing-evidence register |
| `02_EVIDENCE/08_REVIEW_NOTES/` | 2 | Evidence cross-reference and unresolved items |
| `02_EVIDENCE/README_REVIEW_HANDOFF.md` | 1 | Original handoff README |
| `MIRROR_FILE_MAP.csv` | 1 | Row-by-row source/mirror mapping for all 112 ZIP files plus 3 external core reports |
| `MISSING_FROM_SOURCE_REGISTER.csv` | 1 | Art evidence explicitly marked `NOT_FOUND_IN_SOURCE` |
| `REVIEW_ACCESS_INDEX.md` | 1 | Detailed provenance, exclusions and integrity index |
| `REVIEW_ACCESS_SHA256SUMS.txt` | 1 | SHA-256 for every other file in this repository |
| `.gitattributes` | 1 | Disables Git line-ending normalization (`* -text`) so Raw blobs stay byte-identical |

## Source and integrity summary

- Handoff ZIP extraction check: `112/112` file hashes match the original ZIP entries.
- Mirror original copies: `108/112` ZIP files copied byte-for-byte, plus `3` original governance core reports that are outside the ZIP.
- Excluded from the readable mirror: `2` binary files (Windows EXE, Android APK) and `2` identical 39,432,533 B PlayMode Unity runner logs. Their original paths, sizes and SHA-256 values remain recorded in `MIRROR_FILE_MAP.csv`.
- Format conversion / redaction: **none**. All copied source files are byte-identical to their originals.
- Line-ending safety: `.gitattributes` sets `* -text`; files are stored unnormalized so GitHub Raw bytes match the originals exactly.
- Sensitive-content scan: 104 extracted text files plus 3 external core reports scanned for credentials/tokens/keys/passwords; 0 hits.
- No decryption password, token, private key, encrypted ZIP, APK or EXE is published here.
- V14/V15A/V15B raw visual screenshots and acceptance records are **NOT_FOUND_IN_SOURCE** in the original handoff ZIP; see `MISSING_FROM_SOURCE_REGISTER.csv`. No replacement images were fabricated.

## Verification

- Verify any file against `REVIEW_ACCESS_SHA256SUMS.txt`.
- For a raw file, use: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/<relative-path>`.
- For a GitHub file page, use: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/<relative-path>`.
- Full source provenance and exclusions are documented in `REVIEW_ACCESS_INDEX.md` and `MIRROR_FILE_MAP.csv`.