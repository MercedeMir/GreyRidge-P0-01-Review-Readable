# GR-DEV-01 Round 1 — V14 Armor Factory R5 Public Review Entry

- Project: Grey Ridge / 灰脊战线
- Review target: GR-DEV-01 Round 1 (Tasks A–E; V14 Armor Factory R5 actual 3D rebuild + Unity integration + real Unity captures)
- 执行主体：Doubao Work MainAgent（唯一 MainAgent，无子智能体）
- 开发分支：`dev/gr-dev-01-production`（isolated worktree `E:\Game_AI_Agent\GreyRidgeGame_DEV01`）
- 开发基线 HEAD：`90dde4078dbe311ead4e6c92a214cd12d2270012`
- 本轮开发提交（local only，未 Push 正式工程）：`bf3bf4408ae5305ae3b333c42edfa8251a5e47b1`
- 公开证据分支：`gr-dev-01-round1`（独立于既有 `main` / `gr-a-01` 等分支，未改历史证据）
- 最终自报状态：**READY_FOR_REVIEW / PARTIAL（仅可提交独立审查，不代表 ChatGPT PASS，不代表 GR-DEV-01 完成）**

## 1. What was actually produced

- **Real 3D model (Blender 4.2.3 → FBX → Unity Prefab)**:
  - `Assets/GreyRidge/Art/Resources/P1Buildings/R5/ArmorFactory_R5_LOD{0,1,2}.fbx`
  - `Assets/GreyRidge/Art/Resources/P1Buildings/R5/ArmorFactory_R5.prefab`
  - LOD0 8,504 tris / 5,098 verts；LOD1 4,250 tris；LOD2 456 tris；9 材质槽；LODGroup 3 级（0.30/0.10/0.03）；BoxCollider (8.022 × 5.020 × 5.020 m)；运行时 0.92 缩放后 bounds ≈ 7.38 × 4.62 × 4.62 m
  - 结构：双坡立边咬合金属屋面主厂房、屋顶通风天窗、2 处采光板、HVAC、3 个涡轮通风帽、正面卷帘大门+雨棚+装卸平台+箱堆/帆布、右侧附楼+外挂爬梯+屋顶检修口/天线/双日间油箱、后侧锅炉附房+双烟囱、左山墙窗带/百叶/外露钢架/低位管架
- **31 张 PBR 贴图**：`Assets/GreyRidge/Art/Textures/Buildings/R5/V14/`（Body 2048、Roof/Concrete 1024、其余 512；Base/Normal/Mask；Mask RGBA: R=Metallic, G=AO, B=1.0, A=Smoothness=1-Roughness）；PC Standalone BC7，Android ASTC_4x4（当前仅设置平台 override）
- **13 个 URP/Lit 材质**：`Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R5/V14/`（蓝/红 Body、Roof、Stripe，Concrete/Concrete_Red/Metal/Dark/Wood/Glass/Canvas）
- **Runtime integration (minimal)**: `P1Base.cs` 优先加载 R5 prefab（R5→R4→R3→R2 回退）、0.92 scale、R5 专用烟囱/受损烟锚点；`P1BaseArt.cs` 增加 R5/V14 材质路径
- **Old assets preserved**: R2/R3/R4 资产及正式工程工作区未改

## 2. Real Unity evidence (no AI retouch)

### 2.1 Unity EditMode URP Lab (same R5 prefab + real R5 materials; 1600×900, 16/16 rendered)
- [Blue hero quarter](V14_R5/lab_render/01_blue_hero_quarter.png)
- [Blue RTS standard](V14_R5/lab_render/02_blue_rts_standard.png)
- [Blue RTS mid oblique](V14_R5/lab_render/03_blue_rts_mid_oblique.png)
- [Blue rear boiler & chimney](V14_R5/lab_render/04_blue_rear_boiler_chimney.png)
- [Blue front dock closeup](V14_R5/lab_render/05_blue_front_dock_closeup.png)
- [Blue annex side closeup](V14_R5/lab_render/06_blue_annex_side_closeup.png)
- [Blue roof HVAC closeup](V14_R5/lab_render/07_blue_roof_hvac_closeup.png)
- [Blue ground low angle](V14_R5/lab_render/08_blue_ground_low_angle.png)
- [Blue LOD1 far RTS](V14_R5/lab_render/09_blue_lod1_far_rts.png)
- [Blue LOD2 very far](V14_R5/lab_render/10_blue_lod2_vfar.png)
- [Red hero quarter](V14_R5/lab_render/11_red_hero_quarter.png)
- [Red RTS standard](V14_R5/lab_render/12_red_rts_standard.png)
- [Red front dock closeup](V14_R5/lab_render/13_red_front_dock_closeup.png)
- [Red rear boiler & chimney](V14_R5/lab_render/14_red_rear_boiler_chimney.png)
- [Both teams RTS overview](V14_R5/lab_render/15_both_teams_rts_overview.png)
- [Blue overcast lighting](V14_R5/lab_render/16_blue_overcast_lighting.png)
- Metadata: [render_metadata.json](V14_R5/lab_render/render_metadata.json)；Note: `activeTris=13210` in metadata is sum of all three LOD renderers (8504+4250+456), not GPU-active triangles.

