# 未决事项登记（GR-P0-01-REVIEW-HANDOFF）

- 用途：供 ChatGPT 独立审查时快速区分**已源码确认 / 尚未复现 / 设计边界待裁定 / 证据不足 / 外部设备环境阻塞**。
- 本文件只整理既有事实与待裁定状态，**不自行给出最终缺陷修复方案、设计决策或最终 PASS/PARTIAL 裁定**。
- 本轮交接未修改任何正式工程文件、未修复任何缺陷、未启动后续阶段。

## 1. 设计权威基线（待 ChatGPT 裁定）

- **状态类别：设计边界待裁定（非新增缺陷修复）。**
- 既有证据/报告：`00_DELIVERABLES/GR_DESIGN_BASELINE_DECISION.md`、`00_DELIVERABLES/GR_P0_DEFECT_REGISTER.md`（P0-D-07）、`00_DELIVERABLES/GR_P0_BASELINE_VERIFICATION.md` §3。
- 事实：主目录旧 GDD 写 P1 10 分钟/初始 300 票；`Handover_v1.2\02-游戏设计规格书GDD.md` 写 P1 5 分钟（300 秒）/双方各 120 票并注明取代 v1.1；实际运行配置 `P1Balance_GDD.asset` 为 `GDD_v1.2` / 300 秒 / 120:120 / 三点占领关闭；`P1BattleManager.cs` 重置 120:120；自动测试断言 300 秒/120 票。
- 报告仅提出建议（当前 P1 采用 300 秒/120:120；旧 GDD 归档；300 票/8–10 分钟仅作未来 MVP 目标），**最终权威基线仍待 ChatGPT 裁定**；本交接未修改 GDD 或运行数值。

## 2. 核心缺陷 P0-D-01 至 P0-D-05

> 详细源码行号与既有回归方案见 `00_DELIVERABLES/GR_P0_DEFECT_REGISTER.md`；以下只登记当前状态，不代表已修复。

| 编号 | 问题 | 当前证据状态 | 状态分类 | 待 ChatGPT 裁定/授权事项 |
|---|---|---|---|---|
| P0-D-01 | eliminated 胜负判定未统计载具 | `P1BattleManager.cs` L1431-1460 `EvaluateVictoryGdd()` L1440-1450 只统计 `Units`（步兵）存活，一方步兵为 0 即 `EndGame(...,"eliminated")`；L1434-1439 基地全毁分支优先；源码行号已核实 | **已经源码确认**；尚未复现为独立自动化失败用例；未修复 | 裁定“全歼”纳入哪些战斗单位；授权后方可修复与补回归 |
| P0-D-02 | R43A-D1 红方 AI canTank 分支失败后提前 return 阻断后续生产/科技 | `P1Base.cs` L1953-1962 `TickRedAI()`：`canTank` 为真但 `QueueUnit(1,UnitTank)` 返回 <0 时仍无条件 `return`；`Docs\R43A_RedAI_Tech_Report.md` L66/L71 记录历史 PlayMode 中 FOB 尚在施工导致 `PROD_REJECTED ... requires_fob` 阻断研究；测试当时通过预置 FOB/兵营/两工厂绕过，未改代码 | **已经源码确认**（并有历史报告记录）；本轮未修复 | 需 ChatGPT 在 P1 授权范围内安排修复与“FOB 施工中”场景回归 |
| P0-D-03 | R43A-D2 红方 AI 研究能力 / 单研究槽位无队列 | `P1Tech.cs` L135-152 `PickAiTech` 只看已完成科技/已建工厂/补给和固定储备 40；`P1Base.cs` L1981-1993 仅在已建成研究中心且未研究时调用；每阵营单研究槽位、无科技队列；`R43A_RedAI_Tech_Report.md` L72、`Deviation_Register.md` L1263 已登记 | **设计边界待裁定 / 能力缺口**（非崩溃缺陷）；未改 | 裁定是否需要科技队列或接受当前单槽位设计边界 |
| P0-D-04 | 炮击命中后仍继续向旧落点装填发射 / 不会被 AI 立即重选 | `P1Artillery.cs` `Impact()` L453-521 结算伤害后未清 `hasMission`；`Fire()/Tick()` L371-405 继续装填至弹尽，直至 `TakeDamage` L533 或 `ClearMission`/`SetDestination` 才清；红方 AI `P1Tank.cs` L1027-1057 仅 `!hasMission && !hasOrder` 才重选炮击点；`SetMission` L285-300 直接覆盖旧任务并重置 `aimTimer` | **已经源码确认两条事实**；“单次炮击”与“持续炮击/允许覆盖”的预期语义**待裁定**；未修复 | 明确预期语义后授权修复与回归验收标准 |
| P0-D-05 | HUD “缺失动态文字” | `P1BattleManager.cs` L12047-12077 OnGUI 按 `cachedBlueTickets/cachedRedTickets/cachedRemainSeconds/cachedPointsKey` 刷新蓝票/红票/剩余 MM:SS/据点文本；L12108 起载具卡片按状态缓存刷新；历史真实截图 `pc_player_battle.png` 可见暂停/蓝票 120/剩余 04:59/据点 B 中立 0%/红票 120/小队与载具卡片/补给 300 人力等。另登记其他 HUD 局限：无自动测试完整覆盖缓存分支、底部提示可能重叠、自产多载具无独立卡（历史 R42-D1） | **尚未复现 / 证据不足（待澄清）**；不是已确认缺失 | 请求 ChatGPT 提供具体缺失元素、期望文本或截图后再定位；不得伪造修复 |

