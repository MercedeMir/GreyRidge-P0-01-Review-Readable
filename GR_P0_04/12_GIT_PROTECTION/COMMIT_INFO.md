# GR-P0-04 / Commit 记录

- 工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 分支：`wp/integrate-v035`
- 阶段基线：`ab5d96d60985b494edba6d1c298407dad7fd90f6`（GR-P0-03 主提交 `3f256f79c62c3b725c33a1432c3abc8578ef1674`；P0-03 文档提交 `abd9a711ad9bd04f2092889e06c6e98319ff3847`）

## Commit 1（主提交）

- Hash：`7d5588e756ffe4794a10f72560b7cba1f9e0bf98`
- Message：`GR-P0-04: R3 buildings, real battlefield integration, environment polish and verification evidence`
- 文件数：716（A=707，M=9；逐文件清单见 `P0_04_COMMIT_FILES.txt`）
- 纳入内容：7 个 P1 运行时脚本、2 个 PlayMode 测试、`GRP0_04Verify.cs`（+meta）、`GreyRidgeP004Build.cs`（+meta）、R3 FBX/材质/贴图（含 `.meta`）、P1Battlefield 新纹理（含 `.meta`）、P1Vfx 新材质（含 `.meta`）、`Tools/Blender/P0_04_R2/` 选定源脚本/manifest/blend、`Docs/Evidence/GR_P0_04/` 全部证据。
- 未纳入：`README.md`、`Assets/Settings/PC_RPAsset.asset`、`Assets/Settings/Mobile_RPAsset.asset`（三者在本轮之前即为未提交修改，保持原样）；25 条历史工作区内容全部未暂存/未提交。
- 暂存方式：显式路径 `git add -- <paths>`，未使用 `git add -A` / `git add .`。

## Commit 2（closeout addendum）

- 在 Commit 1 之后追加：`COMMIT_INFO.md`、`13_HASHES/GR_P0_04_SHA256SUMS.txt`（333 行）、`13_HASHES/GR_P0_04_REVIEW_ACCESS_SHA256SUMS.txt`（44 行），并用 `git add -f` 补齐 `.gitignore` 忽略的 18 个证据日志（`02_EDITMODE/unity.log`、`03_PLAYMODE_TARGETED/unity.log`、`04_PLAYMODE_FULL/unity.log`、`08/10_* verify.log`、`10_WINDOWS_BUILD_RUN/build_unity.log`、`player.log`、`00_PREFLIGHT/uds_logs_before/` 9 个、`R3_SOURCE/Tools/Blender/P0_04_R2/out/` 2 个）。提交哈希见正式工程 `git log -3` 与公开仓库 `GR_P0_04` 历史。
- 未 Push / 未 Merge / 未 Rebase 正式工程。公开审查仓库为独立仓库，另行提交与推送 `GR_P0_04/`。
