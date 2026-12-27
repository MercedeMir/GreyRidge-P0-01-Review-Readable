# GR-P0-06 本地提交记录（正式工程 · GR-P0-06R 纠错版）

> 纠错说明：本文件原先在主提交 SHA 处保留了未替换的占位符（GR-P0-06R 审查指出）。现依据 `git show` / `git log` 实际核验结果逐项更正，不重写任何历史提交、不伪造 Git HEAD。原 GR-P0-06 文件其余内容与历史证据保持原样。

- 工程：E:\Game_AI_Agent\GreyRidgeGame
- 正式分支：wp/integrate-v035
- 进入基线：ce35eaa613d85ef019d8a85305966d6777031cde（GR-P0-05 证据补提交）
- GR-P0-06 结束 HEAD：82fcdb76fe2c72fe5705d3192e1d03003b8cc01e
- 纠错时工作区 HEAD：82fcdb76fe2c72fe5705d3192e1d03003b8cc01e
- 正式工程未 Push / 未 Merge / 未 Rebase；未启动 P1；Android 保持 BLOCKED；未自签任何美术 / 整体战场 / GR-P0 PASS。

## 1. GR-P0-06 三个本地提交及其父子关系（已核验存在且为同一提交链）

| 顺序 | 用途 | 提交 SHA | 父提交 | 提交时间 (+08:00) | 文件数 |
|---|---|---|---|---|---|
| 1 | 主提交：视觉精修/脚本/证据 | 00e826737cfec46dcc0f3338a44d0db4d67182f1 | ce35eaa613d85ef019d8a85305966d6777031cde | 2026-12-28T00:57:29+08:00 | 225 |
| 2 | 证据补提交：提交记录与哈希清单 | 0852206b40fb1290e94feaac8a93d19c9c6753ef | 00e826737cfec46dcc0f3338a44d0db4d67182f1 | 2026-12-28T00:58:05+08:00 | 5 |
| 3 | 匿名回读记录 | 82fcdb76fe2c72fe5705d3192e1d03003b8cc01e | 0852206b40fb1290e94feaac8a93d19c9c6753ef | 2026-12-28T01:03:08+08:00 | 1 |

三个提交逐级父子相接：`ce35eaa → 00e8267 → 0852206 → 82fcdb7`，无历史重写。

### 1.1 主提交 00e826737cfec46dcc0f3338a44d0db4d67182f1（225 文件）

