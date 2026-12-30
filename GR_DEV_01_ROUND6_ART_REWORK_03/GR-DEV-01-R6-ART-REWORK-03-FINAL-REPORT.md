# GR-DEV-01-R6-ART-REWORK-03 — 最终报告
## 《灰脊战线》写实军事 RTS 黄金样板质量突破与核心建筑结构重建

| 项目 | 内容 |
|---|---|
| 任务编号 | GR-DEV-01-R6-ART-REWORK-03（执行令：待机后重新启动核查版） |
| 执行主体 | Doubao Work MainAgent（唯一执行主体；未创建、未调用、未委派任何子智能体） |
| 执行日期 | 2026-12-31（UTC+8）；跨夜部分由前一执行会话完成，见第 1 节 |
| 独立开发工作区 | `E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`，提交 `b02160a7ab5f80fce59ce95b3739aa32b775ce68`（短 `b02160a`），工作区 dirty=0，未 push |
| 正式工程（只读） | `E:\Game_AI_Agent\GreyRidgeGame`，分支 `wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`（与保护基线一致） |
| 引擎 | Unity 6000.7.0f1（batchmode），URP（PC_RPAsset） |
| 公开审查入口 | https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round6/GR_DEV_01_ROUND6_ART_REWORK_03 |
| 最终状态 | **PARTIAL** — 三栋核心建筑与地表/植被做了实质性结构重建，并通过全部自动化测试、Windows 构建与真实启动验证、可实测的性能指标；但“靠隐藏大量旧 Renderer 换取质量”的方案没有根本解决，性能（约 4.5M 三角形 / 2.07 GB 运行时贴图）未优化，R3 黄金样板尚未接入正式地图/正式 Prefab，Android 未验证，且美术是否合格只能由 ChatGPT 独立审查判定。**本报告不签发任何美术 PASS / 技术 PASS / P0 最终 PASS。** |

---

## 1. 昨晚（2026-12-30 18:00 → 12-31 06:09）任务执行核查

核查依据：真实文件时间戳、Git 状态、进程表、前一执行会话轨迹 `…\sessions\38462011305537538\agents\m_0cwrUiIPDdp\system\trajectory.jsonl`、烘焙日志 `out\rework03_ground_bake.log`。不是根据任务标题或消息推断。

