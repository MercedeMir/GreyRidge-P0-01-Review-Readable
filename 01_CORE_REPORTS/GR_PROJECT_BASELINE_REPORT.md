# GR-PROJECT-BASELINE-01 灰脊战线工程只读基线报告

| 项目 | 内容 |
|---|---|
| 任务编号 | GR-PROJECT-BASELINE-01 |
| 上级执行令 | GR-AUTONOMOUS-DEVELOPMENT-01《灰脊战线：持续自主开发与 ChatGPT 闭环协作总执行令》 |
| 执行节点 | Doubao Work / MainAgent（Windows 本地桌面环境） |
| 盘点对象 | `E:\Game_AI_Agent\GreyRidgeGame`（正式 Unity 工程） |
| 治理/主项目目录 | `E:\Game_AI_Agent\GreyRidge` |
| 开始时间 | 2026-12-27（UTC+8，只读盘点启动） |
| 报告生成时间 | 2026-12-27 10:46:43 +08:00 |
| 本轮性质 | **只读盘点**：不启动 Unity，不构建，不重跑测试，不修改正式工程，不提交代码，不启动美术返工 |
| 总体结论 | 当前工程是一个**可运行的单地图、单模式、蓝红镜像 RTS 灰盒原型（P1+ 扩展）**，不是完整、可交付的商业品质 RTS。核心步兵/装甲/反装甲/野战炮战斗、基础建设经济、部分生产与科技、基础红方 AI、主菜单/暂停/结算与基础触屏 UI 已有代码和证据；多地图、战役、完整阵营与内容、完整 AI、音效音乐、存档、完整 UI、双平台正式发布和真机验证等仍未完成。 |

> 本报告只陈述只读盘点观察到的事实，并明确区分“既有历史证据”和“本轮重新验证”。本轮没有重新执行 Unity 测试或构建；所有测试/构建结论均标注为既有证据，不冒充本轮实测。

---

## 1. 本轮执行边界与正式工程保护

### 1.1 实际执行的只读检查

- 使用 PowerShell `git` 只读检查正式工程当前分支、HEAD、工作区状态和近期提交。
- 使用 PowerShell 只读统计 `Assets`、`Docs`、`Builds`、`BuildConfig` 文件与目录；使用 Select-String/Grep/Read 核对运行时脚本、测试 XML、既有验收/构建报告。
- 核对关键构建产物、测试 XML、视觉审图材料包的磁盘大小与 SHA-256。
- 本轮未启动 Unity Editor、Blender 或桌面 GUI；未构建；未重新运行 EditMode/PlayMode；未修改正式工程任何文件；未执行 Git 提交、Push、Merge 或分支操作。
- 写入的文件仅为本报告与配套路线图，位于主项目目录 `E:\Game_AI_Agent\GreyRidge`：
  - `GR_PROJECT_BASELINE_REPORT.md`（本文件）
  - `GR_GAME_DELIVERY_ROADMAP.md`

### 1.2 正式工程保护检查结果

| 项目 | 结果 |
|---|---|
| 正式工程路径 | `E:\Game_AI_Agent\GreyRidgeGame` |
| 当前分支 | `wp/integrate-v035` |
| 当前 HEAD | `c5ff493b99dd882b4b13234d3d3be43db062576b` |
| `git status --short` 条数 | 25 条（2 个 `M`：`Assets/Settings/Mobile_RPAsset.asset`、`Assets/Settings/PC_RPAsset.asset`；其余为 V14/V15 既有未跟踪项） |
| 与 `Docs/Evidence/VISUAL_15B_CLOSEOUT/logs/git/status_before.txt` 差异 | **0 条**（普通 short 模式比对） |
| `PC_RPAsset.asset` SHA-256 | `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` |
| `Mobile_RPAsset.asset` SHA-256 | `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6` |
| 本轮正式工程改动 | **0 个文件**；无新增正式资产，无 Git 提交，无 Push/Merge |
| 主项目目录 | `E:\Game_AI_Agent\GreyRidge` 为独立 Git 仓库（分支 `main`，HEAD `3545409`）；本轮只新增上述两份报告文件，未提交 |

**保护结论：通过。** 正式工程工作区与既有保护基线一致，受保护的 RPAsset 哈希未变化。

---

## 2. 工程结构与技术基线

### 2.1 版本与平台配置

| 项目 | 当前值 | 来源 |
|---|---|---|
| Unity 版本 | Unity **6000.7.0f1**（revision `ea2b73bb28cf`） | `ProjectSettings/ProjectVersion.txt` |
| 渲染管线 | URP `com.unity.render-pipelines.universal 17.7.0` | `Packages/manifest.json` |
| 输入/UI/测试包 | Input System `6.7.0`；UGUI `2.7.0`；Test Framework `1.9.0`；TextMeshPro `5.0.0` | `Packages/manifest.json` |
| 产品名 / 公司 | 灰脊战线 / GreyRidge | `ProjectSettings/ProjectSettings.asset` |
| Android 包名 | `com.greyridge.frontline` | 既有构建报告与工程设置 |
| 屏幕方向 | 横屏固定：默认横屏（`defaultScreenOrientation: 4`），自动旋转仅允许 LandscapeLeft / LandscapeRight；禁止竖屏 | `ProjectSettings/ProjectSettings.asset` |
| Android SDK | minSdk **29**，targetSdk **36** | `ProjectSettings/ProjectSettings.asset`、Android 构建报告 |
| 输入处理 | Input System + 旧输入 API 兼容（`activeInputHandler: 2`） | `ProjectSettings/ProjectSettings.asset` |
| 现有 README 状态 | 仍写“阶段：G0 空项目与构建链验证”，与实际 P1+ 原型严重不符 | `README.md` |

