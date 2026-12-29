# GR-DEV-01 ROUND 4 — 公开审查证据

仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable` ｜ 分支：`gr-dev-01-round4` ｜ 目录：`GR_DEV_01_ROUND4`

- 本地开发提交：`66b6d45592b01aed3076b1d5a3c6ee8325d58dfa`（分支 `dev/gr-dev-01-production`，基线 `0d55cfd4a901df5841d10651b534270f9a481cd1`）
- 正式工程保护：`wp/integrate-v035` HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，37 条 status、917 文件 0 差异
- **本证据由 MainAgent 自评产出，不构成 ChatGPT 独立审查结论；不自行签署美术/UI/产品整体 PASS。**

## 入口
- `FINAL_REPORT.md` — 最终执行报告（23 节 + 14 项自评判定）
- `INDEX.md` — 证据目录与阅读路径
- `MANIFEST.csv` / `MANIFEST.json` / `sha256sums.txt` — 全文件字节数与 SHA-256
- `PUBLIC_INDEX.json` — 机器可读入口（含匿名回读状态位，回读结果见本地 round4_evidence/public_readback_verification.json）

## 目录
- `A_ENVIRONMENT/` 环境贴图、R4 PlayMode 13 图、R3→R4 前后对照、资产 A/B/C/D 分级
- `B_V14_R53/` R5.3 Lab 20 图、R5.2/R5.3 对照、setup 验证、材质通道、LOD 运行时、资产清单
- `C_PC_UI/` 1920×1080 / 1600×900 / 2560×1440 / 1280×720 截图与布局、PC UI 指标
- `D_ANDROID_UI/` Android 800×360dp 模拟截图、布局/事件、全部状态指标
- `E_PERFORMANCE/` R4 Player 验证 JSON、逐帧原始 CSV、性能对比与尖峰定位
- `F_BUILD_TESTS/` Windows/Android 构建记录、APK 审计、贴图导入审计、EditMode/PlayMode 测试 XML 与汇总
- `G_PROTECTION_GIT/` 正式工程保护核验、本地 Git 提交与 diffstat
- `H_REPORTS/` 报告副本、修改文件清单、关键资产 SHA-256
