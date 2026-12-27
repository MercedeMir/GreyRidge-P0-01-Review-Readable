# GR-P0-03 审查访问索引（GR_P0_03 Review Access Index）

公开审查仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
本阶段目录：`GR_P0_03/`（分支 `main`，与既有 `GR_P0_01/`、`GR_P0_02/` 并列，未覆盖旧目录）

> 所有核心报告、日志、测试 XML、Unity 真实截图与 SHA-256 均为仓库内可直接在线读取的明文件；不以加密 ZIP 作为唯一交付，不需要用户上传任何附件。

## 1. 先读这些

| 内容 | 在线路径 |
|---|---|
| 阶段关闭报告（总览/验收对照/停止状态） | [`GR_P0_03/GR_P0_03_CLOSEOUT_REPORT.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/GR_P0_03_CLOSEOUT_REPORT.md) |
| SHA-256 总清单 | [`GR_P0_03/10_HASHES/GR_P0_03_SHA256SUMS.txt`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/10_HASHES/GR_P0_03_SHA256SUMS.txt) |
| Git / 保护核对 | [`GR_P0_03/09_GIT_PROTECTION/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/09_GIT_PROTECTION/README.md) |

## 2. 任务 A — UDS 根因与恢复

- 根因报告：[`01_UDS_ROOT_CAUSE/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/01_UDS_ROOT_CAUSE/README.md)
  - sbox 崩溃证据：`01_UDS_ROOT_CAUSE/sbox_host_datastore_events.txt`、`sbox_core_Unity.DataStore.exe_21668_crash.log`
  - 句柄探针：`01_UDS_ROOT_CAUSE/handle_probe_out.txt`、`handle_probe2_out.txt`
  - 失败日志：`01_UDS_ROOT_CAUSE/failing_runs/`（含 `PlayMode_attempt1_job_result.json`、关键日志行）
  - 对照实验：`01_UDS_ROOT_CAUSE/experiments/`（exp1–exp9、prelaunch、wmi_probe）
  - DataStore 备份清单：`01_UDS_ROOT_CAUSE/backup_DataStore_original_inventory.csv`
- 恢复报告：[`02_UDS_RECOVERY/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/02_UDS_RECOVERY/README.md)
  - 成功作业 UDS 日志：`02_UDS_RECOVERY/successful_runs/`（CompileCheck attempt10、EditMode/PlayModeTargeted/PlayMode attempt2、BuildPc attempt3）
  - 脚本副本：`02_UDS_RECOVERY/scripts/`（`run_unity_job.ps1`、`run_job_wrapper.ps1`、`preflight.ps1`、`run_pc_verify.ps1`）
  - 汇总：`02_UDS_RECOVERY/successful_runs_summary.csv`

## 3. 任务 B — 测试闭环与 Windows 交付

