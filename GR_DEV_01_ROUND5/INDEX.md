# GR_DEV_01_ROUND5 证据索引

| 目录 | 内容 | 建议阅读 |
|---|---|---|
| A_ENVIRONMENT | V7.1 地表/道路/植被贴图；R5 PlayMode 13 图；R4→R5 同名对照 | `playmode_r5/01_playmode_r51_blue_cluster_overview.png`, `playmode_r5/02_playmode_r51_armor_rts_standard.png`, `compare_ground_V6_V7/ground_V7_1_Base.png` |
| B_ROADS | 道路 R4→R5 对照 | `R5_02_playmode_r51_armor_rts_standard.png`, `road_notes.json` |
| C_VEGETATION | 植被 R4→R5 对照、V7 树皮/针叶 | `R5_01_playmode_r51_blue_cluster_overview.png`, `vegetation_stats.json` |
| D_RUINS_HOUSES | 民房/废墟 R4→R5 对照 | `R5_06_playmode_r51_annex_right_closeup.png`, `R5_13_playmode_r51_cluster_production_state.png` |
| E_V14_R53 | R5.3 细节层截图、LOD 实测、清单 | `playmode_r5/03_playmode_r51_armor_mid_oblique.png`, `lod_runtime.json`, `R53_ASSET_MANIFEST.json` |
| F_PERFORMANCE | final2 三轮原始 CSV/JSON/截图 + build1 补充 | `final2_r1/r4_pc_verify.json`, `final2_r1/raw_csv/perf_raw_production.csv`, `perf_comparison_r4_r5.json` |
| G_BUILD_TESTS | 构建记录、APK 审计、测试 XML/汇总 | `android_apk_audit.json`, `test_summary.json`, `r5_editmode_final.xml` |
| H_UI | PC 4 分辨率 + Android 模拟 + 指标 | `C_PC_UI/ui_metrics.md`, `D_ANDROID_UI/ui_metrics_all.md` |
| I_PROTECTION_GIT | 保护核验、本地提交 | `protection_verification.json`, `local_git_commit.json` |
| H_REPORTS | 报告、关键资产哈希 | `GR-DEV-01-ROUND5-FINAL-REPORT.md`, `key_asset_sha256.json` |

## 重要说明
- 地表/道路/植被/岩石/民房/废墟/V14 R5.3/Windows 性能/PlayMode 稳定性均为 PARTIAL；PC UI 技术 PASS；Android UI BLOCKED；Android 构建 PASS 但 Terrain/Lit Shader 警告仍 FAIL。
- 完整判定与未完成事项见 `FINAL_REPORT.md` 第 16、17 节。
