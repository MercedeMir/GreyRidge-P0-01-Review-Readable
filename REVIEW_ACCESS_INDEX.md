# REVIEW_ACCESS_INDEX — GR-P0-01 Readable Review Mirror

This index describes the provenance, mapping, exclusions, and integrity of the readable review mirror in `GreyRidge-P0-01-Review-Readable`.

- Mirror repository: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable
- Mirror root: `GR_P0_01_CHATGPT_REVIEW_ACCESS/`
- Review status: access mirror only; `GR-P0-01` remains **PARTIAL** pending ChatGPT independent review. This repository is not an independent review and does not declare PASS.

## 1. Source identity

| Item | Value |
|---|---|
| Original handoff package | `GR_P0_01_REVIEW_HANDOFF.zip` |
| Original ZIP size | `126,239,250 B` |
| Original ZIP SHA-256 | `C4B9EE9917276149044BFD7125A9014915FBA7CC74BDB92FA5E4A29B419933FA` |
| Encrypted GitHub delivery asset | `GR_P0_01_REVIEW_HANDOFF_ENCRYPTED.zip` |
| Encrypted asset size | `126,029,518 B` |
| Encrypted asset SHA-256 | `E06D25CE7BF542115B898B526D8FBCB8ED45F3534584D22D25D7D272AC959FD4` |
| Encrypted handoff repository | https://github.com/MercedeMir/GreyRidge-P0-01-Review-Handoff |
| Original handoff report | `GR_P0_01_REVIEW_HANDOFF_REPORT.md`, `21,262 B`, SHA-256 `4B68DA4EA33660561BB5B92C196FCB2525A8F02158B258DC819BBCBD70CEE752` |
| Original 379-item inventory verification | `379/379 VERIFIED`; missing `0`, mismatched `0`, unreadable `0`, duplicate paths `0`; source inventory SHA-256 `50826537249947BAB604FA94424738F2C0BDA0C9B41AE8622B598609885F6B79` |
| Original 112-file ZIP extraction verification | `112/112` extracted file hashes match ZIP entries; mismatch `0`, missing `0` |
| Original ZIP file disposition | `108` copied byte-for-byte + `2` binary exclusions + `2` large duplicate-log exclusions = `112` |
| External original core reports outside ZIP | `3` copied byte-for-byte from `E:\Game_AI_Agent\GreyRidge` (baseline report, delivery roadmap, handoff report) |
| Mirror source copies total | `111` files; copied hash mismatch `0`; all original copies, no format conversion, no redaction |

### Original ZIP extraction check

All 112 file entries in `GR_P0_01_REVIEW_HANDOFF.zip` were extracted to a temporary directory and hashed against their ZIP entry streams: `112` matched, `0` mismatched, `0` missing. The temporary extraction directory is not part of any GitHub repository.

### Original 379-item inventory check

The original handoff inventory verification summary is mirrored at `02_EVIDENCE/01_INVENTORY/inventory_verification_summary.json`:

- `rows_total`: `379`
- `verified`: `379`
- `missing`: `0`
- `mismatched`: `0`
- `unreadable`: `0`
- `duplicate_paths`: `0`
- `duplicate_sha256_groups`: `4`
- `total_expected_bytes`: `598,446,760`

Per-row verification results: `02_EVIDENCE/01_INVENTORY/inventory_verification_results.csv`. Source inventory: `02_EVIDENCE/01_INVENTORY/p0_evidence_inventory.csv`.

## 2. Core review reports (10/10)

All ten files are byte-for-byte copies. No report conclusions, risk notes, Android debug-signing statements, UDS errors, or `PARTIAL` statuses were edited or reworded.

