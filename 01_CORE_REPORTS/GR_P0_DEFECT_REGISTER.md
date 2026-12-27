# GR-P0-01 核心缺陷登记与回归测试方案

- 任务编号：`GR-P0-01 / GR-P0-01G + GR-P0-01H`
- 日期：2026-12-27（UTC+8）
- 本轮性质：**只读核实、登记与测试方案编写；未修复任何缺陷、未修改玩法/资产/配置/测试**
- 代码基线：`wp/integrate-v035` @ `c5ff493b99dd882b4b13234d3d3be43db062576b`

## 1. 核实范围与方法

1. 直接读取当前 HEAD 的 C# 源码，核对执行令列出的：`eliminated` 仅统计步兵、R43A-D1、R43A-D2、炮击任务、HUD 动态文字、UDS、GDD/运行配置冲突、V15B 视觉验收。
2. 对照现有文档与测试：`Deviation_Register.md`、`R43A_RedAI_Tech_Report.md`、`UDS_ROOT_CAUSE_REPORT.md`、`PLAYMODE_FULL_REPORT.md`、`ACCEPTANCE_REPORT.md`、`GR_PROJECT_BASELINE_REPORT.md`。
3. 检视历史真实运行截图 `Docs\Evidence\VISUAL_15B_CLOSEOUT\logs\build_pc\pc_player\pc_player_battle.png`（该图来自 V15B closeout 播放器运行，不是本轮新构建）。
4. 不把“代码注释”“历史报告文字”当作唯一证据；每条登记给出源码行号或可复核路径。

## 2. 核实结论总览

| 编号 | 执行令所指问题 | 核实结果 | 严重度（当前阶段） | 本轮处理 |
|---|---|---|---|---|
| P0-D-01 | `eliminated` 仅统计步兵存活 | **确认存在** | 高（完整对局正确性）/ 中（当前 P1+ 灰盒） | 登记，不修复 |
| P0-D-02 | R43A-D1：`canTank` 被拒仍 `return` | **确认存在** | 中 | 登记，不修复 |
| P0-D-03 | R43A-D2：红方科技队列 / PickAiTech 未考虑等待状态 | **确认是设计边界/能力缺口，不是崩溃型缺陷** | 低/待定 | 登记，不修复 |
| P0-D-04 | 炮击命中后仍覆盖/保留任务 | **确认存在炮击任务生命周期行为（需按命名澄清）** | 中 | 登记，不修复 |
| P0-D-05 | HUD 缺失动态文字 | **未复现；现有源码与历史截图均显示动态票数/剩余时间/据点文本** | 待澄清 | 登记为“需 ChatGPT 指认具体元素”，不伪造修复 |
| P0-D-06 | UDS `udsdb_open error 6` 与挂起 | **确认存在（环境层）** | 高（验证稳定性） | 方案见 `GR_UDS_STABILITY_PLAN.md`，不修复 |
| P0-D-07 | GDD 与运行配置冲突 | **已定位为旧 v1.0 文档代际冲突；待裁定** | 文档/治理 | 见 `GR_DESIGN_BASELINE_DECISION.md`，不改数值 |
| P0-D-08 | V15B 视觉验收未闭环 | **确认** | 高（美术交付） | 见 `GR_P0_BASELINE_VERIFICATION.md` §视觉，不返工 |

---

## 3. 逐项核实与缺陷详情

### P0-D-01 — `eliminated` 仅统计步兵存活（确认）

**证据（当前源码）**

- `Assets\_Project\Scripts\Runtime\P1\P1BattleManager.cs` L1431-L1460 `EvaluateVictoryGdd()`：
  - L1434-L1439 先判基地体系：全部 HQ 与 FOB 被摧毁 → `base_destroyed`（这个分支计入了基地）。
  - L1440-L1447 只遍历 `Units`（步枪兵列表）统计 `blueAlive/redAlive`；**没有统计 `Tanks.Tanks`、`Tanks.Artillery`、`Tanks.AntiArmor`**。
  - L1448-L1450 只要一方 `Units` 存活数为 0，立即 `EndGame(..., "eliminated")`，即使该方仍有坦克、野战炮、反装甲班存活。
