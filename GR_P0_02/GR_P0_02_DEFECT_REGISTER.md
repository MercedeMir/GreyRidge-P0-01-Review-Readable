# GR-P0-02 缺陷登记与关闭记录（GR_P0_02_DEFECT_REGISTER）

- 项目：GreyRidgeGame / 灰脊战线
- 阶段：GR-P0-02 — CORE DEFECT CLOSURE & QUALITY RECOVERY
- 基线分支：`wp/integrate-v035`
- 预检 HEAD：`c5ff493b99dd882b4b13234d3d3be43db062576b`
- 本阶段本地提交：`ab5d96d60985b494edba6d1c298407dad7fd90f6`（未 Push 正式工程）
- 执行主体：Doubao MainAgent（未设置子智能体）
- 独立审查与最终裁定：ChatGPT（尚未审查）

## 1. 缺陷关闭总表

| 编号 | 问题 | 修复摘要 | 专项回归测试 | 证据 | MainAgent 结论 |
|---|---|---|---|---|---|
| P0-D-01 | `EvaluateVictoryGdd()` 仅统计步兵，步兵全灭但载具存活时会被误判淘汰 | 新增 `IP1CombatUnit` / `P1CombatUnitUtil.IsLiving`；步兵、坦克、野战炮、反装甲班在 Init/Setup 时注册；`P1BattleManager` 维护 `combatUnits` 并按存活战斗单位判定；工程车/补给卡车/建筑不计入；保留 `base_destroyed` 优先和双方全灭平局 | 8 项，全部 Passed（见 `playmode_targeted_attempt4_test_cases.csv`） | `08_PLAYMODE/playmode_targeted_attempt4_20of20.xml`；`diffs/GR_P0_02_MODIFIED_TRACKED.patch`；`diffs/new_source_snapshots/P1CombatUnit.cs` | **PASS** |
| P0-D-02 | `P1Base.TickRedAI()` 在 `QueueUnit` 返回负值后无条件 `return`，阻断同帧后续炮兵/步兵/研究决策 | 移除坦克/炮兵分支后的无条件 return；坦克、野战炮、步兵、研究分别独立判定；生产拒绝仅记录 `AI_RED queue_*_rejected` / `PROD_REJECTED`，不再阻断后续决策；保留原有 FOB/工厂/队列/资源条件与扣费规则 | 7 项，全部 Passed，含真实拒绝分支（无 FOB、资源不足、队列已满、全部不可用、多 Tick 不重复扣费） | 同上 XML；`diffs/GR_P0_02_MODIFIED_TRACKED.patch`（`P1Base.cs`） | **PASS** |
| P0-D-04 | 炮击任务语义不清：玩家持续炮击/取消/覆盖/弹药耗尽，以及红方 AI 旧落点永久锁定、可能反复重置瞄准计时器 | `P1Artillery` 实现任务类型/序列号（玩家/AI）、在飞炮弹统一 `TickShell(dt)`、取消/新命令/移动清任务且不双结算；`P1Tank.TickRedArtilleryTargeting()` 每 2 秒重评估，目标失效替换/清任务，不重置 `aimTimer`，保留红方炮兵 AI | 5 项，全部 Passed（持续发射、取消、弹药耗尽、新任务覆盖、在飞炮弹仅结算一次、移动作战清任务、AI 重选/无目标不分配） | 同上 XML；`diffs/GR_P0_02_MODIFIED_TRACKED.patch`（`P1Artillery.cs`、`P1Tank.cs`） | **PASS** |
| P0-D-05 | 原型 HUD 中央面板堆叠压缩战场；科技展开文本与按钮重叠风险；720p 可读性不足 | 顶部票数/时间/据点；左侧单位/小队卡；右侧可折叠生产与科技侧栏（含资源/人口/队列/研究）；底部战术命令；中央战场留空；科技说明改 48 高换行区并下移按钮，`TechLayout` 检查按钮/取消/图例/侧栏无重叠；保持触屏既有按钮命中 | 由最终 Windows 播放器实跑验证（非 PlayMode） | `04_P0_D05_HUD/` 10 张最终 720p/1080p 截图、`verify_attempt3.log`（overlaps=0/outOfBounds=0/insideDock=True） | **PASS**（最终实跑） |

## 2. P0-D-01 关闭说明

