# GR-P0-02 Git 与保护核验报告（GR_P0_02_GIT_PROTECTION_REPORT）

- 工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 分支：`wp/integrate-v035`
- 预检 HEAD：`c5ff493b99dd882b4b13234d3d3be43db062576b`
- 本阶段本地提交：`ab5d96d60985b494edba6d1c298407dad7fd90f6`（仅本地，未 Push、未 Merge、未 Rebase）
- 最终 HEAD：`ab5d96d60985b494edba6d1c298407dad7fd90f6`（`local_commit.txt`、`git_head_after.txt`）
- 执行主体：Doubao MainAgent（无子智能体）

## 1. 保护结果总表

| 保护项 | 结果 | 说明 |
|---|---|---|
| 原有 25 条未跟踪工作区状态 | **完整保留** | `preexisting_25_status_check.csv`：25 条路径、471 个快照文件，unchanged=471、changed=0、missing=0；唯一新增子项为既有未跟踪目录 `Assets/Editor/P0Verification/` 下本阶段新增的 `GreyRidgeP0_02Build.cs` 与 `.meta`（2 个文件）。 |
| 预检前既有 3 个已修改文件 | **保留原内容** | `PC_RPAsset.asset`、`Mobile_RPAsset.asset`、`README.md` 的预检既有未提交内容未被覆盖；最终哈希与本轮预检一致。未对 README 执行整文件提交，避免把既有 P0-01 未提交内容混入本阶段提交。 |
| 8 个保护文件 | **8/8 通过（恢复后）** | 最终哈希与 GR-P0-01 期望值全部一致，且与本轮 preflight 哈希全部一致（`protected_hashes_after.csv`）。 |
| PC/Mobile RPAsset | **2/2 哈希未变（恢复后）** | PC `4C1324BE...58BFA`，Mobile `78C6EE31...DF6`，与 preflight 一致（`rp_asset_hashes_after.csv`）。 |
| 正式工程 Unreal/场景/Prefab/FBX/材质/Shader | **未按本阶段任务修改** | 本阶段只改 P1 玩法源码、HUD 源码、测试、验证/构建脚本与设计文档；未改场景、Prefab、FBX、材质、贴图、Shader、玩法数值平衡、RPAsset 配置。 |
| 原始 P0 证据、原始 25 条、历史日志 | **未删除/未改写** | 仅新增 `Docs/Evidence/GR_P0_02/` 与本地 `P0_02_EVIDENCE/`；`git reset --hard`、`git clean` 均未执行。 |
| Push / Merge / Rebase / 切分支 | **未执行** | 仅本地 commit；`HEAD` 所在分支仍为 `wp/integrate-v035`。 |

## 2. Unity 自动改写与恢复记录（未隐瞒）

在 Windows/Android 构建过程中，Unity 6000.7.0f1 自动改写了 3 个受保护文件（属于 Unity 编辑器退出/序列化行为，不是本阶段主动修改）：

| 文件 | 预检基线（期望） | Unity 自动改写后（恢复前） | 最终恢复后 |
|---|---|---|---|
| `Assets/Settings/PC_RPAsset.asset` | 4,909 B / `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` | 4,909 B / `A02F9085416C285DBC313B92F93E83F9CC00D8B6872AA2AF4A3DA97FE2A79A4B` | `4C1324BE...58BFA`（与预检一致） |
| `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` | 35,035 B / `72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5` | 34,520 B / `C650008D42E7E259C4AB03AB5EBBB56DD46BD2EE5B874D4D8E62A434AB598787` | `72B6D571...945D5`（与预检一致） |
| `ProjectSettings/ProjectSettings.asset` | 27,854 B / `6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541` | 27,019 B / `066850484418008AA7612AF4CB67B8553E0B54279127F5470F81042E0BCE6665` | `60931511...C541`（与预检一致） |

