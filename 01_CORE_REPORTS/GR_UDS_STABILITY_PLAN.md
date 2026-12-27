# GR-P0-01 环境稳定性方案（UDS）

- 任务编号：`GR-P0-01 / GR-P0-01F`
- 日期：2026-12-27（UTC+8）
- 结论等级：**PARTIAL（根因已定位；授权范围内不修复）**
- 适用环境：`E:\Game_AI_Agent\GreyRidgeGame`，Unity `6000.7.0f1 (ea2b73bb28cf)`，Windows 10 19045，24 GB RAM

## 1. 已有事实与证据

| 项目 | 内容 | 证据位置 |
|---|---|---|
| 故障现象 | `udsdb_open error 6`（Win32 error 6 = `ERROR_INVALID_HANDLE`，无效句柄）；随后 `Failed to open database`、`Failed to initialise database`、`Shared system data exists but is unusable` | `Docs\Evidence\VISUAL_15B_CLOSEOUT\UDS_ROOT_CAUSE_REPORT.md` §1–§2 |
| 次级症状 | `AssetImportWorker worker timed out connecting with editor`（约 300 s 握手超时）→ Unity 自动改起 worker 1，但可能继续卡死；无 XML，只能人工终止 | 同上 §2.2、§2.5；`Docs\Evidence\VISUAL_15B\logs\tests\playmode_full_attempt1_failure\`、`...attempt2_failure\` |
| 触发范围 | 全量 PlayMode 结束清理阶段可能卡死；Android 构建在 `Build Finished, Result: Success` 之后退出清理阶段也可能无限等待 worker 握手 | 同上 §2.5；`logs\build_android\android_build_unity.log` |
| 非项目/资产独有 | 新建空白项目复现；重命名 `Library/DataStore` 重建 Library 无效；单进程 `Unity.DataStore.exe` 可初始化，第二个进程连接失败 | `UDS_ROOT_CAUSE_REPORT.md` §2、§4 |
| 无效恢复机制 | Unity 自动 worker 重试、`-refreshImportMode InProcess`、调整 standby worker 数均不能根治 | 同上 §4 |
| 可工作的路径 | V15B 第 3 次 PlayMode 在 worker 0/1 仍记录 UDS fatal 的情况下，清理刷新由 Editor 进程内 0.268 s 完成，51/51 PASS（exit 0）；这是概率性通过，不代表已修复 | `PLAYMODE_FULL_REPORT.md` §1、§3、§5 |
| 当前授权边界 | 不更换/升级/重装 Unity；不删除或重建 `Library`、`Library/DataStore`；不修改系统级共享内存/安全策略；不跳过或删改测试 | 用户总令第 5 节、`GR-P0-01` 禁止事项、`UDS_ROOT_CAUSE_REPORT.md` §5 |

## 2. 根因判断（按证据强弱）

1. **强证据：Unity 6000.7.0f1 在本机 Windows 环境的 UDS 跨进程共享状态初始化缺陷。**
   - Editor 与 AssetImportWorker 同时连接同一项目的共享数据库时，第二个连接者 `udsdb_open` 返回 `ERROR_INVALID_HANDLE`；UDS Service 自身也报 `Failed to open database: 6`。
   - 单进程 DataStore 可初始化、空白工程可复现，说明问题不在 GreyRidge 玩法代码或单一资产损坏。
2. **强证据：worker 超时是结果不是测试断言失败。**
   - 两次失败日志均在测试主体结束后、清理刷新阶段出现 worker 0 连接超时；无失败断言、无 XML；同一代码的第三次运行 51/51。
3. **中证据：重试/通过依赖时序，非确定性修复。**
   - 通过运行仍有 UDS fatal，只是结束清理没有进入阻塞的 worker 握手；因此环境稳定性判定为 PARTIAL。
4. **未证实项**：Windows 句柄/共享内存策略或安全软件是否直接触发 `ERROR_INVALID_HANDLE`，现有证据不足以定责；不做猜测，也不在未授权范围内实验。

## 3. GR-P0-01 及后续执行规则

### 3.1 运行前（Preflight）

1. 确认没有残留 Unity 家族进程（`Unity.exe`、`AssetImportWorker*`、`UnityShaderCompiler`、`Unity.DataStore`）；如有残留，先报告，不盲目结束用户未确认的其他工程进程。
2. 读取 `ProjectVersion.txt`，确认仍为 `6000.7.0f1 (ea2b73bb28cf)`；确认 `git branch --show-current` 为 `wp/integrate-v035`，`HEAD` 为 `c5ff493b99dd882b4b13234d3d3be43db062576b`（或后续经批准的新基线）。
3. 记录 `git status --short`（普通模式，不使用 `--untracked-files=all`）并与 `Docs\Evidence\VISUAL_15B_CLOSEOUT\logs\git\status_before.txt` 比对；记录 PC/Mobile RPAsset 哈希。
4. **所有 Unity 任务严格串行**：EditMode → PlayMode → PC 构建 → PC 播放器运行 → Android 构建。任何时刻只允许一个 Unity 批处理任务；上一步确认退出并清理其子进程后才启动下一步。
5. 大型任务运行前先确认可用内存与磁盘空间；不并发运行 Blender、模拟器、第二个 Unity 或构建。

### 3.2 超时、终止与重试

| 项目 | 规则 |
|---|---|
| 单个 Unity 任务的等待上限 | **15 分钟**（命令级超时/后台监控截止 900 s；不把 15 分钟当测试期望值） |
| 超时后的处理 | 仅终止本次由 Agent/包装脚本启动并确认属于本次任务的进程树（记录 PID、启动时间、命令行）；不杀其他进程；保留已写入的日志/XML 片段 |
| 受控重试次数 | **最多 1 次**（即最多 2 次尝试）；仅当第一次失败是环境症状（无 XML、worker 超时/挂起、退出阶段无日志推进），而不是测试断言失败/编译错误 |
| 不允许重试的情况 | 有明确编译错误、有测试断言失败、超时由测试无限等待挂起且日志显示逻辑死循环、或已有确定性产品错误 → 直接如实报告失败，不重试掩盖 |
| 第二次仍失败 | 停止该项并标记 `BLOCKED`（环境卡死）或 `FAIL`（真实逻辑失败）；保留两次日志与退出码；不得再无限重试或自行扩大范围 |
| 每次尝试独立保存 | `P0_01_EVIDENCE\<task>\attempt1\`、`attempt2\`：主日志、退出码、XML（若有）、worker/UDS 日志（可取得的副本）、命令行、开始/结束时间、终止原因 |
| 构建成功但退出挂起 | 若日志中已出现 `Build Finished, Result: Success` 且构建产物完整（manifest/ABI/包结构/哈希可验证），记录“构建成功，wrapper 退出阶段 UDS 挂起/被终止，退出码非 0”，并独立对产物做完整性/签名/对齐核验；不把 wrapper 退出码 0 当作必要条件，也不把挂起伪装成正常退出 |
| 重试间隔 | 第一次失败清理后至少等待 20 秒并再次确认无 Unity 残留进程，再启动第 2 次 |

### 3.3 运行中与运行后保护

1. 不修改 `Library` 根或 `Library/DataStore`，不删 `Temp` 以外的未知目录，不运行任何“修复 UDS”的底层实验（重命名 Library、改注册表/系统配置、替换 Unity 安装均禁止）。
2. 不向 Unity 传递会改变正式工程/资产的命令行选项（例如修改渲染管线、关闭导入、修改测试过滤）；不修改任何 `Assets/Tests` 用例或断言；不删除/改写历史日志。
3. 每次任务结束后：确认无本任务残留进程；重新检查 branch、HEAD、status、RPAsset 哈希；若 Unity 自动重写了受保护配置（如 `ProjectSettings.asset`、`UniversalRenderPipelineGlobalSettings.asset`），记录并**仅用本轮开始时保存的逐字节备份恢复到原基线**，不触碰原有 25 条工作区内容。
4. 测试结果判定以 XML 的 `result/total/passed/failed/skipped` 与日志 `Test run completed` 为准；构建结果以产物和独立核验为准；退出码单独记录。
5. 本文件不构成修复方案，不改变“环境稳定性 = PARTIAL”的判定。若后续要根治，需要用户另行授权调整 Unity 安装版本、重装 Unity 或排查 Windows 共享内存/句柄安全策略；本轮不开展。

## 4. 本轮（GR-P0-01）执行时的落地

- 实际运行脚本：`P0_01_EVIDENCE\scripts\run_p0_validation.ps1`（或分步脚本）。
- 所有测试 XML、构建日志、退出码、产物哈希、worker 日志副本保存在 `P0_01_EVIDENCE\` 各子目录；新结果（是否再次发生 UDS 挂起、尝试次数、最终 PASS/PARTIAL/BLOCKED）见 `GR_P0_01_VALIDATION_EVIDENCE_MANIFEST.md` 与 `GR_AUTONOMOUS_CYCLE_REPORT.md`。
- 历史 UDS 证据（两次失败日志与第三次通过日志）保持原位，不删除、不改写。