| # | File | Source origin | Size (B) | SHA-256 | Mirror path | Conversion |
|---:|---|---|---:|---|---|---|
| 1 | `GR_PROJECT_BASELINE_REPORT.md` | External governance original, not inside handoff ZIP | 34,474 | `5A3B00B02E366C94846E9FCDC3BD4BDFDC315BCE5DB769492A1F7F0AD4497BB2` | `01_CORE_REPORTS/GR_PROJECT_BASELINE_REPORT.md` | None |
| 2 | `GR_GAME_DELIVERY_ROADMAP.md` | External governance original, not inside handoff ZIP | 30,977 | `722AFA1D60031E3261E9A7B81709BB1420C5A0F3946C28C177277EBE80A24874` | `01_CORE_REPORTS/GR_GAME_DELIVERY_ROADMAP.md` | None |
| 3 | `GR_DESIGN_BASELINE_DECISION.md` | Handoff ZIP `00_DELIVERABLES/` | 13,144 | `4C80CD216A1AAF99247C79257AE7AB3488A1A26DEB1B47B6A7FBA6DF4148749E` | `01_CORE_REPORTS/GR_DESIGN_BASELINE_DECISION.md` | None |
| 4 | `GR_VALIDATION_PROTOCOL.md` | Handoff ZIP `00_DELIVERABLES/` | 10,931 | `523DA378575930ACC54B5A96A33E6010763A78C7E3F408951E6A3ABFAAB77A93` | `01_CORE_REPORTS/GR_VALIDATION_PROTOCOL.md` | None |
| 5 | `GR_UDS_STABILITY_PLAN.md` | Handoff ZIP `00_DELIVERABLES/` | 7,890 | `1AB21AB0C775609719E23DB6F614CF243778FF2DBE511569747E41457686AB71` | `01_CORE_REPORTS/GR_UDS_STABILITY_PLAN.md` | None |
| 6 | `GR_P0_DEFECT_REGISTER.md` | Handoff ZIP `00_DELIVERABLES/` | 19,700 | `AA2A2209EAF82CF332C788A78EC0CA9EAADE8E8A47140A6D9A77D0A830925D46` | `01_CORE_REPORTS/GR_P0_DEFECT_REGISTER.md` | None |
| 7 | `GR_P0_BASELINE_VERIFICATION.md` | Handoff ZIP `00_DELIVERABLES/` | 24,963 | `B00FADA90206AD5D66A96FD341EA70D0FAB6098DA41B3F9AAC71BCDFE1F94942` | `01_CORE_REPORTS/GR_P0_BASELINE_VERIFICATION.md` | None |
| 8 | `GR-AUTONOMOUS-CYCLE-REPORT.md` | Handoff ZIP `00_DELIVERABLES/` | 19,518 | `EA292DE7EBF70F5949EB3014CBC25B0E6D9EAEF07F8AA2885227673D25841431` | `01_CORE_REPORTS/GR-AUTONOMOUS-CYCLE-REPORT.md` | None |
| 9 | `GR_P0_EVIDENCE_MANIFEST.md` | Handoff ZIP `00_DELIVERABLES/` | 15,759 | `191991F137CBD3F9C7C29E01D36814C921CE8FA0CFB559631C29DDB816204F1F` | `01_CORE_REPORTS/GR_P0_EVIDENCE_MANIFEST.md` | None |
| 10 | `GR_P0_01_REVIEW_HANDOFF_REPORT.md` | External governance original, not inside handoff ZIP | 21,262 | `4B68DA4EA33660561BB5B92C196FCB2525A8F02158B258DC819BBCBD70CEE752` | `01_CORE_REPORTS/GR_P0_01_REVIEW_HANDOFF_REPORT.md` | None |

Rows 1, 2, and 10 are original official governance files outside the handoff ZIP; they are recorded separately in `MIRROR_FILE_MAP.csv` with `source_type=EXTERNAL_GOVERNANCE_ORIGINAL`. No content was rewritten to create them.

## 3. Key evidence directory index

All paths below are relative to the repository root.