## 3. UDS 环境稳定性问题

- **状态类别：环境层问题（历史确认；本轮未根治，表现为间歇性警告）。**
- 本轮事实：5 个任务（EditMode/PlayMode/BuildPc/BuildAndroid/PCPlayer）全部 exit 0、无超时/重试/挂起；但 Android 构建日志 L1583 仍出现 1 条 Worker 0 `worker timed out connecting with editor`；`Logs\UDS-Service.log` 与 Worker UDS 日志仍记录 `Failed to open database: 6` / `udsdb_open` 错误；`Editor-UDS.log` 记录 `Service connected: false`。完整原始日志与观察见 `06_UDS/`。
- 结论边界：**本轮未挂起 ≠ UDS 已解决**；根因未修复，当前仍存在环境稳定性风险；不删 Library/UDS 数据库、不换 Unity 版本、不改系统注册表。
- 待 ChatGPT：是否及何时授权进一步 UDS 根治/环境处置；当前保持串行 + 15 分钟 + 最多一次有记录重试边界。

## 4. Android 真机 / 模拟器验证阻塞

- **状态类别：外部设备环境阻塞（BLOCKED）。**
- 事实：APK 构建与包核验通过（包名 `com.greyridge.frontline`、versionCode 40、versionName 0.40、minSdk 29、targetSdk 36、arm64-v8a、v2 签名验证通过、zipalign 通过、Debug 证书非生产签名）；但 `adb devices -l` 无设备，`emulator.exe` 不存在（仅占位 AVD 目录），未执行安装/启动/对局。
- 设备运行状态必须保持：**NOT TESTED / BLOCKED**；不得把构建成功写成 Android 设备运行成功。
- 待 ChatGPT：后续是否提供真机/可用模拟器，或授权其他验证安排；正式发布签名（生产 keystore）尚未配置/未授权。

## 5. V14 / V15A / V15B 美术独立审查尚未闭环

- **状态类别：独立验收门禁未闭环（外部独立审查待完成）。**
- 既有状态（详见 `00_DELIVERABLES/GR_P0_BASELINE_VERIFICATION.md` §2）：
  - **V14 ArmorFactory**：有至 VISUAL14E 的历史工程/渲染记录与未提交产物，但未闭环 ChatGPT 独立美术 PASS；不因技术接入自动获商业美术通过。
  - **V15A ArtilleryFactory**：技术核验/Unity 接入/测试/PC 构建与播放器/Android APK 构建通过，CLOSEOUT 整体 PARTIAL，独立美术审美裁定未闭环。
  - **V15B ResearchCenter**：技术接入/测试/PC 播放器 PASS、Android APK 构建 PASS/设备 BLOCKED，CLOSEOUT 整体 PARTIAL；52 原始 1280×720 PNG + 6 张拼图已生成并交付，但 ChatGPT 在基线审查轮说明未收到该轮图片，独立美术审美未完成；**R3 返工未获批准**。
- 本交接未渲染新图、未启动 R3/VISUAL-16/任何美术返工。
- 待 ChatGPT：独立审图安排与 V14/V15A/V15B 美术验收/后续返工是否授权。

## 6. V15B 临时 GitHub 仓库、Issue 与附件仍保留

- **状态类别：未获清理授权（保留中）。**
- 事实：前项 `GR-VISUAL-15B-LOCAL-IMAGE-HANDOFF` 已将 6 张审图 PNG 作为 GitHub Issue 附件交付并完成匿名下载校验 6/6 PASS（历史记录位于 `C:\Users\kenan\AppData\Local\Temp\GR_VISUAL_15B_GITHUB_HANDOFF\`）。
- 临时仓库：`https://github.com/MercedeMir/gr-visual-15b-temporary-review-handoff`
- Issue：`https://github.com/MercedeMir/gr-visual-15b-temporary-review-handoff/issues/1`
- 评论：`https://github.com/MercedeMir/gr-visual-15b-temporary-review-handoff/issues/1#issuecomment-8109853309`
- 6 张附件 URL 与本地 PNG 均未清理；即使删除仓库也不必然删除 GitHub 附件，未来清理须单独授权并核验附件残留。
- 待 ChatGPT：明确确认六张图片已实际取得、均已完成视觉审查并给出独立美术验收结论后，再单独授权清理。

## 7. 尚未进入 P1 的事实

- **状态类别：范围边界（已停止开发）。**
- 事实：项目仍处 **GR-P0-01 / FOUNDATION-STABILIZATION**；只完成工程稳定性与基线治理，未开始 P1 及任何后续开发阶段；未修复 P0-D-01–P0-D-05，未修改玩法数值/资产/渲染管线，未提交/Push/Merge/切分支，未启动 VISUAL-16/V15B R3。
- 待 ChatGPT：对 `GR-P0-01-REVIEW-HANDOFF` 证据包独立审查并给出阶段裁定及下一阶段正式执行令；在此之前保持停止，不自行继续开发。

## 8. 当前阶段裁决权归属

- 本次交接只完成证据整理与打包，**不宣布 GR-P0-01 最终 PASS/PARTIAL/BLOCKED/FAIL**，最终验收裁定由 ChatGPT 独立审查完成。