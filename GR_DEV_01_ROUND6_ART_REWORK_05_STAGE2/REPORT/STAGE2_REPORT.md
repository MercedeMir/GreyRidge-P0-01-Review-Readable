# GR-DEV-01-R6-ART-REWORK-05-STAGE2 — 正式地图地形、道路与植被重构 阶段报告

- 任务：`GR-DEV-01-R6-ART-REWORK-05-STAGE2`
- 执行主体：Doubao Work MainAgent（单一 MainAgent，无子智能体）
- 日期：2026-12-31（UTC+8）
- 工程：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`（分支 `dev/gr-dev-01-production`）
- 本轮本地提交：`8b18e208ba386f403c3586050335d5f0642e76d6`（父提交 `3df71284703287c85ae0f9aef3fe2a4abd6feac5`）
- 授权范围：仅 Stage 2（地形 / 地表 / 道路 / 植被）。村落、FactoryR3 工业区、RuinR3、旧展示工具删除、Android、R7 **均未触碰**。

---

## 0. 结论摘要（状态分项，不得互相替代）

| 项目 | 状态 | 依据 |
|---|---|---|
| 1. 工程技术状态 | **PASS** | EditMode 399/399、PlayMode 74/74、Windows Release 构建 `result=Succeeded errors=0`、真实 Player 13/13 `allOk=true` |
| 2. 正式地图集成状态 | **PARTIAL** | 地形外围起伏、林带簇化、可玩区禁树、边缘灌丛 4 项改动已进入正式地图运行时路径（`P1BattlefieldArt`），但**地表材质分层、道路路肩/沟渠/裸土、植被模型质量三项未实施** |
| 3. 美术视觉自检状态 | **FAIL（自检）** | 真实 Player 画面下仍可见：草地大面积均质 + 斜向条纹重复；道路仍为平贴地表的深褐色带，宽度边缘偏硬；树木仍为低模锥形；灌木仍为贴地叶片团。未达到 Defilade 写实军事氛围 |
| 4. 性能预算状态 | **PARTIAL / 受限** | 首次植被加密（+101 棵）实测 fps 51.0–56.5，触发预算法回退；回退版（83 棵）fps 59.45–59.63（VSync 上限），但全区域 Triangles 4.45–4.96 M，高于 ART-REWORK-04-VALIDATION-01 基线 3.40–4.66 M |
| 5. Android 状态 | **BLOCKED** | 本阶段未授权 Android，且无 Android 设备；未构建未测试 |
| 6. 工程保护状态 | **PASS** | 正式工程 `wp/integrate-v035` HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，工作区 37 行未变；DEV01 仅 1 文件改动并已本地提交；未 push / merge / rebase 任何工程 |
| 7. 公开证据状态 | **见 `PUBLISH_AND_READBACK.json`**（发布脚本输出）→ 匿名回读结果见文末 |

---

## 1. 本轮实际改动（唯一修改文件）

文件：`Assets/_Project/Scripts/Runtime/P1/P1BattlefieldArt.cs`（+34 / −3 行，`git diff HEAD~1` 可复核）

### 1.1 地形（`TerrainHeight`，仅可玩区之外）

- 变化：外围起伏项由 `t*(2.8+9.5n) + t*0.8n2` 调整为 `t*(3.6+12.5n+2.4*ridge) + t*1.0n2`，新增低频脊状噪声项 `ridge = 1-|2*Fbm(x*0.018+57, z*0.018+91, 13u, 2)-1|`。
- 作用范围：`t` 仅在可玩区矩形 `Flat[-4,124] × [-6,86]` 之外非零；**核心可玩区仍严格 `y = 0`**，地图边界、导航、碰撞、寻路、射界完全未改。
- 依据：全仓搜索确认 `TerrainHeight` 仅被视觉系统调用（`P1BattlefieldArt` / `P1BattlefieldArtBaker` / `P1CombatVfx` / `P1Round6Art`），玩法逻辑不读取。
- 未做：**可玩区内部地形起伏未改**（全图核心区最大高差仍约 2.6 m）。原因：玩法层单位/寻路/建筑占地均以 `y=0` 平面假设运行，Stage 2 没有授权也没有余量对玩法层做高度场改造；强行改核心区会让寻路与单位贴地同时失效。

### 1.2 植被（`BuildTreeLayout` / `AddTreeClusters` / `TryAddTree` / `BuildClutter`）

| 子项 | 内容 | 运行时结果（真实 Player 日志） |
|---|---|---|
| 林带簇化 | 新增静态方法 `AddTreeClusters(...)`：在矩形内取簇中心，每簇 `minPer..minPer+1` 棵、半径内抖动、种子 `System.Random(20261227)`；最终保留北/南/西/东各 1 簇、`minPer=3` | — |
| 可玩区禁树 | `TryAddTree` 新增守卫：树干落入 `Flat` 矩形 ±0.6 m 直接丢弃 | 原先落入 `z∈[85.5,86]` 的树被剔除 |
| 树木总数 | 76 → **83**（+7 棵通过全部拒绝规则，其余被可玩区/废墟半径规则剔除） | `[P1Art] TREES_REWORK trees=83 renderers=5 tris=443278`（基线 76 / 404,130） |
| 边缘灌丛带 | 候选点 `i < 15` → `i < 30`、分母 `/15f` → `/30f`（仍经 `Occupied` / `NearRuin` 互斥，纯视觉无碰撞） | `[P1Art] CLUTTER bushes=69 tufts=0 props=33`（基线 42） |
| 草地/草簇 | 未改（`tufts=0`，草丛仍为停用状态） | — |
| 植被模型 | 未改（锥形低模树、贴地叶片灌木仍在） | — |

### 1.3 地表材质 / 道路（**未实施**）

- 地表材质：未改。`groundTex=Tex_P1GroundPBR_Base_V8` 与烘焙脚本未动；未建立草地/裸土/泥地/砾石/林下/堆场/废墟周边分区 splat 或世界坐标映射。
- 道路：未改。`P1EnvArt` 中 `shoulders=0 ditches=0 soils=0` 的抑制原因仅完成定位（由 P0-05 一轮的开关写入），**没有恢复路肩/沟渠/裸土**，也没有改动车辙、泥地、水洼逻辑；道路宽度、路线、通行能力原样保留。
- 未改原因：本轮时间/授权内，把唯一能安全进入正式地图且可即时验证的改动（地形外围 + 植被布点）先落地并通过全量回归；材质与道路属于 `P1EnvArt` 大面积重写，需单独一轮且需要重新做地表贴图与混合逻辑，强行半改会引入接缝与寻路风险。**如实列为未完成。**

---

## 2. 性能基线与对比（真实 Windows Player，1920×1080，Release 非 Development，同机 NVIDIA Quadro K4100M / D3D11）

### 2.1 三组实测（同脚本 `GRDev01Round6R4MapVerify`，5 区域，8 s/区域）

| 区域 | 版本 | fps | FrameAvg ms | GPU ms | CPU ms | DrawCalls | SetPass | Triangles | Renderers | Materials |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| base_factory | 基线 VALIDATION-01 | 59.64 | 16.77 | 15.97 | — | 806.6 | 82.4 | 4,261,323 | 541 | 194 |
| base_factory | 本轮 迭代1（+101 棵，**超预算已回退**） | 51.24 | 19.52 | 18.91 | 19.52 | 797.7 | 80.3 | 7,553,844 | 553 | 204 |
| base_factory | 本轮 最终（+7 棵） | 59.48 | 16.81 | 16.05 | 16.81 | 802.1 | 81.3 | 4,594,475 | 529 | 182 |
| village | 基线 | 59.64 | 16.77 | 15.84 | — | 1126.6 | 90.0 | 4,607,490 | 530 | 176 |
| village | 迭代1 | 50.68 | 19.73 | 18.83 | 19.74 | 1129.5 | 91.1 | 7,898,093 | 550 | 194 |
| village | 最终 | 59.52 | 16.80 | 15.91 | 16.81 | 1122.4 | 90.8 | 4,935,830 | 534 | 180 |
| ruins | 基线 | 59.64 | 16.77 | 13.15 | — | 196.0 | 47.0 | 3,400,033 | 528 | 169 |
| ruins | 迭代1 | 56.49 | 17.70 | 17.43 | 17.71 | 203.0 | 47.0 | 6,630,685 | 531 | 170 |
| ruins | 最终 | 59.45 | 16.82 | 13.79 | 16.83 | 198.0 | 47.0 | 3,667,777 | 537 | 178 |
| vegetation_dense | 基线 | 59.43 | 16.83 | 15.01 | — | 583.5 | 67.1 | 4,119,302 | 558 | 189 |
| vegetation_dense | 迭代1 | 55.29 | 18.09 | 17.29 | 18.09 | 575.1 | 65.0 | 7,415,812 | 540 | 174 |
| vegetation_dense | 最终 | 59.63 | 16.77 | 15.46 | 16.78 | 571.6 | 67.3 | 4,452,071 | 553 | 186 |
| battlefield_overview | 基线 | 59.51 | 16.80 | 15.70 | — | 1094.1 | 85.0 | 4,661,909 | 547 | 191 |
| battlefield_overview | 迭代1 | 51.04 | 19.59 | 18.58 | 19.61 | 1093.9 | 84.9 | 7,946,511 | 542 | 184 |
| battlefield_overview | 最终 | 59.54 | 16.80 | 15.90 | 16.80 | 1038.5 | 85.2 | 4,957,418 | 534 | 182 |

- Texture Memory / GC Alloc（ProfilerRecorder）：Release 返回 `-1`，**BLOCKED**，未用估算或资源文件大小替代。
- FPS 全部受 60 Hz 垂直同步钉住，**不代表有性能余量**。
- 迭代1→最终：`trees=83`（+7）后 Triangles 回落约 2.9–3.3 M，fps 回到 vsync 上限；GPU 帧时回升约 0.1–1.5 ms（在基线波动带宽内）。
- **超标项**：最终版 Triangles 全区域仍比基线高约 +1.8% ~ +7.9%（village 4.94 M vs 4.61 M；overview 4.96 M vs 4.66 M），**超出 VALIDATION-01 记录的 4.66 M 上界**；DrawCalls / SetPass / Renderers 与基线持平或略低。结论：**预算为 PARTIAL，不是 PASS**。
- 观测到的成本结构：本轮每新增 1 棵合并树约带来 32.6 k counted triangles（主视角 + 阴影多遍统计），101 棵 → 全区域 +3.29 M triangles、帧时 +3 ms 左右；这是回退到 +7 棵的直接依据。

### 2.2 本轮新增资源预算（后续必须遵守）

| 预算项 | 上限 | 当前 |
|---|---:|---:|
| 合并树总数 | ≤ 83 棵（不得再增除非换掉当前 5,300 tris/棵 的树模型） | 83 |
| 边缘灌丛数 | ≤ 69 | 69 |
| 单区 Triangles | ≤ 4.66 M（VAL-01 上界） | **4.45–4.96 M，未达标** |
| 单区 DrawCalls | ≤ 1127 | 1122 |
| 单区 SetPass | ≤ 90 | 90.8（village 略超 0.8） |
| 渲染器 | ≤ 558 | 553 |
| 材质种类 | ≤ 194 | 182–186 |

---

## 3. 验证记录

| 验证 | 结果 | 证据文件 |
|---|---|---|
| EditMode 全量 | **399 / 399 Passed**，0 failed | `TESTS/editmode_results.xml`、`editmode.log` |
| PlayMode 全量 | **74 / 74 Passed**，0 failed，duration 186.6 s | `TESTS/playmode_results.xml`、`playmode.log` |
| Windows Release 构建 | `result=Succeeded errors=0 warnings=40 bytes=1023675468 sec=26.7`；boot exe sha256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`（与 VAL-01 一致，代码在 `GreyRidgeFrontline_R6_Win64_Data`） | `BUILD/pc_build.log` |
| 真实 Player 回归（`GRDev01Round4Verify`） | **13/13 ok，`allOk=true`**：scene_loaded、ugui_active_default、icon_set_14_required、pc_ui_default_without_p1ugui_arg、armor_factory_built、armor_r53_variant、old_capture_spot_blocked、ui_select_squad、ui_select_armor_factory、ui_production_panel_open、ui_queue_tank、production_tank_rolled_out、basic_combat_damage_observed | `PLAYER_VERIFY/r4_pc_verify.json`、`player.log`、6 张 `pc_r4_*.png`、5 个 `perf_raw_*.csv` |
| 正式地图审计 + 截图（`GRDev01Round6R4MapVerify`） | 10/10 张 1920×1080 成功 | `MAP_AUDIT/r4v_map_verify.json`、`player.log` |
| 玩家日志计数 | `GROUND_DRESSED … verts=44585 tris=88320 hiddenTiles=96`；`TREES_REWORK trees=83 renderers=5 tris=443278`；`CLUTTER bushes=69 tufts=0 props=33`；`LOD_BUDGET tier0 renderers=169 tris=698474 … tier3 163 / 650150`；`RENDERER_CENSUS total=608 enabled=532 disabled=76` | `MAP_AUDIT/player.log` |

