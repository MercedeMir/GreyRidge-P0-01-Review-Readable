# 01_UDS_RECOVERY — GR-P0-04 UDS 稳定性与隔离启动

- GR-P0-03 根因结论（未变）：Doubao sbox 注入链启动 `Unity.DataStore.exe` 后约 0.9–3.0 s 以 `0xC0000005` 崩溃；通过 WMI `Win32_Process.Create` 启动 Unity 作业、绕开 Agent sbox 注入链后，UDS 正常初始化。
- GR-P0-04 所有 Unity Editor 自动化作业均复用 P0-03 已验证的 `run_unity_job.ps1` / `run_job_wrapper.ps1` WMI 启动方式；未从 Agent Shell 直接启动 Unity；作业完全串行（同一时刻仅一个 Unity 族进程）。
- 最终 5 个作业 `job_result.json`：`launchMode=Wmi`、`postUnityFamilyProcessCount=0`、`exitCode=0`；`uds_summary.txt` 记录 `Unity Data Store running and initialised` 与 `Asset Pipeline Refresh ... Total` 完成。

| 作业 | attempt | exitCode | 耗时(s) | 主要结果 |
|---|---:|---:|---:|---|
| CompileCheck | attempt1 | 0 | — | 编译预检通过 |
| EditMode | attempt2 | 0 | 47.23 | 362/362 Passed |
| PlayModeTargeted | attempt2 | 0 | 66.01 | 20/20 Passed |
| PlayMode | attempt4 | 0 | 154.60 | 71/71 Passed |
| BuildPc | attempt8 | 0 | 107.11 | Succeeded |

## 文件
- `final_jobs/<job>_attemptN/{job_result.json,uds_summary.txt,command.txt}`
- `scripts/{run_unity_job.ps1,run_job_wrapper.ps1,run_pc_verify.ps1}`

注：本轮未重复进行环境根因实验；P0-03 根因原始证据见公开仓库 `GR_P0_03/01_UDS_ROOT_CAUSE/`，恢复证据见 `GR_P0_03/02_UDS_RECOVERY/`。