- 统一统计接口：`P1CombatUnit.cs` 定义 `IP1CombatUnit` 与 `P1CombatUnitUtil.IsLiving`；战斗单位注册到 `P1BattleManager.combatUnits`，统计时跳过死亡、已销毁、空引用及重复注册对象；注销/重复添加不造成重复计数。
- 计入全歼判定：步枪兵等正式步兵、主战坦克、野战炮、反装甲班；未来正式战斗单位实现接口并注册即可纳入。
- 不计入：工程车、补给卡车、普通建筑、死亡/销毁/失效单位。
- 胜负优先级：HQ 被摧毁仍按 `base_destroyed` 优先；双方均无存活战斗单位时记录平局，不重复结算。
- 工程车/补给卡车是否成为可攻击目标仍属独立未来玩法，不在本次修改中改变。

## 3. P0-D-02 关闭说明

- 真实拒绝路径测试通过：无 FOB 拒绝坦克后仍可启动研究；资源不足拒绝坦克后仍可启动研究；拒绝坦克后野战炮/步兵仍可正常排队；队列满不阻断研究；所有生产不可用时不发生非法排队或扣费；连续 Tick 不重复排队或扣费。
- 未删除任何原有生产/科技条件，也未放宽解锁条件。

## 4. P0-D-04 关闭说明

- 玩家：指定炮击点后按间隔持续装填/发射；取消任务停止后续发射；弹药耗尽停止；新任务正确覆盖旧任务；改变目的地清除当前任务但保留在飞炮弹。
- 在飞炮弹：经统一 `TickShell(dt)` 只结算一次；取消/新任务不会生成无效弹道对象或重复伤害。
- 红方 AI：每 2 秒重新评估当前目标价值与射程；优先蓝坦克，其次反装甲班，再到步兵密集簇；旧目标失效可替换或清任务；不每帧重置 `aimTimer`，无有效目标不分配任务。
- 未删除炮击功能、未禁止持续炮击、未关闭红方炮兵 AI。

## 5. P0-D-05 说明

- 原先“动态文字缺失”未再作为已确认缺陷登记；实际确认问题为布局与可读性。
- 最终 Windows Development 播放器 attempt3 在 1280×720、1920×1080 各生成 5 张实际运行截图；`verify_attempt3.log` 记录 `HUD_LAYOUT overlaps=0 outOfBounds=0 rightWide=True cardsLeft=True`、`HUD_TECH_LAYOUT overlaps=0 outsideOrLegend=0 insideDock=True`。
- 人工读图确认：顶部票数/时间/据点、左侧卡片、右侧可折叠生产/科技、底部战术命令均分离；科技展开按钮、取消、图例无文字压叠；720p 下说明文本换行后仍清晰可读；1920×1080 同布局按 `Screen.height/1080` 缩放。
- 残余说明：720p 科技说明中“工厂”的“厂”字在窄列内换行至第二行，属于正常折行，不构成面板或按钮重叠；在报告中如实保留，供 ChatGPT 审查。

## 6. 未关闭/非本阶段范围事项

| 项目 | 状态 | 说明 |
|---|---|---|
| 全量 PlayMode 在最终 HUD 布局小改后的重跑 | **BLOCKED（UDS 环境）** | 最终改动前 attempt5 已 71/71 Passed；最终布局改动后 attempt6 与唯一受控重试 attempt7 均在 900 s 超时，日志出现 `worker timed out connecting with editor`/UDS `shared state ... unusable`，无 XML。按 UDS 规则停止继续重试并如实记录。 |
| Android 真机运行 | **BLOCKED / NOT TESTED** | `adb devices` 无在线设备；仅完成 APK 构建与离线核验。 |
| Android 正式发布签名 | **NOT CLAIMED** | 构建为 ReleaseConfiguration(None)+IL2CPP+ARM64，但自动使用 Android Debug 证书签名；`productionSigned=false`，不是正式发布包。 |
| UDS 稳定性根治 | **PARTIAL（未根治）** | 沿用 GR-P0-01 结论：Unity 6000.7.0f1 本机 UDS 跨进程共享状态缺陷；本阶段未授权/未执行底层修复。 |
| V14/V15A/V15B 独立审美裁定 | **AWAITING_CHATGPT_REVIEW** | MainAgent 自检与真实 Unity 渲染证据齐全，但三座建筑均不自行签署 PASS，最终裁定归 ChatGPT。 |
| P1 开发 | **NOT STARTED** | 未启动任何 P1 开发、未进入多地图/战役/空军/海军等新系统。 |