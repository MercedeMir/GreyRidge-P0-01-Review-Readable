# p006r_attempt1 repeat-check note

`p006r_attempt1` 是 GR-P0-06R 新 RC 的第一次实跑（2026-12-28T02:11:03+08:00 至 02:11:51+08:00，exitCode=0，verifyOk=true，133 captures / 130 PNG）。

- 在 `combat_effects` 短窗口（160 frames）中出现单帧 104.96 ms 离群尖峰，使 1% low 降至 11.57 FPS；其余场景正常。
- 为确认是否为可复现的回退，使用同一 EXE、同一硬件、同一命令参数立即复跑 `p006r_attempt2`（02:12:46+08:00 至 02:13:35+08:00），结果 `combat_effects` 恢复为 91.35 FPS / 1% low 46.70 FPS / max 23.78 ms，与 GR-P0-06 原采样 92.93 / 50.14 接近。
- 因此判定 attempt1 的尖峰为一次性运行环境抖动，不作为可复现性能回退结论。
- 公开 130 张正式截图采用 attempt2；attempt1 的完整 JSON/verify/Player 日志在此目录公开，其 130 张 PNG 保留在本地 `P0_06R_EVIDENCE/pc_run/p006r_attempt1/captures`，不重复上传。