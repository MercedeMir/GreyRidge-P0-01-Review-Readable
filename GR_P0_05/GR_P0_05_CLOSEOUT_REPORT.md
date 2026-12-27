# GR-P0-05 — BATTLEFIELD ART DIRECTION & VISUAL QUALITY CLOSEOUT

- 阶段：`GR-P0-05`（正式工程 `E:\Game_AI_Agent\GreyRidgeGame`，分支 `wp/integrate-v035`）
- 执行主体：Doubao MainAgent（单 Agent，未创建/调用任何子智能体）
- 独立审查节点：ChatGPT（本报告不是 PASS 声明；建筑美术、整体战场美术与 GR-P0 最终裁定均等待 ChatGPT 独立复核）
- 证据入口：本目录 `Docs/Evidence/GR_P0_05/` 与公开审查仓库 `GR_P0_05/`（匿名回读统计见 `REVIEW_ACCESS_INDEX.md`、`13_GITHUB_READBACK/readback_verification.json`）
- 所有正式视觉证据均来自 **真实 Unity 6000.7.0f1 URP PC Development 构建（`0.44-p0-05-pc-verify`）实际运行**；未使用 Blender 视口图、AI 合成图或静态渲染图冒充。

## 1. 最终技术结果（机器可核验）

| 项目 | 结果 | 证据位置 |
|---|---|---|
| EditMode 全量 | **362 / 362 PASS**（exit 0，30.87 s，0 failed / 0 skipped） | `08_TESTS/editmode_attempt1/` |
| P0 专项 PlayMode（`P1CoreDefectClosurePlayModeTests`） | **20 / 20 PASS**（exit 0，41.83 s） | `08_TESTS/playmode_targeted_attempt1/` |
| 全量 PlayMode（attempt2，修复后） | **71 / 71 PASS**（exit 0，195.13 s，测试耗时 106.73 s） | `08_TESTS/playmode_full_attempt2/` |
| 全量 PlayMode（attempt1，失败记录保留） | 70 / 71，1 failed（原因与修复见第 7 节） | `08_TESTS/playmode_full_attempt1_FAILED/` |
| Windows Development Build | attempt9 **SUCCESS**（exit 0，122.28 s，输出 `builds/PC/attempt9/GreyRidgeFrontline_P0_05_Win64.exe`） | `09_WINDOWS_BUILD_RUN/build_attempt9/` |
| Windows 实际运行 | `pc_run attempt8` exitCode=0，`verifyOk=True`，captures=114（112 PNG + verify.json + verify.log），40.66 s，player.log 1,717,961 bytes | `09_WINDOWS_BUILD_RUN/pc_run_attempt8/` |
| HUD / 战斗 / 科技 / 结算 | 1280×720 与 1600×900 战斗、科技展开、结算流程均 PASS（verify.json 中 HUD_LAYOUT / TECH_PANEL / SETTLEMENT 记录） | `07_HUD_AND_FLOW/`、`09_WINDOWS_BUILD_RUN/pc_run_attempt8/verify.json` |
| R4 六座蓝红建筑生成 | V14/V15A/V15B 蓝红 6 座加载、材质槽/PBR/贴图、建筑单帧与 RTS 实拍 PASS | `06_R4_IN_SCENE/`、`verify.json` |
| 保护文件 | **8 / 8 MATCH**（过程被 Unity 改写 3 个，已按基线恢复并逐文件复验） | `11_GIT_PROTECTION/protected_hashes_final.csv` |
| Android | **BLOCKED**（无真机可验证运行证据，维持原状态，未伪造） | `verify.json` |
| 正式工程 Git | 仅独立本地提交；**未 Push / 未 Merge / 未 Rebase**；未启动 P1；未删除旧版/R2/R3 资产 | `11_GIT_PROTECTION/` |

> 注：`player.log` 中 `[P1Map] ... craters=3D` 为沿用旧日志字符串；P0-05 最终版 `BuildCraters()` 已停用三层 3D 环面网格（见第 3 节 E），实际只保留 V4 烘焙焦土渐变 + 3D 抛土碎石块。

## 2. 总体美术方向与取舍（未自签 PASS）

