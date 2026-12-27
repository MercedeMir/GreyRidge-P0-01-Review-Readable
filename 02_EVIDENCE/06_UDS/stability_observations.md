# UDS 与 Worker 环境稳定性观察报告（GR-P0-01-REVIEW-HANDOFF）

- 生成时间：2026-12-27（Asia/Shanghai）
- 证据范围：只读取并复制 GR-P0-01 已产生的原始日志；本次交接**未重新运行 Unity、未补做测试或构建**。
- 结论摘要：
  1. **本轮未发生任务挂起或超时**：5 个执行记录全部 exit code 0，`timedOut=false`，无 `taskkill` / 重试。
  2. **本轮仍出现 Worker 连接超时警告**：Android 构建 `BuildAndroid_attempt1.unity.log` L1583 有 1 条 `worker timed out connecting with editor`（Worker 0），但构建继续完成并正常退出。
  3. **UDS 根因未修复**：`Logs\UDS-Service.log` 与 `Logs\AssetImportWorkerHW{0,1}-UDS.log` 仍记录 `Failed to open database: 6` / `udsdb_open` 错误 6；Editor-UDS 记录 `Service connected: false`。
  4. **当前仍存在环境稳定性风险**：本轮未挂起不等于 UDS 已解决；继续禁止删除 Library/UDS 数据库、禁止切换 Unity 版本或修改系统注册表来规避。

## 1. 任务退出与残留进程核验

原始任务执行记录位于 `06_UDS/task_exit_records/`（原件路径：`E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE\jobs\<Job>\attempt1\job_result.json`）。

| 任务 | attempt | 开始 → 结束（+08:00） | 耗时 | exitCode | timedOut | killedProcessTree | postUnityFamilyProcessCount | 原始退出日志关键行 |
|---|---|---:|---:|---:|---|---|---|---|
| EditMode | attempt1 | 2026-12-27 11:08:30 → 11:11:52 | 202.36 s | 0 | false | false | 0 | `Test run completed. Exiting with code 0 (Ok). Run completed.` |
| PlayMode | attempt1 | 2026-12-27 11:12:10 → 11:16:17 | 247.88 s | 0 | false | false | 0 | `Test run completed. Exiting with code 0 (Ok). Run completed.` |
| BuildPc | attempt1 | 2026-12-27 11:16:58 → 11:22:26 | 328.54 s | 0 | false | false | 0 | `Exiting batchmode successfully now!` |
| BuildAndroid | attempt1 | 2026-12-27 11:24:55 → 11:35:18 | 622.63 s | 0 | false | false | 0 | `Exiting batchmode successfully now!`（构建日志含 `Build Finished, Result: Success.`） |
| PCPlayer | attempt1 | 2026-12-27 11:23:47 → 11:24:06 | 19.46 s | 0 | false | N/A（非 Unity 批处理） | 未记录残留；播放器退出后无残留 `GreyRidgeFrontline_P0_01_Win64` | `player_job_result.json`：`pcVerifyOk=true` |

- 未出现 `attempt2` 目录或超时重试记录；5 个任务全部为第一次尝试成功。
- 原始 `job_result.json` 的 `postUnityFamilyProcessCount` 均为 0；本轮构建/测试结束后也已人工确认无 `Unity` / `AssetImportWorker` / `adb` / `java` 残留进程；本次交接整理期间同样没有启动 Unity。

## 2. 本轮 UDS 与 Worker 日志事实

### 2.1 Android 构建期间的 Worker 连接超时警告（原始日志）

- 文件（交接副本）：`06_UDS/uds_logs/P0_BuildAndroid_attempt1.unity.log`
- 原始路径：`E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE\jobs\BuildAndroid\attempt1\unity.log`
- 原文件 SHA-256：`B42B361FA03CFEFDA0140ECCC7360E487215FDFB21959A29DA67FC03D70F9D4B`（186,644 B）
- 关键原始行（L1583）：
  `[OnDemand] Worker 0: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 0 at /Logs.`
- 后续事实：该警告后构建继续执行并输出 `Build Finished, Result: Success.`（L1630）、`[GRP0] ANDROID_BUILD_OK`（L1667）与 `Exiting batchmode successfully now!`（L1698），任务 exit code 0；本轮 Android 构建没有像历史 V15B 构建那样在退出阶段挂起。

### 2.2 仍存在的 UDS 数据库打开错误