### 2.2 目录与文件规模（只读统计）

| 目录 | 文件数 | 观察 |
|---|---:|---|
| `Assets/_Project` | 252 | 80 个 `.cs`、4 个 `.unity`、2 个 `.prefab`、5 个 `.asset`、12 个 `.png`、2 个 `.mat` |
| `Assets/GreyRidge` | 1,094 | 主要为 `Art`；12 个 `.unity`、1 个 `.prefab`、20 个 `.fbx`、348 个 `.png`、117 个 `.mat` |
| `Assets/Editor` | 8 | 3 个 `.cs` |
| `Assets/Scenes` | 2 | 模板/遗留场景 |
| `Assets/Tests` | 120 | 55 个 `.cs`（EditMode + PlayMode） |
| `Assets/Art_LookDev` | 130 | 视觉 LookDev 场景/材质 |
| `Assets/Settings` | 14 | URP PC/Mobile 等设置资产 |

`Assets` 下共 **18 个 `.unity` 场景**；`ProjectSettings/EditorBuildSettings.asset` 仅启用两个场景：

1. `Assets/_Project/Scenes/00_MainMenu.unity`
2. `Assets/_Project/Scenes/01_GreyboxBattle.unity`

其余 16 个场景为 Boot、ARTProbe、LookDev、Visual Audit（ArmorFactory/ArtilleryFactory/ResearchCenter 蓝红审计）及旧 Sample 场景，**不是正式可玩关卡**。正式游戏目前只有一张灰盒战斗场景，没有多地图、战役或关卡选择场景。

### 2.3 运行时脚本架构

运行时核心位于 `Assets/_Project/Scripts/Runtime/P1`，命名空间 `GreyRidge.P1`；另外有 `Runtime/QA` 的 closeout 验证脚本与若干自检/诊断脚本。

| 文件 | 行数 | 作用 |
|---|---:|---|
| `P1BattleManager.cs` | 12,097 | 单场景战斗主控、HUD/OnGUI、输入、胜负、基地/生产/科技入口、大量 `#if GREYRIDGE_P1_SELFTEST` 自检代码 |
| `P1Base.cs` | 1,910 | 基地建筑、工程/卡车、经济/后勤、生产队列、科技、红方基地 AI、HUD 文本 |
| `P1Unit.cs` | 1,705 | 步枪兵单位状态、掩体、视线、压制、射击、伤害、寻路跟随 |
| `P1Tank.cs` | 1,125 | 主战坦克、装甲战斗、目标选择、弹道、爆炸溅射及单位列表管理 |
| `P1Artillery.cs` | 519 | 野战炮状态机、炮击任务、弹道与范围伤害 |
| `P1AntiArmor.cs` | 388 | 反装甲步兵班、火箭弹与对步/对装甲伤害 |
| `P1EnemyAI.cs` | 734 | 蓝/红步兵小队基础 AI |
| `P1BaseArt.cs` | 856 | 建筑模型与 PBR 材质接入 |
| `P1BattlefieldArt.cs` | 1,670 | 战场地形/掩体/植被/场景装饰 |
| `P1EnvArt.cs` | 1,005 | 环境视觉 |
| `P1CombatFeedback.cs` | 952 | 程序化音效/反馈/表现 |
| `P1CombatVfx.cs` | 884 | 战斗特效与三档质量 |
| `P1UnitVisuals.cs` | 383 | 步兵蒙皮模型与动画状态切换 |
| `P1Perception.cs` | 488 | 视线/感知预算 |
| `P1CoverPlanner.cs` | 645 | 掩体评分与站位决策 |
| `P1Scheduler.cs` | 650 | 单位决策调度/预算 |
| `P1StuckDetector.cs` | 378 | 卡死检测与恢复 |

**架构观察**：`P1BattleManager.cs` 高度集中（超过 1.2 万行），同时承担玩法、输入、UI、基地/生产/科技面板与自检；`P1Base.cs` 同时承担基地规则、经济、AI 和生产/科技。该结构在当前原型阶段可运行，但会放大后续完整玩法、存档、UI 重构和多地图扩展的回归风险。当前没有独立的存档系统、战役系统、设置系统（仅 PlayerPrefs）、音频资源管理或正式 UI Canvas 系统。

---

## 3. 现有游戏内容与系统盘点

### 3.1 对局流程、地图与胜负规则