- 统一色调：V4 连续地表（橄榄绿草地 + 连续土黄路肩/压实土 + 暖土焦痕）、哑光地表（金属度 0 / 平滑度 0.04）、哑光回收材质；道路、广场、基地台地抬回中暖明度；R4 蓝红建筑保持白/蓝灰与橙红工业对比，成为画面主体。
- 主光/补光/环境光/后处理沿用并固化 `P005_FINAL` 配置（见 `01_LIGHTING_AB/lighting_perf_params_excerpt.txt`）：sunEuler=47/322、sunI=1.34、fill=0.38、amb=0.55/0.59/0.62、shadowDistance=60、Soft shadows、shadowStrength=0.62；后处理 postExposure=0.7 / contrast=8 / saturation=16 / bloomIntensity=0.22 / vignette=0.10 / SMH 阴影+高光保护。
- PC 阴影配置由 `P1LightingV13` PC 分支独立设定（shadows=All、cascades=2、shadowDistance=60、High、Soft）；`Mobile_RPAsset.asset` 与受保护 `PC_RPAsset.asset` 未修改（最终哈希均与基线一致）。Android 未构建、未验证。
- 性能：`verify.json` 中建筑单帧渲染 `renderMs≈2.4–2.7 ms`（NVIDIA Quadro K4100M，Direct3D11，PC Development）。地形由 11,253 顶点烘焙网格提升为 44,585 顶点 / 88,320 三角形单网格单 DrawCall（1.0 m 步长，含两处高地）；PC 场景静态合批 Renderer=752，`ENV_ART` 几何仅剩 5 个 Renderer / 320 三角形（草丛/路肩/车辙/泥斑/水洼几何层全部停用，改由 V4 地表与灌木/树木承担）。

## 3. GR-P0-04 审查问题逐项关闭情况（A–H）

| 编号 | P0-04 问题 | P0-05 处置 | 真实 Unity 证据 |
|---|---|---|---|
| A | 战场整体过暗、阴影细节丢失 | `P005_FINAL` 主光/补光/环境光/后处理 Profile + A/B 切换；PC 阴影强度 0.62、Soft、距离 60；明亮而保留体积阴影；白建筑/玻璃未过曝 | `01_LIGHTING_AB/AB_1280x720_overview_{Legacy_P0_04,P0_05}.png`、`AB_1600x900_overview_*`、`side_by_side_*.png`、`lighting_perf_params_excerpt.txt` |
| B | 高地台地和坡面明显梯形色块边界；两处青绿大斑块根因 | 根因定位：旧 `Map_hillGround` 覆盖片 + `Art_GroundSplat` 以 `Metallic=1` 接入 MS 贴图，南向坡面镜面反射天光形成蓝绿色“水膜”。修复：移除 hillGround 覆盖，改由 `BuildP005SmoothTerrain()` 生成 1.0 m 连续地形网格（`TerrainHeight + P1Terrain.HeightAt`，单材质 V4 1:1 UV、平滑法线）并覆盖全图；地表改全哑光。地形解析高度/碰撞/寻路/放置规则未改 | `02_HIGHLAND/ENV_highland_{NW,NC}_{front,elevated,rts}.png`、`GROUND_DRESSED terrain=smoothP005_1m_with_plateaus` |
| C | 民房灰盒感和重复感 | 3 种差异化民房（A 农舍灰泥+木构+蓝瓦+门廊；B 红砖工坊红褐瓦+门罩+砖烟囱；C 石砌联排深灰瓦+石基）；新增 V2 屋瓦/砖墙贴图（含法线）、檐口/基础/台阶/烟囱层次；民房不抢核心建筑 | `03_HOUSES/ENV_house_{A,B,C}_*`（各 4 视角）+ `ENV_houses_{south,north}_row.png` |
| D | 道路、泥地、广场纹理平铺重复 | 新 V4 2048×1536 地表（多尺度草地/枯草/裸土斑驳 + 噪声路肩过渡 + 暖土焦痕）；新 `Tex_RoadDirt_V2`、`Tex_PlazaSlabs_V2`（错缝石板）及法线；停用独立硬边路肩/车辙/泥斑/水洼几何贴片；道路/广场/基地台地明度校正；中心虚线降对比 | `04_ROAD_MATERIALS/ENV_road_{near,mid,rts}.png`、`ENV_road_loop_mid.png`、`ENV_material_{plaza,grass,mud_crater_soil,concrete_pad}.png`、`side_by_side_AB_1280x720_road.png` |
| E | 废墟与弹坑贴花布局重复 | 打破规则阵列：12 处弹坑与 V4 焦土坐标同步但改为柔和渐变焦土（外层抛土→内层焦土→坑芯碳化），停用深色分层“甜甜圈”环面，仅保留 3–4 块小碎石与接触处沙袋掩体；废墟保留砖石/木梁/碎块自然散布 | `05_RUINS_CRATERS_VEGETATION/ENV_crater_*`、`ENV_ruin_*`、`side_by_side_AB_1280x720_ruins.png` |
| F | 植被层次、颜色变化和接地不足 | 停用纯色三角草卡（纸片感）与 P1EnvArt 成片草卡（薄荷色块），植被层次由 V4 草地纹理 + 77 棵松/阔叶树（多色、LOD0 投影）+ 低矮灌木斑块承担；树高/冠幅随机缩放并扎根地表（`HeightAt` + 基部埋入），避免悬浮 | `05_RUINS_CRATERS_VEGETATION/ENV_vegetation_{north,west}_{near,rts}.png`、`ENV_vegetation_northbelt_rts.png`、`side_by_side_AB_1280x720_vegetation.png` |
| G | R3/R4 建筑进入战场后优势被暗光与环境品质差距削弱 | R4 三座建筑（V14/V15A/V15B）保留设计方向，按 R4 材质组全部接入正式战场（蓝/红）；环境哑光化、去噪后建筑成为第一视觉主体；近景/斜上/RTS/蓝红同框均取证 | `06_R4_IN_SCENE/V14_R4_*`、`V15A_R4_*`、`V15B_R4_*`、`BF_*`、`AB_1280x720_building_closeup_*` |
| H | 8/8 保护文件与匿名回读文件数口径（335/336） | 8 个保护文件逐项前后 SHA-256 对比，最终 8/8 MATCH；匿名回读按“GitHub API 文件树总数 / 本轮新增文件数 / 核心文件回读数 / PNG 回读数 / SHA-256 匹配数”分列，见 `REVIEW_ACCESS_INDEX.md` 与 `13_GITHUB_READBACK/readback_verification.json` | `11_GIT_PROTECTION/`、`13_GITHUB_READBACK/` |

