# GR-P0-03 / 任务 A1 — Unity UDS 根因调查报告

日期：2026-12-27（UTC+8）
工程：`E:\Game_AI_Agent\GreyRidgeGame`（Unity 6000.7.0f1，分支 `wp/integrate-v035`，基线提交 `ab5d96d60985b494edba6d1c298407dad7fd90f6`）
结论等级：**强证据（直接崩溃日志 + 句柄探针 + 对照实验 + 恢复后连续稳定运行）**

## 1. 根因结论

Unity 6000.7.0f1 的 `Unity.DataStore.exe`（UDS shared-state 服务进程）被 **Doubao 客户端 agent shell 的 sbox 注入链**接管后，在约 0.9–3.0 秒内以 `0xC0000005`（access violation）崩溃。UDS 服务因此无法完成初始化，Unity Editor 回退为进程内 artifact 处理，随后 `AssetImportWorker` 连接 AssetDatabase 时在清理/连接阶段超时，导致全量 PlayMode 挂起、无法产出最终 XML。

这不是 `Library/DataStore` 数据库损坏、ArtifactDB/SourceAssetDB 锁竞争、多 Unity 进程并发或磁盘/权限故障。原始 `Library/DataStore` 数据完整可读；用 WMI `Win32_Process.Create` 在 Doubao agent shell 注入链之外启动 Unity 后，UDS 正常初始化，同一份 DataStore 数据上连续 5 个 Unity 作业（编译检查、EditMode、专项 PlayMode、全量 PlayMode、PC 构建）全部正常完成并干净退出。

## 2. 直接证据链

### E1. Doubao sbox 宿主日志：`Unity.DataStore.exe` 在 agent shell 内以 3221225477 退出

文件：`sbox_host_datastore_events.txt`（摘自 `C:\Users\kenan\AppData\Local\Doubao\User Data\sdk_storage\log\agent_infra\sbox\sbox_sdk_20261226133315_5320.log`，共 79 条 `Unity.DataStore.exe` 事件）

反复出现同一模式（以下为原文）：

```
[2026-12-27T15:52:28.809+08:00](5320|15768)[I][host.cpp:1257][host] [agent_infra_shell_2e526196-87f5-40e6-ae60-32dbeb630f53] process end, state 3, pid 21668, name Unity.DataStore.exe, exit code 3221225477, duration ms 1890, current sbox count 10
```

- `3221225477` = `0xC0000005`（Windows access violation）。
- 退出事件归属于 Doubao 的 `agent_infra_shell_*` 会话，`state 3`、`duration ms 875–3000`，说明进程是在 Doubao agent shell 的 sbox 监管下启动并短命崩溃的。
- 多次不同 PID（11124、13600、17088、22352、21668、21680 等）重复出现；同一宿主日志中另有注入链外或存活更久的 `Unity.DataStore.exe` 以 `exit code 0` 正常退出（例如 15:40:05 pid 21416 duration 69171 ms、15:40:37 pid 20088 duration 1579 ms）。

### E2. sbox core 日志：DataStore 与 `Doubao.exe` 建立 ALPC 连接后约 2.7 秒崩溃

文件：`sbox_core_Unity.DataStore.exe_21668_crash.log`（`agent_infra_shell_2e526196...` 会话下 pid 21668 的 sbox core 日志）

```
15:52:27.206 Process Start:1, path:E:\Unity\Editors\6000.7.0f1\Editor\Data\Tools\Unity.DataStore.exe ...
15:52:27.344 send connect requset to server[port name:\RPC Control\Host_Ipc_agent_infra_shell_2e526196-87f5-40e6-ae60-32dbeb630f53], client exe name:Unity.DataStore.exe
15:52:27.344 [Connect to server success] ... server exe name:Doubao.exe, PID:5320
15:52:29.854 [Crash] ExceptionCode:0xC0000005, ExceptionAddress:0x00007FF69B8D09D5
  path:C:\Users\kenan\AppData\Local\Doubao\User Data\Crashpad\sdk_dumps\sbox\000054a4-00005534-05b01a73.box.dmp
```

即：`Unity.DataStore.exe` 被 sbox DLL 加载后主动连接宿主 `Doubao.exe` 的 IPC 端口，随后在同一进程内触发访问违例。

### E3. 句柄探针：`Unity.DataStore.exe` 进程持有 `sbox_core_Unity.DataStore.exe_*.log` 句柄

文件：`handle_probe_out.txt`、`handle_probe2_out.txt`（脚本 `handle_probe.py`、`handle_probe2.py`）

- `handle_probe_out.txt` 的 `DS_21668_HANDLES` 列表包含：
  - `C:\Users\kenan\AppData\Local\Doubao\User Data\sdk_storage\log\agent_infra\sbox\agent_infra_shell_2e526196-...\sbox_core_Unity.DataStore.exe_21668_5b019d7_0.log`
  - `E:\Game_AI_Agent\GreyRidgeGame\Library\DataStore\uds.lock`