| Review requirement | Mirror paths | Files |
|---|---|---:|
| 379-item inventory verification | `02_EVIDENCE/01_INVENTORY/inventory_verification_summary.json`, `inventory_verification_results.csv`, `p0_evidence_inventory.csv`, `handoff_copy_manifest.csv`, `final_deliverables_sha256.txt` | 5 |
| Git branch, HEAD, start/end worktree state | `02_EVIDENCE/02_GIT_PROTECTION/git_start_state.txt`, `git_end_state.txt`, `protection_recovery_records/formal_status_before.txt`, `formal_status_after.txt`, `protection_before.json`, `protection_after.json` | 6 key files |
| 25 existing worktree entries preserved | `02_EVIDENCE/02_GIT_PROTECTION/original_25_entries_comparison.txt` | 1 |
| End-state 28 entries verification basis | `02_EVIDENCE/02_GIT_PROTECTION/git_end_state.txt` (raw 28 entries), `protection_recovery_records/formal_status_after.txt`, `protection_after.json` | 3 key files |
| 8 protected files hash verification | `02_EVIDENCE/02_GIT_PROTECTION/protected_8_files_hash_comparison.txt`, `protection_recovery_records/baseline_files_manifest.json`, `protection_recovery_records/baseline_files/` | 1 + manifest + 8 baseline files |
| PC / Mobile RPAsset before/after hashes | `02_EVIDENCE/02_GIT_PROTECTION/rpasset_hash_comparison.txt`, `protection_recovery_records/rp_hashes_before.txt`, `rp_hashes_after.txt` | 3 |
| Unity auto-modification and restoration records | `02_EVIDENCE/02_GIT_PROTECTION/protection_recovery_records/auto_modified_after_build_pc/`, `auto_modified_after_build_android/`, `auto_modified_restoration_comparison.txt` | 9 |
| EditMode complete test report | `02_EVIDENCE/03_TESTS/editmode/editmode.xml`, `editmode/unity.log`, `editmode/job_result.json`, `editmode/command.txt`, `02_EVIDENCE/03_TESTS/test_verification_summary.txt` | 5 |
| PlayMode complete test report | `02_EVIDENCE/03_TESTS/playmode/playmode.xml`, `playmode/job_result.json`, `playmode/command.txt` | 3 |
| Windows Development build logs and verification | `02_EVIDENCE/04_WINDOWS/build_logs/BuildPc_unity.log`, `BuildPc_job_result.json`, `BuildPc_command.txt`, `pc-build-record.json`, `windows_evidence_summary.txt`, `02_EVIDENCE/04_WINDOWS/pc_verify.json` | 6 |
| Windows player launch/runtime verification | `02_EVIDENCE/04_WINDOWS/player_logs/player_runtime.log`, `pc_verify.log`, `player_job_result.json`, `command.txt`, `png_verify.txt` | 5 |
| Windows original 1280×720 screenshots | `02_EVIDENCE/04_WINDOWS/screenshots/pc_player_mainmenu.png`, `pc_player_battle.png`, `pc_player_blue_hero.png`, `pc_player_red_hero.png`, `pc_player_blue_red_hero.png`, `pc_player_blue_red_rts.png` | 6 PNG |
| Android Release build logs | `02_EVIDENCE/05_ANDROID/build_logs/BuildAndroid_unity.log`, `BuildAndroid_job_result.json`, `BuildAndroid_command.txt`, `android-build-record.json` | 4 |
| APK metadata, ZIP alignment, device check | `02_EVIDENCE/05_ANDROID/apk_verification/aapt2_badging.txt`, `aapt2_manifest_xmltree.txt`, `apk_zip_verify.txt`, `zipalign_check.txt`, `device_check.txt`, `android_evidence_summary.txt` | 6 |
| APK signing verification | `02_EVIDENCE/05_ANDROID/signing_verification/apksigner_verify.txt` | 1 |
| UDS stability observations and exit records | `02_EVIDENCE/06_UDS/stability_observations.md`, `02_EVIDENCE/06_UDS/task_exit_records/` | 1 + 9 |
| UDS database errors and runtime logs | `02_EVIDENCE/06_UDS/uds_logs/UDS-Service.log`, `UDS-Service-prev.log`, `Editor-UDS.log`, `Editor-UDS-prev.log`, `P0_BuildAndroid_attempt1.unity.log`, `P0_BuildPc_attempt1.unity.log`, `P0_EditMode_attempt1.unity.log`, `historical_V15B_UDS_ROOT_CAUSE_REPORT.md`; `02_EVIDENCE/06_UDS/worker_logs/` (6 files) | 14 |
| P0 defect raw evidence pointers | Core `GR_P0_DEFECT_REGISTER.md`; `02_EVIDENCE/08_REVIEW_NOTES/evidence_cross_reference.md`; `02_EVIDENCE/08_REVIEW_NOTES/unresolved_items.md`; `02_EVIDENCE/04_WINDOWS/screenshots/` | Cross-referenced in core report and review notes |
| Original handoff integrity records | `02_EVIDENCE/07_HASHES/handoff_sha256.txt`, `02_EVIDENCE/07_HASHES/missing_evidence_register.csv`, `02_EVIDENCE/README_REVIEW_HANDOFF.md` | 3 |
| Art acceptance evidence (V14/V15A/V15B) | **NOT_FOUND_IN_SOURCE** — see `MISSING_FROM_SOURCE_REGISTER.csv` | 0 |

Directory totals in `02_EVIDENCE/`: `01_INVENTORY` 5, `02_GIT_PROTECTION` 31, `03_TESTS` 8, `04_WINDOWS` 17, `05_ANDROID` 11, `06_UDS` 24, `07_HASHES` 2, `08_REVIEW_NOTES` 2, plus 1 original handoff README = **101 files**.

## 4. Excluded ZIP files and unavailable items

### Excluded from the readable mirror (still present in original handoff ZIP)

