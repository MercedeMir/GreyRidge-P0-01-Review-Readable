# GR-P0-01 基线核对与验证报告（Baseline Verification）

- 任务编号：`GR-P0-01 / FOUNDATION-STABILIZATION`（覆盖 `P0-01A`–`P0-01J`）
- 执行方：Doubao Work / MainAgent（单 Agent，串行任务）
- 执行日期：2026-12-27（Asia/Shanghai，UTC+8）
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 治理目录：`E:\Game_AI_Agent\GreyRidge`
- 本次验证证据根：`E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE`

## 1. 最终判定

| 判定层级 | 状态 | 依据 |
|---|---|---|
| **GR-P0-01 阶段执行** | **PASS** | 执行令 §4.7 的 12 项验收条件全部满足；本轮 EditMode 362/362、PlayMode 51/51、Windows Development 构建 + 实际播放器启动、Android Release 配置构建 + APK 包核验均在第一次尝试内成功，退出码 0，无超时/强制终止；无未授权正式工程修改。 |
| **项目整体交付** | **PARTIAL（未完成，非商业交付）** | Android 无真机/模拟器，设备运行状态 **NOT TESTED / BLOCKED**；V15B 等美术独立验收未闭环；设计基线最终裁定待 ChatGPT；P1–P5 未获授权；UDS 环境问题仍未根治。 |

**边界声明：**

- 本阶段 PASS **仅表示 GR-P0-01 工程稳定性与基线治理的执行和证据验收通过**，不等于游戏玩法、美术或双平台商业交付通过。
- 执行方未对任何玩法缺陷、玩法数值、正式资产、渲染管线或美术资产执行修复/返工。
- 所有“本轮证据”均为 2026-12-27 重新执行所得，历史 362/362、51/51、历史构建记录只作为只读基线，未冒充本轮结果。

## 2. P0-01I 视觉验收状态整理（V14 / V15A / V15B）

> 本节只整理既有状态，不渲染新图、不启动返工、不代替 ChatGPT 出美术审美结论。

| 资产 / 阶段 | 已有技术证据与构建状态 | 独立美术验收状态 | 返工 / 结论边界 |
|---|---|---|---|
| **V14 ArmorFactory（装甲工厂）** | `Docs\Evidence\VISUAL14E` 保存至 14E 的开工基线、缺陷与设计方向及部分渲染/审图记录；正式工程存在 V14 专用模型/材质与历史未提交的 V14E 产物（见正式工程原 25 条工作区状态）。 | **未闭环**：AI 侧未检索到 V14 最终 CLOSEOUT 报告或 ChatGPT 对 ArmorFactory 的最终独立美术 PASS。ChatGPT `GR-PROJECT-BASELINE-01` 审查明确：V14 不能因技术接入成功自动获得商业品质视觉 PASS。 | 不认定商业美术通过；不启动返工；等待 ChatGPT 对 V14 证据与后续范围的明确指示。 |
| **V15A ArtilleryFactory（炮兵工厂）** | `Docs\Evidence\VISUAL_15A_CLOSEOUT\ACCEPTANCE_REPORT.md`：模型/PBR 技术核验 PASS、Unity 接入 PASS、EditMode 357/357、PlayMode 49/49、Windows PC 测试构建 + 播放器 PASS；Android Release APK 构建 PASS，设备运行 BLOCKED；`VISUAL_REVIEW.md` 记录 14 张最终真实渲染、10 张 before、10 张 round1、8 张拼图。 | **PARTIAL / 最终审美裁定待 ChatGPT**：CLOSEOUT 自评 4.00/5 不作为 PASS；`VISUAL_REVIEW.md` 与 ChatGPT 基线审查均未给出独立美术通过结论。 | 不认定商业美术通过；不启动返工；等待 ChatGPT 独立审图/裁定或后续阶段指示。 |
| **V15B ResearchCenter（研究中心）** | `Docs\Evidence\VISUAL_15B_CLOSEOUT\ACCEPTANCE_REPORT.md`：模型/PBR 技术核验 PASS、Unity 接入 PASS、EditMode 362/362、PlayMode 51/51（历史第 3 次）、Windows PC 构建 + 播放器 PASS（`pc_verify.json ok=true`，蓝/红各 8 槽、8 PBR、8 三通道、0 fallback）；Android APK 构建 PASS、设备运行 NOT TESTED/BLOCKED；`VISUAL_15B_CLOSEOUT` 整体 **PARTIAL**。审图材料为 52 张原始 1280×720 PNG + 6 张拼图（`VISUAL_REVIEW_PACK.zip`，SHA-256 `04B7CB08FAE67C7CF48366D1F759BA3CB98EB3373F2299E179244E4E108D401D`）。 | **未完成**：6 张拼图已通过临时 GitHub Issue 附件交付且前项匿名下载校验 6/6 PASS；在 `GR-PROJECT-BASELINE-01` 审查轮 ChatGPT 明确说明该轮只读到两份文字报告、未收到 6 张拼图/52 张原始图，独立美术审美“未完成”。 | ChatGPT 明确：**不允许 Agent 自行启动 V15B R3 返工**；V15B 独立美术结论未闭环，`VISUAL_15B_CLOSEOUT` 保持 PARTIAL。本阶段仅新增 6 张审图 PNG 与本轮实际运行截图证据，未重新渲染/返工。 |
| **三点占领** | 运行配置 `P1Balance_GDD.asset` 中 `enableThreePointConquest = 0`，P1 地图/点状态只有中央据点（索引 1）激活。 | 不适用（非美术项）。 | 默认关闭，**不得列为正式可玩功能**；若要转正须开关、地图目标配置、UI、测试全部就绪。 |