| 项目 | 现状 | 证据 |
|---|---|---|
| 游戏流程 | `00_MainMenu` → 开始战斗 → `01_GreyboxBattle` → 暂停/重开/返回主菜单/结算；主菜单有开始战斗、主音量、震动开关、退出确认 | `P1MainMenu.cs`、`P1MenuModel.cs`、`P1BattleManager.cs`；PlayMode `P1MenuPlayModeTests` 7 项、`P1MenuSceneFlowPlayModeTests` 2 项 |
| 地图 | 单张 120×80 米灰盒战场，中央 1 个据点；两处台地高地（R40）；无第二地图 | `P1BattleManager.cs`、`P1Terrain.cs`、场景文件清单 |
| 可玩模式 | 仅“单机对 AI 的单一征服式战斗”；没有模式选择、难度选择、战役、关卡选择、遭遇战设置 | `P1MainMenu.cs`、场景清单、全工程无 Campaign/LevelSelect 代码 |
| 初始兵力（每阵营） | 8 名步枪兵（2 个 4 人班）+ 1 辆主战坦克 + 1 个反装甲班（2 人）+ 1 门野战炮 | `P1BattleManager.cs` 初始化与 R38/R39 报告 |
| 初始基地 | 每阵营 HQ；可建 FOB、兵营、装甲工厂、炮兵工厂、研究中心；初始补给 300、人力 12 | `P1Base.cs` |
| 占领与票数 | 中央广场半径 7 m；占领进度上限 20；占领方令敌方每秒流失 0.5 票；每 5 秒结算据点收益；初始票数实际为 `120:120` | `P1BattleManager.cs`、`P1BalanceConfig.cs`/`P1Balance_GDD.asset` |
| 对局时长 | 实际配置 `matchSeconds = 300`（5 分钟）；主目录 `02-游戏设计规格书GDD.md` 文本写“时限 10 分钟、初始 300 票”，**文档与运行配置不一致** | `P1Balance_GDD.asset`、`P1BattleManager.cs`、主目录 GDD |
| 三点占领 | 规则代码中存在 `enableThreePointConquest` 开关，但默认 `false`；默认只有中央 1 点；三点模式未作为可玩/验收内容交付 | `P1BalanceConfig.cs`、`P1Balance_GDD.asset` |
| 胜利/终局条件 | ① 全部 HQ 与 FOB 被毁（`base_destroyed`）；② 步兵全员阵亡（`eliminated`）；③ 票数归零（`tickets`）；④ 超时票数比较或平局（`time`/`draw_time`）；⑤ 双方同时满足相关条件时平局；结算面板有“重新开始”和“返回主菜单” | `P1BattleManager.cs` lines 1203-1217、1431-1460、12386-12403 |
| 终局规则已知缺陷 | 胜负 `eliminated` 只统计 `Units` 步兵存活；即使坦克/火炮/建筑仍在，只要步兵全灭即判负（R42-D7 仍存在）；自动对局可能过早结束 | `P1BattleManager.cs` lines 1440-1450；`R42_ProductionTech_Report.md` R42-D7 |
| 存档/读档 | **无对局存档**；只有设置与特效质量通过 PlayerPrefs 持久化 | 全工程检索无 SaveGame/LoadGame/JsonUtility；`P1Settings.cs`、`P1CombatVfx.cs` |

### 3.2 单位与战斗系统

| 单位/系统 | 实际实现 | 边界与缺口 | 证据 |
|---|---|---|---|
| 步枪兵小队（P1Unit） | 4 人班；移动/攻击/防守；射击纪律（FireAtWill / ReturnFireOnly / HoldFire）；自动找掩体、蹲伏、探头/盲射开关、视线与遮蔽、压制、伤害、死亡、卡死恢复；网格寻路；3 类固定掩体 | 默认 GDD 配置中 `enableFlankBypass`、`enableBlindFire`、`enablePeekFire` 等实验开关为关闭；只有步枪兵一种步兵兵种；无医护/侦察/工兵战斗班/迫击炮班 | `P1Unit.cs`、`P1BalanceConfig.cs`、EditMode 362 项中大量规则/调度测试、PlayMode `P1ConquestPlayModeTests` 22 项 |
| 主战坦克（P1Tank） | 1 辆开局；Blender FBX 模型 `MainBattleTank`；履带/炮塔/炮管俯仰/弹道/爆炸溅射/目标选择优先级（装甲优先、目标保持、手动目标）；12 发弹药，可在补给圈补弹；可被击毁残骸 | 每阵营车辆总上限固定 4（含开局坦克+野战炮）；自产的新坦克/野战炮没有独立 HUD 卡片（R42-D1）；无专门 PlayMode 全流程战斗自动化，主要证据为规则测试与历史模拟器记录 | `P1Tank.cs`、`P1Base.cs` lines 70-80、R37/R38-B 报告、`P1TankRulesEditModeTests` 6 项 |
| 反装甲步兵班（P1AntiArmor） | 开局每方 1 班（2 人）；3 发火箭，射程 35 m / 最小 4 m（依据 R38-B 报告）、自动索敌、可被步兵/溅射击毁；可被玩家选中移动 | 无专用反装甲 FBX 资源（资源盘点未发现）；视觉上依赖程序化/通用步兵模型；无单独“反装甲”独立自动化 PlayMode 交战测试 | `P1AntiArmor.cs`、`P1AntiArmorRulesEditModeTests` 5 项、R38-B/R39 报告 |
| 野战炮（P1Artillery） | 开局每方 1 门；`FieldHowitzer` FBX；18–75 m 炮击任务、展开/瞄准/装填状态机、抛物线炮弹、7 m 爆炸半径、友军误伤系数 0.35、8 发弹药、可补弹；红方 AI 自动选定炮击点 | 生产上限与车辆共享 4 台；自产多门没有独立 HUD 卡（只显示统计状态，R42-D1）；仅历史模拟器/规则日志，无当前全量 PlayMode 端到端炮战自动化 | `P1Artillery.cs`、`P1ArtilleryRulesEditModeTests` 5 项、R39 报告 |
| 自行火炮 / 多管火箭炮 | 规则常量与生产单位 ID 占位（`UnitHowitzer`、`UnitMlrs`，造价/工时），但 `P1BaseRules.UnitImplemented()` 仅允许步兵、坦克、野战炮；队列会拒绝，不生成展示单位 | **未实现可玩单位**；无战斗逻辑、模型、AI 或生产验收；不得在路线图或报告中当作已实现 | `P1Base.cs` lines 70-80、171-175、R42 报告 D3 |
| 迫击炮 / 导弹 / 空军 / 海军 | 未在当前运行时脚本中发现对应可玩单位或战斗系统；R37 草案曾列为后续路线，但后续 R38–R43A 实际转向反装甲/火炮/基地经济/生产科技 | **尚未开始**；需要完整阵营设计、资产、逻辑、AI 与验收 | 脚本清单、R37 草案与 R38–R43A 实际报告对比 |
| 其他未实现兵种 | 医护、侦察、工兵战斗单位（仅有施工工程车，不是可战斗工兵）、运输/空降等均未发现可玩单位 | 尚未开始 | 脚本与单位清单 |