- `Assets/Settings/Mobile_RPAsset.asset` 未被 Unity 改写。
- 恢复动作：全部 Unity 作业（EditMode、PC 构建/验证、Android 构建/核验）结束后，从 GR-P0-01 的逐字节基线备份 `E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE\protection\baseline_files\` 复制上述 3 个文件回工程，随后重新计算哈希并与 preflight 比对，全部 `match_expected=True`、`unchanged_vs_before=True`。
- **恢复后未再启动 Unity**，避免再次被自动改写。
- 证据：`protected_hashes_auto_before_restore.csv`、`rp_asset_hashes_auto_before_restore.csv`（恢复前自动改写状态）；`protected_hashes_after.csv`、`rp_asset_hashes_after.csv`（最终恢复后状态）。

## 3. 8 个保护文件最终哈希

| 文件（工程相对路径） | 大小(B) | SHA-256 | 与期望一致 |
|---|---:|---|---|
| `Assets\Settings\PC_RPAsset.asset` | 4,909 | `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` | True |
| `Assets\Settings\Mobile_RPAsset.asset` | 4,889 | `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6` | True |
| `Assets\Settings\UniversalRenderPipelineGlobalSettings.asset` | 35,035 | `72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5` | True |
| `ProjectSettings\ProjectSettings.asset` | 27,854 | `6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541` | True |
| `ProjectSettings\EditorBuildSettings.asset` | 494 | `47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6` | True |
| `BuildConfig\version-counter.json` | 31 | `397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709` | True |
| `Assets\_Project\Scenes\00_MainMenu.unity` | 4,821 | `61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270` | True |
| `Assets\_Project\Scenes\01_GreyboxBattle.unity` | 4,834 | `368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7` | True |

PC/Mobile RPAsset 最终哈希与 preflight 对比：`pc_rp_unchanged=True`、`mobile_rp_unchanged=True`；完整 CSV 见 `rp_asset_hashes_after.csv`。

## 4. 本阶段本地提交内容

提交摘要：`ab5d96d GR-P0-02: close core P0 defects, HUD recovery and regression tests`，共 18 个文件（+2219 / -246）：

- 修改（既有正式源码/测试）：`P1AntiArmor.cs`、`P1Artillery.cs`、`P1Base.cs`、`P1BattleManager.cs`、`P1Tank.cs`、`P1Unit.cs`、`ConquestPlayModeHarness.cs`、`P1MenuPlayModeTests.cs`、`P1TouchUiPlayModeTests.cs`
- 新增：`P1CombatUnit.cs(+meta)`、`GRP0_02Verify.cs(+meta)`、`P1CoreDefectClosurePlayModeTests.cs(+meta)`、`Assets/Editor/P0Verification/GreyRidgeP0_02Build.cs(+meta)`、`Docs/GDD_v1.2_AUTHORITATIVE_BASELINE.md`
- 未纳入提交：`README.md`（既有 P0-01 未提交修改与本轮改动混合）、`Docs/Evidence/GR_P0_02/`（本阶段证据目录，保留工作区并另行通过只读审查仓库交付，避免与正式工程源码提交混淆）、全部 25 条既有未跟踪项、`PC/Mobile_RPAsset.asset` 既有未提交修改。

## 5. 关于测试运行产生的临时文件

PlayMode 测试运行期间 Unity Test Framework 在 `Assets/` 根生成了 3 组 `InitTestScene<guid>.unity` 及 `.meta`（创建时间 2026-12-27 13:18、14:08、14:24，属于本阶段 attempt5/6/7 运行产物，不在 preflight 快照中）。已在本阶段结束后移除这 6 个本阶段运行产物，未触碰任何 preflight 已有文件；其余测试日志、XML、失败记录全部保留在 `P0_02_EVIDENCE/jobs/` 与 `Docs/Evidence/GR_P0_02/`。

## 6. 最终工作区状态

- 当前 `git status --short` 仅包含：3 个预检前既有已修改文件（`Assets/Settings/Mobile_RPAsset.asset`、`Assets/Settings/PC_RPAsset.asset`、`README.md`）、25 条预检前既有未跟踪条目（其中 `Assets/Editor/P0Verification/` 下新增本阶段 2 个构建脚本文件，已在提交中跟踪）、`Docs/Evidence/GR_P0_02/`（本阶段证据目录）。
- 详见 `git_status_after.txt`、`git_head_after.txt`、`git_diff_after.patch`（最后跟踪差异仅为预检前既有 3 个修改文件）。
- 保护核验结论：**PASS（正式工程原有状态和保护文件未被无授权修改；本阶段修改可审计、可追溯）。**