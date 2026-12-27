# GR-P0-06V — VISUAL REVIEW REPORT

- Generated: `2026-12-28T02:52:45+08:00`
- Status: `VISUAL_REVIEW_ACCESS_READY`
- Formal project: `E:\Game_AI_Agent\GreyRidgeGame` / branch `wp/integrate-v035`
- Source stage: `GR-P0-06R` / public source commit `f4f32259b5d44716f8f4f11fd0a97f7e18e7370d`

## 8.1 任务说明

本轮 GR-P0-06V 只整理和发布 GR-P0-06R 已有真实 Unity 运行截图的轻量 JPEG 视觉审查副本、分类联系表、来源映射与公开审查入口。未修改游戏内容、美术资产、运行时代码、场景、ProjectSettings、渲染管线配置或已有阶段证据；未启动 Unity，未重新构建，未重新截图，未重新渲染。

## 8.2 来源说明

- 原始图片唯一来源目录：`Docs/Evidence/GR_P0_06R/04_RUNTIME_CAPTURES/`（本机 `E:\Game_AI_Agent\GreyRidgeGame\Docs\Evidence\GR_P0_06R\04_RUNTIME_CAPTURES`）。
- 原始 PNG 共 130 张，逐张与 `GR_P0_06R/04_RUNTIME_CAPTURES/capture_manifest.csv` 及 `GR_P0_06R/07_HASHES/GR_P0_06R_SHA256SUMS.txt` 交叉核验：全部 130/130 字节数、分辨率、SHA-256 匹配（`source_verified=VERIFIED`）。
- A/B 名称含 `Legacy_P0_04` 的两张图是在 GR-P0-06R 官方实跑采集脚本中同机位保留的 Legacy 基线对照画面；来源仍在本次官方 `04_RUNTIME_CAPTURES` 目录内，报告明确标注为 A/B 对照，不冒充当前版本唯一画面。
- 原始 PNG 保持字节级不变；转换前后逐张哈希核验结果见 `SOURCE_MAPPING/original_png_immutability_check.json`（130/130 unchanged）。
- JPEG 只是压缩审查副本；原始 PNG 是唯一证据源。

## 8.3 样本覆盖统计

入选独立视觉审查图片：**60** 张（满足至少 30 张，且位于建议 40–60 张范围）。

| 类别 | 入选数量 | 覆盖内容 |
|---|---:|---|
| Battlefield | 8 | 蓝红同屏全景、蓝/红方 RTS 全景、高地、A/B 同镜头 overview、整体光照、建筑与道路、建筑与地形融合 |
| Buildings | 20 | V14 / V15A / V15B 正面（蓝/红）、侧面、斜上方、RTS、蓝红同框；建筑与地形接触区域 |
| Terrain | 10 | 高地正面/斜上/坡缘、草地、泥地、混凝土、草甸 RTS、弹坑近景/低角度 |
| Roads | 4 | 道路近景、RTS、波浪路缘、道路 A/B 对照 |
| Vegetation | 4 | 北侧/西侧植被近景与 RTS 视角 |
| Settlement | 5 | 民房 A / B / C 近景、聚落排景、北侧聚落 RTS |
| Ruins | 3 | 北侧/南侧废墟近景、东侧废墟 RTS |
| Gameplay | 6 | 1280×720 战斗 HUD、1600×900 战斗 HUD、科技面板、结算、多单位、战斗特效 |
| **合计** | **60** | |

关键验收覆盖：V14/V15A/V15B 均含正面、侧面、斜上方、RTS、蓝红双方对照；环境含地形/高地/道路/弹坑/废墟/植被/民房/聚落；HUD 含 1280×720、1600×900、科技面板与结算。

## 8.4 转换统计

- 原始 PNG 总数量：130
- 入选审查图片数量：60
- JPEG 成功转换数量 / 失败数量：60 / 0
- 分类联系表数量：4
- JPEG 审查副本总字节数：2622994 bytes
- 单张最大 JPEG：81803 bytes（`PC_run_1280x720_tech_expanded.jpg`）
- 单张最小 JPEG：15193 bytes
- JPEG 尺寸：全部等比例缩放至 ≤960×540（1280×720→960×540；1600×900→960×540）；无放大。
- 转换质量参数：Quality 70（目标单张 ≤250 KB），Pillow `13.0.0`，LANCZOS，sRGB/RGB，无 AI 处理。
- 联系表尺寸/大小：`Battlefield_Overview.jpg` 1076×814 142504B; `Three_Core_Buildings.jpg` 2114×814 151254B; `Terrain_Road_Vegetation_Settlement.jpg` 1768×1286 327120B; `HUD_Gameplay_VFX.jpg` 1076×578 121683B

## 8.5 质量控制声明

- 未使用 AI 重绘、AI 超分、AI 修复、AI 补图、AI 美化或 Photoshop 美化。
- 未使用 Blender 重渲染或任何替换/合成图。
- 未修改亮度、对比度、饱和度、色温、材质、阴影、光照、背景或构图。
- 未裁切建筑主体或影响审查的地形与环境，未将不同运行时刻画面拼接伪装成单张实拍。
- 未删除或修改任何 GR-P0-06R 原始截图；原始 PNG 前后哈希 130/130 不变。
- 仅执行允许操作：等比例缩放（LANCZOS）、JPEG 有损压缩（质量/优化/4:2:0 色度子采样）、保持/标准化 sRGB 输出。

