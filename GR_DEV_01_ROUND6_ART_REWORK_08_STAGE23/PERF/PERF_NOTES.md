# PERF（Stage 2.2 对照）

- `region_perf_stage22.json`：本轮（0db2496）构建，同脚本同机位 5 区域 8 s。
- `stage21_r4v_map_verify.json`：Stage 2.1（4effed3，GroundV9 首次生效）。
- `stage2_r4v_map_verify.json`：Stage 2（8b18e20，V8 Lit 实际生效）。
- SetPass 归因：Stage 2→2.1 各区域一致 +4~5（地表材质换为 GroundV9）；2.1→2.2 基本持平（±1），与本轮植被改动无关。
- Texture Memory / GC Alloc：Release ProfilerRecorder 返回 -1 → BLOCKED。
- FPS 受 60Hz vsync 上限约束，不构成余量证明。
