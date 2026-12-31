# PERF 说明

- `region_perf_final_groundv9.json`：最终构建（V9 调色后）同脚本 5 区域实测。
- `region_perf_groundv9_first_tune.json`：同构建首次调色版本（pc_map_v2，V9 已生效、调色前）；与最终版差值属 RTS 相机 LOD/剔除批间波动。
- `previous_stage2_final_r4v_map_verify.json`：上一轮（Stage 2 最终版，V8 Lit 实际生效）对照。
- 指标：FPS 受 60Hz vsync 上限；Triangles 在 5 区域间与批间有约 ±0.5M 波动；Texture Memory / GC Alloc 在 Release 下 ProfilerRecorder 返回 -1 → BLOCKED。
