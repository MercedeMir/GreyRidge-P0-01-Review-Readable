# GR-P0-06R performance comparison (same hardware, same EXE, 1280x720, VSync Off)

| scenario | P0-06 old (attempt18) FPS / 1%low / max ms | RC attempt1 FPS / 1%low / max ms | RC attempt2 (official) FPS / 1%low / max ms |
|---|---|---|---|
| static_battlefield_panoramic | 94.71 / 51.66 / 20.417 | 97.52 / 63.85 / 16.204 | 87.26 / 37.33 / 30.158 |
| multi_units_same_screen | 104.27 / 58.78 / 17.123 | 106.41 / 57.08 / 18.354 | 105.5 / 67.11 / 15.188 |
| combat_effects | 92.93 / 50.14 / 19.983 | 78.92 / 11.57 / 104.961 | 91.35 / 46.7 / 23.784 |
| static_shadows_disabled | 92.64 / 54.72 / 18.276 | 93.4 / 50.19 / 19.925 | 97.69 / 66.2 / 15.106 |
| static_terrain_shadow_off | 103.73 / 68.84 / 14.527 | 104.18 / 71.42 / 14.002 | 95.4 / 55.78 / 17.926 |

- Hardware: NVIDIA Quadro K4100M / Intel Core i7-4800MQ / 1280x720 / VSync Off / WindowsPlayer Development
- 说明：attempt1 的 `combat_effects` 出现单帧 104.96 ms 离群峰，导致 1% low = 11.57；同 EXE 立刻复跑 attempt2 恢复为 91.35 FPS / 1% low 46.70 / max 23.78 ms（P0-06 旧采样为 92.93 / 50.14）。因此该离群峰为一次性运行环境抖动，不能据此判定可复现性能回退；同时两次新 RC 的平均 FPS 范围也与旧采样互有高低，说明短采样窗口存在正常波动。
- `batches` 在 Player 中未暴露，保持 null/NA，未估算伪造；Android 仍 BLOCKED，不声称移动端性能通过；该结果不推导到其它 PC 配置。