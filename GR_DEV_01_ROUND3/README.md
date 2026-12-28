# GR-DEV-01 ROUND 3 — 公开审查证据索引

项目：**灰脊战线 Grey Ridge**（Unity 6000.7.0f1）
公开仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
审查分支：`gr-dev-01-round3`
本目录：`GR_DEV_01_ROUND3/`（匿名可读，无需凭据；不通过对话附件交付）

> 本目录是 Round 3 执行结果的原始/可审计副本，**不代替 ChatGPT 独立审查，不签署任何 PASS**。
> 所有截图均来自真实 Unity 渲染（Editor Lab / PlayMode / Windows Development Player），未使用 AI 修图、后期合成或拼接冒充运行画面。
> 历史命名保留但内容为 Round 3：`playmode/*.png` 文件名仍为 `playmode_r51_*`、捕获 JSON 仍为 `round2_capture_*.json`、Windows Player 截图仍为 `pc_r2_*`，均指本轮 **R5.2 与默认 uGUI**。

## 推荐阅读顺序

1. **总报告**：[`GR_DEV_01_ROUND3_REPORT.md`](GR_DEV_01_ROUND3_REPORT.md) — 按执行令第十一节结构：总体状态、工程保护、R5.2 实际资产、视觉变化、LOD 实际数据、PC UI、Android UI、性能采集、自动化测试、Windows 构建、Android 构建及 BLOCKED、公开证据链接、已知缺陷、下一轮任务。
2. **机器可读索引与哈希**：[`PUBLIC_INDEX.json`](PUBLIC_INDEX.json)、[`MANIFEST.csv`](MANIFEST.csv)（相对路径/字节数/SHA-256）、[`sha256sums.txt`](sha256sums.txt)。
3. **A 轨 V14 Armor Factory R5.2**：[`A_V14_R52/`](A_V14_R52/)
   - [`R52_ASSET_MANIFEST.json`](A_V14_R52/R52_ASSET_MANIFEST.json) — Prefab 1 / FBX 3 / LOD JSON 3 / 材质 14 / 贴图 34 / Blender 脚本与贴图 manifest，全部含 SHA-256 与字节数。
   - [`setup_verification.json`](A_V14_R52/setup_verification.json) — Unity 接入、LOD `prefab_lods [0.14,0.065,0.01]`、Collider、14 材质 URP/Lit 参数、34 贴图 PC BC7 / Android ASTC_4x4 导入设置、Mask 通道校验。
   - [`LOD_ACTUAL.md`](A_V14_R52/LOD_ACTUAL.md) / [`lod_actual_verification.json`](A_V14_R52/lod_actual_verification.json) — Prefab YAML 原文 + setup 回读 + Lab 20 机位 + PlayMode 运行时 `activeLodByRenderDiff` / `isVisibleAfterRender` / 三角数，统一解决 Round 2 的阈值口径矛盾。
   - [`PBR_MATERIALS.md`](A_V14_R52/PBR_MATERIALS.md) — 14 个材质使用的贴图、Mask 通道约定与粗糙度/金属度分工。
   - [`NEIGHBOR_GEOMETRY_A6.md`](A_V14_R52/NEIGHBOR_GEOMETRY_A6.md) — 邻近大型灰/橙褐色块来源、Prefab/场景位置/功能/重叠调查与结构化集装箱替换方案。
   - [`lab/`](A_V14_R52/lab/) — 20 张 1600×900 真实 Unity Lab 渲染（`01`–`20`，含蓝红双方、标准 RTS、中距/近景、LOD1/LOD2/强制 LOD2、中性光与阴天光照）+ `render_metadata.json`（相机、相对高度、LOD 隔离 MAD、sha256）。
   - [`playmode/`](A_V14_R52/playmode/) — 正式 PlayMode 13 张截图 + `round2_capture_play.json`（env_obstacles、old_capture_spots_check、placed、production_probe、scale、lod_diagnostics）。
