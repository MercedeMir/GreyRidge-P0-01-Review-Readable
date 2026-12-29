# GR-DEV-01 ROUND 6 — FINAL REPORT

**Project:** 灰脊战线 Grey Ridge  
**Round:** GR-DEV-01 ROUND 6 — 写实军事视觉样板重建、环境资产体系统一与稳定性攻坚  
**Execution:** Doubao Work MainAgent (single MainAgent only; no sub-agents created)  
**Date:** 2026-12-29 (UTC+8)  
**Overall status:** **PARTIAL** — technical development completed across tracks A–O; all visual items remain self-assessed **PARTIAL**; Android real-device validation remains **BLOCKED**; Combat round 3 max frame time exceeded 50 ms; PlayMode 3-run criterion passed but earlier intermittent stalls are not conclusively root-caused.

---

## 0. Verdict summary (each item judged independently)

| Item | Verdict | Evidence basis |
|---|---|---|
| 地表 (V8 ground) | **PARTIAL** | V8 5 texture channels + 4 real Unity views; self-review: still stylized/illustrative, not photoreal final quality. V7.1 NOT declared passing. |
| 植被 (vegetation) | **PARTIAL** | 4 new R6 samples captured near + RTS; self-review: still card-like at close range. |
| 岩石 (rocks) | **PARTIAL** | New non-metallic R6 rock candidate (12,160 tris) captured; self-review: still stylized compound read. |
| 道路 (road) | **PARTIAL** | V8 material set includes road-edge transition; edge still not fully photoreal. |
| 民房 (houses) | **PARTIAL** | Complete R6 house sample (1,774 tris) with structure/material variety; still stylized vs photoreal. |
| 废墟 (ruins) | **PARTIAL** | Complete R6 ruin sample (3,856 tris) with broken walls/collapsed roof/beams/rubble; still assembled-piece look. |
| V14 R5.3 | **PARTIAL** | Retained, not overturned/copied; targeted refinement only; residual boxiness/photoreal gap remains. |
| 整体视觉统一 | **PARTIAL** | Same-scene RTS integration captured; overall still reads stylized/illustrative rather than Defilade photoreal military. |
| Windows Production | **PASS** | Clean Release build, 3 WMI rounds max frame time 30.86 / 28.47 / 44.31 ms (all <50 ms). |
| Windows Sustained Combat | **PASS** | Same 3 rounds max 29.32 / 29.83 / 32.18 ms (all <50 ms). |
| Windows Combat | **PARTIAL** | 28.61 / 25.09 / **52.10 ms** in round 3 (frame 391); round 3 exceeds 50 ms; raw CSV retained, not deleted. |
| PlayMode 单进程稳定性 | **PARTIAL** | Final 3 consecutive single-process full runs 74/74 Passed with complete XML (final4c/4d/4e); earlier intermittent stalls remain and root cause is not conclusively proven. |
| Android Shader | **PARTIAL** | Release APK succeeded (197,252,404 bytes; SHA-256 `8872844c…1badb`); 4 Terrain/Lit `Shader Unsupported` warnings still logged at Editor import stage; APK Terrain/Lit string scan 0 hits; no real device. |
| PC UI | **PASS** | Technical regression only: default uGUI, 14 icons, 4 resolutions × 8 states all PASS, core-zone occlusion 0%, 0 out-of-view/undersize controls. |
| Android UI | **BLOCKED** | Independent 800×360 dp Editor layout capture passes all 7 states; no real Android device attached. |
| 正式工程保护 | **PASS** | `wp/integrate-v035` HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`, 37 status entries / 917 files baseline, 0 mismatches, 0 missing. |

> MainAgent self-assessment only. This report is not ChatGPT independent acceptance and does not sign any art PASS. Technical metrics are not art acceptance.

---

## 1. Baseline verification & Round 5 protection

- Round 5 local DEV commit: `8b9da51115d91a766d64972834d8b10d7339a159` (exists; subject: `GR-DEV-01 R5: V7 terrain, roads/vegetation/houses/ruins, R5.3 detail layer, warmup + A* heap, tests, builds and evidence`).
- Round 5 public branch: `gr-dev-01-round5` at `6baf56c3ec98ac4e12fa60c7c26acfe45784da0a`, repo `MercedeMir/GreyRidge-P0-01-Review-Readable` (verified via `git ls-remote`).
- DEV01 branch: `dev/gr-dev-01-production`; base before R6 work was the R5 commit above.
- Formal project untouched: `E:\Game_AI_Agent\GreyRidgeGame`, branch `wp/integrate-v035`, HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`. No commit, push, merge, rebase, checkout or file edit was made in the formal project.
- Historical assets retained: V5/V6/V7.1 ground textures, R5.2/R5.3 building assets and prefabs were not deleted or overwritten; R6 adds independent candidates/history-preserving fallback chain.
- No sub-agents were created. No automatic desktop/Chrome/keyboard/mouse automation was performed.

