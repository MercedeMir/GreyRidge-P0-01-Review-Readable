# GR-DEV-01 ROUND 3 — V14 R5.2 LOD 实际数据

- Prefab：`Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/ArmorFactory_R5_2.prefab`
- Prefab YAML 原文 `m_LODs`：`0.14`（LOD0）、`0.065`（LOD1）、`0.01`（LOD2）；`m_FadeMode: 0`（None）、`m_AnimateCrossFading: 0`。
- `setup_verification.json` 回读：`prefab_lods = [0.14, 0.065, 0.01]`，来源 `LODGroup.GetLODs() read-back at setup time`。
- 运行时 `LOD Bias = 2`；Unity 用 `relativeHeight × LOD Bias` 与阈值比较。实际激活 LOD 以渲染差分隔离 MAD（Lab）及 `isVisibleAfterRender`/绘制三角数（PlayMode）为准。
- **Round 2 矛盾结论**：Round 2 报告 0.14/0.065/0.01 与 setup 0.09/0.045/0.008 不一致；Round 3 以 Prefab 原文、Unity 回读与运行时实测统一为 **0.14 / 0.065 / 0.01**，未只改文档。

## Lab 20 机位（1600×900，PC D3D11，lodBias=2）

| 机位 | relH（投影） | 预期 LOD | 强制请求 | 实测 activeLod (RenderDiff) | 隔离 MAD [LOD0,LOD1,LOD2] | 层级三角数 |
|---|---|---|---|---|---|---|
| 01_blue_hero_quarter | 0.6238 | 0 | — | — | — | 13018/7820/688 |
| 02_blue_rts_standard | 0.2038 | 0 | — | 0 | 0.0000, 0.0975, 0.4028 | 13018/7820/688 |
| 03_blue_rts_mid_oblique | 0.3857 | 0 | — | — | — | 13018/7820/688 |
| 04_blue_front_closeup | 1.0369 | 0 | — | — | — | 13018/7820/688 |
| 05_blue_left_gable_closeup | 1.0668 | 0 | — | — | — | 13018/7820/688 |
| 06_blue_annex_right_closeup | 1.0534 | 0 | — | — | — | 13018/7820/688 |
| 07_blue_rear_boiler_closeup | 1.0432 | 0 | — | — | — | 13018/7820/688 |
| 08_blue_roof_hvac_closeup | 1.344 | 0 | — | — | — | 13018/7820/688 |
| 09_blue_ground_low_angle | 0.5219 | 0 | — | — | — | 13018/7820/688 |
| 10_blue_lod1_far_rts | 0.0584 | 1 | — | 1 | 0.0071, 0.0000, 0.0264 | 13018/7820/688 |
| 11_blue_lod2_vfar | 0.0287 | 2 | — | 2 | 0.0066, 0.0061, 0.0000 | 13018/7820/688 |
| 12_blue_lod2_forced_near | 0.1168 | 0 | 2 | — | — | 13018/7820/688 |
| 13_blue_neutral_front | 1.0369 | 0 | — | — | — | 13018/7820/688 |
| 14_blue_neutral_rear_shadow | 1.0432 | 0 | — | — | — | 13018/7820/688 |
| 15_blue_red_rts_comparison | 0.2891 | 0 | — | — | — | 13018/7820/688 |
| 16_red_hero_quarter | 0.6238 | 0 | — | — | — | 13018/7820/688 |
| 17_red_rts_standard | 0.2038 | 0 | — | 0 | 0.0000, 0.0894, 0.3797 | 13018/7820/688 |
| 18_red_front_dock_closeup | 1.0369 | 0 | — | — | — | 13018/7820/688 |
| 19_red_rear_boiler_chimney | 1.0432 | 0 | — | — | — | 13018/7820/688 |
| 20_blue_overcast_lighting | 0.6238 | 0 | — | — | — | 13018/7820/688 |

说明：`02_blue_rts_standard`（relH 0.2038→LOD0，MAD 接近 0）、`17_red_rts_standard`（relH 0.2038→LOD0）、`10_blue_lod1_far_rts`（relH 0.0584×2=0.1168→LOD1，MAD 接近 0）、`11_blue_lod2_vfar`（relH 0.0287×2=0.0575→LOD2，MAD 接近 0）完成了隔离渲染差分实测；`12_blue_lod2_forced_near` 以强制 LOD2 确认 LOD2 可独立渲染（该机位未做 MAD）。其余机位仅记录相机相对高度与预期 LOD，未逐个做隔离 MAD。

## PlayMode 运行时实例（`playmode/round2_capture_play.json → lod_diagnostics`）

| 机位 | 投影 relH | relH×LOD Bias | 阈值 | activeLodByRenderDiff | 实际可见 LOD（isVisibleAfterRender） | 绘制三角数 | 隔离 MAD |
|---|---|---|---|---|---|---|---|
| 10_playmode_r51_lod1_far_ortho64 | 0.0584 | 0.1168 (projected*lodBias; empirically verified by MAD) | [0.14, 0.065, 0.01] | 1 | LOD1 | 7820 | 0.0081, 0.0000, 0.0263 |
| 11_playmode_r51_lod2_vfar_ortho130 | 0.0287 | 0.0575 (projected*lodBias; empirically verified by MAD) | [0.14, 0.065, 0.01] | 2 | LOD2 | 688 | 0.0066, 0.0060, 0.0000 |

结论：Prefab 配置、LODGroup 回读、Lab 实测、PlayMode 运行时绘制与 setup 验证记录一致；LOD0=13,018 tris、LOD1=7,820 tris、LOD2=688 tris。