- 历史偏差记录：`Docs\Deviation_Register.md` 相关 R42-D7 被基线报告列为既有偏差；本轮核实源码确实仍如此。

**影响**

- 若一方步兵全部阵亡而载具/反装甲班仍在战斗，对局会被提前判负；与“完整阵营、多兵种战斗”的目标不一致。
- 也会影响红方 AI 生产/科技在残局中的价值：例子：蓝方只剩 1 辆坦克 + 1 门炮，红方即使无步兵也不能继续，直接结束。
- 当前 P1 原教旨 8v8 只有步兵时无此问题；它属于 R40+ 扩展后规则未同步的集成缺陷。

**参考/期望（待 ChatGPT 裁定）**

- 需要定义“全歼”口径：是全部战斗单位（步兵+坦克+野战炮+反装甲班；不含建筑/工程/卡车？）归零，还是基地核心被毁，或者是组合优先级。GDD_v1.2 只覆盖 P1 步兵，不能直接给出 P1+ 的最终定义。

**建议修复方向（P1 授权后再做，本轮不实施）**

- 在 `EvaluateVictoryGdd` 增加统一存活计数 helper：`AliveInfantry(team) + CountTanks(team) + CountArtillery(team) + CountAntiArmorAlive(team)`（具体纳入清单由 ChatGPT 确认）；`eliminated` 只在全部战斗兵力为 0 时触发；优先级置于 `base_destroyed` 之后、票数之前/之后按 GDD 保持。
- 为避免“只剩不还手的卫生兵/卡车也算存活”，先定义战斗单位清单，并补充文档/偏差记录。

**回归测试方案（P1 执行）**

1. PlayMode 新用例：蓝方全部步兵阵亡，蓝方仍有 1 辆存活坦克 → 对局不应在 `eliminated` 结束；继续 Tick 若干帧，确认 `gameOver==false`。
2. PlayMode 新用例：蓝方步兵 + 坦克 + 野战炮 + 反装甲班全部死亡，红方仍有 1 名步兵 → 在合法条件下应以 `eliminated` 结束、winner=RED。
3. 双侧同时全部战斗兵力为 0 → `draw_all_dead`，优先级高于票数与超时。
4. 基地分支回归：HQ/FOB 全部被毁 → `base_destroyed` 仍先于步兵全灭判定（保持既有优先级 1–4/基地规则）。
5. 超时/票数既有 22 条 Conquest PlayMode 用例不得回归失败。

---

### P0-D-02 — R43A-D1：红方 AI `canTank` 被拒仍无条件 `return`（确认）

**证据（当前源码）**

- `P1Base.cs` L1953-L1962 `TickRedAI()`：
  ```csharp
  if (armorBuilt > 0 && prodQueue[1].Count == 0) {
      ...
      bool canTank = redTanks < blueTanks + 1 && ... && Supply[1] >= TankSupply;
      if (canTank) {
          if (QueueUnit(1, UnitTank, out why) >= 0) Log(...);
          return;
      }
      ...
  }
  ```
- 当 `canTank` 为真但 `QueueUnit` 拒绝（返回 <0），函数仍直接 `return`，跳过同帧后面的炮兵生产、兵营步兵生产和科技研究。
- `Docs\R43A_RedAI_Tech_Report.md` L66、L71 记录真实失败案例：FOB 尚在施工时 `PROD_REJECTED ... reason=requires_fob`，`canTank` 分支返回挡住同帧研究；测试随后改为预置 FOB/兵营、预置两工厂以绕过，未改代码。

**影响**