---

## 2. Track A — Unified visual asset quality standard

Document: `A_VISUAL_STANDARD/visual_standard.md` (`GR-DEV-01-ROUND6-VISUAL-STANDARD.md`) and `existing_asset_audit.json`.

Audited assets:
- V5 ground: retained historical backup, not final quality.
- V6 ground: retained fallback; patchy, hard material boundaries.
- V7.1 ground: retained fallback only; NOT declared passing (blurry, yellow-green mottling, insufficient strata, unnatural material boundaries, weak soil/grass contrast and distance read).
- R4 RockPBR: retained; not remade in R5; low-poly toy read, lacks strata/fracture.
- R5 tree layer (77 trees: 12 broadleaf, 5 dead, 1,146 branches, 1,614 canopy cards): retained, but counts are not a quality pass; canopy can read as polyhedra/card pile.
- R5 road: retained; V8 adds road-edge material family; edges still not fully photoreal.
- R5 houses/ruins: retained; structure improved but still cartoon/assembled-piece read.
- V14 R5.3 ArmorFactory: retained; detail layer 7 submeshes / 5,728 verts / 2,864 tris; LOD thresholds 0.14 / 0.065 / 0.01 unchanged.

Ten-point standard: silhouette; structural proportion; material authenticity; roughness; normal detail; contact shadow; ambient light; near/far hierarchy; RTS detail density; cross-asset style consistency. Four-layer method required: model + material + lighting + scene layout; no noise-for-detail, no resolution-alone, no geometry-count progress.

---

## 3. Track B — Ground V8 candidate

- New V8 textures in `Assets/GreyRidge/Art/Resources/P1Battlefield/`: `Tex_P1GroundPBR_Base_V8.png`, `Normal`, `AO`, `Rough`, `MS` (separate channels; generated by `src/round6_gen_textures.py`).
- Runtime preference: `P1BattlefieldArt.cs` prefers V8, falls back to V7/V6/V5; historical versions retained.
- Material families targeted: natural military grass, bare soil, vehicle-trampled mud, dry gravel, wet compacted mud, road-edge transition, building-surround trampled ground.
- Four real RTS checks (1920×1080 PNGs): `01_b_ground_v8_rts_top.png` (RTS top), `02_b_ground_v8_rts_oblique.png` (RTS oblique), `03_b_ground_v8_mid.png` (mid), `04_b_ground_v8_close.png` (close).
- Remaining issues: self-review says V8 still reads stylized/illustrative; material boundaries and distance read not yet at photoreal Defilade standard. Verdict: **PARTIAL**.

---

## 4. Track C — Vegetation samples rebuilt