### 3.3 基地、经济、后勤、生产与科技

| 系统 | 现状 |
|---|---|
| 建筑（6 类） | HQ（开局）、FOB（120 补给 / 10 s / 600 HP）、兵营（90 / 8 s / 420 HP）、装甲工厂（120 / 10 s / 520 HP）、炮兵工厂（110 / 9 s / 480 HP）、研究中心（100 / 8 s / 400 HP）；选址校验、施工蓝图、工程车施工、建筑受损/摧毁、回收/取消逻辑存在 |
| 工程与施工 | 每方工程车（速度 2.6、HP 120）负责施工；施工期间可被炮击伤害；可重新指派未完工工地 |
| 经济与后勤 | 初始补给 300、人力 12；兵营产兵：50 补给、4 人力、6 s；补给卡车每趟 60（后勤科技后 100）；HQ/FOB 补给圈补给弹药（每发 2 补给）；FOB 提供部队上限 +6（上限 24→最高 48）；中央据点每 5 秒提供 +15 补给 +1 人力；卡车被毁后 12 秒可重新派车；每阵营车辆总上限 4 |
| 生产队列 | 每阵营独立队列，上限 4；可生产步兵、主战坦克（150 补给 / 12 s）、野战炮（120 补给 / 10 s）；生产建筑被毁会取消并退款；受部队上限/车辆上限/资源/人力约束；自行火炮/多管火箭炮被 `UnitImplemented=false` 拒绝 |
| 科技（5 项） | 步兵装备（轻量化装具：产兵 50→40 补给、4→3 人力，60 补给 / 8 s）；装甲装备（改进型穿甲弹：坦克伤害 ×1.20，90 / 12 s，需装甲工厂）；炮兵技术（高爆装药：野战炮伤害 ×1.15，90 / 12 s，需炮兵工厂）；后勤技术（扩编车队：卡车载货 60→100，70 / 8 s）；防御技术（加固工事：己方建筑受伤 ×0.80，80 / 10 s）；同一阵营同一时间仅 1 项研究；研究中心被毁自动取消并全额退款 |
| 红方基地 AI | 以 1 秒节拍运行：建 FOB → 兵营 → 补步兵班 → 装甲工厂 → 炮兵工厂 → 研究中心；按资源/上限造步兵、坦克、野战炮；按优先级研究科技（装甲→步兵→后勤→防御→炮兵）；与玩家共用大部分 `CheckPlaceFor`/扣费/队列规则 |
| 已知 AI/生产偏差 | ① `TickRedAI` 中坦克 `canTank` 分支在 `QueueUnit` 被拒时仍 `return`，可能跳过同帧后续生产/研究判断（R43A-D1，源码仍在）；② `PickAiTech` 未考虑排队中科技/工厂等状态（R43A-D2）；③ 仅装甲科技效果有 PlayMode 验证记录（R43A-D3）；④ 自产多单位缺少独立 HUD 卡（R42-D1）；⑤ 每阵营车辆上限固定 4 台（R42-D5） |
| 作战单位 HUD | 蓝方 2 张小队卡 + 蓝/红坦克状态卡 + 反装甲班卡 + 野战炮卡；生产/科技面板；基地状态面板；卡片数量固定，未为后续扩展兵种/自产载具提供完整滚动或独立卡片体系（R42-D1） |

**判断**：基地、经济、后勤、生产与 5 项科技形成了一个可运行的原型闭环，且有 R40–R43A 报告与规则/部分 PlayMode 测试支持；但只是极小规模的“基地原型”，离完整阵营、完整科技树、完整构筑与平衡仍有明显距离。

### 3.4 AI 现状