## 4. 任务 A–G 关键实现说明

- **A 光照**：`P1LightingV13` / `P1PostFx` 保留 `SetLegacyAB(true/false)` 同机位同时间 A/B；`AB_STATE_A` 为 P0-04 旧配置（sunEuler=38/318、sunI=1.42、fill=0.30、amb=0.48/0.52/0.57、shadowDist=46、shadowStrength=0.50），`AB_STATE_B` 为 P0-05 配置。AB 覆盖 1280×720 / 1600×900 全战场、建筑近景、道路、植被、废墟共 6 对（12 张）+ 6 张 side-by-side。
- **B 地形**：`P1BattlefieldArt.BuildP005SmoothTerrain()` 以 1.0 m 格生成 240×184 m 连续网格（44,585 顶点 / 88,320 三角形，单材质 `Art_GroundSplat` + V4 1:1 UV，平滑法线），高度=`TerrainHeight(边缘抬升)+P1Terrain.HeightAt(解析台地)`；两处高地（NW `(16,68)`、NC `(66,66.5)`，top=2.6 m、slope=5 m）与周边地形连续过渡；移除 `P1BattlefieldMap.BuildHighlands()` 调用及 `Map_hillGround` 材质。单位/掩体高度仍读纯函数 `P1Terrain.HeightAt`，未改寻路、碰撞或建筑放置；P0 专项 20/20 与全量 PlayMode 71/71 回归通过（含占用/炮击/建造相关断言）。
- **C 民房**：`P1BattlefieldMap` 8 栋民房按 `i%3` 生成 A/B/C 三变体（N/S 排朝向不同、yaw/尺寸差异），配套 `Tex_HouseBrick_V2(+Normal)`、`Tex_RoofTiles_V2(+Normal)`；屋顶坡面法线方向修复使 +Z/−Z 坡面正常可见。
- **D 道路/材质**：`Tools/Blender/P0_05/gen_p005_textures.py` 生成 7 张原创程序化贴图（V4 Ground 2048×1536 `nPOTScale:0`、RoadDirt_V2、PlazaSlabs_V2、HouseBrick_V2+Normal、RoofTiles_V2+Normal）；`P1EnvArt` 停用 `BuildShoulders / BuildRuts / BuildMuds / BuildPuddles / BuildGrass`，仅保留基地入口杂物（5 Renderer / 320 三角形）；`P1BattlefieldMap` 调亮 road/plaza/pad 反照率并降低 dash 对比；`P1CoverDecor` 沙袋/掩体颜色收敛为哑光土黄。
- **E 弹坑/废墟**：`P1BattlefieldMap.BuildCraters()` 停用 3D 分层环面，仅保留 3–4 块小碎石/坑沿杂物；V4 内 12 处焦土渐变与 `P005CraterSites` 坐标一致（含 0.20/0.12 噪声扰动，柔化边缘）。废墟沿用 P0-04 的石砌墙体 + 红褐木梁 + 碎块几何与贴图。
- **F R3→R4 定向精修**：V14 ArmorFactory（15,000 级 tris，8 材质槽，屋顶/墙面/附楼/基座/入口/接地层次）、V15A ArtilleryFactory（16,368 tris，三跨厂房+烟囱+瞭望塔结构保留，屋面板细节/粗糙度变化与立面层次）、V15B ResearchCenter（18,004 tris，圆筒鼓座+半球穹顶+实验翼窗带）；R4 FBX 与 36 个 R4 材质位于 `Assets/GreyRidge/Art/Resources/P1Buildings/R4/` 与 `Materials/R4/`；R3/R2/旧版资产全部保留可回退。
- **G HUD/RTS 可读性**：HUD 布局与功能未改；通过降环境噪点、提亮道路/基地台地、加强蓝红台地边界与 R4 建筑明度对比改善远景观感；1280×720 与 1600×900 战斗、科技展开、结算界面均实拍回归通过（无重叠/越界，HUD_LAYOUT / TECH_PANEL 断言通过）。

