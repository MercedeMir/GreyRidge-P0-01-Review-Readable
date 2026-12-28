# GR-DEV-01 ROUND 3 — Windows Development Player 性能实测

- 载体：`Builds/Round3/PC/GreyRidgeFrontier_R3_Win64.exe`（Development Build，Mono2x，D3D11，NVIDIA Quadro K4100M，1920×1080，`enableFrameTimingStats=true`）。
- 数据源：`C_TECH/build_pc/runtime_verify/r3_pc_verify.json → perf`（每次采样内嵌在 Player 运行中，逐指标附 `*Source` 与 `*Samples`）。
- 指标来源：帧率/帧时间 = Player 循环计时；`mainThreadMs` = `ProfilerRecorder:Internal/Main Thread (ns->ms)`；`cpuFrameTimeMs/gpuFrameTimeMs` = `FrameTimingManager.GetLatestTimings.cpuFrameTime/gpuFrameTime`；`drawCalls/setPassCalls/triangles` = `ProfilerRecorder:Render/Draw Calls Count / SetPass Calls Count / Triangles Count`；`textureMemoryBytes` = `ProfilerRecorder:Memory/Texture Memory`；内存 = `Profiler.GetTotalAllocatedMemoryLong/GetTotalReservedMemoryLong/GetMonoUsedSizeLong/GetAllocatedMemoryForGraphicsDriver` 每帧最大值。全部样本数 > 0，无 -1 占位、无估算替换。

| 场景 | frames | wallSec | fps | frameAvgMs | frameMaxMs | mainThreadMs | cpuFrameTimeMs | gpuFrameTimeMs | drawCalls | setPassCalls | triangles | textureMemBytes | mainThread/CpuFT/GpuFT samples |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| idle_base | 547 | 10.0166 | 54.61 | 18.31 | 98.93 | 18.33 | 18.33 | 11.93 | 689.1 | 82.4 | 1658677 | 192,158,562 | 547/4376/4192 |
| multi_building | 555 | 10.0028 | 55.48 | 18.02 | 120.36 | 18.02 | 18.03 | 13.56 | 904.5 | 126.3 | 1848491 | 244,281,106 | 555/4440/4136 |
| production | 546 | 10.0088 | 54.55 | 18.33 | 389.60 | 18.33 | 18.34 | 13.58 | 836.5 | 108.2 | 1858539 | 244,281,106 | 546/4368/4272 |
| combat | 575 | 10.0034 | 57.48 | 17.40 | 162.34 | 17.48 | 17.80 | 13.79 | 874.7 | 123.9 | 1944762 | 248,263,521 | 575/4600/4440 |
| sustained_combat | 1142 | 20.0045 | 57.09 | 17.52 | 234.25 | 17.51 | 17.52 | 13.59 | 839.2 | 141.8 | 1911008 | 253,021,138 | 1142/9136/8760 |

- 场景说明：`idle_base` = 空闲基地；`multi_building` = 多建筑；`production` = 生产；`combat` = 实际战斗；`sustained_combat` = 持续战斗 20.00s（1142 帧）。
- 边界：单机 Development Player 结果，不是 Release 包性能，不是低端硬件/Android 真机性能；`production` 出现 389.60ms、`sustained_combat` 出现 234.25ms 瞬时帧尖峰，原因待下一轮定位；未做 >20s 长时间运行。
