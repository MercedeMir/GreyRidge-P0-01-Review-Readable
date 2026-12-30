# GR-DEV-01-R6-ART-REWORK-02 — Realistic Military Gold Sample Evidence

**Task:** `GR-DEV-01-R6-ART-REWORK-02` · **Status:** **PARTIAL — pending ChatGPT independent visual review** (MainAgent does not declare art PASS; R7 not started; Round 6 not closed)

**Branch:** `gr-dev-01-round6` · **Repo:** `MercedeMir/GreyRidge-P0-01-Review-Readable`  
**Folder:** `GR_DEV_01_ROUND6_ART_REWORK_02`  
**Tree:** https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round6/GR_DEV_01_ROUND6_ART_REWORK_02  
**Evidence commit:** `a49b3cf9e63e44b2f4689dcc9a9c768d4d65c03d` · **Anonymous readback:** **PASS** (125/125 files byte+SHA-256+blob verified via anonymous sparse git clone; 72/72 key+preview targets verified, 7 raw HTTP spot checks; 22/22 Base64 previews decoded to 1280x720 JPEG)  
**Raw base:** `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_ART_REWORK_02/`

## Read first

1. `GR-DEV-01-R6-ART-REWORK-02-FINAL-REPORT.md` — full Chinese final report: what was truly rebuilt vs refined, source/licenses, five viewing ranges, real RTS distance quality, tests, build, performance status, unresolved issues, formal project protection.
2. `PUBLIC_INDEX.md` + `MANIFEST.json` — every file with bytes and SHA-256.
3. `REVIEW_ACCESS/README.md` — 22 independent JPEG previews + single-line Base64 copies for anonymous review (no collage, no watermark, no AI imagery).
4. `CHANGES/MODEL_MATERIAL_RECORD.md` — model/material/asset change classification and residual visual risks.
5. `PROVENANCE/README.md` — 37 CC0 Poly Haven scan FBX + 213 CC0 PBR texture files, sources, authors, licenses, hashes.

## What this round contains

- **22 real Unity 6000.7.0f1 renders** (1920×1080 PNG) from one scene / one lighting / one post stack / one gold-sample zone (`R2_GOLD_SAMPLE_ZONE`, 132 instances, 0 spawn failures): RTS top, RTS oblique, full golden environment, real RTS distance, mid environment fusion, close ground/house/ruin/rocks/broadleaf/conifer/deadwood/shrub, V14 factory front/side/RTS/yard.
- **Truly rebuilt:** `GRGroundR2` ground shader + baked 88 m × 74 m macro maps + 4 world-tiled PBR detail layers + new ground mesh/apron; 37 CC0 scan FBX natural assets (trees, conifers, dead trees, shrubs, ferns, weeds); 17 unique scan rocks; baked road/ruts/crater/yard/soot.
- **Refined, not fully remodelled:** house, ruin, V14 ArmorFactory shell (existing procedural/prefab geometry retained; CC0 PBR material restyle, grey slate roof, ruin footing/rubble increments, factory yard props added). Read the report §3.2 and §9 for the explicit limitation.
- **Legacy objects:** old containers, blue-dome lab and old base buildings are runtime-hidden during capture (500 renderers disabled, not deleted; colliders/functions untouched). They remain in the game map and were not remodelled in this round.
- **Tests:** EditMode 399/399 PASS; PlayMode first attempt 73/74 (one cold-load warmup timeout) then retry 74/74 PASS without code change (both XMLs/logs preserved); shader/resource-reference check PASS (37/37 FBX meshes, 217/217 textures, GroundR2 supported, 0 errors).
- **Windows build:** StandaloneWindows64 Release succeeded (0 errors, 30 warnings, 83.5 s); Android build/tests **NOT RUN**; historical Android Shader Unsupported **not marked resolved**.
- **Performance:** real FPS/frame-time **NOT RUN**; static capture counts only (~4.52 M active triangles, 164 textures, ~2.05 GB estimated runtime texture bytes) and clearly flagged as a heavy bench needing LOD/optimisation before any full-map rollout.
- **Formal project protection:** `E:\Game_AI_Agent\GreyRidgeGame` (`wp/integrate-v035`, HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`) matches frozen baseline; 917/917 hashed entries identical, 0 mismatch/missing; worktrees separated. REWORK-02 was developed only in isolated DEV01 (`dev/gr-dev-01-production`, local commit `a5bd29cd2b938a227779ac7ede932de5eed0b047`, parent `aea4c6f8ad244b128f8af1926dfb13880f7d4c8b` preserved, not pushed to formal project).

## Evidence map

| Path | Contents |
|---|---|
| `SCREENSHOTS/` | 22 raw Unity PNGs + capture manifest + asset metrics |
| `REVIEW_ACCESS/` | 22 independent 1280×720 JPEG previews + 22 single-line Base64 `.txt` + `PREVIEW_MANIFEST.json` |
| `PROVENANCE/` | model/texture/ground license CSVs, JSON register, raw Poly Haven registries, generator scripts |
| `CHANGES/` | changed-file manifest (537 files), model/material record, camera specs, source snapshots |
| `TESTS/` | EditMode XML, PlayMode first-attempt XML, PlayMode retry PASS XML, full logs, summary |
| `SHADER_REFERENCE_CHECK/` | Editor shader/resource-reference check JSON + log |
| `BUILD/` | Windows build record, log, excerpt, verification JSON, Android NOT RUN status |
| `PERFORMANCE/` | static asset-metrics summary + NOT RUN performance status |
| `PROTECTION/` | formal baseline protection verification + DEV01 local commit record |
| `PUBLISH_AND_READBACK.json` | public commit hash + anonymous readback verification (added after publish) |

**Review note:** The 22 PNGs are real Unity renders; JPEG/Base64 previews are independent conversions of individual PNGs. No AI-generated concept art, no contact sheets, no watermarks, and no composite screenshots are used as evidence. Final art judgment belongs to independent ChatGPT visual review.