- 正常开局 AI 先建 FOB 再建工厂，触发概率低；但任何造成 `canTank==true` 而 `QueueUnit` 被拒的时序（在建/被毁边界、测试夹具、未来资源或前置规则变动）都会让红方 AI 在该 tick 跳过后续生产研究；若拒绝条件持续则可能长期卡住，属于真实 AI 逻辑缺陷。
- 也会使后来加入的科技研究被无谓延迟或永不启动。

**建议修复方向（P1，授权后）**

- 将无条件 `return` 改为：仅当 `QueueUnit(1, UnitTank, out why) >= 0` 时记录成功并 `return`；失败则记录一次限频日志后继续走后续 `canGun` / 步兵 / 研究判断。可同时修复 `canGun`/步兵分支的同类阻塞（`canGun` 成功则 return 可以；被拒不应 return）。
- 保留现有 1 次一项/队列空才下单的 AI 节奏，不扩大生产上限。

**回归测试方案（P1 执行）**

1. 新 PlayMode/集成夹具：红方装甲工厂已建、FOB 在建（未建成），`Supply>=150`、`VehicleCount<4`、队列空 → Tick AI，断言出现 `PROD_REJECTED ... requires_fob` 后，同一/后继 tick 仍可进入兵营生产或研究中心研究路径，不会永久停滞。
2. 成功路径回归：FOB 已建且条件满足 → `QueueUnit(1, UnitTank)` 成功，仍只入队 1 项并返回（不得同帧再塞炮兵/步兵/科技）。
3. 新增监控/日志断言：一段时间窗内研究中心建成、补给充足时，不会因为坦克队列被拒而持续零科技启动。
4. 现有 `P1RedAiTechPlayModeTests`、`P1ProductionTechPlayModeTests`、`P1RedAiTechRulesEditModeTests` 全部保持通过；不得复用测试夹具预置来掩盖正常流程缺测，需新增不预置 FOB 的缺陷回归用例。

---

### P0-D-03 — R43A-D2：无科技队列；`PickAiTech` 不考虑等待中科技/在建工厂（设计边界）

**证据（当前源码/文档）**

- `P1Tech.cs` L135-L152 `PickAiTech(bool hasArmorFactory, bool hasArtilleryFactory, doneInfantry, doneArmor, doneArtillery, doneLogistics, doneDefense, supply)` 仅依据已完成标志、已建成工厂、当前补给和固定储备 40 判断优先级；没有“排队中/研究中/在建”参数。
- `P1Base.cs` L1981-L1993：仅当 `researchBuilt > 0 && !researchActive[1]` 才调用 `PickAiTech` 并 `StartResearch`；研究系统中每阵营只有一个研究槽位（`P1TechRules` 顶部注释、`StartRejectReason` 的 `research_busy`），不存在科技研究队列（玩家与 AI 同一规则）。
- `P1Base.cs` L1936-L1950：研究中心在建（`researchAny > 0` 且 `researchBuilt == 0`）不会重复下单，因为整个研究块要求 `researchBuilt > 0`；`AiPlace` 逻辑排除已有蓝图。
- `Docs\R43A_RedAI_Tech_Report.md` L72 与 `Docs\Deviation_Register.md` L1263 已登记：D2 = “无科技研究队列，AI 每次只研究一项（与玩家同规则）”；未发现因此导致的资源重复扣费、并发科技或逻辑崩溃。

**结论**

- 该项不是已证实的功能缺陷，而是**设计边界/未来增强项**：当前 P1+ 明确没有队列系统；若未来要求“可排队多项科技”或 AI 规划在建工厂投产后的科技序列，需要正式设计裁定与 UI/规则配套。
- 不将此误报为“修复项”；P1 可决定保持单槽位，或另立需求实现队列。实际阻塞红方科技的当前可证实代码缺陷是 P0-D-02。

**回归/验证（若未来改动）**

