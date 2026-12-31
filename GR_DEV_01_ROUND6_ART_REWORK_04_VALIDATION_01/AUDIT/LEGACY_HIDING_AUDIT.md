# 旧资产隐藏机制审计（ART-REWORK-04-VALIDATION-01）

## 1. 调用链（全仓 C# 搜索：`HideLegacyVisualsR3` / `R3SweepLegacy` / `BuildR3(` / `R3LateLegacyHidden`）

| 符号 | 定义位置 | 可见性 | 调用者 |
|---|---|---|---|
| `HideLegacyVisualsR3(Transform zone, Transform factoryRoot)` | `Assets/_Project/Scripts/Runtime/P1/P1GoldSampleR2R3.cs:202` | private | 仅 `P1GoldSampleR2.BuildR3`（同文件 L448） |
| `R3SweepLegacy(Transform zone)` | `P1GoldSampleR2R3.cs:246` | public static | 仅 `Assets/Editor/VisualProduction/GRDev01R6Rework03Capture.cs:454`（每张截图前）；`GRDev01R6Rework03Verify.cs:233` 仅反射检查方法存在 |
| `BuildR3(P1BattleManager, Transform)` | `P1GoldSampleR2R3.cs:432` | public static | 仅 `GRDev01R6Rework03Capture.cs:335`（编辑器截屏入口，需 `-grr6rw3cap` 启动参数） |

**游戏运行路径（P1BattleManager / P1Base / P1BaseArt / P1Round6Art / P1BattlefieldArt / P1CoverDecor）中不存在对上述任一函数的调用。**
真实 Windows Player 日志（`PLAYER_VERIFY/player.log`、`MAP_AUDIT/player_map.log`）中没有 `[R3_GOLD]`、`LATE_LEGACY_HIDDEN` 行。

## 2. 旧资产在正式地图中的实际处理方式（ART-REWORK-04 接入）

| 旧对象 | 类别 | 处理方式 | 证据 |
|---|---|---|---|
| 6 处旧程序化村屋（`P1Round6Art.BuildHouseSample` 生成体） | 建筑视觉 | 不再生成：`P1Round6Art.BuildMapHouses` 入口先调用 `P1Rework04.BuildMapHouses`，命中 Prefab 即 return | 玩家日志 `[R4_MAP] houses_prefab=6 prefab=HouseR3`；无 `[R6_MAP] houses_rework=` |
| 4 处旧程序化废墟（`BuildRuinSample` 生成体） | 建筑视觉 | 不再生成：`BuildMapRuins` 同上 | `[R4_MAP] ruins_prefab=4 prefab=RuinR3` |
| 旧装甲工厂建成态视觉：`P1Buildings/R5_3/ArmorFactory_R5_3` 预制体 + `P1R53R5Detail` + `P1R6R53Refine`（R63 结构层） | 建筑视觉 | 不实例化：`P1Base` 先取 `Rework04/Prefabs/FactoryR3`，命中则跳过旧加载链与两层 Attach | 玩家日志 `BASE_ART_BLD name=Blue_ArmorFactory ... groups=0 detailTris=0 ... model=fbx`；`LEGACY_NODE R63_R6Structure=absent` |
| 建筑占地/碰撞/生产接口/变体标签 `modelVariant=R5_3` | 功能 | 未改动 | `PLAYER_VERIFY/r4_pc_verify.json`：armor_factory_built、armor_r53_variant、production_tank_rolled_out 等 13/13 通过 |
| 单位、Covers、Objective、VfxPuffs 的 Renderer | 功能/战术 | 既有游戏逻辑按状态禁用（与本轮无关，未改动、未误删） | `MAP_AUDIT/r4v_map_verify.log` RENDERER_CENSUS：total=607 enabled=532 disabled=75，名单为 `LowWall_*<Covers>`、`Cube<Objective_B>`、`Red_*<Units>`、`Puff_Smoke_*<VfxPuffs>`、`Trench_*<Covers>` |
| `P1GoldSampleR2R3.cs` 的隐藏/清扫代码 | 展示区工具 | 保留在工程中、游戏不调用；**未删除、未拆解 531/267 逐项清单** | 列为未完成 |

## 3. 未完成

- ART-REWORK-03 展示区的 531（`R3LegacyMapHidden=517` + `R3LegacyFactoryShellHidden=14`）与 267（`R3LateLegacyHidden`）**逐项清单**（所属对象、用途、处理方式）未产出；相关清单数据仍只在 R3 发布的 capture 指标里。
- 对应的运行时隐藏函数未移除（若移除需另做一次回归）；本轮只证明游戏路径不依赖它们。
