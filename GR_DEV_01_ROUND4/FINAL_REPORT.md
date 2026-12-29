# GR-DEV-01 ROUND 4 — 最终执行报告

> 项目：灰脊战线（Grey Ridge）  
> 执行主体：Doubao Work MainAgent（唯一执行节点，未创建子智能体）  
> 日期：2026-12-29（UTC+8）  
> **声明：本报告是 MainAgent 的执行与自评记录，不构成 ChatGPT 独立审查结论；MainAgent 不自行签署美术 PASS、UI PASS 或整体产品 PASS。**

## 1. 执行摘要

Round 4 在隔离开发工程 `E:\Game_AI_Agent\GreyRidgeGame_DEV01` 的 `dev/gr-dev-01-production` 分支从 Round 3 基线 `0d55cfd4a901df5841d10651b534270f9a481cd1` 继续，完成并提交了本地开发提交 `66b6d45592b01aed3076b1d5a3c6ee8325d58dfa`。

- 环境视觉：新增 V6 非平铺地表 PBR 四图、岩石 PBR 三图、绿色/枯色叶片卡和 R5.3 接触阴影；修正了岩石材质金属度误传（`1.0f → 0.0f`）导致的近黑团块；平滑了灌木/岩石网格并降低道路、民房、集装箱饱和度。
- V14：生成独立 `ArmorFactory_R5_3.prefab` 与 15 个材质，保留 R5.2 全部资产；修复 Wood Mask A 通道；新增接触阴影；实测 LOD0/1/2 三角数 13018/7820/688。
- PC UI：无需 `-p1ugui` 默认进入 uGUI；14 个必需图标；1280×720、1600×900、1920×1080、2560×1440 四分辨率全部 8/8 状态通过，核心战区遮挡 0.000%。
- Android UI：保留 800×360dp 独立布局；新 Toast 176×18dp/1.5s；全部瞬时与稳态状态均达上限；小地图折叠键 56×56dp 纳入 HUD 并集统计。
- 性能：真实 Player（Development，1920×1080）全场景采样。Production 峰值 389.60→168.11ms（-56.9%），Combat 162.34→19.10ms（-88.2%），Sustained Combat 234.25→163.25ms（-30.3%）；残留尖峰已定位到首次使用纹理的同步上传，未完全消除，判定 PARTIAL。
- 测试与构建：EditMode 387/387（新增 5 项）、PlayMode 71/71；Windows Development 构建与 Player 验证通过；Android ARM64 IL2CPP APK 构建成功（开发 QA 签名），真机验证因无设备 BLOCKED。

## 2. 工程保护

- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`，分支 `wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`。
- `round3_protection_verify.py` 复核：`status --short` 37 条；917 个保护文件全部存在；`mismatches: 0`；`formal_matches_baseline: true`。
- 未覆盖、未修改、未 Push/Merge/Rebase 正式工程；全部开发在隔离工程完成。
- R2/R3/R4/R5/R5.1/R5.2 历史资产保留，R5.3 为独立新增目录，未删除历史版本。
- 本轮未自动操作用户桌面、Chrome、键鼠；未要求或上传对话附件；未创建子智能体。

## 3. Round 3 基线

- 开发工程基线 HEAD：`0d55cfd4a901df5841d10651b534270f9a481cd1`（提交前已核对）。
- R3 自动化基线：EditMode 382/382，PlayMode 71/71。
- R3 性能基线（Development Player，1920×1080）：idle 54.61fps/max 98.93ms；multi 55.48/120.36；production 54.55/389.60；combat 57.48/162.34；sustained 57.09/234.25ms（20s）。
- R3 Android 指标：A1 22.76%、A2 21.51%、A3 40.44%、A2-P 22.76%，Toast 瞬时超阈。

## 4. 实际资产修改

### 4.1 环境资产（`Assets/GreyRidge/Art/Resources/P1Battlefield/`）

- `Tex_P1GroundPBR_Base_V6.png`、`Tex_P1GroundPBR_Normal_V6.png`、`Tex_P1GroundPBR_AO_V6.png`、`Tex_P1GroundPBR_Rough_V6.png`：2048×1536 非平铺地表 PBR 四图（由 `src/round4_gen_textures.py` 生成）。
- `Tex_RockPBR_Base.png`、`Tex_RockPBR_Normal.png`、`Tex_RockPBR_Mask.png`：512 岩石 PBR 三图；`P1BattlefieldArt.BuildRockMaterial` 修正岩石 metallic 为 0（此前误传 1.0 导致近黑）。
- `Tex_FoliageLeafCard_Green.png`、`Tex_FoliageLeafCard_Dry.png`：256 透明叶片卡；配合平滑灌木/树冠网格。
- `Tex_ContactShadow_R53.png`：256 R5.3 建筑底部接触阴影。
- `P1BattlefieldMap.cs`：道路、民房墙面/屋顶降饱和与明度调整；`P1LightingV13.cs`：降低冷蓝环境光、调整补光；`P1EnvArt.cs`：入口集装箱漆面降饱和/降高光。

### 4.2 V14 R5.3（保留 R5.2）

- `Assets/GreyRidge/Art/Resources/P1Buildings/R5_3/ArmorFactory_R5_3.prefab`
- `Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R5_3/V14/`：15 个材质（14 个建筑材质 + `M_R53_ContactAO.mat`）。
- `Assets/GreyRidge/Art/Textures/Buildings/R5_3/V14/M_BldWood_Mask_R53.png`：Wood Mask A 通道修复。
- `P1Base.cs` / `P1BaseArt.cs`：优先加载 R5_3，缺失时回退 R5_2；不复制到其他建筑。
- 独立实验室场景 `Assets/GreyRidge/Art/Scenes/GRDev01_R53_Lab.unity` 与 20 张真实 Unity 渲染图。

### 4.3 脚本与其他资产

- 修改：`P1Base.cs`、`P1BaseArt.cs`、`P1BattleManager.cs`、`P1BattlefieldArt.cs`、`P1BattlefieldMap.cs`、`P1EnvArt.cs`、`P1LightingV13.cs`、`P1Tank.cs`、`P1UgUiLayer.cs`、`P1UiIconSet.cs`、`ProjectSettings/ProjectSettings.asset`（版本 0.43 / code 43）、`P1Round3R52EditModeTests.cs`。
- 新增：`GRDev01Round4Setup.cs`、`GRDev01V14R53Lab.cs`、`GRDev01Round4Build.cs`、`GRDev01Round4Verify.cs`、`P1Round4VisualUiPerfEditModeTests.cs`。
- 性能相关代码：`P1BattleManager.SpawnProducedSquad` 与 `BuildTeam` 改为共享材质 `sharedMaterial` + 缓存 `producedSquadMatBlue/Red`，避免每单位新建材质；`P1Tank` 缓存坦克 Prefab 与 4 个 PBR 材质（`TankPrefabCached` / `TankPbrCached`）。

## 5. 战场整体视觉改善

- V6 非平铺地表替代旧重复平铺纹理，RTS 俯视下地面由规则网格感变为连续的橄榄-赭色渐变与起伏明暗。
- 岩石由近黑团块修复为可辨识的浅褐/灰色岩石；灌木改为平滑轮廓与叶片卡簇；集装箱由高饱和橙褐色降为哑光军事辅助色。
- 对照图：`A_ENVIRONMENT/before_round3/` 对 `A_ENVIRONMENT/after_round4/`；完整 R4 真实 PlayMode 图为 `A_ENVIRONMENT/playmode_r4/`（13 张）。
- **仍存在的观感问题（PARTIAL）**：标准 RTS 下地貌整体仍偏黄绿，道路为扁平带状、缺少路肩/车辙，民房与废墟体块偏简单，树冠在近景仍偏几何化，整体离完全写实仍有差距。

## 6. 地表材质改善

V6 四图为 2048×1536 非平铺生成，Base/Normal/AO/Rough 分别接入 URP Lit；Normal 线性导入；Android 覆写 ASTC_4x4。原有 V5/V4 贴图保留未删除。未通过曝光/饱和度全局拉高掩盖问题。**判定：PARTIAL（有可见改善，未达到完整写实融合）。**

## 7. 植被改善

新增绿色/枯色叶片卡和更平滑的灌木/树冠网格；R4 PlayMode 截图中灌木由绿色石块变为簇状叶团，枯黄灌木与地表颜色更协调。**仍为 PARTIAL：单棵树冠近景层次有限，尚无真正的枝干/多层叶片结构。**

## 8. 岩石改善

岩石启用 512 PBR Base/Normal/Mask，粗糙度低、金属度 0；修正了圆 3 遗留的金属度误传缺陷后，岩石底色与地面接触明显自然。**判定：PARTIAL（RTS 可读，近景细节有限）。**

## 9. 道路改善

`P1BattlefieldMap` 对道路材质降饱和、降亮度，R4 截图中道路不再为高饱和黄土带，与 V6 地面更协调。**判定：PARTIAL：仍为平面带状网格，路肩、车辙、碎石、泥土过渡未完成。**

## 10. 民房与聚落改善

民房屋顶（红/蓝瓦）与墙面降低饱和与明度，整体与 V6 地面及 R5.3 主建筑色温更统一；新增结构与比例改动未完成。**判定：PARTIAL：仍为简化的程序化民房，门窗细节与建筑比例尚未重制。**

## 11. V14 R5.3 改进

- 保留 R5.2 工业主体、山墙附楼、后侧锅炉房、装卸区、屋面设施与功能接口。
- 针对性改进：材质整体降低高光（Body 0.84、Roof 0.82、Concrete 0.68、Canvas 0.60、Metal 0.96、Galv 0.95、Glass 1.0）， Wood 通过 Mask 控制有效光滑度约 0.094–0.188、有效金属度 0；修复 Wood Mask A 通道（通道均值 `[0, 0.8988, 1, 0.1388]`）；新增 `M_R53_ContactAO` 与 `Tex_ContactShadow_R53` 软接触阴影。
- 中性受控光与正式游戏光分别验证：`B_V14_R53/compare_r52_vs_r53/`（R5.2 对 R5.3）与 `lab_r53/`（20 张，含中性光 rear 接触阴影、蓝红双方、标准 RTS、远距 LOD1/LOD2）。
- 邻近旧资产：`P1EnvArt.BuildDetailedContainer` 生成的入口集装箱（材质 `envContainerOlive` / `envContainerOxide` / `envContainerSteel`，Prefab 来源为运行时代码构建并保留 OBB 障碍）经确认不是无意义占位体，未隐藏/删除；R4 降低漆面饱和度与高光后与 R5.3 工厂色调更协调。
- **判定：PARTIAL（R5.3 有可测改进，但阴影冷蓝仅温和改善、局部盒状感与立面重复仍待独立审查）。**

### 11.1 材质通道与 LOD 实测

- 材质清单与 Base/Normal/Mask 映射、`_Metallic`、`_Smoothness`、`_BumpScale`、`_OcclusionStrength` 见 `B_V14_R53/material_channels.json` 与 `r53_setup_verification.json`。
- Prefab LODGroup：FadeMode=None，size=8.022；阈值 `0.14 / 0.065 / 0.01`；三角数 `13018 / 7820 / 688`；各 1 个 renderer；总计 4 个 renderer（含 ContactAO）。R2 报告中 0.09/0.045/0.008 与 setup_verification 的矛盾已消除：R5.3 统一使用 0.14/0.065/0.01，R5.2 历史资产不变。
- 实际 Unity 运行时（PlayMode，LOD Bias=2）：远距 LOD1 激活且实际绘制 7820 三角，极远 LOD2 激活且实际绘制 688 三角（见 `B_V14_R53/lod_runtime.json`），阈值、配置与实际激活一致。

## 12. PC UI 改进

- 默认启用：R4 Player 启动命令**不含** `-p1ugui`，验证 `commandLineHasP1ugui=False`、`ui_layout=pc`、1920×1080 默认 uGUI 工作。旧 IMGUI 兼容回退保留。
- 图标：V2 共 14 个必需键（infantry、tank、antitank、fieldgun、engineer、supply、building、production、build、tech、move、attack、defend、minimap）已由 `P1UiIconSet` 提供，32px，统一军事风格；验证读数 `required=14 version=2`。
- 交互：R4 Player 验证通过单位选择、命令栏、建筑循环选择、生产面板、队列坦克、生产完成、资源扣减（1170→1020）、科技面板/建造界面截图；UI 指标 1280×720、1600×900、1920×1080、2560×1440 全部 8/8 状态通过，核心战区遮挡 0.000%，越界 0，最小控件 36px（PC 规范），见 `C_PC_UI/`。
- **判定：PASS（技术指标与交互验证通过；不代替独立 UI 最终验收）。**

## 13. Android UI 改进

- 800×360dp 独立布局继续使用（1600×720 捕获，captureScale=2），非缩小 PC 布局。
- Toast 176×18dp、1.5s、10.5 列文字；全部状态同时检查含 Toast 瞬时与稳态：
  - A0 11.26% / 11.26%（≤12%）
  - A1 19.58% / 18.48%（≤20%，R3 为 22.76%）
  - A2 18.33% / 17.23%（≤20%，R3 为 21.51%）
  - A3 36.17% / 36.17%（≤40%）
  - A3 queue 37.27% / 36.17%（≤40%，R3 40.44% 超阈）
  - A2-P 19.58% / 18.48%（≤20%，R3 22.76%）
  - A3 placement cancelled 37.27% / 36.17%（≤40%）
- 小地图折叠键：`a_mm_toggle` 112×112px = 56×56dp，位于 (1472,16)px（距右/上边缘各 8dp），已计入 HUD 并集统计，未排除；触控目标 ≥48dp，边界 0 越界。
- 交互回归：Android Editor 模拟点击 15 次 pointer 事件，完成选单位、选建筑、生产面板、队列、放置、取消放置与 Toast 反馈；**仅为 Editor 模拟交互，不是真机 PASS**。
- **判定：PASS（UI 面积与模拟交互指标；Android 真机验证 BLOCKED）。**

## 14. Windows 性能数据

工具：Development Player（Mono2D/IL2CPP? 本期 Windows 为 Mono2x，Direct3D11，FrameTimingStats=true，1920×1080）；数据源逐项标注在 `E_PERFORMANCE/r4_pc_verify.json`：主线程 `ProfilerRecorder:Internal/Main Thread`、CPU 帧时间 `FrameTimingManager.GetLatestTimings.cpuFrameTime[0]`、GPU 帧时间 `gpuFrameTime[0]`、GC `ProfilerRecorder:Memory/GC Allocated In Frame`、DrawCall/SetPass/Triangles `ProfilerRecorder:Render/*`、纹理内存 `ProfilerRecorder:Memory/Texture Memory`、内存快照 `Profiler.GetTotalAllocatedMemoryLong/GetTotalReservedMemoryLong/GetMonoUsedSizeLong/GetAllocatedMemoryForGraphicsDriver`。未用估算值替代 -1。

| 场景 | R3 均值FPS / 最大ms | R4 均值FPS / 平均ms / 最大ms | 最大帧改善 | R4 CPU/GPU 帧时间均值 | R4 DrawCalls 均值 |
|---|---|---|---|---|---|
| idle_base (15s) | 54.61 / 98.93 | 59.28 / 16.87 / 84.00 | -15.1% | 16.87 / 12.68 ms | 730 |
| multi_building (12s) | 55.48 / 120.36 | 59.53 / 16.80 / 35.17 | -70.8% | 16.80 / 13.98 ms | 871 |
| production (16s) | 54.55 / 389.60 | 58.78 / 17.01 / 168.11 | -56.9% | 17.00 / 14.11 ms | 849 |
| combat (12s) | 57.48 / 162.34 | 59.67 / 16.76 / 19.10 | -88.2% | 16.76 / 14.20 ms | 845 |
| sustained_combat (30s) | 57.09 / 234.25（20s） | 59.10 / 16.92 / 163.25 | -30.3% | 16.92 / 14.05 ms | 777 |

- 纹理内存 193.4–257.2MB；平均每帧 GC 分配 9.2–35.8KB，单帧最大约 1.55–1.68MB。
- 尖峰根因调查（逐帧原始 CSV）：
  - production 帧 775（t=13.198s）：主线程 168.09ms、delta 168.11ms；`textureMemoryBytes` 同帧由 245,595,654 增至 254,335,686（+8.74MB），`producedTanks0` 0→1，定位为坦克首次生产生成时同步加载/上传坦克贴图与材质资源。
  - sustained_combat 帧 606（t=10.296s，163.25ms）与帧 1317（t=22.356s，153.38ms）：同帧纹理内存分别 +3.15MB、+3.15MB，GC 分配同帧升至 312KB/320KB，主线程阻塞；GPU 帧时间为 -1（FrameTimingManager 未返回该帧 GPU 值），非 GPU 瓶颈证据。
  - idle/multi 尖峰仅 84ms/35ms 且多出现在启动/切换初期，Combat 已无尖峰。
- 优化前后：共享材质与缓存使 Combat 尖峰消除、Production 尖峰下降超一半；残留尖峰尚未完全消除，**判定：PARTIAL**（根因已定位，需后续把首次使用的坦克/FX 贴图预热到加载阶段）。

## 15. 自动化测试

- EditMode：**387/387 passed，0 failed，0 skipped**（R3 基线 382，新增 5 项，位于 `P1Round4VisualUiPerfEditModeTests.cs`），XML `F_BUILD_TESTS/editmode_results.xml`。
- PlayMode：**71/71 passed，0 failed，0 skipped**，耗时 115.23s，XML `F_BUILD_TESTS/playmode_results.xml`。
- 说明：在 Android 构建后主动切回 StandaloneWindows64 目标运行 EditMode（R5.1/R5.2 历史测试的贴图尺寸断言依赖 Standalone 平台导入尺寸；Android 平台覆写 maxTextureSize 256/512 会导致历史测试失败，已在已知缺陷登记）。PlayMode 在切目标后的首次重跑出现一次挂起（`P1TankBarrelElevationPlayModeTests` 第 141 行 ClearManualTarget 后无日志推进），终止该进程后干净重跑 71/71 通过；挂起风险如实登记。
- 未删除、跳过或篡改任何测试。

## 16. Windows 构建

- 结果：Succeeded；Development；Mono2x；Direct3D11；场景 `00_MainMenu` + `01_GreyboxBattle`；315 files / 699,052,497 bytes；exe 575,488 bytes；SHA-256 `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`；错误 0，警告 19，构建 131.5s。
- 输出：`E:/Game_AI_Agent/GreyRidgeGame_DEV01/Builds/Round4/PC/GreyRidgeFrontline_R4_Win64.exe`，记录 `F_BUILD_TESTS/pc_build_record.json`。
- 实际启动验证：Player 退出码 0；主菜单、进入战场、加载 R5.3 装甲厂、14 图标、无 `-p1ugui` 默认 uGUI、选步兵、选建筑、生产面板、队列坦克、坦克产出、战斗伤害检查全部为 True；6 张真实运行截图 `pc_r4_01..06`；日志 `player.log`（13.7MB，无阻塞性错误）。**判定：PASS**。

## 17. Android 构建及 BLOCKED 项目

- 结果：Succeeded（Release、IL2CPP、ARM64、OpenGLES3+Vulkan、ASTC、minSdk29/targetSdk36）；耗时 987.6s；APK 205,042,142 bytes；SHA-256 `cc0733b25285c981da145db74c9ce1b16c02a3c7d868eaae5f1ee66cd20038bd`；错误 0，警告 27。
- APK 审计：仅 `arm64-v8a`；libs `libil2cpp.so` 53,325,072B、`libunity.so` 21,436,240B、`lib_burst_generated.so` 418,816B；无 `armeabi-v7a`；贴图导入审计 45/45 为 `ASTC_4x4`。
- 签名：v2 签名通过，证书 `C=US, O=Android, CN=Android Debug`，SHA-256 `d86e7406e84a1ee44ae5c77c3f3033c3e6a31f2532dc02dbb6b9c5d26cb8a570`；**Debug Keystore 仅开发 QA 包，不是商店正式签名**。
- 构建日志警告：URP Terrain/Lit Shader 相关警告 27 条未全部消除，详见构建日志；产出包体积 205MB 偏大，后续可裁剪未使用资源与压缩。
- **BLOCKED（真机）**：`adb devices` 无连接设备；无 Android 真机/模拟器运行，无法验证触控、温控、电池、长时间运行和真机性能；不将 APK 构建通过等同真机通过。**判定：Android 构建 PASS（开发 QA），Android 真机验证 BLOCKED。**

## 18. 公开证据链接

- 仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
- Round 4 独立分支：`gr-dev-01-round4`
- 入口目录：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round4/GR_DEV_01_ROUND4`
- 入口文档：`GR_DEV_01_ROUND4/INDEX.md`、`GR_DEV_01_ROUND4/FINAL_REPORT.md`、`GR_DEV_01_ROUND4/MANIFEST.json`、`sha256sums.txt`、`PUBLIC_INDEX.json`
- 证据内容：环境贴图与前后对照、R4 真实 PlayMode 截图 13 张、R5.3 Lab 20 张与 R5.2/R5.3 对照、材质通道与 LOD 实测、PC 4 分辨率截图与指标、Android 截图与指标、性能原始 CSV、双平台构建记录与 APK 审计、测试 XML、正式工程保护与本地 Git 记录。
- 未覆盖历史分支 `main` / `gr-a-01` / `gr-dev-01-round1` / `gr-dev-01-round2` / `gr-dev-01-round3`；未要求用户上传附件。

## 19. 已知缺陷与未完成问题

1. 残留性能尖峰：Production 168.11ms、Sustained 163.25/153.38ms，根因为首次使用贴图同步上传；未完成加载期预热。
2. 环境仍为 PARTIAL：道路无路肩/车辙，民房与废墟仍简化，树冠近景几何化，地表整体偏黄绿。
3. V14 R5.3 阴影冷蓝仅温和改善，局部盒状感、侧墙/附楼平整与立面重复仍存在；未复制到其他建筑。
4. PC 1600/2560/1280 与 Android 均为 Editor 捕获/模拟，不是实体显示器或真机验证。
5. PlayMode 有一例切平台后首次运行挂起（重跑通过），历史贴图测试依赖 Standalone 平台导入尺寸。
6. Android Debug 签名、APK 205MB、URP Shader 27 条警告；无真机验证（BLOCKED）。

## 20. 下一轮实际开发任务

1. 加载期预热坦克与战斗 FX 贴图/材质，验证 Production/Sustained 尖峰 <50ms。
2. 道路路肩/车辙/碎石过渡、民房比例与门窗重制、树冠多层叶片结构。
3. R5.3 冷蓝阴影与立面分区二次精修（不复制模板）。
4. Android 真机性能/触控/温控/电池验证（设备到位后）。
5. 修复历史贴图测试对 Standalone 平台的隐式依赖；消除 PlayMode 挂起复现条件。

## 21. 分项判定（MainAgent 自评，不构成独立审查）

| # | 项目 | 判定 | 依据摘要 |
|---|---|---|---|
| 1 | 战场整体视觉 | PARTIAL | 地面/岩石/植被/色调有可见改善；整体仍偏简化，待独立审查 |
| 2 | 地表材质 | PARTIAL | V6 非平铺四图接入；地貌融合仍不足 |
| 3 | 植被 | PARTIAL | 叶片卡+平滑灌木生效；树冠层次有限 |
| 4 | 岩石 | PARTIAL | PBR+metallic 修复后形态可读；近景细节有限 |
| 5 | 道路 | PARTIAL | 降饱和完成；路肩/车辙未做 |
| 6 | 民房与聚落 | PARTIAL | 色调统一；比例/门窗未重制 |
| 7 | V14 R5.3 | PARTIAL | 独立资产/材质/Wood Mask/ContactAO/LOD 实测完成；冷蓝与盒状感仍存 |
| 8 | PC UI | PASS（技术指标） | 默认启用、14 图标、四分辨率 8/8、Player 交互检查通过 |
| 9 | Android UI | PASS（指标/模拟）；真机 BLOCKED | 瞬时与稳态全部达限；无真机 |
| 10 | Windows 性能 | PARTIAL | 尖峰显著下降，根因已定位但残留尖峰未消除 |
| 11 | 自动化测试 | PASS | EditMode 387/387、PlayMode 71/71（含一次挂起重跑说明） |
| 12 | Windows 构建 | PASS | 构建成功、Player exit 0、13 项检查 True |
| 13 | Android 构建 | PASS（开发 QA） | ARM64/ASTC/v2 审计通过；Debug 签名非商店包 |
| 14 | 正式工程保护 | PASS | 37 条 status、917 文件 0 差异 |

## 22. 本地 Git 与公开证据提交

- 本地开发分支：`dev/gr-dev-01-production`
- 基线：`0d55cfd4a901df5841d10651b534270f9a481cd1`
- Round 4 提交：`66b6d45592b01aed3076b1d5a3c6ee8325d58dfa`
- 改动：84 files changed, 7031 insertions(+), 95 deletions(-)；提交后工作区干净。
- 公开证据分支 `gr-dev-01-round4` 推送至 `MercedeMir/GreyRidge-P0-01-Review-Readable`，未触碰历史分支；匿名回读核验结果见 `PUBLIC_INDEX.json` 与仓库根 `GR_DEV_01_ROUND4/README.md`。

## 23. MainAgent 自评

本轮完成了真实可运行的 3D/贴图/材质、uGUI、Android 指标、性能采样、测试、双平台构建与公开证据交付；最重要的实际改善是 V6 非平铺地表、岩石金属度缺陷修复、R5.3 接触阴影与 Wood Mask 修复、Android Toast 全部状态达限、Combat/Production 帧时间尖峰大幅下降。  
但环境整体仍未达到完整写实水准、R5.3 有残余观感问题、性能残留尖峰未清零、Android 无真机验证，因此**不能**判定美术 PASS、UI 最终 PASS 或产品整体 PASS，等待 ChatGPT 独立审查后再决定下一阶段。

**本报告不构成 ChatGPT 独立审查结论。**