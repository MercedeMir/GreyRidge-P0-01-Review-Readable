# GR-P0-06R — REVIEW ACCESS INDEX

- Repository: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable` (branch `main`)
- This stage directory: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_06R`
- Formal project: `E:\Game_AI_Agent\GreyRidgeGame` / branch `wp/integrate-v035` (not pushed/merged/rebased)
- Review status: execution evidence complete; **awaiting independent ChatGPT technical/art verdict**. MainAgent has not signed art PASS, battlefield PASS or GR-P0 final PASS. Android remains BLOCKED. P1 has not started.

## 1. Start here

| 内容 | 公开链接 |
|---|---|
| GR-P0-06R Closeout Report | https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06R/GR_P0_06R_CLOSEOUT_REPORT.md |
| 本访问索引 | https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06R/REVIEW_ACCESS_INDEX.md |
| 匿名回读 JSON（最终计数口径） | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06R/06_GITHUB_READBACK/readback_verification.json` |
| 本地提交记录（含后续补提交） | https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06R/05_PROTECTION/commit_info.md |
| 本地提交文件清单 | https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06R/05_PROTECTION/gr_p0_06r_commit_main_files.txt |

## 2. 旧 attempt18 来源调查 & 新 RC 来源对账（`01_BUILD_PROVENANCE/`）

| 内容 | 相对路径 |
|---|---|
| 旧 attempt18 调查报告（结论 PROVENANCE_UNVERIFIED） | `01_BUILD_PROVENANCE/attempt18_provenance_investigation.md` |
| 来源校验 JSON | `01_BUILD_PROVENANCE/provenance_verification.json` |
| 旧 attempt18 原始构建记录 | `01_BUILD_PROVENANCE/attempt18_pc-build-record.json` |
| 旧 attempt18 构建日志摘录 | `01_BUILD_PROVENANCE/attempt18_build_log_excerpt.txt` |
| 旧 p006_attempt6 启动命令 / 日志摘录 / verify 摘要 | `01_BUILD_PROVENANCE/p006_attempt6_command.txt`, `p006_attempt6_player_log_excerpt.txt`, `p006_attempt6_verify_summary.json` |
| 新 RC 来源汇总 JSON | `01_BUILD_PROVENANCE/rc_build_provenance_summary.json` |
| 新 RC vs 旧 attempt18 对比（含 EXE stub 同哈希解释） | `01_BUILD_PROVENANCE/rc_vs_attempt18_comparison.md` |
| GR-P0-06 commit_info 纠错凭证（JSON / MD） | `01_BUILD_PROVENANCE/gr_p0_06_commit_info_correction.json`, `gr_p0_06_commit_info_correction.md` |

关键结论：旧 attempt18 记录 `task=GR-P0-05` / `bundleVersion=0.44-p0-05-pc-verify` / `gitHead=ce35eaa`，构建时间早于 GR-P0-06 主提交 `00e8267` 且无构建时源码哈希清单，故标 `PROVENANCE_UNVERIFIED`；新 RC `task=GR-P0-06R` / `bundleVersion=0.44-p0-06r-pc-verify` / `gitHead=ef325f4` 具独立来源链。EXE stub 与旧版同为 `729e4487...b3ab`（Unity 通用启动器），身份以 `globalgamemanagers` 字符串载荷、`boot.config`、构建记录与 BOOT 日志为准。

## 3. 测试回归（`02_TESTS/`）

| 内容 | 路径 |
|---|---|
| 测试汇总 JSON | `02_TESTS/test_summary.json` |
| CompileCheck（job_result + 完整日志） | `02_TESTS/compilecheck/job_result.json`, `02_TESTS/compilecheck/unity.log.gz` |
| EditMode 全量 XML 362/362 + 日志 | `02_TESTS/editmode/editmode.xml`, `02_TESTS/editmode/job_result.json`, `02_TESTS/editmode/unity.log.gz` |
| P0 专项 PlayMode XML 20/20 + 日志 | `02_TESTS/playmode_targeted/playmode_targeted.xml`, `02_TESTS/playmode_targeted/job_result.json`, `02_TESTS/playmode_targeted/unity.log.gz` |
| 全量 PlayMode XML 71/71 + 日志 | `02_TESTS/playmode_full/playmode.xml`, `02_TESTS/playmode_full/job_result.json`, `02_TESTS/playmode_full/unity.log.gz` |

## 4. 新 RC 构建与实跑（`03_BUILD_AND_RUN/`）

| 内容 | 路径 |
|---|---|
| 新 RC 构建记录 | `03_BUILD_AND_RUN/build_attempt1/build_record.json`, `pc-build-record.json` |
| 构建源清单 / 源码哈希 / 脏工作区状态与 712 项哈希 | `03_BUILD_AND_RUN/build_attempt1/source_manifest.json`, `source_sha256.csv`, `build_worktree_status_porcelain.txt`, `build_worktree_dirty_hashes.csv`, `build_git_state.json` |
| 构建完整日志（gzip）与 job 结果 | `03_BUILD_AND_RUN/build_attempt1/build.log.gz`, `job_result.json` |
| EXE 与数据载荷哈希 | `03_BUILD_AND_RUN/build_attempt1/build_exe_sha256.txt`, `build_payload_sha256.csv` |
| 正式实跑 attempt2（verify / perf / 完整 player 日志 / 摘要） | `03_BUILD_AND_RUN/pc_run_p006r_attempt2/` |
| attempt1 复跑核验（完整 JSON/verify/player 日志 + 说明） | `03_BUILD_AND_RUN/pc_run_p006r_attempt1_repeat_check/` |
| 性能对比 JSON / MD | `03_BUILD_AND_RUN/perf_comparison.json`, `perf_comparison.md` |

- build EXE SHA-256 == runtime EXE SHA-256 == `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`。
- 本次构建产物二进制（约 546.6 MB）保留在正式工程本地 `Docs/Evidence/GR_P0_06R/build/PC/attempt1/`，未纳入 Git 提交，也不在公开仓库；公开的是构建记录、源清单、完整日志与上述哈希与载荷核对证据。
- 性能说明：attempt1 `combat_effects` 出现单帧 104.96 ms 离群峰，同 EXE 立即复跑 attempt2 恢复 91.35 FPS / max 23.78 ms；作一次性环境抖动处理，不宣称性能提升，不外推其它 PC 配置；`batches=NA`；Android BLOCKED。

## 5. 真实 Unity 运行截图（`04_RUNTIME_CAPTURES/`）

- 目录：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_06R/04_RUNTIME_CAPTURES`
- 130 张 PNG，全部来自新 RC `p006r_attempt2` 的真实 Unity URP Windows Development Player 运行；`capture_manifest.csv` 记录 name/bytes/width/height/sha256。
- 代表性文件：
  - 1280×720 战斗 HUD：`PC_run_1280x720_battle.png`
  - 1600×900 战斗 HUD：`PC_run_1600x900_battle.png`
  - 1280×720 / 1600×900 科技展开：`PC_run_1280x720_tech_expanded.png`, `PC_run_1600x900_tech_expanded.png`
  - 结算界面：`PC_run_1280x720_settlement.png`
  - 静态性能场景：`PERF_static_battlefield.png`, `PERF_multi_units.png`, `PERF_combat_effects.png`
  - P0-06 视觉成果保留+新 RC 实拍：`AB_1280x720_overview_Legacy_P0_04.png`, `AB_1280x720_overview_P0_05.png`, `AB_1600x900_overview_Legacy_P0_04.png`, `AB_1600x900_overview_P0_05.png`, `ENV_highland_NC_front.png`, `ENV_road_near.png`, `ENV_ruin_North_near.png`, `ENV_vegetation_north_near.png`, `P006_house_A_settlement.png`, `V14_R4_BlueRed_same_frame.png`, `V15A_R4_BlueRed_same_frame.png`, `V15B_R4_BlueRed_same_frame.png` 等