**A. 昨晚实际执行并完成的内容（前一执行会话 `m_0cwrUiIPDdp`，DEV01 准备目录 `E:\Game_AI_Agent\GreyRidge\GR_DEV_01`）**
- Blender 程序化建模源码 4 个：`src\r3_blender_lib.py`、`round6_art_rework03_factory.py`（18:38）、`round6_art_rework03_house.py`（18:40）、`round6_art_rework03_ruin.py`（18:41）。
- 模型产物：`out\rework03_models\factory_r3.{fbx,json}`、`house_r3.{fbx,json}`、`ruin_r3.{fbx,json}`（json 时间 18:39–18:41）。
- 地表烘焙源码 `src\round6_art_rework03_bake_ground.py`（18:42）与产物 `out\rework03_assets\unity_export\ground\`：`GroundR3_Albedo.jpg`(4096×3686)、`GroundR3_NormalGL.jpg`(2048×1843)、`GroundR3_ARM.jpg`(2048×1843)、`GroundR3_Control.png`(2048×1843)、`ground_bake_meta.json` 及 4 张预览裁剪图；烘焙日志 `out\rework03_ground_bake.log` 末行 06:09:18 正常结束（`albedo=(4096, 3686) normal=(2048, 1843) arm=(2048, 1843)`）。
- 3 个 FBX 已复制进 DEV01：`Assets\GreyRidge\Art\Rework03\Models\`（当时无 `.meta`，未 import）。

**B. 昨晚执行但没有完成的内容**
- 无“半截文件”证据：FBX、四张贴图与元数据均完整可读；但前一会话在 06:06:15 写下轨迹最后一条消息后执行环境离线（用户电脑待机），任务在此中断。DEV01 当时 HEAD 仍为 `a5bd29c`（ART-REWORK-02），`git status` 仅有 `?? Assets/GreyRidge/Art/Rework03/`。

**C. 昨晚没有执行的内容**
- 未做 Unity 导入（无 `.meta`、无 import 日志）；未做材质槽映射与运行时装配脚本；未做 R3 位置摆放/地表网格/远场裙边；未做任何 Unity 捕获截图；未做 Verify、EditMode、PlayMode、Shader/引用/Prefab 检查；未做 Windows 构建与真实玩家验证；未做性能测量；未做正式工程保护核验；未做 Git 提交；未做公开发布与回读；未写报告。这些全部在本轮完成（见第 2 节）。

**D. 当前仍在运行的任务 / 进程**
- 无。核查时 `Unity`、`blender` 进程数 = 0；`GreyRidgeFrontline_R6_Win64` 玩家进程数 = 0；本轮所有 Unity 作业均以 batchmode 同步方式运行并已退出；无遗留后台构建/导入/渲染。

**E. 当前发现的风险和异常**
1. 昨晚中断属“环境离线”而非任务报错，无文件损坏迹象（3 个 FBX 均被 Unity 成功导入并生成 `.meta`，见 VERIFY）。
2. 本轮首次捕获（`out\rework03_capture`）发现：真实地图的 cover 系统会在 R3 装配**之后**懒创建/重新启用旧掩体装饰（约 10–20 个蓝灰色低模斑块出现在北部）。属“旧地图装饰迟到创建”的新风险——本轮以 `R3SweepLegacy` 在每张截图前清扫（捕获日志 `LATE_LEGACY_HIDDEN total=267`）处理，但它是**掩蔽**而非根治（与“隐藏旧 Renderer 不作为最终方案”的批评同源，见第 17 节）。
3. 静态估算实为：场景活动 MeshRenderer 175 个、约 450 万三角形、164 张运行时贴图约 2.07 GB（Editor 统计），其中扫描树一项占 3,751,498 三角形（约 83%），性能风险没有在本轮得到优化。
4. 本轮所有 Unity 作业为串行执行，无并发/资源竞争异常。

**处置结论：情况 2（昨晚启动、只完成部分工作）** → 保留昨晚全部有效成果（建模与烘焙源码、FBX、GroundR3 贴图与烘焙元数据），从真实断点继续，补齐剩余工作，未重做已完成内容，未覆盖任何已有产物。

---

## 2. 本次恢复 / 重新执行的具体过程

| 步骤 | 内容 | 产物 / 结果 |
|---|---|---|
| 1 | 盘点进程、Git、DEV01 工作区、`GR_DEV_01\out` 与 `src` | 见第 1 节；DEV01 HEAD `a5bd29c`，仅 `?? Rework03/` |
| 2 | 复制 `GroundR3_*` 4 图 + `ground_bake_meta.json` 到 DEV01 `Assets\GreyRidge\Art\Rework03\Ground\` | 4 图 + json |
| 3 | 编写 `Assets\Editor\VisualProduction\GRDev01R6Rework03Import.cs` 并首次运行导入（`out\rework03_import\import1.log`） | **首次失败**：`P1GoldSampleR2R3.cs` 缺 `using System;`（`StringComparison` 编译错误）→ 修复后重跑 `import2.log`：`[R3_IMPORT] done models=3 textures=4` |
| 4 | 编写运行时 R3 模块 `Assets\_Project\Scripts\Runtime\P1\P1GoldSampleR2R3.cs`（partial class `P1GoldSampleR2`，470 行）：`R3HeightAt/R3Relief`、`R3MatFor`（42 个材质槽 case → R2 CC0 `PH_*` 贴图）、`R3PlaceBespoke`、`HideLegacyVisualsR3`、`R3SweepLegacy`、`R3WidenConifers`、`BuildGroundR3`、`R3ApronHeight`、`BuildR3`。**R2 原文件一字未改** | 新文件 |
| 5 | 编写 `GRDev01R6Rework03Capture.cs`（`-grr6rw3cap -grr6rw3Out <dir>`）并首次捕获 `out\rework03_capture`（28 张） | **发现画面问题**：① 北部旧掩体装饰斑块（见 1.E.2）；② C12 机位未对准路面 |
| 6 | 修复：加 `R3SweepLegacy` 并在 `Shot()` 前清扫；C12 改为沿主土路西望的新机位；加 `R3WidenConifers` 把 `R2_Trees_Forest` 下 14 株冷杉冠幅 x/z×1.34、y×0.98（位置不变）。capture2 复查通过后做**最终捕获 `out\rework03_capture3`**（`capture3.log`：`EXIT ok=True shots=28`，`LATE_LEGACY_HIDDEN total=267`） | 最终 28 张 PNG + 预览 + 清单 |
| 7 | 生成 28 张 1280×720 JPEG 预览（q82）→ `out\rework03_capture3\_preview\` | 28 JPG |
| 8 | 编写并运行 `GRDev01R6Rework03Verify.cs`（`verify1.log`） | `[R6RW3Verify] DONE passed=True … failures=` → `out\round6_art_rework03_verify\rework03_verify.json` |
| 9 | EditMode 测试 | `editmode_results.xml`：**Passed 399 / 399**，skipped 0，6.78 s（一次通过） |
| 10 | PlayMode 测试 | `playmode_results.xml`：**Passed 74 / 74**，failed 0，skipped 0，318.43 s（**一次通过**；R2 曾首跑 73/74 后重试通过） |
| 11 | Windows 构建（`GRDev01Round6Build.Run -grr6build pc`） | `pc_build_record.json`：Succeeded，69.6 s，errors 0，warnings 34 |
| 12 | 真实玩家启动验证（WMI `Win32_Process Create` 启动 exe，1920×1080 全屏独占，`-grr4VerifyOut`） | `r4_pc_verify.json`：`allOk=true`，13/13 checks，6 次 UI 点击全部 handled，生产链真实跑通，5 组性能采样，6 张玩家截图 |
| 13 | DEV01 Git 显式暂存 27 文件并提交 | `b02160a7ab5f80fce59ce95b3739aa32b775ce68`（父提交 `a5bd29c`），`git status --porcelain -uall` 0 行 |
| 14 | 正式工程保护核验（`round6_art_rework03_protection_verify.py`） | `PROTECTION/protection_verification.json`：`formal_matches_baseline=true` |
| 15 | 组装公开包（`round6_art_rework03_package.py` 修复两处脚本缺陷后重跑：NUnit `test-run` 为根元素、`GIT/` 目录未建）→ 补充文档（本脚本 `round6_art_rework03_extras.py`） | 见第 15 节 |

**如实保留的失败/返工记录**：① import 首次编译失败（缺 `using System;`）；② 首次捕获的旧掩体斑块与 C12 机位问题；③ `git add` 曾在 PowerShell 管道里被 `Select-Object -First 10` 截断导致 `staged=0`，改为不截断后重新 `git add` 成功（同一命令、同一文件集，无副作用）；④ 打包脚本两处 Python 缺陷（修正后重跑）。以上均未删除任何日志，首次捕获目录 `out\rework03_capture`、`out\rework03_capture2` 原样保留为历史。

---

## 3. 实际修改的资产和文件

DEV01 提交 `b02160a`：`a5bd29c..b02160a` 共 **27 文件、+2622 / −0 行**（全部为新增；R2 及更早文件未删改）。完整清单：`CHANGES/CHANGED_FILES_IN_DEV01.csv`，diff 统计：`CHANGES/DEV01_DIFF_FROM_R2.txt`。

| 类别 | 文件（DEV01 路径） | 说明 |
|---|---|---|
| 模型（3） | `Assets/GreyRidge/Art/Rework03/Models/factory_r3.fbx`（417,484 B）<br>`house_r3.fbx`（268,300 B）<br>`ruin_r3.fbx`（740,092 B） | 昨晚产出、本轮导入；各带 `.meta` |
| 地表贴图（4+1） | `Assets/GreyRidge/Art/Rework03/Ground/GroundR3_Albedo.jpg`（4096×3686，4,328,450 B）<br>`GroundR3_NormalGL.jpg`（2048×1843，1,399,396 B）<br>`GroundR3_ARM.jpg`（2048×1843，923,080 B）<br>`GroundR3_Control.png`（2048×1843，1,668,765 B）<br>`ground_bake_meta.json` | 昨晚烘焙、本轮导入；各带 `.meta` |
| 运行时脚本（1） | `Assets/_Project/Scripts/Runtime/P1/P1GoldSampleR2R3.cs`（470 行） | R3 材质槽映射、装配、地表网格、旧视觉隐藏/清扫、冷杉冠幅修正 |
| 编辑器工具（3） | `Assets/Editor/VisualProduction/GRDev01R6Rework03Import.cs`（118 行）<br>`GRDev01R6Rework03Capture.cs`（640 行）<br>`GRDev01R6Rework03Verify.cs`（305 行） | 导入 / 捕获 / 校验；各带 `.meta` |
| 目录元文件 | `Rework03.meta`、`Rework03/Ground.meta`、`Rework03/Models.meta` 等 | 共 27 文件包含全部 `.meta` |

**材质 / Shader / Prefab / 场景变更**
- **Shader**：未新增、未修改任何 shader 文件。R3 地表复用 `Assets/GreyRidge/Art/Shaders/GRGroundR2.shader`（`GreyRidge/GroundR2`，校验：found、supported、2 pass、0 error、24 个必需属性全部存在、缺失 0）；R3 建筑使用 URP/Lit。
- **材质**：未创建、未修改任何项目材质资产。42 个 R3 材质槽（工厂 16、民房 14、废墟 12）全部在运行时由 `R3MatFor` 生成（`MatFull`→URP/Lit + `PH_*` 贴图 + 染色/光滑度/平铺/双面；或 `MatPlain`→纯色玻璃/内饰）。三模型实际引用 **41 槽**（工厂 16 / 民房 14 / 废墟 11），全部有映射、未知槽 0；多出的 1 个 case `M3_R3_Interior` 未被导入网格引用。
- **Prefab**：未修改、未新增任何 prefab（`ArmorFactory_R5/R5_1/R5_2/R5_3`、`P1Infantry_*` 等 7 个 prefab 校验 0 Missing Script / 0 空材质引用 / 0 缺失 Mesh）。捕获时 V14 工厂以 `PLACE_FACTORY_EXACT at=37.8,31 yaw=0` 在真实场景中放置并构建，旧壳 14 个 renderer 仅运行时隐藏，Prefab 接口、碰撞、占地、生产逻辑未动（真实玩家已验证生产坦克下线）。
- **场景**：未修改 `01_GreyboxBattle.unity`、`00_MainMenu.unity`；R3 黄金样板只在捕获/验证进程内运行时构建（不落盘场景）。

**贴图来源与许可证**：详见 `PROVENANCE/PROVENANCE.md` 与 `PROVENANCE/TEXTURES_SOURCE_LICENSE_R3_SUBSET.csv`。要点：R3 槽位引用的 40 张 `PH_*` 贴图全部是 REWORK-02 已入库的 Poly Haven 2K CC0 资源（许可证均为 CC0 1.0 Universal），本轮**零新增第三方下载**；`GroundR3_*` 由 `round6_art_rework03_bake_ground.py` 用同一批 CC0 图层本地离线烘焙（衍生作品，无 AI 生成图）；3 个 FBX 为项目自有 Blender 脚本原始几何，无第三方模型/套件/扫描几何；无任何 Defilade 或受版权保护游戏的资源、名称、Logo、美术。

---

## 4. 废墟结构重建结果（ruin_r3）

| 指标 | 数值（来自 `VERIFY/rework03_verify.json`、`CAPTURE/rework03_asset_metrics.json`） |
|---|---|
| 子网格 / Renderer | 11 / 11（每槽 1 个） |
| 三角形 / 顶点 | 15,734 / 30,372 |
| 材质槽 | 11：`M3_R3_{Brick, BrickChar, CharWood, Concrete, Metal, Plaster, PlasterDamp, RoofTile, Rubble, RubblePlaster, Wood}` |
| 占地（场景包围盒） | 15.14 m × 12.42 m（x 21.25–36.39, z 6.14–18.56），高至 y=5.32 m |

**做法（源码 `round6_art_rework03_ruin.py`）**：以“真实建筑受破坏后的残骸”为建模前提而非“拆屋顶的完整模型”——
- 不规则断墙：各墙段保留真实墙厚（双面墙体内外皮 + 断口），墙顶为逐段高低不同的碎裂轮廓，而非水平齐口；
- 自然断裂边缘：断口处为不规则崩落面；
- 木梁受力和断裂：楼板/屋架木梁一端仍搁在残墙上、另一端落地或折断，形成合理受力与断裂关系；
- 屋顶坍塌逻辑：屋面沿残墙一侧塌落、瓦片与檩条成堆；
- 碎片尺寸谱：不同尺寸的瓦片、砖块、石块、灰泥碎片（对应 `RoofTile/Brick/Rubble/RubblePlaster/Plaster` 槽）；
- 重力堆积：瓦砾堆沿墙脚与塌落方向堆积，不是均匀撒点；
- 与地面接触：基础/散落碎片下缘嵌入地面（包围盒 y 最低 −0.21 m，模型以地面高度为基准下沉 0.14 m 级）。

**自检观察（不代替独立审查）**：`C5_ruin_front_close`、`C6_ruin_oblique`、`C1_ground_close`、`D1/D2` 中可见成段的残墙与成堆瓦砾、倒伏木梁，烟灰/砖粉/弹坑烘焙区（r=1.75 m、深 0.34 m + 抛射环 + 几何置换）位于废墟东北侧；未出现悬浮的整片屋面板。**审图建议关注**：部分断墙断面为直线切面（低模碎裂的固有特征）、超近距（<1.5 m）下瓦片曲率简化。

---

## 5. V14 装甲工厂主体结构重建结果（factory_r3）

| 指标 | 数值 |
|---|---|
| 子网格 / Renderer | 16 / 16 |
| 三角形 / 顶点 | 16,368 / 29,236 |
| 材质槽 | 16：`M3_F_{Brick, Concrete, Door, Galv, Glass, GlassDark, Louver, Pipe, Roof, Rust, Steel, SteelDark, TankShell, WallSteel, Wood, Yellow}` |
| 包围盒 | x 32.49–44.46, y −0.11–11.52, z 26.45–34.35 → 主体约 11.97 m × 7.90 m 占地、屋脊高约 11.5 m（模型局部 y −0.17–11.46） |

**做法（源码 `round6_art_rework03_factory.py`）**——解决“主体像方盒、工业结构不真实”，不是继续堆油桶/木箱/储罐：
- 主体体量与轮廓：大跨双坡工业厂房（山墙 + 屋脊），不再是平顶方盒；
- 屋顶及屋顶结构：波纹钢屋面板（`M3_F_Roof/WallSteel`，`PH_worn_corrugated_iron_*`）+ 露明钢屋架/檩条/檐口；
- 墙体与钢结构：砖砌勒脚/墙裙（`PH_worn_brick_wall_*`）+ 钢柱、钢梁、加劲肋、墙角包边（`PH_metal_plate_02_*`）；
- 大型工业门：主立面大型分节/推拉工业门（`M3_F_Door` + 警示色 `M3_F_Yellow` 门框/防撞柱），配门头钢梁与雨棚；
- 装卸区域：侧前方混凝土装卸台（`PH_concrete_floor_worn_001_*`）+ 台阶 + 雨棚 + 堆场（与 GroundR3 堆场烘焙衔接）；
- 窗户、采光与通风：钢窗带（`M3_F_Glass/GlassDark`）、屋脊通风气楼/百叶（`M3_F_Louver`）；
- 工业设备与建筑的空间关系：贴建于厂房后侧的筒仓（`M3_F_TankShell`）、烟囱、料斗/斜槽、管廊（`M3_F_Pipe`）、爬梯（`M3_F_Galv`）——作为厂房本体构件而非散放道具；
- 基础与地面融合：混凝土条形基础下沉入地（包围盒 y 最低 −0.11 / 模型 −0.17），堆场油渍、车道车辙由 GroundR3 烘焙承接。

**功能保留**：未改任何 Prefab/脚本接口/碰撞/占地；真实 Windows 玩家中 `armor_factory_built`、`armor_r53_variant`、`ui_select_armor_factory`、`ui_production_panel_open`、`ui_queue_tank`、`production_tank_rolled_out` 全部 true（生产窗口 52.15 s → 坦克下线 68.55 s）。**自检观察**：`G1_factory_front`、`G2_factory_side`、`G5_factory_oblique_high`、`G6_factory_door_close`、`C14_factory_base_contact`、`D3` 显示厂房轮廓、山墙、门与装卸台关系清楚；`G3/G5` 在 RTS 视距下厂房与堆场、周边地面衔接自然。**审图建议关注**：烟囱/筒仓贴建体的细部与屋面泛水、远视距屋面反光强度。

---

## 6. 民房结构重建结果（house_r3）

| 指标 | 数值 |
|---|---|
| 子网格 / Renderer | 14 / 14 |
| 三角形 / 顶点 | 9,216 / 16,600 |
| 材质槽 | 14：`M3_H_{Brick, Concrete, Glass, GlassDark, Interior, Metal, Plaster, PlasterDamp, Ridge, Roof, Shutter, Stone, Wood, WoodDark}` |
| 包围盒 | x 9.52–21.10, y −0.39–7.51, z 5.29–15.93 → 约 11.58 m × 10.64 m 占地、高 7.5 m（说明：实际建筑占地为屋身 + 出檐 + 石砌勒脚范围） |

**做法（源码 `round6_art_rework03_house.py`）**：不是换贴图，而是重建几何——
- 真实建筑比例：单层带阁楼的坡屋顶民房体量，墙身、勒脚、檐口、屋脊比例按真实尺度；
- 墙体厚度：外墙为有厚度的双面墙，窗洞、门洞为**凹入式**（窗框退入墙面、带窗台/过梁、深色内饰面 `M3_H_Interior`）；
- 屋顶、屋檐与瓦片：双坡瓦屋面（`PH_grey_roof_tiles_02_*`）+ 屋脊瓦 + 檐口出挑；瓦片分行错缝、朝向与色调有自然变化，避免机械重复；
- 烟囱与基础：砖砌烟囱；石砌勒脚/基础（`PH_old_stone_wall_*`）；墙裙损毁与潮湿带（`M3_H_PlasterDamp` ← `PH_worn_cracked_plaster_*`，`M3_H_Plaster` ← `PH_damaged_plaster_*`）；
- 木质件：百叶窗、木门、木檐板（`PH_weathered_brown_planks_*` 多染色）；金属件：落水管/檐沟（`PH_rusty_metal_02_*`）；
- 与地面融合：石砌基础下沉入地（包围盒 y 最低 −0.39 / 模型 −0.46），`C13_house_base_contact` 近距检查勒脚—草地—小径接触。

**自检观察**：`C3_house_front_close`、`C4_house_corner_close`、`C13_house_base_contact`、`D1/D2` 可见瓦屋顶、脊瓦、烟囱、砖灰墙、凹窗、石基；不再呈现程序化积木拼装感。**审图建议关注**：近距瓦片端头厚度的统一性、檐下阴影区亮度。

---

## 7. 地形、地表和植被改进结果

**地形（运行时几何）**
- `R3HeightAt / R3Relief`：样板核心区近地高度 + 外圈起伏（`notes` 记录），远场 `R3_GroundR3_FarApron` 150×170 m（x −100–160, z −140–150）承接远景层次；
- 主要网格 `R3_GroundR3_MacroDetail`：120 m × 108 m（`WorldRectR3 = x −32..88, z −40..68`），0.5 m 网格 240×216 格 → **103,680 三角形 / 52,297 顶点**，单 renderer、单 draw、不投阴影；
- 几何置换：废墟旁弹坑（r=1.75 m，深 0.34 m）与抛射环直接进顶点高度。

**地表烘焙 `GroundR3_*`（`round6_art_rework03_bake_ground.py`，元数据 `ground_bake_meta.json`）**
- Albedo 4096×3686（34.13 px/m）、NormalGL / ARM / Control 2048×1843；UV 按世界矩形一一对应，Shader 为 `GreyRidge/GroundR2`（沿用 R2 有效技术，未改 Shader）；
- 层：草地（`grass_ground / grass_path_2 / aerial_grass_rock / sparse_grass` 四路 softmax 拼接 + 散落土斑）、林下（`forest_floor / brown_mud_leaves_01 / grass_path_3`）、磨损土（`dry_ground_01 / dry_mud_field_001 / brown_mud_leaves_01 / farm_soil / stony_dirt_path`）、道路（`dry_mud_field_001 / gravel_road / stony_dirt_path` + 泥泞车辙 / 湿水洼 / 路中草带）、厂区堆场（`gravel_road / dry_ground / stony_dirt` + 混凝土 apron + 油渍 + 车道车辙）、废墟爆炸区（烟灰、砖粉、弹坑、抛射环）；
- 线形：主土路折线 10 点、宽 4.3 m（z≈21.2–23.8 贯穿 x −18→74）；厂区车道 4 点（z 21.4→34）；民房小径 4 点；废墟小径 4 点。草地—裸土—砾石—道路之间以 softmax + 噪声边界过渡，不再是硬边。
- 关键事实：地表为**一体烘焙的世界对齐纹理 + 0.5 m 网格**，草地/裸土/道路过渡由烘焙控制，而非世界空间程序混合的实时层。

**植被（保留 R2 有效扫描资产 + 本轮修正）**
- `R2_Rocks_Outcrop`：17 renderer / 17 draw / 267,285 tris / 176,796 verts，包围盒 (37.14,−0.37,5.06)–(46.37,2.98,12.71)，下缘入地（见 `C7_rocks_close`）；
- `R2_Trees_Forest`：40 renderer / 127 draw / 3,751,498 tris / 8,226,707 verts，范围 x −14.10–66.63, z −12.69–52.59, 高至 13.25 m；**本轮 `R3WidenConifers` 将 14 株 `R2_tree_fir*` 冷杉冠幅 localScale x/z ×1.34、y ×0.98**（位置不变，`notes: R3_CONIFER_CROWNS widened=14`）；
- `R2_Shrubs_Undergrowth`：75 renderer / 105 draw / 289,080 tris / 275,265 verts，高至 1.56 m；
- 未增加散布实例数（金样实例 135 个与 R2 的 132 个差异来自本轮三栋 bespoke 与地表/裙边的加入，不是随机加树）；林带、灌丛、岩石、枯木仍按群落聚类布置（`C8`–`C11`、`D2`）。
- **未达标/遗留**：冷杉加宽后仍偏瘦长（`C9_conifer_close` 可见），针叶树整体形态是 R2 扫描资产固有问题；近景草地（`C1_ground_close`）仍偏均匀；植被无 LOD/GPU Instancing。

---

## 8. 真实地图整体融合效果

- 捕获进程：真实场景 `Assets/_Project/Scenes/01_GreyboxBattle.unity`（PC_RPAsset，HDR，MSAA 4x，阴影 All/72 m，Sun (43,324,0)@1.36，阴影强度 0.74，环境光 RGBA(0.55,0.565,0.56,1)，后处理 installed），`PLACE_FACTORY_EXACT at=37.8,31 yaw=0`，经真实游戏流程运行（`R1_real_gameplay_battlefield`：真实 HUD、真实战场、真实 V14 工厂放置，未加载 R3 台）；随后在同一进程内 `BuildR3`：隐藏旧地图美术 517 + 旧工厂壳 14 = **531 renderer**，构建地表网格 + 三栋 bespoke + 岩石/树/灌丛，再拍 27 张黄金样板镜头（`E1` 全览、`F1` RTS 实际视距 ortho 18.5、`A/B` RTS 正交、`D1–D3` 中景、`C*` 近景、`G*` 工厂）。
- 同一环境、同一光照下同时覆盖：地形（烘焙地表 + 弹坑）、地表、道路/车辙、植被、岩石、民房、废墟、V14 工厂；近景、中景、RTS 视距三层截图都有。
- 工厂与地表融合：堆场油渍、混凝土 apron、车道车辙由 GroundR3 烘焙接入厂房装卸台与台阶（`C14`、`G4`）。
- **局限（必须如实说明）**：① 这是“真实战场环境 + 运行时 R3 视觉台”，不是把 R3 资产接入正式地图/正式 Prefab/正式生产链；② 质量是**通过隐藏 531 个旧 renderer（另加捕获前清扫 267 个懒创建旧掩体装饰）**换来的，这正是上一轮被批评、本轮执行令要求不得作为最终方案的做法——本轮没有根本解决，只是把三栋核心建筑的几何、地表烘焙与冷杉冠幅做到了可审的程度；③ R1 对照图显示的是未加载 R3 时的真实战场现状；R2 的 22 个镜头名在 R3 中全部保留（其中 C12 重新对准路面），R3 新增 R1、C13、C14、G5、G6 五个镜头名（共 28 张），“前后对照”请以 R2 包内同名镜头为基准（相机参数以两包各自的 CAMERA_SPECS/源码为准）。

---

## 9. Unity 实际渲染证据（真实 Unity 渲染，非 AI 图、非概念图、非外部合成）

- 28 张原始 **1920×1080 PNG**（`SCREENSHOTS/`，合计 98,736,079 B）+ 28 张 **1280×720 JPEG q82** 预览（`PREVIEWS/`，4,803,169 B）；全部由 Unity 6000.7.0f1 batchmode 捕获（`GRDev01R6Rework03Capture`），日志 `CAPTURE/capture3.log`，清单 `CAPTURE/rework03_capture_manifest.json`（每张含 width/height/bytes/meanRGB/sha256），全部均为最终 `capture3` 版；首次捕获（capture1）与 capture2 被取代，仅留本地历史，未发布。
- 场景/相机/分辨率/时间/版本/SHA-256：场景 `01_GreyboxBattle.unity`；相机参数逐镜头见 `CHANGES/CAMERA_SPECS.md`（从提交 `b02160a` 的 `GRDev01R6Rework03Capture.cs` 原文摘录 `SetPose/SetPosePersp` 调用：正交/透视、pitch/yaw/ortho 或 fov/dist/target）；分辨率 1920×1080；版本 Unity 6000.7.0f1、资产版本 = DEV01 `b02160a`（FBX/GroundR3 的 SHA-256 见 `ASSETS/asset_inventory.json` 与 `MANIFEST.json`）；清单未单独记录每张拍摄墙钟时间（由 `CAPTURE/capture3.log` 的顺序与文件 mtime 佐证）。

| 组 | 镜头（28） | 对应执行令要求 |
|---|---|---|
| R | `R1_real_gameplay_battlefield` | 11 正常游戏流程中的实际战场（加载 R3 前的对照） |
| A / B | `A_rts_top_gold`（正交 82°）、`B_rts_oblique_gold`（正交 47°） | 8 RTS 斜俯视、9 RTS 标准俯视 |
| C | `C1` 地表近景、`C2` 地表中景过渡、`C3/C4` 民房正面/斜侧、`C5/C6` 废墟正面/斜俯、`C7` 岩石、`C8/C9` 阔叶/针叶、`C10/C11` 枯木/灌木、`C12` 道路车辙、`C13` 民房墙基接触、`C14` 工厂装卸台接触 | 1 废墟正面与侧面、2 民房正面与斜侧面、4 地表与道路近景、5 植被与岩石融合、6 建筑与地表接触 |
| D | `D1` 环境中景、`D2` 环境斜俯、`D3` 工厂环境中景 | 7 环境中景 |
| E / F | `E1_gold_full_rts`（正交 55°）、`F1_real_rts_distance`（正交 55°，ortho 18.5，无 HUD） | 10 完整黄金样板、RTS 实际视距 |
| G | `G1` 工厂正面、`G2` 侧面、`G3` RTS 视距、`G4` 堆场近景、`G5` 高位斜俯、`G6` 大门近景 | 3 V14 工厂正面、侧面、斜俯视 |

- 另附真实 Windows 玩家运行截图 6 张（`PERFORMANCE/PLAYER_RUN/pc_r4_01_mainmenu.png` … `pc_r4_06_combat.png`，1920×1080，来自 Release 非开发构建），证明正常游戏流程（主菜单→战场→多建筑→生产面板→坦克下线→交战）可实际运行。

---

## 10. EditMode 与 PlayMode 结果

| 套件 | 结果 | 总数 | 通过 | 失败 | 跳过 | 用时 | 证据 |
|---|---|---|---|---|---|---|---|
| EditMode | Passed | 399 | 399 | 0 | 0 | 6.78 s | `TESTS/editmode_results.xml`、`TESTS/editmode.log` |
| PlayMode | Passed | 74 | 74 | 0 | 0 | 318.43 s | `TESTS/playmode_results.xml`（4.1 MB）、`TESTS/playmode.log`（4.98 MB） |

- 两套测试本轮均为**首次运行即全通过**，无重试；汇总：`TESTS/TEST_SUMMARY.json`。R3 未修改任何既有测试断言、未删除任何测试产物。
- 回归范围说明：EditMode/PlayMode 为项目既有全量套件（覆盖战斗、生产、AI、UI、地图、资源等；本轮未新增 R3 专用测试断言，R3 的正确性由 `GRDev01R6Rework03Verify` 与 `GRDev01R6Rework03Capture` 的 `[R3_GOLD] built instances=135 failed=0 … unknownSlots=0`、`EXIT ok=True shots=28` 及 `LATE_LEGACY_HIDDEN total=267` 日志直接证明）。

---

## 11. Shader、Prefab 与引用检查（`VERIFY/rework03_verify.json`、`VERIFY/verify1.log`）

`[R6RW3Verify] DONE passed=True failures=` — 只读检查，全部通过：

| 检查项 | 结果 |
|---|---|
| `GRGroundR2.shader` | found；`GreyRidge/GroundR2`；isSupported；2 pass；0 error；0 warning；24 个必需属性全部存在；缺失 0 |
| URP/Lit | found；0 error |
| R3 模型 | factory_r3：16,368 tris / 16 槽 / 未映射 0；house_r3：9,216 tris / 14 槽 / 未映射 0；ruin_r3：15,734 tris / 11 槽 / 未映射 0；合计 41,318 tris、41 槽、0 未映射 |
| R2 引用模型 | 37 个 FBX 全部有 Mesh（37/37），null 材质引用 0，renderer 37，合计 1,020,827 tris |
| 贴图可加载 | 221 / 221 非空；bad 0；R3 四图：Albedo 4096×3686、其余 2048×1843，编辑器内格式 RGBA32、maxTextureSize 与尺寸一致、Compression `CompressedHQ` |
| 运行时脚本符号 | `P1GoldSampleR2`、`P1GoldSampleR2R3` partial、`BuildR3Entry`、`R3HeightAt`、`R3SweepLegacy` 均存在 |
| Prefab（7 个） | Missing Script 0；空材质引用 0；缺失 Mesh 0（`ArmorFactory_R5`(3 r)/`R5_1`(3 r)/`R5_2`(3 r)/`R5_3`(4 r)/`P1Infantry_Sample`(2 r)/`P1Infantry_Blue`(1 r)/`P1Infantry_Red`(1 r)） |
| 场景 `01_GreyboxBattle.unity` | Missing Script 0；空材质引用 0；缺失 Mesh 0；Build Settings 启用（buildSceneEnabled=true） |

**Missing Script / Missing Reference（场景）**：捕获态下 R3 场景 `[R3_GOLD] built instances=135 failed=0 legacyHidden=531 … unknownSlots=0 groundTris=103680`，无缺失脚本/材质/网格报错日志。

---

## 12. Windows 构建和启动

**构建（`BUILD/pc_build_record.json`、`BUILD/pc_build.log`）**

| 项 | 值 |
|---|---|
| 目标 / 引擎 | StandaloneWindows64 / Unity 6000.7.0f1 |
| buildOptions | None (Release, non-Development) |
| 脚本后端 / 图形 API | Mono2x / D3D11 |
| scriptingDefines | `GR_CLOSEOUT_VERIFY;GR_DEV01_ROUND3_VERIFY` |
| 场景 | `00_MainMenu` + `01_GreyboxBattle` |
| 产物 | `Builds/Round6/PC/GreyRidgeFrontline_R6_Win64.exe`，575,488 B，SHA-256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54` |
| 构建目录 | 197 文件，797,135,903 B |
| 结果 | **Succeeded**；errors 0；warnings 34；69.6 s；builtAtUtc 2026-12-30T23:20:41Z |

