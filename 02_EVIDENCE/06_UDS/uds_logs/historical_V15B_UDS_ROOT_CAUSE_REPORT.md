# UDS_ROOT_CAUSE_REPORT — Unity 6000.7.0f1 UDS `udsdb_open error 6` 与 AssetImportWorker 超时调查

日期：2026-12-27（Asia/Shanghai）
适用工程：`E:\Game_AI_Agent\GreyRidgeGame`（Unity `6000.7.0f1`，Windows 10 19045，24 GB RAM）
结论等级：**PARTIAL（根因已定位到编辑器/环境层 UDS 跨进程共享状态缺陷；授权边界内未彻底修复）**

## 1. 结论摘要

| 问题 | 结论 |
|---|---|
| `udsdb_open error 6` | 已定位：`udsdb_open → initialise_database → connect_shared_system_data → uds_internal_system_init_as_client → UDSInterface → InitializeAssetDatabaseV2` 失败，Win32 error 6 = `ERROR_INVALID_HANDLE`（无效句柄）；UDS Service 自身也报 `Failed to open database: 6` / `Failed to initialise database`，Editor/Worker 作为客户端再报 `Shared system data exists but is unusable, refusing to rebuild it while others may be mapped to it` |
| `AssetImportWorker worker timed out connecting with editor` | 次级症状：worker 进程因 UDS 客户端初始化失败无法连接 Editor，连接等待约 300 s（5 分钟）后超时；Editor 自动改起 worker 1，但仍卡住（PlayMode attempt 1/2 均卡死在 worker 1，无 XML） |
| 是否项目/资产损坏 | 否：V15A-CLOSEOUT 已用新建空白项目复现同样故障；重命名 `Library/DataStore` 后重建 Library 仍失败；单进程 `Unity.DataStore.exe` 初始化成功，但第二个进程连接失败 |
| UDS 重试/恢复机制 | Unity 的自动重试（worker 0 超时→启动 worker 1）**不能恢复**；`-refreshImportMode InProcess` 也不能消除 standby worker（desired/standby worker 数被强制下限为 1，V15A run4 仍失败）。V15B 第 3 次运行通过并非修复：该次 worker 0/1 的 UDS fatal 仍记录，但测试结束清理阶段的 `Asset Pipeline Refresh` 在 Editor 进程内 0.268 s 完成、未走阻塞的 worker 握手，故 51/51 完成 |
| 环境稳定性判定 | **存在环境稳定性问题，判定 PARTIAL**：全量 PlayMode 可能需要重试才能通过，UDS error 6 每次运行仍出现。未删除/跳过/篡改任何测试；未改 Unity 版本/系统配置；未越权修复 |

## 2. 直接证据

### 2.1 V15B 第三次通过运行的 worker UDS 日志（仍然报错）

`Docs/Evidence/VISUAL_15B/logs/tests/playmode_full_pass_worker_logs/AssetImportWorkerHW0-UDS.log`（SHA-256/大小已在 `evidence_manifest.csv` 索引）：
- `[Error] Failed to open database: 6 : 无效的句柄`
- 栈：`udsdb_open → initialise_database → connect_shared_system_data → initialise → uds_internal_system_init_as_client → UDSInterface::UDSInterface → InitializeAssetDatabaseV2 → AssetDatabase::InitializeAssetDatabase → Application::InitializeProject`
- 随后：`[Error] Failed to open database`、`[Error] Failed to initialise database`、`[Error] Shared system data exists but is unusable, refusing to rebuild it while others may be mapped to it`
- `AssetImportWorkerHW0.log` 中：`Failed to initialise UDS client in the Editor: the data store's shared state, created by another Unity process for this project, is unusable. Close all Unity processes for this project and try again.` / `Fatal Error! ...`
- `UDS-Service.log`：`Server arguments: --memory-size 1073741824 --shared-postfix 192b080433e74f66465a285e1d303c79 --working-directory Library/DataStore ...`；`[Error] Failed to open database: 6`、`[Error] Failed to initialise database`。
- `Editor-UDS.log`：`Initialising UDS system complete: System type: Client ... Service connected: false`（Editor 退回本地/客户端路径）。