- message：`GR-P0-06: final battlefield visual polish, terrain shadow, V5 ground, settlement dressing, VFX decal fix and verification evidence`
- 文件数：225（由 `git diff-tree --no-commit-id --name-only -r 00e8267` 核验）
- 仅含 GR-P0-06 授权路径：4 个 Assets/_Project/Scripts 修改、1 个 Assets/Editor/P0Verification 构建脚本、V5 地表 PNG+meta、Tools/Blender/P0_06/gen_p006_ground.py、Docs/Evidence/GR_P0_06/ 证据。
- 未使用 `git add -A` / `git add .`；未包含 README.md、PC_RPAsset、Mobile_RPAsset 及历史未跟踪目录/文件。
- 变更路径（225）：
```text
Assets/Editor/P0Verification/GreyRidgeP005Build.cs
Assets/_Project/Resources/P1Battlefield/Tex_P1GroundPBR_Base_V5.png
Assets/_Project/Resources/P1Battlefield/Tex_P1GroundPBR_Base_V5.png.meta
Assets/_Project/Scripts/Runtime/P1/P1BattlefieldArt.cs
Assets/_Project/Scripts/Runtime/P1/P1BattlefieldMap.cs
Assets/_Project/Scripts/Runtime/P1/P1CombatVfx.cs
Assets/_Project/Scripts/Runtime/QA/GRP0_05Verify.cs
Docs/Evidence/GR_P0_06/00_PREFLIGHT/GR_P0_06_EXECUTION_ORDER.md
Docs/Evidence/GR_P0_06/00_PREFLIGHT/V5_preview.png
Docs/Evidence/GR_P0_06/00_PREFLIGHT/git_head_start.txt
Docs/Evidence/GR_P0_06/00_PREFLIGHT/git_status_start.txt
Docs/Evidence/GR_P0_06/00_PREFLIGHT/protected_hashes_start.csv
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_building_closeup_Legacy_P0_04.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_building_closeup_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_overview_Legacy_P0_04.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_overview_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_road_Legacy_P0_04.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_road_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_ruins_Legacy_P0_04.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_ruins_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_vegetation_Legacy_P0_04.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_vegetation_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1600x900_overview_Legacy_P0_04.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/AB_1600x900_overview_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_AB_1280x720_building_closeup_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_AB_1280x720_overview_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_AB_1280x720_road_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_AB_1280x720_ruins_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_AB_1280x720_vegetation_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_AB_1600x900_overview_P0_05.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_blue_red_battlefield_wide.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_crater_46_33_near.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_crater_46_33_rts.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_crater_90_62_near.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_highland_NC_front.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_highland_NC_rts.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_highland_NW_elevated.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_highland_NW_front.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_highland_NW_rts.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_house_A_Farmhouse_elevated.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_house_A_Farmhouse_front.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_house_B_BrickWorkshop_elevated.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_house_B_BrickWorkshop_front.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_house_C_StoneTownhouse_elevated.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_house_C_StoneTownhouse_front.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_houses_north_row.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_houses_south_row.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_material_concrete_pad.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_material_grass.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_material_mud_crater_soil.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_material_plaza.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_road_mid.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_road_near.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_road_rts.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_ruin_North_near.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_ruin_South_near.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_vegetation_north_near.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_vegetation_north_rts.png
Docs/Evidence/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06/P05_vs_P06_ENV_vegetation_west_near.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/ENV_highland_NC_elevated.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/ENV_highland_NC_front.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/ENV_highland_NC_rts.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/ENV_highland_NW_elevated.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/ENV_highland_NW_front.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/ENV_highland_NW_rts.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/P006_highland_NC_loose_shadowcheck.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/P006_highland_NC_slope_close.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/P006_highland_NW_loose_shadowcheck.png
Docs/Evidence/GR_P0_06/02_TERRAIN_HIGHLAND/P006_highland_NW_slope_close.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_material_concrete_pad.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_material_grass.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_material_mud_crater_soil.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_material_plaza.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_vegetation_north_near.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_vegetation_north_rts.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_vegetation_northbelt_rts.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_vegetation_west_near.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/ENV_vegetation_west_rts.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/P006_meadow_near.png
Docs/Evidence/GR_P0_06/03_GROUND_AND_VEGETATION/P006_meadow_rts.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_crater_46_33_near.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_crater_46_33_rts.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_crater_90_62_near.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_crater_90_62_rts.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_road_loop_mid.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_road_mid.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_road_near.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_road_rts.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_ruin_East_rts.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_ruin_North_near.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_ruin_North_rts.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_ruin_South_near.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/ENV_ruin_West_near.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/P006_crater_low_angle.png
Docs/Evidence/GR_P0_06/04_ROADS_CRATERS_RUINS/P006_road_edge_near.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_A_Farmhouse_elevated.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_A_Farmhouse_front.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_A_Farmhouse_rts.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_A_Farmhouse_side.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_B_BrickWorkshop_elevated.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_B_BrickWorkshop_front.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_B_BrickWorkshop_rts.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_B_BrickWorkshop_side.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_C_StoneTownhouse_elevated.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_C_StoneTownhouse_front.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_C_StoneTownhouse_rts.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_house_C_StoneTownhouse_side.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_houses_north_row.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/ENV_houses_south_row.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/P006_house_A_settlement.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/P006_house_A_settlement_oblique.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/P006_house_B_settlement.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/P006_house_B_settlement_oblique.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/P006_house_C_settlement.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/P006_house_C_settlement_oblique.png
Docs/Evidence/GR_P0_06/05_HOUSES_SETTLEMENT/P006_house_settlement_row.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_AllThree_Blue_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_AllThree_Red_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_BlueRed_battlefield_sameframe.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Blue_elevated.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Blue_front.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Blue_road_connection.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Blue_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Blue_side.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Blue_terrain_fusion.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Red_elevated.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Red_front.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Red_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V14_Red_side.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Blue_elevated.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Blue_front.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Blue_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Blue_side.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Red_elevated.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Red_front.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Red_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15A_Red_side.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Blue_elevated.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Blue_front.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Blue_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Blue_side.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Blue_terrain_fusion.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Red_elevated.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Red_front.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Red_rts.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/BF_V15B_Red_side.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/ENV_blue_red_battlefield_wide.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V14_R4_BlueRed_same_frame.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V14_R4_elevated_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V14_R4_elevated_Red.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V14_R4_front_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V14_R4_front_Red.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V14_R4_game_rts_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V14_R4_side_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15A_R4_BlueRed_same_frame.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15A_R4_elevated_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15A_R4_elevated_Red.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15A_R4_front_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15A_R4_front_Red.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15A_R4_game_rts_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15A_R4_side_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15B_R4_BlueRed_same_frame.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15B_R4_elevated_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15B_R4_elevated_Red.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15B_R4_front_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15B_R4_front_Red.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15B_R4_game_rts_Blue.png
Docs/Evidence/GR_P0_06/06_R4_IN_SCENE/V15B_R4_side_Blue.png
Docs/Evidence/GR_P0_06/07_HUD_AND_FLOW/PC_run_1280x720_battle.png
Docs/Evidence/GR_P0_06/07_HUD_AND_FLOW/PC_run_1280x720_battle_R4_scene.png
Docs/Evidence/GR_P0_06/07_HUD_AND_FLOW/PC_run_1280x720_settlement.png
Docs/Evidence/GR_P0_06/07_HUD_AND_FLOW/PC_run_1280x720_tech_expanded.png
Docs/Evidence/GR_P0_06/07_HUD_AND_FLOW/PC_run_1600x900_battle.png
Docs/Evidence/GR_P0_06/07_HUD_AND_FLOW/PC_run_1600x900_tech_expanded.png
Docs/Evidence/GR_P0_06/08_PERFORMANCE/PERF_combat_effects.png
Docs/Evidence/GR_P0_06/08_PERFORMANCE/PERF_multi_units.png
Docs/Evidence/GR_P0_06/08_PERFORMANCE/PERF_static_battlefield.png
Docs/Evidence/GR_P0_06/08_PERFORMANCE/perf_metrics.json
Docs/Evidence/GR_P0_06/08_PERFORMANCE/runtime_key_log_excerpt.txt
Docs/Evidence/GR_P0_06/09_TESTS/compilecheck_p006_attempt2/job_result.json
Docs/Evidence/GR_P0_06/09_TESTS/compilecheck_p006_attempt2/unity.log.gz
Docs/Evidence/GR_P0_06/09_TESTS/editmode_p006_attempt2/editmode.xml
Docs/Evidence/GR_P0_06/09_TESTS/editmode_p006_attempt2/job_result.json
Docs/Evidence/GR_P0_06/09_TESTS/editmode_p006_attempt2/unity.log.gz
Docs/Evidence/GR_P0_06/09_TESTS/failed_build_attempts_summary.txt
Docs/Evidence/GR_P0_06/09_TESTS/playmode_full_p006_attempt2/job_result.json
Docs/Evidence/GR_P0_06/09_TESTS/playmode_full_p006_attempt2/playmode.xml
Docs/Evidence/GR_P0_06/09_TESTS/playmode_full_p006_attempt2/unity.log.gz
Docs/Evidence/GR_P0_06/09_TESTS/playmode_targeted_p006_attempt1_FAILED/failure_record.txt
Docs/Evidence/GR_P0_06/09_TESTS/playmode_targeted_p006_attempt1_FAILED/job_result.json
Docs/Evidence/GR_P0_06/09_TESTS/playmode_targeted_p006_attempt1_FAILED/playmode_targeted.xml
Docs/Evidence/GR_P0_06/09_TESTS/playmode_targeted_p006_attempt3/job_result.json
Docs/Evidence/GR_P0_06/09_TESTS/playmode_targeted_p006_attempt3/playmode_targeted.xml
Docs/Evidence/GR_P0_06/09_TESTS/playmode_targeted_p006_attempt3/unity.log.gz
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/README_LOGS.txt
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/build_attempt18/job_result.json
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/build_attempt18/pc-build-record.json
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/build_attempt18/unity.log.gz
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/command.txt
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/pc_run_result.json
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/perf_metrics.json
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/player.log.gz
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/verify.json
Docs/Evidence/GR_P0_06/10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/verify.log.gz
Docs/Evidence/GR_P0_06/11_SOURCE_ARTIFACTS/Tex_P1GroundPBR_Base_V5.png
Docs/Evidence/GR_P0_06/11_SOURCE_ARTIFACTS/gen_p006_ground.py
Docs/Evidence/GR_P0_06/11_SOURCE_ARTIFACTS/source_changes.patch
Docs/Evidence/GR_P0_06/11_SOURCE_ARTIFACTS/source_changes_stat.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_branch.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_head_before_commit.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_head_start.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_status_before_commit.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_status_porcelain_before_commit.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_status_start.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/process_cleanup_summary.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/processes_final.csv
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/protected_hashes_final.csv
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/protected_hashes_final_summary.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/protected_hashes_start.csv
Docs/Evidence/GR_P0_06/13_HASHES/GR_P0_06_SHA256SUMS.txt
Docs/Evidence/GR_P0_06/13_HASHES/source_asset_sha256.csv
Docs/Evidence/GR_P0_06/14_GITHUB_READBACK/readback_verification.json
Docs/Evidence/GR_P0_06/GR_P0_06_CLOSEOUT_REPORT.md
Docs/Evidence/GR_P0_06/REVIEW_ACCESS_INDEX.md
Tools/Blender/P0_06/gen_p006_ground.py
```

