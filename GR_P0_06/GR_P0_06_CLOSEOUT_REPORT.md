# GR-P0-06 — FINAL BATTLEFIELD VISUAL POLISH & P0 RELEASE READINESS GATE — CLOSEOUT REPORT

- 执行主体：Doubao MainAgent（唯一执行主体；未创建、委派或调用任何子智能体）
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 正式分支：`wp/integrate-v035`
- 进入基线：`ce35eaa613d85ef019d8a85305966d6777031cde`（GR-P0-05 证据补提交）
- 本轮性质：GR-P0 最后集中视觉精修 + 技术回归 + 证据发布；未启动 P1；未对正式工程 Push / Merge / Rebase
- 审查状态声明：**本报告不自行签署任何美术 PASS、整体战场 PASS 或 GR-P0 最终 PASS。** 本报告只提交执行结果与可复核证据，等待 ChatGPT 独立技术与美术裁定。
- Android：**BLOCKED**（未取得真实 Android 设备运行证据，未声称移动端性能通过）

---

## 1. 本轮结论摘要（执行事实，非验收裁定）

| 项目 | 结果 | 证据 |
|---|---|---|
| EditMode 全量 | **362/362 PASS** | `09_TESTS/editmode_p006_attempt2/` |
| P0 专项 PlayMode | **20/20 PASS** | `09_TESTS/playmode_targeted_p006_attempt3/` |
| 全量 PlayMode | **71/71 PASS** | `09_TESTS/playmode_full_p006_attempt2/` |
| Windows Development Build | **SUCCEEDED**（attempt18，final scripts 全包含） | `10_WINDOWS_BUILD_RUN/build_attempt18/` |
| Windows 实跑 / 截图 | **verifyOk=true，exit 0，133 captures，130 PNG** | `10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/` |
| 1280×720 / 1600×900 HUD、科技、结算 | **通过（verify 内置）** | `07_HUD_AND_FLOW/` + `verify.log.gz` |
| 蓝红 R4 建筑加载 | **6/6 loaded / 8+8 slots / 0 fallback** | `06_R4_IN_SCENE/` + `runtime_key_log_excerpt.txt` |
| 地形解析高度 / 寻路 / 碰撞回归 | `heightAtPureFunctionUnchanged=true`，两处高地 `ok=true` | `runtime_key_log_excerpt.txt` |
| 8 个保护文件 | **8/8 MATCH**（过程被 Unity 改写后均按基线恢复） | `12_GIT_PROTECTION/protected_hashes_final.csv` |
| Unity / Player 残留进程 | 测试/构建/实跑后 **0** | `12_GIT_PROTECTION/processes_final.csv` |
| 公开仓库匿名回读 | 由发布后机器明细记录（不内嵌以保持本报告 SHA 自洽） | `14_GITHUB_READBACK/readback_verification.json` |
| 美术 / GR-P0 验收 | **未签署 PASS，等待 ChatGPT 独立审查** | 本报告与全部真实构建截图 |

本轮精修聚焦 GR-P0-05 审查提出的八项问题：地表层次、高地轮廓、道路过渡、植被体积、弹坑真实凹陷、聚落生活环境、R4 环境融合、PC 性能采样。**未通过增加 tris / 材质槽 / 贴图分辨率替代视觉设计**：R4 三座核心建筑模型、材质和设计方向保持 GR-P0-05 不变；主要变化是地表 V5、坡缘/草甸植被层、连续地形 PC 投影、弹坑纯视觉浅碗、世界 UV 不规则路缘、8 栋民房聚落环境、以及运行时透明贴花材质修复。

---

## 2. 任务 A — 地形高差与轮廓

实现位置：`Assets/_Project/Scripts/Runtime/P1/P1BattlefieldArt.cs`

