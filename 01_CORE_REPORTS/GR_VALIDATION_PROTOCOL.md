# GR-P0-01 测试、构建、保护与证据执行规范（Validation Protocol）

- 任务编号：`GR-P0-01 / GR-P0-01E`
- 日期：2026-12-27（UTC+8）
- 适用工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 治理/证据根目录：`E:\Game_AI_Agent\GreyRidge`
- 本规范同时约束本阶段与后续阶段的验证执行；**本阶段不修改正式玩法，不把历史证据当作本轮新结果**。

## 1. 固定基线（执行前后必须相同）

| 保护项 | 基线值 |
|---|---|
| 正式工程路径 | `E:\Game_AI_Agent\GreyRidgeGame` |
| Git 分支 | `wp/integrate-v035` |
| Git HEAD | `c5ff493b99dd882b4b13234d3d3be43db062576b` |
| 工作区既有状态 | `git status --short` 25 条，与 `Docs\Evidence\VISUAL_15B_CLOSEOUT\logs\git\status_before.txt` 差异 0 |
| PC_RPAsset SHA-256 | `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` |
| Mobile_RPAsset SHA-256 | `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6` |
| Unity 版本 | `6000.7.0f1 (ea2b73bb28cf)` |
| 内置启用场景 | `Assets/_Project/Scenes/00_MainMenu.unity`、`Assets/_Project/Scenes/01_GreyboxBattle.unity` |