## 8.6 审查边界

本报告只证明视觉审查证据整理与公开访问通道完成（`VISUAL_REVIEW_ACCESS_READY`），不代表 MainAgent 签署任何美术 PASS、整体战场 PASS 或 GR-P0 最终 PASS。最终视觉审美裁定由 ChatGPT 独立审查节点完成；Android 继续 BLOCKED，P1 不得启动。

## 8.7 联系表成员与可追溯性

- `CONTACT_SHEETS/Battlefield_Overview.jpg`（9 张）：`BF_BlueRed_battlefield_sameframe.png`, `BF_AllThree_Blue_rts.png`, `BF_AllThree_Red_rts.png`, `ENV_highland_NC_rts.png`, `ENV_highland_NW_elevated.png`, `AB_1280x720_overview_Legacy_P0_04.png`, `AB_1280x720_overview_P0_05.png`, `BF_V14_Blue_road_connection.png`, `P006_house_settlement_row.png`
- `CONTACT_SHEETS/Three_Core_Buildings.jpg`（18 张）：`V14_R4_front_Blue.png`, `V14_R4_front_Red.png`, `V14_R4_side_Blue.png`, `V14_R4_elevated_Blue.png`, `V14_R4_game_rts_Blue.png`, `V14_R4_BlueRed_same_frame.png`, `V15A_R4_front_Blue.png`, `V15A_R4_front_Red.png`, `V15A_R4_side_Blue.png`, `V15A_R4_elevated_Blue.png`, `V15A_R4_game_rts_Blue.png`, `V15A_R4_BlueRed_same_frame.png`, `V15B_R4_front_Blue.png`, `V15B_R4_front_Red.png`, `V15B_R4_side_Blue.png`, `V15B_R4_elevated_Blue.png`, `V15B_R4_game_rts_Blue.png`, `V15B_R4_BlueRed_same_frame.png`
- `CONTACT_SHEETS/Terrain_Road_Vegetation_Settlement.jpg`（25 张）：`ENV_highland_NW_front.png`, `ENV_highland_NW_elevated.png`, `P006_highland_NC_slope_close.png`, `P006_highland_NW_slope_close.png`, `ENV_material_grass.png`, `ENV_material_mud_crater_soil.png`, `ENV_material_concrete_pad.png`, `P006_meadow_rts.png`, `P006_crater_low_angle.png`, `ENV_crater_46_33_near.png`, `ENV_road_near.png`, `ENV_road_rts.png`, `P006_road_edge_near.png`, `AB_1280x720_road_P0_05.png`, `ENV_vegetation_north_near.png`, `ENV_vegetation_north_rts.png`, `ENV_vegetation_west_near.png`, `ENV_vegetation_west_rts.png`, `P006_house_A_settlement.png`, `P006_house_B_settlement.png`, `P006_house_C_settlement.png`, `P006_house_settlement_row.png`, `ENV_houses_north_row.png`, `ENV_ruin_North_near.png`, `ENV_ruin_South_near.png`
- `CONTACT_SHEETS/HUD_Gameplay_VFX.jpg`（6 张）：`PC_run_1280x720_battle_R4_scene.png`, `PC_run_1600x900_battle.png`, `PC_run_1280x720_tech_expanded.png`, `PC_run_1280x720_settlement.png`, `PERF_multi_units.png`, `PERF_combat_effects.png`

## 8.8 目录与完整性文件

- `REVIEW_ACCESS_INDEX.md`：逐张 JPEG 的 GitHub 文件页、Raw URL、原始 PNG 链接与 SHA-256、类别、来源阶段、审查用途。
- `VISUAL_REVIEW_MANIFEST.csv`：60 张 JPEG 的完整来源映射、原始/副本哈希、转换工具与参数。
- `SOURCE_MAPPING/source_png_manifest.csv`：全部 130 张原始 PNG 的字节数、分辨率、SHA-256、来源核验、类别、是否入选。
- `SOURCE_MAPPING/source_png_to_jpeg.csv`：全部 130 行原始 PNG → JPEG / NOT_SELECTED 映射。
- `SOURCE_MAPPING/jpeg_sha256_manifest.csv`：JPEG 审查副本 SHA-256/字节/尺寸清单。
- `SOURCE_MAPPING/conversion_log.txt`：逐张转换日志与汇总。
- `SOURCE_MAPPING/original_png_immutability_check.json`：原始 PNG 转换前后哈希不变核验。
- `GIT_PROTECTION/protected_hashes_start.csv` / `protected_hashes_final.csv`：8 个保护文件哈希基线/最终核验。
- `GIT_PROTECTION/user_snapshot_preservation_check.json`：718 项用户既有未提交文件哈希核验。
- `SHA256SUMS.txt`：覆盖除自身与自生成回读 JSON 外的全部 79 个 payload 文件。
- `GITHUB_READBACK/visual_readback_verification.json`：发布后匿名 HTTP 回读与 SHA-256 / Git Blob 校验结果（由发布后单独提交，不纳入自身校验对象）。

## 8.9 Git 与用户工作区保护

- 8/8 保护文件 MATCH；718/718 用户既有未提交文件 MATCH；原始 PNG 130/130 不变。
- 正式工程分支 `wp/integrate-v035`，本轮未 Push / Merge / Rebase，未启动 P1，未启动 Unity，未重新构建或截图。
- 未修改任何正式美术资产、运行时代码、场景或 ProjectSettings。
