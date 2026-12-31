# ROAD（道路表现）

- 道路几何未改：`P1BattlefieldMap.BuildRoads()` 的路拱主路面、路肩砾石、尘土过渡、车辙 200、泥地 13、水洼 16 及所有宽度（主路 5.4m / 环路纵路 4.2m）保持原样；寻路/碰撞未改。
- 本轮道路相关的新增仅为 V9 地表上的路外过渡：`Tex_R7_GroundMask.png` R 通道（路肩外 0→3.2m 尘化晕，渐隐到草地）与 G 通道（路侧半宽+0.55~1.75m 的断续湿泥沟渠线，路口/广场/基地前断开）。
- 未恢复 `P1EnvArt` 旧贴片（shoulders=0 ditches=0 soils=0 保持原样）。
- 观测：真实 Player 日志 `[P1Env] ENV_ART … ruts=200 mud=13 puddles=16 … shoulder=101 ditch=53 soil=29` 与上一轮一致。