## 5. 真实 Unity 截图清单（112 PNG，`pc_run attempt8`）

- `01_LIGHTING_AB/`：12 张 AB 原图 + 6 张三联（side-by-side）+ 光照参数/性能摘录。
- `02_HIGHLAND/`：NW/NC × front/elevated/rts = 6 张。
- `03_HOUSES/`：A/B/C × front/side/elevated/rts = 12 张 + 南/北排 2 张。
- `04_ROAD_MATERIALS/`：road_near/mid/rts、road_loop_mid、material_plaza/grass/mud_crater_soil/concrete_pad = 8 张。
- `05_RUINS_CRATERS_VEGETATION/`：ruin×5、crater×4、vegetation×5 = 14 张。
- `06_R4_IN_SCENE/`：V14/V15A/V15B R4 蓝红单帧/斜上/RTS/同框 21 张 + BF 战场实拍 29 张 + 蓝红全景 1 张 + 6 座 RTS 1 张 = 52 张。
- `07_HUD_AND_FLOW/`：1280×720 战斗/科技/结算、1600×900 战斗/科技、R4 场景战斗 = 6 张。
- 全部 PNG 同源文件与 SHA-256 见 `12_HASHES/GR_P0_05_SHA256SUMS.txt`。

## 6. 已知限制与诚实说明（不掩盖）

1. **未自签 PASS**：V14/V15A/V15B 单一建筑近景与战场融合、整体战场美术是否达到“正式可交付”由 ChatGPT 裁定；本报告仅陈述已实施内容与可核验结果。
2. **Android BLOCKED**：本轮未做 Android 构建/真机运行，Android 质量与性能边界未验证。
3. **地形阴影**：连续地形网格 `shadowCastingMode=Off`（避免大面积自阴影噪点/性能开销），高地立体感主要来自平滑法线明暗与边缘过渡；RTS 远景下高地对比仍偏克制。若审查要求更强高地轮廓，可再评估开启地形投影或添加坡缘岩石/植被带（可能影响移动端性能）。
4. **弹坑**：为消除“深色甜甜圈”已完全依赖 V4 烘焙焦土渐变 + 碎石；近景为柔和焦痕（非凹陷几何），若要求坑体凹凸需另做低矮凹陷网格并结合地形高度。
5. **植被**：为消除“纸片草卡/薄荷色块”，停用了全部三角草卡（含 P1EnvArt 沿路草），近景草地质感由 V4 贴图承担，缺少立体草叶；灌木/乔木为 Low-Poly 几何（多色、无雪帽）。
6. **PlayMode attempt1 失败记录保留**：见第 7 节；attempt2 为修复后有效结果。
7. **构建脚本与最终 exe**：有效 exe 为 `builds/PC/attempt9`（在该脚本加入 `finally` 恢复 PlayerSettings 之前构建）；之后对 `GreyRidgeP005Build.cs` 的修改仅用于防污染保护文件，不改变 exe 运行时代码；PlayMode attempt2 已重新编译验证全部脚本。
8. **验证构建 bundleVersion**：exe 内 `0.44-p0-05-pc-verify` 仅存在于构建产物；工程 `ProjectSettings.asset` 已恢复基线 `bundleVersion 0.39`（8/8 哈希一致）。

