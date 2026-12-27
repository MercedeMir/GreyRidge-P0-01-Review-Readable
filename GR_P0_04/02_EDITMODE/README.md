# 02_EDITMODE — 最终 EditMode 全量测试

- 最终有效运行：**EditMode attempt2**（WMI 启动，Unity 6000.7.0f1）
- 命令：`Unity.exe -batchmode -projectPath E:\Game_AI_Agent\GreyRidgeGame -runTests -testPlatform EditMode -testResults ...\editmode.xml -logFile ...\unity.log`
- 结果：**exitCode=0；362 total / 362 passed / 0 failed / 0 skipped**；`testRunSummary.result=Passed`；Unity 墙钟 47.23 s，测试耗时 1.588 s。
- `editmode.xml` 中 `<test-case>` 共 362 个，全部 `result="Passed"`。
- 说明：attempt1 也为 362/362（最终修改前的中间状态）；本目录为最终代码/资产状态下的 attempt2。

## 文件
- `editmode.xml`（完整 NUnit XML）
- `job_result.json`（退出码、耗时、WMI 启动、残留进程检查）
- `unity.log`（完整 Unity 日志，207 KB）
- `uds_summary.txt`（UDS 初始化与 Asset Pipeline Refresh 摘要）