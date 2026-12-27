# GR-P0-06 本地提交记录（正式工程）

- 工程：E:\Game_AI_Agent\GreyRidgeGame
- 分支：wp/integrate-v035
- 进入基线：ce35eaa613d85ef019d8a85305966d6777031cde（GR-P0-05 证据补提交）
- 本轮独立本地提交（主提交）：$h
  - message：GR-P0-06: final battlefield visual polish, terrain shadow, V5 ground, settlement dressing, VFX decal fix and verification evidence
  - 文件数：225（commit_files.txt，由 git show --pretty=format: --name-only 生成）
  - 仅含 GR-P0-06 授权路径：5 个 C# 修改（P1BattlefieldArt.cs / P1BattlefieldMap.cs / P1CombatVfx.cs / GRP0_05Verify.cs / GreyRidgeP005Build.cs）、V5 地表 PNG+meta、Tools/Blender/P0_06/gen_p006_ground.py、Docs/Evidence/GR_P0_06/。
  - 未使用 git add -A / git add .；未包含 README.md、PC_RPAsset、Mobile_RPAsset 及历史未跟踪目录/文件。
- 提交后 git status --short 只余用户原有未提交内容：M Assets/Settings/Mobile_RPAsset.asset、M Assets/Settings/PC_RPAsset.asset、M README.md 以及历史未跟踪的 P0Verification/R2/R3/V14/V15 工作目录（见 git_status_after_commit.txt）。
- 8 个保护文件最终 8/8 MATCH（见 protected_hashes_final.csv），与基线 SHA-256 完全一致；过程被 Unity 批处理改写后均从基线副本恢复。
- 正式工程未 Push / 未 Merge / 未 Rebase；未启动 P1；未自签任何美术 / 整体战场 / GR-P0 PASS。
- 随后会有一个仅更新证据元数据（本目录提交记录、回读 JSON 与 SHA 清单）的补充本地提交；公开审查仓库 MercedeMir/GreyRidge-P0-01-Review-Readable 另行提交 GR_P0_06/，不属于正式工程 Git。

## 保护文件最终哈希（8/8 MATCH）

| 文件 | 基线 SHA-256 | 最终 SHA-256 | 状态 |
|---|---|---|---|
| Assets/Settings/PC_RPAsset.asset | 4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA | 4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA | MATCH（Unity 改写后按基线恢复） |
| Assets/Settings/Mobile_RPAsset.asset | 78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6 | 78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6 | MATCH（未变） |
| Assets/Settings/UniversalRenderPipelineGlobalSettings.asset | 72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5 | 72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5 | MATCH（Unity 改写后按基线恢复） |
| ProjectSettings/ProjectSettings.asset | 6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541 | 6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541 | MATCH（构建/Editor 写回后恢复基线） |
| ProjectSettings/EditorBuildSettings.asset | 47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6 | 47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6 | MATCH（未变） |
| BuildConfig/version-counter.json | 397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709 | 397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709 | MATCH（未变） |
| Assets/_Project/Scenes/00_MainMenu.unity | 61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270 | 61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270 | MATCH（未变） |
| Assets/_Project/Scenes/01_GreyboxBattle.unity | 368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7 | 368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7 | MATCH（未变） |