注：EditMode/PlayMode `tests/`（第一次，针对 101 棵簇版本）与 `tests_final/`（最终版本）均已跑通；对外以 `TESTS/` 中最终版为准。

---

## 4. 真实 Player 截图（正式地图 `01_GreyboxBattle`，P1CameraRig 正交 55°/45° dist 65，1920×1080，未改材质/灯光/后处理/相机）

| 文件 | 场景内容 | focus (x,z) | ortho |
|---|---|---:|---:|
| `SCREENSHOTS/r4v_01_map_rts_topdown.png` | 正式地图 RTS 俯视全景 | 60, 40 | 55 |
| `SCREENSHOTS/r4v_02_map_rts_oblique.png` | 正式地图 RTS 斜俯视 | 60, 40 | 38 |
| `SCREENSHOTS/r4v_03_industrial_area.png` | 工业区预留地（开局无 FactoryR3，为空地） | 34.75, 65.5 | 24 |
| `SCREENSHOTS/r4v_04_factory_close.png` | 同上（无 FactoryR3，已知缺口） | 34.75, 65.5 | 11 |
| `SCREENSHOTS/r4v_05_factory_gameplay_dist.png` | 同上 | 34.75, 65.5 | 20 |
| `SCREENSHOTS/r4v_06_village_overall.png` | 村落整体（6 栋 HouseR3 + 院落） | 67, 40 | 30 |
| `SCREENSHOTS/r4v_07_house_close.png` | 村屋近景 | 80, 9.5 | 10 |
| `SCREENSHOTS/r4v_08_ruin_close.png` | 废墟近景 | -15, 29 | 10 |
| `SCREENSHOTS/r4v_09_road_industrial.png` | 道路 + 建筑近景（地表/道路近景） | 28.75, 57.5 | 16 |
| `SCREENSHOTS/r4v_10_battlefield_environment.png` | 战场环境综合（含植被分布） | 56, 34 | 26 |