**本轮新增的真实运行视觉证据（只用于 P0 验证，不改美术）：**

- PC 播放器验证输出：`P0_01_EVIDENCE\jobs\PCPlayer\attempt1\` 下 6 张 PNG（`pc_player_mainmenu.png`、`pc_player_battle.png`、`pc_player_blue_hero.png`、`pc_player_red_hero.png`、`pc_player_blue_red_hero.png`、`pc_player_blue_red_rts.png`），全部经 PNG 签名/IHDR/IEND 解析为 **1280×720**，`pc_verify.json` 中 `ok=true`，6 项图像标志全 `true`。
- 该证据只证明构建可运行、场景加载与截图有效，**不构成** V14/V15A/V15B 独立美术验收或商业品质结论。

## 3. 设计基线核对（P0-01A/B）

- 完整证据链、两套配置节奏对比与待裁定事项见 `GR_DESIGN_BASELINE_DECISION.md`。
- 核实结论摘要：
  - 主目录 `02-游戏设计规格书GDD.md` 页眉 `Handover_v1.1 / v1.0` 所述 P1 “10 分钟 / 初始 300 票”属于旧代际；`Handover_v1.2\02-游戏设计规格书GDD.md` 明确取代 v1.1，写 P1 = **5 分钟（300 秒）/ 双方各 120 票**。
  - GDD_v1.2 中 300 票 / 8–10 分钟属于 MVP 目标并注明与 P1 的 5 分钟互不套用。
  - 实际运行配置 `Assets\_Project\Resources\P1Balance\P1Balance_GDD.asset`：`profileId: GDD_v1.2`、`matchSeconds: 300`、`ticketBleedPerSecond: 0.5`、`enableThreePointConquest: 0`；`P1BattleManager.cs` L6195-6196 重置双方票数 `120/120`；自动化测试断言 300 秒/120 票。
- 建议（**未执行、待 ChatGPT 批准**）：当前 P1 权威基线取 GDD_v1.2 的 **300 秒 / 120:120**；旧主目录 GDD 作历史归档；300 票 / 8–10 分钟仅作未来 MVP 目标，若采用需配套重设计（多据点/击杀扣票/上限/科技深度等），不能只改两个常量。
- 本阶段**未修改**任何 GDD、`P1Balance_GDD.asset`、运行数值或胜负阈值。

## 4. 工程保护与正式工程修改清单（P0-01C/D）

### 4.1 起始基线（before）

来源：`P0_01_EVIDENCE\protection\protection_before.{json,md}`、`formal_status_before.txt`、`rp_hashes_before.txt`、`baseline_files_manifest.json`。

| 项目 | 基线值 |
|---|---|
| 正式工程分支 / HEAD | `wp/integrate-v035` @ `c5ff493b99dd882b4b13234d3d3be43db062576b` |
| 正式工程工作区状态 | 25 条（2 个既有 `M` RPAsset + 23 个 V14/V15 既有未跟踪项），与 `Docs\Evidence\VISUAL_15B_CLOSEOUT\logs\git\status_before.txt` 差异 0 |
| PC_RPAsset SHA-256 | `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` |
| Mobile_RPAsset SHA-256 | `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6` |
| Unity 版本 | `6000.7.0f1 (ea2b73bb28cf)` |
| 保护备份 | 8 个正式文件逐字节备份在 `P0_01_EVIDENCE\protection\baseline_files\` 并登记 SHA-256 |

8 个保护文件：`Assets\Settings\PC_RPAsset.asset`、`Assets\Settings\Mobile_RPAsset.asset`、`Assets\Settings\UniversalRenderPipelineGlobalSettings.asset`、`ProjectSettings\ProjectSettings.asset`、`ProjectSettings\EditorBuildSettings.asset`、`BuildConfig\version-counter.json`、`Assets\_Project\Scenes\00_MainMenu.unity`、`Assets\_Project\Scenes\01_GreyboxBattle.unity`。

### 4.2 本轮正式工程授权修改 / 新增清单

只有以下 4 个路径（其中 README 为经核实的阶段状态修订；余为 P0 验证构建入口，不改玩法/资产/运行配置）：

| 变更 | 路径 | 字节 | SHA-256 | 说明 |
|---|---|---:|---|---|
| 修改（已有跟踪） | `E:\Game_AI_Agent\GreyRidgeGame\README.md` | 2,840 | `804BA6C3E88807466B017D1EE333EAD5A3B9030880E7E21496DB789AF0B29A8D` | 修正 G0 阶段漂移：当前 GR-P0-01、P1 运行配置 300 秒/120:120、三点关闭、双平台边界、历史证据区分 |
| 新增 | `E:\Game_AI_Agent\GreyRidgeGame\Assets\Editor\P0Verification\GreyRidgeP0Build.cs` | 14,385 | `29B78A2A8425B4AE9974CACFBBDC26E57D8A85C85804F19B5530DA8E3113931B` | Editor-only P0 验证构建入口（PC Development / Android Release 配置），仅在内存设置 PlayerSettings，不 `SaveAssets`、不写 `version-counter.json`、不覆盖已有 attempt 目录 |
| 新增（Unity 自动生成） | `E:\Game_AI_Agent\GreyRidgeGame\Assets\Editor\P0Verification\GreyRidgeP0Build.cs.meta` | 59 | `FA3A2B1903AC3C60B8A2B06DBE5ABB1F31F97138584ABA2AD84890081C2BB2FD` | Unity 为新增脚本生成的 `.meta` |
| 新增（Unity 自动生成） | `E:\Game_AI_Agent\GreyRidgeGame\Assets\Editor\P0Verification.meta` | 172 | `EDAFA081EA6B45B0FCCA49D6974C1F4C111FEEEF00EEF0AA3DDBE5010455FB83` | Unity 为新增目录生成的 `.meta` |

除上述之外，正式工程无其他新增、删除或内容修改；未执行提交、Push、Merge、切分支、清理原 25 条、不改玩法/资产/数值/场景/ProjectSettings（最终态）。

### 4.3 Unity 构建自动改写保护文件与逐字节恢复（必须披露）

PC 构建与 Android 构建期间，Unity 6000.7.0f1 自动改写了 3 个受保护文件。每次均已先将改写版本归档到 `P0_01_EVIDENCE\protection\auto_modified_after_build_*` 并生成与基线的差异文件，再从 `baseline_files` **逐字节恢复**并复核哈希。

| 事件 | 被自动改写文件 | 改写后 SHA-256（已归档） | 恢复后 SHA-256（=基线） | 归档位置 |
|---|---|---|---|---|
| PC 构建 attempt1（11:20:12 / 11:20:48 写入） | `Assets\Settings\PC_RPAsset.asset` | `A02F9085416C285DBC313B92F93E83F9CC00D8B6872AA2AF4A3DA97FE2A79A4B` | `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` | `protection\auto_modified_after_build_pc\`（含 3 个改写文件与 `baseline_vs_unity_auto_modified.diff`） |
| PC 构建 attempt1 | `Assets\Settings\UniversalRenderPipelineGlobalSettings.asset` | `C650008D42E7E259C4AB03AB5EBBB56DD46BD2EE5B874D4D8E62A434AB598787` | `72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5` | 同上 |
| PC 构建 attempt1 | `ProjectSettings\ProjectSettings.asset` | `773FB8E9924C6A7DF958892C46CD7E8F5F030E2F5108AA3C57E53A5A3E51F9BE` | `6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541` | 同上 |
| Android 构建 attempt1（11:28:24 写入） | `Assets\Settings\UniversalRenderPipelineGlobalSettings.asset` | `82675B6167A4BB8F3EE46E9FE7A6FFC9751E6EE864848C68B0DF2E8C57A7D8DA` | `72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5` | `protection\auto_modified_after_build_android\`（含 2 个改写文件与 `baseline_vs_unity_auto_modified.diff`） |
| Android 构建 attempt1 | `ProjectSettings\ProjectSettings.asset` | `31AC73BCE36A0AF3794921D78B56B2D93EDA88B29EC035A6F2352846B75860CD` | `6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541` | 同上 |

- 未发生人工修改 RPAsset 或 ProjectSettings 的行为；这是 Unity 构建前置处理/首次导入 6000.7 资产时的自动写盘，与历史 VISUAL-15A/15B 构建事件同类。
- 恢复后 8 个保护文件哈希全部与 `baseline_files_manifest.json` 一致；`EditorBuildSettings.asset`、`version-counter.json`、两个场景文件全程未变（`successfulApkCount` 仍为 40）。

### 4.4 结束态保护检查（after）

来源：`P0_01_EVIDENCE\protection\protection_after.json/.md`、`formal_status_after.txt`、`rp_hashes_after.txt`（2026-12-27 11:37:25 +08:00）。

| 检查项 | 结果 |
|---|---|
| 正式工程分支 / HEAD | `wp/integrate-v035` @ `c5ff493b99dd882b4b13234d3d3be43db062576b`，与基线一致 |
| Unity 版本 | `6000.7.0f1 (ea2b73bb28cf)`，一致 |
| PC / Mobile RPAsset SHA-256 | 均与基线一致（`4C1324BE…8BFA` / `78C6EE31…CFDF6`） |
| 8 个保护文件逐字节比对 | 8/8 与 `baseline_files` SHA-256 一致 |
| 原 25 条工作区状态 | **25/25 全部保留，缺失 0 条** |
| 工作区状态计数 | 28 条（基线 25 + 授权新增 3 条：` M README.md`、`?? Assets/Editor/P0Verification.meta`、`?? Assets/Editor/P0Verification/`）；diff `+3 / -0` |
| 保护脚本 `protectedOk` | **False（严格基线口径）**——唯一原因是上述 3 条授权新增；分支/HEAD/RPAsset/版本均 True，无未授权变更 |
| 残留 Unity 家族进程 | 0 |
| 提交 / Push / Merge / 切分支 | 无；治理仓库 `main` 仍为 `3545409ba6cdbe14f61dd7b82451e3116c9cf401`，新增治理文件全部未跟踪、未提交 |

## 5. 串行验证执行结果（P0-01E）

所有 Unity 任务经统一包装器 `P0_01_EVIDENCE\scripts\run_unity_job.ps1` 串行执行（单任务上限 900 秒，启动前拒绝已有 Unity 家族进程，退出后记录残留并清理本次进程）。本轮 **EditMode / PlayMode / BuildPc / BuildAndroid 均为 attempt1，一次成功，无重试，无超时，无 `taskkill`**。

| 步骤 | 时间（+08:00） | 耗时 | 退出码 / 超时 | 结果 | 关键证据 |
|---|---|---:|---|---|---|
| 1. EditMode 全量 | 11:08:30 → 11:11:52 | 202.36 s | exit 0 / timedOut=false | **362/362 PASS**，failed=0 skipped=0 inconclusive=0，XML `result=Passed` | `jobs\EditMode\attempt1\editmode.xml`（292,627 B，SHA-256 `A1FADD7F1077192DAABADE599D1E2C6C3D9CA5CE9BA681A8FA3625935A4B7315`）；`unity.log` 297,737 B `890E50CF…DBB3` |
| 2. PlayMode 全量 | 11:12:10 → 11:16:17 | 247.88 s | exit 0 / timedOut=false | **51/51 PASS**，failed=0 skipped=0 inconclusive=0，XML `result=Passed` | `jobs\PlayMode\attempt1\playmode.xml`（3,697,173 B，SHA-256 `E82C235F143D72C10C6BB2432D67CC582C9F509DECD0C61556A7534F83248C44`）；`unity.log` 39,432,533 B `D87D2F25…A919`；残留进程 0 |
| 3. Windows Development 构建 | 11:16:58 → 11:22:26 | 328.54 s | exit 0 / timedOut=false | **Succeeded**，errors=0 warnings=0，totalSize 428,962,515 B | `jobs\BuildPc\attempt1\unity.log`（516,528 B `593BF452…6129`）含 `[GRP0] PC_BUILD_REPORT result=Succeeded`；`builds\PC\attempt1\pc-build-record.json`；exe 575,488 B SHA-256 `729E4487C655A72B64E6C69E5BBACC3B61FC2B672497017D4F0B624D585EB3AB` |
| 4. Windows 实际播放器启动 | 11:23:47 → 11:24:06 | 19.46 s | exit 0 / timedOut=false | **PASS**，`pc_verify.json ok=true`；6/6 截图 1280×720 有效；蓝/红 ResearchCenter 各 8 槽、8 PBR、8 三通道、0 fallback；`D3D11`、`PC_RPAsset`、`0.40-p0-01-pc-verify`；`00_MainMenu`+`01_GreyboxBattle` 已加载 | `jobs\PCPlayer\attempt1\pc_verify.json`（6,231 B `C020661A…C81C`）、`player_job_result.json`、`player_runtime.log`（420,857 B `976B8217…B261`）、`png_verify.txt`、6 张 PNG |
| 5. Android Release 配置构建 | 11:24:55 → 11:35:18 | 622.63 s | exit 0 / timedOut=false | **Succeeded**，errors=0 warnings=13，totalSize 933,680,995 B；Unity 日志含 `Build Finished, Result: Success.`、`Exiting batchmode successfully now!`；未重试/未杀进程 | `jobs\BuildAndroid\attempt1\unity.log`（186,644 B `B42B361F…9D4B`）含 `[GRP0] ANDROID_BUILD_OK`；`builds\Android\attempt1\android-build-record.json`；APK 121,889,456 B |
| 6. Android APK 独立包核验 | 11:36–11:37 | — | aapt2/xmltree/zipalign/apksigner(Java) exit 0 | **包核验 PASS**（设备运行另列 BLOCKED） | `builds\Android\attempt1\verification\` 下 6 个文件 |

### 5.1 Windows 构建与播放器细节

- 构建命令行：`Unity.exe -batchmode -projectPath E:\Game_AI_Agent\GreyRidgeGame -buildTarget StandaloneWindows64 -executeMethod GreyRidge.Editor.GreyRidgeP0Build.BuildPcDevelopment -grp0Attempt attempt1 -quit -logFile ...`
- 输出目录：`P0_01_EVIDENCE\builds\PC\attempt1\`，exe `GreyRidgeFrontline_P0_01_Win64.exe`（575,488 B，SHA-256 `729E4487C655A72B64E6C69E5BBACC3B61FC2B672497017D4F0B624D585EB3AB`），配置 Development、Mono2x、D3D11、Standalone 定义 `GR_CLOSEOUT_VERIFY;GR_CLOSEOUT_15B_VERIFY`（仅内存），bundleVersion `0.40-p0-01-pc-verify`，versionCode 0。
- 播放器真实启动：`GreyRidgeFrontline_P0_01_Win64.exe -grv15bVerifyOut P0_01_EVIDENCE\jobs\PCPlayer\attempt1 -logFile ...\player_runtime.log`，exit 0，耗时 19.46 s；`pc_verify.json`：`ok=true`、`graphicsDevice=NVIDIA Quadro K4100M`、`graphicsApi=Direct3D11`、`renderPipeline=PC_RPAsset`、`images` 6 项全 `true`、`SUMMARY slots blue/red=8/8 pbr=8/8 tex3ch=8/8 fallback=0/0`、`DONE ok=True`。
- 6 张 PNG 经 `scripts\verify_pcplayer_pngs.py` 校验均为 PNG 签名有效、IHDR 1280×720、8-bit RGB、IEND 有效；SHA-256 见 `png_verify.txt` 与 `GR_P0_EVIDENCE_MANIFEST.md`。

### 5.2 Android 构建与包核验细节

- 构建命令行：`Unity.exe -batchmode -projectPath E:\Game_AI_Agent\GreyRidgeGame -buildTarget Android -executeMethod GreyRidge.Editor.GreyRidgeP0Build.BuildAndroidReleaseConfig -grp0Attempt attempt1 -quit -logFile ...`
- 输出：`P0_01_EVIDENCE\builds\Android\attempt1\GreyRidgeFrontline_P0_01_Android.apk`，**121,889,456 B，SHA-256 `93CE93E2648627185970FE7253277266665E256F19F3FF38106BBB250E57D3B5`**；`android-build-record.json` 记录 totalSize 933,680,995 B、errors=0、warnings=13、time `00:06:30.3150380`；bundleVersion `0.40`、versionCode 40、IL2CPP、ARM64、GLES3+Vulkan、minSdk 29、targetSdk 36、`BuildOptions.None`、自动 debug 签名（非生产发布签名）。
- 独立包核验（工具路径 `E:\Unity\Editors\6000.7.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\build-tools\36.0.0\`）：
  - `aapt2 dump badging`（exit 0）：`package: name='com.greyridge.frontline' versionCode='40' versionName='0.40' compileSdkVersion='36'`；`minSdkVersion:'29'`；`targetSdkVersion:'36'`；`application-label:'灰脊战线'`；`launchable-activity: com.unity3d.player.UnityPlayerActivity`；`native-code: 'arm64-v8a'`。
  - `aapt2 dump xmltree AndroidManifest.xml`（exit 0）：`package="com.greyridge.frontline"`、`minSdkVersion=29`、`targetSdkVersion=36`，未出现 `debuggable` 属性。
  - `apksigner.bat verify --verbose --print-certs`（需 `JAVA_HOME=E:\Unity\Editors\6000.7.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK`；exit 0）：`Verifies`；v2=true、v1/v3/v3.1/v4=false；`Signer #1 certificate DN: C=US, O=Android, CN=Android Debug`；证书 SHA-256 `d86e7406e84a1ee44ae5c77c3f3033c3e6a31f2532dc02dbb6b9c5d26cb8a570`。
  - `zipalign.exe -c -P 16 -v 4`（exit 0）：末行 `Verification successful`。
  - `verify_apk_zip.py`：`entries=537 crc_test=OK`；`lib/` 只有 `lib/arm64-v8a`，3 个 `.so`（`lib_burst_generated.so`、`libil2cpp.so`、`libunity.so`），`ARM64_ONLY=True`。
  - 版本计数器未递增：`BuildConfig\version-counter.json` 仍为 `successfulApkCount: 40`（SHA-256 `397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709`）。