**真实启动与流程验证（`PERFORMANCE/r4_pc_verify.json`、`PERFORMANCE/PLAYER_RUN/`）**
- 启动方式：WMI `Win32_Process.Create` 启动上述 Release exe：`-grr4VerifyOut … -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -window-mode exclusive -logFile player.log`；进程正常退出，残留进程 0。
- 环境回读：`developmentBuild=false`、`WindowsPlayer`、`NVIDIA Quadro K4100M`、`Direct3D11`、1920×1080、quality `PC`、lodBias 2、`verifyInputIsolation=true`。
- **13 / 13 项检查全 true**：`scene_loaded`、`ugui_active_default`、`icon_set_14_required`、`pc_ui_default_without_p1ugui_arg`、`armor_factory_built`、`armor_r53_variant`、`old_capture_spot_blocked`、`ui_select_squad`、`ui_select_armor_factory`、`ui_production_panel_open`、`ui_queue_tank`、`production_tank_rolled_out`、`basic_combat_damage_observed`。
- 真实 UI 点击 6/6 handled：`pc_squad_btn`、`pc_cmd_4`、`pc_bld_cycle`×2、`pc_bld_build`、`pc_prod_tank`。
- 生产链事件：`production_window_start t=52.15 s`（tankQueued，queue=1）→ `production_tank_rollout t=68.55 s`（producedTanks 0→1，queue=0）。
- 截图 6 张（见第 9 节末）。`player.log` 43,583 B、`r4_pc_verify.log` 11,576 B 均已归档。

