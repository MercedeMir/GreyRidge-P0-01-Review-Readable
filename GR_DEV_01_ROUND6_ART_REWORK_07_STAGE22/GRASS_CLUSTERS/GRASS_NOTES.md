# GRASS CLUSTERS（草簇）

- `P1BattlefieldArt.P006_DRESSING`：`clumpTarget 420 → 760`，写入既有合并批次 `P006_Grass_Green` / `P006_Grass_Dry`（`AddP006GrassClump`，带贴图立体草丛，约 10 tris/丛，不投影，无碰撞，避让道路 0.30m/基地/房屋/废墟/弹坑/占位表）。
- 实测日志：`P006_DRESSING ... grassClumps=760 ... tris=132610`（上一轮 420 / 129,210）。
- `CLUTTER tufts=0` 为旧的纯色三角卡草丛路径（P0-05 因“纸片三角”停用），本轮保持停用。