| Original ZIP relative path | Size (B) | SHA-256 | Disposition | Reason |
|---|---:|---|---|---|
| `04_WINDOWS/build_artifact/GreyRidgeFrontline_P0_01_Win64.exe` | 575,488 | `729E4487C655A72B64E6C69E5BBACC3B61FC2B672497017D4F0B624D585EB3AB` | `EXCLUDED_BINARY` | Windows executable binary, not text-readable evidence; build logs, build record, player verification, and `pc_verify.json` are mirrored. |
| `05_ANDROID/GreyRidgeFrontline_P0_01_Android.apk` | 121,889,456 | `93CE93E2648627185970FE7253277266665E256F19F3FF38106BBB250E57D3B5` | `EXCLUDED_BINARY` | 121.9 MB APK binary; cannot be a normal GitHub repository file and is not needed for readable review; APK metadata, signing, and zipalign records are mirrored. |
| `03_TESTS/playmode/unity.log` | 39,432,533 | `D87D2F2544CA7CCE1F7EF7F1E41A57D10ABC92DFA1DE4154FB6DB3206191A919` | `EXCLUDED_LARGE_LOG_DUPLICATE` | 39.4 MB complete Unity runner log duplicated by SHA in `06_UDS`; complete test report `03_TESTS/playmode/playmode.xml` (3,697,173 B) is mirrored. |
| `06_UDS/uds_logs/P0_PlayMode_attempt1.unity.log` | 39,432,533 | `D87D2F2544CA7CCE1F7EF7F1E41A57D10ABC92DFA1DE4154FB6DB3206191A919` | `EXCLUDED_LARGE_LOG_DUPLICATE` | Same duplicate 39.4 MB Unity runner log; not separately mirrored. |

The four excluded files are still within the original handoff ZIP and encrypted release; this mirror records their original paths, sizes, and SHA-256 values in `MIRROR_FILE_MAP.csv`. No original evidence was modified or deleted.

### NOT_FOUND_IN_SOURCE (not present in original handoff ZIP)

| Item | Status | Detail |
|---|---|---|
| V14 ArmorFactory raw visual acceptance screenshots and independent review record | `NOT_FOUND_IN_SOURCE` | Not in the 112-file original handoff ZIP; not fabricated. |
| V15A ArtilleryFactory raw visual acceptance screenshots and independent review record | `NOT_FOUND_IN_SOURCE` | Not in the 112-file original handoff ZIP; not fabricated. |
| V15B ResearchCenter 52 raw 1280×720 PNGs, 6 comparison composites, CLOSEOUT record | `NOT_FOUND_IN_SOURCE` | Not in the 112-file original handoff ZIP; only `historical_V15B_UDS_ROOT_CAUSE_REPORT.md` exists and it is a UDS investigation report, not visual acceptance evidence; not fabricated. |

Additional machine-readable register: `MISSING_FROM_SOURCE_REGISTER.csv`.

## 5. Mirror file hashes and source mapping

- `MIRROR_FILE_MAP.csv`: 115 data rows = 112 original ZIP files + 3 external governance core reports. Columns: `source_type`, `source_path`, `original_rel_path_in_zip`, `original_size`, `original_sha256`, `mirror_rel_path`, `mirror_size`, `mirror_sha256`, `disposition`, `reason`.
- `REVIEW_ACCESS_SHA256SUMS.txt`: one SHA-256 line for every file in this repository except the checksum file itself (116 files at generation time; 111 original copies + 5 generated metadata files: `README.md`, `REVIEW_ACCESS_INDEX.md`, `MIRROR_FILE_MAP.csv`, `MISSING_FROM_SOURCE_REGISTER.csv`, `.gitattributes`).
- `.gitattributes` sets `* -text` to disable Git line-ending normalization, ensuring GitHub Raw blobs remain byte-identical to the copied originals.
- All 111 copied source files were compared against their originals during mirror construction: `111/111` SHA-256 match, `0` mismatch.
- No format conversion was performed. No redacted copy was needed or created.

## 6. Sensitive-content check

- Scanned all 104 text-format files extracted from the original ZIP plus the 3 external governance core reports (`107` source text files) for common token, API key, private key, password assignment, and secret patterns, including the previously used handoff password pattern.
- Result: `0` hit groups. No credential, token, private key, or decryption password is present in the mirror.
- No encrypted ZIP, APK, EXE, password, or token was added to this repository.
- Binary PNG screenshots are original Windows player captures from the handoff ZIP; no screenshots were added from outside the source package.

## 7. Notes for independent review

- The mirror does not resolve any P0 defect, does not modify design baseline numbers, does not change Unity settings, and does not claim final PASS.
- `GR-P0-01` status remains **PARTIAL**; Android device verification remains **NOT TESTED / BLOCKED** in the preserved evidence; Android APK signing record remains Debug certificate, not production signing; UDS root cause remains unfixed in the preserved evidence.
- Review access verification results (GitHub pages, Raw URLs, API content checks, hash verification) are recorded in the separate recovery delivery report produced with this mirror.