- 来源说明：`04_RUNTIME_CAPTURES/CAPTURE_SOURCE.md`

## 6. 保护文件、用户快照与进程（`05_PROTECTION/`）

| 内容 | 路径 |
|---|---|
| 8 个保护文件最终哈希与汇总 | `05_PROTECTION/protected_hashes_final.csv`, `protected_hashes_final_summary.txt` |
| 用户既有未提交文件 718/718 快照保全核验 | `05_PROTECTION/user_snapshot_preservation_check.json` |
| 进程清理记录（Unity/Player 残留 0） | `05_PROTECTION/processes_final.csv`, `process_cleanup_summary.txt` |
| Git 历史父子关系核验 | `05_PROTECTION/git_commit_relationships.json`, `git_commit_relationship_check.md` |
| 提交前状态记录 | `05_PROTECTION/git_head_before_commit.txt`, `git_branch.txt`, `git_status_before_commit_short.txt`, `git_status_before_commit_porcelain_uall.txt` |
| 本地提交记录与文件清单 | `05_PROTECTION/commit_info.md`, `05_PROTECTION/gr_p0_06r_commit_main_files.txt`, 后续 `gr_p0_06r_commit_supplement_files.txt` / `gr_p0_06r_commit_readback_files.txt` |

## 7. GR-P0-06 纠错与旧历史保留

