# GR-P0-01 独立审查证据交接包说明（README_REVIEW_HANDOFF）

- 任务编号：`GR-P0-01-REVIEW-HANDOFF`
- 对应阶段：`GR-P0-01 / FOUNDATION-STABILIZATION`
- 生成日期：2026-12-27（Asia/Shanghai）
- 交接状态：**READY_FOR_CHATGPT_INDEPENDENT_REVIEW**（仅表示证据包整理完成，**不表示 GR-P0-01 最终验收 PASS**）
- 治理目录：`E:\Game_AI_Agent\GreyRidge`
- 交接目录：`E:\Game_AI_Agent\GreyRidge\GR_P0_01_REVIEW_HANDOFF`
- 原始证据根：`E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE`、正式工程只读引用 `E:\Game_AI_Agent\GreyRidgeGame\Logs` 与历史只读文档
- 最终报告：`E:\Game_AI_Agent\GreyRidge\GR_P0_01_REVIEW_HANDOFF_REPORT.md`
- ZIP 压缩包：`E:\Game_AI_Agent\GreyRidge\GR_P0_01_REVIEW_HANDOFF.zip`（大小与 SHA-256 见最终报告及同目录 `GR_P0_01_REVIEW_HANDOFF_PACKAGE_SHA256.txt`，位于 ZIP 外以避免自引用）

## 1. 本包用途与执行边界

本包只整理 P0-01 已经存在的原始文件，供 ChatGPT 独立判断 `PASS / PARTIAL / BLOCKED / FAIL`，不依赖 MainAgent 的结论性描述。本次交接：

- **未修改** `E:\Game_AI_Agent\GreyRidgeGame` 正式工程任何文件；未修改/删除/移动原始证据。
- **未运行 Unity**、未重跑 EditMode/PlayMode、未重新构建 PC/Android、未修复任何缺陷、未启动美术返工或 P1。
- 原始文件仅复制到本目录；派生对照/索引文件均为只读整理产物，每个派生文件旁均标注原始证据路径，未用说明文件替代原始证据。
- 边界提示：Windows 自动启动成功不等于完整人工游戏体验验收；Android APK 为 **Android Debug certificate; NOT production signing.**，设备运行状态保持 **NOT TESTED / BLOCKED**；UDS 根因未修复，本轮未挂起不等于已解决。

## 2. 目录结构与内容

