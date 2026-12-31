# 性能数据来源（STAGE2）

- `region_perf_windows_player_final.json` / `MAP_AUDIT/r4v_map_verify.json`：`GRDev01Round6R4MapVerify` 在真实 Windows Player（1920x1080，Release 非 Development，NVIDIA Quadro K4100M / D3D11）用 ProfilerRecorder（DrawCalls/SetPass/Triangles）+ FrameTimingManager 逐帧采样 8 s/区域，5 区域空闲状态。
- `perf_raw_*.csv` / `r4_pc_verify.json`：同一次 `GRDev01Round4Verify` 玩家回归的 5 个场景窗口。
- `ITERATION1_OVER_BUDGET/`：本轮第一次构建（林带簇 +101 棵）的同一脚本实测，fps 51.0–56.5、Triangles 6.63–7.95 M，触发预算法回退，保留原始记录。
- `baseline_validation01_*`：ART-REWORK-04-VALIDATION-01 基线（fps 59.43–59.64、Triangles 3.40–4.66 M）。
- Texture Memory / GC Allocated In Frame：Release 下 ProfilerRecorder 返回 -1，标记 BLOCKED，未用估算值或资源文件大小替代。
- FPS 受 60 Hz 垂直同步限制，不代表存在性能余量。
