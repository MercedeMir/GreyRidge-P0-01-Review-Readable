# Technical tests — GR-DEV-01-R6-ART-REWORK-02

- Unity `6000.7.0f1`, `-buildTarget StandaloneWindows64`, isolated DEV01 worktree `E:\Game_AI_Agent\GreyRidgeGame_DEV01`.
- **EditMode**: 399/399 PASS, 0 failed, 20.85s (`editmode_results_PASS_399of399.xml`).
- **PlayMode first attempt**: 73/74 PASS, 1 failed (334.77s). Failure: `GreyRidge.P1.Tests.PlayMode.P1Round5PlayModeTests.R5_LoadWarmup_Completes_With_TankVisuals_And_FxPool_Items` — `P1R5Warmup 必须在加载阶段完成（不得卡死/跳过） Expected: True But was: False` after 15.88s.
- **PlayMode retry 1** (no code change between runs): 74/74 PASS, 0 failed (337.90s).
- The first-attempt warmup timeout is a flaky cold-load failure under batchmode on this machine, not silently discarded; both XMLs and logs are included. Prior REWORK-01 also needed retries for this warmup test. This round does **not** mark the historical PlayMode hang or PlayMode stability as resolved.
- **Shader/resource-reference check** (`../SHADER_REFERENCE_CHECK/shader_reference_check.json`): passed (see `TEST_SUMMARY.json` and that file). GroundR2 shader isSupported=true, 0 errors/warnings, all 24 required properties present; URP/Lit found; 37/37 FBX have mesh + no null material refs; 217/217 texture assets load non-empty; required runtime scripts/methods present; build scene enabled.
- **Android** build/tests are **NOT RUN** this round. Historical Android `Shader Unsupported` warnings and Android real-device UI remain **unresolved** and are not re-labelled.