- 保留连续 1.0 m 地形网格：`TerrainSmooth_P006`，**44,585 verts / 88,320 tris / 1 submesh**，两处高地解析高度完全不变（`P1Terrain.HeightAt` 未改写），地图范围、路线、建筑放置与单位寻路未变。
- **PC 选择性地形投影**：`pcTerrainShadow = !Application.isMobilePlatform`；PC 端地形 `shadowCastingMode=On`，使台地/坡面产生自阴影和高差轮廓；移动端维持 `Off`，不改变 `Mobile_RPAsset` 或移动端性能边界。日志：`GROUND_DRESSED ... terrainShadow=On_PC`。
- **坡缘与草甸层**：新增 `BuildP006Dressing()` 静态合批 6 个 Renderer：`P006_SlopeRocks_A/B`（45 块灰褐哑光半埋碎石，沿两处高地坡面）、`P006_Shrubs_Olive/Dry`（82 簇 / 243 团低矮灌木，分布于路肩外/草甸/坡脚）、`P006_Grass_Green/Dry`（420 丛 5 叶草簇，法线向上、不投影、接入 `grassRenderers` 远景隐藏）。日志：`P006_DRESSING slopeRocks=45 shrubClusters=82 shrubsTotalDelta=243 grassClumps=420 addedRenderers=6 tris=83310`。
- **弹坑低矮凹陷（纯视觉）**：`CraterVisualOffset` 仅写入渲染地形顶点，不改解析高度/碰撞/寻路；12 处既有 `P005CraterSites` 中心 -0.13 m 浅碗、外缘 +0.038 m 抛土环，与 V5 焦土渐变配合形成真实凹陷轮廓。
- **性能权衡**：同机位 `static_battlefield_panoramic` 实测 10.558 ms（94.71 FPS），关闭地形投影 `static_terrain_shadow_off` 为 9.640 ms（103.73 FPS），**地形投影成本约 0.918 ms/帧**；关闭全部阴影 `static_shadows_disabled` 为 10.794 ms，与基线差异在噪声内，不以该单一场景宣称全部阴影零成本。选择保留 PC 地形投影，理由是高差轮廓收益明确且单帧成本 <1 ms。

证据：
- `02_TERRAIN_HIGHLAND/ENV_highland_NW_{front,elevated,rts}.png`、`ENV_highland_NC_{front,elevated,rts}.png`
- `02_TERRAIN_HIGHLAND/P006_highland_{NW,NC}_{slope_close,loose_shadowcheck}.png`（新增 5 张坡面/松弛阴影检查）
- `01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/` 对应 35 组同镜头对照
- 游戏内回归：`runtime_key_log_excerpt.txt` 中 `TERRAIN_CHECK` 两处 `ok=True`、`TERRAIN_REGRESSION ... heightAtPureFunctionUnchanged=true`；EditMode/PlayMode 全量回归覆盖寻路/碰撞/建筑放置。

---

## 3. 任务 B — 地表材质和自然层次

实现位置：`Tools/Blender/P0_06/gen_p006_ground.py`、`Assets/_Project/Scripts/Runtime/P1/P1BattlefieldArt.cs`、新增 `Assets/_Project/Resources/P1Battlefield/Tex_P1GroundPBR_Base_V5.png`

- 新建 Blender 4.2.3 生成脚本 `gen_p006_ground.py`，复用 P0-05 generator 函数，输出 **2048×1536 同世界映射** 的 V5 烘焙 BaseMap；不替换 V4 文件，运行回退顺序为 **V5 → V4 → V3 → V2**。
- V5 重点：更丰富的暖/干/冷草甸宏观漂移、裸露土斑、软边不规则路肩、弹坑外围焦土渐变、细颗粒与碎石细节；避免斑驳迷彩、整图噪点和荧光绿。
- 真实运行确认：`PROBE terrainMat=Art_GroundSplat baseMap=Tex_P1GroundPBR_Base_V5:2048x1536`，`BATTLEFIELD_MAP ... groundMap=V5 ... maxhill=2.6 craters=lowRelief+scorch`。

证据：
- `00_PREFLIGHT/V5_preview.png`、`11_SOURCE_ARTIFACTS/Tex_P1GroundPBR_Base_V5.png`、`11_SOURCE_ARTIFACTS/gen_p006_ground.py`
- `03_GROUND_AND_VEGETATION/P006_meadow_near.png`、`P006_meadow_rts.png`、`ENV_material_{grass,mud_crater_soil,plaza,concrete_pad}.png`
- `01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/` 中 `AB_*_overview` 与 `ENV_material_*` 对照。

---

## 4. 任务 C — 道路与环境过渡