保护检查脚本：`E:\Game_AI_Agent\GreyRidge\scripts\gr_protection_check.ps1`；每次调用输出 JSON/Markdown/原始 status/RP 哈希到 `P0_01_EVIDENCE\protection\`。

- 不运行 `git reset`、`git clean`、强制多文件 checkout 或任何会清理原有 25 条未提交内容的命令。
- 本轮授权修改：新增 `Assets\Editor\P0Verification\GreyRidgeP0Build.cs`（及 Unity 自动生成的 `.meta`，验证构建入口，不改玩法/资产/运行配置）；经核实修订 `README.md`；治理仓库内新增规范/报告/脚本/证据。其他任何正式工程改动都视为越权并记 FAIL。
- 本阶段不得提交、Push、Merge、切换分支、删除历史证据/旧资产/旧日志。

## 2. 串行执行顺序

所有任务**严格串行**，上一步退出并确认无本任务 Unity 家族残留进程后才可开始下一步：

1. Preflight：保护检查 + RPAsset 哈希 + 无 Unity 家族进程确认。
2. EditMode 全量测试。
3. PlayMode 全量测试。
4. Windows Development 构建（输出到 P0 证据目录，不覆盖历史构建）。
5. Windows 实际播放器启动验证（使用已构建 exe）。
6. Android Release 配置构建（IL2CPP / ARM64 / minSdk 29 / targetSdk 36 / `BuildOptions.None`，输出到 P0 证据目录）。
7. Android 包核验（aapt2 / apksigner / zipalign / manifest / 签名 / SHA-256 / 文件大小）。
8. Postflight：保护检查 + 哈希复核 + 证据清单。

运行前禁止并行启动 Blender、模拟器、第二个 Unity、构建或其它重负载任务；本机无可用 Android 真机/模拟器时，设备运行状态必须标 `NOT TESTED / BLOCKED`，不得把 APK 构建成功冒充设备运行成功。

## 3. 任务命令、超时与重试（UDS 规则落地）

### 3.1 统一包装器

`P0_01_EVIDENCE\scripts\run_unity_job.ps1` 负责：拒绝已有 Unity 家族进程时启动；记录命令行与开始时间；单任务 `TimeoutSeconds=900`（15 分钟）；超时只终止本次进程树（`taskkill /PID <pid> /T /F`）并保留日志；退出后记录退出码、时长、残留进程并清理本次任务遗留的 Unity 家族进程；写 `job_result.json`。

### 3.2 各任务命令

| 任务 | 核心参数 |
|---|---|
| EditMode 全量 | `Unity.exe -batchmode -projectPath <工程> -runTests -testPlatform EditMode -testResults <P0证据>\jobs\EditMode\<attempt>\editmode.xml -logFile <...\unity.log>` |
| PlayMode 全量 | 同上，`-testPlatform PlayMode`，结果 `playmode.xml` |
| Windows Development 构建 | `Unity.exe -batchmode -projectPath <工程> -buildTarget StandaloneWindows64 -executeMethod GreyRidge.Editor.GreyRidgeP0Build.BuildPcDevelopment -grp0Attempt <attempt> -quit -logFile <...\unity.log>` |
| Windows 播放器启动 | `<P0证据>\builds\PC\<attempt>\GreyRidgeFrontline_P0_01_Win64.exe -grv15bVerifyOut <P0证据>\jobs\PCPlayer\<attempt> -logFile <...\player_runtime.log>` |
| Android Release 配置构建 | `Unity.exe -batchmode -projectPath <工程> -buildTarget Android -executeMethod GreyRidge.Editor.GreyRidgeP0Build.BuildAndroidReleaseConfig -grp0Attempt <attempt> -quit -logFile <...\unity.log>` |

说明：
- 不通过删除/改写 `01_GreyboxBattle.unity` 或 `BuildConfig/version-counter.json` 来构建；`GreyRidgeP0Build` 只读取 `EditorBuildSettings.scenes` 中已启用场景，所有 `PlayerSettings` 仅在内存设置，不调用 `SaveAssets`，输出目录若已存在文件则拒绝覆盖。
- Windows 播放器启动复用已编译的 `GreyRidgeCloseout15BVerify` 验收入口（通过 Standalone-only 定义 `GR_CLOSEOUT_VERIFY;GR_CLOSEOUT_15B_VERIFY`，仅本次构建内存启用），由真实播放器加载主菜单与战斗场景、写 `pc_verify.json`/`pc_verify.log` 并自行退出；本阶段不修改该运行时 QA 脚本。
- 所有命令使用 PowerShell/Win32 实际进程调用，记录完整命令行、PID、开始/结束时间、退出码、主日志、测试 XML、worker/UDS 日志副本。不得伪造软件操作日志。

### 3.3 超时/重试判定

| 情形 | 判定与动作 |
|---|---|
| 正常退出且测试 XML 完整、`result=Passed`、total=passed、failed=0、skipped=0 | 该次尝试 PASS；退出码另记（测试器成功通常为 0） |
| 15 分钟超时、被杀、无 XML/无日志推进、日志显示 worker 握手挂起 | 记为一次失败尝试（环境症状）；保留全部日志；等待 ≥20 s 并确认无残留进程后，**最多 1 次**有记录重试（`attempt2`） |
| 第 2 次仍超时/挂起/无有效 XML | 停止该任务，标 `BLOCKED`（环境），保留两次日志，不再重试；不删除 Library/不换 Unity 版本规避 |
| 编译错误 / 测试断言失败 / 有 XML 但 failed>0 | 真实失败；不重试掩盖；如实标 `FAIL` 并保留证据，交 ChatGPT 决定 |
| 构建日志出现 `Build Finished, Result: Success`（或 `[GRP0] PC_BUILD_OK`/`ANDROID_BUILD_OK`）且产物完整，但 wrapper 退出阶段 UDS 挂起被终止 | 构建结果记录为成功；wrapper 退出记 `timedOut=true`/`exitCode` 非 0；独立核验产物文件/日志/哈希；该任务最终状态标 `PARTIAL`（构建成功、退出阶段挂起），不包装为干净 PASS |
| 构建日志未出现成功标志、无产物或 `BuildResult != Succeeded` | 构建 FAIL；按环境/编译/授权错误归类；若为环境挂起按上表最多重试 1 次 |

## 4. 构建产物验收标准

### 4.1 Windows Development 构建

- 输出目录：`P0_01_EVIDENCE\builds\PC\<attempt>\`；exe 名 `GreyRidgeFrontline_P0_01_Win64.exe`。
- 日志含 `[GRP0] PC_BUILD_START`、`[GRP0] PC_BUILD_REPORT result=Succeeded`、`[GRP0] PC_BUILD_OK exe=... bytes=... sha256=...`；`pc-build-record.json` 存在且与文件实际大小/SHA-256 一致。
- 实际启动：播放器进程真实运行，输出 `pc_verify.json`（strict JSON、`ok:true`）、`pc_verify.log`、6 张 1280×720 截图且 `images` 均为 true；日志显示主菜单与战斗场景加载、P1 资源/RP 名称、蓝/红 ResearchCenter 材质槽无 fallback；退出码 0。若播放器运行失败，如实记录，不伪造截图或结果。

### 4.2 Android Release 配置构建与包核验

- 输出目录：`P0_01_EVIDENCE\builds\Android\<attempt>\`；APK 名 `GreyRidgeFrontline_P0_01_Android.apk`。
- 日志含 `[GRP0] ANDROID_BUILD_START`、`[GRP0] ANDROID_BUILD_REPORT result=Succeeded`、`[GRP0] ANDROID_BUILD_OK`；`android-build-record.json` 存在且哈希/大小一致。
- 独立包核验（使用 Unity 安装目录下 AndroidPlayer SDK/build-tools 的 `aapt2`/`apksigner`/`zipalign` 或可用等效工具，完整记录工具路径与输出）：
  - `aapt2 dump badging`：包名 `com.greyridge.frontline`、versionName `0.40`、versionCode 40、minSdk 29、targetSdk 36、native-code `arm64-v8a`（无 armeabi-v7a/x86_64 混入）；
  - `zipalign -c -P 16 -v 4 <apk>` 或 `-c 4` 通过；
  - `apksigner verify --verbose --print-certs`：签名验证通过，证书 DN 记录实际值（预期为 Android Debug；这证明是验证包，不是正式发布签名）；
  - APK 大小与 SHA-256 记录到清单；`BuildConfig/version-counter.json` 必须仍为 `successfulApkCount: 40`（本轮不递增正式计数器）；
  - 设备运行：本机无 `adb` 设备/无可用 `emulator.exe` 时明确记录 `NOT TESTED / BLOCKED`；绝不把构建/包核验写成真机运行成功。

## 5. 证据目录、命名与哈希

`P0_01_EVIDENCE\` 建议结构：

```
P0_01_EVIDENCE/
  protection/            保护检查 JSON/MD、原生 status、RP 哈希、基线备份 manifest
  scripts/               本轮验证脚本（run_unity_job.ps1 等）
  jobs/
    EditMode/attemptN/   unity.log, editmode.xml, job_result.json, command.txt
    PlayMode/attemptN/   unity.log, playmode.xml, job_result.json, command.txt
    PCPlayer/attemptN/   pc_verify.json/log, player_runtime.log, 6 PNG, player_job_result.json
  builds/
    PC/attemptN/         exe/Data/UnityPlayer.dll 等 + pc-build-record.json
    Android/attemptN/    APK + android-build-record.json + aapt2/apksigner/zipalign 输出
  manifests/             工具输出的中间 CSV/JSON（最终 GR_P0_EVIDENCE_MANIFEST.md 在治理根目录）
