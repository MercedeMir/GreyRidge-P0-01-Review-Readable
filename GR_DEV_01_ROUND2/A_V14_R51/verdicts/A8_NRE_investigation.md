# GR-DEV-01 ROUND 2 — A8 NullReferenceException 调查与修复记录

## 结论

- **来源**：游戏运行时（非截图工具、非 UI、非建筑/生产系统）。`P1Unit.TickStuckDetector` 在“纯 Move 指令且路径已走完”的状态下解引用空 `cover`。
- **修复位置**：`Assets/_Project/Scripts/Runtime/P1/P1Unit.cs` 第 1704 行（`TickStuckDetector`）。
- **修复后验证**：Round2 全部真实运行日志检索 `NullReferenceException|ArgumentException|MissingReferenceException|StackOverflow|error CS` 计数为 0；PlayMode 全量 71/71 通过（含 2 项原会触发 NRE 的旧场景回归）。

## 修复前完整 StackTrace（Round1 PlayMode 捕获日志）

来源日志：`GR_DEV_01/logs/editor/unity_p1prodcap_pc.log`（Round1 真实 PlayMode 截图捕获，出现 2 次，分别在第 182 / 215 调度帧附近）：

```
NullReferenceException: Object reference not set to an instance of an object.
  at GreyRidge.P1.P1Unit.TickStuckDetector (GreyRidge.P1.P1BattleManager mgr, System.Single dt) [0x0007c] in E:\Game_AI_Agent\GreyRidgeGame_DEV01\Assets\_Project\Scripts\Runtime\P1\P1Unit.cs:1704
  at GreyRidge.P1.P1Unit.Tick (System.Single dt, GreyRidge.P1.P1BattleManager mgr) [0x00fc5] in E:\Game_AI_Agent\GreyRidgeGame_DEV01\Assets\_Project\Scripts\Runtime\P1\P1Unit.cs:1665
  at GreyRidge.P1.P1BattleManager.Update () [0x0023d] in E:\Game_AI_Agent\GreyRidgeGame_DEV01\Assets\_Project\Scripts\Runtime\P1\P1BattleManager.cs:1419
UnityEngine.StackTraceUtility:ExtractStringFromExceptionInternal(Object, String&, String&)
(Filename: Assets/_Project/Scripts/Runtime/P1/P1Unit.cs Line: 1704)
```

## 根因

旧代码在 `monitoring == true` 时无条件计算：

```csharp
measure = remaining > 0f ? remaining : FlatDistance(transform.position, cover.standPos);
```

`monitoring = moveOrder || moveCover`。当单位执行普通 `Move`（`mode == P1UnitMode.Move`，`cover == null`）且 `RemainingPathDistance()` 恰好返回 0（到达临界帧）时进入 `remaining <= 0` 分支，`cover.standPos` 对 `null` 解引用 → NRE。`Defend`（MoveToCover）状态才有 `cover`。因此并非截图工具或 UI 造成，而是 Round1 战场中步兵/坦克移动结束帧真实触发的运行时缺陷。

## 修复

```csharp
measure = remaining > 0f ? remaining : (cover != null ? FlatDistance(transform.position, cover.standPos) : 0f);
```

保持原有语义：Move 指令无站点时使用 0 作为残余距离；MoveToCover 有站点时仍以到掩体站位平面距离作为卡死检测量。未关闭日志、未吞异常、未修改 `Application.logMessageReceived` 过滤。

## 修复后回归

| 验证项 | 结果 |
|---|---|
| PlayMode 全量 71 项（2026-12-28 11:03–11:06 本地） | 71 passed / 0 failed / 0 skipped |
| `unity_round2_play.log`（PlayMode 取证）| 关键词计数 0 |
| `unity_round2_ui_pc.log`（PC uGUI 运行） | 关键词计数 0 |
| `unity_round2_ui_android.log`（Android 布局运行） | 关键词计数 0 |
| `unity_round2_play.log` 输出 `EXC_COUNT=0`（`GRDev01Round2PlayCapture` 自带检索） | 0 |
| Windows Player 真实运行 `pc_verify.log` | 见 `out/build/pc_verify.json` / `pc_verify.log`（发布时同步） |