| 交接副本 | 原始路径 | 字节 | SHA-256 | 关键事实 |
|---|---|---:|---|---|
| `06_UDS/uds_logs/UDS-Service.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\UDS-Service.log` | 4,187 | `B4EF0E4424A81B4C73D1521972792393C6F0B8DF8186C5B440AFCE3D996F1544` | L14 `[Error] Failed to open database: 6 : ...`；L18-23 `Unity.DataStore ... uds_cleanup`；L31 `[Error] Failed to open database` |
| `06_UDS/uds_logs/UDS-Service-prev.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\UDS-Service-prev.log` | 4,187 | `B4EF0E4424A81B4C73D1521972792393C6F0B8DF8186C5B440AFCE3D996F1544` | 与 UDS-Service.log 同内容（上一轮 Editor 生命周期副本） |
| `06_UDS/uds_logs/Editor-UDS.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\Editor-UDS.log` | 313 | `5DC738D44B5DBC37280C188618B5E95D092D02D2BC50632F0B5F3422DB32A9C4` | `System type: Client`；`Service connected: false`；`Shut down UDS service system complete` |
| `06_UDS/uds_logs/Editor-UDS-prev.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\Editor-UDS-prev.log` | 313 | `5DC738D44B5DBC37280C188618B5E95D092D02D2BC50632F0B5F3422DB32A9C4` | 同上（上一轮 Editor 生命周期副本） |
| `06_UDS/worker_logs/AssetImportWorkerHW0.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\AssetImportWorkerHW0.log` | 4,687 | `89B977F7B8ADA194B0F36BB45EF5372D0F5715ACE4E90EC5DB6956FC2A2392B6` | Worker 0 批处理启动日志（2026-12-27T03:26:59Z） |
| `06_UDS/worker_logs/AssetImportWorkerHW0-prev.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\AssetImportWorkerHW0-prev.log` | 4,686 | `88BE132E310EBA1C26A3342CC07B7C7987F8331C177FCCD030E43CD1A2031DEB` | 上一轮 Worker 0 启动日志 |
| `06_UDS/worker_logs/AssetImportWorkerHW0-UDS.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\AssetImportWorkerHW0-UDS.log` | 3,662 | `36C989D4BDBD79355F63C265059EE4878D61DD160B234844BB7C576FA1027AE5` | 含 `[Error] Failed to open database: 6` 与 `udsdb_open` → `initialise_database` → `connect_shared_system_data` → `uds_internal_system_init_as_client` → `UDSInterface` → `InitializeAssetDatabaseV2` 调用栈 |
| `06_UDS/worker_logs/AssetImportWorkerHW0-UDS-prev.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\AssetImportWorkerHW0-UDS-prev.log` | 3,662 | `36C989D4BDBD79355F63C265059EE4878D61DD160B234844BB7C576FA1027AE5` | 与 HW0-UDS.log 同哈希（同一错误模式） |
| `06_UDS/worker_logs/AssetImportWorkerHW1.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\AssetImportWorkerHW1.log` | 4,687 | `A1E3EF0E722AFE3A5A2475FFA414E477A7BF7CB363A3011F18C116CE4651D5A8` | Worker 1 批处理启动日志（2026-12-27T03:35:11Z） |
| `06_UDS/worker_logs/AssetImportWorkerHW1-UDS.log` | `E:\Game_AI_Agent\GreyRidgeGame\Logs\AssetImportWorkerHW1-UDS.log` | 3,662 | `36C989D4BDBD79355F63C265059EE4878D61DD160B234844BB7C576FA1027AE5` | 与 HW0-UDS.log 同哈希（同一错误模式） |

- 上述日志中的 `Failed to open database: 6 : ...` 末段乱码为原始日志原样保留，未转码、未修改。
- 四个 P0 `unity.log` 副本（`06_UDS/uds_logs/P0_{EditMode,PlayMode,BuildPc,BuildAndroid}_attempt1.unity.log`）原样复制自 `P0_01_EVIDENCE\jobs\...\unity.log`，SHA-256 见 `07_HASHES/handoff_sha256.txt`。
- 历史背景报告（非本轮实测，仅作参考）副本：`06_UDS/uds_logs/historical_V15B_UDS_ROOT_CAUSE_REPORT.md`，原始路径 `E:\Game_AI_Agent\GreyRidgeGame\Docs\Evidence\VISUAL_15B_CLOSEOUT\UDS_ROOT_CAUSE_REPORT.md`（10,760 B）。

## 3. 稳定性判定与边界

| 问题 | 本轮事实判定 |
|---|---|
| 本轮是否发生任务挂起？ | **否**。EditMode/PlayMode/BuildPc/BuildAndroid/PCPlayer 全部 exit 0，无超时、无重试、无 `taskkill`。 |
| 本轮是否出现 Worker 连接超时警告？ | **是**。BuildAndroid 日志 L1583 出现 1 条 `worker timed out connecting with editor`（Worker 0）；未导致失败。 |
| UDS 根因是否已经修复？ | **否（NOT FIXED）**。本轮 `UDS-Service.log` 仍报 `Failed to open database: 6`，Worker UDS 日志仍报 `udsdb_open error 6`，Editor-UDS 显示 `Service connected: false`；仅表现为本轮没有触发任务挂起。 |
| 当前是否仍存在环境稳定性风险？ | **是**。同类 UDS/Worker 错误继续出现，历史曾导致 PlayMode 失败与 Android 退出挂起；本轮成功不能外推为长期消除。 |
| 后续执行约束 | 继续遵守 `GR_UDS_STABILITY_PLAN.md`：严格串行、单任务最多等待 15 分钟、超时只终止本次进程树并保留完整日志、最多一次有记录重试、再次失败即停止并标 BLOCKED；禁止删除 Library/UDS 数据、禁止切换 Unity 版本、禁止修改系统注册表规避。 |

> 本文件是可复核观察记录，不替代 `06_UDS/uds_logs` 与 `06_UDS/worker_logs` 的原始日志；任何“UDS 已解决”的表述均不符合现有证据。