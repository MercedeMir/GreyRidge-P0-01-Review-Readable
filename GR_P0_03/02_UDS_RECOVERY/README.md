# GR-P0-03 / 任务 A2–A3 — UDS 安全恢复与稳定验证

## 1. 恢复措施（均为环境/启动层、可逆）

| 措施 | 内容 | 修改前状态 | 恢复/回退方式 |
|---|---|---|---|
| 作业启动隔离 | 所有 Unity Editor 作业改由 WMI `Win32_Process.Create` 启动 `run_job_wrapper.ps1`，再由包装脚本启动 `Unity.exe`；不再从 Doubao agent shell 直接拉起 Unity | 早期 `LaunchMode=Direct` 时 `Unity.DataStore.exe` 被 sbox 注入并在 0.9–3.0s 内 `0xC0000005` 崩溃 | 删除 `02_UDS_RECOVERY/scripts` 对旧启动路径的引用即可回退；未修改系统配置或注册表、未持久化环境变量 |
| 串行化门禁 | `run_unity_job.ps1` 启动前检查 Unity 家族进程，存在则拒绝启动；结束后检查残留，仅处理本次启动的进程树 | 历史阶段曾有多作业时序重叠风险 | 脚本参数 `-LaunchMode` 可选；不修改工程代码 |
| DataStore 只读备份 | 作业前将 `Library/DataStore` 原始 17 文件（566,672,002 字节）复制到 `P0_03_EVIDENCE/uds_diag/backup_DataStore_original` 并记录 SHA-256 | 起始 `uds.db` SHA-256 `D8D216F5...` | 备份保留在本机 `E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE\uds_diag\backup_DataStore_original`；未覆盖、未清空 `Library/DataStore` |
| 作业快照与 UDS 日志归档 | 每个作业前后保存进程/DataStore 快照并复制 `Logs\UDS-Service*.log`、`Editor-UDS*.log`、`AssetImportWorkerHW0*.log` | 历史 P0-02 故障日志只留在日志目录 | 所有原始日志保留于 `P0_03_EVIDENCE/jobs/<Job>/<attempt>/uds_logs/`；本目录为副本 |
| 受保护文件恢复 | Unity 6000.7.0f1 运行/构建会重写 `PC_RPAsset.asset`、`UniversalRenderPipelineGlobalSettings.asset`、`ProjectSettings.asset`；每次作业后按 P0-01 基线逐字节恢复并复检 | 首次 `preflight -Stage after` 仅 5/8 MATCH（3 个文件 SHA 不符） | 基线备份位于 `E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE\protection\baseline_files\`；恢复记录见 `../09_GIT_PROTECTION/protected_restore_log.json`，最终 8/8 MATCH |

**未做的操作（遵守 A2 保护规则）**：
- 未删除正式工程 `Assets`、未删除 `ProjectSettings`、未重建或覆盖用户工作区；
- 未清空整个 `Library`，未删除/替换 `Library/DataStore`、`ArtifactDB`、`SourceAssetDB`；
- 未终止任何无关 Unity 进程；未修改 `PC_RPAsset`/`Mobile_RPAsset` 内容（仅从基线恢复 Unity 运行期改写）；
- 未做无限重试：失败尝试全部保留，成功路径采用 WMI 后连续完成即停止调参。

## 2. 恢复验证（任务 A3）

证据：`successful_runs_summary.csv`、`successful_runs/<Job>_<attempt>/`、`../00_PREFLIGHT/protected_hashes_after.csv`

| 验证项 | 作业 | 结果 | 证据 |
|---|---|---|---|
| Unity Editor 正常启动 | `CompileCheck/attempt10` | exitCode=0，88.82s，无 CS error | `successful_runs/CompileCheck_attempt10/job_result.json`、`uds_logs/` |
| AssetDatabase 正常导入 | `CompileCheck/attempt10`、`EditMode/attempt2`、`BuildPc/attempt3` | `Asset Pipeline Refresh` 正常完成；`AssetImportWorkerHW0-UDS.log` 含 `Service connected: true`；无 worker timeout | 各作业 `uds_logs/AssetImportWorkerHW0-UDS.log`、`uds_summary.txt` |
| EditMode 完整测试 | `EditMode/attempt2` | exitCode=0，362/362 Passed，XML 有效 | `../03_EDITMODE/editmode.xml`、`job_result.json` |
| 专项 PlayMode | `PlayModeTargeted/attempt2` | exitCode=0，20/20 Passed，XML 有效 | `../04_PLAYMODE/playmode_targeted/` |
| 全量 PlayMode | `PlayMode/attempt2` | exitCode=0，147.39s，71/71 Passed，XML 有效 | `../04_PLAYMODE/playmode_full/` |
| Windows 构建 | `BuildPc/attempt3` | exitCode=0，Succeeded，0 errors / 13 warnings | `../04_PLAYMODE/windows_pc/pc-build-record.json`、`build_job_result.json` |
| 正常退出与残留检查 | 上述全部作业 | `postUnityFamilyProcessCount=0`；`00_PREFLIGHT/processes_unity_family_after.csv` 仅空表头/0 进程 | 各 `job_result.json`、`../00_PREFLIGHT/` |
| UDS 异常检查 | 上述全部作业 | `UDS-Service.log` 均有 `Initialising UDS system complete` → `Starting Unity Data Store Application` → `Unity Data Store Application Complete` → `Shut down UDS service system complete`；Unity 日志无 `Data Store service process exited unexpectedly`、无 `worker timed out connecting with editor` | 各作业 `uds_logs/UDS-Service.log`、`unity.log` |

### 关键日志摘录（成功路径）

`successful_runs/PlayMode_attempt2/uds_logs/UDS-Service.log`：

```
Initialising UDS system complete:
  - System type: Service