- **步兵小队 AI**：固定规则路径与攻击落点逻辑（默认不启用撤退/调整实验树）；带掩体决策、压制反应、卡死恢复与调度预算（`P1EnemyAI.cs`、`P1CoverPlanner.cs`、`P1Scheduler.cs`、`P1StuckDetector.cs`）。
- **红方基地 AI**：基础建设、生产、科技研究有实际实现（`P1Base.cs` 的 `TickRedAI`）。
- **装甲/反装甲/火炮**：坦克自动目标选择；反装甲班自动索敌射击；红方野战炮每 2 秒自动选点。
- **缺口**：没有难度等级、没有战役脚本 AI、没有战略层（多基地推进/兵种搭配/空中支援/多路进攻/撤退决策）、没有多地图适配、没有完整对局的长时运行稳定性与平衡调参证据。

### 3.5 UI、设置、输入与音频

| 项目 | 现状 | 缺口/风险 |
|---|---|---|
| 主菜单 | 开始战斗、主音量 ±、震动开关、退出确认；显示版本；`P1MainMenu.cs` + `P1MenuModel.cs` | 仅单场模式入口；没有设置子页、画质/分辨率/语言/难度/操作说明；UI 基于 IMGUI，不是正式美术 UI |
| 暂停 | 暂停/继续、重开、返回主菜单及确认框；暂停按钮已位于左上（WP-S4 修复了旧报告中的右上问题） | 真机 Android 返回键注入未自动化验证 |
| 结算 | 重新开始、返回主菜单（WP-S4 新增 `GameOverMenuBtnRect`，源码确认存在）；显示比数/结果 | 没有统计报告、MVP/经验、战役进度；结果 UI 仍为 IMGUI |
| 战斗 HUD | 中文卡片、指令栏、基地面板、生产/科技面板、选择环、命令/拒绝标记、世界血条、伤害提示、VFX 质量切换 | 无小地图实现（检索无 minimap 相关代码）；多分辨率只做逻辑缩放（按 1080 基准高度），720p/1440p/平板/刘海未验收；卡片固定坐标较多；IMGUI 偏原型 |
| 触屏/视角 | 相机支持单指平移、双指缩放，固定等距俯视不旋转；地图点选与 UI 点击有命中判定 | 模拟器为软件 GPU，FPS 约 1.0，不能作为性能证据；真机 0 项 DEVICE VERIFIED；未测试多分辨率 |
| 设置持久化 | `P1Settings` 使用 PlayerPrefs：主音量 0–100、震动开关；`P1CombatVfx` 使用 PlayerPrefs 存特效质量；`P1Audio` 定义武器/爆炸/环境/UI 分类音量和距离延迟模型 | 无对局存档；无画质/分辨率/灵敏度设置；未完成杀进程重启后设置持久化设备验证 |
| 音频 | 工程内音频文件数 **0**（`.wav/.mp3/.ogg/.aiff/.aif` 均无）；`P1CombatFeedback` 以代码合成方式生成步枪、坦克主炮、爆炸、环境等程序化声音 | 没有录制/授权音频素材、音乐、语音、正式混音；主音量/分类音量对程序化音频的实际听感未做真机验证；商业品质音频内容远未完成 |

### 3.6 美术资产与视觉证据现状

| 资产类别 | 已有资产与接入 | 未闭环/缺口 |
|---|---|---|
| 建筑模型 | `P1Buildings` 有 6 个 FBX：`ArmorFactory.fbx`、`ArtilleryFactory.fbx`、`Barracks.fbx`、`FOB.fbx`、`HQ.fbx`、`ResearchCenter.fbx` | 仅装甲工厂（V14）、炮兵工厂（V15A）、研究中心（V15B）做了专用 PBR 重制与子目录材质；HQ/FOB/Barracks 仍为早期共享模型/PBR 体系；商业模式/风格统一性、全部建筑近景细节与最终审美未独立签收 |
| 载具/武器模型 | `P1Models`：`MainBattleTank.fbx`、`FieldHowitzer.fbx`、`MilitaryTruck.fbx`；另有树/松树 LOD1/LOD2、沙袋/弹药箱/油桶场院道具 | 反装甲班无专用 FBX；部分单位/武器仍依赖程序化几何和回退；无多样式/损伤状态/阵营差异细节的全面独立验收 |
| 步兵模型 | `P1Infantry/InfantrySample.fbx`（1,142,092 B）；`P1UnitVisuals` 为所有步枪兵实例加载蒙皮模型并切换 Idle/Walk/Run/Aim/Crouch 等动画状态 | 只有一套步兵样板，所有步兵共用；反装甲班、工兵等缺少独立模型体系；无完整商业级动作库/受击/死亡/交互动作审计 |
| 环境 | 单张 120×80 灰盒战场，2 处高地、道路、掩体、树、场院道具；另有多份 LookDev/Audit 场景（不是可玩关卡） | 多地图、建筑内部/破坏、天气/昼夜、地形材质多样性、可玩地图美术完成度均未达到完整 RTS 交付 |
| VFX/表现 | `P1CombatVfx`、`P1CombatFeedback`、`P1EnvArt`、`P1BattlefieldArt`、`P1UnitVisuals`；程序化粒子/曳光/爆炸/伤害数字/三档特效质量 | 无独立商业级特效资产体系；未做完整性能/真机观感验证；风格统一性与最终验收未由 ChatGPT 独立签收 |
| 独立美术审查状态 | `VISUAL_15B_CLOSEOUT` 的审图材料包（52 张 1280×720 原始 PNG + 6 张拼图）已通过临时 GitHub Issue 附件交付；当前 ChatGPT 已确认收到 6 张拼图 | **ChatGPT 对 ResearchCenter V15B 的最终独立美术结论尚未在可核验记录中闭环**；本轮不代替 ChatGPT 出具美术 PASS；V15A/V14 的最终审美结论未在本轮重新核验 |

