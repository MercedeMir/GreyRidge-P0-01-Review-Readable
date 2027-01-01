# GR-DEV-01-ROUND6-ART-REWORK-07-STAGE22 — 植被质量与渲染性能专项 阶段报告

- 任务：`GR-DEV-01-ROUND6-ART-REWORK-07-STAGE22`（Stage 2.2，植被质量 & 渲染性能）
- 执行主体：Doubao Work MainAgent（单一 MainAgent，无子智能体）
- 日期：2027-01-01（UTC+8）
- 开发工程 `E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`
- 开发基线 `4effed35506050efc122db5b130668d19caf8863`；本轮提交 **`0db24969e2e53b0cac0e3f21acc8c8f64a388002`**（2 文件 +27/−3）
- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame`，`wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，工作区 37 行 —— 未改动。
- 未启动 Stage 3 / R7 / Android。

## 0. 分项状态

| 项目 | 状态 | 依据 |
|---|---|---|
| 工程技术 | **PASS** | 编译 0 error；Release 构建 Succeeded；无场景/资产破坏 |
| 美术视觉 | **PARTIAL（不是 PASS）** | 树木：新增 3 种针叶树冠轮廓变体并替换全部 83 棵针叶；草簇：P006 草丛 420→760。**灌木立体簇三项形态未做**；树木仍是原有程序化 kit 轮廓微调，近景质量未达 Defilade 写实 |
| 性能 | **PARTIAL** | fps 59.36–59.63（vsync 上限）、GPU 13.33–15.85 ms（<16.67）；Triangles 2.68–4.01 M 低于 Stage 2.1 的 3.23–4.50 M；DrawCalls 193–1118（village 1131→1117.7）；SetPass 52–95.5，与 Stage 2.1（52–96.1）持平，仍略高于 Stage 2 的 90.8 |
| 自动化测试 | **PASS**（EditMode 399/399、PlayMode 74/74） | `TESTS/` |
| 真实 Player | **PARTIAL**：10/10 截图与启动正常；回归 13 项中 **12/13**，`basic_combat_damage_observed` 连续两次 FAIL（`COMBAT_ORDER blueSquad0=0 … ordered=False`，即测试脚本取不到蓝方小队，未下达攻击令） | `PLAYER_VERIFY/r4_pc_verify.json`、`r4_pc_verify_rerun.json` |
| 工程保护 | **PASS** | 正式工程 HEAD / 分支 / 37 行未变；DEV01 干净 |
| 公开证据 | 见 §7 | `PUBLISH_AND_READBACK.json` |
| Android | BLOCKED | 未授权、无设备 |

## 1. 本轮修改内容（全部为代码，未新增资产）

### 1.1 树木模型（`Assets/_Project/Scripts/Runtime/P1/P1Round6Art.cs`，`GenConiferKits` / `BuildReworkForest`）

原实现：27 层轮生枝，`rad = Lerp(2.55, 0.22, t^0.82)` 单调收缩 → RTS 俯视下轮廓近似标准圆锥。

新增 `int variant` 参数（默认 0，向后兼容），`BuildReworkForest` 以 `(i*7+3)%3` 轮换给 83 棵针叶分配：

| 变体 | 名称 | 轮廓特征 | 单棵成本变化 |
|---|---|---|---|
| 0 | 不规则云杉 | 枝长按 `0.72+0.56|sin(1.73w+0.7s)|` 忽长忽短，随机抽掉 ~11% 轮生层 | 略降 |
| 1 | 伞冠松（苏格兰松型） | 下部 42% 高度只有裸干不结枝；上部为 `sin` 钟形半径的圆伞冠，冠幅在冠层中段最宽而非基部；随机抽掉 ~22% 层 | 明显降（层数少 ~58%） |
| 2 | 宽冠残顶冷杉 | 半径叠加两个正弦扰动（更宽的基部与不规则冠幅），78% 高度以上突然收窄成残顶 | 相近 |
| — | 阔叶树（原有） | `GenBroadleafKits`，仍按索引每 5 棵约 1 棵 | 不变 |

