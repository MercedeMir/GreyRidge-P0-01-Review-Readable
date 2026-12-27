# 12_GIT_PROTECTION — GR-P0-04 Git 与保护项审计

## 1. 正式工程状态

- 工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 分支：`wp/integrate-v035`（未 Push、未 Merge、未 Rebase）
- 进入本轮基线：`ab5d96d60985b494edba6d1c298407dad7fd90f6`（GR-P0-03 主提交 `3f256f79c62c3b725c33a1432c3abc8578ef1674`；P0-03 文档提交 `abd9a711ad9bd04f2092889e06c6e98319ff3847`）
- 本轮本地独立提交：见下方“Commit 记录”；仅包含本轮 P0-04 明确授权文件，未使用 `git add -A`/`git add .`，未把用户既有未提交修改/25 条历史工作区/README/PC_RPAsset/Mobile_RPAsset 等混入。

## 2. 8 个保护文件最终哈希（与 P0-01 基线一致）

| 保护文件 | 基线/最终 SHA-256（前 16 位） | 本轮过程 |
|---|---|---|
| `Assets/Settings/PC_RPAsset.asset` | `4C1324BE5167758A` | Unity 运行后改写 → 从基线恢复，恢复后一致 |
| `Assets/Settings/Mobile_RPAsset.asset` | `78C6EE31DBA885FA` | 未变 |
| `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` | `72B6D571B2971780` | Unity 运行后改写 → 从基线恢复，恢复后一致 |
| `ProjectSettings/ProjectSettings.asset` | `6093151177C6E94A` | 构建写回 `bundleVersion=0.43-p0-04-pc-verify` → 从基线恢复（bundleVersion 0.39），恢复后一致 |
| `ProjectSettings/EditorBuildSettings.asset` | `47F29A1ADAB4671A` | 未变 |
| `BuildConfig/version-counter.json` | `397FC0986C024DFE` | 未变 |
| `Assets/_Project/Scenes/00_MainMenu.unity` | `61000FD4E26206D3` | 未变 |
| `Assets/_Project/Scenes/01_GreyboxBattle.unity` | `368C53C5CCC9129B` | 未变 |

完整 pre/post SHA-256、是否执行恢复的逐文件记录：`protected_hash_pre_post_restore.json`（由 `P0_04_EVIDENCE/git_protection/protected_hash_pre_post_restore.json` 复制）。

## 3. 工作区保护

- 预检快照：`../00_PREFLIGHT/`（`preexisting_workspace_snapshot_before.csv`、`git_status_short_before.txt`、`git_status_porcelain_all_before.txt`、`protected_hashes_before.csv` 等，记录进入本阶段前的 25 条历史工作区状态与既有未提交内容）。
- 最终状态快照：`git_status_porcelain_after.txt`、`git_status_short_after.txt`、`git_log_after.txt`、`git_branch_after.txt`、`git_head_after.txt`、`git_diff_stat_after.txt`（提交前状态；既有 README/PC_RPAsset/Mobile_RPAsset 与历史工作区改动保留未提交）。
- 旧版资产保护：旧版 V14/V15A/V15B prefab/材质/贴图与 P0-03 R2（`Assets/GreyRidge/Art/Resources/P1Buildings/R2/` 及 `Materials/R2/`）全部保留，可回退；R3 全部位于新目录，未覆盖旧资产。
- 未删除 Assets / ProjectSettings；未清空 Library 或 DataStore；未修改 RPAsset 内容；未修改 Android 签名配置；未启动 P1。

## 4. Commit 记录

- 主提交（本轮 P0-04 源资产/代码/证据）：`7d5588e756ffe4794a10f72560b7cba1f9e0bf98`（716 files，A=707/M=9），详见 `COMMIT_INFO.md` 与 `P0_04_COMMIT_FILES.txt`。后续 closeout addendum 提交 SHA-256 清单/入口/回读记录。
- 提交文件清单由 `git diff --cached --name-only` 生成，逐项核对只含 P0-04 授权路径。
- 正式工程未 Push；公开审查仓库（`MercedeMir/GreyRidge-P0-01-Review-Readable`）单独提交 `GR_P0_04/`，不属于正式工程。

## 5. Android / P1 状态

- Android：**BLOCKED**，无真实设备验证；历史 Android 构建仅 Debug 自动签名，不是正式发布签名；详见 `ANDROID_BLOCKED_STATUS.md`。
- P1：**NOT STARTED**。