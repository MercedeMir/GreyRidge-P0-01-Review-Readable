# GR-DEV-01-R6-ART-REWORK-05 — 阶段 1：正式地图资产盘点 / 旧资产分类 / 地形与视觉问题定位

执行主体：Doubao Work MainAgent（无子智能体）。工程：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`（`dev/gr-dev-01-production`，HEAD `3df71284703287c85ae0f9aef3fe2a4abd6feac5`，clean）。正式工程只读未动（HEAD `90dde407…0012`，`wp/integrate-v035`，37 行）。
数据来源：① 2026-12-31 真实 Windows Player 运行日志（`out\round6_art_rework04_validation\pc_map_verify\player_map.log`、`pc_verify\player.log`）；② DEV01 运行时源码静态阅读（P1BattlefieldArt / P1BattlefieldMap / P1EnvArt / P1Round6Art / P1Rework04 / P1Base / P1BaseArt）；③ 玩家审计 JSON（`r4v_map_verify.json`）。

---

## 1. 正式地图美术由哪些运行时生成器构成（全部为运行时代码生成，场景 01_GreyboxBattle 本身无美术对象）

| 系统 | 源码 | 启动日志（真实 Player） | 规模 |
|---|---|---|---|
| 地形/地表主网格 | `P1BattlefieldArt.cs`（`TerrainHeight` L148，`GROUND_DRESSED` L810） | `GROUND_DRESSED terrain=smoothP006_1m_plateaus_craterVisual renderers=1 hiddenTiles=96 verts=44585 tris=88320 terrainShadow=On_PC groundTex=Tex_P1GroundPBR_Base_V8` | 1 renderer / 88,320 tris；地面贴图 `Tex_P1GroundPBR_Base_V8.png`（6.0 MB，PNG）+ `Tex_P1GroundSplat_V2.png`（4.3 MB）；另有 96 个被禁用的旧地块子物体 |
| 树木 | `P1BattlefieldArt.cs`（`BuildTreeLayout` L68、`TREES_REWORK`） | `TREES_REWORK trees=76 renderers=5 tris=404130 mode=merged_pbr_rework` | **76 棵** / 5 个合并 renderer / 404,130 tris |
| 灌木、草丛、石块、弹坑、道具 | `P1BattlefieldArt.cs` | `BATTLEFIELD_ART renderers=186 trees=76 windExcludedRenderers=0 ruins=4 rocks=64 craters=0 terrain=baked splat=bakedV2 groundPbr=cc0_3layer bushes=285 tufts=420 props=33` | bushes 285、tufts 420、rocks 64、props 33、craters 0 |
| 道路 / 地图结构 | `P1BattlefieldMap.cs`（`BuildRoads` L530 等） | `BATTLEFIELD_MAP renderers=28 structures=38 buildings=8 roads=1 highlands=2 maxhill=2.6 groundMap=V5 craters=lowRelief+scorch` | 道路 1 组三条（Main 5.4 m，Ring/Vertical 4.2 m，定义见 `P1EnvArt.cs:17` 注释）；高地 2；最大高差 2.6 m |
| 村落 | `P1BattlefieldMap.cs` L869–873：**旧盒式民居生成已被注释停用**；`P1Round6Art.BuildMapHouses` → `P1Rework04.BuildMapHouses` | `[R4_MAP] houses_prefab=6 prefab=HouseR3`；`P006_SETTLEMENT houses=8 pathSegments=40 courtyardWalls=8 fencesOrWalls=8 firewoodStacks=8 leanTos=2 addedBoxes=106` | **正式地图当前实际只有 6 栋 HouseR3 预制体**（站点 (80,9.5)(100,9)(30,71)(52,72)(80,71)(104,71.5)，缩放 0.50–0.61）；另有大院墙 8、栅栏/矮墙 8、柴堆 8、披棚 2（共 106 个盒体）。`houses=8` 是旧统计常量，不代表现存 8 栋旧民居 |
| 废墟 | `P1Round6Art.BuildMapRuins` → `P1Rework04.BuildMapRuins` | `[R4_MAP] ruins_prefab=4 prefab=RuinR3`；`R5_RUINS rework=1 sites=4` | 4 处 RuinR3 预制体，缩放 1.14–1.43 |
| 环境细节 | `P1EnvArt.cs` | `ENV_ART renderers=6 tris=3800 ruts=200 mud=13 puddles=16 grass=391 props=32 shoulder=101 ditch=53 soil=29`；`ENV_ART_BUILT shoulders=0 ditches=0 soils=0 puddles=0 (P0-05: V4 ground handles shoulders/scorch)` | 车辙 200、泥 13、水洼 16、草簇 391、道路附属 101/53/29 实际被抑制（0） |
| 掩体/装饰（迟到旧装饰来源） | `P1CoverDecor.cs` | — | 运行时按需生成 `Covers`（`LowWall_*`、`Sandbag_*`、`Trench_*`）等 |
| 基地建筑 | `P1Base.cs` / `P1BaseArt.cs` | 启动仅 3 栋：Blue_HQ、Red_HQ、Red_FOB（M_Bld PBR 材质）；装甲工厂/炮兵厂/研究中心由建造流程产生（装甲工厂 → FactoryR3） | — |

## 2. 旧资产 / 遗留代码分类

| 类别 | 对象 | 所属系统 | 现状 | 处理方案（本轮及后续） |
|---|---|---|---|---|
| 正式游戏资产 | HouseR3 ×6、RuinR3 ×4、FactoryR3（建造） | 运行时 P1Rework04 / P1Base | 已在真实地图生效 | 保留；改进走资产/生成参数 |
| 正式玩法逻辑 | Covers（`LowWall_*` 等）、`Units`、`Objective_B`、`VfxPuffs` 的 Renderer | P1CoverDecor / 战斗 / VFX | 按玩法状态启用/禁用；玩家普查 disabled=75，全部属此类 | **不得改动** |
| 历史地形 | 96 个被禁用的旧地块子物体（`ground.childCount`，`hiddenTiles=96`） | P1BattlefieldArt | 运行时禁用（平滑地形替代 baked 地块） | 属旧地形遗留，需在阶段 2 评估移除或改造；本轮未动 |
| 旧盒式村屋 | `P1BattlefieldMap.BuildHouseStone`（已停用的代码路径） | 地图 | 生成调用已注释，方法体仍在 | 阶段 3 评估删除或改造 |
| Editor 展示工具 | `P1GoldSampleR2.BuildR3` / `HideLegacyVisualsR3` / `R3SweepLegacy`（`P1GoldSampleR2R3.cs`）、`P1GoldSampleR2*.cs` | 仅 `GRDev01R6Rework03Capture.cs` 调用 | 游戏运行路径不调用（已核实） | 阶段 4 审计依赖后隔离到 Editor-only 程序集或删除；需保证 `GRDev01R6Rework03Verify` 等检查不依赖 |
| 531 / 267 隐藏清单 | ART-REWORK-03 capture 时统计的 517 mapArt + 14 factory shell + 267 late | 展示工具运行期现象 | 不是正式地图的对象 | 随展示工具隔离一并归档 |

## 3. 视觉问题定位（对照 ART-REWORK-04-VALIDATION-01 的真实 Player 画面 r4v_01…10）

1. **地表均质**：主地面是一张 `Tex_P1GroundPBR_Base_V8` 贴图 + splat V2（baked）；`ENV_ART_BUILT` 显示 shoulder/ditch/soil 细节已全部被抑制（0），只剩车辙/泥/水洼/草簇细节物件。草地大片单一绿色，缺少裸土/砾石/林下过渡。
2. **地形起伏小**：最大高差 2.6 m，仅 2 处高地；废墟区域 site y 0.53–0.66 m，其余地表基本平面。弹坑 `craters=0`（"lowRelief+scorch" 仅贴图/低浮雕）。
3. **植被稀疏**：全图仅 76 棵树（5 个合并 mesh）+ 285 灌木 + 420 草簇，树形为单层锥体合并 PBR；村落地块几乎无树。
4. **道路为直带状**：道路由贴图带 + 200 条车辙/泥贴片叠加，路肩/沟渠被抑制（0），缺碎石与侵蚀过渡。
5. **村落过小**：仅 6 栋 HouseR3 + 少量院墙/柴堆/披棚；无附属建筑群、无院落完整感，站间距 13–24 m 使聚落零散。
6. **工业区**：初始地图无 FactoryR3（由建造产生），因此工业区整体环境（堆场/装卸区/管线/车辆活动）在正式地图中不存在；ART-REWORK-04 也已缺 FactoryR3 近景。
7. **废墟**：4 处 RuinR3 为独立预制体，周边无翻土/烧蚀/弹坑环境（craters=0），废墟像孤立模型。
8. **植被/地表/道路贴合**：草簇 391、灌木 285 能看到的密度偏低（r4v_10 可见）。

## 4. 阶段 1 结论

- 正式地图美术＝「1 张地形网格(88K tris) + 少量合并树木/灌木 + 贴图带道路 + 6 栋 HouseR3 + 4 处 RuinR3 + 基地建筑」，全部由运行时 C# 代码生成（`P1BattlefieldArt.cs` 171 KB、`P1BattlefieldMap.cs` 88 KB、`P1EnvArt.cs` 72 KB、`P1Round6Art.cs` 131 KB 是主要战场）。
- 阶段 2–6（地形/道路/植被改造、村落与工业区重构、废墟环境、性能预算与回归、Player 取证发布）**本轮未开始**。
