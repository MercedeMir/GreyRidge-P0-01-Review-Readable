# GreyRidge: Frontline / 灰脊战线

Windows PC + Android 横屏写实军事 RTS 的独立 Unity 工程（内部代号 GreyRidge）。

- 当前阶段：**GR-P0-01 / FOUNDATION-STABILIZATION（工程稳定性与基线治理）**，执行证据与阶段结论见治理目录 `E:\Game_AI_Agent\GreyRidge\GR-AUTONOMOUS-CYCLE-REPORT.md`、`GR_P0_BASELINE_VERIFICATION.md`、`GR_P0_EVIDENCE_MANIFEST.md`。
- 工程状态：已超出最初的 G0 空项目阶段，包含可运行的灰盒战斗原型（`Assets/_Project`），但尚未达到完整游戏或商业交付标准；V14 / V15A / V15B 美术资产仅完成技术接入与证据整理，独立美术验收尚未完成，不代表商业美术通过。
- 当前实际运行配置（以 `Assets/_Project/Resources/P1Balance/P1Balance_GDD.asset` 为准）：P1 对局 **300 秒**、双方各 **120 票**、单一中央据点，`enableThreePointConquest = 0`（三点占领默认关闭，不作为正式可玩功能）。最终设计基线以治理目录 `GR_DESIGN_BASELINE_DECISION.md` 及审查裁定为准，本轮不改运行数值。
- 引擎：Unity **6000.7.0f1**（Unity 6 LTS）+ URP 17.7.0
- 目标平台：Windows PC（StandaloneWindows64）与 Android ARM64，横屏；当前仅桌面 PC 播放器可本地运行验证，Android 无真机/模拟器，设备运行状态为 **NOT TESTED / BLOCKED**。
- 项目目录：`E:\Game_AI_Agent\GreyRidgeGame`
- 治理目录：`E:\Game_AI_Agent\GreyRidge`
- 包名：`com.greyridge.frontline`
- 显示名：灰脊战线
- 场景：`Assets/_Project/Scenes/00_MainMenu.unity`（主菜单）、`Assets/_Project/Scenes/01_GreyboxBattle.unity`（灰盒战斗）
- 历史 G0 批准记录：`开始 G0`（2026-12-17，详见治理仓库 `E:\Game_AI_Agent\GreyRidge\开发前总定稿包\00_用户批准记录.md`）；G0 构建链验证已完成，后续阶段以治理目录各阶段报告与 ChatGPT 正式执行令为准。

## 构建与验证

- 构建说明见 `Docs/BuildGuide.md`，版本与构建记录见 `Docs/BuildRecords.md`，整数版本计数器在 `BuildConfig/version-counter.json`。
- 测试与构建必须串行执行，并遵守超时、留证和最多一次有记录重试规则，详见治理目录 `GR_VALIDATION_PROTOCOL.md`、`GR_UDS_STABILITY_PLAN.md`。
- 历史上的 362/362 EditMode、51/51 PlayMode 与双平台构建只作为历史证据；当前轮验证结果以 `GR_P0_BASELINE_VERIFICATION.md` 与 `GR_P0_EVIDENCE_MANIFEST.md` 为准。

## 边界

- 仅从零新建，不引用或复制竞品代码/资产。
- 不提交密钥、许可证、APK 或 Unity 生成目录。
- 本阶段（GR-P0-01）只做工程稳定性与基线治理：不扩展游戏内容、不重构 `P1BattleManager`、不修改正式玩法数值、不修复未授权玩法缺陷、不启动美术返工、不 Push / Merge / 发布。