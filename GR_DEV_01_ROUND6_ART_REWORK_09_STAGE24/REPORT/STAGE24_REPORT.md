# GR-DEV-01-ROUND6-ART-REWORK-09-STAGE24 — 植被资产交付与真实 Player 视觉验收 报告

- 日期：2027-01-01（UTC+8）；执行：Doubao Work MainAgent（单 MainAgent，无子智能体）
- DEV01 `E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`：起点 `0db24969e2e53b0cac0e3f21acc8c8f64a388002` → 本地提交 **`36950a9` `GR-DEV-01-ROUND6-ART-REWORK-09-STAGE24`**（3 文件 + meta：`P1Round6Art.cs`、`P1BattlefieldArt.cs`、新增 `QA/GRDev01Round6VegCapture.cs`），提交后工作区 0 行。
- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame`：`wp/integrate-v035` @ `90dde4078dbe311ead4e6c92a214cd12d2270012`，工作区 37 行 —— 未触碰。未 push / merge / rebase 正式工程。未启动 Stage 3 / R7 / Android。

## 0. 分项结论

| 项目 | 状态 |
|---|---|
| 工程技术 | **PASS**（Unity 6000.7.0f1 构建 Succeeded errors=0，Release 体积 1,027,217,107 B，sec=47） |
| 自动化测试 | **PASS**（本轮重跑：EditMode 399/399、PlayMode 74/74） |
| 真实 Player | **PASS**（Release Player 三种模式实际启动运行：植被采集、地图性能、Round4 验证 13/13） |
| 树木美术 | **PARTIAL**（保留 Stage 2.2 三种针叶轮廓变体，本轮未重做；v0/v1/v2 轮廓可辨但 v1/v2 仍偏规则） |
| 灌木美术 | **PASS（带保留）**（三种真实三维枝条+叶簇灌木已实现并进入 Player；叶片为贴图叶卡、近景边缘偏硬，非照片级） |
| 草簇美术 | **PARTIAL**（沿用 Stage 2.2 的 760 丛 P006 草丛，本轮未改） |
| 植被分区 | **PARTIAL**（6 分区分类器+权重+固定种子已实际运行并写入 Player；但废墟分区因与基地/道路/民房硬约束重叠，实际落点 0 丛） |
| 视觉验收 | **PASS**（新增 `-grr4VegOut` 专用机位模式，26 张 1920×1080 原始 PNG，全部来自真实 Windows Release Player） |
| 性能 | **PARTIAL**（5 标准区域 fps 59.60–59.73、GPU 13.61–15.99 ms、DC 205–1148、SP 52–95.4；纹理内存 / GC Alloc = BLOCKED） |
| 战斗回归 | **PARTIAL / 根因 BLOCKED**（本轮 Round4Verify 13/13 通过，但 `blueSquad0=0 ordered=False` 再度出现，根因未定位） |
| 工程保护 | **PASS** |
| 公开证据 | **PASS**（见 `PUBLISH_AND_READBACK.json`） |
| Android | **BLOCKED**（按执行令未启动） |
| **总体** | **PARTIAL** |

## 1. 第一阶段：三种立体灌木（实际制作）

实现位置：`P1Round6Art.cs` 新增 `ShrubLeafClump / ShrubBranch / GenShrubSpecies / BuildShrubSample / BuildShrubField`；`P1BattlefieldArt.cs` 的 `P006_DRESSING` 停用旧“球块 `BuildShrubMesh` + 贴地叶卡”路径（`P006_Shrubs_Olive/Dry`、`P006_ShrubLeafCards_*` 不再 Spawn），改为 190 丛三种立体灌木散点 + 地图展示区 3 株固定样例（(27,21)/(29,21)/(31.2,21)）。

| 物种 | 结构 | 高度/冠幅量级 | 三角面（全图合并批次） |
|---|---|---|---|
| A `LowWide` 低矮宽幅林下灌木 | 7 根近水平外展低枝（倾角 0.16–0.50，长 0.86–1.38 m）+ 每枝 2–3 根次生小枝 + 4 根矮小中心直立枝；叶簇沿枝端成团 | 高 ≈0.55–0.85 m，冠幅 ≈2.2–2.8 m | 79 株 / 107,026 tris |
| B `MediumBranched` 中型自然分枝灌木 | 4 根不对称主枝自基部分出（偏移 0.14–0.46、主枝 0.55 倍差异），主枝 0.15–0.86 段分出 2–3 根次级枝，叶簇在枝端成团 | 高 ≈1.1–1.7 m，冠幅 ≈1.2–1.5 m | 64 株 / 95,818 tris |
| C `TallWild` 高型野生灌木 | 3 根高低错落主枝（1.95/1.40/0.98 m 量级、倾角 0.07–0.56 不一）+ 1 根斜向外伸长侧枝 + 1 根低矮稀疏枝（density 0.55），上密下疏 | 高 ≈1.6–2.3 m，冠幅不对称 | 47 株 / 56,310 tris |

- 枝干：`Kit.Cylinder` 两段弯折圆柱（粗枝 5 边、细枝 4 边，无端盖），基色 (0.80,0.76,0.70) 乘 `R6M_BarkOak`。
- 叶簇：每簇 4–5 张 `LeafSpray` 叶卡（`Tex_R6_LeafBroadleaf`，`R6M_LeafBroadleaf` / `R6M_LeafBroadleafB` 两种色阶），绕枝端随机抖动与随机朝向，32% 概率加第二朝向叶卡；非放射纸片伞、非贴地球体。
- 合批：每物种 1 个 GO（`P006_Shrubs_A_LowWide / _B_MediumBranched / _C_TallWild`），每 GO 3 子网格共享材质，**无每株独立材质实例、无每株独立 Renderer**；`renderers=3` × 3 = 9 个地图批次 + 3 个展示样例（各 3 子网格）。
- 来源与许可：全部为本项目内程序化几何 + 项目既有贴图（`Tex_R6_LeafBroadleaf`、`Tex_R6_NeedleCard`、`Tex_R6Rework_Bark_*`），未引入任何第三方资产。见 `VEGETATION/ASSET_SOURCE.md`。
- 如实说明：近景（`r6v_12/13/14`）可清楚辨认主枝、次级分枝与叶簇层次；但叶片是带 alpha 裁剪的贴图卡片，粗视下边缘偏硬、深绿色调单一，与商业写实资产仍有差距。

## 2. 第二阶段：植被分区规则（实际运行）

`P1BattlefieldArt.cs` 新增 `VegZone / VegZoneAt / ZoneShrubW / ZoneGrassW / ZoneSpecW / ZoneScaleLo/Hi / Fnv`，在 `P006_DRESSING` 内以 `System.Random(20270101)` 驱动灌木 190 丛与草丛 760 丛落点。

分区判定顺序（纯几何 + 固定 Fbm 噪声，确定性）：可玩范围 `[8,112]×[8,72]` 之外 → `NonPlayable`；`P006NearRuin(…,7m)` → `RuinZone`；`P006RoadMargin<4.5m` → `Roadside`；`Fbm(x*0.032+41, z*0.032+11, seed 2024, 4) > 0.560` → `ForestCore`；`> 0.500` → `ForestEdge`；否则 `OpenBattle`。

| 分区 | 灌木权重 | 灌木尺寸 | 物种配比 A/B/C | 草丛权重 | 灌木落点 | 草丛落点 |
|---|---|---|---|---|---|---|
| ForestCore 林地核心 | 1.50 | 0.95–1.30 | .55/.30/.15 | 0.70 | 30 | 82 |
| ForestEdge 林地边缘 | 1.25 | 0.85–1.15 | .40/.40/.20 | 1.25 | 16 | 31 |
| Roadside 道路两侧 | 0.95 | 0.78–1.05 | .35/.40/.25 | 1.50 | 73 | 351 |
| RuinZone 废墟周边 | 0.85 | 0.72–1.00 | .25/.50/.25 | 0.55 | **0** | **0** |
| OpenBattle 开阔战场 | 0.42 | 0.62–0.88 | .70/.25/.05 | 0.55 | 19 | 61 |
| NonPlayable 不可玩区 | 1.00 | 1.05–1.40 | .35/.35/.30 | 1.15 | 52 | 235 |
| 合计 | | | A79/B64/C47 | | 190 | 760 |

- 成簇：`dens = clamp01((Fbm(x*0.085+61, z*0.085+29, 4331, 3) − 0.44) × 3.2)`，路侧再叠 `0.42×(1−(roadM−0.55)/3.9)` 的窄带，非均匀 / 非网格。
- 硬约束：道路主体 `roadM<0.55`、蓝红基地与出生区 `P006InBasePad(1.0)`、民房院落 `P006InHouseZone(2.4)`、废墟墙基 `P006NearRuin(1.6)`、弹坑 `P006NearCrater(1.30)`、已占用 `Occupied(1.15)` 一律不落灌木；草丛为 `0.30 / 0.5 / 1.5 / 1.0 / 1.20` 版本。灌木落点半径写入 `clutterOccupied`，草丛自动避让。
- 固定种子复现：两次独立 Player 启动（重建前后各一次）均输出 `shrubsBySpecies=[79,64,47] grassByZone=[82,31,351,0,61,235] placementHash=538E7CD0`，一致。
- 日志：`[P1Art] VEGETATION_ZONES seed=20270101 … placementHash=538E7CD0`、`[P1Art] P006_DRESSING slopeRocks=45 shrubClusters=0(old-path-off) volumetricShrubs=190 grassClumps=760 addedRenderers=16 tris=153546`。
- **如实缺口**：`RuinZone` 分类成立但落点 0 —— 废墟位于基地/道路/民房硬约束走廊内，被优先级更高的安全约束全部排除。若需废墟周边灌木，需下一轮为废墟单独放宽（例如墙外 1.6–5 m 环带）。

## 3. 第三阶段：真实 Player 专用视觉验收

新增 `Assets/_Project/Scripts/Runtime/QA/GRDev01Round6VegCapture.cs`（`-grr4VegOut <dir>`，仅在 `GR_DEV01_ROUND3_VERIFY` 的 Round6 构建中编译）：正常启动 `01_GreyboxBattle`，只读已生成的植被对象，仅对游戏自带 `P1CameraRig` 设置 `focus / orthoSize` 后调用其 `ApplyTransform()`（固定欧拉 55/45、距离 65、正交），`ReadPixels` 取后缓冲 RGB24 PNG，无后处理 / 无相机或材质覆盖 / 无对象增删。

- 输出 26 张 `r6v_*.png`，全部 1920×1080、3.2–3.5 MB 量级，`ok=True`；`r6v_veg_capture.json` 逐张记录 file/bytes/width/height/camera/focusX/focusZ/orthoSize/scene/build/tRelSec。
- 清单：01 全景俯视、02 斜俯视、03 大范围林地(ForestCore 锚点 ortho26)、04 林地-开阔战场交界(ForestEdge ortho18)、05 三种针叶树同屏(trio 质心 ortho15)、06/07/08 三种针叶各自近景(ortho5.2)、09 树+灌木组合、10 三种灌木同屏(地图样例排 ortho3.6)、11 A 近景(2.0)、12 B 近景(2.2)、13 C 近景(2.6)、14 灌木枝干叶簇极近景(1.25)、15/16/17 地图实生灌木 A/B/C 近景、18 草簇近景(1.35)、19 草簇与地表交界(3.2)、20 道路与植被交界(Roadside 锚点)、21 废墟与植被(废墟锚点)、22 建筑与植被、23 林地边缘、24 不可玩区植被、25 单位与植被同屏(最近存活单位 (17.8,34) ortho9)、26 不可玩区大范围。
- 三种针叶同屏位置：`CONIFER_TRIO -11.30,44.20 v0 | -11.32,47.00 v1 | -10.59,45.66 v2`（地图西缘，蓝方基地外侧；可玩范围内 30 m 内找不到三种变体混合的三株，代码因此回退到 70 m 阈值，结果落在可玩范围外）。
- GroundV9 保留：Player 日志 `[P1Art] GROUND_DRESSED … groundTex=GroundV9(R6Rework_GroundV9)`，六层地表材质未关闭、未回退。

## 4. 第四阶段：性能（同机位对照）

### 4.1 与 Stage 2.2 相同的 5 个 r4v 区域（`-grr4MapOut`，同机位同画质）

| 区域 | fps | GPU ms | DrawCalls | SetPass | Triangles |
|---|---|---|---|---|---|
| base_factory | 59.73 | 15.99 | 817.5 | 87.7 | 3.739 M |
| village | 59.67 | 15.93 | 1148.4 | 95.4 | 4.091 M |
| ruins | 59.62 | 13.61 | 205.0 | 52.0 | 2.724 M |
| vegetation_dense | 59.61 | 15.41 | 607.4 | 72.9 | 3.752 M |
| battlefield_overview | 59.69 | 15.89 | 1051.6 | 92.0 | 4.116 M |
| Stage 2.2 对照 | 59.36–59.63 | 13.33–15.85 | 193–1118 | 52–95.5 | 2.68–4.01 M |
| 变化 | +0.0～+0.2 | +0.0～+0.5 ms | +12～+30 | 持平（95.5→95.4） | +0.04～0.11 M |

归因：新增 190 丛灌木（+259,154 tris，A 107,026 / B 95,818 / C 56,310）与 9 个地图灌木批次 + 3 个展示样例（每株 3 子网格）+ 2 个草丛批次 + 2 个岩石批次，`addedRenderers=16`；DrawCalls 的 +12～+30 与 Renderer 增量一致；SetPass 基本不变，因为全部沿用已存在的 5 个材质（`R6M_BarkOak / R6M_LeafBroadleaf / R6M_LeafBroadleafB / Art_P006Grass / Art_P006GrassDry`）与 Stage 2.1 的 GroundV9（六层，未改）。树木 `R6_ReworkForest` 5 Renderer / 382,496 tris。

### 4.2 本轮新增植被机位性能（`-grr4VegOut`）

| 机位 | fps | GPU ms | DrawCalls | SetPass | Triangles |
|---|---|---|---|---|---|
| r6v_perf_shrub_close (ortho3) | 59.66 | 11.71 | 135 | 46 | 2.820 M |
| r6v_perf_forest_dense (ortho24) | 59.63 | 15.29 | 504.4 | 63.5 | 3.609 M |
| r6v_perf_mid_oblique (ortho38) | 58.70 | 16.00 | 1350.8 | 100.4 | 4.320 M |
| r6v_perf_overview (ortho55，超出 Stage 2.2 区域视距，更重) | 58.63 | 16.06 | 1551.5 | 105.2 | 4.199 M |

全部 fps ≥ 58.6（vsync 60）、GPU ≤ 16.06 ms（<16.67 ms 预算）。

### 4.3 BLOCKED 项

- 纹理内存 `textureMemoryBytes = -1`（`ProfilerRecorder(ProfilerCategory.Memory, "Texture Memory")` 在 Release Player 中 `Valid=false` 或无正值，`textureMemorySamples=0`）；GC Alloc `gcAllocBytesAvg = -1`（`"GC Allocated In Frame"` 同样无效）。
- 可取得的替代量：`Profiler.GetTotalAllocatedMemoryLong()` 峰值 387.1–387.8 MB；`GetAllocatedMemoryForGraphicsDriver()` = 0（Release 不可用）；`GetTotalReservedMemoryLong()/GetMonoUsedSizeLong()` 已记录在 `PERF/*.json` 中。未做估算。

## 5. 第五阶段：自动化与玩法回归

- EditMode：`TESTS/editmode_results.xml` total 399 / passed 399 / failed 0（本轮重跑，exit 0）。
- PlayMode：`TESTS/playmode_results.xml` total 74 / passed 74 / failed 0（本轮重跑，exit 0）。
- `GRDev01Round4Verify`（`PLAYER_VERIFY/r4_pc_verify.json`）：`allOk=True`，13/13；`COMBAT_ORDER blueSquad0=0 target=Red_S0_U2 dist=72.8887 redTotalHp=480 ordered=False`；`CHECK basic_combat_damage_observed=ok redTotalHp 480->460 elapsed=0.0669s`。
- 战斗时序问题：**根因仍未定位**。本轮复现了 `blueSquad0=0 / ordered=False`（攻击令阶段蓝方 squad 0 已全灭），但该断言本轮仍通过 —— 因为 `basic_combat_damage_observed` 在等待窗内以红方总血量下降 20 为通过条件，而该阶段红方正在交战掉血。未删除/修改断言，未削弱 AI，未伪造数量。Stage 2.3 的 A/B 结论（同提交可 13/13，也可 12/13，波动）保持不变；触发条件依然 BLOCKED。
- 地图/玩法/寻路/碰撞回归由 EditMode + PlayMode 全量套件覆盖并通过。

## 6. 工程提交与证据

- 本地提交：`36950a9`（仅 4 个授权文件）；`GIT/diff_0db2496_HEAD.patch`、`GIT/dev01_log.txt`。
- 证据目录：`E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\round6_art_rework09_stage24\`；公开目录 `GR_DEV_01_ROUND6_ART_REWORK_09_STAGE24`，匿名录目录 + raw 回读 SHA-256 见 `PUBLISH_AND_READBACK.json`。

## 7. 必须回答的 12 个问题

1. 三种灌木是否真实制作完成？—— 是：A/B/C 三套独立生成器与独立几何，190 丛进地图 + 3 株地图展示样例，Player 实测可见。
2. 是否有独立结构而非缩放变体？—— 是：A 为放射低枝+中心矮枝，B 为 4 主枝+次级枝，C 为 3 根高低错落主枝+斜伸长侧枝+低矮稀疏枝，三套枝序/高度/密度完全不同（非同一模型的缩放）。
3. 植被分区系统是否真正运行？—— 是：6 分区分类器与权重表在 Player 中运行并输出 `VEGETATION_ZONES` 日志与 placementHash，规则可复现；但 RuinZone 实落 0 丛（见 §2 缺口）。
4. 是否完成 ≥20 张真实 Player 原始截图？—— 是：26 张 1920×1080 PNG，`-grr4VegOut` 模式生成。
5. 近景枝叶是否达到自然写实要求？—— 部分：枝条/分枝/叶簇层次清晰可辨、无球体圆锥或贴地纸片，但叶片为硬边贴图卡片，未达到照片级写实。
6. RTS 视角下植被是否融入战场环境？—— 基本是：俯视下灌木成簇不规则、沿路缘与林缘自然过渡；开阔战场中部（OpenBattle 权重 0.42）明显稀疏。
7. GroundV9 是否完整保留？—— 是：Player 日志 `groundTex=GroundV9(R6Rework_GroundV9)`，6 层 shader 与 5 张 R7 贴图未改。
8. 性能是否满足预算？—— 部分：fps 58.6–59.7、GPU 11.7–16.06 ms 满足；DC 增加 +12～+30 有归因；纹理内存/GC Alloc BLOCKED。
9. 自动化测试是否本轮重新执行？—— 是：EditMode 399/399、PlayMode 74/74、Round4Verify 13/13、构建与 Player 三模式均为本轮新产物。
10. 战斗时序问题是否找到可复现根因？—— 否。本轮再遇 `blueSquad0=0/ordered=False`，但断言通过；根因 BLOCKED。
11. 正式工程是否完全未动？—— 是：HEAD/分支/37 行工作区与开工时一致。
12. 公开证据是否完成匿名回读与哈希验证？—— 见 `PUBLISH_AND_READBACK.json`（匿名列目录 + 逐文件 raw 回读 SHA-256 全量比对）。