实现位置：`Assets/_Project/Scripts/Runtime/P1/P1BattlefieldMap.cs`

- 原 6 条规则矩形路面替换为 `P006RoadStrip`：世界 UV（约 1/5.8 m）、沿路段细分（约 1.9 m 段长）、路缘双频扰动（0.24 + 0.11 m）与稀疏冲刷缺口（0.14 m），端头归零保持路口接续；保留原 6 条中心线、半宽、路线与玩法。
- 6 条路段以 0.045 / 0.0455 / 0.046 毫米级 y 偏移避免共面闪烁；广场八边形半径 ±0.10 m 扰动以打破规则几何边界。
- 未恢复 GR-P0-04 硬边贴片、重复泥斑或水洼几何；道路不遮挡行军路线与战斗可读性。

证据：
- `04_ROADS_CRATERS_RUINS/P006_road_edge_near.png`、`ENV_road_near.png`、`ENV_road_mid.png`、`ENV_road_rts.png`、`ENV_road_loop_mid.png`
- `01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_road_{near,mid,rts}.png`

---

## 5. 任务 D — 植被体积与层次

实现位置：`P1BattlefieldArt.cs`（`BuildP006Dressing`）

- 保留 77 棵既有树木及多色树木方向，不替换/不新增重复树模型。
- 新增草甸/坡脚低矮灌木 243 团（橄榄/干枯两套低饱和材质）与 420 丛 5 叶草簇（绿/干两套，法线朝上、非纯色三角纸片），全部静态合批为 6 个 Renderer，无碰撞，不改变通行。
- 草丛法线朝上、`receiveShadows=false`，加入 `grassRenderers` 远景自动隐藏，控制 RTS 远景噪声与遮挡；材质经 attempt1 首轮调色后降低亮度与干黄占比（attempt2 起收敛为自然橄榄/枯草色）。
- 与地面关系：草簇/灌木沿地形高度落地，坡脚与路肩外分布，不遮挡核心建筑、道路、单位和战斗区域。

证据：
- `03_GROUND_AND_VEGETATION/P006_meadow_near.png`、`P006_meadow_rts.png`
- `03_GROUND_AND_VEGETATION/ENV_vegetation_{north,west,northbelt}_near.png`、`ENV_vegetation_{north,west,northbelt}_rts.png`
- `01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/` 中 `AB_1280x720_vegetation` 与 `ENV_vegetation_*` 对照。

---

## 6. 任务 E — 弹坑与废墟

实现位置：`P1BattlefieldArt.cs`（`CraterVisualOffset` / 渲染地形顶点）、`P1CombatVfx.cs`

- 弹坑：保留 GR-P0-05 柔和焦土渐变方向；新增低矮浅碗渲染凹陷（中心 -0.13 m）+ 外缘抛土环（+0.038 m），不恢复深色甜甜圈环面、不出现悬浮环贴片；不写解析高度/碰撞/寻路。
- 废墟：保留既有多种破坏形态与砖石/木梁/混凝土碎块合批模型，未复制同一组废墟模型；V5 地表 + 地形阴影 + 聚落环境提升废墟与地面的接触关系。
- **附加修复（真实运行时发现）**：首轮最终构建实跑 (`pc_run\p006_attempt5`) 的 `PERF_combat_effects.png` 暴露烧痕/弹坑贴花在 Player 中被渲染为不透明黑方片；定位为 URP 17 Player 裁剪下运行时切 URP/Lit 透明变体失效。本轮在 `MakeTransparentLit` 中改用已进入构建的 `GreyRidge/VFX/SoftSmoke` 透明混合 Shader（关闭软深度淡出与自消融侵蚀），随后重新跑完 EditMode / 靶向 PlayMode / 全量 PlayMode / Build attempt18 / 实跑 `p006_attempt6`；最终 `PERF_combat_effects.png` 已无黑方片，呈现柔和尘烟/火光与透明焦土。

证据：
- `04_ROADS_CRATERS_RUINS/P006_crater_low_angle.png`、`ENV_crater_46_33_{near,rts}.png`、`ENV_crater_90_62_{near,rts}.png`
- `04_ROADS_CRATERS_RUINS/ENV_ruin_{North,South,West,East}_near.png`
- `08_PERFORMANCE/PERF_combat_effects.png`