- 同批 `PREVIEWS/*.jpg` 为 1280×720 JPEG，仅用于在线阅读，未改画面内容。
- **缺口（如实列出）**：`r4v_03/04/05` 为工业区预留空地（初始地图无 FactoryR3，属 ART-REWORK-04-VALIDATION-01 已记录的机位缺口，本阶段未授权改工业区）；**没有专门的“植被群落近景”机位**，植被仅能在 `r4v_01/02/10` 与林地边缘看到；近景地表分辨率的材质细节无法在此机位组中单独证明。

---

## 5. 修改文件清单

| 文件 | 类型 | 说明 |
|---|---|---|
| `Assets/_Project/Scripts/Runtime/P1/P1BattlefieldArt.cs` | 修改（+34 / −3） | 4 处：`TerrainHeight` 外围起伏；`BuildTreeLayout` 末尾 4 组 `AddTreeClusters`；`AddTreeClusters` 新增静态方法；`TryAddTree` 可玩区禁树；`BuildClutter` 边缘灌丛 15→30 |
| （其余） | 无 | 无场景文件、预制体、材质、贴图、FBX、ProjectSettings 改动 |

**新增 / 修改资产清单**：**无**。本轮未新增或替换任何模型、材质、贴图、Prefab、Scene；仅修改 1 个运行时 C# 脚本。