- EditMode：[`03_EDITMODE/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/03_EDITMODE/README.md)
  - XML：`03_EDITMODE/editmode.xml`（362/362）
  - 完整日志：`03_EDITMODE/unity.log`、`03_EDITMODE/job_result.json`
- PlayMode 与 Windows：[`04_PLAYMODE/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/04_PLAYMODE/README.md)
  - 专项 XML：`04_PLAYMODE/playmode_targeted/playmode_targeted.xml`（20/20），完整日志 `04_PLAYMODE/playmode_targeted/unity.log`
  - 全量 XML：`04_PLAYMODE/playmode_full/playmode.xml`（71/71），完整日志 `04_PLAYMODE/playmode_full/unity.log`（51,021,560 B）
  - 历史 attempt1：`04_PLAYMODE/historical/`
  - Windows 构建与实跑：`04_PLAYMODE/windows_pc/`（`pc-build-record.json`、`pc_run_result.json`、`verify.json`、`verify.log`、`player.log`、`screens/` 三张实跑截图）
  - 注：为控制仓库体积，Windows 构建产物（约 466 MB）不上传 GitHub；构建/运行原始记录、校验和与全部截图已上传，完整构建产物在本机 `E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE\builds\PC\attempt3\`。

## 4. 任务 C — 建筑视觉重制（等待 ChatGPT 独立美术审查）

| 建筑 | 报告 | 真实 Unity URP 截图（7 张/座） |
|---|---|---|
| V14 ArmorFactory R2 | [`05_V14_ARMOR_FACTORY_R2/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/05_V14_ARMOR_FACTORY_R2/README.md) | `05_V14_ARMOR_FACTORY_R2/captures/`（`front_Blue`、`side_Blue`、`elevated_Blue`、`game_rts_Blue`、`front_Red`、`elevated_Red`、`BlueRed_same_frame`）；旧版对照 `legacy_P0_02/` |
| V15A ArtilleryFactory R2 | [`06_V15A_ARTILLERY_FACTORY_R2/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/06_V15A_ARTILLERY_FACTORY_R2/README.md) | `06_V15A_ARTILLERY_FACTORY_R2/captures/`；旧版对照 `legacy_P0_02/` |
| V15B ResearchCenter R2 | [`07_V15B_RESEARCH_CENTER_R2/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/07_V15B_RESEARCH_CENTER_R2/README.md) | `07_V15B_RESEARCH_CENTER_R2/captures/`；旧版对照 `legacy_P0_02/` |

- 每座目录另有：`unity_verify_entry.json`、`r2_model_manifest.json`、`r2_unity_assets_manifest.json`、`asset_hashes.csv`、`unity_render_log.txt`。
- R2 源脚本/FBX/材质/manifest 副本：`GR_P0_03/R2_SOURCE/`（未复制 32MB 贴图源 PNG；完整贴图在工程 `Assets/GreyRidge/Art/Textures/Buildings/R2/`，逐文件 SHA-256 见各建筑 `asset_hashes.csv` 与总清单）。
- **声明**：MainAgent 不自签美术 PASS，最终结论等待 ChatGPT 独立审查。

## 5. 任务 D/E — 战场环境审计与 Android 状态

- 战场环境视觉审计：[`08_BATTLEFIELD_VISUAL_AUDIT/README.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/08_BATTLEFIELD_VISUAL_AUDIT/README.md)
- 下一阶段环境改进清单：[`08_BATTLEFIELD_VISUAL_AUDIT/NEXT_STAGE_ENVIRONMENT_BACKLOG.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/08_BATTLEFIELD_VISUAL_AUDIT/NEXT_STAGE_ENVIRONMENT_BACKLOG.md)
- 实跑截图：`08_BATTLEFIELD_VISUAL_AUDIT/screenshots/`（battle / tech_expanded / settlement）；旧版对照 `legacy_P0_02/`
- Android 状态（BLOCKED，Debug 自动签名）：[`09_GIT_PROTECTION/ANDROID_BLOCKED_STATUS.md`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/09_GIT_PROTECTION/ANDROID_BLOCKED_STATUS.md)
- Android P0-02 离线核验副本：`09_GIT_PROTECTION/android_p0_02_verification/`

## 6. 快速核验命令（可选）

```powershell
# 下载文件后重算 SHA-256（Windows PowerShell）
$base='https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/main/GR_P0_03/'
Invoke-WebRequest ($base+'10_HASHES/GR_P0_03_SHA256SUMS.txt') -OutFile GR_P0_03_SHA256SUMS.txt
Invoke-WebRequest ($base+'04_PLAYMODE/playmode_full/playmode.xml') -OutFile playmode.xml
(Get-FileHash .\playmode.xml -Algorithm SHA256).Hash
```

详见 [`10_HASHES/REVIEW_ACCESS_SHA256SUMS.txt`](https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_03/10_HASHES/REVIEW_ACCESS_SHA256SUMS.txt)（本索引与关键入口文件校验）。