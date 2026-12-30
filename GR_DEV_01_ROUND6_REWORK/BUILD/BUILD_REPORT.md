# Windows Build Verification — GR-DEV-01-R6-ART-REWORK-01

- Result: **Succeeded** (Unity 6000.7.0f1, target StandaloneWindows64, None (Release, non-Development), backend Mono2x, API Direct3D11)
- Built at UTC: `2026-12-30T05:03:00.9486788Z`
- Build time: 1122.4 seconds
- Errors / warnings: 0 / 24
- Build output: `E:\Game_AI_Agent\GreyRidgeGame_DEV01\Builds\Round6\PC`
- On-disk files / bytes: 197 files / 797,053,473 bytes (record reports 797,053,472 bytes, measured immediately before writing the 1-byte-different record JSON)
- Executable: `GreyRidgeFrontline_R6_Win64.exe` — 575,488 bytes — SHA-256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`
- Record JSON: `BUILD/pc_build_record.json`
- Build log: `BUILD/r6rw_build_pc3.log`
- Full file hash list: `BUILD/BUILD_VERIFICATION.json`

## Command-line attempts (honest record)

1. `r6rw_build_pc_attempt1.log` — failed (exit 1): a PlayMode editor process was still holding the project lock, and the command omitted the required `-executeMethod GreyRidge.Editor.VisualProduction.GRDev01Round6Build.Run` argument.
2. `r6rw_build_pc_attempt2.log` — idle / terminated: command again omitted `-executeMethod`, so the Unity Editor stayed open in batchmode instead of running the build method.
3. `r6rw_build_pc3.log` — **succeeded** with the correct invocation:
   `Unity.exe -batchmode -projectPath <DEV01> -buildTarget StandaloneWindows64 -refreshImportMode InProcess -executeMethod GreyRidge.Editor.VisualProduction.GRDev01Round6Build.Run -grr6build pc -grr6buildOut <out> -logFile <log>`

The built player was **not launched** during this task (no GUI automation); therefore no new runtime performance measurement was taken in this round.