- **设备运行：NOT TESTED / BLOCKED**。`verification\device_check.txt`：`adb.exe exists=True`，`adb devices -l` 输出 `List of devices attached` 为空；`emulator.exe exists=False`（`%USERPROFILE%\.android\avd` 仅有占位目录 `RTS_Test_API29.avd`、`RTS_x86_API29.avd` 等，无可用模拟器）。不得将 APK 构建/包核验成功写成 Android 真机运行成功；检测后已执行 `adb kill-server`，无 adb/java/Unity 残留进程。

## 6. UDS 环境状态（P0-01F）

- 完整根因证据、历史挂起链与执行边界见 `GR_UDS_STABILITY_PLAN.md`；历史 `UDS_ROOT_CAUSE_REPORT.md` 结论为 PARTIAL。
- 本轮实际表现：
  - EditMode、PlayMode、BuildPc 日志未出现 `worker timed out` / `udsdb_open` / `Fatal Error`，均正常退出；
  - BuildAndroid 日志出现 1 条 `[OnDemand] Worker 0: ... worker timed out connecting with editor`（11:32:40），但构建继续完成 Gradle 打包，`Build Finished, Result: Success.`，随后 `Exiting batchmode successfully now!` 并 exit 0，无退出挂起；
  - 四任务均未达到 15 分钟、未触发超时、未重试。
