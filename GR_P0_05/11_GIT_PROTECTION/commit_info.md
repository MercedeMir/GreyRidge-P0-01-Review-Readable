# GR-P0-05 本地提交记录（正式工程）

- 工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 分支：`wp/integrate-v035`
- 进入基线：`3da5b8a704e27eda7c93a3e3b79380f7a7954b6e`（GR-P0-04 最终提交 `record GitHub anonymous readback verification`）
- 本轮独立提交：`d03bca111277d2a3c37cb433e54bc9cfa3133e8f`
  - message：`GR-P0-05: battlefield art direction, lighting, terrain, houses, materials, R4 polish and verification evidence`
  - 文件数：289（`commit_files.txt`，由 `git diff --cached --name-only` 生成）
  - 仅含 P0-05 授权路径：10 个既有 C# 修改、GreyRidgeP005Build、GRP0_05Verify、R4 FBX/材质（36 材质）、7 张新地表/材质贴图及 meta、Tools/Blender/P0_05、Docs/Evidence/GR_P0_05。
  - 未使用 `git add -A` / `git add .`；未包含 README、PC_RPAsset、Mobile_RPAsset 等用户既有未提交修改，未包含历史工作区 25+ 路径（P0Verification.meta / GreyRidgeP0Build.cs、Docs/Evidence/GR_P0_02、Docs/Evidence/VISUAL14E、Tools/Blender/P0_04_R2、V14/V15A/V15B 历史文件等）。
- 提交后 `git status --short` 仅剩用户原有未提交修改：`M Assets/Settings/Mobile_RPAsset.asset`、`M Assets/Settings/PC_RPAsset.asset`（均为 P0-05 基线内容，哈希与 P0-05 预检一致）、`M README.md`。
- 正式工程未 Push / 未 Merge / 未 Rebase；未启动 P1；未自签任何 PASS。
- 公开审查仓库另行提交 `GR_P0_05/`（`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`），不属于正式工程 Git。匿名回读统计见 `../REVIEW_ACCESS_INDEX.md` 与 `../13_GITHUB_READBACK/readback_verification.json`。

## 保护文件最终哈希（8/8 MATCH）

| 文件 | 基线 SHA-256 | 最终 SHA-256 | 状态 |
|---|---|---|---|
| Assets/Settings/PC_RPAsset.asset | 4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA | 4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA | MATCH（过程被 Unity 升级改写，已从 VISUAL_15B 基线副本恢复） |
| Assets/Settings/Mobile_RPAsset.asset | 78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6 | 78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6 | MATCH（未变） |
| Assets/Settings/UniversalRenderPipelineGlobalSettings.asset | 72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5 | 72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5 | MATCH（过程被 Unity 改写，已从 git HEAD 基线恢复） |
| ProjectSettings/ProjectSettings.asset | 6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541 | 6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541 | MATCH（构建/Editor 写回 PlayerSettings，已恢复基线；构建脚本已补 finally 恢复） |
| ProjectSettings/EditorBuildSettings.asset | 47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6 | 同左 | MATCH（未变） |
| BuildConfig/version-counter.json | 397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709 | 同左 | MATCH（未变） |
| Assets/_Project/Scenes/00_MainMenu.unity | 61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270 | 同左 | MATCH（未变） |
| Assets/_Project/Scenes/01_GreyboxBattle.unity | 368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7 | 同左 | MATCH（未变） |