# GR-P0-02 Preflight Report

- 执行时间：2026-12-27 (UTC+8)
- 执行角色：MainAgent（未设置子智能体）
- 工程路径：`E:\Game_AI_Agent\GreyRidgeGame`
- Unity 版本：6000.7.0f1 (ea2b73bb28cf)
- Git 分支：wp/integrate-v035
- 当前 HEAD：c5ff493b99dd882b4b13234d3d3be43db062576b（真实预检 HEAD，与执行令基线一致）
- 当前工作区：28 条 `git status --short` 条目（3 个已修改文件 + 25 个未跟踪条目）；展开未跟踪文件后共 477 个快照文件，全部写入 `workspace_snapshot_before.csv`。
- 已确认无 Unity 进程运行：是（采样时无 Unity.exe 进程）。

## 2.1 工程身份与已有工作区

- Unity 工程与 ProjectVersion：见 `unity_version.txt`。
- Git HEAD 与分支：见 `git_head_before.txt`。
- 修改前工作区状态：`git_status_before.txt`（28 行）与 `workspace_snapshot_before.csv`（477 个文件的路径/大小/SHA-256）。
- 修改前 tracked diff：`git_diff_before.patch`（仅包含既有 3 个已修改文件：PC/Mobile RPAsset 与 README.md）。
- 原有未提交内容不清理、不重置、不覆盖；本阶段修复只在相关源文件/测试/文档/证据目录做最小增量修改；原有 25 个未跟踪条目和 3 个已修改文件保持原状（后续保护报告逐项复核）。
- 未执行 `git reset --hard`、`git clean`、合并、变基或 push。

## 2.2 基线哈希

PC/Mobile RPAsset（`rp_asset_hashes_before.csv`）：

| 文件 | 大小（B） | SHA-256 |
|---|---:|---|
| Assets/Settings/PC_RPAsset.asset | 4,909 | 4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA |
| Assets/Settings/Mobile_RPAsset.asset | 4,889 | 78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6 |

8 个保护文件（`protected_hashes_before.csv`）当前哈希与 GR-P0-01 保护清单期望全部一致（8/8 match_expected=True）。

## 2.3 测试基线

- EditMode：362/362 Passed，0 Failed/Skipped/Inconclusive（GR-P0-01 交接 XML，SHA-256 `A1FADD7F1077192DAABADE599D1E2C6C3D9CA5CE9BA681A8FA3625935A4B7315`）。
- PlayMode：51/51 Passed，0 Failed/Skipped/Inconclusive（GR-P0-01 交接 XML，SHA-256 `E82C235F143D72C10C6BB2432D67CC582C9F509DECD0C61556A7534F83248C44`）。
- 现有测试脚本：EditMode 44 个 .cs、PlayMode 11 个 .cs。
- 详细基线见 `test_baseline.json`。

## 2.4 Preflight 结论

Preflight 完成，可进入代码修改。原始证据、正式工程原有未提交内容、保护文件与 RPAsset 已于修改前冻结记录。