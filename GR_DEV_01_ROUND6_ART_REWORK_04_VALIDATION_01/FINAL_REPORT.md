# GR-DEV-01-R6-ART-REWORK-04-VALIDATION-01 — 最终报告

**任务**：ART-REWORK-04 集成验证与缺陷闭环（证明 FactoryR3 / HouseR3 / RuinR3 预制体正确进入正式地图并保持原有功能）
**执行主体**：Doubao Work MainAgent（未创建任何子智能体）
**执行时间**：2026-12-31（UTC+8）
**工程**：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`
**基线提交**：`3dbeb0902cf250bbf4e6eade58c80aad4778eebe`（ART-REWORK-04 资产化 + 三处接入）
**最终状态（Agent 自检，非 ChatGPT 审查结论）**：**PARTIAL**

---

## 1. 结论摘要

| 验证项 | 结果 | 证据 |
|---|---|---|
| EditMode 套件 | **399 / 399 通过**（首跑） | `TESTS/editmode_results.xml` |
| PlayMode 套件 | **74 / 74 通过**（首跑，无失败、无挂起） | `TESTS/playmode_results.xml`、`TESTS/playmode.log` |
| Windows Release 构建 | **成功**（errors=0，93.4 s；加入验证钩子后重建 37.1 s） | `BUILD/pc_build_record.json`、`pc_build.log`、`pc_build2.log` |
| Windows Player 真实启动 · 既有回归 | **13 / 13 检查通过**（allOk=true，0 异常） | `PLAYER_VERIFY/r4_pc_verify.json`、`player.log` |
| 正式地图资产审计（真实 Player） | HouseR3 ×6、RuinR3 ×4 全部为 Prefab 实例；FactoryR3 在真实玩家内完成建造并投产 | `MAP_AUDIT/r4v_map_verify.json`、`PLAYER_VERIFY/player.log` |
| 旧 Renderer 隐藏机制 | 隐藏脚本**不在游戏运行路径中**（仅编辑器捕获入口调用）；游戏启动时的 75 个禁用 Renderer 均为既有战术/目标/VFX 逻辑，与 R3 隐藏清单无关 | 见 `AUDIT/LEGACY_HIDING_AUDIT.md` |
| 正式地图真实玩家画面 | 10 张（1920×1080，真实 P1CameraRig）+ 测试流程 6 张 | `SCREENSHOTS/`、`PLAYER_VERIFY/pc_r4_*.png` |
| 五区域性能实测（真实 Player） | 59.4–59.6 fps，tris 3.40–4.66 M，DC 196–1127，SP 47–90 | `PERF/` |
| Android | **BLOCKED**（无设备） | — |
| 旧资产彻底替换 / 交付清单清零 | **未完成**（见 §6） | — |

---

## 2. 第一阶段：PlayMode（首跑通过，无需修复）

- 命令：`Unity.exe -batchmode -projectPath <DEV01> -runTests -testPlatform PlayMode -testResults playmode_results.xml -logFile playmode.log`
- 结果：`result=Passed total=74 passed=74 failed=0 skipped=0`，单次运行完成，**无挂起、无重试**。
- 原始 XML 与完整日志随包发布；本轮未修改任何测试、断言或预期值。
- EditMode（含上一轮固化）：399/399 通过。

## 3. 第二阶段：Windows Release 构建与真实玩家验证

### 3.1 构建
- `GRDev01Round6Build.Run -grr6build pc`：`result=Succeeded errors=0 warnings=34 bytes=1023658916 sec=93.4`（加入验证钩子后重建：warnings=40，37.1 s）。
- 产物：`Builds/Round6/PC/GreyRidgeFrontline_R6_Win64.exe`（sha256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`；exe 为 Unity 启动壳，与上轮一致属正常；游戏逻辑位于 `GreyRidgeFrontline_R6_Win64_Data/Managed`，重建时间 08:56 / 09:02）。

