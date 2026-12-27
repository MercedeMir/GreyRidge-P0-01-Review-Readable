# GR-P0-02 测试与验证报告（GR_P0_02_TEST_REPORT）

- 项目：GreyRidgeGame / 灰脊战线
- 阶段：GR-P0-02 — CORE DEFECT CLOSURE & QUALITY RECOVERY
- 测试环境：Unity `6000.7.0f1 (ea2b73bb28cf)`，Windows 10 19045，工程 `E:\Game_AI_Agent\GreyRidgeGame`
- 执行方式：Doubao MainAgent 串行执行 Unity 作业，无子智能体
- 代码基线：预检 HEAD `c5ff493b99dd882b4b13234d3d3be43db062576b`；源码冻结后本地提交 `ab5d96d60985b494edba6d1c298407dad7fd90f6`（未 Push）
- 源码哈希：见 `diffs/CHANGE_MANIFEST.csv`（13 个源代码/测试/构建入口文件的真实 SHA-256，与构建、测试时工作区一致）

## 1. 测试结果总表

| 测试/验证项 | 结果 | 数量/指标 | 时间 | 证据 |
|---|---|---|---|---|
| EditMode 全量（最终） attempt2 | **Passed** | 362 / 362，0 Failed，0 Skipped | 72.68 s（作业）/ 1.70 s（测试） | `07_EDITMODE/editmode_full_attempt2.xml`、`job_result_attempt2.json`、`unity_attempt2.log` |
| EditMode 全量（改动早期） attempt1 | Passed（历史） | 362 / 362 | 112.49 s | 本地 `P0_02_EVIDENCE/jobs/EditMode/attempt1/` |
| 缺陷专项 PlayMode attempt4 | **Passed** | 20 / 20，0 Failed，0 Skipped | 35.77 s | `08_PLAYMODE/playmode_targeted_attempt4_20of20.xml`、`playmode_targeted_attempt4_test_cases.csv` |
| 全量 PlayMode attempt5（最终 HUD 布局小改前） | **Passed** | 71 / 71（原 51 + 新增 20），0 Failed | 164.80 s（测试）/ 255.2 s（作业） | `08_PLAYMODE/playmode_full_attempt5_71of71_pre_final_hud.xml`、`job_result_attempt5.json` |
| 全量 PlayMode attempt6（最终 HUD 布局小改后） | **BLOCKED（超时/UDS）** | 900 s 超时，无 XML | 909.09 s | `job_result_attempt6_UDS_hang.json`；完整日志保留本地 `P0_02_EVIDENCE/jobs/PlayMode/attempt6/unity.log` |
| 全量 PlayMode attempt7（唯一受控重试） | **BLOCKED（超时/UDS）** | 900 s 超时，无 XML | 903.37 s | `job_result_attempt7_UDS_hang.json`；完整日志保留本地 `P0_02_EVIDENCE/jobs/PlayMode/attempt7/unity.log` |
| Windows Development Build attempt6 | **Succeeded** | exit 0，0 errors，13 warnings | 149.91 s 作业；构建 78.05 s | `09_WINDOWS_BUILD/` |
| Windows 播放器实际运行验证 attempt3 | **Passed** | exit 0，`verifyOk=true`，27 个输出文件（25 PNG + verify.json + verify.log） | 23.75 s | `04_P0_D05_HUD/`、`06_VISUAL_REVIEW/`、`09_WINDOWS_BUILD/` |
| Android Release 配置构建 attempt2 | **Succeeded** | exit 0，0 errors，1 warning；APK 121,896,022 B | 341.10 s 作业；构建 3m46s | `10_ANDROID_BUILD/` |
| Android APK 离线核验 | **Passed（离线）** | aapt2/apksigner/zipalign/zip 全部 exit 0；v2 签名；ARM64 单 ABI；调试证书 | 2026-12-27 15:07 | `10_ANDROID_BUILD/verification/` |
| Android 真机/模拟器运行 | **BLOCKED / NOT TESTED** | `adb devices` 在线设备 0 | 2026-12-27 15:07:41 | `10_ANDROID_BUILD/verification/device_check.txt` |