- EditMode：`PickAiTech` 优先级与门槛（现有 `P1RedAiTechRulesEditModeTests` 全部保持）；若新增 pending 参数，补“在建工厂不选对应科技/正在研究不重复选”用例。
- PlayMode：研究中心单槽位研究期间不得并发第二项；完成后按优先级进入下一项；资源不足不启动、材料不被重复扣。
- 若保持单槽位：把“无队列”写入设计基线扩展文档即可，不需回归改码。

---

### P0-D-04 — 炮击任务生命周期（确认行为；执行令名称待澄清）

**执行令名称**：`炮击命中后仍覆盖任务`。本轮在源码核实到以下两条可观察事实，均属任务生命周期问题；请 ChatGPT 明确所指的是哪一条（或两者）：

1. **命中后任务未清除、持续对同一落点开火**：
   - `P1Artillery.cs` L453-L521 `Impact()` 进行伤害结算并写 `ART_SHELL_EXPLODE` / `ART_HIT`，但**没有** `hasMission = false` 或 `missionPoint` 清理（只有 `TakeDamage` 击毁时 L533 `hasMission=false`、`ClearMission`、或新的 `SetDestination` 才清除）。
   - `Tick()` L371-L405：只要 `hasMission` 为真、装填完成、有弹、已对准就再次 `Fire()`；因此红方 AI 指派的炮会在命中后继续装填并向同一旧落点打满 8 发（或直到收到移动/停火/被毁）。
   - 红方 AI 选点 `P1Tank.cs` L1027-L1057：仅当 `a.hasMission == false && a.hasOrder == false` 才为新目标点调用 `SetMission(tp,"ai")`；由于命中后 `hasMission` 仍为 true，AI 不会根据目标移动/死亡后重新选点，直到弹药耗尽或外部清除任务。
2. **`SetMission` 直接覆盖旧任务**：
   - `P1Artillery.cs` L285-L300：任何新的合法 `SetMission(point, via)` 都直接覆盖 `hasMission/missionPoint` 并重置 `aimTimer`；红方 AI 若在任务结束后重选或玩家重新点地图，可覆盖正在瞄准/装填中的旧任务（玩家主动改目标是预期；AI 的覆盖是否允许需要设计明确）。

**影响**

- 红方火炮可能把全部炮弹倾泻在已转移/已死的旧目标点，AI 火力效率下降；玩家（或 AI）无法区分“任务已完成”与“持续射击同一目标”；如果未来加入炮击任务指令，状态语义不清会导致指令覆盖与可读性问题。
- 不涉及数值（伤害/射程/装填正确），是任务状态机/指令生命周期问题。

**期望/待裁定**

- 需明确设计：一次 `SetMission` 是“单次射击任务”还是“持续炮击同一坐标直到停火/弹尽”？若是单次/有限发任务，`Impact()` 后应清除或按剩余发数结束；若允许持续压制，应显示“持续炮击”状态并允许 AI 按目标更新/设置最大发数；红方 AI 应不应在命中后重新评估目标。**本轮只登记，不改。**

**回归测试方案（P1 执行，待设计裁定后选定断言）**

1. EditMode 无直接纯状态机（MonoBehaviour）；PlayMode 实例化 `P1Artillery` + 夹具：
   - 调用 `SetMission(point,"test")`，以固定 `dt` Tick 直到 Fire → 飞行 → `Impact()` 完成；断言（若单次任务设计）`hasMission==false` 或任务剩余发数按规则递减；若持续任务设计则断言状态文本/持续标记正确且可 `ClearMission`。
   - 新 `SetMission(pointB)` 覆盖旧任务：断言 `missionPoint==pointB`、`aimTimer==0`、旧飞行中炮弹仍按发射时 `shellAim` 独立结算（现 `Fire` 已缓存 `shellAim`，不应受新任务影响）。