---

## 7. 任务 F — 民房与聚落环境

实现位置：`Assets/_Project/Scripts/Runtime/P1/P1BattlefieldMap.cs`（`BuildSettlementDressing`）

- 保留 GR-P0-05 的 A/B/C 三种民房体量、位置与碰撞，不推翻重建；在 8 栋既有民房周围增加统一民用聚落语言（新增 106 个合批盒子，不增加寻路/碰撞体）：
  - 每栋 5 段世界空间贴地碎石小径（共 40 段，宽 1.56→0.86 m，向外延伸约 4.4 m，避开台阶遮挡）；
  - 一侧低矮石院墙 + 压顶 + 端柱，另一侧木栅栏/矮石墙交替（共 8 院墙 + 8 围栏/矮墙）；
  - 靠墙柴垛（8 处）；
  - 仅 variant C 两栋增加木柱单坡瓦顶小棚（2 处，控制数量不堆道具）。
- 新增材质 `gravelPath` / `gardenStone` / `shedRoof`，复用 `Tex_RoadDirt_V2` / `Tex_ConcreteStain` / `Tex_RoofTiles_V2`；`gravelPath` 不投影避免贴地闪烁。
- 民房视觉层级仍低于核心战略建筑，未新增高亮色或抢占主体。

证据：
- `05_HOUSES_SETTLEMENT/ENV_house_{A_Farmhouse,B_BrickWorkshop,C_StoneTownhouse}_{front,side,elevated,rts}.png`
- `05_HOUSES_SETTLEMENT/ENV_houses_{north,south}_row.png`
- `05_HOUSES_SETTLEMENT/P006_house_{A,B,C}_settlement.png`、`P006_house_{A,B,C}_settlement_oblique.png`、`P006_house_settlement_row.png`
- `01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/` 民房前后对照。

---

## 8. 任务 G — R4 三座核心建筑与环境融合

- **未重建、未改动 V14 ArmorFactory R4 / V15A ArtilleryFactory R4 / V15B ResearchCenter R4 的模型、FBX、材质槽与设计方向**；保持 GR-P0-05 R4 设计，不将 tris/材质槽数量作为质量目标。
- 将三座 R4 建筑重新放入最终 V5 地表、PC 地形投影、坡缘/植被/聚落环境与既有 `P005_FINAL` 光照下实拍；蓝红双方各 3 座全部加载成功：`loadedR4=6/6`，每座 `blueSlots=8 redSlots=8 bluePbr=8 redPbr=8 blueTex3=8 redTex3=8 fallback=0/0`。
- 环境融合调整主要由地形投影、V5 地表、聚落/道路/植被层次承担；未发现需要改动 R4 材质或几何的强证据，遵循“不得无理由整体重建三座建筑”。

证据：
- `06_R4_IN_SCENE/BF_V14_{Blue,Red}_{front,side,elevated,rts}.png`、`BF_V14_Blue_{road_connection,terrain_fusion}.png`
- `06_R4_IN_SCENE/BF_V15A_{Blue,Red}_{front,side,elevated,rts}.png`
- `06_R4_IN_SCENE/BF_V15B_{Blue,Red}_{front,side,elevated,rts}.png`、`BF_V15B_Blue_terrain_fusion.png`
- `06_R4_IN_SCENE/BF_AllThree_{Blue,Red}_rts.png`、`BF_BlueRed_battlefield_sameframe.png`、`ENV_blue_red_battlefield_wide.png`
- `06_R4_IN_SCENE/{V14,V15A,V15B}_R4_*`（lab/实拍全角度）

---

## 9. 任务 H — 整体美术统一与镜头审查