结果（真实 Player 日志）：`TREES_REWORK trees=83 renderers=5 tris=351060`（Stage 2.1 为 443,278，**−20.8%**）。仍为 5 个合并 Renderer、共享 5 个材质，无逐树材质实例。

诚实边界：这是**生成参数/轮廓结构的重做**，不是全新雕刻级模型；近景下针叶仍是卡式枝叶，未做树皮/枝干结构升级。按要求“至少三种轮廓变体”满足，但“远景近景都不能是低模感”未达成。

### 1.2 草簇（`P1BattlefieldArt.cs` `P006_DRESSING`）

- 草甸草丛层 `clumpTarget 420 → 760`，仍写入既有的合并批次 `P006_Grass_Green / P006_Grass_Dry`（带贴图立体草丛网格 `AddP006GrassClump`，每丛约 10 tris，不投影，无碰撞）。
- 日志：`P006_DRESSING … grassClumps=760 … tris=132610`（Stage 2.1 为 420 / 129,210，**+3,400 tris**）。
- 旧 `AddTuft` 纯色三角卡草丛仍保持停用（`CLUTTER tufts=0`，日志中的 `tufts` 计的是那条旧路径），这是刻意保留：该路径正是 P0-05 判定“纸片三角”而停用的对象。
- 分布规则沿用既有：避让道路 0.30 m、基地、房屋、废墟、弹坑、占位表，只在路肩外扩带与草甸噪声片内落点 → 非全图撒点。

### 1.3 未做（如实列出）

1. **灌木立体簇**：未新增/未改造。仍为 `Bushes_Green/Frost`（10×6 网格团块）+ `P006_Shrubs_Olive/Dry`（球状灌木团）+ 叶卡批次。未实现 3 种灌木形态。
2. **植被分区规则**：未新增分区逻辑，沿用 Stage 2 的“可玩区禁树守卫 + 原有 P006 避让规则”。
3. **植被模型 LOD**：未新增；沿用既有按相机正交尺寸切换批次可见性（`GrassLodOrtho=30 / BushLodOrtho=44 / DetailLodOrtho=21.5`）。
4. **专用近景机位**：未新增相机脚本；仍为 `GRDev01Round6R4MapVerify` 的 10 个固定机位（俯视/斜视/工业区空地/村落/村屋/废墟/道路/环境综合）。本轮要求的 10 张清单里“树木近景、三种树木轮廓对比、灌木近景、灌木形态对比、草簇近景、组合、道路/建筑交界、单位同屏”**没有专门机位**，只能从既有 10 张里看 —— 列为缺口，不用其他画面冒充。

## 2. 性能专项分析

### 2.1 SetPass / DrawCalls 变化来源

| 区域 | Stage 2（V8 Lit）SP | Stage 2.1（GroundV9）SP | Stage 2.2（本轮）SP | 本轮 DC | 上轮 DC |
|---|---:|---:|---:|---:|---:|
| base_factory | 81.3 | 86.5 | 87.1 | 793.4 | 802.2 |
| village | 90.8 | 96.1 | 95.5 | 1117.7 | 1131.2 |
| ruins | 47.0 | 52.0 | 52.0 | 193.0 | 192.0 |
| vegetation_dense | 67.3 | 71.7 | 72.8 | 569.3 | 578.5 |
| battlefield_overview | 85.2 | 89.4 | 88.8 | 1083.8 | 1039.2 |

- 逐区域把 SetPass 拆开看：Stage 2→2.1 是一次性 +4~5（各区域一致），对应**地表材质从 V8 Lit 换成 GroundV9**（多贴图槽/多 Pass 的地表是唯一全屏覆盖的材质，每帧每个 Pass 都贡献一次 SetPass）；**本轮植被改动前后 SP 基本不变（同一量级波动 ±1）** → SetPass 偏高归因于 Stage 2.1 地表，而不是植被。
- 地表 GroundV9 的成本（本轮与 2.1 同构建比较）：GPU 帧时 13.33–15.85 ms，与 Stage 2 的 V8 Lit（13.79–16.05 ms）同量级、未见恶化；fps 仍被 vsync 钉在 ~59.4–59.6。未关闭任何 Stage 2.1 地表效果。
- 树木：1 个合并针叶批次族（5 Renderer / 5 材质），单棵 tris 由 5,340 降到 4,229（-20.8%）；DrawCalls 与 Renderers 属固定批次，不随棵数线性增长。
- 草簇：并入 P006 既有 2 个草批次（8 个 P006 batch 之一），增量 +3.4k tris，新增 0 Renderer / 0 DrawCall。
- 灌木：未改，无变化。
- 纹理内存 / GC Alloc：Release 下 ProfilerRecorder 仍返回 −1 → **BLOCKED**，未用估算值。
- 结论：性能 **PARTIAL** —— GPU 与三角面达标/改善，但 SetPass 仍高于 Stage 2 基线 4~5（来自 V9 地表，未消除），且 fps 受 vsync 限制不能证明余量。

