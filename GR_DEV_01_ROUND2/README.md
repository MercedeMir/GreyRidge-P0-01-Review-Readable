# GR-DEV-01 ROUND 2 — 公开审查证据索引

项目：**灰脊战线 Grey Ridge**（Unity 6000.7.0f1）
公开仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
审查分支：`gr-dev-01-round2`
本目录：`GR_DEV_01_ROUND2/`（全部匿名可读，无需任何凭据，无对话附件）

> 本目录是 Round 2 执行结果的原始/可审计副本，**不代替 ChatGPT 独立审查，不签署任何 PASS**。
> 所有截图均来自真实 Unity 渲染（Editor Lab / PlayMode / Windows Player），未使用 AI 修图、后期合成或拼接冒充运行画面。

## 推荐阅读顺序

1. **总报告**：[`GR_DEV_01_ROUND2_REPORT.md`](GR_DEV_01_ROUND2_REPORT.md) — 按执行令第九节格式：工程保护、A/B/C 三轨成果、已知问题、下一轮内容。
2. **文件清单与哈希**：[`MANIFEST.csv`](MANIFEST.csv)（每个文件的相对路径/字节数/SHA-256）与 [`sha256sums.txt`](sha256sums.txt)。
3. **A 轨 V14 Armor Factory R5.1**：[`A_V14_R51/`](A_V14_R51/)
   - [`R51_ASSET_MANIFEST.json`](A_V14_R51/R51_ASSET_MANIFEST.json) — 独立资产清单（Prefab 1 / FBX 3 / LOD JSON 3 / 材质 13 / 贴图 31 + manifest，共 52 文件，含 SHA-256）。
   - [`setup_verification.json`](A_V14_R51/setup_verification.json) — Unity 接入、材质槽映射、PC/Android 贴图平台设置核验。
   - [`lab/`](A_V14_R51/lab/) — Lab 20 张真实渲染（标准 RTS、中距斜俯视、正面/左山墙/附楼/后侧锅炉/屋顶近景、蓝红对比、LOD1/LOD2、中性/阴天光照对照）+ `render_metadata.json`。
   - [`playmode/`](A_V14_R51/playmode/) — 正式 PlayMode 13 张截图及 `round2_capture_play.json`（含 LOD 运行诊断）。
   - [`verdicts/`](A_V14_R51/verdicts/) — A6 LOD2 调查、A7 橙色体块/场景重叠调查、A8 NullReferenceException 调查（完整栈、根因、修复与回归）。
4. **B 轨 PC / Android UI 样板**：[`B_UI/`](B_UI/)
   - [`PC/`](B_UI/PC/) — 8 张 1920×1080 截图 + 7 份 layout dump + 事件日志 + 捕获记录。
   - [`Android/`](B_UI/Android/) — 7 张 1600×720（800×360dp）截图 + 5 份 layout dump + 事件日志 + 捕获记录。
   - [`ui_metrics.md`](B_UI/ui_metrics.md) / [`ui_metrics.json`](B_UI/ui_metrics.json) — 依据运行 layout dump 复算的 GR-A-01 指标（含 PC 核心战区、Android 四态阈值、已知超阈/张力项）。
5. **C 轨 技术验证**：[`C_TECH/`](C_TECH/)
   - [`tests/`](C_TECH/tests/) — 完整 EditMode 370/370、PlayMode 71/71 NUnit XML 与汇总。
   - [`build_pc/`](C_TECH/build_pc/) — Windows PC 构建记录、`runtime_verify/`（Windows Player 实跑验证、6 张 1920×1080 截图、`pc_verify.json`）。
   - [`build_android/`](C_TECH/build_android/) — Android Release APK 构建记录（IL2CPP/ARM64/ASTC，186,226,460 bytes，SHA-256 `44384b1a…fb3f`，0 error / 14 warnings）、`android_verification.md` / `apk_verification_raw.txt`（aapt2/apksigner v2/zipalign 16KB/arm64 库/ASTC 导入器审计/真机 BLOCKED）、构建日志、`adb devices` 检查。
   - [`perf/`](C_TECH/perf/) — Windows Player 四场景性能实测（含不可用指标的如实标注）。
   - [`protection/`](C_TECH/protection/) — 正式工程保护复核（分支/HEAD/37 条状态/917 文件哈希 0 变更）。