- **光照与 PostFX**：保持 GR-P0-05 最终 `P005_FINAL` 参数（`sunEuler=47/322 sunI=1.34 fill=0.38 amb=0.55/0.59/0.62 shadowDist=60 qShadows=All sunShadows=Soft shadowStrength=0.62 postExposure=0.7 contrast=8 saturation=16`），未通过拉满亮度制造改善；本轮唯一光照相关变化为 PC 端连续地形投影（见任务 A）。`AB_*` 截图仍给出 Legacy P0-04 vs 当前 P0-05/P0-06 同镜头光照 A/B（1280×720 与 1600×900），并额外提供 35 组 P0-05 vs P0-06 同镜头对照。
- **HUD**：未修改 HUD 布局、交互、信息或占屏面积；真实构建回归 1280×720 与 1600×900 HUD、战斗、科技展开、结算界面（`SETTLEMENT gameOver=True result=DEFEAT - RED WINS`）。
- **镜头检查集**：近景（`P006_*`、`V*_R4_front/side/elevated`）、中景（`ENV_*_near`、`P006_*_settlement`）、RTS 全景（`AB_1280x720_overview`、`AB_1600x900_overview`、`ENV_blue_red_battlefield_wide`）、蓝红同框（`BF_BlueRed_battlefield_sameframe`、`BF_AllThree_*`）、实际战斗/特效（`PERF_combat_effects.png`、`PC_run_*`）。
- 实际画面变化概览：高地坡缘不再只有大块规则色面，坡面有灰褐碎石与低矮灌木带并以 PC 地形自阴影强化高差；草地出现暖/干/冷宏观变化与草丛/灌木层次；道路边界打破直线矩形；民房 A/B/C 出现碎石小径、院墙/木栅栏、柴垛与小棚；弹坑低角度可见真实浅碗与焦土+抛土环；V5 地表与既有 R4 建筑同框仍保持建筑为第一视觉主体。

证据：`07_HUD_AND_FLOW/`、`01_AB_AND_OVERVIEW/`、`08_PERFORMANCE/PERF_{static_battlefield,multi_units,combat_effects}.png`。

---

## 10. PC 性能采样（真实 Windows Development Player）

环境：Unity 6000.7.0f1，WindowsPlayer，Direct3D11，NVIDIA Quadro K4100M，Intel i7-4800MQ，8 逻辑核，24 GB RAM，Quality=PC，1280×720，VSync off，targetFrameRate=-1。测量方式：`FrameTimingManager` 取 CPU 主线程/GPU 帧耗时；`ProfilerRecorder` 取 Draw Calls / SetPass / Triangles / Vertices；运行时求和 Texture2D 大小；每场景 45 帧预热（全景另加 90 帧机位预热）；采样窗口 180/160/160/80/80 帧。PNG 仅作视觉交叉检查，不以单帧 renderMs 代替帧率。

| 场景 | 帧数 | 平均 FPS | 1% low FPS | 平均 ms | p99 ms | CPU 主线程 ms | GPU ms | Draw Calls | SetPass | Triangles | 纹理 MB |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| static_battlefield_panoramic | 180 | 94.71 | 51.66 | 10.558 | 18.296 | 8.601 | 8.613 | 1453.0 | 290.7 | 1,820,405 | 138.5 |
| multi_units_same_screen（40 units / 10 squads） | 160 | 104.27 | 58.78 | 9.591 | 16.904 | 7.888 | 7.792 | 1111.0 | 276.3 | 1,914,300 | 140.5 |
| combat_effects | 160 | 92.93 | 50.14 | 10.761 | 19.905 | 9.402 | 8.343 | 1130.9 | 434.1 | 1,822,540 | 140.5 |
| static_shadows_disabled | 80 | 92.64 | 54.72 | 10.794 | 18.276 | 8.827 | 8.666 | 1494.1 | 368.9 | 1,798,853 | 140.5 |
| static_terrain_shadow_off | 80 | 103.73 | 68.84 | 9.640 | 14.527 | 6.992 | 8.349 | 1430.5 | 312.5 | 1,440,079 | 140.5 |

