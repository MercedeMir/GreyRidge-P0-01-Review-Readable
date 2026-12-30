# GR_DEV_01_ROUND6_ART_REWORK_03 — Review package (read me first)

**Task:** 《灰脊战线》GR-DEV-01-R6-ART-REWORK-03 — 写实军事 RTS 黄金样板质量突破与核心建筑结构重建（待机后重新启动核查版）
**Executor:** Doubao Work MainAgent (single agent, no sub-agents). **Date:** 2026-12-31 (UTC+8).
**Repository / branch / folder:** `MercedeMir/GreyRidge-P0-01-Review-Readable` · `gr-dev-01-round6` · `GR_DEV_01_ROUND6_ART_REWORK_03/`
**DEV01 commit (evidence version):** `b02160a7ab5f80fce59ce95b3739aa32b775ce68` on `dev/gr-dev-01-production` (local only; not pushed; 27 files, +2622 lines, worktree clean)
**Formal project (read-only):** `wp/integrate-v035` @ `90dde4078dbe311ead4e6c92a214cd12d2270012` — verified identical to protection baseline (917/917 hashes, status 37 lines)
**Final status of this round:** **PARTIAL** — substantial structural rebuild of the ruin / V14 armor factory / house + GroundR3 terrain bake + fir-crown fix, with all automated tests, Windows build, real-player launch and measured performance passing; but the "hide legacy renderers" approach is NOT solved fundamentally (531 hidden + 267 late legacy props swept), performance (≈4.5 M tris, ≈2.07 GB runtime textures) is not optimised, the R3 gold sample is not yet integrated into the production map/prefabs, Android is NOT RUN, and **art quality is for ChatGPT's independent review to judge — this package signs no art/tech/P0 PASS.**

## Where to start

1. **`GR-DEV-01-R6-ART-REWORK-03-FINAL-REPORT.md`** — the full 17-item report (overnight audit, what changed, ruin/factory/house/ground/vegetation results, real-map integration, renders, tests, build, performance, Android, Git, protection, open issues). Read this first.
2. **`PUBLIC_INDEX.md`** — human-readable index with a direct GitHub link for every screenshot/preview and every key file. **`PUBLIC_INDEX.json`** — same, machine-readable (raw + blob URLs, bytes, sha256).
3. **`SCREENSHOTS/`** — 28 original 1920×1080 PNG rendered by Unity 6000.7.0f1 (not AI, not concept art, not composited). **`PREVIEWS/`** — 1280×720 JPEG q82 previews of the same 28 frames for quick in-browser viewing.
4. **`MANIFEST.json` / `sha256sums.txt`** — sha256 of every file in this package (see note in MANIFEST about the index files themselves).
5. **`PUBLISH_AND_READBACK.json`** — anonymous readback result (see "Publication & readback" below).

## Directory map

| Path | What is inside |
|---|---|
| `GR-DEV-01-R6-ART-REWORK-03-FINAL-REPORT.md` | Full report (17 sections + R2→R3 comparison) |
| `README.md` | This file |
| `PUBLIC_INDEX.md` / `PUBLIC_INDEX.json` | Review index with links |
| `MANIFEST.json` / `sha256sums.txt` | File list + SHA-256 of the whole package |
| `SCREENSHOTS/` (28 PNG, 98.7 MB) | Unity renders: `R1` real gameplay (pre-R3), `A/B` RTS ortho, `C1–C14` close-ups, `D1–D3` mid, `E1` gold full, `F1` RTS distance, `G1–G6` factory |
| `PREVIEWS/` (28 JPG) | 1280×720 previews of the same frames |
| `CAPTURE/` | `rework03_capture_manifest.json` (per-shot sha256/meanRGB), `rework03_asset_metrics.json` (zone metrics), `capture3.log`, `import2.log` |
| `VERIFY/` | `rework03_verify.json` + `verify1.log` — shader / missing script / reference / prefab check (`passed=true`) |
| `TESTS/` | `editmode_results.xml` (399/399), `playmode_results.xml` (74/74), logs, `TEST_SUMMARY.json` |
| `BUILD/` | `pc_build_record.json`, `pc_build.log`, `ANDROID_STATUS.md` (NOT RUN) |
| `PERFORMANCE/` | `r4_pc_verify.json` (13/13 checks + 5 perf scenarios), `perf_measured_windows_player.csv`, `PLAYER_RUN/` (6 player screenshots, 5 raw per-frame CSVs, `player.log`) |
| `PROTECTION/` | `protection_verification.json` (formal project vs baseline) |
| `GIT/` | `dev01_git_commit.json` |
| `CHANGES/` | `CHANGED_FILES_IN_DEV01.csv`, `DEV01_DIFF_FROM_R2.txt`, `CAMERA_SPECS.md` (camera pose per shot, verbatim from source) |
| `ASSETS/` | `asset_inventory.json` (R3 FBX + GroundR3 sha256, 42 slot cases → `PH_*` textures → files, licence notes) |
| `PROVENANCE/` | `PROVENANCE.md`, `TEXTURES_SOURCE_LICENSE_R3_SUBSET.csv` (all CC0 1.0, Poly Haven, pre-existing REWORK-02 imports) |

