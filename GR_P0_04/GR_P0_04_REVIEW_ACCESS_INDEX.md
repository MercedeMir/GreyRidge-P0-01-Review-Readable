# GR-P0-04 审查访问索引（GR_P0_04 Review Access Index）

公开审查仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
本阶段目录：`GR_P0_04/`（分支 `main`，保留既有 `GR_P0_02/`、`GR_P0_03/`，未覆盖旧目录）

> 所有核心报告、测试 XML、构建/运行记录、Unity 日志、真实截图与 SHA-256 均为仓库内可直接在线读取的明文件；不以加密 ZIP 作为唯一交付，不需要用户上传任何附件，也不要求用户替 MainAgent 搬运文件。

## 1. 先读这些

| 内容 | 在线路径 |
|---|---|
| 阶段关闭执行报告（总览/验收对照/停止状态） | [`GR_P0_04/GR_P0_04_CLOSEOUT_REPORT.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/GR_P0_04_CLOSEOUT_REPORT.md) |
| 本索引 | [`GR_P0_04/GR_P0_04_REVIEW_ACCESS_INDEX.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/GR_P0_04_REVIEW_ACCESS_INDEX.md) |
| SHA-256 总清单 | [`GR_P0_04/13_HASHES/GR_P0_04_SHA256SUMS.txt`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/13_HASHES/GR_P0_04_SHA256SUMS.txt) |
| Git / 保护核对 | [`GR_P0_04/12_GIT_PROTECTION/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/12_GIT_PROTECTION/README.md) |
| 匿名回读核验 | `GR_P0_04/13_HASHES/GITHUB_ANONYMOUS_READBACK_VERIFY.md` |

## 2. 任务 A — UDS 稳定性（沿用 P0-03 根因）

- [`01_UDS_RECOVERY/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/01_UDS_RECOVERY/README.md)
- `01_UDS_RECOVERY/final_jobs/`：EditMode attempt2、PlayModeTargeted attempt2、PlayMode attempt4、BuildPc attempt8、CompileCheck attempt1 的 `job_result.json`、`uds_summary.txt`、`command.txt`
- `01_UDS_RECOVERY/scripts/`：`run_unity_job.ps1`、`run_job_wrapper.ps1`、`run_pc_verify.ps1`

## 3. 测试闭环（最终代码/资产状态）

- [`02_EDITMODE/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/02_EDITMODE/README.md)：`editmode.xml`（362/362）、`unity.log`、`job_result.json`
- [`03_PLAYMODE_TARGETED/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/03_PLAYMODE_TARGETED/README.md)：`playmode_targeted.xml`（20/20）、`unity.log`、`job_result.json`
- [`04_PLAYMODE_FULL/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/04_PLAYMODE_FULL/README.md)：`playmode.xml`（71/71）、`unity.log`（50,217,135 B 完整日志）、`job_result.json`、`P0_04_TEST_CONTRACT_UPDATE.patch`、`historical/`（attempt1 66/71、attempt3 70/71 失败 XML 保留）

## 4. 任务 B — 三座建筑 R3（等待 ChatGPT 独立美术审查）

| 建筑 | 报告 | 真实 Unity URP 截图（7 张/座） | 资产哈希/校验 |
|---|---|---|---|
| V14 ArmorFactory R3 | [`05_V14_ARMOR_FACTORY_R2/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/05_V14_ARMOR_FACTORY_R2/README.md) | `V14_R3_{front_Blue,side_Blue,elevated_Blue,game_rts_Blue,front_Red,elevated_Red,BlueRed_same_frame}.png` | `asset_hashes.csv`、`unity_verify_entry.json` |
| V15A ArtilleryFactory R3 | [`06_V15A_ARTILLERY_FACTORY_R2/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/06_V15A_ARTILLERY_FACTORY_R2/README.md) | `V15A_R3_{...}.png`（同上 7 视角） | `asset_hashes.csv`、`unity_verify_entry.json` |
| V15B ResearchCenter R3 | [`07_V15B_RESEARCH_CENTER_R2/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/07_V15B_RESEARCH_CENTER_R2/README.md) | `V15B_R3_{...}.png`（同上 7 视角） | `asset_hashes.csv`、`unity_verify_entry.json` |

- 源脚本、R3 FBX、36 材质、`.blend` 与 manifest 副本：`GR_P0_04/R3_SOURCE/`（132 张 512² PNG 贴图未复制到 GitHub，逐文件 SHA-256 见 `13_HASHES/R3_ASSET_SHA256SUMS.csv`，本体在工程 `Assets/GreyRidge/Art/Textures/Buildings/R3/`）。
- **声明：MainAgent 不自签建筑美术 PASS、不自签 P0 最终 PASS；最终由 ChatGPT 独立审查裁定。**

## 5. 任务 C/D — 正式战场接入与环境改善

- 战场接入报告：[`08_BATTLEFIELD_INTEGRATION/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/08_BATTLEFIELD_INTEGRATION/README.md)
  - 真实 `01_GreyboxBattle` 截图 29 张：`08_BATTLEFIELD_INTEGRATION/captures/BF_*.png`（含每座 Blue/Red front/side/elevated/rts、`BF_AllThree_Blue_rts.png`、`BF_BlueRed_battlefield_sameframe.png`、`BF_V14_Blue_road_connection.png`、`BF_V14_Blue_terrain_fusion.png`、`BF_V15B_Blue_terrain_fusion.png`）
  - 接入代码差异：`08_BATTLEFIELD_INTEGRATION/P0_04_RUNTIME_CODE_DIFF.patch`；`verify.json`、`verify.log`
- 环境改善报告：[`09_ENV_VISUAL_IMPROVEMENT/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/09_ENV_VISUAL_IMPROVEMENT/README.md)
  - 剩余问题与下一阶段清单：`09_ENV_VISUAL_IMPROVEMENT/NEXT_STAGE_ENVIRONMENT_BACKLOG.md`
  - 新纹理预览：`09_ENV_VISUAL_IMPROVEMENT/texture_previews/`

## 6. Windows 构建/实跑、HUD 与保护

- Windows：[`10_WINDOWS_BUILD_RUN/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/10_WINDOWS_BUILD_RUN/README.md)
  - `pc-build-record.json`（attempt8，exe sha256 `729e4487...5eb3ab`）、`build_unity.log`、`pc_run_result.json`、`player.log`、`verify.json`、`verify.log`、`captures/`（55 PNG 全部真实运行截图，含 29 张 BF 与 5 张 PC_run）
- HUD 与流程：[`11_HUD_AND_FLOW/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/11_HUD_AND_FLOW/README.md)：`captures/PC_run_*.png`（1280×720 battle/tech/settlement、1600×900 battle/tech）、`hud_checks_extracted.txt`
- Git 保护：[`12_GIT_PROTECTION/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_04/12_GIT_PROTECTION/README.md)、`protected_hash_pre_post_restore.json`、`git_status_*`、`P0_04_COMMIT_FILES.txt`、`ANDROID_BLOCKED_STATUS.md`
- 哈希：[`13_HASHES/`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_04/13_HASHES)

## 7. 状态与停止条件

- EditMode 全量 362/362、PlayMode 专项 20/20、PlayMode 全量 71/71、Windows Development Build/实跑通过（最终代码/资产）。
- Android 保持 **BLOCKED**（无真实设备，不伪造运行验证；未改签名/未索取私钥）。
- P1 **NOT STARTED**；正式工程未 Push/Merge/Rebase。
- V14/V15A/V15B R3 美术与整体画面等待 ChatGPT 独立审查；MainAgent 未自签 P0 最终 PASS，已停止等待审查。