- **Batches**：Player 构建中 `UnityStats.batches` 未暴露且 Profiler counter 不可用，`perf_metrics.json` 中 `batches=null`、日志 `batches=NA`；**未伪造数值**。Draw Calls 与 SetPass Calls 已实测。
- **阴影开销**：关闭全部阴影与基线差异在噪声内（-0.236 ms），不能据此宣称全部阴影“零开销”；关闭地形投影相对基线降低 0.918 ms（对应地形投影新增约 370k 阴影三角 = 88,320×4 cascades）。本报告只陈述实测，不做超出证据的归因。
- **验证用多单位说明**：`multi_units_same_screen` 通过正式 `SpawnProducedSquad` 追加 6 个班以达到 40 人；该验证钩子生成的是既有 capsule 测试单位（蓝/红基础色），不是 P0-06 新增美术，也不代表最终步兵视觉品质。`PERF_multi_units.png` 仅作性能场景截图，不应作为步兵美术证据。
- 原始数据：`08_PERFORMANCE/perf_metrics.json`、`10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/perf_metrics.json`、`08_PERFORMANCE/runtime_key_log_excerpt.txt`。

---

## 11. 最终技术闭环与失败记录

| 检查 | 结果 | 证据路径 |
|---|---|---|
| CompileCheck `p006_attempt2` | exit 0（34.19 s） | `09_TESTS/compilecheck_p006_attempt2/` |
| EditMode `p006_attempt2` | **362/362 PASS**，exit 0，46.99 s | `09_TESTS/editmode_p006_attempt2/{editmode.xml,job_result.json,unity.log.gz}` |
| PlayMode 靶向 `p006_attempt3`（`-testFilter P1CoreDefectClosurePlayModeTests`） | **20/20 PASS**，exit 0，45.05 s | `09_TESTS/playmode_targeted_p006_attempt3/` |
| PlayMode 全量 `p006_attempt2` | **71/71 PASS**，exit 0，136.24 s | `09_TESTS/playmode_full_p006_attempt2/` |
| BuildPc `attempt18` | exit 0，SUCCEEDED，0 errors，24 warnings，148.61 s；exe sha256 `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`，575,488 bytes，总产物 546,629,638 bytes | `10_WINDOWS_BUILD_RUN/build_attempt18/` |
| Windows 实跑 `p006_attempt6` | exit 0，verifyOk=true，133 captures / 130 PNG，49.42 s，player.log 9,376,839 bytes，postPlayerProcessCount=0 | `10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/` |
| 1280×720 HUD / 科技 / 结算 | `overlaps=0 outOfBounds=0`，科技面板展开 OK，结算 `DEFEAT - RED WINS` | `07_HUD_AND_FLOW/` + `verify.log.gz` |
| 1600×900 HUD / 科技 | `actual=1600x900 dimsOk=True`，`overlaps=0 outOfBounds=0` | `07_HUD_AND_FLOW/PC_run_1600x900_*.png` |
| 蓝红 R4 生成 | 6/6 loaded，各 8+8 材质槽，fallback 0/0 | `06_R4_IN_SCENE/` + `runtime_key_log_excerpt.txt` |
| 回退资产 | `FALLBACK_ASSETS ... R4=3/3 R3=3/3 R2=3/3 legacy=3/3 ok=True` | `runtime_key_log_excerpt.txt` |
| 地形碰撞/寻路/放置回归 | `TERRAIN_CHECK` 两处 ok=true、`TERRAIN_REGRESSION ok=true`、EditMode/PlayMode 全量 | `09_TESTS/` + `runtime_key_log_excerpt.txt` |
| 进程清理 | 无 Unity 族 / Player 残留 | `12_GIT_PROTECTION/processes_final.csv`、`process_cleanup_summary.txt` |

### 保留的失败尝试（未删除、未跳过）