### 3.2 真实玩家运行 A：既有回归流程 `GRDev01Round4Verify`（真实地图 01_GreyboxBattle，1920×1080 独占全屏）
- `allOk=true`，13/13：
  `scene_loaded` · `ugui_active_default` · `icon_set_14_required` · `pc_ui_default_without_p1ugui_arg` · **`armor_factory_built`(Blue_ArmorFactory state=2)** · **`armor_r53_variant`(variant=R5_3)** · `old_capture_spot_blocked` · `ui_select_squad` · `ui_select_armor_factory` · `ui_production_panel_open` · `ui_queue_tank`(queue=1 head=101 supply 1230→1080) · **`production_tank_rolled_out`(producedTanks 0→1)** · `basic_combat_damage_observed`(redHp 480→475.46)。
- `player.log` 0 条 Exception。
- 玩家日志中本轮接线证据：
  - `[R4_MAP] houses_prefab=6 prefab=HouseR3`
  - `[R4_MAP] ruins_prefab=4 prefab=RuinR3`
  - `[P1BaseArt] BASE_ART_BLD name=Blue_ArmorFactory kind=ArmorFactory groups=0 detailTris=0 dmgChunks=0/0 dmgTris=0 siteTris=224 piles=4 rubbleChunks=7 rubbleTris=98 model=fbx`
  - `[P1BaseArt] BLD_REMAP team=0 sub=R5_3/V14/ slots=0 pbr=0 fallback=0`（M4_* 固化材质未被重映射覆盖；旧程序化 Detail 层被跳过）
- 画面：`pc_r4_03_multi_building.png` 可见已建成的蓝方装甲工厂（FactoryR3：锯齿轮屋面厂房 + 烟囱/筒仓/储罐体量）与生产面板；`pc_r4_04/05` 为生产队列与坦克下线后画面。

### 3.3 真实玩家运行 B：`GRDev01Round6R4MapVerify`（不改场景、不放置、不隐藏，仅审计正常启动后的地图）
- **HouseR3**：`R6_MapHouses` 子物体 6/6，全部 14 renderer / 9,216 tris / 14 个 `M4_*` 材质 / 0 空材质；局部缩放 0.50–0.61；包围盒底 −0.23‥−0.28 m（略入土、无悬浮），顶 3.72–4.55 m；偏航 171°–355°。
- **RuinR3**：`R6_MapRuins` 子物体 4/4，全部 11 renderer / 15,734 tris / 11 个 `M4_*` 材质 / 0 空材质；缩放 1.14–1.43；站位于地面高度（0.53–0.66 m），包围盒底 0.23–0.39 m（贴合、无悬浮）。
- **FactoryR3**：初始地图启动时仅有 3 栋建筑（Blue_HQ / Red_HQ / Red_FOB，均为既有 M_Bld PBR 模型，不受本轮影响）；装甲工厂由正常建造流程建出后即为 FactoryR3（见 3.2）。
- **遗留节点**：`R6V14_R6Structure`、`R63_R6Structure`、`R6_MapHouse_proc`、`R6_SHOWCASE_ZONE`、`LegacyVillage`、`OldVillageHouses` 全部 absent。
- **Renderer 普查**：total=607 / enabled=532 / disabled=75（均为 active 对象上被游戏逻辑关闭的 `LowWall_*<Covers>`、`Cube<Objective_B>`、`Red_*<Units>`、`Puff_Smoke_*<VfxPuffs>`、`Trench_*<Covers>` 等），**没有任何 531/267 规模的 R3 隐藏痕迹**。

## 4. 第三阶段：旧资产隐藏机制审计（摘要，全文见 `AUDIT/LEGACY_HIDING_AUDIT.md`）