- 已同步纠正后的公开文件：
  - `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/12_GIT_PROTECTION/commit_info.md`（SHA-256 `feab8f0cc815dfce51852b3b6ac93f1bb44a4f450d947eba8d646d3585b3b563`；不再含字面占位符）
  - `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/13_HASHES/GR_P0_06_SHA256SUMS.txt`（SHA-256 `e4bd818a3e4a0958002efc09c7e53fc42ea83912d7c369777f9930351c4aa437`）
- 旧 `GR_P0_06/14_GITHUB_READBACK/readback_verification.json` 是纠错前历史快照，**保持原样、不覆盖**；其旧的 commit_info 哈希不再对应当前纠错版文件属于预期历史状态。请以 `GR_P0_06R/06_GITHUB_READBACK/readback_verification.json` 查看最新全仓匿名回读口径与结果。

## 8. 哈希清单（`07_HASHES/`）

- `07_HASHES/GR_P0_06R_SHA256SUMS.txt`：除自身与 `06_GITHUB_READBACK/readback_verification.json` 外，公开 `GR_P0_06R/` 全部证据文件 SHA-256。
- `07_HASHES/source_asset_sha256.csv`：关键运行时源码、R4 FBX、V5 地表、V4/V2 贴图与生成脚本的 SHA-256（证明美术/运行时资产冻结）。
- `03_BUILD_AND_RUN/build_attempt1/build_payload_sha256.csv`：新 RC 构建数据载荷文件哈希。
- `04_RUNTIME_CAPTURES/capture_manifest.csv`：130 张官方截图逐张字节/尺寸/SHA-256。

## 9. 匿名回读统计口径（不混用）

`06_GITHUB_READBACK/readback_verification.json` 分别给出以下字段，避免历史阶段出现的统计口径不一致：

1. `github_api_file_tree_total` — GitHub API `git/trees/main?recursive=1` 返回的全仓库 blob 总数（含此前所有阶段与本次新增）。
2. `p0_06r_added_files_in_github_tree` — 文件树中 `GR_P0_06R/` 前缀文件总数（含 readback JSON 自身）。
3. `p0_06r_files_verified_excluding_self_json` — 剔除自生成 readback JSON 后，逐个从 `raw.githubusercontent.com` 匿名下载并复算 SHA-256 的 GR_P0_06R 文件数。
4. `p0_06r_png_total` / `p0_06r_png_http_ok` / `p0_06r_png_sha256_match` — PNG 专项。
5. `p0_06r_core_total` / `p0_06r_core_http_ok` / `p0_06r_core_sha256_match` — 核心文本/XML/JSON/哈希证据专项。
6. `p0_06r_all_http_ok` / `p0_06r_all_sha256_match` / `p0_06r_all_git_blob_match` — GR_P0_06R 全文件（含 readback JSON 自身仅在 HTTP/git blob 项核对，不自比 SHA-256）。
7. `github_api_rate_limit` — 匿名 API 响应头（仅记录，不参与判定）。

匿名回读脚本：`E:\Game_AI_Agent\GreyRidge\P0_06R_EVIDENCE\scripts\readback_verify_p006r.ps1`（本地执行脚本，不在仓库内）。