1. **BuildPc `attempt10` / `attempt11` / `attempt12` / `attempt16`**：编译/语法失败（`CS1626 yield in try/catch`、`ProfilerRecorder` 命名空间、`GetInstanceID` 过时、`ShadowQuality` 二义、`CS1513 } expected`）；原始完整日志保留在 `E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE\jobs\BuildPc\<attempt>\`，摘要见 `09_TESTS/failed_build_attempts_summary.txt`。
2. **PlayModeTargeted `p006_attempt1`**：70/71，唯一失败 `WpS2_05_MainMenu_Settings_StartBattle_Pause_ReturnToMainMenu_FreshRestart`（断言 version label is Chinese）；根因是更早失败构建把 `ProjectSettings.asset` 的 bundleVersion 污染为 `0.44-p0-05-pc-verify`。已从 8 文件基线源恢复，并修复 `GreyRidgeP005Build.cs` 失败分支：先 `finally` 恢复 PlayerSettings，再在 try/finally 外 `EditorApplication.Exit(1)`；重跑 `p006_attempt3` 20/20 PASS、全量 71/71 PASS。失败 XML、job_result 与根因记录保留在 `09_TESTS/playmode_targeted_p006_attempt1_FAILED/`。
3. **Process 保护恢复**：每次 Unity 批处理（Editor 测试 / 构建）后 PC_RPAsset / UniversalRenderPipelineGlobalSettings / ProjectSettings 可能被自动改写；每轮后均从 `P0_02_GITHUB_CLONE\02_EVIDENCE\02_GIT_PROTECTION\protection_recovery_records\baseline_files\` 恢复 8 个保护文件并逐项重核，最终 **8/8 MATCH**。
4. **VFX 透明贴花修复后的全量重跑**：`P1CombatVfx.cs` 在 attempt17 后修改，因此废弃 attempt17 作为最终 exe，重新执行 CompileCheck `p006_attempt2` → EditMode `p006_attempt2` → 靶向 PlayMode `p006_attempt3` → 全量 PlayMode `p006_attempt2` → BuildPc `attempt18` → PC run `p006_attempt6`；最终报告所有测试/构建/截图均出自含全部最终脚本的 attempt18 + p006_attempt6。

完整中间尝试与原始大日志保留在本地工作目录 `E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE\`（含 `pc_run\p006_attempt1..5`、`jobs\BuildPc\attempt10..17`、`jobs\PlayModeTargeted\p006_attempt1` 等）；已发布证据中所有 `.log`（命中工程 `.gitignore` 的 `*.log`）统一以**无损 `.gz`** 保存（含 CompileCheck、EditMode、靶向/全量 PlayMode、Build、player 与 verify 日志），XML / JSON / 文本摘要保持明文；压缩策略见 `10_WINDOWS_BUILD_RUN/README_LOGS.txt`。

---

## 12. Git 与保护文件核验

- 正式工程未 Push / Merge / Rebase；未启动 P1；未删除旧版 / R2 / R3 / R4 资产；未清空 Library / DataStore；未覆盖用户历史未提交修改；未使用 `git add -A` 或 `git add .`。
- 本轮独立提交仅包含明确授权的 GR-P0-06 路径：
  - 修改：`P1BattlefieldArt.cs`、`P1BattlefieldMap.cs`、`P1CombatVfx.cs`、`GRP0_05Verify.cs`、`GreyRidgeP005Build.cs`
  - 新增：`Assets/_Project/Resources/P1Battlefield/Tex_P1GroundPBR_Base_V5.png` + `.meta`、`Tools/Blender/P0_06/gen_p006_ground.py`、`Docs/Evidence/GR_P0_06/`
- 用户既有未提交修改保持原状：`README.md`、`Assets/Settings/PC_RPAsset.asset`、`Assets/Settings/Mobile_RPAsset.asset` 及历史未跟踪目录/文件未被加入本轮提交。
- 保护文件基线/最终哈希逐项见 `12_GIT_PROTECTION/protected_hashes_start.csv` 与 `protected_hashes_final.csv`（8/8 MATCH）。
- 独立提交记录见 `12_GIT_PROTECTION/commit_info.md`、`commit_files.txt`、`git_head_after_commit.txt`、`git_status_before_commit.txt`。

---

## 13. 证据清单与发布口径

- 本地证据目录：`E:\Game_AI_Agent\GreyRidgeGame\Docs\Evidence\GR_P0_06\`
- 公开审查仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
- 公开目录：`GR_P0_06/`
- 真实 Unity 截图：**130 张**（全部来自 attempt18 exe 的 `p006_attempt6` 实际运行，1280×720，除明确 1600×900 的 HUD 截图与内置相机截图外）
- 同镜头 A/B：
  - 当前构建内 Legacy P0-04 vs 当前（P0-05/P0-06）：12 张 `AB_*` 原始图（1280×720 与 1600×900）；
  - P0-05 最终 attempt8 vs P0-06 最终 p006_attempt6：**35 张**并排对照图（`side_by_side_P0_05_vs_P0_06/`）。
- 其他 PNG：V5 地表预览 1 张（`00_PREFLIGHT/`）+ V5 原始纹理副本 1 张（`11_SOURCE_ARTIFACTS/`）；证据目录 PNG 合计 **167 张**。
- SHA-256 清单：`13_HASHES/GR_P0_06_SHA256SUMS.txt`（覆盖发布时除 `14_GITHUB_READBACK/readback_verification.json` 与本清单自身以外的全部证据文件）。
- 匿名回读：`14_GITHUB_READBACK/readback_verification.json`。机器统计字段明确区分：
  - `github_api_file_tree_total`（公开仓库 API 文件树 blob 总数）
  - `p0_06_added_files_in_github_tree`（本轮 `GR_P0_06/` 文件树文件总数）
  - `p0_06_files_verified_excluding_self_json`（除自生成回读 JSON 外逐文件下载+校验数量）
  - `core_files_total` / `core_files_readback_ok` / `core_files_sha256_match`（核心文件）
  - `p0_06_added_png_files` / `png_files_total` / `png_readback_http_ok` / `png_sha256_match`（PNG）
  - `p0_06_readback_sha256_match_excluding_self_json`（SHA-256 匹配数）
  - 所有计数口径均以该 JSON 的字段名为唯一来源，不再使用“335/336”式混合口径。

### 目录导航

| 目录 | 内容 |
|---|---|
| `00_PREFLIGHT/` | 执行令、基线哈希、Git 起始状态、起始进程表、V5 预览 |
| `01_AB_AND_OVERVIEW/` | `AB_*` 光照 A/B 原始图 + 35 组 P0-05 vs P0-06 同镜头并排对照 |
| `02_TERRAIN_HIGHLAND/` | 两处高地正面/斜上/RTS + P006 坡面近景/松弛阴影检查 |
| `03_GROUND_AND_VEGETATION/` | 草甸/材质对比/植被近景与 RTS |
| `04_ROADS_CRATERS_RUINS/` | 道路近中远、广场/混凝土/泥地、废墟、弹坑近景与 RTS |
| `05_HOUSES_SETTLEMENT/` | 民房 A/B/C 正面/侧面/斜上/RTS、聚落近景/斜上/排景 |
| `06_R4_IN_SCENE/` | R4 三座蓝红建筑全角度、同框、RTS 及 lab 实拍 |
| `07_HUD_AND_FLOW/` | 1280×720 / 1600×900 战斗、R4 场景、科技展开、结算 |
| `08_PERFORMANCE/` | `perf_metrics.json`、3 张性能场景截图、关键运行日志摘录 |
| `09_TESTS/` | EditMode / 靶向 PlayMode / 全量 PlayMode XML + 完整日志（超长 `.gz`）+ 失败记录 |
| `10_WINDOWS_BUILD_RUN/` | 最终 Build attempt18 日志/记录 + 最终实跑 verify/log/perf（日志 `.gz`）+ `README_LOGS.txt` |
| `11_SOURCE_ARTIFACTS/` | V5 地表原图、生成脚本、本轮源码 diff / stat |
| `12_GIT_PROTECTION/` | 8 保护文件前后哈希、进程清理、Git 状态与提交记录 |
| `13_HASHES/` | `source_asset_sha256.csv`、`GR_P0_06_SHA256SUMS.txt` |
| `14_GITHUB_READBACK/` | 匿名回读机器明细 JSON |

---

## 14. 停止条件检查

1. 所有 Unity / 构建 / Player 进程已停止，无残留（`processes_final.csv`、`process_cleanup_summary.txt`）。
2. 8/8 保护文件最终与基线 SHA-256 完全一致。
3. 历史用户未提交内容未被加入本轮提交。
4. 本轮独立本地提交已完成并保留记录。
5. 公开证据已发布至 `MercedeMir/GreyRidge-P0-01-Review-Readable` 的 `GR_P0_06/`，匿名回读机器明细见 `14_GITHUB_READBACK/readback_verification.json`。
6. 未对正式工程 Push / Merge / Rebase；未启动 P1；Android 保持 BLOCKED。
7. **未自行签署建筑美术 PASS、整体战场 PASS 或 GR-P0 最终 PASS。** 等待 ChatGPT 独立审查与下一阶段指令。