## Numbers at a glance (all copied from real tool outputs in this package)

- R3 models: `factory_r3` 16,368 tris / 16 slots; `house_r3` 9,216 / 14; `ruin_r3` 15,734 / 11 → 41,318 tris, 41 referenced slots, **0 unmapped**.
- GroundR3 bake: world rect 120 m × 108 m (x −32..88, z −40..68); Albedo 4096×3686, NormalGL/ARM/Control 2048×1843; 0.5 m grid 103,680 tris (+ far apron 51,000 tris).
- R3 zone static metrics (Unity editor capture): instances 135, failures 0, legacy hidden 531 (517 + 14) + 267 late legacy swept, draws (renderers) 292, triangles 4,503,861, vertices 8,833,094, shadow casters 173, textures 164 ≈ 2.07 GB; biggest item `R2_Trees_Forest` 3,751,498 tris (83.3%).
- EditMode **399/399 passed** (6.78 s); PlayMode **74/74 passed** (318.43 s, first try).
- Verify: `passed=true`; GRGroundR2 shader supported, 0 errors, 24 required props present; 37 R2 FBX all with meshes; 221/221 textures load; 7 prefabs 0 missing; scene 0 missing.
- Windows build: Succeeded, Release (non-Development), Mono2x, D3D11, 69.6 s, 0 errors, 34 warnings, 197 files / 797,135,903 B, exe sha256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`.
- Real player (NVIDIA Quadro K4100M, D3D11, 1920×1080, quality PC): `allOk=true`, **13/13 checks**, 6/6 UI clicks handled, tank rollout at 68.55 s; **~59 fps** in all 5 scenarios (CPU frame 16.8–16.9 ms, GPU frame 15.8–16.1 ms, DrawCalls 736–891, SetPass 70–131; `idle_base` includes a 15 s cold-start first frame).
- Not run: Android (no device), and frame-time measurement inside the R3 gold-sample zone (only static editor metrics exist there).

## Publication & readback

Published append-only to `gr-dev-01-round6` with the GitHub Git Data API (base_tree = previous head tree; no history rewrite; no force). `PUBLISH_AND_READBACK.json` (in this folder) records the evidence commit, previous head, anonymous `git ls-remote` head, anonymous partial-clone byte/SHA-256/Git-blob verification of every file, and anonymous `raw.githubusercontent.com` spot checks. It was added in a small metadata follow-up commit whose parent is the evidence commit recorded inside it (the final branch HEAD is that follow-up commit — check with `git ls-remote`).

Raw base: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_ART_REWORK_03/`
Blob base: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-dev-01-round6/GR_DEV_01_ROUND6_ART_REWORK_03/`

## Scope & constraints honoured

- No sub-agents created/called; no automatic operation of the user's desktop, Chrome, keyboard/mouse or GUI; no attachments requested from the user; no new cron job.
- Formal project `E:\Game_AI_Agent\GreyRidgeGame` untouched (read-only, baseline-verified); no push/merge/rebase to it; DEV01 commit stays local.
- No AI-generated imagery used as gameplay evidence; no static estimate presented as measurement; no deletion of earlier evidence (first/second captures kept locally as history).
- R7 was not started; full-map scope was not expanded; no copyrighted / Defilade asset, name or artwork is included.