New R6 samples (real Unity renders, 1920×1080):
- Broadleaf: `12_c_broadleaf_close.png`; 2 renderers / 2 draws / 1,388 tris / 1,634 verts; bounds 6.50×7.17×6.68.
- Conifer: `13_c_conifer_close.png`; 2 renderers / 2 draws / 2,106 tris / 3,334 verts; bounds 5.38×9.34×5.20.
- Dead tree + shrub: `14_c_dead_tree_and_shrub_close.png`; dead tree 1 renderer / 566 tris; shrub cluster 2 renderers / 500 tris.
- Shrub close: `15_c_shrub_close.png`.
- Textures: `Tex_R6_LeafBroadleaf.png`, `Tex_R6_NeedleCard.png`, `Tex_R6_BarkOak_Base/Normal.png`, `Tex_R6_Wood_Base.png` etc.
- R5 77-tree layer retained as history; not used as quality proof.
- Checks noted: near + RTS views in integration; LOD/draw calls/overdraw/texture memory/shadow cost not a substitute for art review. Card-like close-range read remains. Verdict: **PARTIAL**.

---

## 5. Track D — Natural rock candidate

- New R6 rock candidate (R4 RockPBR not modified): `10_d_rocks_close.png`, `11_d_rocks_oblique.png`.
- Mesh metrics: `R6_Rocks` 1 renderer / 1 draw / 12,160 tris / 6,132 verts; bounds 7.47×3.77×4.04. Contains small rubble/mid rock/large landform/fractured block variants in scene placement.
- Material channels: Base/Normal/Roughness/AO/MS (`Tex_R6_Rock_*.png`); Metallic kept near non-metal; no black metallic look.
- Remaining issues: silhouette still reads as stylized compound cluster; strata/fracture credibility not photoreal final. Verdict: **PARTIAL**.

---

## 6. Track E — Rural house sample

- One complete R6 house sample: `05_e_house_front_close.png`, `06_e_house_corner_close.png`, `07_e_house_back_close.png`.
- Metrics: 7 renderers / 7 draws / 1,774 tris / 3,406 verts; bounds 11.91×7.41×10.70; materials include Plaster/RoofTile/Wood/Glass/Brick/Concrete.
- Structure elements implemented: wall structure, roof, eaves, chimney, door/window recesses, door/window frames, foundation, roof/wall materials, real-scale relations, ground embedding.
- Remaining issues: still stylized/illustrative; not photoreal. Settlement internal road/spacing/ground fusion checked in showcase/battlefield views; further work needed. Verdict: **PARTIAL**.

---

## 7. Track F — Ruin sample

- One complete R6 ruin sample: `08_f_ruin_front_close.png`, `09_f_ruin_oblique.png`.
- Metrics: 8 renderers / 8 draws / 3,856 tris / 5,316 verts; bounds 12.75×6.56×9.78; materials include Plaster/Brick/BrickChar/CharWood/RoofTile/Stone/Rubble/SoilDark.
- Structure: irregular broken wall profiles, collapsed roof, exposed/broken roof beams, sorted rubble piles, charred material differentiation, ground contact.
- Remaining issues: static assembled pieces still read; load/destruction logic not fully photoreal. Verdict: **PARTIAL**.

---

## 8. Track G — V14 R5.3 targeted review

- R5.3 retained, not overturned, not copied to other buildings.
- Targeted refinement: `P1R6R53Refine.cs` attaches restrained structural/material/grounding refinement only for variant `R5_3` (no bulk geometry duplication); `P1R53R5Detail.cs` and LOD thresholds retained.
- Captures: `22_g_r53_refined_front.png`, `23_g_r53_refined_right_buttress.png`, `24_g_r53_refined_left_stair.png`, `25_g_r53_refined_roof_sawtooth.png`, `26_g_r53_refined_rts.png`.
- Remaining issues: residual boxiness/cold shadow and photoreal credibility remain. Verdict: **PARTIAL**.

---

## 9. Track H — Same-scene integration verification

Scene: `Assets/_Project/Scenes/01_GreyboxBattle.unity`; Unity `6000.7.0f1`; quality `Mobile`; pipeline `PC_RPAsset`; same lighting/camera/render settings.

