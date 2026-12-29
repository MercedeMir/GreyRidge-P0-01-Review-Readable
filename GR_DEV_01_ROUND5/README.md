# GR-DEV-01 ROUND 5 — 公开审查证据

仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable` ｜ 分支：`gr-dev-01-round5` ｜ 目录：`GR_DEV_01_ROUND5`

- 本地开发提交：`8b9da51115d91a766d64972834d8b10d7339a159`（分支 `dev/gr-dev-01-production`，Round 4 基线 `66b6d45592b01aed3076b1d5a3c6ee8325d58dfa`，56 files changed, +3579/-125）
- 正式工程保护：`wp/integrate-v035` HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，37 条 status、917 文件 0 差异
- **本证据由 MainAgent 自评产出，不构成 ChatGPT 独立审查结论；不自行签署美术/UI/产品整体 PASS；Android 真机 BLOCKED。**
- 所有 PNG 均为真实 Unity URP 渲染读回（PlayMode 或 Player 验证），无 AI 修图/后期合成；Android UI 为 Editor 模拟，非真机。

## 入口
- `FINAL_REPORT.md` — 最终执行报告（18 节 + 14 项自评判定）
- `INDEX.md` — 证据索引与建议阅读路径
- `MANIFEST.csv` / `MANIFEST.json` / `sha256sums.txt` — 全文件字节数与 SHA-256
- `PUBLIC_INDEX.json` — 机器可读入口与判定

## 目录
- `A_ENVIRONMENT/` V7 贴图、V6/V7 地表对照、round5_play_3 全 13 张真实 Unity 截图与 JSON、Round 4→Round 5 前后对照、资产分级
- `B_ROADS/` 道路改进前后（标准 RTS / 中距斜视）、说明
- `C_VEGETATION/` 植被改进前后、树皮/针叶/叶片贴图、统计
- `D_RUINS_HOUSES/` 民房与废墟改进前后、说明
- `E_V14_R53/` R5.3 细节层截图、LOD 实测、资产清单、细节层源码
- `F_PERFORMANCE/` 最终构建 final2 三轮（Player 验证 JSON、原始逐帧 CSV、player.log、截图）+ build1 三轮补充 CSV + 对比与判定
- `G_BUILD_TESTS/` PC/Android 构建记录（final2）、APK 审计、贴图裁剪与导入审计、EditMode 394/394 XML、12 个 PlayMode 类 XML、挂起日志尾部、测试汇总
- `H_UI/` PC 4 分辨率×8 状态截图/布局/事件 + Android 800×360dp 模拟 + 指标
- `I_PROTECTION_GIT/` 正式工程保护核验、本地提交与 diffstat、改动清单
- `H_REPORTS/` 报告副本、关键资产 SHA-256