## 2. 基线对比

| 项目 | GR-P0-01 交接基线 | GR-P0-02 最终状态 | 变化 |
|---|---:|---:|---:|
| EditMode | 362 / 362 | 362 / 362 | 无新增 EditMode 用例，全部保持通过 |
| PlayMode | 51 / 51 | 71 / 71（最终 HUD 小改前） | +20 专项用例 |
| 缺陷专项 | 无 | 20 / 20 | 全部通过（attempt4） |

说明：最终一次代码改动仅调整 HUD 科技面板说明区高度/按钮/取消/图例位置以及验证抓图参数，未改动战斗逻辑、AI、炮击、单位统计和测试断言。该改动后的真实播放器运行验证（attempt3）通过；但全量 PlayMode attempt6 与唯一受控重试 attempt7 均在 Unity UDS 清理阶段超时挂起，无 XML。因此**不将 attempt5 冒充为最终小改后的全量 PlayMode 结果**；全量 PlayMode 最终状态如实记为 **BLOCKED（UDS 环境）**。

## 3. 缺陷专项测试明细（attempt4，20/20 Passed）

| 缺陷 | 用例 | 结果 | 耗时(s) |
|---|---|---|---:|
| P0-D-01 | P0D01_InfantryDead_TankAlive_NotEliminated_ThenTankDead_Eliminated | Passed | 1.16 |
| P0-D-01 | P0D01_InfantryDead_FieldGunAlive_NotEliminated_ThenGunDead_Eliminated | Passed | 1.13 |
| P0-D-01 | P0D01_InfantryDead_AntiArmorAlive_NotEliminated_ThenAntiArmorDead_Eliminated | Passed | 0.94 |
| P0-D-01 | P0D01_RedAllCombatDead_RedEliminated_BlueWins | Passed | 2.01 |
| P0-D-01 | P0D01_BothTeamsAllCombatDead_IsDrawAllDead_NoDuplicateSettlement | Passed | 1.10 |
| P0-D-01 | P0D01_EngineerAndSupplyTruckAlive_DoNotCountAsCombatUnits | Passed | 0.97 |
| P0-D-01 | P0D01_HqDestroyed_KeepsBaseDestroyedPriority | Passed | 1.13 |
| P0-D-01 | P0D01_ActualDeath_Destroy_DuplicateRegistration_NoDoubleCount | Passed | 5.85 |
| P0-D-02 | P0D02_TankRejected_NoFob_ContinuesToResearch_RealRejectionBranch | Passed | 2.79 |
| P0-D-02 | P0D02_TankRejected_InsufficientSupply_ContinuesToResearch_RealRejectionBranch | Passed | 1.52 |
| P0-D-02 | P0D02_TankRejected_FieldGunStillQueues_RealRejectionBranch | Passed | 2.66 |
| P0-D-02 | P0D02_TankRejected_InfantryStillQueues_RealRejectionBranch | Passed | 1.25 |
| P0-D-02 | P0D02_QueueFull_DoesNotStopResearchDecision | Passed | 1.71 |
| P0-D-02 | P0D02_AllProductionUnavailable_NoIllegalQueueOrCharge | Passed | 1.01 |
| P0-D-02 | P0D02_MultipleTicks_NoDuplicateQueueOrRepeatedCharge | Passed | 2.82 |
| P0-D-04 | P0D04_PlayerContinuousFire_Cancel_NewMissionOverrides_AmmoExhaustion | Passed | 1.67 |
| P0-D-04 | P0D04_InFlightShell_StillResolvesOnce_AfterCancelAndNewMission | Passed | 1.56 |
| P0-D-04 | P0D04_SetDestination_ClearsMission_KeepsInFlightShellAlive | Passed | 1.91 |
| P0-D-04 | P0D04_RedAi_SelectsTarget_Retargets_OnDeathOrOutOfRange_ClearsAndDoesNotResetAim | Passed | 1.11 |
| P0-D-04 | P0D04_RedAi_NoValidTarget_InitialEvaluationDoesNotAssignMission | Passed | 1.18 |