- 判定：**环境问题仍为 PARTIAL（未根治，仅本轮未阻塞）**；继续遵守不删 Library、不删 UDS 数据库、不换 Unity 版本、不修改系统注册表的边界，后续阶段继续使用串行 + 15 分钟超时 + 最多一次有记录重试的包装器。

## 7. 核心缺陷登记与回归方案（P0-01G/H）

完整源码依据行号、影响与每项回归测试方案见 `GR_P0_DEFECT_REGISTER.md`；本轮**只核实、登记、提出修复顺序建议，未修改任何玩法代码或数值**。

| 编号 | 对应问题 | 本轮核实状态 | 结论边界 |
|---|---|---|---|
| P0-D-01 | eliminated 胜负判定未统计载具 | **确认**：`P1BattleManager.cs` L1431-1460 `EvaluateVictoryGdd()` L1440-1450 只统计 `Units`（步兵）存活；一方步兵为 0 即 `EndGame(...,"eliminated")`，即使仍有坦克/火炮/反装甲班；L1434-1439 的 `base_destroyed` 优先 | 待 ChatGPT 裁定“全歼”纳入哪些战斗单位；本轮不修 |
| P0-D-02 | R43A-D1 红方 AI 科技被建造分支阻断 | **确认**：`P1Base.cs` L1953-1962 `TickRedAI()` 中 `canTank` 为真但 `QueueUnit(1,UnitTank)` 返回 <0 时仍无条件 `return`，跳过同帧后续炮兵/兵营步兵/科技研究；历史报告 L66/L71 记录 FOB 未完工时 `PROD_REJECTED ... requires_fob` 阻断研究 | 待 P1 授权修复；本轮不修 |
| P0-D-03 | R43A-D2 红方 AI 研究能力/单槽位边界 | **设计边界/能力缺口（非崩溃缺陷）**：`P1Tech.cs` L135-152 `PickAiTech` 仅看已完成科技/已建工厂/补给和固定储备 40；`P1Base.cs` L1981-1993 只在已建成研究中心且未研究时调用；双方单研究槽位、无科技队列 | 待裁定是否需要科技队列；本轮不改 |
| P0-D-04 | 炮击命中后仍继续覆盖任务 | **确认两条源码事实**：`P1Artillery.cs` `Impact()` L453-521 结算伤害后未清 `hasMission`；`Fire()/Tick()` L371-405 继续装填并向旧落点发射至弹尽（`TakeDamage` L533 或 `ClearMission/SetDestination` 才清）；红方 AI `P1Tank.cs` L1027-1057 仅 `!hasMission && !hasOrder` 才选新炮击点；`SetMission` L285-300 直接覆盖并重置 `aimTimer` | 需 ChatGPT 明确“单次炮击 vs 持续炮击/允许覆盖”预期语义；本轮不修 |
| P0-D-05 | HUD 缺失动态文字 | **未复现/待澄清**：`P1BattleManager.cs` L12047-12077 按缓存刷新蓝票/红票/剩余 MM:SS/据点文本；L12108 起载具卡片按状态缓存刷新；历史真实截图 `pc_player_battle.png` 可见暂停/蓝票 120/剩余 04:59/据点 B 中立 0%/红票 120/小队与载具卡片/补给 300 人力 12/车辆 2/4 等。登记其他 HUD 局限（无自动测试完整覆盖缓存分支、底部提示可能重叠、自产多载具无独立卡 R42-D1） | 待 ChatGPT 提供具体缺失元素/截图；不伪造修复 |
| P0-D-06 | UDS 环境错误/挂起 | 确认环境层，历史根因链见 `GR_UDS_STABILITY_PLAN.md` | PARTIAL；继续受保护治理 |
| P0-D-07 | GDD 数值代际冲突 | 已定位（主目录旧 GDD vs Handover_v1.2 GDD_v1.2 vs 运行配置 300s/120:120） | 待裁定，见 `GR_DESIGN_BASELINE_DECISION.md` |
| P0-D-08 | V15B 独立美术审查未闭环 | 审图材料已交付但独立审美结论仍未形成；R3 暂不批准 | 不启动返工 |

