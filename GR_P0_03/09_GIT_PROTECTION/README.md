# GR-P0-03 / Git 与工程保护核对

## 1. 基线（未改写）

- 分支：`wp/integrate-v035`
- 基线本地提交：`ab5d96d60985b494edba6d1c298407dad7fd90f6`
- 基线操作：**未 Push 正式工程、未 Merge、未 Rebase**；本阶段仅允许在基线之上追加独立本地提交（只包含 GR-P0-03 产生的新增/修改文件），基线提交保留。
- 新本地提交哈希与提交文件清单：见 `git_log_top8_after.txt`、`git_head_after.txt`、`final_git_state.txt`。

## 2. 8 个保护文件与双端 RPAsset

最终 `protected_hashes_after.csv`：**8/8 MATCH**。

| 文件 | 期望 SHA-256（前 16 位） | 最终状态 |
|---|---|---|
| `Assets/Settings/PC_RPAsset.asset` | `4C1324BE5167758A...` | MATCH（4,909 B） |
| `Assets/Settings/Mobile_RPAsset.asset` | `78C6EE31DBA885FA...` | MATCH（4,889 B） |
| `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` | `72B6D571B2971780...` | MATCH（35,035 B） |
| `ProjectSettings/ProjectSettings.asset` | `6093151177C6E94A...` | MATCH（27,854 B） |
| `ProjectSettings/EditorBuildSettings.asset` | `47F29A1ADAB4671A...` | MATCH（494 B） |
| `BuildConfig/version-counter.json` | `397FC0986C024DFE...` | MATCH（31 B） |
| `Assets/_Project/Scenes/00_MainMenu.unity` | `61000FD4E26206D3...` | MATCH（4,821 B） |
| `Assets/_Project/Scenes/01_GreyboxBattle.unity` | `368C53C5CCC9129B...` | MATCH（4,834 B） |

### 恢复过程（可追溯）

- 开始 `preflight -Stage before`：8/8 MATCH，并备份了保护文件（P0-01 baseline 备份位于 `E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE\protection\baseline_files\`）。
- Unity 6000.7.0f1 运行/构建期间会自动重写 `PC_RPAsset.asset`、`UniversalRenderPipelineGlobalSettings.asset`、`ProjectSettings.asset`，导致阶段末 `preflight -Stage after` 首次只显示 5/8 MATCH。
- 已按基线备份逐字节恢复 3 个文件（共 2 轮：BuildPc attempt2 / pc_run 之后，以及 BuildPc attempt3 / pc_run attempt3 之后）；每轮恢复前后的 SHA-256、字节数、来源与时间记录在 `protected_restore_log.json`（`pass=1`、`pass=2`）。
- 最终 `preflight -Stage after`（在最终提交后再次执行）：**8/8 MATCH**，`unityProcs=0`。
- **未修改 RPAsset 内容**：恢复目标为与 `protected_hashes_before.csv` 相同的基线文件；恢复动作是抵御 Unity 编辑器运行期自动改写，不是修改管线配置。

## 3. 25 条历史工作区状态与保护文件

- 起始与结束 `preexisting_workspace_snapshot_*.csv` 各 481 行（含目录内逐文件），逐项对比 `bytes`、`sha256`、`kind`：**差异 0，缺失 0**。
- 25 个历史路径（如 `Assets/Editor/P0Verification/GreyRidgeP0Build.cs`、`Docs/Evidence/VISUAL14E`、`Tools/Blender/V14_*`、`Tools/Blender/V15A_*`、`Tools/Blender/V15B_*` 等）保持未提交/未纳入本阶段提交，原样保留。
- 以下相对 Git HEAD 的既有工作区修改在 P0-03 开始前即存在（对应 `protected_hashes_before.csv` 的基线状态），**不得混入 GR-P0-03 提交**，本阶段未暂存/提交它们：
  - `Assets/Settings/PC_RPAsset.asset`
  - `Assets/Settings/Mobile_RPAsset.asset`
  - `README.md`
- 其他既有未跟踪内容（`Docs/Evidence/GR_P0_02/`、`Docs/Evidence/VISUAL14E/`、`Tools/Blender/V14_*`、`Tools/Blender/V15A_*`、`Tools/Blender/V15B_*`、`Assets/Editor/P0Verification/GreyRidgeP0Build.cs(.meta)`、`hello2.txt` 等）保持未改动、未提交。
- 清理记录：PlayMode 测试自动生成的 `Assets/InitTestScene6ce137f2-9677-48d5-97e7-609c3d50da93.unity(.meta)`（16:16 生成，属于本阶段测试副产物）已在阶段末删除，不计入用户历史文件；见 `cleanup_notes.txt`。

## 4. GR-P0-03 独立本地提交范围

仅包含本阶段新增/修改的路径（提交前逐项 `git add`，不使用整目录通配）：

- `Assets/_Project/Scripts/Runtime/QA/GRP0_03Verify.cs`（及 `.meta`）
- `Assets/Editor/P0Verification/GreyRidgeP003Build.cs`（及 `.meta`）
- `Assets/GreyRidge/Art/Resources/P1Buildings/R2/`（3 个 FBX + meta）
- `Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R2/`（36 个 `.mat` + meta）
- `Assets/GreyRidge/Art/Textures/Buildings/R2/`（132 个 PNG + meta）
- `Tools/Blender/P0_03_R2/`（构建脚本、模型源文件、预览、manifest）
- `Docs/Evidence/GR_P0_03/`（本阶段全部报告、日志、XML、截图、哈希）

**明确未提交**：`README.md`、`Assets/Settings/PC_RPAsset.asset`、`Assets/Settings/Mobile_RPAsset.asset`、任何 P0-02/P0-01 证据、任何 25 条历史工作区文件。

## 5. 任务/阶段边界

- 未 Push 正式工程、未 Merge、未 Rebase。
- 未启动 P1。
- 未删除历史证据。
- 未覆盖旧 V14/V15A/V15B 正式资产，R2 使用独立版本路径。
- 代码/资产修改全部通过本地提交可追溯；R2 未接入正式运行时 prefab 加载路径（见任务 C 报告）。