4. **B 轨 PC 默认 uGUI 与多分辨率**：[`B_UI/`](B_UI/)
   - [`PC/1920x1080/`](B_UI/PC/1920x1080/)、[`PC/1600x900/`](B_UI/PC/1600x900/)、[`PC/2560x1440/`](B_UI/PC/2560x1440/)、[`PC/1280x720/`](B_UI/PC/1280x720/) — 每套 8 张状态 PNG（初始、选单位、选建筑、生产面板、生产队列+Toast、放置、已放置蓝图、科技）+ 8 份 layout JSON + events JSONL + 捕获记录。
   - [`Android/`](B_UI/Android/) — 7 张 1600×720px（800×360dp）截图 + 7 份 layout dump（含 `queue_toast` / `after_cancel_toast` 瞬时态）+ events + 捕获记录。
   - [`ui_metrics.md`](B_UI/ui_metrics.md) / [`ui_metrics.json`](B_UI/ui_metrics.json) — 由真实 layout dump 复算的 GR-A-01 指标（PC 四分辨率 + Android 含 Toast 与稳态逐状态）。
   - [`UI_NOTES.md`](B_UI/UI_NOTES.md) — 默认启用/回退、图标集 12+8 键、Toast 压缩参数、小地图折叠键 56×56dp 规范归属与 `GR_A_01_PC_ANDROID_UI_SPEC.md` §4.1 更新记录。
5. **C 轨 技术、构建与性能**：[`C_TECH/`](C_TECH/)
   - [`tests/`](C_TECH/tests/) — 最终 EditMode 382/382、PlayMode 71/71 NUnit XML 与 `test_summary.json`。
   - [`build_pc/`](C_TECH/build_pc/) — `pc_build_record.json`、`runtime_verify/`（`r3_pc_verify.json`、`r3_pc_verify.log`、6 张 1920×1080 实跑截图 `pc_r2_01`…`pc_r2_06`）。
   - [`build_android/`](C_TECH/build_android/) — `android_build_record.json`、`r52_texture_importer_audit.json`、`android_apk_audit.json`、`android_apk_audit_raw.txt`、`android_verification.md`。
   - [`perf/pc_perf.md`](C_TECH/perf/pc_perf.md) — 5 场景（含 20s 持续战斗）性能表与逐指标数据来源。
   - [`protection/protection_verification.json`](C_TECH/protection/protection_verification.json) — 正式工程保护复核（37 status / 917 文件哈希 / 0 mismatch）。
6. **复现与源码快照**：[`SRC/`](SRC/) — 指标复算、保护核验、Android 审计脚本、Unity 批处理重试脚本及本轮关键新增源码。

## 关键证据直达（raw）

- R5.2 标准 RTS 蓝红对比（Lab）：`A_V14_R52/lab/15_blue_red_rts_comparison.png`
- R5.2 标准 RTS（PlayMode）：`A_V14_R52/playmode/02_playmode_r51_armor_rts_standard.png`
- R5.2 中性光正面 / 后侧阴影：`A_V14_R52/lab/13_blue_neutral_front.png`、`A_V14_R52/lab/14_blue_neutral_rear_shadow.png`
- R5.2 正立面 / 附楼东侧 / 后侧锅炉 / 屋顶：`A_V14_R52/lab/04_blue_front_closeup.png`、`06_blue_annex_right_closeup.png`、`07_blue_rear_boiler_closeup.png`、`08_blue_roof_hvac_closeup.png`
- R5.2 LOD1 / LOD2 实测机位：`A_V14_R52/playmode/10_playmode_r51_lod1_far_ortho64.png`、`11_playmode_r51_lod2_vfar_ortho130.png`
- 结构化集装箱（A6）：`A_V14_R52/playmode/06_playmode_r51_annex_right_closeup.png`、`01_playmode_r51_blue_cluster_overview.png`
- PC 默认 uGUI 初始 / 选建筑 / 生产队列 / 科技：`B_UI/PC/1920x1080/pc_01_battle_initial.png`、`pc_03_building_selected.png`、`pc_05_production_queue_active.png`、`pc_08_tech_panel.png`
- PC 四分辨率对照：`B_UI/PC/1280x720/pc_01_battle_initial.png`、`B_UI/PC/1600x900/pc_01_battle_initial.png`、`B_UI/PC/2560x1440/pc_01_battle_initial.png`
- Android 初始 / 选单位+紧凑 Toast / 生产页 / 取消后 Toast：`B_UI/Android/a_01_initial.png`、`a_02_unit_selection.png`、`a_04_production_panel.png`、`a_07_touch_after_placement_cancel.png`
- Windows Player 实跑（默认 uGUI + R5.2）：`C_TECH/build_pc/runtime_verify/pc_r2_03_multi_building.png`、`pc_r2_02_battle_initial.png`

