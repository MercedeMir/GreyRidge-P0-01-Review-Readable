# 03_PLAYMODE_TARGETED — P0 核心缺陷专项 PlayMode

- 最终有效运行：**PlayModeTargeted attempt2**（WMI 启动，Unity 6000.7.0f1）
- 过滤器：`GreyRidge.P1.Tests.PlayMode.P1CoreDefectClosurePlayModeTests`
- 结果：**exitCode=0；20 total / 20 passed / 0 failed / 0 skipped**；Unity 墙钟 66.01 s，测试耗时 28.09 s。
- `playmode_targeted.xml` 中 `<test-case>` 共 20 个，全部 Passed；P0-D-01/D-02/D-04/D-05 既有修复未改动、未回退。

## 文件
- `playmode_targeted.xml`、`job_result.json`、`unity.log`（10.5 MB）、`uds_summary.txt`