6. **复现脚本**：[`SRC/`](SRC/) — UI 指标复算、保护复核、证据组装与 Unity 重试脚本。

## 关键证据直达（raw）

- R5.1 标准 RTS（PlayMode）：`playmode/02_playmode_r51_armor_rts_standard.png`
- R5.1 LOD2 极远：`playmode/11_playmode_r51_lod2_vfar_ortho130.png` & `lab/11_blue_lod2_vfar.png` & `lab/12_blue_lod2_forced_near.png`
- R5.1 左山墙近景：`lab/05_blue_left_gable_closeup.png`
- R5.1 附楼东立面：`playmode/06_playmode_r51_annex_right_closeup.png`
- R5.1 后侧锅炉房：`playmode/07_playmode_r51_rear_boiler_closeup.png`
- R5.1 屋顶设备：`playmode/08_playmode_r51_roof_hvac_closeup.png`
- PC UI 初始战场：`B_UI/PC/pc_01_battle_initial.png`
- PC UI 选中建筑：`B_UI/PC/pc_03_building_selected.png`
- PC UI 生产队列：`B_UI/PC/pc_05_production_queue_active.png`
- Android UI 初始：`B_UI/Android/a_01_initial.png`
- Android UI 单位选中：`B_UI/Android/a_02_unit_selection.png`
- Android UI 生产页：`B_UI/Android/a_04_production_panel.png`
- Windows Player 多建筑实跑：`C_TECH/build_pc/runtime_verify/pc_r2_03_multi_building.png`

## 分支与基线

- 开发 worktree：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`
  - Round1 基线 HEAD：`bf3bf4408ae5305ae3b333c42edfa8251a5e47b1`
  - Round2 本地提交：`6e826fb7559ac675444996f23e02c4a7de9cbe1c`（提交后 dirty 0；未 Push 正式工程）。
- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame`（`wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`）全程未修改、未提交、未 Push/Merge/Rebase；保护复核见 `C_TECH/protection/protection_verification.json`。
- 公开仓库受保护分支 `main`、`gr-dev-01-round1`、`gr-a-01` 未改动；Round 2 仅新增 `gr-dev-01-round2` 分支。

## 已知限制（先看，避免误读）

- **Android APK 已构建但真机 BLOCKED**：APK 构建成功（Release/IL2CPP/ARM64/ASTC，v2 签名、16KB 页对齐通过，但签名是 Unity 默认 Debug Keystore，仅开发 QA），`adb devices` 无设备，未进行真机安装/启动/触控/安全区/字号缩放/长时疲劳/性能验收；Android UI 为 Unity Editor PlayMode（1600×720px = 800×360dp）模拟指针验证，不是真机证据。Android 构建有 14 条 warning（既有 C# 警告、UAC0009/UAC1001、URP Terrain/Lit subshader 剔除），无 error。
- **Windows Player 性能**中 `cpuFrameTimeMs`、`gpuFrameTimeMs`、`textureMemoryBytes` 为 `-1`（非 Development Mono Player 中对应 Profiler 接口不可用），未伪造。
- **Android 瞬时 toast** 在 A1/A2/A3/A2-P 稳态达标基础上含 toast 峰值略超阈值；小地图折叠键（56×56dp）为规范预算外实测存在控件；详见 `B_UI/ui_metrics.md`。
- **R5.1 仍为候选资产**：结构与材质为独立返工版本，但是否达到美术 PASS 由独立审查判定；总体画面明暗/材质与写实军事工业标准的差距请在截图中直接核验。
- **UI 启用方式**：PC 端 uGUI 当前通过 `-p1ugui` 启动参数启用，旧 IMGUI 保留；Android 运行时默认进入 uGUI 布局。UI 样板通过与否由独立审查判定。