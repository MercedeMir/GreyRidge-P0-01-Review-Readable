# GR-DEV-01 Round 2 — Windows PC 性能实测

- 平台: WindowsPlayer / Unity 6000.7.0f1 / NVIDIA Quadro K4100M / Direct3D11
- 分辨率: 1920x1080 / Quality: PC / lodBias: 2
- 数据源: `C_TECH/build_pc/runtime_verify/pc_verify.json`（Windows Player 内 `GRDev01Round2Verify` 3 秒采样）

| 场景 | 帧数 | FPS | 帧均 ms | 帧最大 ms | 主线程 ms | CPU帧 ms | GPU帧 ms | DrawCalls | SetPass | 三角形 | 纹理内存 | 常驻/保留内存 B | Renderer | 材质 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| idle_base | 179 | 59.64 | 16.77 | 25.79 | 16.82 | -1 | -1 | 563.5 | 69.7 | 1,561,518 | -1 | 568,131,584 | 670 | 180 |
| multi_building | 178 | 59.12 | 16.91 | 27.95 | 16.92 | -1 | -1 | 873.7 | 109.7 | 1,838,472 | -1 | 568,131,584 | 694 | 204 |
| production | 176 | 58.66 | 17.05 | 38.86 | 17.08 | -1 | -1 | 916.8 | 150.3 | 1,839,740 | -1 | 570,228,736 | 751 | 258 |
| combat | 179 | 59.57 | 16.79 | 24.65 | 16.82 | -1 | -1 | 872.4 | 136.7 | 1,894,402 | -1 | 570,228,736 | 750 | 257 |

说明:
- `DrawCalls`/`SetPass`/`三角形` 来自 Unity `ProfilerRecorder` Render 类别（每帧均值），不是 LOD 网格三角形求和。
- `cpuFrameTimeMs`/`gpuFrameTimeMs` 为 -1：非 Development Mono Player 中 FrameTimingManager 不可用，未伪造数据。
- `textureMemoryBytes` 为 -1：ProfilerRecorder Texture Memory 在该 Player 构建中返回无效值，未伪造数据。
- `totalReservedBytes` 为 Unity 分配器保留的总内存（含托管/原生），不是纹理专用内存。
- 测试机为 NVIDIA Quadro K4100M，1920x1080，约 59 FPS（受 vsync/帧率上限约束）。
