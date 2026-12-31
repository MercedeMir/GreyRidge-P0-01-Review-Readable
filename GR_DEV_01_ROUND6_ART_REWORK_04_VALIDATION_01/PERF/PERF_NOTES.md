# 性能数据来源

- `region_perf_windows_player.json` / `r4v_map_verify.json`：`GRDev01Round6R4MapVerify` 在真实 Windows Player（1920x1080，Release 非 Development）用 ProfilerRecorder（Draw/SetPass/Triangles/MainThread）+ FrameTimingManager（CPU/GPU FrameTime）逐帧采样 8 s/区域；5 区域为空闲正式地图。
- `perf_raw_*.csv` / `r4_pc_verify.json`：同一次玩家运行中 `GRDev01Round4Verify` 的 5 个场景窗口（idle_base/multi_building/production/combat/sustained_combat，含装甲工厂建成、坦克生产与交战）。
- 纹理内存（ProfilerRecorder Texture Memory）与 GC Allocated In Frame 在 Release 构建返回 -1（不可用），未用资源文件大小替代。
- FPS 受 60 Hz 垂直同步限制（59.4–59.6 fps），不代表有充足性能余量。
- Android：BLOCKED（无设备）。