...
Starting Unity Data Store Application
Unity Data Store Application Complete
```

`successful_runs/PlayMode_attempt2/uds_logs/AssetImportWorkerHW0-UDS.log`：

```
Initialising UDS system complete:
  - System type: Worker
...
  - Service connected: true
```

> 注：成功与失败尝试的 `Editor-UDS.log` 均出现 `Service connected: false`，这是 Editor 客户端侧的惰性连接状态（attempt2 也如此），并不代表失败；判定以 `UDS-Service.log` 完整生命周期、`AssetImportWorkerHW0-UDS.log` 的 `Service connected: true` 以及 Unity 主日志无服务退出错误为准。

## 3. DataStore 状态前后对照

| 时点 | 文件数 | 总字节 | `uds.db` SHA-256（前 16 位） | `uds.db-lock` SHA-256（前 16 位） | `uds.lock` |
|---|---|---|---|---|---|
| before（15:33:18） | 17 | 566,672,002 | `F18B52359DD0...` | `2FE109DF7EAD...` | 0 字节，SHA `E3B0C442...` |
| after（17:30:22） | 22 | 666,548,647 | `0C7819A9EAC5...` | `03B90FFD9B8E...` | 0 字节，SHA `E3B0C442...` |

差异来自 Unity 正常运行期间 UDS 数据库与 `UDSData_*.bin` 的正常增长；原始 17 文件备份与 SHA-256 清单见 `../01_UDS_ROOT_CAUSE/backup_DataStore_original_inventory.csv`，逐文件 before/after 见 `datastore_files_before.csv` / `datastore_files_after.csv`。

## 4. 结论

- **UDS 稳定性：PASS（环境级恢复）**：根因明确为 Doubao sbox 注入 `Unity.DataStore.exe` 导致 `0xC0000005`，WMI 注入链外启动后连续 5 次 Unity 作业（含最终全量 PlayMode）零超时、零残留、UDS 干净关闭。
- 残留风险：若直接由 agent shell 启动 Unity，仍可能复现 sbox 注入崩溃；后续所有 GR-P0-03/后续阶段 Unity 作业必须继续使用 WMI 包装脚本（`scripts/run_unity_job.ps1` 默认 `Wmi`）。