```

- 所有文件清单逐一记录：相对/绝对路径、字节数、SHA-256、来源（本阶段新生成/历史只读引用）。
- 历史证据只读引用并备注其原哈希；不得复制到会覆盖原文件的位置。
- 任何失败/超时尝试日志全部保留；不得删除、改名、截断来隐藏失败。
- 受保护文件若被 Unity 自动重写，必须按执行前逐字节备份恢复并记录“before/after 哈希 + 恢复原因 + 恢复来源”；不得借恢复之名修改其他工作区内容。

## 6. 最终判定口径

阶段最终状态只使用：`PASS` / `PARTIAL` / `BLOCKED` / `FAIL`。
- **PASS**：设计基线、README、保护脚本、UDS 方案、缺陷登记、全量 EditMode/PlayMode、Windows 构建+实际启动、Android 包核验全部通过，且无未授权修改或保护项破坏。
- **PARTIAL**：有实际完成成果，但存在明确未完成/环境挂起/设备未测（如 UDS 挂起退出、Android 真机未测、V15B 独立美术未完成）。
- **BLOCKED**：核心任务因环境或外部依赖无法推进（例如连续两次 UDS 挂起导致测试/构建无有效结果）。
- **FAIL**：未经授权修改工程/保护项破坏/证据造假/关键验证失败。
- 不得通过缩窄范围制造 PASS；不得将“仓库/脚本/构建产物创建成功”等同于完整验收通过。

## 7. 本轮执行产物索引

本轮实际结果写入：
- `GR_P0_BASELINE_VERIFICATION.md`
- `GR_P0_EVIDENCE_MANIFEST.md`
- `GR-AUTONOMOUS-CYCLE-REPORT.md`
- 原始日志/XML/哈希：`P0_01_EVIDENCE\...`