# P0-D-04 炮击任务语义与红方 AI 重新评估 — 证据索引

- 实现：`P1Artillery.cs`（持续炮击/取消/弹药耗尽/新任务覆盖/移动清任务/在飞炮弹统一 `TickShell(dt)` 只结算一次/任务类型与序列号/遥测）；`P1Tank.cs`（`TickRedArtilleryTargeting()` 每 2 秒重评估，目标失效替换或清任务，不重置 `aimTimer`，无有效目标不分配任务）。
- 代码差异：`../diffs/GR_P0_02_MODIFIED_TRACKED.patch`（`P1Artillery.cs`、`P1Tank.cs`、`P1Unit.cs`、`P1AntiArmor.cs`）、`../diffs/CHANGE_MANIFEST.csv`。
- 专项测试（PlayMode attempt4，5 项 P0-D-04 全部 Passed）：
  - `P0D04_PlayerContinuousFire_Cancel_NewMissionOverrides_AmmoExhaustion`
  - `P0D04_InFlightShell_StillResolvesOnce_AfterCancelAndNewMission`
  - `P0D04_SetDestination_ClearsMission_KeepsInFlightShellAlive`
  - `P0D04_RedAi_SelectsTarget_Retargets_OnDeathOrOutOfRange_ClearsAndDoesNotResetAim`
  - `P0D04_RedAi_NoValidTarget_InitialEvaluationDoesNotAssignMission`
- 结果文件：`../08_PLAYMODE/playmode_targeted_attempt4_20of20.xml`、`../08_PLAYMODE/playmode_targeted_attempt4_test_cases.csv`。
- 未删除炮击功能、未禁用持续炮击、未关闭红方炮兵 AI。
- 结论：**PASS**。