**建议修复顺序（仅建议，未执行）：** P0-D-01 → P0-D-02 → P0-D-04（语义确认后）→ P0-D-05（澄清后）→ P0-D-03（能力决策）→ UDS 环境持续项；任何修复需 ChatGPT 下一阶段执行令授权。

## 8. 证据分类与待 ChatGPT 裁定

- **本轮新证据（2026-12-27）**：`P0_01_EVIDENCE\` 下 379 个文件、总 598,446,760 B（全量清单见 `P0_01_EVIDENCE\manifests\p0_evidence_inventory.csv`；摘要见 `GR_P0_EVIDENCE_MANIFEST.md`）。
- **历史只读引用（未覆盖/未删除）**：`Docs\Evidence\VISUAL_15A*`、`VISUAL_15B*`、`VISUAL14E`、`GR_VISUAL_AUDIT_02`、`GR_VISUAL_PIPELINE_01`、`ART-PIPELINE-01` 等，历史报告中的 362/362、51/51、旧构建记录只作为历史基线。
- **待 ChatGPT 裁定事项：** ① 是否批准 GDD_v1.2 P1 = 300 秒/120:120 为当前权威基线、旧 GDD 归档；② 是否确认 300 票/8–10 分钟仅作未来 MVP 目标；③ P0-D-01 全歼纳入哪些战斗单位；④ P0-D-04 炮击单次/持续语义；⑤ P0-D-05 具体 HUD 缺失元素；⑥ P0-D-03 是否需要科技队列；⑦ UDS 根治/Android 设备/正式签名等后续授权；⑧ V15B/V15A/V14 独立美术重交/返工授权（当前明确不批准 R3）。
- **停止条件：** GR-P0-01 交付完成，立即停止开发；不开始 P1、不修复上述缺陷、不启动美术返工或 VISUAL-16/R3，不 Push/Merge/发布，等待 ChatGPT 独立审查与下一阶段正式执行令。