## 分支与基线

- 隔离开发 worktree：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`
  - Round 1 基线：`bf3bf4408ae5305ae3b333c42edfa8251a5e47b1`
  - Round 2 基线：`6e826fb7559ac675444996f23e02c4a7de9cbe1c`
  - **Round 3 本地提交：`0d55cfd4a901df5841d10651b534270f9a481cd1`**（提交后 dirty=0；未 Push / Merge / Rebase 正式工程）
- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame`（`wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`）全程未修改；37 条工作区 status 与基线一致，917 个基线文件哈希 0 变更。
- 公开仓库既有受保护分支 `main`、`gr-a-01`、`gr-dev-01-round1`、`gr-dev-01-round2` 未改动；Round 3 仅新增 `gr-dev-01-round3`。

## 已知限制（先看，避免误读）

- **Android 真机 BLOCKED**：`adb devices` 为空；APK 虽构建成功（Release 配置 / IL2CPP / ARM64 / OpenGLES3+Vulkan / ASTC），但仅用 Unity 默认 Android Debug 证书（v2 签名）签开发 QA 包，**不是正式商店交付包**；未做任何真机安装/启动/触控/安全区/性能/画面验证。Android UI 证据是 Editor PlayMode 1600×720px（800×360dp）模拟交互。
- **Android 构建记录字段说明**：`android_build_record.json` 的 `androidBuildSubtarget` 显示 `Generic`，因为脚本在 `BuildPipeline.BuildPlayer` 返回后才读取该属性（Unity 已重置）；构建起始日志 `ANDROID_BUILD_START ... subtarget=ASTC`、34 张 R5.2 贴图导入器审计（全部 ASTC_4x4 override）及 APK 数据块 ASTC mip 链字节指纹共同证明实际使用 ASTC。详见 `C_TECH/build_android/android_verification.md`。
- **URP Terrain/Lit Shader 警告**：Android 构建日志出现未使用 URP Terrain/Lit 着色器被剔除的警告；工程内 0 引用，判断不影响自定义 MeshRenderer 地形，但无真机无法最终确认。
- **性能边界**：为 Windows Development Player（Mono2x/D3D11，Quadro K4100M，1920×1080）单机结果，5 场景含 20s 持续战斗；非 Release 包、非低端机、非 Android；`production` 与 `sustained_combat` 存在瞬时帧尖峰（389.6ms / 234.3ms），均如实记录，不做估算替换。
- **R5.2 仍为候选资产**：中性光下阴影冷蓝明显减弱、材质差异与结构细节改善；但正式游戏光照下蓝方阴影面仍偏冷、整体仍偏硬朗风格化，是否达到美术 PASS 由独立审查判定；未扩散到其他建筑。
- **UI 通过与否由独立审查判定**：PC 四分辨率与 Android 全状态包括 Toast 均已达到 GR-A-01 指标上限；Android 仅为 Editor 模拟。
- **历史文件名**：见上方“历史命名保留但内容为 Round 3”说明。