### 1.2 证据补提交 0852206b40fb1290e94feaac8a93d19c9c6753ef（5 文件）

- message：`GR-P0-06: add local commit protection records and refresh evidence hash manifest`
- 变更路径（5）：
```text
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/commit_files.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/commit_info.md
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_head_after_commit.txt
Docs/Evidence/GR_P0_06/12_GIT_PROTECTION/git_status_after_commit.txt
Docs/Evidence/GR_P0_06/13_HASHES/GR_P0_06_SHA256SUMS.txt
```

### 1.3 匿名回读提交 82fcdb76fe2c72fe5705d3192e1d03003b8cc01e（1 文件）

- message：`GR-P0-06: record anonymous GitHub readback verification result`
- 变更路径（1）：
```text
Docs/Evidence/GR_P0_06/14_GITHUB_READBACK/readback_verification.json
```

## 2. 未提交工作区状态（GR-P0-06 结束时，仅用户原有改动）

- 已修改（tracked）：`Assets/Settings/Mobile_RPAsset.asset`、`Assets/Settings/PC_RPAsset.asset`、`README.md`。
- 未跟踪：用户历史目录/文件（`Docs/Evidence/GR_P0_02/`、`Docs/Evidence/VISUAL14E/`、`Assets/Editor/P0Verification/GreyRidgeP0Build.cs*`、`Tools/Blender/P0_04_R2/`、`Tools/Blender/P0_05/__pycache__/`、V14/V15A/V15B 历史工作文件、`hello2.txt` 等）。
- 未将上述用户改动混入 GR-P0-06 三个提交；未执行清理未跟踪文件命令。
- 完整状态快照见 `git_status_after_commit.txt` 与 GR_P0_06R 的 `00_PREFLIGHT/git_status_start_porcelain_uall.txt` / `user_uncommitted_snapshot.csv`。