- 调用链（全仓 grep）：
  - `HideLegacyVisualsR3`：private，仅在 `P1GoldSampleR2.BuildR3`（L448）内调用。
  - `BuildR3` 唯一调用者：`Assets/Editor/VisualProduction/GRDev01R6Rework03Capture.cs:335`（编辑器截屏入口，需 `-grr6rw3cap` 参数）。
  - `R3SweepLegacy`：唯一调用者 `GRDev01R6Rework03Capture.cs:454`（每张截图前）；`GRDev01R6Rework03Verify.cs:233` 仅反射检查其存在性。
  - **游戏运行路径（P1BattleManager / P1Base / P1Round6Art / P1BaseArt）不调用以上任何函数**；真实玩家日志中 `[R3_GOLD]`、`LATE_LEGACY_HIDDEN` 均未出现。
- 结论：正式地图**不依赖**全局隐藏脚本即可正确显示（HouseR3/RuinR3 由 Prefab 直接实例化，旧程序化生成路径不被执行；FactoryR3 由 `P1Base` 直接实例化，旧 `ArmorFactory_R5_3` 预制体根本不加载）。
- 未完成部分：`P1GoldSampleR2R3.cs` 中的隐藏/清扫代码本身仍在工程里（属于 ART-REWORK-03 的展示区工具，未被本轮游戏路径调用）；531 / 267 的原始清单仅存在于 R3 发布的 capture 指标中，本轮未逐项拆解为“所属对象/用途/处理方式”的 531 行审计表。**如实列为未完成**。

## 5. 第四阶段：正式地图真实玩家画面（1920×1080，P1CameraRig 正交相机，euler 55/45，dist 65）

| 文件 | 内容 | focus (x,z) | orthoSize |
|---|---|---|---|
| r4v_01_map_rts_topdown.png | RTS 全图俯视 | 60, 40 | 55 |
| r4v_02_map_rts_oblique.png | RTS 斜俯视全图 | 60, 40 | 38 |
| r4v_03_industrial_area.png | 基地/工业区整体 | 34.75, 65.5 | 24 |
| r4v_04_factory_close.png | 该机位近景（**初始地图该处无装甲工厂，画面为基地施工区，不含 FactoryR3**） | 34.75, 65.5 | 11 |
| r4v_05_factory_gameplay_dist.png | 游戏视距（同上，**不含 FactoryR3**） | 34.75, 65.5 | 20 |
| r4v_06_village_overall.png | 村落整体 | 67, 40 | 30 |
| r4v_07_house_close.png | HouseR3 近景（站点 0） | 第一栋民居 | 10 |
| r4v_08_ruin_close.png | RuinR3 近景（站点 0） | 第一处废墟 | 10 |
| r4v_09_road_industrial.png | 道路与基地衔接 | 28.75, 57.5 | 16 |
| r4v_10_battlefield_environment.png | 植被/道路/地形/建筑综合战场环境 | 56, 34 | 26 |

- 以上 10 张均为真实 Windows Player 的正式地图正面渲染；**未使用展示岛、未覆盖相机/后处理/材质**。
- FactoryR3 的真实玩家画面来自 `PLAYER_VERIFY/pc_r4_03_multi_building.png`、`pc_r4_04_production_queue.png`、`pc_r4_05_tank_produced.png`（正常建造流程建出，非初始存在）。
- **缺口**：因初始地图无 FactoryR3，r4v_04 / r4v_05 两张“工厂近景 / 工厂游戏视距”实为空的基地施工区，不能作为 FactoryR3 证据。FactoryR3 目前只有游戏视距的中景（pc_r4_03/04/05），**缺少“FactoryR3 近景”**。如实列为未完成。

## 6. 第五阶段：五区域真实玩家性能（ProfilerRecorder + FrameTimingManager，各 8 s，空闲正式地图）

