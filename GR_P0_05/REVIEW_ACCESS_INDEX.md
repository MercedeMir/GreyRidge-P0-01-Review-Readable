# GR-P0-05 — REVIEW ACCESS INDEX（公开审查访问索引）

- 阶段：GR-P0-05 — BATTLEFIELD ART DIRECTION & VISUAL QUALITY CLOSEOUT
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`，分支 `wp/integrate-v035`，本地独立提交 `d03bca111277d2a3c37cb433e54bc9cfa3133e8f`（未 Push / 未 Merge / 未 Rebase）
- 执行主体：Doubao MainAgent（单 Agent，未创建/调用任何子智能体）
- 独立审查：ChatGPT；本目录不含任何 PASS 声明，建筑美术、整体战场美术与 GR-P0 最终状态等待 ChatGPT 独立裁定
- 公开审查仓库：[https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable) → 目录 `GR_P0_05/`
- 本页：[https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/REVIEW_ACCESS_INDEX.md](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/REVIEW_ACCESS_INDEX.md)
- 无附件要求：所有材料均为公开明文文件，可直接匿名 HTTP 读取；不需要用户上传 ZIP/PDF/图片/日志，也不存在加密为唯一入口的 ZIP。

## 1. 匿名回读统计（分列口径，杜绝 335/336 混用）

以下数字由未认证的 GitHub REST API（`git/trees/main?recursive=1`）与 `raw.githubusercontent.com` 下载逐文件复算 SHA-256 得到，机器可读明细：[https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/13_GITHUB_READBACK/readback_verification.json](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/13_GITHUB_READBACK/readback_verification.json)。

| 统计项 | 数值 | 口径说明 |
|---|---|---|
| GitHub API 文件树总数（整个仓库 main，blob） | **1108** | 仓库既有 913 个文件 + 本轮 `GR_P0_05/` 新增 195 个文件；`truncated=false` |
| 本轮新增文件数（`GR_P0_05/` 下全部 blob） | **195** | 193 个初始证据文件（含 112 张原始真实 Unity 截图 + 6 张三联 A/B 合成图 + 报告/日志/测试 XML/源码/哈希/保护记录）+ `REVIEW_ACCESS_INDEX.md` + 自生成 `readback_verification.json` |
| 核心文件回读数量 | **15 / 15** | 报告、本索引、SHA256SUMS、源资产哈希 CSV、verify.json、pc_run_result.json、4 份 job_result.json（含 attempt1 失败记录）、protected_hashes_final.csv、commit_info.md、processes_after.csv、commit_files.txt、git_head_after_commit.txt；匿名 HTTP 200 且 SHA-256 全部匹配 |
| PNG 回读数量 | **118 / 118** | 112 张真实 Unity 运行截图（1280×720 / 1600×900）+ 6 张 side-by-side 对比合成图；全部匿名下载成功且 SHA-256 匹配 118/118 |
| 文件 SHA-256 匹配数量 | **194 / 194** | `GR_P0_05/` 下除自生成 `readback_verification.json` 自身外的全部文件逐一匿名下载并与本地 SHA-256 比对；195 个文件 HTTP 回读成功；自生成 JSON 不做自引用哈希 |
| Git blob SHA 匹配数量 | **194 / 194** | 同上 194 个文件复算 git blob SHA1 与 GitHub API 文件树逐项一致 |

> 明确口径：**112** 是 `pc_run attempt8` 的原始 PNG 截图数（verify.json 中 captures=114 指 112 PNG + verify.json + verify.log）；**118** 是公开仓库 `GR_P0_05/` 的 PNG 总数（112 原始截图 + 6 张 side-by-side 合成对比图）；**193/195** 是公开仓库 `GR_P0_05/` 目录文件总数（初始/含索引与回读 JSON）；**1108** 是整个公开仓库 main 分支文件树总数。四者各自定义清晰，不再混用。

## 2. 推荐阅读顺序（Reviewer 快速入口）

| 顺序 | 文件 | 入口 |
|---|---|---|
| 1 | Closeout 报告（A–H 逐项关闭、测试结果、已知限制、失败闭环） | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/GR_P0_05_CLOSEOUT_REPORT.md](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/GR_P0_05_CLOSEOUT_REPORT.md) |
| 2 | 光照 A/B 1280×720 三联（左 P0-04 Legacy / 右 P0-05） | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1280x720_overview.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1280x720_overview.png) |
| 3 | 光照 A/B 1600×900 三联 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1600x900_overview.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1600x900_overview.png) |
| 4 | 光照参数与性能摘录 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/lighting_perf_params_excerpt.txt](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/lighting_perf_params_excerpt.txt) |
| 5 | 整体战场 RTS 实拍（P0-05） | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_overview_P0_05.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_overview_P0_05.png) |
| 6 | 整体战场 RTS 实拍（P0-04 Legacy 同机位同时间） | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_overview_Legacy_P0_04.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_overview_Legacy_P0_04.png) |
| 7 | R4 建筑近景战场实拍 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_building_closeup_P0_05.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_building_closeup_P0_05.png) |
| 8 | 高地 NC RTS / NW 斜上 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/02_HIGHLAND/ENV_highland_NC_rts.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/02_HIGHLAND/ENV_highland_NC_rts.png) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/02_HIGHLAND/ENV_highland_NW_elevated.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/02_HIGHLAND/ENV_highland_NW_elevated.png) |
| 9 | 三种民房正面/斜上 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/03_HOUSES/ENV_house_A_Farmhouse_front.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/03_HOUSES/ENV_house_A_Farmhouse_front.png) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/03_HOUSES/ENV_house_B_BrickWorkshop_elevated.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/03_HOUSES/ENV_house_B_BrickWorkshop_elevated.png) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/03_HOUSES/ENV_house_C_StoneTownhouse_elevated.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/03_HOUSES/ENV_house_C_StoneTownhouse_elevated.png) |
| 10 | 道路近景 / RTS | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_near.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_near.png) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_rts.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_rts.png) |
| 11 | 弹坑 / 植被近景 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_crater_46_33_near.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_crater_46_33_near.png) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_vegetation_north_near.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_vegetation_north_near.png) |
| 12 | R4 V14 / V15A / V15B 蓝方斜上 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_Blue_elevated.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_Blue_elevated.png) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_Blue_elevated.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_Blue_elevated.png) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_Blue_elevated.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_Blue_elevated.png) |
| 13 | 蓝红同框战场实拍 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/BF_BlueRed_battlefield_sameframe.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/06_R4_IN_SCENE/BF_BlueRed_battlefield_sameframe.png) |
| 14 | HUD 1280×720 战斗 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1280x720_battle.png](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1280x720_battle.png) |
| 15 | 测试结果（EditMode / P0 专项 / 全量 attempt1 失败保留 / attempt2 通过） | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/editmode_attempt1/job_result.json](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/editmode_attempt1/job_result.json) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/playmode_targeted_attempt1/job_result.json](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/playmode_targeted_attempt1/job_result.json) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/playmode_full_attempt1_FAILED/failure_record.txt](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/playmode_full_attempt1_FAILED/failure_record.txt) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/playmode_full_attempt2/job_result.json](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/08_TESTS/playmode_full_attempt2/job_result.json) |
| 16 | 运行验证 JSON | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/09_WINDOWS_BUILD_RUN/pc_run_attempt8/verify.json](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/09_WINDOWS_BUILD_RUN/pc_run_attempt8/verify.json) |
| 17 | 保护文件与提交审计 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/11_GIT_PROTECTION/protected_hashes_final.csv](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/11_GIT_PROTECTION/protected_hashes_final.csv) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/11_GIT_PROTECTION/commit_info.md](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/11_GIT_PROTECTION/commit_info.md) · [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/11_GIT_PROTECTION/processes_after.csv](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/11_GIT_PROTECTION/processes_after.csv) |
| 18 | 证据总哈希 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/12_HASHES/GR_P0_05_SHA256SUMS.txt](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/12_HASHES/GR_P0_05_SHA256SUMS.txt) |
| 19 | 匿名回读机器明细 | [https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/13_GITHUB_READBACK/readback_verification.json](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_05/13_GITHUB_READBACK/readback_verification.json) |

## 3. 目录结构（195 个文件 = 118 PNG + 77 其他）

| 目录 | 数量 | 内容与 A–H 对应 |
|---|---|---|
| 根目录 | 2 | `GR_P0_05_CLOSEOUT_REPORT.md`、`REVIEW_ACCESS_INDEX.md` |
| `00_PREFLIGHT` | 20 | 阶段预检：基线哈希、git 状态、环境/Unity 路径记录 |
| `01_LIGHTING_AB` | 20 | 任务 A：12 张 A/B 原图 + 6 张三联 side-by-side（整体战场/建筑近景/道路/植被/废墟 × 1280×720 & 1600×900 等）+ 光照参数与性能摘录（2 文本） |
| `02_HIGHLAND` | 6 | 任务 B：NW/NC 两处高地 × front/elevated/rts |
| `03_HOUSES` | 14 | 任务 C：民房 A/B/C × front/side/elevated/rts（12）+ 南北排同场（2） |
| `04_ROAD_MATERIALS` | 8 | 任务 D：道路 near/mid/rts、loop mid、广场/草地/泥地焦土/混凝土对比 |
| `05_RUINS_CRATERS_VEGETATION` | 14 | 任务 E：废墟 ×5、弹坑 ×4、植被 ×5 |
| `06_R4_IN_SCENE` | 52 | 任务 F/G：R4 V14/V15A/V15B 蓝红单帧/斜上/RTS/同框 + 战场实拍 + 蓝红核心同场 |
| `07_HUD_AND_FLOW` | 6 | 任务 G：1280×720 战斗/科技/结算、1600×900 战斗/科技、R4 战斗场景 |
| `08_TESTS` | 12 | EditMode 362/362、P0 专项 PlayMode 20/20、全量 PlayMode attempt1 失败记录（70/71，XML+job_result+failure_record）与 attempt2 71/71（XML+job_result+日志 .gz） |
| `09_WINDOWS_BUILD_RUN` | 8 | BuildPc attempt9 记录/日志、pc_run attempt8 的 player.log、pc_run_result.json、command.txt、verify.json、verify.log |
| `10_SOURCE_ARTIFACTS` | 18 | 关键源码与脚本副本（C#、Blender/贴图脚本、打包/运行脚本） |
| `11_GIT_PROTECTION` | 15 | 保护文件前后哈希、提交信息、提交文件清单、提交前后 git status/HEAD、提交后进程快照（0 个 Unity 族进程） |
| `12_HASHES` | 2 | `source_asset_sha256.csv`、`GR_P0_05_SHA256SUMS.txt`（覆盖 193 个文件；不含自身与自生成 readback JSON） |
| `13_GITHUB_READBACK` | 1 | `readback_verification.json`（自生成回读核验明细） |

## 4. 关键结论速查（详见报告，均非 PASS 声明）

- **真实构建与运行**：所有视觉证据来自 Unity 6000.7.0f1 URP PC Development 构建 `0.44-p0-05-pc-verify`（build attempt9）实际运行 `pc_run attempt8`，verifyOk=True，captures=114（112 PNG + verify.json + verify.log），未使用 Blender 视口图、AI 合成图或静态渲染图。
- **测试**：EditMode 362/362 PASS；P0 专项 PlayMode 20/20 PASS；全量 PlayMode attempt2 71/71 PASS（attempt1 的 70/71 失败与修复原因完整保留于 `08_TESTS/playmode_full_attempt1_FAILED`）。
- **保护文件**：8/8 MATCH（PC_RPAsset、Mobile_RPAsset、UniversalRenderPipelineGlobalSettings、ProjectSettings、EditorBuildSettings、version-counter.json、00_MainMenu.unity、01_GreyboxBattle.unity）；过程中被 Unity 写回的 3 个文件已按基线恢复并逐文件复验。
- **正式工程 Git**：独立本地提交 `d03bca1` 仅含本轮授权路径 289 文件；未 Push/Merge/Rebase；未启动 P1；未混入用户既有未提交修改（README、PC/Mobile RPAsset 工作区差异保留原状）。
- **停止状态**：无 Unity / 构建残留进程（`11_GIT_PROTECTION/processes_after.csv` 仅表头）；Android 保持 BLOCKED。
- **未自签**：不自行签署建筑美术 PASS、整体战场美术 PASS 或 GR-P0 最终 PASS；等待 ChatGPT 独立审查。

## 5. 全部 PNG 直链（118 张：112 原始截图 + 6 side-by-side）

| 相对路径（`GR_P0_05/` 下） | 大小 | 匿名直链 |
|---|---|---|
| 01_LIGHTING_AB/AB_1280x720_building_closeup_Legacy_P0_04.png | 1129 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_building_closeup_Legacy_P0_04.png) |
| 01_LIGHTING_AB/AB_1280x720_building_closeup_P0_05.png | 1322 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_building_closeup_P0_05.png) |
| 01_LIGHTING_AB/AB_1280x720_overview_Legacy_P0_04.png | 1161 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_overview_Legacy_P0_04.png) |
| 01_LIGHTING_AB/AB_1280x720_overview_P0_05.png | 1443 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_overview_P0_05.png) |
| 01_LIGHTING_AB/AB_1280x720_road_Legacy_P0_04.png | 837 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_road_Legacy_P0_04.png) |
| 01_LIGHTING_AB/AB_1280x720_road_P0_05.png | 1068 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_road_P0_05.png) |
| 01_LIGHTING_AB/AB_1280x720_ruins_Legacy_P0_04.png | 920 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_ruins_Legacy_P0_04.png) |
| 01_LIGHTING_AB/AB_1280x720_ruins_P0_05.png | 1106 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_ruins_P0_05.png) |
| 01_LIGHTING_AB/AB_1280x720_vegetation_Legacy_P0_04.png | 782 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_vegetation_Legacy_P0_04.png) |
| 01_LIGHTING_AB/AB_1280x720_vegetation_P0_05.png | 977 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1280x720_vegetation_P0_05.png) |
| 01_LIGHTING_AB/AB_1600x900_overview_Legacy_P0_04.png | 1713 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1600x900_overview_Legacy_P0_04.png) |
| 01_LIGHTING_AB/AB_1600x900_overview_P0_05.png | 2136 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/AB_1600x900_overview_P0_05.png) |
| 01_LIGHTING_AB/side_by_side_AB_1280x720_building_closeup.png | 1505 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1280x720_building_closeup.png) |
| 01_LIGHTING_AB/side_by_side_AB_1280x720_overview.png | 1535 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1280x720_overview.png) |
| 01_LIGHTING_AB/side_by_side_AB_1280x720_road.png | 1116 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1280x720_road.png) |
| 01_LIGHTING_AB/side_by_side_AB_1280x720_ruins.png | 1154 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1280x720_ruins.png) |
| 01_LIGHTING_AB/side_by_side_AB_1280x720_vegetation.png | 1060 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1280x720_vegetation.png) |
| 01_LIGHTING_AB/side_by_side_AB_1600x900_overview.png | 1522 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/01_LIGHTING_AB/side_by_side_AB_1600x900_overview.png) |
| 02_HIGHLAND/ENV_highland_NC_elevated.png | 1152 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/02_HIGHLAND/ENV_highland_NC_elevated.png) |
| 02_HIGHLAND/ENV_highland_NC_front.png | 1075 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/02_HIGHLAND/ENV_highland_NC_front.png) |
| 02_HIGHLAND/ENV_highland_NC_rts.png | 1182 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/02_HIGHLAND/ENV_highland_NC_rts.png) |
| 02_HIGHLAND/ENV_highland_NW_elevated.png | 1166 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/02_HIGHLAND/ENV_highland_NW_elevated.png) |
| 02_HIGHLAND/ENV_highland_NW_front.png | 1082 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/02_HIGHLAND/ENV_highland_NW_front.png) |
| 02_HIGHLAND/ENV_highland_NW_rts.png | 1162 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/02_HIGHLAND/ENV_highland_NW_rts.png) |
| 03_HOUSES/ENV_house_A_Farmhouse_elevated.png | 876 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_A_Farmhouse_elevated.png) |
| 03_HOUSES/ENV_house_A_Farmhouse_front.png | 851 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_A_Farmhouse_front.png) |
| 03_HOUSES/ENV_house_A_Farmhouse_rts.png | 930 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_A_Farmhouse_rts.png) |
| 03_HOUSES/ENV_house_A_Farmhouse_side.png | 888 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_A_Farmhouse_side.png) |
| 03_HOUSES/ENV_house_B_BrickWorkshop_elevated.png | 908 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_B_BrickWorkshop_elevated.png) |
| 03_HOUSES/ENV_house_B_BrickWorkshop_front.png | 861 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_B_BrickWorkshop_front.png) |
| 03_HOUSES/ENV_house_B_BrickWorkshop_rts.png | 941 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_B_BrickWorkshop_rts.png) |
| 03_HOUSES/ENV_house_B_BrickWorkshop_side.png | 860 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_B_BrickWorkshop_side.png) |
| 03_HOUSES/ENV_house_C_StoneTownhouse_elevated.png | 858 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_C_StoneTownhouse_elevated.png) |
| 03_HOUSES/ENV_house_C_StoneTownhouse_front.png | 860 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_C_StoneTownhouse_front.png) |
| 03_HOUSES/ENV_house_C_StoneTownhouse_rts.png | 905 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_C_StoneTownhouse_rts.png) |
| 03_HOUSES/ENV_house_C_StoneTownhouse_side.png | 852 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_house_C_StoneTownhouse_side.png) |
| 03_HOUSES/ENV_houses_north_row.png | 1338 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_houses_north_row.png) |
| 03_HOUSES/ENV_houses_south_row.png | 1258 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/03_HOUSES/ENV_houses_south_row.png) |
| 04_ROAD_MATERIALS/ENV_material_concrete_pad.png | 1216 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_material_concrete_pad.png) |
| 04_ROAD_MATERIALS/ENV_material_grass.png | 1247 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_material_grass.png) |
| 04_ROAD_MATERIALS/ENV_material_mud_crater_soil.png | 1016 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_material_mud_crater_soil.png) |
| 04_ROAD_MATERIALS/ENV_material_plaza.png | 1358 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_material_plaza.png) |
| 04_ROAD_MATERIALS/ENV_road_loop_mid.png | 1263 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_loop_mid.png) |
| 04_ROAD_MATERIALS/ENV_road_mid.png | 1464 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_mid.png) |
| 04_ROAD_MATERIALS/ENV_road_near.png | 1009 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_near.png) |
| 04_ROAD_MATERIALS/ENV_road_rts.png | 1356 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/04_ROAD_MATERIALS/ENV_road_rts.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_crater_46_33_near.png | 968 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_crater_46_33_near.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_crater_46_33_rts.png | 1301 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_crater_46_33_rts.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_crater_90_62_near.png | 1053 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_crater_90_62_near.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_crater_90_62_rts.png | 1250 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_crater_90_62_rts.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_ruin_East_rts.png | 1115 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_ruin_East_rts.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_ruin_North_near.png | 1105 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_ruin_North_near.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_ruin_North_rts.png | 1106 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_ruin_North_rts.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_ruin_South_near.png | 1070 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_ruin_South_near.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_ruin_West_near.png | 1032 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_ruin_West_near.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_vegetation_north_near.png | 978 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_vegetation_north_near.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_vegetation_north_rts.png | 1067 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_vegetation_north_rts.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_vegetation_northbelt_rts.png | 1180 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_vegetation_northbelt_rts.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_vegetation_west_near.png | 1061 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_vegetation_west_near.png) |
| 05_RUINS_CRATERS_VEGETATION/ENV_vegetation_west_rts.png | 1154 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/05_RUINS_CRATERS_VEGETATION/ENV_vegetation_west_rts.png) |
| 06_R4_IN_SCENE/BF_AllThree_Blue_rts.png | 1358 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_AllThree_Blue_rts.png) |
| 06_R4_IN_SCENE/BF_AllThree_Red_rts.png | 1307 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_AllThree_Red_rts.png) |
| 06_R4_IN_SCENE/BF_BlueRed_battlefield_sameframe.png | 1437 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_BlueRed_battlefield_sameframe.png) |
| 06_R4_IN_SCENE/BF_V14_Blue_elevated.png | 1328 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Blue_elevated.png) |
| 06_R4_IN_SCENE/BF_V14_Blue_front.png | 1159 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Blue_front.png) |
| 06_R4_IN_SCENE/BF_V14_Blue_road_connection.png | 1136 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Blue_road_connection.png) |
| 06_R4_IN_SCENE/BF_V14_Blue_rts.png | 1378 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Blue_rts.png) |
| 06_R4_IN_SCENE/BF_V14_Blue_side.png | 1246 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Blue_side.png) |
| 06_R4_IN_SCENE/BF_V14_Blue_terrain_fusion.png | 1342 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Blue_terrain_fusion.png) |
| 06_R4_IN_SCENE/BF_V14_Red_elevated.png | 1177 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Red_elevated.png) |
| 06_R4_IN_SCENE/BF_V14_Red_front.png | 1081 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Red_front.png) |
| 06_R4_IN_SCENE/BF_V14_Red_rts.png | 1200 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Red_rts.png) |
| 06_R4_IN_SCENE/BF_V14_Red_side.png | 995 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V14_Red_side.png) |
| 06_R4_IN_SCENE/BF_V15A_Blue_elevated.png | 1114 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Blue_elevated.png) |
| 06_R4_IN_SCENE/BF_V15A_Blue_front.png | 1115 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Blue_front.png) |
| 06_R4_IN_SCENE/BF_V15A_Blue_rts.png | 1221 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Blue_rts.png) |
| 06_R4_IN_SCENE/BF_V15A_Blue_side.png | 1279 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Blue_side.png) |
| 06_R4_IN_SCENE/BF_V15A_Red_elevated.png | 1251 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Red_elevated.png) |
| 06_R4_IN_SCENE/BF_V15A_Red_front.png | 1113 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Red_front.png) |
| 06_R4_IN_SCENE/BF_V15A_Red_rts.png | 1179 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Red_rts.png) |
| 06_R4_IN_SCENE/BF_V15A_Red_side.png | 1053 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15A_Red_side.png) |
| 06_R4_IN_SCENE/BF_V15B_Blue_elevated.png | 1204 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Blue_elevated.png) |
| 06_R4_IN_SCENE/BF_V15B_Blue_front.png | 1098 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Blue_front.png) |
| 06_R4_IN_SCENE/BF_V15B_Blue_rts.png | 1110 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Blue_rts.png) |
| 06_R4_IN_SCENE/BF_V15B_Blue_side.png | 1089 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Blue_side.png) |
| 06_R4_IN_SCENE/BF_V15B_Blue_terrain_fusion.png | 1244 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Blue_terrain_fusion.png) |
| 06_R4_IN_SCENE/BF_V15B_Red_elevated.png | 1268 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Red_elevated.png) |
| 06_R4_IN_SCENE/BF_V15B_Red_front.png | 1169 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Red_front.png) |
| 06_R4_IN_SCENE/BF_V15B_Red_rts.png | 1297 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Red_rts.png) |
| 06_R4_IN_SCENE/BF_V15B_Red_side.png | 1040 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/BF_V15B_Red_side.png) |
| 06_R4_IN_SCENE/ENV_blue_red_battlefield_wide.png | 1440 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/ENV_blue_red_battlefield_wide.png) |
| 06_R4_IN_SCENE/V14_R4_BlueRed_same_frame.png | 406 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_BlueRed_same_frame.png) |
| 06_R4_IN_SCENE/V14_R4_elevated_Blue.png | 344 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_elevated_Blue.png) |
| 06_R4_IN_SCENE/V14_R4_elevated_Red.png | 344 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_elevated_Red.png) |
| 06_R4_IN_SCENE/V14_R4_front_Blue.png | 283 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_front_Blue.png) |
| 06_R4_IN_SCENE/V14_R4_front_Red.png | 283 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_front_Red.png) |
| 06_R4_IN_SCENE/V14_R4_game_rts_Blue.png | 347 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_game_rts_Blue.png) |
| 06_R4_IN_SCENE/V14_R4_side_Blue.png | 198 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V14_R4_side_Blue.png) |
| 06_R4_IN_SCENE/V15A_R4_BlueRed_same_frame.png | 407 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_BlueRed_same_frame.png) |
| 06_R4_IN_SCENE/V15A_R4_elevated_Blue.png | 328 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_elevated_Blue.png) |
| 06_R4_IN_SCENE/V15A_R4_elevated_Red.png | 328 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_elevated_Red.png) |
| 06_R4_IN_SCENE/V15A_R4_front_Blue.png | 272 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_front_Blue.png) |
| 06_R4_IN_SCENE/V15A_R4_front_Red.png | 274 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_front_Red.png) |
| 06_R4_IN_SCENE/V15A_R4_game_rts_Blue.png | 353 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_game_rts_Blue.png) |
| 06_R4_IN_SCENE/V15A_R4_side_Blue.png | 217 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15A_R4_side_Blue.png) |
| 06_R4_IN_SCENE/V15B_R4_BlueRed_same_frame.png | 343 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_BlueRed_same_frame.png) |
| 06_R4_IN_SCENE/V15B_R4_elevated_Blue.png | 267 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_elevated_Blue.png) |
| 06_R4_IN_SCENE/V15B_R4_elevated_Red.png | 267 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_elevated_Red.png) |
| 06_R4_IN_SCENE/V15B_R4_front_Blue.png | 229 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_front_Blue.png) |
| 06_R4_IN_SCENE/V15B_R4_front_Red.png | 228 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_front_Red.png) |
| 06_R4_IN_SCENE/V15B_R4_game_rts_Blue.png | 294 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_game_rts_Blue.png) |
| 06_R4_IN_SCENE/V15B_R4_side_Blue.png | 145 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/06_R4_IN_SCENE/V15B_R4_side_Blue.png) |
| 07_HUD_AND_FLOW/PC_run_1280x720_battle_R4_scene.png | 1213 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1280x720_battle_R4_scene.png) |
| 07_HUD_AND_FLOW/PC_run_1280x720_battle.png | 1189 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1280x720_battle.png) |
| 07_HUD_AND_FLOW/PC_run_1280x720_settlement.png | 1145 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1280x720_settlement.png) |
| 07_HUD_AND_FLOW/PC_run_1280x720_tech_expanded.png | 1216 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1280x720_tech_expanded.png) |
| 07_HUD_AND_FLOW/PC_run_1600x900_battle.png | 1813 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1600x900_battle.png) |
| 07_HUD_AND_FLOW/PC_run_1600x900_tech_expanded.png | 1817 KB | [raw](https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_05/07_HUD_AND_FLOW/PC_run_1600x900_tech_expanded.png) |

---

生成主体：Doubao MainAgent · 公开审查仓库：MercedeMir/GreyRidge-P0-01-Review-Readable · 目录 `GR_P0_05/`