2. AI 场景：红方炮首次命中后，蓝方坦克移出旧落点/被摧毁；断言 AI 在新一轮 `artAiTimer` 能重新选点（若设计为单次/再评估），或不会对无效目标无限打空；日志层面断言 `ART_MISSION unit=Red_Art ... via=ai` 次数与目标点变化。
3. 弹药与补给回归：`shells` 归零显示 `弹药耗尽`、回 HQ/FOB 补给后恢复；原有 `P1ArtilleryRulesEditModeTests` 5 项保持通过；不得改 `ReloadSeconds/AimSeconds/BlastRadius` 等常量。

---

### P0-D-05 — “HUD 缺失动态文字”（未复现，需澄清）

**核实结果：在当前 HEAD 源码与 V15B 播放器真实截图中，未发现“票数/剩余时间/据点/小队/载具状态全部静态或缺失”的情况。**

**反证（源码）**

- `P1BattleManager.cs` L12047-L12077 `OnGUI()`：
  - `cachedBlueTickets != Tickets[0]` → 重新生成 `blueTicketContent.text = "蓝方票数  " + Tickets[0]`；
  - `cachedRedTickets != Tickets[1]` → 重新生成 `redTicketContent.text = "红方票数  " + Tickets[1]`；
  - `remainSec = CeilToInt(matchSeconds - matchElapsed)`，`cachedPointsKey`（含进度/Owner/Contested）或 `cachedRemainSeconds` 变化 → 更新 `conquestContent.text = "剩余 MM:SS | " + BuildConquestHudText()`。
- L12108-L12200 区段：蓝方装甲/红方装甲/反装甲班/野战炮卡片均按状态变化刷新（`tankCachedState` 等缓存键）；L1287-L1297 基地 `StatusLine1/2` 每 0.4 s 刷新；L12082-L12106 小队存活/HP 有缓存刷新。
- 历史真实截图 `Docs\Evidence\VISUAL_15B_CLOSEOUT\logs\build_pc\pc_player\pc_player_battle.png` 可见“暂停”“蓝方票数 120”“剩余 04:59 | 据点 B 中立 0%”“红方票数 120”“小队 A 4/4 · 待命”“生命 400/400”“装甲 蓝方 · 就绪”“装甲 红方 · 存活”“反装甲班 蓝方 · 就绪”“野战炮 蓝方 · 就绪”“补给 300 人力 12 部队 8/24 车辆 2/4 建筑 1”等中文 HUD 文本；不是静态全空。
- 现有 `P1TouchUiPlayModeTests.cs` L201-L240 有 `WpS1_06_ConquestHudText_UsesCaptureProgressMax20`、`WpS1_07_PlayerFacingHudStrings_AreChinese` 覆盖据点 HUD 文本构建与中文化。

**不能据此声称的结论**

- 不能声称“所有 HUD 文字动态覆盖全面且无问题”：没有直接自动测试覆盖 `cachedBlueTickets/cachedRemainSeconds` 在 OnGUI 缓存分支的完整刷新（现有测试主要测 `BuildConquestHudText` 等构建函数）；历史截图可见底部提示文字区域有重叠/拥挤（属 UI 布局问题候选，尚未独立登记）；自产多载具没有独立卡片（R42-D1）仍属实。
- 执行令所称“HUD 缺失动态文字”可能是：(a) 指向某个具体面板/字段；(b) 来自旧构建/旧报告的过时描述；(c) 与底部文字重叠混淆。**请 ChatGPT 提供具体缺失元素或截图，否则本项保持“未复现/待澄清”，不登记为已确认代码缺陷，也不做修复。**

**后续验证建议**

- 若 P1 需要：PlayMode 以反射调用 `OnGUI`/读取 `cachedBlueTickets`、`conquestContent.text` 等验证票数/时间在 Tick 后变化（因 IMGUI 需 Repaint 事件，优先抽出纯文本构建函数测试）；用 1280×720、1920×1080、2400×1080 截图检查底部文案是否重叠；作为 P0-D-05b 独立 UI 缺陷登记。

---

