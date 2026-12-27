# GR-A-01 公开发布与匿名回读核验记录（Publication Verification）

| 项目 | 内容 |
|---|---|
| 关联阶段 | GR-A — Product & Art Direction Specification（GR-A-01） |
| 日期 | 2026-12-28（UTC+8） |
| 公开仓库 | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable` |
| 独立文档分支 | `gr-a-01`（基于 `main` = `d799f0606097c2012d9d2ddadc72d0646a1bf048` 创建；未修改 `main`、正式工程分支或既有 `gr-master-plan-01` / `gr-master-plan-01a` 分支） |
| 内容提交（7 份正式文档） | commit SHA `3a840da49c45c9b72b74bc13e57c922fdf550f81`（父提交 `d799f0606097c2012d9d2ddadc72d0646a1bf048`；仅新增 `GR_A_01/` 下 7 个文件，+1,744 行，−0 行，无删除/修改既有文件） |
| 本辅助核验文件 | `GR_A_01/GR_A_01_PUBLISH_VERIFICATION.md`（不属于七份正式文档；作为后续独立提交发布，最终分支 HEAD 的 commit SHA 与本文件 SHA-256 见公开分支 HEAD/最终交付汇报，避免正文自指） |
| 正式工程状态 | `wp/integrate-v035` / HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012` 未修改；`gr-a-01` 分支仅存在公开审查仓库，与正式工程仓库无关 |

## 1. 七份正式文档：文件大小、SHA-256、公开地址与匿名回读结果

**匿名回读执行事实（2026-12-28）**：不携带 GitHub 凭据；
- Raw Markdown：`curl` 经本机代理读取 `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/<文件>`，7 个文件均 **HTTP 200**，下载字节数与本地文件一致，SHA-256 复算完全一致；
- GitHub 页面：`curl` 读取 `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/<文件>`，7 个页面均 **HTTP 200**，HTML 含对应文件名与 `GR-A-01` 标题内容；
- GitHub API commit 查询：`https://api.github.com/repos/MercedeMir/GreyRidge-P0-01-Review-Readable/commits/3a840da49c45c9b72b74bc13e57c922fdf550f81` 返回 7 个新增文件、+1,744 行、−0 行（仅新增）。

| # | 文件（`GR_A_01/` 下） | 字节数 | SHA-256 | GitHub 页面 URL | Raw URL | 匿名回读 |
|---|---|---|---|---|---|---|
| 1 | `GR_A_01_ART_DIRECTION_BIBLE.md` | 41,151 | `2F02BBDF76022D5FC01A672EA2701E15D6A22B884990D090FBD4C74CCAFCD732` | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/GR_A_01_ART_DIRECTION_BIBLE.md` | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/GR_A_01_ART_DIRECTION_BIBLE.md` | HTTP 200；41,151 bytes；SHA 一致；页面 HTTP 200 含标题 |
| 2 | `GR_A_01_ASSET_DISPOSITION_SPEC.md` | 36,999 | `4129AD1D120A4C9741D93674DD13A093757B3B5C5124F4970BB3294D5A66610D` | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/GR_A_01_ASSET_DISPOSITION_SPEC.md` | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/GR_A_01_ASSET_DISPOSITION_SPEC.md` | HTTP 200；36,999 bytes；SHA 一致；页面 HTTP 200 含标题 |
| 3 | `GR_A_01_PC_ANDROID_UI_SPEC.md` | 50,851 | `A6DE919BDF4B5522BDF1093562000C886AF9E84576BCFF9E07ECDC6FD1FEEFDC` | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/GR_A_01_PC_ANDROID_UI_SPEC.md` | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/GR_A_01_PC_ANDROID_UI_SPEC.md` | HTTP 200；50,851 bytes；SHA 一致；页面 HTTP 200 含标题 |
| 4 | `GR_A_01_P0_STAGE_CROSSWALK.md` | 33,024 | `308964656348C49D2FA70802995096629442544CCE9F275DBFC16CC533EF91F4` | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/GR_A_01_P0_STAGE_CROSSWALK.md` | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/GR_A_01_P0_STAGE_CROSSWALK.md` | HTTP 200；33,024 bytes；SHA 一致；页面 HTTP 200 含标题 |
| 5 | `GR_A_01_PLATFORM_PERFORMANCE_BUDGET.md` | 32,984 | `2C96DC1CCFF14EA9854E4F08DC1620FF6D3DC5E735B4B136B6F3CDAEA8B40E37` | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/GR_A_01_PLATFORM_PERFORMANCE_BUDGET.md` | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/GR_A_01_PLATFORM_PERFORMANCE_BUDGET.md` | HTTP 200；32,984 bytes；SHA 一致；页面 HTTP 200 含标题 |
| 6 | `GR_A_01_QUALITY_ACCEPTANCE_STANDARD.md` | 30,453 | `C42877383EC0DC9C55439721836E2C303043D3FD7DF0E0424E0B606F666A71A2` | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/GR_A_01_QUALITY_ACCEPTANCE_STANDARD.md` | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/GR_A_01_QUALITY_ACCEPTANCE_STANDARD.md` | HTTP 200；30,453 bytes；SHA 一致；页面 HTTP 200 含标题 |
| 7 | `GR_A_01_EXECUTION_REPORT.md` | 20,553 | `B090B265F0F58A3CB5F5553FB0218CAF60E7F526E3B098DE131CC17980F2CD2E` | `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-a-01/GR_A_01/GR_A_01_EXECUTION_REPORT.md` | `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-a-01/GR_A_01/GR_A_01_EXECUTION_REPORT.md` | HTTP 200；20,553 bytes；SHA 一致；页面 HTTP 200 含标题 |

**七份正式文档合计**：7 个文件，共 **246,015 bytes**。本地副本路径：`E:\Game_AI_Agent\GreyRidge\GR_A_01\`（与公开仓库内容一致）。

## 2. 分支与范围核验

- 内容提交 `3a840da49c45c9b72b74bc13e57c922fdf550f81` 仅改动：`GR_A_01/` 下 7 个 `.md` 文件（GitHub API：7 files changed / +1,744 / −0，全部 `added`）；无任何修改/删除既有文件。
- `gr-a-01` 分支从 `main` `d799f0606097c2012d9d2ddadc72d0646a1bf048` 创建；`gr-master-plan-01`（`903b4457d6ea4dd25c6feb43a68bab8be041d263`）与 `gr-master-plan-01a`（`58f14996064c08531d3e4dcdac559c28fcdc2085`）未改；V1.0/V1.1 原文件未覆盖/未移动。
- 本辅助核验文件 `GR_A_01_PUBLISH_VERIFICATION.md` 作为 `gr-a-01` 上独立的后续提交新增，不修改七份正式文档内容；因此七份正式文档的 SHA-256 在内容提交与最终 HEAD 中保持不变。
- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame`：分支 `wp/integrate-v035` / HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012` / `git status --short` 37 条保持原样；本轮未发生任何正式工程修改、Unity 启动、构建、测试、截图、子智能体或历史证据清理。

## 3. 声明

- 本核验记录仅证明 GR-A-01 七份文档已公开、匿名可读且 SHA-256 一致，不构成 ChatGPT 独立验收结论，不代表任何美术/视觉/UI/P0/Android PASS，不解除 `GR-P0-06W DEVELOPMENT FREEZE`，不授权 B/C/D/E/F/M5/G 或 P1。
- **GR-A-01 完成不代表解除 GR-P0-06W DEVELOPMENT FREEZE。正式工程继续冻结，等待 ChatGPT 独立审查设计规格并由用户明确授权后，才能进入下一阶段。**