### 2.2 V15B 前两次失败（worker 0 超时 → worker 1 卡死）

| 项目 | attempt 1 | attempt 2 |
|---|---|---|
| 主日志 | `Docs/Evidence/VISUAL_15B/logs/tests/playmode_full_attempt1_failure/playmode_full_attempt1_unity.log`（31,193,771 B） | `.../playmode_full_attempt2_failure/playmode_full_attempt2_unity.log`（34,704,604 B） |
| worker 0 启动 | L322 `Starting new worker id: 0 ...` | L319 `Starting new worker id: 0 ...` |
| 超时行 | L276071 `[OnDemand] Worker 0: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,...) - path ...` | L305952 同行文本 |
| Unity 自动重试 | L276072 `Starting new worker id: 1 ...` 后无后续进度，卡死 | L305953 `Starting new worker id: 1 ...` 后无后续进度，卡死 |
| 结果 | 人工终止；无 XML | 人工终止；无 XML |
| 触发阶段 | 测试主体日志末尾（P1BattleManager 战斗日志之后、测试运行结束清理刷新阶段） | 同左 |

### 2.3 V15B 第三次通过（对照）

- `playmode_full_unity.log`（39,319,406 B）：L322 `Starting new worker id: 0`（全日志仅一次，0 次 timeout）；L344821 `Test run completed. Exiting with code 0 (Ok). Run completed.`。
- L344820 附近：`Asset Pipeline Refresh (id=cd293d879eaf441408e372bbd212f030): Total: 0.268 seconds - Initiated by StopAssetImportingV2(NoUpdateAssetOptions)`、`DisplayProgressbar: Undo`，随后完成退出。
- `playmode_full.xml`：51/51 PASS，107.9896 s；`playmode_full_exit.txt`：`exit=0`。
- 说明：attempt 1/2 在第 344,8xx 行对应清理刷新阶段等不到 worker 0 完成握手 → 5 分钟超时；attempt 3 的 worker 0 虽仍有 UDS fatal，但该刷新路径没有阻塞（Editor 进程内完成），所以通过。**该通过可复现但不是稳定保证**。

### 2.4 今日（2026-12-27）新增现场证据

- 本轮近景取证渲染 `Docs/Evidence/VISUAL_15B_CLOSEOUT/logs/render_closeups/closeup_blue_dome.log` 首启出现：`Unity Data Store initialise timeout, continuing as client processing.`；渲染仍正常完成（exit 0，PNG `imageCheckPassed=true`）。说明 UDS 初始化超时/失败在非测试的批处理渲染中也出现，但渲染主流程可回退完成。
- 渲染前后 `PC_RPAsset.asset` / `Mobile_RPAsset.asset` 哈希不变（`4C1324BE…58BFA` / `78C6EE31…CFDF6`）。

### 2.5 Android Release 构建同轮新增现场证据（2026-12-27 07:11–07:27）

- `logs/build_android/android_build_unity.log` L5749：构建阶段出现 `[OnDemand] Worker 0: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor ...`（worker 0 同样 5 分钟握手超时）；本次 Unity 未阻塞于该超时，继续在 Editor 进程内完成构建，L7663 `Build Finished, Result: Success.`、L7699 `[P1] BUILD_OK n=40 ...`。
- L7711 `Batchmode quit successfully invoked - shutting down!` 后，L7717 再次出现 `Starting new worker id: 1 ...`；`logs/build_android/worker_logs/AssetImportWorkerHW1-UDS.log` 记录 `[Error] Failed to open database: 6 : 无效的句柄`，`AssetImportWorkerHW1.log` 停在 `Library Redirect Path: Library/`，主进程 6 分 40 秒无日志推进，最终于 07:27:54 人工终止（`android_build_exit.txt exitCode=-1`）。产物、签名、对齐与包信息校验均已独立完成，见 `ANDROID_RELEASE_REPORT.md`。
- 该新增案例进一步证明：UDS 跨进程初始化缺陷不仅会让 PlayMode 全量运行卡死，也会在成功构建后的退出清理阶段让 Unity 主进程无限等待 worker 握手。**UDS 稳定性判定维持 PARTIAL**；本轮未修改 Unity 版本、系统配置或 Library 根，仅记录证据。