## 3. 真实 Player 画面（1920×1080，`SCREENSHOTS/`，同 10 固定机位）

- `r4v_01_map_rts_topdown.png`：全图俯视 —— 针叶树出现明显三类轮廓（长锥不规则云杉、圆伞冠松、宽冠短顶），阔叶点状穿插；草甸草丛更密（760）。
- `r4v_02_map_rts_oblique.png`：斜俯视 —— 树冠高低参差，伞冠松可见裸干下段。
- 其余 8 张同 Stage 2.1 机位。
- 对照：`BEFORE_AFTER/` 放 Stage 2.1 的 01/02/09/10 预览与本轮对应预览。
- 缺口：无树木/灌木/草簇专用近景机位（见 §1.3）。

## 4. 测试与运行（真实环境）

- EditMode：**399/399 Passed**（`TESTS/editmode_results.xml`）；PlayMode：**74/74 Passed**（`TESTS/playmode_results.xml`）。
- Player 回归（`GRDev01Round4Verify`）：第一次 `pc_verify/` 12/13，`basic_combat_damage_observed=FAIL`（`blueSquad0=0 target=Red_S0_U0 dist=72.91 ordered=False`，`redTotalHp 664.88→1331.60`）；立即复跑 `pc_verify_r2/` 结果相同 12/13、同一项 FAIL（`redTotalHp 621.46→916.65`）。对照 Stage 2.1（4effed3，13/13）同一行日志为 `blueSquad0=2 target=Red_S1_U3 dist=48.30 ordered=True`。
- 失败项与本轮改动的关联**未查明**：本轮只改针叶树冠生成参数与草簇数量（均为纯视觉、无 Collider、不进入玩法读取路径），但两次复跑均失败，不能据此断言与本轮无关；如实记为回归缺口，交由独立审查定位。其余 12 项（场景、UGUI、图标、建造、生产出车、选择、队列等）均 ok。
- 地图一致性 / 寻路 / 碰撞：本轮只改树冠生成参数与草丛数量，均为纯视觉、无 Collider、不进入任何玩法读取路径；可玩区禁树守卫（`TryAddTree`）未变；建筑/道路/单位占位避让未变。
- 植被 LOD：沿用现有 `GrassLodOrtho/BushLodOrtho` 切换，`LOD_BUDGET` 行见 `MAP_AUDIT/player.log`。

## 5. 公开证据与保护

- 公开目录：`GR_DEV_01_ROUND6_ART_REWORK_07_STAGE22`（`MercedeMir/GreyRidge-P0-01-Review-Readable`，分支 `gr-dev-01-round6`）
- 结构：`REPORT/STAGE22_REPORT.md`、`SCREENSHOTS/`、`PREVIEWS/`、`BEFORE_AFTER/`、`TREE_MODELS/TREE_MODELS_NOTES.md`、`SHRUB_MODELS/SHRUB_MODELS_NOTES.md`、`GRASS_CLUSTERS/GRASS_NOTES.md`、`VEGETATION_DISTRIBUTION/DISTRIBUTION_NOTES.md`、`PERF/`、`TESTS/`、`BUILD/`、`PLAYER_VERIFY/`、`PROTECTION/`、`GIT/`、`MANIFEST.json`、`sha256sums.txt`
- 匿名回读 / SHA-256：`PUBLISH_AND_READBACK.json`。
- 保护：正式工程 HEAD / 分支 / 37 行未变；DEV01 提交 `0db2496` 后工作区干净。