---

## 13. 性能实测

**(a) 真实 Windows 玩家（Release 非开发构建，1920×1080，NVIDIA Quadro K4100M，D3D11）— 真实游戏流程 `01_GreyboxBattle`，`PERFORMANCE/r4_pc_verify.json` + `PERFORMANCE/perf_measured_windows_player.csv` + 原始逐帧 CSV `PERFORMANCE/PLAYER_RUN/perf_raw_*.csv`**

| 场景 | 帧数 | FPS | 帧均 ms | 最慢帧 ms（帧号） | CPU 帧时间 ms | GPU 帧时间 ms | Draw Calls | SetPass Calls | 三角形 | 渲染器/材质 | 托管内存峰值 (alloc/reserved/mono) |
|---|---|---|---|---|---|---|---|---|---|---|---|
| idle_base 待机 | 885 | 58.93 | 16.97 | **15,088.8 (f0)** | 36.54* | 15.43 | 736.4 | 69.5 | 4,304,784 | 539 / 212 | 397.0 / 569.8 / 20.1 MB |
| multi_building 多建筑 | 716 | 59.58 | 16.78 | 36.8 (f105) | 16.78 | 15.84 | 891.0 | 117.3 | 4,495,254 | 552 / 212 | 402.9 / 569.8 / 19.6 MB |
| production 生产 | 954 | 59.57 | 16.79 | 30.8 (f735) | 16.79 | 15.83 | 873.5 | 112.7 | 4,550,171 | 631 / 277 | 404.3 / 569.8 / 20.3 MB |
| combat 交战 | 716 | 59.65 | 16.77 | 24.6 (f18) | 16.77 | 16.08 | 815.1 | 131.3 | 4,534,760 | 657 / 314 | 404.2 / 569.8 / 20.3 MB |
| sustained_combat 持续交战 | 1,774 | 59.11 | 16.92 | 46.5 (f204) | 16.92 | 16.11 | 782.8 | 124.7 | 4,544,613 | 580 / 222 | 404.6 / 569.8 / 20.9 MB |