## 7. Full PlayMode attempt1 失败与修复闭环

- 现象：`P1MenuSceneFlowPlayModeTests.WpS2_05_MainMenu_Settings_StartBattle_Pause_ReturnToMainMenu_FreshRestart` 失败，断言 `version label is Chinese Expected: False But was: True`。
- 根因：`GreyRidgeP005Build.BuildPcDevelopment` 在构建时修改 `PlayerSettings.bundleVersion="0.44-p0-05-pc-verify"` 等字段；Unity 6000.7 退出时将其写回 `ProjectSettings/ProjectSettings.asset`，导致 `Application.version` 含字母，不满足主菜单中文版本标签断言；同时污染受保护文件。
- 修复：① 用 P0-05 预检基线副本恢复 `ProjectSettings.asset`（并恢复被 URP 自动升级改写的 `PC_RPAsset.asset` 与 `UniversalRenderPipelineGlobalSettings.asset`）；② `GreyRidgeP005Build.cs` 增加 `try/finally` 保存/恢复全部被修改的 PlayerSettings 字段；③ 重跑全量 PlayMode → attempt2 **71/71 PASS**。
- 失败记录：`08_TESTS/playmode_full_attempt1_FAILED/{playmode.xml,job_result.json,failure_record.txt}` 完整保留，未删测试、未跳过失败项。

## 8. 保护文件与 Git 审计

- 8 个保护文件基线/最终 SHA-256 逐项对比：`11_GIT_PROTECTION/protected_hashes_final.csv`（8/8 MATCH）。
- 过程改写与恢复：`PC_RPAsset.asset`（Unity URP 自动升级 v14→v15，从 `Docs/Evidence/VISUAL_15B_CLOSEOUT/logs/protection/PC_RPAsset.baseline.asset` 基线副本恢复）、`UniversalRenderPipelineGlobalSettings.asset`（Unity 改写，从 git HEAD 基线恢复）、`ProjectSettings.asset`（构建/Editor 写回 bundleVersion/PlayerSettings，从 git HEAD 基线恢复）。其余 5 个保护文件全程未变。
- 保留：旧版建筑、R2、R3 资产与回退路径全部保留；`P1Base` 加载顺序仍为 R4→R3→R2→旧版；未删除 Assets/ProjectSettings；未清空 Library/DataStore。
- 本地工作基线：`3da5b8a704e27eda7c93a3e3b79380f7a7954b6e`（GR-P0-04 最终提交）；P0-05 独立本地提交仅包含本轮授权路径（见 `11_GIT_PROTECTION/commit_info.md`，未 Push/Merge/Rebase）。
- 用户既有未提交修改（README、历史工作区 25+ 路径等）保留未提交、未混入本轮提交。

## 9. 公开审查入口与匿名回读

- 仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`，本轮目录：`GR_P0_05/`
- 访问索引：`REVIEW_ACCESS_INDEX.md`（含推荐阅读顺序与全部截图直链）
- 匿名回读核验：`13_GITHUB_READBACK/readback_verification.json`，分列 GitHub API 文件树总数、本轮新增文件数、核心文件回读数、PNG 回读数、SHA-256 匹配数，明确消除 335/336 口径混用。

## 10. 停止状态

- 本轮结束时无 Unity / 构建族残留进程（见 `11_GIT_PROTECTION/processes_after.csv`）。
- 未 Push/Merge/Rebase 正式工程；未启动 P1；未自签建筑美术 PASS、整体战场美术 PASS 或 GR-P0 最终 PASS。
- 等待 ChatGPT 独立技术与美术裁定。