- 26 real Unity 1920×1080 PNGs in `out/round6_capture_v2` (packaged under `H_INTEGRATION/all_26_original_png`); manifest `round6_capture_manifest.json`; metrics `round6_asset_metrics.json`.
- Showcase totals: 30 renderers, 24,450 triangles; 21 texture bindings, 16,354,304 runtime texture bytes.
- Integration views: `16_h_showcase_mid.png`, `17_h_showcase_rts_oblique.png`, `18_h_showcase_rts_top.png`, `19_h_showcase_near_mid.png`, `20_h_battlefield_full_rts.png`, `21_h_battlefield_far_oblique.png`.
- Finding: assets do co-exist in one scene and unified light, but combined picture still reads stylized/illustrative; color/material/detail-density/shadow/near-far style unity does not yet meet Defilade photoreal expectation. Verdict: **PARTIAL**.

---

## 10. Track I — Windows performance (clean Release build)

Build record: `M_BUILD_TESTS/pc_build_record.json` — StandaloneWindows64, Release (`None`, non-Development), Mono2x, D3D11, scripts 2 scenes (`00_MainMenu.unity`, `01_GreyboxBattle.unity`), result Succeeded, 0 errors, 24 warnings, build 137.7 s, exe `GreyRidgeFrontline_R6_Win64.exe` (build dir 197 files / 737,229,903 bytes; principal exe 575,488 bytes, sha256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`). `developmentBuild=false`, `enableFrameTimingStats=true`.

3 sequential WMI-launched rounds (1920×1080 exclusive, real player, `round6_perf_run.ps1`); each round keeps `r4_pc_verify.json` + `perf_raw_*.csv`:

| Round | Production max ms | Sustained Combat max ms | Combat max ms | allOk |
|---|---:|---:|---:|---|
| 1 | 30.86 (frame 626) | 29.32 (frame 496) | 28.61 (frame 703) | true |
| 2 | 28.47 (frame 420) | 29.83 (frame 1384) | 25.09 (frame 317) | true |
| 3 | 44.31 (frame 556) | 32.18 (frame 568) | **52.10 (frame 391)** | true |

- Windows Production: **PASS** (3/3 rounds max <50 ms).
- Windows Sustained Combat: **PASS** (3/3 rounds max <50 ms).
- Windows Combat: **PARTIAL** — round 3 frame 391 has deltaMs 52.10 / mainThreadMs 52.45, while cpuFrameTimeMs 16.67 and gpuFrameTimeMs 15.00 and drawCalls 879; this is an isolated main-thread scheduling stall (likely external CPU contention), not a rendering-cost regression. Raw CSV retained; no round deleted; no quality reduction applied.
- Round-1 idle_base first frame max 91.86 ms is startup frame 0 and is not a target scenario; all target scenarios in round 1 are <50 ms.
- Comparison to R5 Production 84.88 / 55.78 / 43.72 ms: R6 clean Release build shows substantial improvement; Sustained Combat already <50 ms in R5 and remains <50 ms; Combat now met <50 ms in 2 of 3 rounds (round 3 outlier).

---

## 11. Track J — PlayMode single-process stability

- Final 3 consecutive full single-process runs (no test filter, all tests in one process, complete NUnit XML + clean exit code 0):
  - `final4c`: Passed 74/74, failed 0, skipped 0, duration 145.50 s, elapsed 206.7 s, XML complete.
  - `final4d`: Passed 74/74, failed 0, skipped 0, duration 138.48 s, elapsed 193.7 s, XML complete.
  - `final4e`: Passed 74/74, failed 0, skipped 0, duration 136.23 s, elapsed 193.4 s, XML complete.
- Earlier passing controls `final2` and `final3`: 74/74 Passed with XML (kept as earlier_pass evidence).
- Earlier intermittent stalls (kept as historical logs): `final1` (stopped after `TANK_MANUAL_TARGET dist=22.0`), `final4` (stopped after `TANK_MANUAL_TARGET dist=99.0`, scene 63-era), `final4b` (stopped after `[P1Perf] fps=25.7 ... frameMaxMs=593.1`, scene 69); hung runs produced no XML; logs retained under `J_PLAYMODESTABILITY/logs/historical_hang_*`.
- Environment finding: AssetImportWorkerHW0/HW1 logs show `Failed to initialise UDS client in the Editor: the data store's shared state, created by another Unity process for this project, is unusable. Fatal Error!`; UDS log shows `Failed to open database: 6` / `Failed to initialise database`. `-refreshImportMode InProcess` did NOT stop standby worker startup or the UDS failure; it is not used in the final command. A backup of `Library/DataStore` was moved to `out/round6_logs/DataStore_backup_before_udsreset` and rebuilt once; the final 3 runs passed afterward, but the root cause is not conclusively isolated (no cdb/windbg on host; earlier procdump dump kept locally only, 5.47 GB). Main-thread stack was not symbolized; exact stopped log lines and test names are preserved in retained hang logs.
- Verdict: **PARTIAL** — the 3-consecutive-XML criterion is met, but earlier intermittent stalls were observed and true root cause closure is incomplete. No test was removed, skipped or weakened.

---

## 12. Track K — Android Shader warning verification

- Build record (`K_ANDROID_SHADER/android_build_record.json`): `result=Succeeded`, `totalErrors=0`, `totalWarnings=1`, `buildSeconds=1260.8`, Unity 6000.7.0f1, `BuildOptions=None (Release)`, scripting backend IL2CPP, target architecture ARM64, graphics APIs OpenGLES3;Vulkan, minSdk 29, targetSdk 36, scenes `00_MainMenu.unity;01_GreyboxBattle.unity`. Signing is Unity debug keystore (`useCustomKeystore=false`, development QA only, not a production store-signed package).
- APK: `Builds/Round6/Android/GreyRidgeFrontline_R6_v0.45-dev_arm64_release.apk`, **197,252,404 bytes**, SHA-256 `8872844cca57b8ee4cb9084fa174d8a98ba4e9807266db9f4337cab76fc1badb` (matches build record). ABI list: `arm64-v8a` only (no `armeabi-v7a`). Versus Round 5 APK 164,542,046 bytes: +32,710,358 bytes (+19.88%); this size growth is recorded as an open issue, not hidden.
- Build attempts (all logs retained): first attempt hung inside the player build at `[OnDemand] Worker 2 ... timed out connecting with editor - while handling importAddress Guid(0000...)` and was terminated (`r6_build_android_hang_attempt1.log`); second attempt was killed by the wrapper's stall watchdog during long silent native compilation and is retained (`r6_build_android_stall_attempt1.log`); the third attempt (with `-refreshImportMode InProcess`, stall tolerance raised to 1200 s) produced the build record and APK (`r6_build_android_final_attempt1.log`). During the successful attempt one `[OnDemand] Worker 0 ... timed out connecting` line was logged, but compilation/Gradle continued and succeeded. After the APK and `android_build_record.json` were written, the Unity process lingered during shutdown and was terminated, so the wrapper exit code was 1 even though the build record is `Succeeded` and the APK hash matches. This is reported as-is.
- Shader warnings from the real successful build log (`K_ANDROID_SHADER/android_build_real.log`): exactly **4** lines of `WARNING: Shader Unsupported: 'Hidden/Universal Render Pipeline/Terrain/Lit (Base Pass)' - All subshaders removed` / `WARNING: Shader Unsupported: 'Universal Render Pipeline/Terrain/Lit' - All subshaders removed` (lines 444, 447 and 1108, 1111, duplicated around the Editor's initial asset import and post-cache-purge import before the player build).
- What was done: in-memory build-time suppression (`includeTerrainShaders=false`, runtime/default terrain detail shaders nulled, default terrain lit material nulled immediately before `BuildPipeline.BuildPlayer`, without `SaveAssets`); dedicated Android terrain-shader stripping/exclusion in the build script; legacy backup textures trimmed (source PNGs retained); `r6_android_shader_suppression.json`, `r6_android_texture_trim.json`, `r6_texture_importer_audit.json` published.
- Impact boundary: the APK contains **0** `Terrain/Lit` / `Universal Render Pipeline/Terrain` string hits across 1,144 `assets/bin/Data` entries; the game's runtime ground is a continuous mesh rendered with `Universal Render Pipeline/Lit` (`P1BattlefieldArt.cs`), not Unity's Terrain/Lit shader. However, the 4 `Shader Unsupported` warnings are **NOT eliminated** from the real build log: they originate during Editor asset import of URP's built-in Terrain/Lit shader resource, which URP Editor reload keeps re-registering, and no on-device runtime test was possible (adb shows no devices). Therefore Android Shader is **PARTIAL**, not PASS; the warnings are a record-only/import-stage explanation, not claimed as fully resolved.
- Android real-device validation: **BLOCKED** — `adb devices` returns no attached device/emulator.
- Verdict: **PARTIAL** (build succeeded and APK verified, but 4 `Shader Unsupported` warnings remain in the real log; real-device validation BLOCKED).

---

## 13. Track L — PC UI & Android UI regression

- PC UI: default uGUI (no `-p1ugui`), 14 icons, production queue, build, tech, unit commands, minimap; technical regression only, no large redesign.
- PC captures: 4 resolutions (`round6_ui_pc` 1920×1080, `_1600` 1600×900, `_1280` 1280×720, `_2560` 2560×1440), 8 states each; all exit 0; metrics in `out/round6_metrics/ui_metrics.json/.md`.
- Result: all four resolutions 8/8 states PASS; HUD union 4.08%–24.21%; core battle zone occlusion 0.000%; 0 out-of-view controls; 0 undersized controls. Verdict: **PASS** (technical/layout regression).
- Android UI: independent 800×360 dp layout capture requires `-p1ugui-android`; first attempt without that flag was invalid (clicks handled=false, exit 2) and was rerun with the correct flag: all 7 states PASS in Editor layout metrics (including toast transient + steady; area 11.26%–37.27%, controls ≥48 dp, no out-of-view). Real device not attached (adb empty), so Android UI verdict remains **BLOCKED**.

---

## 14. Track M — Automated tests

- EditMode: **399/399 Passed**, 0 failed, 0 skipped (duration 4.03 s), `M_BUILD_TESTS/editmode_results_final.xml`; baseline R5 394/394 preserved plus R6 regressions.
- PlayMode full single-process: final 3 consecutive runs 74/74 Passed each with complete XML (`J_PLAYMODESTABILITY/playmode_r1..r3.xml`, logs copied); baseline isolation 74/74 preserved.
- No existing test deleted, skipped or assertion rewritten. Coverage includes ground/road/vegetation/rocks/houses/ruins/production/pathfinding/combat/LOD/UI/warmup regressions.

---

## 15. Track N — Formal project protection

- `out/round6_evidence/protection_verification.json`: formal branch `wp/integrate-v035`, formal HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`, `status_short_count=37`, `checked_entries=917`, `mismatches=0`, `missing_entries=[]`, `formal_matches_baseline=true` → **PASS**.
- All development occurred only in `E:\Game_AI_Agent\GreyRidgeGame_DEV01` on `dev/gr-dev-01-production`. No push/merge/rebase/commit to formal project. Historical assets and evidence were not deleted.
- Single MainAgent only; no sub-agents. No user desktop/Chrome/keyboard/mouse automation.

---

## 16. Track O — Local Git commit & public evidence

- Local DEV01 commit: `85eca1c944b894749c5a226c69a52797d4e4b160` on `dev/gr-dev-01-production` (subject: `GR-DEV-01 R6: V8 ground, R6 vegetation/rock/house/ruin samples, R5.3 refinement, warmup/tests/build scripts and evidence`); worktree clean after commit; base was R5 `8b9da51115d91a766d64972834d8b10d7339a159`.
- Public evidence: repository `MercedeMir/GreyRidge-P0-01-Review-Readable`, branch `gr-dev-01-round6`, directory `GR_DEV_01_ROUND6/`. Raw entry points:
  - Report: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/GR-DEV-01-ROUND6-FINAL-REPORT.md`
  - Index: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/PUBLIC_INDEX.md`
  - Machine index: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6/PUBLIC_INDEX.json`
- Public branch: `gr-dev-01-round6` (created from existing `gr-dev-01-round5` tip `6baf56c3ec98ac4e12fa60c7c26acfe45784da0a`; no existing branch rewritten). Initial publication commit for the complete `GR_DEV_01_ROUND6/` directory: `0dcd4a06becdb3ca3ce517986ee1dbf1351d476c`. Final branch HEAD after the report/index closeout update and full anonymous verification are recorded in `GR-DEV-01-ROUND6-PUBLISH-CLOSEOUT.md` (a Git commit cannot contain its own SHA).
- Published evidence totals at initial publication commit: **224 files**, **269,978,001 bytes** in `GR_DEV_01_ROUND6/` (index covers 221 tracked payload files; `PUBLIC_INDEX.json`, `PUBLIC_INDEX.md`, `sha256sums.txt` are the metadata entries).
- Anonymous read-back procedure: fresh `git clone --depth 1 --branch gr-dev-01-round6` from `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable.git` with no credentials/proxy env, byte-size + SHA-256 comparison for every file against the local package, raw.githubusercontent.com HTTP checks for report/index/key evidence files, and `git ls-remote` comparison of all pre-existing branches. The result (allOk) and final public branch HEAD are recorded in `GR-DEV-01-ROUND6-PUBLISH-CLOSEOUT.md` and `N_PROTECTION_GIT`/local `out/round6_evidence/public_readback_verification.json`. Publication is not claimed as independent acceptance and does not change any art verdict.

All 26 visual PNGs are real Unity 1920×1080 renders (no AI retouching/compositing/fabrication); performance CSV/JSON are real Release-player outputs; PlayMode XMLs/logs and build logs are real. Additional local non-public artifacts retained: `out/round6_logs/DataStore_backup_before_udsreset` (cache backup), `out/round6_logs/hang_final1_pid3672.dmp` (local dump, not published), `out/round6_logs/uds_lock_backup`.

---

## 17. Remaining issues / honest limitations

1. All visual items (ground, vegetation, rocks, road, houses, ruins, V14 R5.3, overall unity) remain **PARTIAL**; the integrated RTS picture still reads stylized/illustrative, not Defilade photoreal final quality. No visual PASS is self-awarded.
2. Windows Combat round 3 max 52.10 ms >50 ms; Production and Sustained Combat pass 3/3 rounds.
3. PlayMode final 3 consecutive runs pass with full XML; earlier intermittent stall root cause not conclusively proven; AssetImportWorker UDS init failure remains an environment-level issue.
4. Android Shader is **PARTIAL**: the Release APK builds and APK audit shows 0 Terrain/Lit string hits, but the real final build log still contains 4 `Shader Unsupported ... Terrain/Lit ... All subshaders removed` warnings at Editor import stage; without a real device the runtime harmlessness is not proven. Android APK grew to 197,252,404 bytes (+19.88% vs R5). Build wrapper exit code was 1 due to Unity lingering on shutdown after the successful record/APK were written; build record `Succeeded` and APK SHA-256 matched.
5. Android real-device UI/gameplay validation remains **BLOCKED** (no device attached).
6. P1 has not been started; this round does not declare any formal milestone or independent acceptance PASS.

Android Shader verdict detail: **PARTIAL** — real Release IL2CPP ARM64 APK `Succeeded` (197,252,404 bytes; SHA-256 `8872844cca57b8ee4cb9084fa174d8a98ba4e9807266db9f4337cab76fc1badb`), 0 Terrain/Lit string hits in 1,144 APK `assets/bin/Data` entries, but 4 `Universal Render Pipeline/Terrain/Lit` / `Hidden/... (Base Pass)` `Shader Unsupported - All subshaders removed` warnings remain in the real build log at Editor import lines 444/447/1108/1111, and no Android device is attached (Android UI / real-device validation **BLOCKED**). Round 6 remains **PARTIAL** overall; no art PASS is self-awarded.