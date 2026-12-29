# Round 6 Windows Performance Evidence

- Build: Release (non-Development), Mono2x, D3D11, 1920x1080 exclusive.
- Launch via WMI `Win32_Process.Create` (render script `round6_perf_run.ps1`), 3 sequential rounds.
- Each round saves `r4_pc_verify.json` and raw CSV per scenario (`raw_csv/perf_raw_*.csv`).
- Acceptance uses per-round **maximum frame time (ms)**, never average FPS.
- Targets: production, sustained_combat, combat each max < 50 ms in all three consecutive rounds.
