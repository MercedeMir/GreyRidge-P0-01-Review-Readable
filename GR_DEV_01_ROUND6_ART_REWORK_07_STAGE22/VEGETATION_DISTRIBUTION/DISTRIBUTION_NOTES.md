# VEGETATION DISTRIBUTION（分布规则）

- 本轮未新增分区逻辑，沿用：
  - 可玩区禁树守卫（`P1BattlefieldArt.TryAddTree`）：树干落入 Flat 矩形 ±0.6m 丢弃。
  - 林带：北/南/西/东 4 条边带 + Stage 2 的 4 个簇（种子 20261227）。
  - 灌木/草丛：`Occupied / NearRuin / P006RoadMargin / P006InBasePad / P006InHouseZone / P006NearCrater` 互斥；草甸噪声片 + 路肩外扩带。
  - 固定随机种子：20261224 / 20261227 / 20261228 / 20270101（贴图烘焙）。
- 未提供林缘/废墟周边专门的分区新增；列为未完成。
