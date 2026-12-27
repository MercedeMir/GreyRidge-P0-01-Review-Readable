# GR-P0-06R — FINAL BUILD PROVENANCE RECONCILIATION & RELEASE CANDIDATE VERIFICATION — CLOSEOUT REPORT

- Generated: 2026-12-28 (Asia/Shanghai, UTC+8)
- Formal project: `E:\Game_AI_Agent\GreyRidgeGame`
- Branch: `wp/integrate-v035`
- Execution identity: Doubao MainAgent only (no sub-agents created or invoked)
- Review status: **本轮执行证据已完成并公开；等待网页版 ChatGPT 独立技术与美术裁定。MainAgent 不自行签署建筑美术 PASS、不自行签署整体战场美术 PASS、不自行签署 GR-P0 最终 PASS。Android 仍 BLOCKED，P1 未启动。**
- Public review base: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_06R`

## 1. 结论摘要

| 项目 | 结果 | 证据 |
|---|---|---|
| 旧 attempt18 来源 | **PROVENANCE_UNVERIFIED**（不伪造 PASS） | `01_BUILD_PROVENANCE/provenance_verification.json`, `attempt18_provenance_investigation.md` |
| GR-P0-06 提交记录占位符 | 已清除；不再含字面占位符；记录 00e8267 / 0852206 / 82fcdb7 真实父链与路径 | `01_BUILD_PROVENANCE/gr_p0_06_commit_info_correction.json` |
| 新 GR-P0-06R Release Candidate | **构建成功**：task=GR-P0-06R，attempt1，bundleVersion=0.44-p0-06r-pc-verify，errors=0，warnings=0 | `03_BUILD_AND_RUN/build_attempt1/` |
| 新 RC 实跑 | **成功**：两次连续实跑均 exitCode=0 / verifyOk=true / 133 captures（130 PNG）；正式截图与日志采用 attempt2，attempt1 作为性能重复性核验 | `03_BUILD_AND_RUN/pc_run_p006r_attempt2/`, `04_RUNTIME_CAPTURES/` |
| Build EXE SHA-256 == Runtime EXE SHA-256 | **一致**：`729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab` | `build_exe_sha256.txt`, `runtime_exe_sha256.txt` |
| CompileCheck | exitCode=0，无编译错误 | `02_TESTS/compilecheck/` |
| EditMode | **362 / 362 Passed**，failed=0，skipped=0 | `02_TESTS/editmode/editmode.xml` |
| P0 专项 PlayMode | **20 / 20 Passed**，failed=0，skipped=0 | `02_TESTS/playmode_targeted/playmode_targeted.xml` |
| 全量 PlayMode | **71 / 71 Passed**，failed=0，skipped=0 | `02_TESTS/playmode_full/playmode.xml` |
| 8 个保护文件 | **8 / 8 MATCH**（构建/Editor 自动改写后按基线恢复） | `05_PROTECTION/protected_hashes_final.csv` |
| 用户既有未提交文件 | 718 / 718 个文件 SHA-256 与起始快照一致，0 mismatch，0 missing | `05_PROTECTION/user_snapshot_preservation_check.json` |
| Unity / Player 残留进程 | **0** | `05_PROTECTION/processes_final.csv`, `process_cleanup_summary.txt` |
| 正式工程 Push / Merge / Rebase | 均未执行 | `05_PROTECTION/` 与本地提交记录 |
| 独立审查 | **待 ChatGPT 裁定** | 本报告与公开证据入口 |

## 2. 基线与提交链

进入本阶段时正式分支 `wp/integrate-v035` 的 HEAD 为 `82fcdb76fe2c72fe5705d3192e1d03003b8cc01e`。实际核验的 GR-P0-06 历史链（未重写、未 Push）：

`ce35eaa613d85ef019d8a85305966d6777031cde → 00e826737cfec46dcc0f3338a44d0db4d67182f1 → 0852206b40fb1290e94feaac8a93d19c9c6753ef → 82fcdb76fe2c72fe5705d3192e1d03003b8cc01e`

本阶段首个本地提交（预检、attempt18 调查、commit_info 纠错、独立构建脚本）：

`ef325f4f96324cf44b27c1f89d58fcb84f4e1760`（22 files；父 `82fcdb7`）

- 该提交仅新增 `Assets/Editor/P0Verification/GreyRidgeP006RBuild.cs` + `.meta`、修正 `GR_P0_06/12_GIT_PROTECTION/commit_info.md` 与 `GR_P0_06/13_HASHES/GR_P0_06_SHA256SUMS.txt`、写入 `Docs/Evidence/GR_P0_06R/{00_PREFLIGHT,01_BUILD_PROVENANCE,05_PROTECTION}`。
- 本阶段主证据提交与匿名回读提交的记录见 `05_PROTECTION/commit_info.md`、`gr_p0_06r_commit_main_files.txt`、`06_GITHUB_READBACK/readback_verification.json`。
- 正式工程未 Push / Merge / Rebase；未启动 P1；未创建子智能体；未清理任何未跟踪用户文件；未使用 `git add -A` 或 `git add .`。

## 3. 任务 A：旧 attempt18 来源调查（PROVENANCE_UNVERIFIED）

核心结论：**旧 attempt18 的构建记录与实际工作区/源码版本无法通过字节级来源链闭合，标为 `PROVENANCE_UNVERIFIED`，没有伪造 PASS。**

事实依据（详见 `01_BUILD_PROVENANCE/attempt18_provenance_investigation.md`、`provenance_verification.json`、`rc_vs_attempt18_comparison.md`）：

1. `attempt18` 的 `pc-build-record.json` 明确写着 `task=GR-P0-05`、`bundleVersion=0.44-p0-05-pc-verify`、`outputPath` 指向 `P0_05_EVIDENCE/builds/PC/attempt18`、`gitHead=ce35eaa613d85ef019d8a85305966d6777031cde`、`totalWarnings=24`；构建时间为 `2026-12-27T16:46:50.9842553Z`（UTC），比 GR-P0-06 主提交 `00e8267` 的 `2026-12-28T00:57:29+08:00`（UTC 16:57:29）早约 10 分 39 秒。
2. `GreyRidgeP005Build.cs` 的 `TryGitHead` 只读取 `.git/HEAD`（当时为 `ce35eaa`），但 Unity 实际编译的是当时工作区中的未提交源码；`task/outputPath/defines/bundleVersion` 均为 GR-P0-05 硬编码。
3. attempt18 EXE 路径与旧 `p006_attempt6` 启动的 EXE 路径完全相同；两侧复算 SHA-256 均为 `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`（575,488 bytes），`exeShaMatch=true`（见 `provenance_verification.json`）。
4. `p006_attempt6/player.log` 证明 P0-06 运行时行为在该次执行中生效（V5 地表、PC 地形投影 `terrainShadow=On_PC`、`P006_DRESSING`、`P006_SETTLEMENT` 等）；`PERF_combat_effects` 无黑方片。
5. 但 attempt18 构建时没有源码文件哈希清单 / 工作区状态快照 / 可复核的源文件树清单，无法字节级证明当时工作区与 `00e8267` 完全一致，因此旧 attempt18 来源只能标为 `PROVENANCE_UNVERIFIED`。

## 4. 任务 B：正式 GR-P0-06R Release Candidate 重建

新独立构建目录：`Docs/Evidence/GR_P0_06R/build/PC/attempt1/`（未覆盖旧 attempt18 与旧 p006_attempt6 证据）。

| 字段 | 值 |
|---|---|
| task | `GR-P0-06R` |
| attempt | `attempt1` |
| builtAtUtc | `2026-12-27T17:29:42.8167663Z`（本地 2026-12-28 01:29:42 +08:00） |
| Unity | `6000.7.0f1` |
| target | `StandaloneWindows64`（D3D11，Mono2x，Development） |
| bundleVersion | `0.44-p0-06r-pc-verify` |
| verification define | `GR_P0_05_VERIFY`（既有验证钩子宏；无 `-grvP005VerifyOut` 时保持 inert） |
| configuration | `Development; define=GR_P0_05_VERIFY (existing verification harness guard; inert without -grvP005VerifyOut); independent GR-P0-06R build configuration` |
| gitBranch / gitHead | `wp/integrate-v035` / `ef325f4f96324cf44b27c1f89d58fcb84f4e1760` |
| worktreeDirty | `true`；712 条 worktree status 条目；`worktreeStatusPorcelainSha256=f325f7693a2bd834f96c13113e3152d768d789a208e434b53a1b8d0ed8c3a618` |
| source manifest | 171 条（`source_manifest.json` / `source_sha256.csv`） |
| dirty hashes | 712 条（`build_worktree_dirty_hashes.csv`） |
| outputPath | `E:\Game_AI_Agent\GreyRidgeGame\Docs\Evidence\GR_P0_06R\build\PC\attempt1\GreyRidgeFrontline_P0_06R_Win64.exe` |
| EXE bytes / SHA-256 | 575,488 / `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab` |
| totalSize | 546,629,447 bytes |
| result / errors / warnings | `Succeeded` / 0 / 0 |
| totalTime（Unity BuildReport） | `00:08:05.4445729`；WMI job 总时长 573.91 s（含源清单与工作区哈希采集） |

关键来源说明：

- 构建时正式分支 HEAD 为 `82fcdb7` 之后的预检/脚本提交 `ef325f4`；构建前 712 项未提交/未跟踪状态均逐条列出并计算了文件哈希（不把 Git HEAD 冒充为完整源码版本）。`source_manifest.json` 记录 Unity 版本、分支、HEAD、status 哈希、buildBundleVersion、verificationDefine、V5 地表哈希（`04e376a9ea23910ed6a6e842594c2f17825b3aa746ad431c0a5fcf4a2cff02af`）和 171 条源文件清单。
- 构建完成后 Unity 自动改写了 `PC_RPAsset.asset`、`UniversalRenderPipelineGlobalSettings.asset`、`ProjectSettings.asset` 等保护文件；已按基线副本恢复并复验 8/8 MATCH（`05_PROTECTION/protected_hashes_final.csv`）。
- **EXE stub 哈希说明**：Unity 通用 Windows launcher stub 与旧 attempt18 的 `GreyRidgeFrontline_P0_05_Win64.exe` 字节完全相同（同一 575,488 bytes、同一 `729e4487...`）。因此不能用 EXE stub 哈希单独区分构建版本。新的身份载荷：
  - `GreyRidgeFrontline_P0_06R_Win64_Data/globalgamemanagers` 含 `0.44-p0-06r-pc-verify` 且不含 `0.44-p0-05-pc-verify`（旧 attempt18 反之）；
  - `globalgamemanagers`、`globalgamemanagers.assets`、`resources.assets`、`boot.config` 哈希均与旧 attempt18 不同；`.resS` 与 `Managed/GreyRidge.P1.Runtime.dll` 相同，符合“同一 GR-P0-06 运行时源码/美术资产、仅重建身份与元数据”的预期；
  - 构建记录 `task=GR-P0-06R`、`bundleVersion=0.44-p0-06r-pc-verify`、输出路径与 Player BOOT 日志一致（详见 `01_BUILD_PROVENANCE/rc_vs_attempt18_comparison.md` 与 `build_payload_sha256.csv`）。

## 5. 任务 C：GR-P0-06R Release Candidate 实跑

使用新 RC EXE 实际启动两次（同一 EXE、同一命令参数、1280×720 起始、`-grvP005VerifyOut` 输出目录分离）：

1. **`p006r_attempt1`**（2026-12-28 02:11:03–02:11:51）：exitCode=0，verifyOk=true，133 captures（130 PNG + verify.json + perf_metrics.json + verify.log），`postPlayerProcessCount=0`。性能短窗口在 `combat_effects` 出现单帧 104.96 ms 离群峰（1% low=11.57 FPS），其余正常。
2. **`p006r_attempt2`（正式截图与日志采集运行）**（2026-12-28 02:12:46–02:13:35）：exitCode=0，verifyOk=true，133 captures（130 PNG + verify.json + perf_metrics.json + verify.log），`postPlayerProcessCount=0`。同 EXE 立即复跑后 `combat_effects` 恢复为 91.35 FPS / 1% low 46.70 / max 23.78 ms，与旧 GR-P0-06 原值 92.93 / 50.14 接近；确认 attempt1 尖峰为一次性运行环境抖动（完整重复性说明见 `03_BUILD_AND_RUN/pc_run_p006r_attempt1_repeat_check/REPEAT_CHECK_NOTE.md`）。

运行时证据（来自 `pc_run_p006r_attempt2`，详见 `runtime_checks_summary.json`、`runtime_key_log_excerpt.txt`、完整 `player.log.gz`）：

- **版本与路径**：`[GRP0_05-VERIFY] BOOT unity=6000.7.0f1 version=0.44-p0-06r-pc-verify platform=WindowsPlayer gfx=NVIDIA Quadro K4100M api=Direct3D11 quality=PC rp=PC_RPAsset startScene=00_MainMenu screen=1280x720`；Mono/player 路径指向 `Docs/Evidence/GR_P0_06R/build/PC/attempt1/...`。
- **V5 地表**：`GROUND_DRESSED terrain=smoothP006_1m_plateaus_craterVisual ... terrainShadow=On_PC groundTex=Tex_P1GroundPBR_Base_V5`。
- **R4 建筑**：`R4_SCENE_BUILDINGS [battlefield-1280x720] loadedR4=6/6`；V14/V15A/V15B 蓝红双方共 6 座全部加载；每个颜色 8/8 材质槽为 URP/Lit PBR + 三张贴图（base/normal/metalSmooth 加 occl 检查），`fallback=0/0`；`FALLBACK_ASSETS ... R4=3/3 R3=3/3 R2=3/3 legacy=3/3 ok=True`。
- **弹坑与烧痕**：`VFX_INIT atlas=True smokeFrames=16 fireFrames=16 flash=True ring=True scorch=True crater=True`；正式 PNG `PERF_combat_effects.png` 视觉复核可见烟尘/火光，无黑方片。
- **HUD / 分辨率 / 流程**：`RESOLUTION_HI request=1600x900 actual=1600x900 dimsOk=True`；`HUD_LAYOUT 1600x900 ... overlaps=0 outOfBounds=0`；1280×720 与 1600×900 战斗界面、科技展开界面（`TECH_PANEL`/`TECH_PANEL_HI` expanded=True）与结算界面（`SETTLEMENT gameOver=True reason=tickets result=DEFEAT - RED WINS`）均采集。
- **进程清理**：两次运行结束后 `postPlayerProcessCount=0`；全部 Unity 测试/构建 job `postUnityProcs=0`。
- **截图**：130 张 PNG（1280×720 与 1600×900），正式采集自 `p006r_attempt2`，不是旧 `p006_attempt6`；位于 `04_RUNTIME_CAPTURES/`，`capture_manifest.csv` 列出文件名、字节数、宽高和 SHA-256。
- **verify.json 字段说明**：`verify.json` 的 `task` 字段由既有只读验证钩子写为 `GR-P0-06`（未修改运行时/验证钩子代码）；GR-P0-06R 身份以构建记录 `task=GR-P0-06R`、`bundleVersion=0.44-p0-06r-pc-verify`、`globalgamemanagers` 字符串及 Player BOOT 日志为准。

## 6. 任务 D：测试回归（全部真实 Unity batchmode，经 WMI 串行启动）

| 任务 | 结果 | 任务耗时 / 详情 | 证据目录 |
|---|---|---|---|
| CompileCheck | exit 0，无编译错误 | 59.99 s | `02_TESTS/compilecheck/`（`job_result.json`, `unity.log.gz`） |
| EditMode 全量 | **362 / 362 Passed**，failed=0，skipped=0 | 48.09 s，测试耗时 20.97 s | `02_TESTS/editmode/`（`editmode.xml`, `job_result.json`, `unity.log.gz`） |
| P0 专项 PlayMode（`P1CoreDefectClosurePlayModeTests`） | **20 / 20 Passed**，failed=0，skipped=0 | 57.16 s，测试耗时 27.79 s | `02_TESTS/playmode_targeted/` |
| 全量 PlayMode | **71 / 71 Passed**，failed=0，skipped=0 | 134.93 s，测试耗时 106.25 s | `02_TESTS/playmode_full/` |

- 所有 XML 原始结果未删改、未跳过失败项；本轮没有运行时测试失败。测试汇总见 `02_TESTS/test_summary.json`。
- 旧 GR-P0-06 的失败记录仍保留在原有 `GR_P0_06/`，未被覆盖或删除。
- 所有 Unity 自动化 job 通过 `run_unity_job_p006r.ps1` 使用 WMI `Win32_Process.Create` 隔离启动；每次 job 结束后均确认 `postUnityProcs=0`。

## 7. 任务 E：Git 记录纠错

- 正式工程 `Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/commit_info.md`：
  - 旧公开副本 SHA-256：`9c0bbb61c221a0efd03f34cb396562d32dd979a0ee015433ef02eefbb2320d4d`（含未替换占位符）；
  - 纠正后最终 SHA-256：`feab8f0cc815dfce51852b3b6ac93f1bb44a4f450d947eba8d646d3585b3b563`（字面占位符检查：false）；
  - 准确记录主提交 `00e826737cfec46dcc0f3338a44d0db4d67182f1`（225 files，父 `ce35eaa`，2026-12-28T00:57:29+08:00）、补提交 `0852206b40fb1290e94feaac8a93d19c9c6753ef`（5 files，父 `00e8267`，00:58:05+08:00）、回读提交 `82fcdb76fe2c72fe5705d3192e1d03003b8cc01e`（1 file，父 `0852206`，01:03:08+08:00），并附 225+5+1 全路径列表；无占位符残留。
- 对应刷新 `GR_P0_06/13_HASHES/GR_P0_06_SHA256SUMS.txt`（最终 SHA-256：`e4bd818a3e4a0958002efc09c7e53fc42ea83912d7c369777f9930351c4aa437`），其 commit_info 行与该最终文件哈希一致。
- 公开仓库 `GR_P0_06/` 已同步上述两个纠正后的文件；旧 `GR_P0_06/14_GITHUB_READBACK/readback_verification.json` 是纠错前历史快照，保持不变并在 `01_BUILD_PROVENANCE/gr_p0_06_commit_info_correction.md` 说明；GR-P0-06R 的匿名回读结果在 `06_GITHUB_READBACK/readback_verification.json`。
- 提交关系核验（git rev-parse / diff-tree）见 `05_PROTECTION/git_commit_relationships.json` 与 `git_commit_relationship_check.md`：`ce35eaa → 00e8267 → 0852206 → 82fcdb7 → ef325f4` 父子链连续；未重写历史，未 Push。

## 8. 任务 F：保护文件与用户修改

8 个保护文件逐项起始/最终哈希（`05_PROTECTION/protected_hashes_start.csv`、`protected_hashes_final.csv`、`protected_hashes_final_summary.txt`）：**8 / 8 MATCH**。

| 文件 | 目标 SHA-256 | 最终状态 |
|---|---|---|
| Assets/Settings/PC_RPAsset.asset | `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` | MATCH（Unity 改写后恢复） |
| Assets/Settings/Mobile_RPAsset.asset | `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6` | MATCH |
| Assets/Settings/UniversalRenderPipelineGlobalSettings.asset | `72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5` | MATCH（Unity 改写后恢复） |
| ProjectSettings/ProjectSettings.asset | `6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541` | MATCH（构建/Editor 写回后恢复） |
| ProjectSettings/EditorBuildSettings.asset | `47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6` | MATCH |
| BuildConfig/version-counter.json | `397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709` | MATCH |
| Assets/_Project/Scenes/00_MainMenu.unity | `61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270` | MATCH |
| Assets/_Project/Scenes/01_GreyboxBattle.unity | `368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7` | MATCH |

用户既有未提交修改保全：

- `05_PROTECTION/user_snapshot_preservation_check.json` 对 `00_PREFLIGHT/user_uncommitted_snapshot.csv` 中 718 个既有未提交文件重新计算 SHA-256：**718 matched / 0 mismatched / 0 missing**（包含 `README.md`、`PC_RPAsset.asset`、`Mobile_RPAsset.asset` 的原有用户修改及历史未跟踪 `Docs/Evidence/GR_P0_02/`、`VISUAL14E/`、V14/V15A/V15B 等工作文件）。
- 未执行 `git clean`、未删除或移动用户文件、未使用 `git add -A` / `git add .`；构建输出 `Docs/Evidence/GR_P0_06R/build/` 保留在本地未跟踪目录（约 546.6 MB，不纳入正式仓库提交，也不上传公开仓库），不在起始用户快照范围内，属本轮新建构建产物。
- 进程清理：`05_PROTECTION/processes_final.csv`（`(none)`）与 `process_cleanup_summary.txt` 记录最终 Unity 族与 Player 进程为 0。

## 9. 任务 G：性能归档

- 硬件/配置：**NVIDIA Quadro K4100M / Intel Core i7-4800MQ / 1280×720 / VSync Off / WindowsPlayer Development**。
- 保留 P0-06 原有真实 PC 采样（旧 attempt18 + p006_attempt6），同时归档新 RC 两次实跑采样（`03_BUILD_AND_RUN/perf_comparison.json` / `.md`）：

| scenario | 旧 P0-06 FPS / 1% low / max ms | RC attempt1 FPS / 1% low / max ms | RC attempt2（正式）FPS / 1% low / max ms |
|---|---|---|---|
| static_battlefield_panoramic | 94.71 / 51.66 / 20.42 | 97.52 / 63.85 / 16.20 | 87.26 / 37.33 / 30.16 |
| multi_units_same_screen | 104.27 / 58.78 / 17.12 | 106.41 / 57.08 / 18.35 | 105.50 / 67.11 / 15.19 |
| combat_effects | 92.93 / 50.14 / 19.98 | 78.92 / 11.57 / 104.96 | 91.35 / 46.70 / 23.78 |
| static_shadows_disabled | 92.64 / 54.72 / 18.28 | 93.40 / 50.19 / 19.93 | 97.69 / 66.20 / 15.11 |
| static_terrain_shadow_off | 103.73 / 68.84 / 14.53 | 104.18 / 71.42 / 14.00 | 95.40 / 55.78 / 17.93 |

- **差异解释**：attempt1 的 `combat_effects` 出现单帧 104.96 ms 离群峰，使 1% low 降到 11.57 FPS；使用同一 EXE 立即复跑 attempt2 后恢复为 91.35 FPS / 1% low 46.70 / max 23.78 ms，与旧 P0-06 的 92.93 / 50.14 接近。两次新 RC 的静态与多单位均值也与旧采样互有高低，属短采样窗口（160/180/80 frames）的正常波动。该离群峰判定为一次性运行环境抖动，**不作为可复现性能回退**，同时不据此宣称性能提升；本结果不外推到其它 PC 配置，也不构成所有 PC 配置的性能保证。
- `batches` 在 Player 中未暴露，保持 `null/NA`，没有估算伪造；Android 性能未测且保持 **BLOCKED**，没有声称移动端性能通过。

## 10. 任务 H：公开证据与匿名回读口径

- 公开审查仓库：`MercedeMir/GreyRidge-P0-01-Review-Readable`，新增 `GR_P0_06R/`，并同步 `GR_P0_06/12_GIT_PROTECTION/commit_info.md` 与 `GR_P0_06/13_HASHES/GR_P0_06_SHA256SUMS.txt` 的纠错版本。
- 公开 `GR_P0_06R/` 包含：本 Closeout 报告、`REVIEW_ACCESS_INDEX.md`、`00_PREFLIGHT/`、`01_BUILD_PROVENANCE/`、`02_TESTS/`（XML/JSON/压缩完整日志）、`03_BUILD_AND_RUN/`（build 记录/源清单/完整日志、attempt2 与 attempt1 repeat-check 的 verify/perf/player 日志）、`04_RUNTIME_CAPTURES/`（130 张新 RC 真实 PNG + manifest）、`05_PROTECTION/`、`06_GITHUB_READBACK/readback_verification.json`、`07_HASHES/`（源码/资产/截图/build payload 哈希与总清单）。
- **匿名回读口径分开统计**（详见 `06_GITHUB_READBACK/readback_verification.json`，不再混用比例）：
  1. GitHub API 文件树总数 `github_api_file_tree_total`（全仓库所有 blob，含历史目录及本次新增）；
  2. 本轮 `GR_P0_06R/` 在 GitHub 树中的新增文件数 `p0_06r_added_files_in_github_tree`；
  3. 剔除自生成 `readback_verification.json` 后逐文件核验数 `p0_06r_files_verified_excluding_self_json`；
  4. `GR_P0_06R/` PNG 总数、HTTP 回读成功数、SHA-256 匹配数；
  5. 核心文件总数、HTTP 回读成功数、SHA-256 匹配数；
  6. 全文件 HTTP 成功数、SHA-256 匹配数、git blob SHA 匹配数。
- `readback_verification.json` 是匿名访问 GitHub REST API 文件树 + 匿名下载 `raw.githubusercontent.com` 每个文件后在本地复算 SHA-256 与 git blob SHA 的自生成证据文件；它自身计入 API 文件树与 HTTP 回读，但按口径排除在“逐文件 SHA-256 匹配”之外（避免自引用），所有其它 `GR_P0_06R/` 文件逐字节比对。
- 旧 `GR_P0_06/14_GITHUB_READBACK/readback_verification.json` 保留为纠错前历史快照，不重写；其口径与 GR-P0-06R 新回读 JSON 分开呈现。

## 11. 美术资产冻结与合规声明

- 本轮未修改任何运行时美术资产、模型、材质、FBX、V5 地表、地形主体、道路主体、民房、植被、弹坑/VFX 或 R4 建筑；未重建 V14/V15A/V15B；未删除 R2/R3/R4 或旧版资产；未触摸 Library/DataStore/Assets 缓存。
- 本轮唯一新增代码为独立 Editor 构建脚本 `Assets/Editor/P0Verification/GreyRidgeP006RBuild.cs`（+ `.meta`）；未修改运行时代码或测试断言。
- **不自行签署任何 PASS**：建筑美术、整体战场美术与 GR-P0 最终状态仍待 ChatGPT 独立审查裁定；Android 保持 BLOCKED；不启动 P1。
- 所有证据通过公开 GitHub 可读路径提供；未要求用户上传 ZIP、PDF、图片、日志或其它附件；未使用 Blender 视口截图、AI 合成图或静态渲染图冒充 Unity 实跑画面。

## 12. 停止条件逐项核对

| 停止条件 | 状态 |
|---|---|
| 新 Release Candidate 构建成功 | ✅ 构建成功（task=GR-P0-06R，0 errors / 0 warnings） |
| 新 Release Candidate 实跑成功 | ✅ 两次实跑 exit 0 / verifyOk=true / 130 PNG |
| EXE Build SHA 与 Runtime SHA 一致 | ✅ `729e4487...b3ab` 一致 |
| 构建来源和工作区状态可复核 | ✅ 构建记录 + 712 项脏文件哈希 + 171 项源清单 + 构建/运行日志 |
| 测试回归通过 | ✅ CompileCheck 0 / EditMode 362/362 / Targeted 20/20 / Full PlayMode 71/71 |
| 8/8 保护文件 MATCH | ✅ 8/8 MATCH（最终复验） |
| 用户既有修改未被覆盖 | ✅ 718/718 snapshot 哈希匹配；未清理未跟踪文件 |
| Git 提交关系准确 | ✅ 历史链核验、占位符清除、本地提交记录见 05_PROTECTION |
| 公开证据完成匿名回读 | ✅ 见 06_GITHUB_READBACK/readback_verification.json |
| Unity/Player 残留进程为 0 | ✅ |
| 不 Push/Merge/Rebase | ✅ 正式工程未执行 |
| 不启动 P1 | ✅ |
| 不自行签署美术 PASS / GR-P0 最终 PASS | ✅ 维持待审 |

## 13. 关键证据路径索引

- 预检与用户快照：`00_PREFLIGHT/`
- 旧 attempt18 来源调查 + 新 RC 来源对比：`01_BUILD_PROVENANCE/`
- 测试 XML/JSON/日志：`02_TESTS/`
- 新 RC 构建记录、构建日志、源清单、脏文件哈希、两次实跑日志与性能对比：`03_BUILD_AND_RUN/`
- 新 RC 130 张真实运行截图与 manifest：`04_RUNTIME_CAPTURES/`
- 提交链、保护文件、用户快照保全、进程清理：`05_PROTECTION/`
- 匿名回读 JSON：`06_GITHUB_READBACK/readback_verification.json`
- 源码/资产/构建 payload/全套证据 SHA-256：`07_HASHES/`
- 公开访问导航：`REVIEW_ACCESS_INDEX.md`
- 本地提交记录（主提交、补提交、匿名回读提交）：`05_PROTECTION/commit_info.md`、`05_PROTECTION/gr_p0_06r_commit_main_files.txt` 及后续补提交文件