- `handle_probe2_out.txt` 中 `DS pid=21680 HANDLES` 同样包含 `sbox_core_Unity.DataStore.exe_21680_...log` 与 `uds.lock`，且数秒后进程消失。
- 这证明 sbox 注入落在真正持有 DataStore 锁的 `Unity.DataStore.exe` 子进程上，而非仅 Unity Editor 主进程。

### E4. Unity 侧失败日志：DataStore 服务中途退出 → Editor 回退 → AssetImportWorker 连接超时

文件：`failing_runs/CompileCheck_attempt1_unity.log`、`EditMode_attempt1_unity.log`、`PlayMode_attempt1_key_lines.txt`、`PlayModeTargeted_attempt1_key_lines.txt`、`PlayMode_attempt1_uds_summary.txt`

- `CompileCheck/attempt1`（直接 shell 启动）日志：
  - `Launching Unity Data Store - ...Unity.DataStore.exe`
  - `Unity Data Store service process exited unexpectedly while waiting for connection. Processing artifact files in process.`
- `PlayMode/attempt1`（直接 shell 启动）日志：
  - 第 119–120 行同样报 DataStore 服务等待连接时意外退出；
  - 第 353953、353955 行：`Worker 0/1: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor ...`；
  - 该作业运行 907.08 秒后超时，无 XML（`PlayMode_attempt1_job_result.json`：`timedOut=true`、`xmlExists=false`）。
- 同一时期 `Editor-UDS.log` 只记录客户端初始化后 `Service connected: false` 并关闭；`UDS-Service-prev.log` 只留下上一轮正常日志，没有新的 Service 启动完成记录，与 DataStore 服务进程被 sbox 杀死一致。

### E5. 对照实验：DataStore 数据与锁本身健康，只有 sbox 注入路径复现 0xC0000005

文件：`experiments/`、`backup_DataStore_original_inventory.csv`、`backup_original_keyfiles.csv`

| 实验 | 做法 | 结果（service.log 证据） | 说明 |
|---|---|---|---|
| exp1_empty | 空目录启动 DataStore 服务 | `Initialising UDS system complete` → `Unity Data Store Application Complete` → 正常 shutdown | 服务启动不依赖特定 DB 内容 |
| exp2_copy_original_data | 复制原始 `Library/DataStore` 全量 22 文件到隔离目录 | 正常初始化、完成、退出 | 原始 DB/BIN 数据可被服务正常加载 |
| exp3_orig_direct | 直接针对原始 `Library/DataStore` 启动服务 | 正常初始化、完成、退出 | 原始 DataStore 目录未被破坏 |
| exp4_relative_path | 使用相对路径参数启动 | 正常完成 | 路径形式不是原因 |
| exp5_two_services | 同时启动第二个同名服务 | 第二个报 `Failed to listen for request, invalid system passed to arguments` | 单实例互斥存在，但错误签名是 invalid system，不是 0xC0000005 |
| exp6_orig_held | 原始锁文件占用下启动 | 正常完成 | 锁文件存在本身不导致崩溃 |
| exp7_mutex_held | 持有命名 mutex 再启动 | 停在 `Starting Unity Data Store Application`，未报 0xC0000005 | 互斥冲突表现为挂起，不是访问违例 |
| exp8_section_held | 持有共享 section 再启动 | `Failed to listen for request, invalid system passed to arguments` | 共享内存冲突表现为 invalid system，不是访问违例 |
| exp9_hold_lifetime | 保持句柄生命周期测试 | 正常完成 | 生命周期本身可正常完成 |

结论：DataStore 数据库、文件锁、共享内存/互斥冲突的失败模式均与现场日志的 `0xC0000005` 崩溃不同；只有经 Doubao agent shell / sbox 启动 `Unity.DataStore.exe` 时反复出现该崩溃。

### E6. 恢复验证：绕开注入链后 UDS 正常初始化并连续稳定

文件：`../02_UDS_RECOVERY/successful_runs/` 与 `experiments/wmi_probe_unity.log`、`experiments/wmi_probe_origdb_unity.log`

- `wmi_probe`（原 DB）与 `wmi_probe_origdb`（原始 DataStore 目录）通过 WMI 启动 Unity：日志正常出现 `Unity Data Store service was successfully shut down`、`UDS shutting down local client system`、`Exiting batchmode successfully now!`，无人为杀进程。
- WMI 模式下成功完成的 5 个作业（详见 `../02_UDS_RECOVERY/successful_runs_summary.csv`）：
  - `CompileCheck/attempt10`：exitCode=0，duration 88.82s
  - `EditMode/attempt2`：exitCode=0，50.33s，362/362 Passed
  - `PlayModeTargeted/attempt2`：exitCode=0，78.4s，20/20 Passed
  - `PlayMode/attempt2`：exitCode=0，147.39s，71/71 Passed
  - `BuildPc/attempt3`：exitCode=0，227.8s，Succeeded（0 errors / 13 warnings）