**美术结论边界**：本报告只核验“模型/材质/接入/截图证据存在性”，不把技术接入通过等同于商业美术合格。最终审美与是否需要返工仍需 ChatGPT 独立审查裁定。

---

## 4. 测试、构建与运行证据（既有历史证据，本轮未重跑）

> 以下为截至当前 HEAD 的既有证据汇总。全量测试运行对应提交 `3ed7581`；`3ed7581..HEAD` 对 `Assets/Tests` 无改动，对玩法运行时代码无改动；差异仅包括 closeout QA 验证脚本、场景 closeout 挂钩、构建/文档与 `P1Probe` 探针资产。因此历史测试结果可作为当前玩法代码的基线证据，但**不属于本轮重新执行的结果**。

### 4.1 自动化测试

| 测试集 | 历史结果 | 证据与说明 |
|---|---|---|
| EditMode 全量 | **362/362 PASS**（failed=0, skipped=0） | `Docs/Evidence/VISUAL_15B/logs/tests/editmode_full.xml`；292,623 B；SHA-256 `FB0BCD1C62541E1324382E0B38246DC39E82F7315C98D515BEF77703A2FC6827`；耗时约 4.26 s；时间 2026-12-26 UTC |
| PlayMode 全量 | **51/51 PASS**（第 3 次完整运行） | `Docs/Evidence/VISUAL_15B/logs/tests/playmode_full.xml`；3,659,816 B；SHA-256 `5C2A403399BFD741F42EA3DDAD0AF8CFADFEA5A4FEABE0160BB434411D6EF5EB`；耗时约 107.99 s；`playmode_full_exit.txt` exit 0 |
| PlayMode 前两次尝试 | 失败并保留日志，非测试断言失败 | `playmode_full_attempt1_failure/`、`playmode_full_attempt2_failure/`；因 UDS/AssetImportWorker 连接超时挂起，人工终止 |
| UDS 环境 | **PARTIAL** | `Docs/Evidence/VISUAL_15B_CLOSEOUT/UDS_ROOT_CAUSE_REPORT.md`；`udsdb_open error 6`（Win32 `ERROR_INVALID_HANDLE`）；根因定位，但未修复环境；本轮未删 Library、未切 Unity 版本 |

**PlayMode 覆盖结构（来自 XML）**：`P1ConquestPlayModeTests` 22、`P1MenuPlayModeTests` 7、`P1TouchUiPlayModeTests` 7、`P1RuntimePlayModeTests` 4、`P1ProductionTechPlayModeTests` 3、`P1MenuSceneFlowPlayModeTests` 2、`P1ArtilleryFactoryV15APlayModeTests` 2、`P1ResearchCenterV15BPlayModeTests` 2、`P1RedAiTechPlayModeTests` 1、`P1TankBarrelElevationPlayModeTests` 1。

**自动化覆盖缺口**：
- 没有覆盖完整基地建造→生产→补给→科技→战斗→胜负的长流程 PlayMode 自动化；基地/经济主要依赖 EditMode 纯规则 + 模拟器历史日志。
- 没有反装甲班完整交战、野战炮完整炮战、红方 AI 全链条建设/生产/研究、多单位 HUD/滚动、多分辨率/刘海屏、Android 返回键、音频实际输出、存档（不存在）的自动化测试。
- 没有 iOS/Web/主机等平台，也不在本次目标内；但 Windows/Android 真机交互测试尚未闭环。

### 4.2 构建与真实运行证据