\* `idle_base` 的 CPU 帧时间均值被首帧初始化（f0=15,088.8 ms，f1=2,130.9 ms）拉高；其余四场景 CPU 帧时间 16.77–16.92 ms、GPU 帧时间 15.83–16.11 ms（`FrameTimingManager`）；Draw Calls / SetPass / 三角形来自 `ProfilerRecorder:Render/*`（每帧采样均值）；内存来自 `GetTotalAllocatedMemoryLong / GetTotalReservedMemoryLong / GetMonoUsedSizeLong` 逐帧最大值。FPS 以 `Time.unscaledDeltaTime` 计。
- 口径：全部为**实测**（ProfilerRecorder / FrameTimingManager / GetTotalAllocatedMemoryLong），没有用静态估算冒充。GPU 驱动分配 (`GetAllocatedMemoryForGraphicsDriver`) 报告 0，本表不采用该值。
- `GC Allocated In Frame` 与 `Texture Memory` ProfilerRecorder 在非开发构建中返回 −1（未采集），因此 **玩家侧没有实测贴图内存**。

**(b) R3 黄金样板区（`CAPTURE/rework03_asset_metrics.json`，Unity 编辑器捕获时的静态统计，不是帧时间）**

| 指标 | R3 | R2（上一轮） | 变化 |
|---|---|---|---|
| 金样实例 | 135（失败 0） | 132 | +3 |
| 旧 renderer 隐藏 | 531（地图 517 + 工厂旧壳 14） | 500 | +31（因几何/槽位重排，非新增隐藏策略） |
| 捕获前清扫的迟到旧装饰 | 267（`LATE_LEGACY_HIDDEN`） | 未处理（未发现） | 新发现风险 |
| R3 bespoke 三角形 | 41,318（工厂 16,368 / 民房 9,216 / 废墟 15,734） | — | 新资产 |
| 区域 Draw（Renderer 计数） | 292 | 300 | −8 |
| 区域三角形 | 4,503,861 | 4,504,195 | −334 |
| 区域顶点 | 8,833,094 | — | — |
| 阴影投射体 | 173 | 181 | −8 |
| 活动场景 MeshRenderer | 175 | — | — |
| 运行时贴图数 / 字节 | 164 / **2,071,522,211 B（≈2.07 GB）** | 164 / 2,053,038,243 B | +18.5 MB（GroudR3 四图） |
| 其中 2048×2048 类 | 1,789,726,787 B（86.4%） | — | — |
| 其中 GroundR3_Albedo（4096×3686） | 161,035,992 B | — | — |
| 其中 GroundR3_NormalGL/ARM/Control（2048×1843×3） | 120,759,432 B | — | — |
| 地表网格 | Macro 103,680 tris（52,297 v）+ FarApron 51,000 tris（25,821 v） | — | — |
| 最大单项 | `R2_Trees_Forest` 3,751,498 tris（占 83.3%）、127 draw | — | 未优化 |