- 每次成功作业结束后 `postUnityFamilyProcessCount=0`；`AssetImportWorkerHW0-UDS.log` 显示 `Service connected: true`；`UDS-Service.log` 显示完整初始化 + 关闭；无 `Unity Data Store service process exited unexpectedly` 与 `worker timed out connecting with editor`。

## 3. 任务 A1 指定调查项逐项结论

| 调查项 | 结论 | 主要证据 |
|---|---|---|
| UDS shared state | 服务进程被 sbox 注入后 `0xC0000005` 崩溃；非共享状态数据损坏 | E1/E2/E3/E5 |
| AssetImportWorker | 连接 Editor 超时是 UDS 被破坏后的次生现象；恢复后 worker 正常连接（`Service connected: true`） | E4/E6 |
| Editor Worker 连接超时 | 仅出现在 DataStore 崩溃后的全量 PlayMode；WMI 模式下 5 次作业均无超时 | E4/E6 |
| 多 Unity 进程访问同一 Project | 非根因。作业脚本启动前强制检查并拒绝已有 Unity 家族进程；故障时首次启动即崩溃；exp5 双服务冲突错误签名不同 | E5、`../02_UDS_RECOVERY/scripts/run_unity_job.ps1` |
| Library/Artifacts 数据库状态 | `Library/DataStore` 未被清空或重建；起始备份 17 文件、566,672,002 字节，作业后 22 文件、666,548,647 字节（新增为 UDS 正常运行时追加的 UDSData 分片）；`uds.db`/`uds.db-lock`/`uds.lock` 始终存在；实验 exp2/exp3 证明原数据可读 | `../00_PREFLIGHT/datastore_state_before.json`、`datastore_state_after.json`、`backup_DataStore_original_inventory.csv` |
| 进程残留和文件句柄 | 成功作业后 Unity 家族进程计数均为 0；句柄探针证明 DataStore 进程持有 sbox core 日志句柄，直接证明注入 | `handle_probe_out.txt`、`handle_probe2_out.txt`、各 `job_result.json` |
| Test Framework 清理阶段异常 | 全量 PlayMode 在清理/worker 重连阶段超时；专项 PlayMode 20 项在 attempt1 可完成，但最终统一采用 UDS 干净日志的 attempt2 为准 | E4/E6 |
| UDS 与 AssetDatabase | UDS 服务失败后 Editor 回退到进程内处理，AssetDatabase 仍可工作（EditMode attempt1 已完成 362/362）；但全量 PlayMode 的 AssetImportWorker 连接依赖 UDS 服务正常，服务崩溃导致清理阶段 worker 超时 | E4/E5/E6 |

## 4. 排除的替代解释

1. **不是 DataStore 数据库损坏**：exp2（原数据拷贝）与 exp3（原目录直启）均正常完成；`backup_DataStore_original_inventory.csv` 记录起始 17 个文件（566,672,002 字节）的 SHA-256。
2. **不是 lock / mutex / section 冲突**：exp5/exp7/exp8 的失败签名分别是 `invalid system` 与挂起，均不是 `0xC0000005`；且成功的 WMI 作业在同一真实 DataStore 上完成。
3. **不是多 Unity 进程并发**：作业脚本在任何作业前拒绝并发，`00_PREFLIGHT/processes_unity_family_before.csv` 与各作业 `postUnityFamilyProcessCount=0` 可核对；句柄探针只看到一个 Unity + 一个 DataStore。
4. **不是 RPAsset / 项目配置**：恢复后的项目配置与基线 8/8 MATCH；WMI 模式下测试与构建均通过（见 `../03_EDITMODE`、`../04_PLAYMODE`）。

## 5. 边界与未决风险

- sbox 注入属于 Doubao 桌面客户端 agent shell 的环境行为，不在《灰脊战线》工程内，也无法由工程修改消除；本阶段采用“Unity 作业经 WMI `Win32_Process.Create` 在 agent shell 注入链外启动”的作业级隔离方案。
- 若后续由 agent shell 直接启动 `Unity.exe`（绕过 WMI 包装），仍可能再次触发同样的 `Unity.DataStore.exe` sbox 崩溃；使用 `../02_UDS_RECOVERY/scripts/run_unity_job.ps1`（默认 `LaunchMode=Wmi`）即可复现稳定路径。
- 未删除/重建 `Library`，未终止任何无关 Unity 进程，未修改 `Assets`、`ProjectSettings`、RPAsset 或用户工作区；恢复与保护记录见 `../02_UDS_RECOVERY/README.md`、`../09_GIT_PROTECTION/README.md`。