| 平台/项 | 历史结果 | 关键细节 |
|---|---|---|
| Windows PC 测试构建 | **PASS（测试构建）** | `Builds/PC/VISUAL_15B_CLOSEOUT/GreyRidgeFrontline_V15B_Win64.exe`，575,488 B，SHA-256 `729E4487C655A72B64E6C69E5BBACC3B61FC2B672497017D4F0B624D585EB3AB`；构建输出约 428,962,515 B；Unity 6000.7.0f1、Mono2x、Direct3D11、**Development build**；构建 exit 0（0 errors, 12 warnings）；关闭/恢复保护项后 RPAsset 哈希不变 |
| PC 播放器真实运行 | **PASS（自动取证运行）** | 真实播放器运行 exit 0，约 11.4 s；`pc_verify.json` `"ok": true`；生成主菜单、战斗、蓝/红英雄视图、蓝红英雄视图、RTS 视图 6 张 1280×720 PNG；`player_runtime.log` 无 shader stripped/not supported 等致命日志；这是 closeout 验证运行，不等同于完整人工可玩性验收 |
| Android Release 配置 APK 构建 | **构建与产物核验 PASS** | `Builds/v0.40/GreyRidgeFrontline_v0.40_build0040_vc40_20261227.apk`，121,889,456 B，SHA-256 `06008C4C272614706F42D76D75BDA726B0B9EB88BC5DBA293986AFE8CA9F9285`；`com.greyridge.frontline`，versionName 0.40 / versionCode 40，minSdk 29、targetSdk 36、IL2CPP、仅 `arm64-v8a`；zipalign 通过；v2 签名证书为 `CN=Android Debug`（**调试证书，不是正式发布签名**）；`Builds/` 被 git-ignore；`BuildConfig/version-counter.json` 为 40 |
| Android 构建退出阶段 | **PARTIAL** | Unity 构建成功并完成打包后，退出清理阶段因 UDS AssetImportWorker 1 挂起，wrapper 被人工终止（exitCode=-1，约 995 s）；构建与 APK 校验证据仍完整保留 |
| Android 真机/模拟器运行 | **NOT TESTED / BLOCKED** | 无连接 Android 真机；本机无 `emulator.exe`（既有报告）；`adb` 命令亦不在当前 PATH（本轮只读检查 `Get-Command adb` 为 False）；未安装/启动 APK |
| 视觉审图材料包 | **已生成，独立审图未闭环** | `Docs/Evidence/VISUAL_15B_CLOSEOUT/VISUAL_REVIEW_PACK.zip`，38,200,372 B，SHA-256 `04B7CB08FAE67C7CF48366D1F759BA3CB98EB3373F2299E179244E4E108D401D`；含有 52 张原始 PNG 与 6 张拼图；`VISUAL_15B_CLOSEOUT/ACCEPTANCE_REPORT.md` 整体交付为 **PARTIAL（待 ChatGPT 独立审图裁定）** |

### 4.3 当前证据等级说明

- **强证据**：EditMode/PlayMode XML 全量通过记录、PC 构建与播放器自动运行记录、APK 包信息/签名/对齐验证输出、Git 保护状态与哈希核对、直接源码检查。
- **中证据**：历史模拟器（probe v1.71–v1.84、软件 GPU）交互日志与历史报告；能证明曾执行过相应流程，但设备为软件渲染模拟器，**不能代表真机性能或最终移动端兼容性**。
- **待补证据**：当前 HEAD 下本轮重新执行的全量测试/构建（受本轮只读限制未重跑）；Android 真机安装/启动/完整对局/返回键/重启持久化；多分辨率；最终独立美术验收；完整长时对局稳定性。

---

## 5. 文档漂移、已知偏差与主要风险