测试使用真实 Unity PlayMode 场景、真实 `P1BattleManager/P1Base/P1Artillery/P1Unit/P1Tank/P1AntiArmorSquad` 注册与生命周期；没有使用 Mock 替代品通过测试。早期失败记录亦保留，未删除：

- `08_PLAYMODE/earlier_failed_attempts/playmode_targeted_attempt2_14of20.xml`：14/20 Passed，6 Failed（测试场景触发红方 AI 自动建研究中心导致扣费/状态偏差，属测试场景前置条件问题，随后在测试中预建研究中心并重跑）。
- `08_PLAYMODE/earlier_failed_attempts/playmode_targeted_attempt3_19of20.xml`：19/20 Passed，1 Failed（同类测试前置条件问题，修复测试后 attempt4 20/20）。
- PlayMode attempt1：UDS 挂起无 XML；日志保留本地 `P0_02_EVIDENCE/jobs/PlayMode/attempt1/`。

## 4. UDS 挂起事实记录

- 现象：attempt6（2026-12-27 14:07:02 启动）与唯一受控重试 attempt7（14:23:04 启动）都在 `Test run completed` 之前停滞；日志尾部出现 `[OnDemand] Worker 0 ... worker timed out connecting with editor`，每约 5 分钟尝试启动新 worker，并出现 `Failed to initialise UDS client in the Editor: the data store's shared state, created by another Unity process for this project, is unusable`。
- 处理：每次达到 900 s 上限后仅终止本次作业进程树，`postUnityFamilyProcessCount=0`；attempt7 后未再重试，符合 GR-P0-01 UDS 规则（15 分钟上限、最多 1 次受控重试）。
- 结论：UDS 仍为 **PARTIAL（未根治）**；该超时不是测试断言失败，也没有伪造 XML 或 PASS。
- 本地原始日志：`E:\Game_AI_Agent\GreyRidge\P0_02_EVIDENCE\jobs\PlayMode\attempt6\unity.log`（46,032,114 B）、`attempt7\unity.log`（40,503,241 B）；因单文件约 40 MB，未复制到 GitHub 可读镜像，镜像保留 `job_result_*.json` 与完整 XML 结果；报告中保留日志尾部关键行。

## 5. 全量 PlayMode（attempt5）说明

- `playmode_full_attempt5_71of71_pre_final_hud.xml`：`result=Passed,total=71,passed=71,failed=0,skipped=0,duration=164.8s`。
- 该结果覆盖原有 51 项 + 新增专项 20 项，全部通过；随后仅对 HUD 科技面板布局与验证 hook 做局部改动，再运行 attempt6/7 被 UDS 阻断（见上）。

## 6. 构建与运行验证

### 6.1 Windows Development Build（attempt6）

- 入口：`GreyRidge.Editor.GreyRidgeP002Build.BuildPcDevelopment -grp002Attempt attempt6`
- 产物：`E:\Game_AI_Agent\GreyRidge\P0_02_EVIDENCE\builds\PC\attempt6\GreyRidgeFrontline_P0_02_Win64.exe`（575,488 B，SHA-256 `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`），总大小 428,968,458 B
- 配置：Development；Mono2x；Direct3D11；仅在 Standalone 内存态定义 `GR_P0_02_VERIFY`，无 `-grvP002VerifyOut` 参数时 hook 不激活；bundleVersion `0.41-p0-02-pc-verify`
- 作业：exit 0，149.91 s，Unity 构建记录 `totalErrors=0,totalWarnings=13,totalTime=00:01:18.0532270`
- 证据：`09_WINDOWS_BUILD/pc-build-record.json`、`unity_build_pc_attempt6.log`、`job_result_attempt6.json`

构建历史：attempt1–3 分别因验证脚本编译错误（`out int`→`out long`/Standalone `Handheld`、using 顺序、缺少 `bRenderers/rRenderers` 声明）失败；attempt4–5 成功但早于最终 HUD/验证 hook 小改；attempt6 为最终成功构建。失败日志保留本地 `P0_02_EVIDENCE/jobs/BuildPc/attempt1..3/`。

### 6.2 Windows 播放器实际运行（attempt3）

