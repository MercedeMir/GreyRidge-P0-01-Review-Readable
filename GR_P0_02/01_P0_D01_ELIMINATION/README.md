# P0-D-01 全歼判定遗漏载具 — 证据索引

- 实现：`P1CombatUnit.cs`（`IP1CombatUnit`、`P1CombatUnitUtil.IsLiving`）；`P1Unit.cs`、`P1Tank.cs`、`P1Artillery.cs`、`P1AntiArmor.cs` 实现接口并注册；`P1BattleManager.cs` 使用 `combatUnits` 注册表与 `LivingCombatUnitCount`/`HasLivingCombatUnits` 判定淘汰，保留 `base_destroyed` 优先和双方全灭平局。
- 代码差异：`../diffs/GR_P0_02_MODIFIED_TRACKED.patch`、`../diffs/new_source_snapshots/P1CombatUnit.cs`、`../diffs/CHANGE_MANIFEST.csv`。
- 专项测试（PlayMode attempt4，20/20 中 8 项 P0-D-01 全部 Passed）：
  - `P0D01_InfantryDead_TankAlive_NotEliminated_ThenTankDead_Eliminated`
  - `P0D01_InfantryDead_FieldGunAlive_NotEliminated_ThenGunDead_Eliminated`
  - `P0D01_InfantryDead_AntiArmorAlive_NotEliminated_ThenAntiArmorDead_Eliminated`
  - `P0D01_RedAllCombatDead_RedEliminated_BlueWins`
  - `P0D01_BothTeamsAllCombatDead_IsDrawAllDead_NoDuplicateSettlement`
  - `P0D01_EngineerAndSupplyTruckAlive_DoNotCountAsCombatUnits`
  - `P0D01_HqDestroyed_KeepsBaseDestroyedPriority`
  - `P0D01_ActualDeath_Destroy_DuplicateRegistration_NoDoubleCount`
- 结果文件：`../08_PLAYMODE/playmode_targeted_attempt4_20of20.xml`、`../08_PLAYMODE/playmode_targeted_attempt4_test_cases.csv`。
- 全量回归：attempt5 71/71 Passed（最终 HUD 布局小改前）；最终 EditMode 362/362 Passed。
- 结论：**PASS**（测试使用真实 PlayMode 单位生命周期，无 Mock 替代）。