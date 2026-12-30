# Camera specs — GRDev01R6Rework03Capture.TickShots (source: DEV01 commit b02160a)

Every shot is rendered by Unity 6000.7.0f1 batchmode, URP PC_RPAsset, 1920x1080, HDR on, MSAA 4x, shadows All (dist 72 m), 4 cascades, sun Euler (43, 324, 0) intensity 1.36, shadow strength 0.74, ambient RGBA(0.55,0.565,0.56,1), post-processing installed. `G(x,z)` in the source = R3 ground height function.

| # | Shot | Camera call (verbatim from source) |
|---|---|---|
| 1 | A_rts_top_gold | `case 0: SetPose(new Vector3(29.5f, 0.3f, 14.5f), 82f, 180f, 25.0f, 96f); Shot("A_rts_top_gold", "A"); break;` |
| 2 | B_rts_oblique_gold | `case 1: SetPose(new Vector3(29.5f, 0.8f, 15.5f), 47f, 192f, 23.0f, 86f); Shot("B_rts_oblique_gold", "B"); break;` |
| 3 | C1_ground_close | `case 2: SetPosePersp(new Vector3(24.3f, G(24.3f, 18.6f) + 0.25f, 18.6f), 18f, 200f, 36f, 4.2f); Shot("C1_ground_close", "C"); break;` |
| 4 | C2_ground_transition_mid | `case 3: SetPosePersp(new Vector3(25.0f, G(25.0f, 16.5f) + 0.55f, 16.5f), 24f, 195f, 40f, 12f); Shot("C2_ground_transition_mid", "C"); break;` |
| 5 | C3_house_front_close | `case 4: SetPosePersp(new Vector3(h.x, hy + 2.20f, h.z), 12f, 181f, 38f, 15.5f); Shot("C3_house_front_close", "C"); break;` |
| 6 | C4_house_corner_close | `case 5: SetPosePersp(new Vector3(h.x + 0.5f, hy + 2.05f, h.z + 0.1f), 15f, 221f, 38f, 16.5f); Shot("C4_house_corner_close", "C"); break;` |
| 7 | C5_ruin_front_close | `case 6: SetPosePersp(new Vector3(r.x, ry + 1.55f, r.z), 16f, 187f, 40f, 16.5f); Shot("C5_ruin_front_close", "C"); break;` |
| 8 | C6_ruin_oblique | `case 7: SetPosePersp(new Vector3(r.x, ry + 1.55f, r.z), 25f, 226f, 40f, 19f); Shot("C6_ruin_oblique", "C"); break;` |
| 9 | C7_rocks_close | `case 8: SetPosePersp(new Vector3(k.x, ky + 0.75f, k.z + 0.2f), 10f, 25f, 38f, 10.5f); Shot("C7_rocks_close", "C"); break;` |
| 10 | C8_broadleaf_close | `case 9: SetPosePersp(new Vector3(46.8f, G(46.8f, 15.0f) + 5.0f, 15.0f), 4f, 200f, 46f, 20f); Shot("C8_broadleaf_close", "C"); break;` |
| 11 | C9_conifer_close | `case 10: SetPosePersp(new Vector3(55.8f, G(55.8f, 13.2f) + 6.0f, 13.2f), 5f, 202f, 42f, 18.5f); Shot("C9_conifer_close", "C"); break;` |
| 12 | C10_deadwood_shrub_close | `case 11: SetPosePersp(new Vector3(39.3f, G(39.3f, 12.4f) + 1.25f, 12.4f), 8f, 172f, 38f, 11.5f); Shot("C10_deadwood_shrub_close", "C"); break;` |
| 13 | C11_shrub_close | `case 12: SetPosePersp(new Vector3(25.1f, G(25.1f, 15.3f) + 0.35f, 15.3f), 20f, 4f, 36f, 2.9f); Shot("C11_shrub_close", "C"); break;` |
| 14 | C12_road_ruts_close | `case 13: SetPosePersp(new Vector3(25.0f, G(25.0f, 21.9f) + 0.85f, 21.9f), 9f, 270f, 42f, 9.0f); Shot("C12_road_ruts_close", "C"); break;` |
| 15 | C13_house_base_contact | `case 14: SetPosePersp(new Vector3(h.x + 2.4f, hy + 0.45f, h.z - 2.4f), 15f, 210f, 36f, 6.0f); Shot("C13_house_base_contact", "C"); break;` |
| 16 | C14_factory_base_contact | `case 15: SetPosePersp(new Vector3(fpos.x - 2.6f, fy + 0.60f, fpos.z - 3.9f), 14f, 20f, 40f, 8.5f); Shot("C14_factory_base_contact", "C"); break;` |
| 17 | D1_environment_mid | `case 16: SetPosePersp(new Vector3(27.5f, 2.2f, 11.0f), 15f, 180f, 32f, 26f); Shot("D1_environment_mid", "D"); break;` |
| 18 | D2_environment_oblique | `case 17: SetPose(new Vector3(28.5f, 0.8f, 12.0f), 36f, 194f, 16.2f, 84f); Shot("D2_environment_oblique", "D"); break;` |
| 19 | D3_factory_environment_mid | `case 18: SetPosePersp(new Vector3(34.5f, 2.4f, 24.0f), 11f, 0f, 38f, 25f); Shot("D3_factory_environment_mid", "D"); break;` |
| 20 | E1_gold_full_rts | `case 19: SetPose(new Vector3(29.0f, 0.8f, 14.5f), 55f, 188f, 26.0f, 92f); Shot("E1_gold_full_rts", "E"); break;` |
| 21 | F1_real_rts_distance | `case 20: SetPose(new Vector3(29.5f, 0.6f, 15.5f), 55f, 188f, 18.5f, 84f); Shot("F1_real_rts_distance", "F"); break;` |
| 22 | G1_factory_front | `case 21: SetPosePersp(new Vector3(fpos.x, fy + 4.60f, fpos.z - 0.2f), 8f, 4f, 40f, 25f); Shot("G1_factory_front", "G"); break;` |
| 23 | G2_factory_side | `case 22: SetPosePersp(new Vector3(fpos.x, fy + 4.20f, fpos.z), 10f, 268f, 42f, 26f); Shot("G2_factory_side", "G"); break;` |
| 24 | G3_factory_rts | `case 23: SetPose(new Vector3(fpos.x, fy + 1.2f, fpos.z - 0.2f), 48f, 195f, 15.5f, 58f); Shot("G3_factory_rts", "G"); break;` |
| 25 | G4_factory_yard_close | `case 24: SetPosePersp(new Vector3(fpos.x - 1.6f, fy + 0.7f, fpos.z - 3.7f), 12f, 12f, 42f, 8f); Shot("G4_factory_yard_close", "G"); break;` |
| 26 | G5_factory_oblique_high | `case 25: SetPose(new Vector3(fpos.x, fy + 1.0f, fpos.z), 50f, 210f, 14.0f, 62f); Shot("G5_factory_oblique_high", "G"); break;` |
| 27 | G6_factory_door_close | `case 26: SetPosePersp(new Vector3(fpos.x, fy + 2.2f, fpos.z - 2.6f), 8f, 2f, 44f, 12f); Shot("G6_factory_door_close", "G"); break;` |

Note on the 28th shot: `R1_real_gameplay_battlefield` is not in `TickShots`. It is taken with `ShotRaw("R1_real_gameplay_battlefield", "R")` from the real gameplay camera (real HUD on, real 01_GreyboxBattle battlefield, real V14 factory placed at 37.8,31) **before** `BuildR3` runs, so no R3 camera pose applies to it.