## 3. 保护文件最终哈希（8/8 MATCH）

| 文件 | 基线 SHA-256 | GR-P0-06 最终 SHA-256 | 状态 |
|---|---|---|---|
| Assets/Settings/PC_RPAsset.asset | 4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA | 4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA | MATCH（Unity 改写后按基线恢复） |
| Assets/Settings/Mobile_RPAsset.asset | 78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6 | 78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6 | MATCH（未变） |
| Assets/Settings/UniversalRenderPipelineGlobalSettings.asset | 72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5 | 72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5 | MATCH（Unity 改写后按基线恢复） |
| ProjectSettings/ProjectSettings.asset | 6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541 | 6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541 | MATCH（构建/Editor 写回后恢复基线） |
| ProjectSettings/EditorBuildSettings.asset | 47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6 | 47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6 | MATCH（未变） |
| BuildConfig/version-counter.json | 397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709 | 397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709 | MATCH（未变） |
| Assets/_Project/Scenes/00_MainMenu.unity | 61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270 | 61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270 | MATCH（未变） |
| Assets/_Project/Scenes/01_GreyboxBattle.unity | 368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7 | 368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7 | MATCH（未变） |

## 4. 公开审查仓库记录

公开仓库 `MercedeMir/GreyRidge-P0-01-Review-Readable` 的 `GR_P0_06/` 另行提交，不属于正式工程 Git。该公开副本中的本文件同样由 GR-P0-06R 纠错发布；旧 `GR_P0_06/14_GITHUB_READBACK/readback_verification.json` 为纠错前历史快照，GR-P0-06R 在 `GR_P0_06R/01_BUILD_PROVENANCE/` 与 `GR_P0_06R/06_GITHUB_READBACK/` 记录本文件旧/新哈希与纠错说明。