## 3. 根因分析（证据强弱排序）

1. **【强证据】Unity 6000.7.0f1 在本机 Windows 环境下的 UDS 跨进程共享状态初始化缺陷**：  
   单进程 `Unity.DataStore.exe` 可初始化；Editor 与 AssetImportWorker 同时连接同一项目共享内存/数据库时第二个连接者 `udsdb_open` 返回 Win32 error 6（无效句柄）；服务端自身也无法打开数据库；`Shared system data exists but is unusable, refusing to rebuild while others may be mapped to it`。
2. **【强证据】非本项目/资产独有**：V15A-CLOSEOUT 记录新建空白项目同样复现；重命名 `Library/DataStore` 重建 Library 后 worker 仍 UDS fatal；本工程 V15B 三次运行同样出现（通过运行也有）。
3. **【强证据】超时是结果不是测试失败**：失败日志的 worker timeout 发生在 OnDemand 空导入地址握手，等待 300 s 后由 Unity 自动换 worker 1 且不再推进；无失败断言/无 XML。全量测试逻辑本身无失败；attempt 3 在未改测试的情况下 51/51 通过。
4. **【中证据】重试与恢复机制不可靠**：Unity 仅自动重试新 worker，不修复 UDS 共享状态；`-refreshImportMode InProcess` 不能消除 standby worker（V15A run4 验证）；只有“运行到结束清理时未阻塞于 worker 握手”的尝试能通过。因此呈现概率性稳定问题，需保留 PARTIAL 而不是宣称环境已修复。

## 4. 已尝试/已确认无效或未授权的处理

| 处理 | 结果 | 是否在本轮执行 |
|---|---|---|
| 归档失败日志、确认无残留 Unity 进程后重跑 | 第 3 次 PlayMode 51/51 通过（前两次失败日志原样保留） | V15B 上一轮已执行；本轮核对 |
| 重命名损坏 `Library/DataStore` 并重建 Library | **无效**：worker 0/1 UDS fatal 仍出现（V15A 记录） | 否（历史证据复核） |
| 新建空白项目复现 | **复现**：同样 UDS fatal（V15A 记录） | 否（历史证据复核） |
| `-refreshImportMode InProcess` / 调整 standby worker 数 | **无效**：worker 数被强制下限为 1，run4 仍 worker timeout（V15A 记录） | 否（历史证据复核） |
| 换 Unity 版本 / 重装编辑器 / 修改系统配置 | **未授权，未执行**（用户要求保留 6000.7.0f1 正式版本与既有环境） | 否 |
| 删除/跳过测试或改写预期 | **禁止，未执行** | 否 |

## 5. 稳定性判定与建议

- **判定：PARTIAL**。UDS `udsdb_open error 6` 根因已定位到 Unity 6000.7.0f1 与该 Windows 环境的 UDS 跨进程共享状态初始化问题，但在本轮授权边界内无法彻底修复；全量 PlayMode 有效结果来自第 3 次完整运行（51/51，exit 0），前两次失败日志原样保留作为环境风险证据。
- 风险：后续任何触发 OnDemand 导入握手的批处理/测试运行仍可能卡死 5 分钟并需要人工终止重试；不能将“第三次通过”当作 UDS 已修复。
- 保守建议（未执行，待授权）：后续重任务串行执行、运行前确认无残留 Unity 进程；对关键全量测试保留重试与失败日志归档；若需根治，需在获得授权后由用户安排修复/替换 Unity 6000.7.0f1 安装或排查系统级共享内存/安全策略，而非继续清理工程 `Library`。本轮不修改 Unity 版本、不删改 Library 根目录、不再开展底层实验。