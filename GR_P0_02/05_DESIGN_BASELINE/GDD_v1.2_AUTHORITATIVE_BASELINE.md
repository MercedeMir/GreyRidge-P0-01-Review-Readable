# GreyRidge 灰脊战线 — GDD_v1.2 权威设计基线（GR-P0-02 统一）

- 日期：2026-12-27（UTC+8）
- 依据：《GR-P0-02 — CORE DEFECT CLOSURE & QUALITY RECOVERY》第 7 节
- 权威来源：`E:\Game_AI_Agent\GreyRidge\Handover_v1.2\02-游戏设计规格书GDD.md`（Handover_v1.2 / GDD_v1.2）
- 历史版本：`E:\Game_AI_Agent\GreyRidge\02-游戏设计规格书GDD.md`（Handover_v1.1 / GDD v1.0，10 分钟 / 300 票）已标记为历史版本并保留，不再作为当前执行依据。
- 当前阶段：单地图、单模式 RTS 原型（P1+ 灰盒扩展）。

## 当前权威规则（P1+ 原型）

| 设计项目 | 当前正式基线 | 运行配置/断言位置 |
|---|---|---|
| 对局时间 | 300 秒 | `P1Balance_GDD.asset` `matchSeconds: 300`；`P1BalanceFormulaEditModeTests` 断言 300 |
| 初始蓝方票数 | 120 | `P1BattleManager` `Tickets[0] = 120`；PlayMode 重置断言 120:120 |
| 初始红方票数 | 120 | `P1BattleManager` `Tickets[1] = 120`；PlayMode 重置断言 120:120 |
| 默认据点 | 中央单据点（B 点，半径 7 m） | `P1Balance_GDD.asset` `enableThreePointConquest: 0`；默认仅 B 点 active |
| 票数流失 | 0.5 / 秒（按据点归属扣敌方票） | `P1Balance_GDD.asset` `ticketBleedPerSecond: 0.5` |
| 结束条件 | 据点票数归零、基地（HQ/FOB 全毁）被摧毁、战斗单位全歼、时间到比票（平局 DRAW） | `P1BattleManager.EvaluateVictoryGdd`：base_destroyed 优先；`P0-D-01` 修复后全歼统计含全部 `IP1CombatUnit` |
| 战斗单位范围 | 正式步兵（步枪兵等）、主战坦克、野战炮、反装甲班 | `Assets/_Project/Scripts/Runtime/P1/P1CombatUnit.cs` 统一契约与注册表 |
| 非战斗单位（不计全歼） | 工程车、补给卡车、普通建筑、非战斗装饰物 | 不实现 `IP1CombatUnit`，不进入 `combatUnits` |
| 占点进度 | ±20，1.0/s，20 秒完成，争夺冻结 | `P1Balance_GDD.asset` `captureProgressMax: 20`、`captureRatePerSecond: 1.0` |
| 击杀扣票 | 0（§9.2 仅按据点流失；击杀不扣票） | `killTicketPenalty: 0` |

## 历史版本与未来目标（分开记录，不混用）

- **历史版本（已废止，仅保留追溯）**：旧主目录 GDD v1.0 / Handover_v1.1 的“P1 10 分钟 / 300 票”口径，文件顶部已加历史版本标记，原文件未删除；备份见 `P0_02_EVIDENCE/backups/before_docs/02-GDD.v1.0.historical.before.md`。
- **未来设计目标（不进入当前原型）**：GDD_v1.2 §12 的 MVP **8–10 分钟（480–600 秒）/ 初始 300 票** 为未来完整遭遇战/MVP 目标，与当前 P1+ 原型的 5 分钟 / 120 票互不套用；待未来多据点、科技深度、单位/载具上限与补给出口扩展并单独试玩验证后再启用。

## 明确未改动

- 未修改经济、伤害、射程、生产、科技数值（`P1Balance_GDD.asset`、`P1BalanceConfig.cs`、`P1BaseRules`、`P1TankRules`、`P1ArtilleryRules`、`P1TechRules` 保持基线）。
- 未修改 `enableThreePointConquest = 0` 默认关闭状态。
- 未修改正式玩法规则中的工程车/补给卡车可攻击性定义；二者仅不参与“全歼”判定。

## 本文档的镜像与证据

本文档同时收录于：
- `E:\Game_AI_Agent\GreyRidge\P0_02_EVIDENCE\05_DESIGN_BASELINE\GDD_v1.2_AUTHORITATIVE_BASELINE.md`
- 公开审查仓库 `GR_P0_02/05_DESIGN_BASELINE/GDD_v1.2_AUTHORITATIVE_BASELINE.md`