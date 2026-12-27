# P0-D-02 红方 AI 生产拒绝后决策中断 — 证据索引

- 实现：`P1Base.cs` 的 `TickRedAI()` 移除坦克/炮兵分支后的无条件 `return`；坦克、野战炮、步兵、研究各自独立判定；生产拒绝仅记录拒绝日志，不中断后续合法决策，不重复排队、不重复扣费，未放宽原有 FOB/工厂/队列/资源条件。
- 代码差异：`../diffs/GR_P0_02_MODIFIED_TRACKED.patch`（`P1Base.cs`）、`../diffs/CHANGE_MANIFEST.csv`。
- 专项测试（PlayMode attempt4，7 项 P0-D-02 全部 Passed）：
  - `P0D02_TankRejected_NoFob_ContinuesToResearch_RealRejectionBranch`
  - `P0D02_TankRejected_InsufficientSupply_ContinuesToResearch_RealRejectionBranch`
  - `P0D02_TankRejected_FieldGunStillQueues_RealRejectionBranch`
  - `P0D02_TankRejected_InfantryStillQueues_RealRejectionBranch`
  - `P0D02_QueueFull_DoesNotStopResearchDecision`
  - `P0D02_AllProductionUnavailable_NoIllegalQueueOrCharge`
  - `P0D02_MultipleTicks_NoDuplicateQueueOrRepeatedCharge`
- 结果文件：`../08_PLAYMODE/playmode_targeted_attempt4_20of20.xml`、`../08_PLAYMODE/playmode_targeted_attempt4_test_cases.csv`。
- 结论：**PASS**（测试走真实拒绝分支，未把条件预先全部满足）。