### P0-D-06 — UDS `udsdb_open error 6` 与环境挂起（确认，环境层）

见 `GR_UDS_STABILITY_PLAN.md`。要点：Unity 6000.7.0f1 在本机 Windows 的 UDS 跨进程共享状态初始化缺陷；全量 PlayMode 清理阶段/Android 构建退出阶段可能挂起；不删除 Library、不换版本、不跳过测试；单任务 15 分钟上限、最多 1 次有记录重试、重试失败停止并标记 BLOCKED。本轮新验证结果见 `GR_P0_BASELINE_VERIFICATION.md` 与 `GR_P0_EVIDENCE_MANIFEST.md`。

---

### P0-D-07 — GDD 与运行配置冲突（已定位，待裁定）

见 `GR_DESIGN_BASELINE_DECISION.md`。要点：主目录 GDD 是 Handover_v1.1/v1.0（10 分钟/300 票）；`Handover_v1.2` 的 GDD_v1.2 明确取代它并规定 P1=5 分钟/120 票；现行配置与 GDD_v1.2 一致；GDD_v1.2 的 300 票/8—10 分钟属于 MVP。建议采纳 GDD_v1.2 的 P1 值，待 ChatGPT 批准；本轮不改数值。

---

### P0-D-08 — V15B 视觉验收未闭环（确认）

见 `GR_P0_BASELINE_VERIFICATION.md`（视觉验收状态）与既有 `Docs\Evidence\VISUAL_15B_CLOSEOUT\ACCEPTANCE_REPORT.md`：V15B 技术接入/构建/证据为已记录部分，但独立美术审美审查未完成（ChatGPT 在 `GR_CHATGPT_REVIEW_GR-PROJECT-BASELINE-01.md` §七明确写“独立美术审美：未完成”“R3 返工：暂不批准”）。不得自签商业美术 PASS；不启动 R3/返工。

---

## 4. 修复顺序建议（仅建议，须 P1 授权；本轮不执行）

1. **P1-1：P0-D-01 终局 `eliminated` 口径** — 影响核心对局结束条件；先请 ChatGPT 裁定战斗单位清单，再实现并补 PlayMode 回归。
2. **P1-2：P0-D-02 R43A-D1 AI 返回逻辑** — 解除可证实 AI/科技阻塞，改动小、可独立验证；同步审视 `canGun` 被拒分支。
3. **P1-3：P0-D-04 炮击任务生命周期** — 需先明确“单次 vs 持续炮击”设计，再实现状态清理/重选点与回归。
4. **P1-4：P0-D-05 HUD 具体项澄清** — 拿到 ChatGPT/用户指认的具体元素后，将“未复现”转成可复现缺陷或关闭；若仅是 UI 布局重叠，另立低风险 UI 项。
5. **P1-5：P0-D-03 科技队列** — 如产品需要排队科技再设计；否则保持单槽位并将“无队列”写入正式设计文档。
6. **持续项：UDS 环境处置** — 按 `GR_UDS_STABILITY_PLAN.md` 运行；根治需另获环境/Unity 安装授权，未授权前不得动 Library/版本。

## 5. 测试与验收通用门禁（P1 及以后）

- 每个缺陷修复必须同时包含：最小修复 diff、对应自动化回归测试（先失败/后通过证据或等价反证）、全量 EditMode + PlayMode 无回归、`git status` 与 RPAsset 哈希保护核对、证据清单与哈希。
- 不允许通过修改测试预期、预置夹具绕过缺陷路径来制造 PASS；如测试夹具必须预置，须同时新增不预置的缺陷回归用例。
- 涉及玩法数值/范围的修改必须先在 `GR_DESIGN_BASELINE_DECISION.md` 或新设计裁定中获批，且不覆盖原有未提交工作区。
- 任何未通过项如实标 PARTIAL/FAIL/BLOCKED，不得包装为 PASS。

**本文件不包含任何已执行的缺陷修复。**