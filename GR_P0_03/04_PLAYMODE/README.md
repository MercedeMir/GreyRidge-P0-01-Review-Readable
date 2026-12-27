# GR-P0-03 / 任务 B — PlayMode 专项、全量 PlayMode 与 Windows 构建实跑

## 1. 最终版本测试汇总

| 测试 | 作业 / 尝试 | 启动方式 | 退出码 | 耗时 | 结果 | XML |
|---|---|---|---|---|---|---|
| EditMode 全量 | `EditMode/attempt2` | WMI | 0 | 50.33 s | **362/362 Passed**，0 failed / 0 skipped | `../03_EDITMODE/editmode.xml`（292,630 B） |
| PlayMode 缺陷专项 | `PlayModeTargeted/attempt2` | WMI | 0 | 78.40 s | **20/20 Passed**，0 failed / 0 skipped | `playmode_targeted/playmode_targeted.xml`（312,733 B） |
| PlayMode 全量 | `PlayMode/attempt2` | WMI | 0 | 147.39 s | **71/71 Passed**，0 failed / 0 skipped | `playmode_full/playmode.xml`（3,991,461 B） |
| Windows 构建 | `BuildPc/attempt3` | WMI | 0 | 227.80 s | **Succeeded**，0 errors / 13 warnings | `windows_pc/pc-build-record.json` |
| Windows 实跑 | `pc_run/attempt3` | 本地进程 | 0 | 20.66 s | **verifyOk=true**，21/21 建筑渲染 + 3/3 实跑截图 | `windows_pc/verify.json`、`windows_pc/screens/` |

- 所有最终测试/构建作业 `postUnityFamilyProcessCount=0`、`timedOut=false`。
- XML 均经解析确认 `result="Passed"`、`failed="0"`，且由 NUnit Test Framework 生成（非手写/拼接）。
- 专项过滤条件：`GreyRidge.P1.Tests.PlayMode.P1CoreDefectClosurePlayModeTests`（覆盖 P0-D-01/02/04/05 回归）。
- 历史 `PlayMode/attempt1`（Direct 启动）耗时 907.08 s 超时且无 XML，仅保留为历史记录（`historical/PlayMode_attempt1_job_result.json`），不冒充最终结果；`PlayModeTargeted/attempt1` 与 `EditMode/attempt1` 的 job_result 亦保留在 `historical/`。

### XML 核验摘录

- `playmode_full/playmode.xml`：`<test-run ... result="Passed" total="71" passed="71" failed="0" skipped="0" inconclusive="0" ...>`；测试运行时长 111.8145217 s。
- `playmode_targeted/playmode_targeted.xml`：`result="Passed" total="20" passed="20" failed="0" skipped="0"`；测试运行时长 17.0901212 s。
- `../03_EDITMODE/editmode.xml`：`result="Passed" total="362" passed="362" failed="0" skipped="0"`；测试运行时长 12.2633758 s。
- 完整 `unity.log` 与 `uds_logs/` 同目录保存；全量日志 51,021,560 字节，专项日志 10,853,359 字节。

## 2. Windows PC 构建（最终 attempt3）

- 输出：`E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE\builds\PC\attempt3\GreyRidgeFrontline_P0_03_Win64.exe`
- EXE：575,488 字节，SHA-256 `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`；整包 466,056,978 字节（`pc-build-record.json`）。
- 配置：Unity 6000.7.0f1，StandaloneWindows64，Mono2x，Direct3D11；Development 构建，仅在内存中定义 `GR_P0_03_VERIFY`（验证钩子无 `-grvP003VerifyOut` 时不激活）；场景 `00_MainMenu` + `01_GreyboxBattle`；bundleVersion `0.42-p0-03-pc-verify`。
- 构建日志 `../02_UDS_RECOVERY/successful_runs/BuildPc_attempt3/job_result.json`：exitCode=0，`totalErrors=0`，`totalWarnings=13`，UDS 完整关闭、AssetImportWorker `Service connected: true`。
- 说明：`BuildPc/attempt2` 与 `attempt3` 的建筑渲染输出逐文件 SHA-256 完全一致（21/21 相同）。`attempt3` 仅包含 `GRP0_03Verify.cs` 的 `mesh.isReadable` 守卫（避免在非 Readable FBX 上读取 `mesh.triangles` 导致 Development Console 红字），并将实跑截图更新为干净版本；`attempt2` 的产物与证据保留于 `P0_03_EVIDENCE` 历史目录，最终证据以 `attempt3` 为准。