**口径与缺口**
- (b) 的 Draw 为捕获脚本按 Renderer 计数（`draws`），**不是**引擎实测 DrawCall；R3 黄金样板区没有做 `FrameTimingManager`/`ProfilerRecorder` 帧时间实测（编辑器批处理捕获不采集帧时间）。因此“R3 台在真实玩家里的 FPS/帧时间/DrawCall/SetPass/贴图实测内存”目前 **NOT RUN**，需下一轮以真实玩家模式构建后实测（见第 17 节）。
- (a) 的贴图压缩：编辑器内 GroundR3 四图为 RGBA32（CompressedHQ 设置），Player 构建后的实际压缩格式与体积未单独测；R2/R3 运行时贴图字节为 Unity 编辑器 Texture2D 统计口径（含 mip），非真机 profiler。
- LOD / GPU Instancing：未启用、未优化（仍为每树/每灌丛独立 renderer）。

---

## 14. Android 验证状态

**NOT RUN**（BLOCKED：无可用 Android 真机/模拟器接入本执行环境；本轮执行令第八节仅要求 Windows 构建与实际启动）。未生成 APK/AAB，未做任何 Android 性能或画面声明。见 `BUILD/ANDROID_STATUS.md`。

---

## 15. Git 提交及公开发布状态

- **DEV01**：分支 `dev/gr-dev-01-production`，提交 `b02160a7ab5f80fce59ce95b3739aa32b775ce68`（`GR-DEV-01-R6-ART-REWORK-03: R3 bespoke ruin/V14 factory/house FBX + 120x108 m GroundR3 bake + R3 gold-sample runtime builder, capture, import and editor verify`），父 `a5bd29c`，27 文件 +2622 行，`git status --porcelain -uall` = 0 行；**未 push、未 merge、未 rebase 到任何远程或正式分支**。`GIT/dev01_git_commit.json`。DEV01 与正式工程同 remote 地址（origin = `https://github.com/MercedeMir/GreyRidgeGame.git`）但为独立工作树，`worktrees_separated=true`。
- **公开发布**：仓库 `MercedeMir/GreyRidge-P0-01-Review-Readable`，分支 `gr-dev-01-round6`，目录 `GR_DEV_01_ROUND6_ART_REWORK_03/`（本目录），以 Git Data API 追加（base_tree = 原 HEAD tree，不改写历史）。发布提交号、文件数、总字节、发布时刻见 `PUBLISH_RESULT`（见 `PUBLISH_AND_READBACK.json` 的 `evidenceCommit` / `previousHead`）。
- **匿名访问与回读验证**：`PUBLISH_AND_READBACK.json`（本目录内）记录——匿名 `git ls-remote`、匿名 partial clone（无任何凭据、`GIT_ASKPASS=echo`、`credential.helper=`）逐文件比对 SHA-256 与 Git blob SHA、以及匿名 HTTPS GET `raw.githubusercontent.com` 抽检结果；只有全部通过 `result` 才为 PASS。发布/回读脚本：`GR_DEV_01/src/round6_art_rework03_publish.py`、`round6_art_rework03_readback.py`。
- **审查索引**：`PUBLIC_INDEX.md`（人读，含每张图与关键文件的 GitHub blob / raw 链接）、`PUBLIC_INDEX.json`（机读）、`MANIFEST.json`（除索引自身外全文件清单 + sha256）、`sha256sums.txt`。