| 目录/文件 | 内容 | 主要来源 |
|---|---|---|
| `00_DELIVERABLES/` | 7 份正式交付文档逐字节副本（`GR_DESIGN_BASELINE_DECISION.md`、`GR_VALIDATION_PROTOCOL.md`、`GR_UDS_STABILITY_PLAN.md`、`GR_P0_DEFECT_REGISTER.md`、`GR_P0_BASELINE_VERIFICATION.md`、`GR-AUTONOMOUS-CYCLE-REPORT.md`、`GR_P0_EVIDENCE_MANIFEST.md`） | `E:\Game_AI_Agent\GreyRidge\` 原件 |
| `01_INVENTORY/` | 原始 `p0_evidence_inventory.csv`、`final_deliverables_sha256.txt`；整理产物 `inventory_verification_results.csv`（379 行逐项核验）、`inventory_verification_summary.json`、`handoff_copy_manifest.csv`（94 个原始复制件源→副本哈希对照） | `P0_01_EVIDENCE\manifests\` |
| `02_GIT_PROTECTION/` | `git_start_state.txt`、`git_end_state.txt`、`original_25_entries_comparison.txt`、`protected_8_files_hash_comparison.txt`、`rpasset_hash_comparison.txt`；`protection_recovery_records/` 完整复制 `P0_01_EVIDENCE\protection\`（before/after JSON/MD/原始 status/RP 哈希、8 文件基准备份及清单、PC/Android 自动改写归档与 diff、`auto_modified_restoration_comparison.txt`） | `P0_01_EVIDENCE\protection\`、正式工程只读哈希与 `git status` |
| `03_TESTS/editmode/`、`03_TESTS/playmode/` | 原始 `editmode.xml`/`playmode.xml`、`unity.log`、`job_result.json`、`command.txt`；`test_verification_summary.txt` | `P0_01_EVIDENCE\jobs\{EditMode,PlayMode}\attempt1\` |
| `04_WINDOWS/` | `build_logs/`（BuildPc 日志/执行记录/`pc-build-record.json`/`windows_evidence_summary.txt`）、`build_artifact/GreyRidgeFrontline_P0_01_Win64.exe`、`player_logs/`（播放器验证日志/执行记录/`png_verify.txt`）、`pc_verify.json`、`screenshots/`（6 张原始 1280×720 PNG） | `P0_01_EVIDENCE\jobs\BuildPc`、`jobs\PCPlayer`、`builds\PC\attempt1` |
| `05_ANDROID/` | `build_logs/`（BuildAndroid 日志/执行记录/`android-build-record.json`）、`GreyRidgeFrontline_P0_01_Android.apk`（121,889,456 B）、`apk_verification/`（aapt2/xmltree/zipalign/zip/device_check 与摘要）、`signing_verification/apksigner_verify.txt` | `P0_01_EVIDENCE\jobs\BuildAndroid`、`builds\Android\attempt1` |
| `06_UDS/` | `uds_logs/`（本轮 `UDS-Service*.log`、`Editor-UDS*.log`、四个 P0 `unity.log` 副本、历史 `UDS_ROOT_CAUSE_REPORT` 副本）、`worker_logs/`（HW0/HW1 原始 worker 与 UDS 日志）、`task_exit_records/`、`stability_observations.md` | `GreyRidgeGame\Logs\`、`P0_01_EVIDENCE\jobs\`、历史 `Docs\Evidence\VISUAL_15B_CLOSEOUT\UDS_ROOT_CAUSE_REPORT.md` |
| `07_HASHES/` | `handoff_sha256.txt`（交接目录内除自身外所有文件 SHA-256）、`missing_evidence_register.csv`（表头，0 行缺失）；ZIP 大小与 SHA-256 单独见治理目录 `GR_P0_01_REVIEW_HANDOFF_PACKAGE_SHA256.txt`（位于 ZIP 外） | 本次交接整理产物 |
| `08_REVIEW_NOTES/` | `evidence_cross_reference.md`（EV-001 至 EV-011，指向原始证据）、`unresolved_items.md`（未决事项与状态分类） | 本次交接整理产物 |

## 3. 核验摘要（详见 `GR_P0_01_REVIEW_HANDOFF_REPORT.md`）

- 379 项证据清单逐项核验：**379/379 VERIFIED**；缺失 0、大小不符 0、SHA-256 不符 0、不可读 0、重复路径 0；4 组相同 SHA-256 为合法重复文件（前后 RP 哈希记录同文件内容；MonoBleedingEdge 多版本同名运行库），不构成缺失或异常。
- 原始复制件：**94/94** 副本与源文件哈希一致；7 份交付文档均逐字节复制成功。
- Git 保护：原 25 条工作区状态逐项对照 **25/25 PRESENT**，缺失 0；结束态 28 条 = 原 25 + 3 条授权新增（` M README.md`、`?? Assets/Editor/P0Verification.meta`、`?? Assets/Editor/P0Verification/`）；未授权新增 0；分支/HEAD 前后一致（`wp/integrate-v035` @ `c5ff493b99dd882b4b13234d3d3be43db062576b`）；无提交/Push/Merge/切分支。
- 8 个受保护文件：基线备份与移交时正式工程只读哈希 **8/8 MATCH**；PC/Mobile RPAsset 起点/结束哈希一致；Unity 构建自动改写 5 次（PC 3 文件、Android 2 文件）均已归档并逐字节恢复到基线。
- EditMode **362/362 PASS**；PlayMode **51/51 PASS**；均 attempt1、exit 0、无失败/跳过/异常、无超时/重试。
- Windows Development 构建 Succeeded、exit 0、EXE 575,488 B；播放器自动启动 exit 0、`pc_verify.json ok=true`、6 张 1280×720 PNG 有效（8/8 槽、8/8 PBR、8/8 三通道、0/0 fallback）。
- Android Release 配置构建 Succeeded、exit 0、APK 121,889,456 B；包名 `com.greyridge.frontline`、versionCode 40、versionName 0.40、minSdk 29、targetSdk 36、仅 arm64-v8a、zipalign 通过、v2 签名验证通过、**Android Debug certificate; NOT production signing.**；设备运行 **NOT TESTED / BLOCKED**。
- UDS：本轮 5 个执行记录均 exit 0、无挂起/超时/重试，但 Android 构建日志出现 1 条 Worker 0 连接超时警告，且 `UDS-Service.log`/Worker UDS 日志仍报 `Failed to open database: 6`/`udsdb_open`，**根因未修复**，环境风险仍存在。

## 4. 大文件与未纳入 ZIP 项说明

- **已纳入**：APK 原始文件（121,889,456 B，SHA-256 `93CE93E2648627185970FE7253277266665E256F19F3FF38106BBB250E57D3B5`）与 Windows EXE 本体（575,488 B，SHA-256 `729E4487C655A72B64E6C69E5BBACC3B61FC2B672497017D4F0B624D585EB3AB`）均已复制进本目录并纳入 ZIP。
- **未纳入 ZIP（明确列出）**：完整 PC 构建运行时目录 `E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE\builds\PC\attempt1\`（316 个文件，总计 428,963,524 B，包含 Data/MonoBleedingEdge/D3D12/BackUp 等大型运行时文件；构建记录 totalSize 428,962,515 B）。该目录为原始可访问交付位置，本机只读保留；逐文件 SHA-256 在 `01_INVENTORY/p0_evidence_inventory.csv` 中全部核验通过；EXE 本体与构建记录已单独复制进本包。
- 交接包 ZIP 自身大小与 SHA-256 单独记录在 `E:\Game_AI_Agent\GreyRidge\GR_P0_01_REVIEW_HANDOFF_PACKAGE_SHA256.txt`（位于 ZIP 外，避免自引用）及最终报告。

## 5. 独立复核方法

1. 解压 `GR_P0_01_REVIEW_HANDOFF.zip`，核对 ZIP SHA-256（见最终报告）。
2. 使用 `07_HASHES/handoff_sha256.txt` 对目录内文件计算 SHA-256 比对（`Get-FileHash -Algorithm SHA256`）。
3. 打开 `01_INVENTORY/inventory_verification_results.csv` 复核 379 项原始证据；打开 `02_GIT_PROTECTION/original_25_entries_comparison.txt` 逐条核对原 25 条；打开 `03_TESTS/`、`04_WINDOWS/`、`05_ANDROID/`、`06_UDS/` 原始日志/XML；打开 `08_REVIEW_NOTES/evidence_cross_reference.md` 与 `unresolved_items.md`。
4. 所有结论由 ChatGPT 独立判定；本包不包含任何最终 PASS/PARTIAL/BLOCKED/FAIL 裁定。