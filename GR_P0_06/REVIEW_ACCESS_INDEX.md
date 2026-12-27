# GR-P0-06 — REVIEW ACCESS INDEX

- 公开仓库：<https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable>
- 本阶段目录：<https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_06>
- 上一阶段入口（GR-P0-05）：<https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/REVIEW_ACCESS_INDEX.md>
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`，分支 `wp/integrate-v035`，进入基线 `ce35eaa613d85ef019d8a85305966d6777031cde`

> 本索引只提供公开、匿名可读的文件入口，不需要上传任何附件、ZIP 或图片。所有正式截图均来自 Windows Development Player 实际运行（Unity 6000.7.0f1 / URP PC / 1280×720；明确标注 1600×900 的 HUD 截图除外）。

---

## 1. 建议审查顺序（5 步）

1. **先读 Closeout 报告**：  
   <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/GR_P0_06_CLOSEOUT_REPORT.md>
2. **看整体战场与前后对照**（同镜头，不挑单张）：  
   - 1280×720 Legacy P0-04 vs 当前：  
     <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_overview_P0_05.png>  
     <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/01_AB_AND_OVERVIEW/AB_1280x720_overview_Legacy_P0_04.png>
   - 1600×900 Legacy P0-04 vs 当前：  
     <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/01_AB_AND_OVERVIEW/AB_1600x900_overview_P0_05.png>  
     <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/01_AB_AND_OVERVIEW/AB_1600x900_overview_Legacy_P0_04.png>
   - **35 组 P0-05 最终 vs P0-06 最终同镜头并排对照**（左 P0-05，右 P0-06）：  
     <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_06/01_AB_AND_OVERVIEW/side_by_side_P0_05_vs_P0_06>
3. **按任务看证据目录**：
   - 地形高差/坡缘：`02_TERRAIN_HIGHLAND/`
   - 地表/草甸/植被：`03_GROUND_AND_VEGETATION/`
   - 道路/弹坑/废墟：`04_ROADS_CRATERS_RUINS/`
   - 民房与聚落：`05_HOUSES_SETTLEMENT/`
   - R4 三座蓝红建筑同场：`06_R4_IN_SCENE/`
   - HUD/科技/结算：`07_HUD_AND_FLOW/`
4. **看性能与真跑验证**：
   - 性能 JSON：  
     <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/08_PERFORMANCE/perf_metrics.json>
   - 运行关键日志摘录：  
     <https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06/08_PERFORMANCE/runtime_key_log_excerpt.txt>
   - 实跑结果与 verify：`10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/`
   - 最终 Build attempt18 记录/日志：`10_WINDOWS_BUILD_RUN/build_attempt18/`
5. **看测试、保护与匿名回读**：
   - EditMode 362/362：`09_TESTS/editmode_p006_attempt2/editmode.xml`
   - P0 专项 PlayMode 20/20：`09_TESTS/playmode_targeted_p006_attempt3/playmode_targeted.xml`
   - 全量 PlayMode 71/71：`09_TESTS/playmode_full_p006_attempt2/playmode.xml`
   - 保留的失败记录：`09_TESTS/playmode_targeted_p006_attempt1_FAILED/`、`09_TESTS/failed_build_attempts_summary.txt`
   - 8 保护文件前后哈希：`12_GIT_PROTECTION/protected_hashes_start.csv`、`protected_hashes_final.csv`（8/8 MATCH）
   - 匿名回读机器明细：`14_GITHUB_READBACK/readback_verification.json`
   - SHA-256 总清单：`13_HASHES/GR_P0_06_SHA256SUMS.txt`

---

## 2. 目录与文件口径

| 目录 | 内容 | PNG 数 |
|---|---|---:|
| `00_PREFLIGHT/` | 执行令、起始哈希/Git/进程快照、V5 预览 | 1 |
| `01_AB_AND_OVERVIEW/` | 12 张光照 A/B 原始图 + 35 张 P0-05 vs P0-06 并排图 | 47 |
| `02_TERRAIN_HIGHLAND/` | 两处高地正面/斜上/RTS 6 张 + P006 坡面/松弛阴影 4 张 | 10 |
| `03_GROUND_AND_VEGETATION/` | 材质对比 4 张 + 草甸/植被近景与 RTS 7 张 | 11 |
| `04_ROADS_CRATERS_RUINS/` | 道路 5 张 + 弹坑 5 张 + 废墟 4 张 + 路缘/低位弹坑 2 张 | 15 |
| `05_HOUSES_SETTLEMENT/` | 民房 A/B/C 全角度 12 张 + 聚落排景 2 张 + P006 7 张 | 21 |
| `06_R4_IN_SCENE/` | R4 蓝红建筑全角度/同框/RTS + V14/V15A/V15B lab 实拍 | 52 |
| `07_HUD_AND_FLOW/` | 1280×720 战斗/R4 场景/科技/结算 + 1600×900 战斗/科技 | 6 |
| `08_PERFORMANCE/` | 3 张性能场景图（静态全景/多单位/战斗特效） | 3 |

- **真实 Unity 实拍 PNG**：130 张（`p006_attempt6`，最终 attempt18 exe）。
- **并排对照 PNG**：35 张（P0-05 attempt8 与 P0-06 p006_attempt6 同名同机位拼接，左上标注）。
- **证据目录 PNG 合计**：167 张（130 张真实实拍 + 35 张并排对照 + 1 张 V5 预览 + 1 张 V5 原始纹理副本）。
- **匿名回读统计字段**（详见 `14_GITHUB_READBACK/readback_verification.json`，避免任何混合口径）：
  - `github_api_file_tree_total`：公开仓库整个 `main` 文件树 blob 总数。
  - `p0_06_added_files_in_github_tree`：`GR_P0_06/` 目录下文件树 blob 总数。
  - `p0_06_files_verified_excluding_self_json`：除自生成 `readback_verification.json` 外，逐文件匿名下载并计算 SHA-256 的文件数。
  - `p0_06_readback_http_ok_all_files`：包含自生成回读 JSON 在内的全部文件 HTTP 匿名下载成功数。
  - `p0_06_readback_sha256_match_excluding_self_json`：除自生成回读 JSON 外的 SHA-256 匹配数。
  - `png_files_total` / `png_readback_http_ok` / `png_sha256_match`：PNG 总数 / 下载成功数 / SHA-256 匹配数。
  - `core_files_total` / `core_files_readback_ok` / `core_files_sha256_match`：核心文件总数 / 回读成功数 / 哈希匹配数。
  - `p0_06_added_png_files`：API 文件树中 `GR_P0_06/` 下 PNG 数量。
  - 回读 JSON 为自生成文件：计入文件树与匿名下载/git blob 校验，但不做自引用 SHA-256 对比。

---

## 3. 关键原始文件直达（raw 匿名可读）

> raw CDN 对同路径新内容有短时缓存；以 GitHub blob 页面或 `readback_verification.json` 中的 git blob SHA 为准。

- Closeout 报告：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/GR_P0_06_CLOSEOUT_REPORT.md>
- 性能原始 JSON：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/08_PERFORMANCE/perf_metrics.json>
- 实跑 verify.json：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/10_WINDOWS_BUILD_RUN/pc_run_p006_attempt6/verify.json>
- 最终 Build 记录：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/10_WINDOWS_BUILD_RUN/build_attempt18/pc-build-record.json>
- EditMode XML：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/09_TESTS/editmode_p006_attempt2/editmode.xml>
- P0 专项 PlayMode XML：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/09_TESTS/playmode_targeted_p006_attempt3/playmode_targeted.xml>
- 全量 PlayMode XML：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/09_TESTS/playmode_full_p006_attempt2/playmode.xml>
- 保护文件最终哈希：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/12_GIT_PROTECTION/protected_hashes_final.csv>
- SHA-256 总清单：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/13_HASHES/GR_P0_06_SHA256SUMS.txt>
- 匿名回读机器明细：  
  <https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_06/14_GITHUB_READBACK/readback_verification.json>

---

## 4. 审查边界与未声明事项

- 本阶段**未自行签署**建筑美术 PASS、整体战场美术 PASS 或 GR-P0 最终 PASS。
- Android 保持 **BLOCKED**（无真实设备运行证据）；本次性能仅代表 Windows PC（Quadro K4100M / i7-4800MQ / 1280×720）。
- `Batches` 在 Player 构建中不可用，JSON 中为 `null`、日志为 `NA`；未以估算值替代。
- 最终 `PERF_multi_units.png` 中可见的浅色胶囊是既有 `SpawnProducedSquad` 验证钩子的测试单位（用于 40 人同屏性能采样），不是 P0-06 新增美术，也不作为步兵视觉验收图。
- 正式工程 `wp/integrate-v035` 未 Push / Merge / Rebase；未启动 P1；未修改 8 个保护文件最终内容。