### 2.2 Real PlayMode scene capture (P1ProdCapture PC, 1920×1080, 8 PNG captured)
- [01 Blue factories overview](V14_R5/ingame_pc/01_blue_factories_overview.png)
- [02 Armor factory closeup](V14_R5/ingame_pc/02_armor_factory_closeup.png)
- [03 Artillery factory closeup](V14_R5/ingame_pc/03_artillery_factory_closeup.png)
- [04 Research center closeup](V14_R5/ingame_pc/04_research_center_closeup.png)
- [06 Armor factory producing](V14_R5/ingame_pc/06_armor_factory_producing.png)
- [07 Produced tank at factory](V14_R5/ingame_pc/07_produced_tank_at_factory.png)
- [08 Produced tank moving](V14_R5/ingame_pc/08_produced_tank_moving.png)
- [09 Research center tech](V14_R5/ingame_pc/09_research_center_tech.png)

Runtime logs: [p1prodcap_pc.log extract](V14_R5/logs/p1prodcap_pc.log) (contains `[P1BaseArt] BLD_REMAP team=0 sub=R5/V14/ slots=24 pbr=24 fallback=0`).

## 3. Verification & limitation summary

- Unity version: 6000.7.0f1（batchmode; GPU NVIDIA Quadro K4100M D3D12）
- Compile: passed (warnings only)
- `GRDev01V14R5Setup`: [setup_verification.json](V14_R5/setup_verification.json) + [setup.log](V14_R5/logs/setup.log)；31 texture imports, 13 materials, Prefab saved, PC BC7 Mask channel checks completed
- Lab render: 16/16 `check=PASS`；see [lab.log](V14_R5/logs/lab.log)
- PlayMode capture: 8 real screenshots produced. `05_hud_prod_panel` recorded `HUD_SHOT_EMPTY` in batchmode (screen backbuffer unavailable); red-AI wait phase was truncated because batchmode game clock was extremely slow (~57 game seconds after ~10 minutes; frame_id≈3180). Missing 10–12 screenshots.
- **Not verified**: Android ASTC compressed-data channel consistency (no Android build/platform readback), full EditMode/PlayMode test suites, Windows PC build, Android build/device test (BLOCKED without device), FPS/DrawCall/GPU timing
- Formal project protection: [post_dev_work_formal_protection_verification.json](protection/post_dev_work_formal_protection_verification.json) — 917/917 file hashes match, 37 status entries, HEAD unchanged `90dde4078dbe311ead4e6c92a214cd12d2270012`; [code_changes.patch](protection/code_changes.patch)

## 4. Known visual defects (honest self-audit, not a PASS claim)

1. R5 still reads compact/boxy in standard RTS view: roof dominates, wall detail is small; side walls/annex remain large flat surfaces lacking layered industrial structure compared with commercial-grade RTS assets.
2. Shadow-side annex/boiler walls are very dark blue under PC lighting; texture/normal legibility is weak.
3. Base textures show patchy gray mottling and red rust flecks; may appear noisy up close.
4. In real PlayMode capture, an old scene orange flat-topped mass appears adjacent/right of R5 (not part of R5 prefab; absent in R5 Lab renders and not in R5 material slots). Preliminary diagnosis: pre-existing north settlement/lean-to prop overlapping fixed capture placement (40,64)/(46,68); to be verified next round.
5. No FPS/DrawCall/perf data; no Android evidence.

## 5. File integrity

- Full file manifest with bytes and SHA-256: [evidence_manifest.csv](evidence_manifest.csv)
- Full narrative report: [GR_DEV_01_ROUND1_REPORT.md](GR_DEV_01_ROUND1_REPORT.md)
- All files are anonymous-readable via raw.githubusercontent.com under branch `gr-dev-01-round1`.

## 6. Submission note

This entry is submitted to ChatGPT for independent review. No ChatGPT PASS is claimed. Any execution order returned by ChatGPT must be relayed verbatim to Doubao before further action.