---

## 16. 正式工程保护核验（`PROTECTION/protection_verification.json`，2026-12-30T23:26:47Z 提交后核验）

| 项 | 基线（`E:\Game_AI_Agent\GreyRidge\GR_DEV_01\00_BASELINE`） | 核验时 | 结果 |
|---|---|---|---|
| 分支 | `wp/integrate-v035` | `wp/integrate-v035` | 一致 |
| HEAD | `90dde4078dbe311ead4e6c92a214cd12d2270012` | `90dde4078dbe311ead4e6c92a214cd12d2270012` | 一致 |
| `git status --short` 行数 | 37 | 37 | 一致（既有修改/未跟踪项原样保留） |
| `git status --porcelain -uall` | 917 | 917 | 一致 |
| 基线哈希条目 | 917 | 917 全部比对：missing 0、mismatches 0 | 一致 |
| remote | origin → `https://github.com/MercedeMir/GreyRidgeGame.git` | 同 | 一致 |
| `formal_matches_baseline` | — | **true** | 通过 |
| `worktrees_separated` | — | **true** | 通过 |

- 本轮未在正式工程内执行任何写操作（无 add/commit/push/merge/rebase/checkout/clean），未删除任何历史文件、保护文件或缓存；正式工程全程只读。DEV01 核验态：HEAD `b02160a…`，dirty 0。