| 编号/风险 | 严重度 | 事实与影响 | 处理边界 |
|---|---|---|---|
| 文档漂移：README | 中 | `README.md` 仍写“G0 空项目与构建链验证”，与当前 12k+ 行玩法代码和 40 个 APK 严重不符，会误导后续接手者和自动计划 | 本轮只读记录；待 ChatGPT 批准文档更新任务后修正 |
| 文档漂移：GDD 与配置 | 高 | 主目录 GDD 文本写 10 分钟/300 票；实际 `P1Balance_GDD.asset` 为 `matchSeconds=300`，`P1BattleManager.Tickets={120,120}`；不能凭报告自行判断哪个是最终锁定值 | 待 ChatGPT/设计权威方确认权威基线；本轮不改数值 |
| R37 内容路线图与实际路线偏离 | 中 | R37 草案列出迫击炮/导弹/空军/海军等未来方向；实际 R38–R43A 先落地了反装甲/野战炮/基地经济/生产科技；不能把 R37 草案当作已实现或既定下一轮范围 | 路线图已按实际代码重写；后续内容需重新批准 |
| 巨型 `P1BattleManager` | 高（维护/回归风险） | 12,097 行单文件混合玩法/输入/UI/自检；每次功能扩展都修改同一大文件，易造成状态耦合、测试隔离困难与 UI 重构风险 | 大规模重构需明确授权；建议按模块逐步隔离、每次有回归证据 |
| 终局规则过严 | 高（玩法正确性） | `eliminated` 只统计 `Units` 步兵；步兵全灭即判负，坦克/火炮/建筑存在也无法继续（R42-D7） | 已记录为已知缺陷；本轮不修改，交由正式开发阶段执行令决定修复优先级 |
| 未实装单位占位 | 中 | 自行火炮/多管火箭炮仅有规则常量与拒绝逻辑，不可生产/不可玩；迫击炮/导弹/空军/海军不存在 | 路线图列为“尚未开始”，禁止计算为已有内容 |
| 自产载具 HUD 不完整 | 中 | 卡片只展示首辆坦克/首门野战炮等状态，自产额外单位没有独立卡片（R42-D1）；车辆上限固定 4 台（R42-D5） | 属完整 UI/生产系统扩展任务 |
| 红方 AI 细节缺陷 | 低–中 | R43A-D1：`canTank` 为真但 `QueueUnit` 被拒时仍 `return`，可能推迟同帧其他决策；R43A-D2：科技选择未考虑排队状态；R43A-D3：仅装甲科技有 PlayMode 验证 | 记录在案；待正式 AI/测试阶段修复并补自动化 |
| UDS 环境稳定性 | 高（执行/CI 风险） | Unity 6000.7.0f1 在本机出现 `udsdb_open error 6`，导致 PlayMode 前两次挂起、Android 构建退出阶段挂起；根因已定位但环境未修复；不能靠删 Library/换版本解决（受保护边界） | 维持 PARTIAL；建议后续执行令明确可接受的执行器重试/超时/证据策略；任何环境变更须单独授权 |
| Android 运行验证阻塞 | 高（最终交付阻塞） | 无真机、无 `emulator.exe`、`adb` 不在 PATH；APK 未安装运行；当前 APK 为 Debug 证书，无 `.keystore/.jks`（本轮只读检查 0 个） | 必须列为当前阻塞；最终交付前需真机/可用模拟器运行与正式签名流程，不得以构建成功冒充运行成功 |
| 多分辨率/触屏覆盖不足 | 中 | 现有自动化/历史测试主要覆盖 2400×1080 模拟器逻辑与单点 UI 点击；720p、1440p、平板、刘海屏、真机返回键、重启后设置持久化未验证 | UI/设备验证阶段补齐 |
| 独立美术审查未闭环 | 中–高（验收门禁） | `VISUAL_15B_CLOSEOUT` 整体 PARTIAL；ChatGPT 已确认收到 6 张拼图但最终美术结论未取得；本轮不得自签 | 等待 ChatGPT 审图结论；不得自行启动返工 |
| 美术覆盖不均 | 高（内容缺口） | 3 座核心建筑有专用 PBR 重制，HQ/FOB/Barracks 仍是早期共享体系；反装甲班无专用 FBX；只有一套步兵样板；环境只有一张灰盒图；无商业级 UI 美术 | 列入内容/美术阶段，按 ChatGPT 审查结论排期 |
| 音频资源为空 | 高（内容缺口） | `Assets` 下音频文件数为 0；只有程序化合成音效/环境；无音乐、UI 音、正式配音/素材 | 需要有授权/原创音频制作与接入验收 |
| 无对局存档、无战役 | 高（内容缺口） | 全工程检索无 SaveGame/LoadGame；只持久化设置与特效质量；无 Campaign/关卡选择 | 属于尚未开始的核心系统 |
| 简单模式/单地图 | 高（内容缺口） | 仅 1 张 120×80 地图、默认 1 个中央据点、单机对 AI；无多地图/模式/难度/遭遇战配置 | 列入核心玩法与内容扩展路线图 |
| 测试覆盖与 CI 缺口 | 中–高 | 362 EditMode + 51 PlayMode 对 12k 行主控仍偏少；无完整长时对局、真机、音效、多分辨率自动化；无自动 Agent↔ChatGPT API 桥接，当前依赖人工 ChatGPT 对话交接 | 后续补齐测试与受控桥接；桥接不得泄露密钥 |
| 正式签名与发布构建缺口 | 高（发布阻塞） | PC 仅有 Development 测试构建；Android 为 Debug 签名 Release 配置 APK；无正式发布 keystore/JKS、无稳定 CI/发布脚本证据 | 最终双平台交付前必须完成正式签名、Release 构建与运行验证 |

> 说明：`WP` 相关旧报告中“结算无返回主菜单按钮”“暂停在右上”等描述已被当前代码（WP-S4 修复）更新；本报告以当前源码为准，不沿用过期报告结论。

---

## 6. 本轮新增/修改文件

| 路径 | 类型 | 说明 |
|---|---|---|
| `E:\Game_AI_Agent\GreyRidge\GR_PROJECT_BASELINE_REPORT.md` | 新增 | 本报告 |
| `E:\Game_AI_Agent\GreyRidge\GR_GAME_DELIVERY_ROADMAP.md` | 新增 | 配套交付路线图 |

- 正式 Unity 工程：**0 个文件修改、0 个新增、0 个删除**。
- Git 提交/分支/Push/Merge：**未执行**。
- 测试/构建/Unity 渲染：**本轮未执行**（遵守只读要求；所有历史结果已注明来源）。

---

## 7. 等待 ChatGPT 审查与下一阶段输入

本报告按 `GR-AUTONOMOUS-DEVELOPMENT-01` 要求提交给 ChatGPT 独立审查。请 ChatGPT：

1. 判断本轮只读盘点与基线结论是否 **PASS / PARTIAL / FAIL / BLOCKED**；
2. 确认当前工程是否应被视为“可运行的单地图项目原型”，并明确离完整可交付 RTS 的差距；
3. 裁定权威设计基线冲突（尤其 GDD 文本的 10 分钟/300 票 vs 实际配置 5 分钟/120 票）；
4. 决定是否继续等待/采纳 ResearchCenter V15B 的独立美术审查结论，以及是否需要后续视觉返工；
5. 给出首个正式开发阶段的**完整执行令**：任务范围、禁止触碰范围、优先级、验收标准、需要的证据与何时停止等待；
6. 明确 UDS 环境稳定性问题的处理边界（保持 6000.7.0f1 / 不删 Library / 允许的重试与超时策略，或另行授权）。

**本轮状态：只读基线盘点完成；未进入正式开发，等待 ChatGPT 下一阶段执行令后继续。**