- 命令行：`GreyRidgeFrontline_P0_02_Win64.exe -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -grvP002VerifyOut ...\pc_run\attempt3\captures -logFile ...\player.log`
- 结果：exit 0，23.75 s，27 个输出文件，`verifyOk=true`
- 证据：`04_P0_D05_HUD/pc_run_result_attempt3.json`、`verify_attempt3.json/log`；`09_WINDOWS_BUILD/verify_attempt3.json/log`、`player_attempt3.log`
- 关键日志：`BOOT unity=6000.7.0f1 ... gfx=NVIDIA Quadro K4100M api=Direct3D11 rp=PC_RPAsset`；`RESOLUTION 1280x720 dimsOk=True`；`RESOLUTION 1920x1080 dimsOk=True`；三座建筑 `ok=True fallback=0/0`；`HUD_LAYOUT overlaps=0 outOfBounds=0 rightWide=True cardsLeft=True`；`HUD_TECH_LAYOUT overlaps=0 outsideOrLegend=0 insideDock=True`。

### 6.3 Android Release 配置构建（attempt2）

- 入口：`GreyRidge.Editor.GreyRidgeP002Build.BuildAndroidReleaseConfig -grp002Attempt attempt2`
- 配置：ReleaseConfiguration(None)、IL2CPP、ARM64、minSdk 29、targetSdk 36、OpenGLES3/Vulkan、自动使用 Android Debug 证书签名（**不是正式发布包**）；未定义验证 hook
- 产物：`GreyRidgeFrontline_P0_02_Android.apk`（121,896,022 B，SHA-256 `7c76ada1af19ff800c6eef942fe18934c80a52861d3bc1bc2c353dbf241b84fc`），总大小 934,034,310 B
- 作业：exit 0，341.10 s；构建 `result=Succeeded errors=0 warnings=1 time=00:03:46.4161065`
- 历史：attempt1 在 15 分钟上限被终止（IL2CPP/Gradle 首次构建耗时较长，超时前尚未完成），按规则进行一次受控重试 attempt2，增量构建成功；attempt1 job_result 与完整日志保留。
- 证据：`10_ANDROID_BUILD/android_build_record_attempt2.json`、`unity_build_android_attempt2.log`、`job_result_attempt2.json`、`job_result_attempt1_timeout.json`

### 6.4 Android APK 离线核验

- `aapt2 badging`：`com.greyridge.frontline`，versionCode 41，versionName 0.41，minSdk 29，targetSdk 36，native-code `arm64-v8a`，icon/label `灰脊战线`
- `apksigner verify`：Verifies；v2 scheme true；签名者 `C=US, O=Android, CN=Android Debug`，证书 SHA-256 `d86e7406e84a1ee44ae5c77c3f3033c3e6a31f2532dc02dbb6b9c5d26cb8a570`
- `zipalign -c -v 4`：Verification successful
- ZIP：538 entries，CRC test OK；SO 为 `lib/arm64-v8a/lib_burst_generated.so`、`libil2cpp.so`、`libunity.so`，ARM64 only
- 真机：`ADB_EXIT=0`，在线设备 0，`DEVICE_TEST_STATUS=NOT TESTED / BLOCKED (no Android device or emulator connected)`；未伪造真机运行截图。
- 说明：`verify_android.ps1` 因无真机状态被判定为阻塞返回非零退出码（1）；离线工具本身均 exit 0，`android_verify_summary.json` 记录 `productionSigned=false`、`debugAutoSignLikely=true`。

## 7. 测试真实性声明

- 所有 XML、日志、截图、哈希均来自本轮实际命令输出，未伪造、未删除失败证据、未跳过失败测试。
- 未将编译成功当作测试通过；未将单次专项成功冒充全量；未将 attempt5 冒充最终小改后的全量 PlayMode。
- 本报告不宣布 P0 最终 PASS；GR-P0-02 总体状态为 **PARTIAL**（核心缺陷修复、EditMode、Windows 构建/运行、Android 离线核验完成；全量 PlayMode 最终小改后重跑受 UDS 阻断，Android 真机未测，UDS 未根治，视觉等待 ChatGPT 裁定）。