---

## 17. 未解决问题及下一步建议

**未解决 / 未达标（本轮必须如实列出的缺口）**
1. **“隐藏旧 Renderer”不是最终方案**：R3 仍是运行时在真实战场上盖一层 531 个旧 renderer 被隐藏的视觉台，且 cover 系统还会懒创建 267 个旧装饰被捕获前清扫。旧建筑/旧地表/旧植被没有在资产层被替换。
2. **性能未优化**：约 4.50M 三角形（扫描树 3.75M，占 83.3%）、164 张运行时贴图 ≈ 2.07 GB（2048×2048 类占 86.4%）、区域 292 个 Renderer、多建筑/交战场景实测 DrawCall 815–891、SetPass 117–131；无 LOD、无 GPU Instancing、无贴图降级/流送。
3. **R3 黄金样板区自身没有帧时间实测**：只有编辑器静态统计；真实玩家性能数据来自现有正式战场（非 R3 台）。R3 台接入真实玩家后的 FPS/GPU 时间/贴图内存 NOT RUN。
4. **未接入正式地图与正式生产链**：`01_GreyboxBattle`、Prefab、ArmyFactory_R5 系列均未改；R3 模型只在捕获/验证进程内运行时装配。
5. **美术薄弱点**：冷杉仍偏瘦长（仅冠幅加宽 1.34）；近景草地略均质；废墟断墙断面偏直、瓦片曲率在超近距简化；地表为单张 4096 世界对齐烘焙 + 0.5 m 网格，超大范围视距下细节会显平。
6. **Android：NOT RUN / BLOCKED**（无设备）。
7. **游戏性/战斗/Defilade 对齐**：本轮未改任何玩法、战斗、AI 代码（既有 EditMode 399 / PlayMode 74 回归全部通过，真实玩家战斗伤害检查 `basic_combat_damage_observed=true`，生产链真实跑通）；未做 Defilade 对照的新增验证，也未引入任何 Defilade 名称/资源/美术。
8. **独立审查未进行**：美术质量是否达标只能由 ChatGPT 审图判定；本报告不签任何 PASS。

**下一步建议（供审查后的下一阶段决策，本轮不得自行启动）**
- P1：把 R3 三栋模型做成正式资产（Prefab/变体/材质资产），**替换**而非运行时隐藏旧壳；同步把 GroundR3 与高度函数并入正式地形；移除 `HideLegacyVisualsR3/R3SweepLegacy` 这类掩蔽代码。
- P2：性能包——扫描树 LOD0–2 + 贴图 1K/2K 混合 + 减少 2048 贴图副本 + 开启 GPU Instancing/合批，把 2.07 GB 压到移动端可承受量级；在真实玩家中对 R3 台做 `FrameTimingManager`/`ProfilerRecorder` 实测。
- P3：冷杉形态重做（或更高株形正确的扫描源）、近景草地细节层/地表混合、废墟断面与瓦片细部。
- P4：Android 真机（设备接入后）。

---

## 附：R2 → R3 关键指标对照

| 指标 | R2（ART-REWORK-02） | R3（ART-REWORK-03） |
|---|---|---|
| 新资产 | R2 金样改版 | **3 个专属 FBX**（41,318 tris；41 槽 0 未映射）+ **4 张 GroundR3 烘焙图**（120×108 m） |
| 截图 | 22 PNG | **28 PNG**（R2 的 22 个镜头名全部保留，C12 重新对准路面；新增 R1 真实流程对照、C13、C14、G5、G6） |
| 旧 renderer 隐藏 | 500 | 531（+捕获期清扫 267） |
| 区域 Draw / tris | 300 / 4,504,195 | 292 / 4,503,861 |
| 运行时贴图 | 164 / 2.053 GB | 164 / 2.072 GB |
| EditMode | 399/399 | **399/399（首跑）** |
| PlayMode | 首跑 73/74 → 重试 74/74 | **74/74（首跑）** |
| Windows 构建 | 成功 | **成功（69.6 s，Release，197 文件，797.1 MB）** |
| 真实玩家 | 通过 | **allOk=true，13/13，~59 fps（5 组场景 885–1,774 帧）** |
| 正式工程 | 只读匹配基线 | 只读匹配基线（917/917 哈希） |
| 状态 | FAIL（独立审图） | **PARTIAL（待 ChatGPT 独立美术审查）** |
