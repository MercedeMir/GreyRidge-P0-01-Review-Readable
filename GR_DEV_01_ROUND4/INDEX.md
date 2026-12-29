# GR_DEV_01_ROUND4 证据索引

所有 PNG 均来自真实 Unity 渲染或真实运行捕获（Editor 模拟 Android 交互已单独标注，非真机）。

| 目录 | 内容 | 建议阅读 |
|---|---|---|
| A_ENVIRONMENT | V6 地表/岩石/叶片/接触阴影贴图；R4 PlayMode 13 图；R3/R4 前后对照；资产分级 | `playmode_r4/01_playmode_r51_blue_cluster_overview.png`, `playmode_r4/02_playmode_r51_armor_rts_standard.png`, `environment_asset_grading.json` |
| B_V14_R53 | R5.3 Lab 20 张、R5.2/R5.3 4 组对照、材质通道、LOD 实测 | `compare_r52_vs_r53/R52_01_blue_hero_quarter.png` / `R53_01_blue_hero_quarter.png`, `lod_runtime.json` |
| C_PC_UI | 4 分辨率 × 8 状态截图 + 布局 dump + 指标 | `pc_1920x1080/pc_03_building_selected.png`, `pc_1280x720/pc_05_production_queue_active.png`, `ui_metrics.md` |
| D_ANDROID_UI | Android 7 状态截图 + 布局/事件 + 指标 | `android_sim/a_02_unit_selection.png`, `android_sim/a_05_production_queue_active.png`, `ui_metrics_all.md` |
| E_PERFORMANCE | R4 Player 采样 JSON/原始 CSV/截图/对比 | `perf_comparison_r3_r4.json`, `perf_raw_production.csv`, `perf_raw_sustained_combat.csv` |
| F_BUILD_TESTS | 构建记录、APK 审计、测试 XML | `android_apk_audit.json`, `test_summary.json`, `android_build_record.json` |
| G_PROTECTION_GIT | 保护核验、本地提交记录 | `protection_verification.json`, `local_git_commit.json` |
| H_REPORTS | 报告、修改文件清单、关键资产哈希 | `GR_DEV_01_ROUND4_FINAL_REPORT.md`, `key_asset_sha256.json` |

## 重要说明
- 视觉、V14 R5.3、性能残留尖峰均为 PARTIAL，需 ChatGPT 独立审查；Android 真机验证 BLOCKED。
- 完整判定见 `FINAL_REPORT.md` 第 21 节。