| 区域 | FPS | 平均帧(ms) | MainThread(ms) | CPU Frame(ms) | GPU Frame(ms) | Draw Calls | SetPass | Triangles | Active Renderers | 分配峰值(MB) |
|---|---|---|---|---|---|---|---|---|---|---|
| base_factory | 59.64 | 16.77 | 16.77 | 16.78 | 15.97 | 806.6 | 82.4 | 4,261,323 | 541 | 394.2 MB |
| village | 59.64 | 16.77 | 16.77 | 16.77 | 15.84 | 1126.6 | 90.0 | 4,607,490 | 530 | 394.7 MB |
| ruins | 59.64 | 16.77 | 16.77 | 16.78 | 13.15 | 196.0 | 47.0 | 3,400,033 | 528 | 394.5 MB |
| vegetation_dense | 59.43 | 16.83 | 16.82 | 16.83 | 15.01 | 583.5 | 67.1 | 4,119,302 | 558 | 395.3 MB |
| battlefield_overview | 59.51 | 16.80 | 16.81 | 16.81 | 15.70 | 1094.1 | 85.0 | 4,661,909 | 547 | 396.3 MB |

- “base_factory”窗口的机位为初始地图的基地施工区（该处无 FactoryR3），其余区域为真实地图对应位置。战斗/持续战斗帧时间沿用同一次玩家运行的 `PLAYER_VERIFY/perf_raw_combat.csv`、`perf_raw_sustained_combat.csv`（R4Verify 流程，含坦克生产与交战）。
- Texture Memory 与 GC Allocated In Frame 的 ProfilerRecorder 在 Release（非 Development）构建中返回 −1，**未取得实测显存**；本文不使用资源文件大小代替运行时显存。
- 判定：贴近垂直同步 60 fps 上限（GPU 帧时 13.2–16.0 ms），**不能据此宣称存在充足性能余量**；约 3.4–4.66 M 三角形、Draw Call 峰值 1127（村落视距）是后续优化对象。本轮未做任何降面/删资产/降压贴图。
- 静态估算（4.5 M tris / 2.07 GB 贴图）为 ART-REWORK-03 的展示区数据；本轮未建立 LOD/压缩/Instancing 的新预算闭环——**未完成**。

## 7. 缺陷与问题归属

| 问题 | 归属 | 说明 |
|---|---|---|
| 无 | 本轮修改引入 | PlayMode、EditMode、构建、玩家回归 13/13 全部首跑通过；0 异常 |
| 初始地图无装甲工厂 | 历史（地图设计） | 装甲工厂本就由建造流程产生，不是本轮回归 |
| 村落中多数民居仍为既有程序化建筑 | 历史 | 本轮只替换了 `R6_MapHouses` 6 个站点（HouseR3）与 4 处废墟（RuinR3）；`P1BattlefieldMap` 其余村庄建筑未改动 |
| `r4v_04/05` 机位无 FactoryR3 | 本轮验证脚本机位选择 | 未能在真实玩家内为 FactoryR3 取得近景；功能与中景已验证 |
| RuinR3 缩放 1.14–1.43（包围盒最大 23 m） | 本轮引入（调用参数沿用 R6 站点缩放公式） | 视觉可接受度需独立审查；未见悬浮/穿插 |
| `P1GoldSampleR2R3.cs` 隐藏逻辑与 531/267 逐项清单未拆解 | 历史（ART-REWORK-03） | 游戏路径未调用，未删除 |
| 2.07 GB 贴图 / LOD / 压缩预算未闭环 | 历史 | 未完成 |
| Android | — | BLOCKED（无设备） |

## 8. 正式工程保护

- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame`：HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，分支 `wp/integrate-v035`，`git status --short` 37 行（与基线一致）。本轮未对正式工程执行任何写操作。详见 `PROTECTION/formal_protection.json`。

## 9. 状态判定

**PARTIAL**：核心集成（三 Prefab 进入正式地图、工厂生产流程、EditMode/PlayMode、Windows Release 构建、真实玩家运行、五区域性能、10 张真实画面）已验证通过；但存在明确未完成项：FactoryR3 近景缺失（r4v_04/05 机位为空地）、531/267 旧隐藏清单未逐项拆解、贴图/LOD 性能预算未闭环、Android BLOCKED。未自签任何 ChatGPT 级 PASS。