---

## 6. 未完成项（下一阶段必须承接）

1. 地表材质分层未做（仍为单张 `Tex_P1GroundPBR_Base_V8`，无 splat/世界坐标分区）。
2. 道路路肩、排水沟、裸土细节未恢复（`shoulders=0 ditches=0 soils=0` 原样）。
3. 可玩区内部地形起伏未做（核心区仍 y=0，最大高差 2.6 m）。
4. 植被模型未替换（锥形树、贴地叶片灌木），仅布点变化；草簇仍 `tufts=0`。
5. 性能：Triangles 超基线 4.66 M 上界；village SetPass 90.8 略超 90。
6. 无植被群落近景机位；工业区机位为空地。
7. 96 个禁用旧地块未做逐项用途/引用审计（仅确认仍禁用、未删）。

---

## 7. 工程保护与合规

- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame`：分支 `wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，`git status --short` 37 行，与开工前一致；未写入、未 push / merge / rebase / reset / clean。
- DEV01：`dev/gr-dev-01-production`，提交 `8b18e208ba386f403c3586050335d5f0642e76d6`，`git status` 干净；Assets / Library / ProjectSettings 未清空。
- 未创建子智能体；未操作用户桌面 / Chrome / 键鼠 / gcu；未要求用户上传任何附件。
- 未启动 Stage 3 / R7 / Android；未自签 ChatGPT 美术 PASS；美术自检如实标 **FAIL**。

---

## 8. 公开证据入口

- 仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
- 分支：`gr-dev-01-round6`
- 目录：`GR_DEV_01_ROUND6_ART_REWORK_05_STAGE2/`（本报告 `REPORT/STAGE2_REPORT.md`、`REPORTS/STAGE2_REPORT.md`）
- 目录结构：`TESTS/`、`BUILD/`、`PLAYER_VERIFY/`、`MAP_AUDIT/`、`SCREENSHOTS/`、`PREVIEWS/`、`PERF/`、`PROTECTION/`、`GIT/`、`STAGE1/`、`ITERATION1_OVER_BUDGET/`、`MANIFEST.json`、`sha256sums.txt`
- 匿名回读结果：见 `PUBLISH_AND_READBACK.json`。