## 3. Windows 实跑验证（pc_run/attempt3）

命令：

```
GreyRidgeFrontline_P0_03_Win64.exe -screen-width 1280 -screen-height 720 -screen-fullscreen 0
  -grvP003VerifyOut E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE\pc_run\attempt3\captures
  -logFile E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE\pc_run\attempt3\player.log
```

关键结果（`windows_pc/verify.json`、`windows_pc/pc_run_result.json`）：

- 分辨率：请求 1280×720，实际 1280×720（`dimsOk=True`）；平台 WindowsPlayer，GPU `NVIDIA Quadro K4100M`，D3D11，Quality `PC`，RenderPipeline `PC_RPAsset`。
- 启动场景 `00_MainMenu` → 验证钩子构建 R2 渲染 lab（三座建筑同光照/同镜头/同渲染配置）→ 加载 `01_GreyboxBattle` 实跑。
- **R2 建筑渲染**：3 座 × 7 张 = **21/21 成功**，0 失败（`front_Blue`、`side_Blue`、`elevated_Blue`、`game_rts_Blue`、`front_Red`、`elevated_Red`、`BlueRed_same_frame`）；每张非纯色（`lumStd` 17.48–43.05）。
- **R2 资产自检**：每座蓝/红均为 `slots=8/8`、`pbr=8/8`、`tex3=8/8`、`fallback=0/0`、`renderers=1`；`verify.json` 的 `tris=0` 是因为 FBX 默认未开启 Read/Write 且验证器不读取三角面（真实三角面数见 Blender manifest：V14 13,180 / V15A 15,400 / V15B 15,592）。
- **实跑截图**：`PC_run_1280x720_battle.png`、`PC_run_1280x720_tech_expanded.png`、`PC_run_1280x720_settlement.png`（3/3 成功，已在 `screens/` 与 `../08_BATTLEFIELD_VISUAL_AUDIT/screenshots/` 保存副本）。
- **HUD 布局检查**：`HUD_LAYOUT 1280x720 ... overlaps=0 outOfBounds=0 rightWide=True cardsLeft=True`；科技面板通过真实点击头部展开（`TECH_PANEL expanded=True via=header_click`），`HUD_TECH_LAYOUT ... overlaps=0 outsideOrLegend=0 insideDock=True`。
- **结算**：`SETTLEMENT gameOver=True reason=tickets result=DEFEAT - RED WINS`。
- **日志干净度**：`player.log` 中 `Not allowed to access triangles`=0、`Exception`=0、`ERROR`=0、`NullReferenceException`=0；`postPlayerProcessCount=0`。
- 实跑截图 `PC_run_1280x720_battle.png` 清晰无 Development Console 遮挡（对比 attempt2 已修复）。

## 4. 文件索引

- `playmode_targeted/`：专项 XML、`job_result.json`、`unity.log`、`uds_summary.txt`、`uds_logs/`
- `playmode_full/`：全量 XML、`job_result.json`、`unity.log`、`uds_summary.txt`、`uds_logs/`
- `windows_pc/`：`pc-build-record.json`、`build_job_result.json`、`pc_run_result.json`、`verify.json`、`verify.log`、`player.log`、`screens/`、`build_uds_logs/`
- `historical/`：attempt1 job_result 归档（含超时记录）
- 全量执行环境与保护见 `../09_GIT_PROTECTION/`、`../10_HASHES/GR_P0_03_SHA256SUMS.txt`