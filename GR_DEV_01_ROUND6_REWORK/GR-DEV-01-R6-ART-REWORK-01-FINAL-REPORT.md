# GR-DEV-01-R6-ART-REWORK-01 FINAL REPORT

**任务编号**: `GR-DEV-01-R6-ART-REWORK-01`  
**任务名称**: Round 6 写实军事美术专项返工  
**执行主体**: Doubao Work MainAgent（唯一执行节点，未创建或调用任何子智能体）  
**报告生成时间 (UTC)**: 2026-12-30T05:13:46Z  
**最终状态**: **PARTIAL**（八项美术质量与整体视觉统一性仍等待 ChatGPT 独立审图；本任务完成不等于 Round 6 整体 PASS，不启动 R7）

- 公开任务目录（GitHub）: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK
- 公开 Raw 基址: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/`
- 追加提交基线（发布前公开 HEAD）: `1f962d079f45412f1dda9a163d555df7a6466edd`（历史保留，不改 Round 1–5、不改 main、不重写历史）
- 本次发布方式: 仅向 `gr-dev-01-round6` 追加新提交（发布后 HEAD 与匿名回读结果见本报告末尾及 `PROTECTION/`、`PUBLIC_INDEX.json`）
- DEV01 本地提交: `aea4c6f8ad244b128f8af1926dfb13880f7d4c8b`（分支 `dev/gr-dev-01-production`，未 push/merge/rebase）
- 正式工程保护结果: `PASS`（见第 11 节）

---

## 1. 任务完成情况

| 工作项 | 状态 | 证据 |
|---|---|---|
| P0 统一场景视觉标准/光照基准 | 已执行并取证 | `SCREENSHOTS/rework_capture_manifest.json`、`SCREENSHOTS/A_rts_top_fixed_bench.png`、`B_rts_oblique_fixed_bench.png` |
| P1 地表 V8.1 / 植被 / 岩石返工 | 已实现并重截 | `SCREENSHOTS/C1_ground_v81_close.png`、`C2_ground_v81_mid.png`、`C7_rocks_close.png`、`C8`–`C11` 植被；DEV01 提交 `aea4c6f8ad244b128f8af1926dfb13880f7d4c8b` |
| P2 民房 / 废墟返工 | 已实现并重截（仍待独立审图） | `SCREENSHOTS/C3`–`C6`；`R6_House`、`R6_Ruin` |
| P3 V14 装甲工厂重制 | 已完成整体重制并重截（仍待独立审图） | `SCREENSHOTS/G1_v14_front.png`、`G2_v14_side.png`、`G3_v14_rts.png`；`P1R6R53Refine.cs` |
| P4 统一整合与最终视觉取证 | 已用同一场景/光照输出 21 张真实 Unity 画面；独立审查未完成 | `SCREENSHOTS/` 21 张 1920×1080 PNG + 21 份独立 JPEG 预览 + 21 份 Base64 通道 |
| EditMode 测试 | **399/399 PASS**（StandaloneWindows64） | `TESTS/editmode_results_PASS_399of399.xml`、`TESTS/LOGS/editmode_win.log` |
| PlayMode 测试 | 第 5 次完成 **74/74 PASS**；前 3 次挂起、第 4 次 73/74；历史挂起根因未闭环，稳定性 **PARTIAL** | `TESTS/playmode_results_PASS_74of74.xml`、`TESTS/playmode_results_attempt4_73of74.xml`、`TESTS/LOGS/playmode_run4.log`、`playmode_run5.log`、`HANG_ATTEMPTS_EXCERPT.md` |
| Windows 构建 | **Succeeded**（197 files / 797,053,473 bytes on disk / 1122.4 s / 0 errors / 24 warnings） | `BUILD/pc_build_record.json`、`BUILD/BUILD_VERIFICATION.json`、`BUILD/BUILD_REPORT.md`、`BUILD/r6rw_build_pc3.log` |
| 性能复测 | **未执行**（禁止自动 GUI；旧 52.10 ms 超标记录保留） | `PERFORMANCE/PERFORMANCE_NOTES.md` |
| Android 复查 | **未执行**（Android Shader Unsupported、Android UI 无真机验证均保持原记录） | `ANDROID_STATUS.md` |
| 公开证据发布 + 匿名回读 | **PASS**（匿名 tree blob 校验 92/92；63/63 关键/预览文件匿名校验通过；21/21 Base64 全部 Raw HTTP 200 解码 JPEG 一致；Tree 计数/字节一致） | `PUBLISH_AND_READBACK.json` |
| 正式工程保护复核 | **PASS**（917/917 无缺失、0 不一致、分支/HEAD 未变） | `PROTECTION/protection_verification.json` |

### 1.1 与前置证据修复任务的关系

前置任务 `GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-AND-EVIDENCE-RECONCILIATION` 的修复已存在于公开分支历史提交 `ee5db36213e719a4189867e5c1cbf870ade718ad` 与 `1f962d079f45412f1dda9a163d555df7a6466edd` 中（PlayMode NUnit 汇总修复、Manifest/Public Index 统计口径修复、旧十张原图的独立 JPEG/Base64 预览通道及 C3 匿名回读），本次追加提交不修改这些历史证据。本轮新建的是 `GR_DEV_01_ROUND6_REWORK/` 独立任务目录，并为其 21 张新画面建立同等级独立 JPEG + Base64 Raw 通道。

---

## 2. 实际返工范围（重做 / 精修 / 替换的资产与文件）

### 2.1 真正重做（rebuilt / rewritten）

- **V14 装甲工厂（`P1R6R53Refine.cs` 整体重写）**：9 个材质组、14,744 三角形；压型钢板厂房 + 砖勒脚 + 立缝双坡金属屋面（每 0.42 m 立缝）+ 4 格锯齿采光天窗 + 2 扇推拉钢门（波纹板/斜撑/滚轮/检修门/警示条/混凝土过梁）+ 左侧门廊（混凝土柱/雨棚/拉杆/双开钢门/台阶）+ 10 组工业钢窗 + 电控柜与线管 + 后部锅炉附房 + 收分砖烟囱（12 段到顶约 6.9–7.0 m，钢箍/压顶/清灰门）+ 水平储气罐（混凝土鞍座/阀门/管）+ 右侧墙三管管廊 + 带护笼外挂钢梯 + 左侧悬挑披屋。Attach 时禁用旧 `LODGroup` 与旧 `Renderer`（不销毁对象），保留节点/碰撞/Prefab 接口，幂等。
- **地表 V8.1 材质体系**：新增 `Assets/GreyRidge/Art/Shaders/GRGroundV81.shader` 与 `Tex_R6Rework_*` 51 个新贴图资源（含 `.meta` 共 102 个文件：Soil/Grass/Gravel/Road/GroundMacro/GroundSplat 等），重做地表混合、粗糙度与法线细节；保留地形网格、高度数据与地图边界。

### 2.2 精修（refined）

- **植被**：`P1Round6Art.cs` 中阔叶树、针叶树、枯树、灌木（`R6_Broadleaf` / `R6_Conifer` / `R6_DeadTree` / `R6_ShrubCluster`）材质与网格精修；全图 76 棵树、285 灌木、420 草丛；真实地图与展示场景统一替换。
- **岩石**：`R6_Rocks` 16,000 三角形，重做自然岩块/伴石/碎石的形态与材质细节。
- **民房**：`R6_House`（10 renderers，21,194 triangles）瓦屋面、石角、灰泥墙、门窗、木门廊材质与结构精修；地图内 `houses_rework=6`。
- **废墟**：`R6_Ruin`（9 renderers，19,380 triangles）灰泥墙提暗、左山墙/断墙顶修整、砖带频率、焦木梁、暗色瓦砾灰泥碎块；地图内 `ruins_rework=4`。

### 2.3 被替换的旧资产

- 展示场景与真实 RTS 地图中的旧版民房（Warm-up/旧村屋）与旧版废墟被 `R6_House` / `R6_Ruin` 替换（日志 `[R6_MAP] houses_rework=6`、`[R6_MAP] ruins_rework=4`、`[P1Art] R5_RUINS rework=1 sites=4`）。
- V14 旧叠加层 `P1R53R5Detail` 与旧 `M_Bld*` Renderer 被禁用（对象保留），由 `R63_R6Structure` 新厂房替代渲染。
- **未重做的旧资产（明确保留、不冒充完成）**：基地旧蓝圆顶研究楼、旧集装箱、旧基地建筑群（蓝/红基地大片旧建筑）、部分旧邻建仍以旧美术存在，并在 G1–G3、A_rts_top、E1/E2 等截图中可见——这是整体视觉统一性仍为 PARTIAL 的重要原因之一。

### 2.4 每项实际修改的文件

DEV01 本地提交 `aea4c6f8ad244b128f8af1926dfb13880f7d4c8b` 共修改 113 个文件（+9261 / -602 行），完整逐文件清单与增删行见 `PROTECTION/DEV01_GIT_COMMIT.json`。按类别：

- 运行时代码：`Assets/_Project/Scripts/Runtime/P1/P1R6R53Refine.cs`（V14 全重写）、`P1Round6Art.cs`（地表 V8.1/植被/岩石/民房/废墟/地图替换）、`P1BattlefieldArt.cs`、`P1BattlefieldMap.cs`、`P1PostFx.cs`。
- 编辑期/取证：`Assets/Editor/VisualProduction/GRDev01Round6Import.cs`、`GRDev01R6ReworkCapture.cs`（+ `.meta`）。
- 着色器与贴图：`Assets/GreyRidge/Art/Shaders/GRGroundV81.shader`（+ `.meta`）、`Assets/GreyRidge/Art/Resources/P1Battlefield/Tex_R6Rework_*`（51 个资源 + 51 个 `.meta`）。
- 设置：`Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`（URP 导入自动追加 shader ref rid，见 DEV01 提交）。
- Unity 测试临时文件 `Assets/InitTestScene*.unity(.meta)` 已删除且未提交。
- 公开证据（本任务目录）新增：21 PNG、21 JPEG 预览、21 Base64 文本、预览清单、测试 XML/日志/摘要、构建记录/日志/文件哈希、保护核验、DEV01 提交记录、性能/Android 说明、本报告及索引/哈希文件；未修改历史 `GR_DEV_01_ROUND6/` 下任何文件。

---

## 3. 统一渲染标准（固定视觉基准场景）

全部截图取自同一 Unity 6000.7.0f1 固定视觉基准场景 `Assets/_Project/Scenes/01_GreyboxBattle.unity`，使用同一套光照、相机基准与后处理（`SCREENSHOTS/rework_capture_manifest.json`）：

- PC Pipeline: `PC_RPAsset`；HDR=True；MSAA=4；Shadows=All；Shadow Distance=72；Cascades=4
- Sun Euler=(43.0, 324.0, 0.0)；Sun Intensity=1.36；Shadow Strength=0.74
- Ambient=RGBA(0.550, 0.565, 0.560, 1.000)；PostFx=installed（未逐图调色/后期伪装）
- 展示场景核心对象：49 renderers / 81,252 triangles（`R6_House`、`R6_Ruin`、`R6_Rocks`、`R6_Broadleaf`、`R6_Conifer`、`R6_DeadTree`、`R6_ShrubCluster`、`R6_PathStone_*`）
- 场景/战场日志（cap9）：`TREES_REWORK trees=76 renderers=5 tris=404130 mode=merged_pbr_rework`；`BATTLEFIELD_ART renderers=154 trees=76 windExcludedRenderers=0 ruins=4 rocks=64 craters=0 terrain=baked splat=bakedV2 groundPbr=cc0_3layer bushes=285 tufts=420 props=33`；`R63_R6Structure attached groups=9 tris=14744 layout=corrugated_industrial_hall+sawtooth_roof+sliding_door+boiler_chimney+pipe_gallery+lean_to (R6-ART-REWORK-01)`。

---

## 4. 五种观察距离的真实画面与真实游戏地图效果

全部为 Unity 真实渲染 PNG（1920×1080），原始文件保持字节不变；JPEG 预览只做等比例缩放至 960×540、quality 85，不裁切、不加水印/文字/装饰、不拼图。文件清单与哈希见 `SCREENSHOTS/rework_capture_manifest.json`、`REVIEW_ACCESS/PREVIEW_MANIFEST.json` 及第 6–8 节。

| 类别 | 覆盖内容 | 文件 |
|---|---|---|
| A. RTS 标准俯视图 | 固定展示区地表/植被/岩石/民房/废墟/道路整体 | `A_rts_top_fixed_bench.png` |
| B. RTS 斜俯视图 | 斜俯视整体融合 | `B_rts_oblique_fixed_bench.png` |
| C. 近距离资产观察图（11 张） | 地表 V8.1 近/中景、民房正面/墙角、废墟正面/斜视、岩石、阔叶/针叶/枯树/灌木 | `C1_ground_v81_close.png`、`C2_ground_v81_mid.png`、`C3_house_front_close.png`、`C4_house_corner_close.png`、`C5_ruin_front_close.png`、`C6_ruin_oblique.png`、`C7_rocks_close.png`、`C8_broadleaf_close.png`、`C9_conifer_close.png`、`C10_dead_tree_close.png`、`C11_shrub_close.png` |
| D. 中距离环境融合图 | 展示区中景/斜俯视 | `D1_environment_mid.png`、`D2_environment_oblique.png` |
| E. 完整战场远景图 | 全地图俯视与远斜视 | `E1_battlefield_full_rts.png`、`E2_battlefield_far_oblique.png` |
| F. 真实 RTS 地图运行画面 | 真实地图展示区 HUD 运行画面 | `F1_real_map_showcase_hud.png` |
| G. V14 装甲工厂 | 正面、侧面、RTS 俯视 | `G1_v14_front.png`、`G2_v14_side.png`、`G3_v14_rts.png` |

截图日志关键行（`r6rw_cap9.log`）：`MANIFEST_WRITTEN shots=21 lighting=pcPipeline=PC_RPAsset ... sunEuler=(43.0,324.0,0.0) sunIntensity=1.36 shadowStrength=0.74 ambient=RGBA(0.550,0.565,0.560,1.000) postFx=installed`；`EXIT ok=True shots=21`。内部自查可读出的仍存问题：G1–G3 周边旧基地邻建（蓝圆顶研究楼、旧集装箱等）仍旧；废墟断墙/瓦砾仍偏板状块面；岩石形态仍偏圆润层状；A/E 俯视下基地旧建筑群及部分区域地表仍偏平绿。以上仅作为未解决问题如实列出，**不构成美术验收结论**。

---

## 5. 性能变化

- **本轮未重新运行运行时性能基准**：任务禁止自动操作用户电脑/GUI，旧 `round6_perf_run.ps1` 会全屏启动构建产物，因此未执行；不编造新帧时间数据。
- 历史 **Windows Combat 52.10 ms 超标记录保留，不自动 PASS**（引用公开 Round 6 原 `I_PERFORMANCE/` 证据）。
- 本轮可核验的静态渲染统计见 `PERFORMANCE/PERFORMANCE_NOTES.md`（展示场景 49 renderers/81,252 tris；战场 154 renderers/76 trees/285 bushes/420 tufts/33 props/4 ruins/64 rocks；V14 9 组/14,744 tris）。新地表 shader/贴图、植被与 V14 重建的实际运行时性能影响仍待后续授权实测。

---

## 6. 测试结果

### 6.1 EditMode 基线

- **399/399 PASSED / 0 Failed / 0 Skipped**，duration 23.954 s，start `2026-12-30 03:53:52Z`，end `2026-12-30 03:54:16Z`。
- 命令带 `-buildTarget StandaloneWindows64`；输出 `TESTS/editmode_results_PASS_399of399.xml`，日志 `TESTS/LOGS/editmode_win.log`。
- 首次未带 `-buildTarget` 的运行曾出现 397/399：`R51_Textures_31Pngs_AllImported_PowerOfTwo_And_NormalMaps` 与 `R52_Textures_34Pngs_AllPowerOfTwo_WithValidGalvSet` 两个旧贴图尺寸测试因 Android 平台纹理 override 导致尺寸非二次幂；切换 Windows 目标后通过，未修改这两个旧资产。

### 6.2 PlayMode（真实 Unity NUnit XML）

| 尝试 | 结果 | 说明 |
|---|---|---|
| 1 | 挂起，无 XML，终止 | 主日志止于 AssetImportWorker 连接超时/反复启动 `AssetImportWorkerHW*`（13 分钟无 XML） |
| 2 | 挂起，无 XML，终止 | 同类 AssetImportWorker 连接超时/UDS 类异常 |
| 3 | 挂起，无 XML，终止 | 同类异常 |
| 4 | 73/74（1 failed），304.772 s | `R5_LoadWarmup_Completes_With_TankVisuals_And_FxPool_Items` 15.907 s 超时（P1R5Warmup 必须在加载阶段完成）；XML `TESTS/playmode_results_attempt4_73of74.xml`，日志 `TESTS/LOGS/playmode_run4.log` |
| 5 | **74/74 PASSED / 0 Failed / 0 Skipped**，270.601 s | start `2026-12-30 04:30:29Z`，end `2026-12-30 04:34:59Z`；XML `TESTS/playmode_results_PASS_74of74.xml`，日志 `TESTS/LOGS/playmode_run5.log`；XML 写出后编辑器进程仍滞留，证据保存后终止 |

- **不宣称历史挂起根因已解决**：三次挂起与第 4 次暖机超时证明 PlayMode/AssetImportWorker UDS 稳定性问题未闭环；稳定性总判定保持 **PARTIAL**。
- 历史 Round 6 PlayMode 3 份 74/74 XML、历史挂起调查记录及前置修复后的 `J_PLAYMODESTABILITY/stability_summary.json` 原样保留于 `GR_DEV_01_ROUND6/`。

### 6.3 Windows 构建与资源引用

- Windows StandaloneWindows64 构建 **Succeeded**：Unity 6000.7.0f1，Mono2x，Direct3D11，Release non-Development，1122.4 s，0 errors / 24 warnings，197 files / 797,053,473 bytes（含记录 JSON 1 byte 差），exe 575,488 bytes SHA-256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`；详见 `BUILD/`。
- 资源引用/材质/Shader 检查通过 EditMode 399 项旧+新测试验证（包含既有 V14 R5.1/R5.2 贴图与 prefab 接口测试；V14 禁用旧 Renderer 而不销毁节点/碰撞，旧测试保持通过）。Android 未复查，原有 Unsupported 记录保留。

---

## 7. 十张原图与预览的对应关系、哈希及 Base64 URL

> 下表的“原始 SHA-256”是 1920×1080 PNG 原始字节哈希（与 Unity 捕获清单一致）；“预览 SHA-256”是 960×540 JPEG (quality 85) 字节哈希；“Base64 文件”是单行 ASCII Base64 文本，解码后与预览 JPEG 逐字节相同（SHA-256 见 `REVIEW_ACCESS/PREVIEW_MANIFEST.json` 的 `base64Sha256`）。本任务共 21 张，逐张独立预览；前置任务的旧十张原图通道仍保留在 `GR_DEV_01_ROUND6/REVIEW_ACCESS/`，未修改。

| # | 画面 | 原始 PNG 路径 | 原始 SHA-256 | JPEG 预览路径 | 预览 SHA-256 | Base64 文件路径 | Base64 公开 Raw URL |
|---|---|---|---|---|---|---|---|
| 1 | `A_rts_top_fixed_bench` | `SCREENSHOTS/A_rts_top_fixed_bench.png` | `800c39080528f9845127fc62076e6ba435cb92618dded996d393d9fb22571ade` | `REVIEW_ACCESS/previews_jpeg/A_rts_top_fixed_bench_960x540.jpg` | `e436d042c26616f7a922b78104a2f7ecdbfd33a1672e314412e89fa12a39a688` | `REVIEW_ACCESS/previews_base64/A_rts_top_fixed_bench_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/A_rts_top_fixed_bench_960x540.jpg.b64.txt |
| 2 | `B_rts_oblique_fixed_bench` | `SCREENSHOTS/B_rts_oblique_fixed_bench.png` | `bd8bea307bda8394aa856afd73db3bc92a8813202f52feac62c0e60e244a19cf` | `REVIEW_ACCESS/previews_jpeg/B_rts_oblique_fixed_bench_960x540.jpg` | `df268a6aa6eaa6c6f2f90d7f6f51f0bf74e75d03674c48409b63297f6111667e` | `REVIEW_ACCESS/previews_base64/B_rts_oblique_fixed_bench_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/B_rts_oblique_fixed_bench_960x540.jpg.b64.txt |
| 3 | `C1_ground_v81_close` | `SCREENSHOTS/C1_ground_v81_close.png` | `40639bffac35baabeeca3aca442178a0ee33a60de3a069fab5e3e1c6c3766480` | `REVIEW_ACCESS/previews_jpeg/C1_ground_v81_close_960x540.jpg` | `9d98a3d61ee0153afb2ba18690d0948abdf8029f7d2e91fb96a3163dd54f7955` | `REVIEW_ACCESS/previews_base64/C1_ground_v81_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C1_ground_v81_close_960x540.jpg.b64.txt |
| 4 | `C2_ground_v81_mid` | `SCREENSHOTS/C2_ground_v81_mid.png` | `c7d757ababee16e513d0261d1851ce3551e2fa855f92233c0badaeecfa34c6d8` | `REVIEW_ACCESS/previews_jpeg/C2_ground_v81_mid_960x540.jpg` | `db452394c5cbef5f595352006914b5686ba211d891e59c92b1aa1228031bb0fb` | `REVIEW_ACCESS/previews_base64/C2_ground_v81_mid_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C2_ground_v81_mid_960x540.jpg.b64.txt |
| 5 | `C3_house_front_close` | `SCREENSHOTS/C3_house_front_close.png` | `22ee47ec88c3380a0eb7cde1ba610fc37d549fefa47d5f12e401a3b1cdc5bd4a` | `REVIEW_ACCESS/previews_jpeg/C3_house_front_close_960x540.jpg` | `57d67023c9907754c43c46e0d7e0bb1a965b7783359f71c71e57e437953d4469` | `REVIEW_ACCESS/previews_base64/C3_house_front_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C3_house_front_close_960x540.jpg.b64.txt |
| 6 | `C4_house_corner_close` | `SCREENSHOTS/C4_house_corner_close.png` | `bbc7009bfec7fcb4f7947510325e2c04f55c6ef1b5b85384dd757f562d1b8dbf` | `REVIEW_ACCESS/previews_jpeg/C4_house_corner_close_960x540.jpg` | `fcbc1d9a420e049eac2bbc36326fbfc500cb4be65e0a3790a54db682fb97d69b` | `REVIEW_ACCESS/previews_base64/C4_house_corner_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C4_house_corner_close_960x540.jpg.b64.txt |
| 7 | `C5_ruin_front_close` | `SCREENSHOTS/C5_ruin_front_close.png` | `294bc22374a51e805eeb6c836734ebbc73b19875c33bd0c05f73d4a1ec524d2d` | `REVIEW_ACCESS/previews_jpeg/C5_ruin_front_close_960x540.jpg` | `373f7769f066c0528e68ab8b04343ca24e88cf6a521f4ed9761f07859315b76d` | `REVIEW_ACCESS/previews_base64/C5_ruin_front_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C5_ruin_front_close_960x540.jpg.b64.txt |
| 8 | `C6_ruin_oblique` | `SCREENSHOTS/C6_ruin_oblique.png` | `2e53ca3f46bf67f129d5386f33de8613f7a665de1761334a287f0f0332d2a159` | `REVIEW_ACCESS/previews_jpeg/C6_ruin_oblique_960x540.jpg` | `2708a92c1dbccce83ac9af73dcfa2e0af509e2d4e0a552b2e460cc8b8b7db90b` | `REVIEW_ACCESS/previews_base64/C6_ruin_oblique_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C6_ruin_oblique_960x540.jpg.b64.txt |
| 9 | `C7_rocks_close` | `SCREENSHOTS/C7_rocks_close.png` | `16c89e991f6ad5c252d0a0691cea001889d9b353a1830cb27e1ae5f86a51e27c` | `REVIEW_ACCESS/previews_jpeg/C7_rocks_close_960x540.jpg` | `f720541cf742102f49d5105d3c826794fa0464006a5d4adaecfe408dcb095e35` | `REVIEW_ACCESS/previews_base64/C7_rocks_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C7_rocks_close_960x540.jpg.b64.txt |
| 10 | `C8_broadleaf_close` | `SCREENSHOTS/C8_broadleaf_close.png` | `f05c30b04781c6ee270fb13f447fc1dffa63e2f010f1b6b4588123b72c31ca1b` | `REVIEW_ACCESS/previews_jpeg/C8_broadleaf_close_960x540.jpg` | `afcc348fb2409d69dd7e93052706744388c6b4a296b10662cda67c992fd84b85` | `REVIEW_ACCESS/previews_base64/C8_broadleaf_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C8_broadleaf_close_960x540.jpg.b64.txt |
| 11 | `C9_conifer_close` | `SCREENSHOTS/C9_conifer_close.png` | `864a2f9e284685b1e5b2cc67069aa03f8831a401bb1c4288c686cba9da3c4426` | `REVIEW_ACCESS/previews_jpeg/C9_conifer_close_960x540.jpg` | `fac6a32d1d2853ca08eb2dc0c87cb5f9be422223f6cd3844fef9299216b0e079` | `REVIEW_ACCESS/previews_base64/C9_conifer_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C9_conifer_close_960x540.jpg.b64.txt |
| 12 | `C10_dead_tree_close` | `SCREENSHOTS/C10_dead_tree_close.png` | `feb8e6e97f066ab57b118068981ca701ba4ee1fd080abf71c0827462a60d8f7f` | `REVIEW_ACCESS/previews_jpeg/C10_dead_tree_close_960x540.jpg` | `f5d96e86b86aa011ca3955aeac9af7f09ffbc97fbdb4baea1062a7930052a214` | `REVIEW_ACCESS/previews_base64/C10_dead_tree_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C10_dead_tree_close_960x540.jpg.b64.txt |
| 13 | `C11_shrub_close` | `SCREENSHOTS/C11_shrub_close.png` | `822a36aac44e96ff21a8e7dce0c7356d68cf072759d8be23df3bd9dc4b843faf` | `REVIEW_ACCESS/previews_jpeg/C11_shrub_close_960x540.jpg` | `3df61a97a364a5862b6920afd5af6eb469e9371a69b128d8d317eac12cd3f205` | `REVIEW_ACCESS/previews_base64/C11_shrub_close_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/C11_shrub_close_960x540.jpg.b64.txt |
| 14 | `D1_environment_mid` | `SCREENSHOTS/D1_environment_mid.png` | `aacabb45f0f2506e5d39bb3057efc3b921980d1ad53160626cd369aebf41ae3e` | `REVIEW_ACCESS/previews_jpeg/D1_environment_mid_960x540.jpg` | `d5aa10c64e3255ad36003aa8b9c7e42c67d3137686d1ac0cd0dc97ac0f1a1159` | `REVIEW_ACCESS/previews_base64/D1_environment_mid_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/D1_environment_mid_960x540.jpg.b64.txt |
| 15 | `D2_environment_oblique` | `SCREENSHOTS/D2_environment_oblique.png` | `57910dbc50a8215349d039afb48845df212aec85560d815ab7e25b6ac2b175ed` | `REVIEW_ACCESS/previews_jpeg/D2_environment_oblique_960x540.jpg` | `b48a31bcb818ee3bfbec71a2337f80915948f36dea0a441ed9afd310de842076` | `REVIEW_ACCESS/previews_base64/D2_environment_oblique_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/D2_environment_oblique_960x540.jpg.b64.txt |
| 16 | `E1_battlefield_full_rts` | `SCREENSHOTS/E1_battlefield_full_rts.png` | `cca0e28d22dcc8ddd98cee2fbfce3118e46c3e83e68e710c319d624131ece40f` | `REVIEW_ACCESS/previews_jpeg/E1_battlefield_full_rts_960x540.jpg` | `3deedc776a6ab805e341578198761bcbc90394f2b558779d05307829004e703e` | `REVIEW_ACCESS/previews_base64/E1_battlefield_full_rts_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/E1_battlefield_full_rts_960x540.jpg.b64.txt |
| 17 | `E2_battlefield_far_oblique` | `SCREENSHOTS/E2_battlefield_far_oblique.png` | `ad7f51e3206e163d1f28773dad33d443e3673034e176973fb7f564942e023dd4` | `REVIEW_ACCESS/previews_jpeg/E2_battlefield_far_oblique_960x540.jpg` | `2e97acbd51114a32d5f123da69c42c53c2252ae746a20538aab36b30ee9543cb` | `REVIEW_ACCESS/previews_base64/E2_battlefield_far_oblique_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/E2_battlefield_far_oblique_960x540.jpg.b64.txt |
| 18 | `F1_real_map_showcase_hud` | `SCREENSHOTS/F1_real_map_showcase_hud.png` | `9cb94349ef2e3bbeae04d800d9337424dd4bfd8a64e67075c062506563a6edeb` | `REVIEW_ACCESS/previews_jpeg/F1_real_map_showcase_hud_960x540.jpg` | `d29c08198676de93a53674ab335f6771b3a566f497cf101b9f08e1942e358d61` | `REVIEW_ACCESS/previews_base64/F1_real_map_showcase_hud_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/F1_real_map_showcase_hud_960x540.jpg.b64.txt |
| 19 | `G1_v14_front` | `SCREENSHOTS/G1_v14_front.png` | `aea61d4e68af64d4b89b8c99c1a9c4a15ba6d815de2db98df80dab2703eba14c` | `REVIEW_ACCESS/previews_jpeg/G1_v14_front_960x540.jpg` | `a14f89fa381717a279a3dee022db140f06ea92a20782e50c88557d9d903dd86e` | `REVIEW_ACCESS/previews_base64/G1_v14_front_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/G1_v14_front_960x540.jpg.b64.txt |
| 20 | `G2_v14_side` | `SCREENSHOTS/G2_v14_side.png` | `05835f8083b8937660a58a1ea43b2bcc7330ef590bb97e304143991044061363` | `REVIEW_ACCESS/previews_jpeg/G2_v14_side_960x540.jpg` | `d0503faf87521e07e9344decfe6ad9e3f858494a7d3a3003e5a47fad633a1632` | `REVIEW_ACCESS/previews_base64/G2_v14_side_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/G2_v14_side_960x540.jpg.b64.txt |
| 21 | `G3_v14_rts` | `SCREENSHOTS/G3_v14_rts.png` | `3c90988231421c810897e906623bf585d592cda7c9c6539365e60412849a9842` | `REVIEW_ACCESS/previews_jpeg/G3_v14_rts_960x540.jpg` | `21712a1dbca242e49b3e6296e1eec758c1c1dd217f130961eed3bb410aab400a` | `REVIEW_ACCESS/previews_base64/G3_v14_rts_960x540.jpg.b64.txt` | https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/previews_base64/G3_v14_rts_960x540.jpg.b64.txt |

完整逐张字段（含原始/预览宽高、原始字节数、预览字节数、Base64 文件 SHA-256、转换参数）见 `REVIEW_ACCESS/PREVIEW_MANIFEST.json`；所有预览均为 960×540、quality 85、等比例缩放、无裁切、无文字/水印/装饰、不拼图。`SCREENSHOTS/rework_capture_manifest.json` 记录 21 张原图的 1920×1080 尺寸与哈希；`SCREENSHOTS/rework_asset_metrics.json` 记录展示对象的渲染统计。

---

## 8. 匿名回读及哈希验证

发布后执行匿名回读（不携带 GitHub 凭据）：对任务子树全部文件使用匿名 GitHub Git Tree API 逐文件核对 Git blob SHA-1 与字节大小；对 63 个关键/预览文件执行匿名 Raw URL GET（raw.githubusercontent.com 在本机网络下对大文件/部分连接超时时，回退到匿名 GitHub Git Blob API 并在 `PUBLISH_AND_READBACK.json` 标记 `verifiedBy`），逐字节计算 SHA-256 与本地/清单比对；验证范围：

- 21 个 Base64 `.b64.txt` 文件全部经匿名 Raw HTTP 200 读取 → Base64 解码 → JPEG 尺寸 960×540 → 解码字节 SHA-256 == `previewSha256`；Base64 文本 SHA-256 == `base64Sha256`。
- 21 张原图（62 MB）经匿名 Git tree blob SHA-1 + 字节大小逐一证明与本地一致（未重复 Raw 下载大 PNG）；21 张 JPEG 预览执行匿名 Raw（个别超时回退匿名 Git Blob API）哈希核验。
- `GR_DEV_01_ROUND6_REWORK/PREVIEW_MANIFEST.json`、`MANIFEST.json`、`PUBLIC_INDEX.json`、`PUBLIC_INDEX.md`、`sha256sums.txt` 匿名回读并核验可解析。
- 三份测试结果 XML 及汇总文件（`TESTS/editmode_results_PASS_399of399.xml`、`TESTS/playmode_results_PASS_74of74.xml`、`TESTS/playmode_results_attempt4_73of74.xml`、`TESTS/TEST_SUMMARY.json`）与构建/保护记录匿名校验可读（超时的 XML 经匿名 Git Blob API 回退校验，哈希一致）。
- 具体发布后 HEAD、每个 URL 的 HTTP 状态与哈希验证结果写入 `PUBLISH_AND_READBACK.json`（匿名回读完成时生成并随即再发布/固定在最终树中；详见公开目录该文件与 `README.md`）。

> 匿名回读结果：**PASS**（匿名、未携带任何 Authorization 头）。证据提交 `07108252835eea2e1a95baa6cdf80865376b9bb1` 的任务子树通过匿名 GitHub Git Tree API 逐文件核对 Git blob SHA-1 与字节大小：**92/92 完全一致**（树核验 **92 files / 88,460,455 bytes**，`truncated=False`，`taskSubtreeMatchesLocalStagedTree=True`，与当时 Manifest/Public Index 完全一致）。
>
> 对 63 个关键/预览文件执行匿名 Raw URL 回读：**63/63** 通过（其中 **58** 个 Raw HTTP 200 直接校验，**5** 个因 raw.githubusercontent.com 在本机网络下超时而回退到匿名 GitHub Git Blob API 校验，均标记 `verifiedBy`）。其中 **21/21** 个 Base64 `.b64.txt` 文件全部经匿名 Raw HTTP 200 读取并解码为 960×540 JPEG，解码字节 SHA-256 与 `previewSha256` 完全一致；21 个原图 PNG（62 MB）经匿名 Git tree blob SHA-1+size 逐一证明与本地字节一致（未重复下载大 PNG 原文件）。逐文件 URL、HTTP 状态、期望/实际 SHA-256、回退方式与 Base64 解码结果见 `PUBLISH_AND_READBACK.json`。
>
> 说明：本报告在回读完成后的元数据追加上传提交中被更新（同一提交加入 `PUBLISH_AND_READBACK.json` 并刷新 `MANIFEST.json` / `PUBLIC_INDEX.json` / `PUBLIC_INDEX.md` / `sha256sums.txt` 使统计口径覆盖最终任务树）；因此“证据提交”为 `07108252835eea2e1a95baa6cdf80865376b9bb1`，当前分支最终 HEAD 为紧随其后的该元数据提交（用 `git ls-remote` 或 GitHub API 核验）。报告无法包含自身在最终提交中的 Git blob 哈希。

---

## 9. Manifest / Public Index 统计口径（本任务目录）

本任务目录 `GR_DEV_01_ROUND6_REWORK/` 采用与前置修复一致的显式口径，字段定义：

- `payloadFileCount` / `payloadBytes`：除 5 个索引/元数据自描述文件外的全部证据文件（PNG、JPEG、Base64、XML/日志、构建/性能/保护 JSON、报告与 README 等）。
- `metadataFileCount` / `metadataBytes`：5 个索引/元数据文件 `MANIFEST.json`、`PUBLIC_INDEX.json`、`PUBLIC_INDEX.md`、`sha256sums.txt`、`REVIEW_ACCESS/PREVIEW_MANIFEST.json` 的实际数量与字节数。
- `indexEntryCount`：`PUBLIC_INDEX.json.files` 与 `sha256sums.txt` 的条目数（= payload 文件 + `MANIFEST.json` + `REVIEW_ACCESS/PREVIEW_MANIFEST.json`）。
- `repositoryTreeFileCount` / `repositoryTreeBytes`：本任务目录在 Git Tree 中实际全部文件数与字节数（= payload + 5 个元数据）。
- 自描述排除原则：`MANIFEST.json` 与 `REVIEW_ACCESS/PREVIEW_MANIFEST.json` 属于被索引/被哈希对象，纳入 `PUBLIC_INDEX.json.files` 与 `sha256sums.txt`；`PUBLIC_INDEX.json` 不可包含自身哈希（写入自身哈希会改变自身字节），`PUBLIC_INDEX.md` 与 `sha256sums.txt` 由索引内容派生生成，因此这三者不纳入自身条目列表，但计入 `metadataFileCount/Bytes` 与 `repositoryTreeFileCount/Bytes`。该口径与前置任务修复后 Round 6 目录一致，最终以实际 Git Tree 重新核验（见 `PUBLISH_AND_READBACK.json` 的 `treeVerification`）。

---

## 10. 公开 GitHub 地址

- 仓库: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
- 分支: `gr-dev-01-round6`
- 任务目录: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK
- 本报告 Raw URL: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/GR-DEV-01-R6-ART-REWORK-01-FINAL-REPORT.md`
- 预览清单: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/PREVIEW_MANIFEST.json`
- 预览说明（含 21 个 Base64 Raw URL 表）: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/REVIEW_ACCESS/README.md`
- 公开索引: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/PUBLIC_INDEX.json`
- 证据清单: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/MANIFEST.json`
- 哈希清单: `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/sha256sums.txt`
- 发布前分支 HEAD: `1f962d079f45412f1dda9a163d555df7a6466edd`；证据发布提交: `07108252835eea2e1a95baa6cdf80865376b9bb1`；匿名回读结果: **PASS**（匿名 Git tree blob 校验 92/92；63/63 关键/预览文件匿名校验通过，其中 Raw HTTP 200 直读 58 个 + 匿名 Git Blob API 回退 5 个；Base64 预览 21/21 全部 Raw HTTP 200 解码一致；Tree 92 files / 88,460,455 bytes）；回读记录见 `https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_REWORK/PUBLISH_AND_READBACK.json`。随后仅追加一条元数据提交（加入回读记录并刷新索引/本报告），当前最终 HEAD 为公开分支 ref。
- 前置任务报告（Ten-image access 等）: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-dev-01-round6/GR_DEV_01_ROUND6/GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md`

---

## 11. 正式工程保护复核结果

`PROTECTION/protection_verification.json`（2026-12-30T05:08:06Z 完成）：

- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame` 分支：`wp/integrate-v035`（与基线一致）
- 正式工程 HEAD：`90dde4078dbe311ead4e6c92a214cd12d2270012`（与基线一致）
- 原有工作区修改：`status --short` 37 条（与基线 37 条一致），`-uall` 917 条
- 917 个受保护条目：checked 917 / missing 0 / mismatches 0（逐文件大小与 SHA-256 全部与冻结基线一致）
- `formal_matches_baseline`: **true**
- DEV01 工作区：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`，HEAD `aea4c6f8ad244b128f8af1926dfb13880f7d4c8b`，提交后 worktree clean（dirty 0）；仅本地提交，未 push/merge/rebase
- 工作区隔离：`worktrees_separated`: **true**（物理路径、toplevel、realpath 均分离；本任务所有写操作仅发生在 DEV01 与公开证据 staging）
- 未发现任何保护异常，未对正式工程做任何修复或写入。

---

## 12. 未解决问题（必须保留，不得自动升级）

1. **八项美术质量（地面/植被/岩石/民房/废墟/V14/材质光照统一等）**：仍等待 ChatGPT 实际审图，未自行判定 PASS；整体视觉统一性 **PARTIAL**。
2. **已知残余观感问题**：基地旧蓝圆顶研究楼、旧集装箱、旧基地建筑群未重制，与新资产同框时仍显旧游戏化；废墟断墙/瓦砾仍偏板状块面；岩石仍偏圆润层状；RTS 俯视下部分地表仍偏平绿；展示场景与真实地图的视觉统一性仍需独立审查判断。
3. **PlayMode 历史挂起根因未闭环**：本轮前 3 次挂起无 XML、第 4 次 73/74、第 5 次 74/74；UDS/AssetImportWorker 异常仍出现；稳定性判定 **PARTIAL**。
4. **Windows Combat 52.10 ms 超标记录**保留，未复测，不得自动 PASS。
5. **Android Shader Unsupported 记录**保留，本轮未构建/未复测，不得自动 PASS。
6. **Android UI** 无真机验证，不得 PASS。
7. **运行时性能变化未实测**（禁止自动 GUI；未启动构建产物）；新 V8.1 地表 shader/贴图/植被/V14 的真实运行帧时间待后续授权验证。
8. **Windows 构建产物未上传**（797 MB 体积不适合公开仓库）；公开了构建记录、完整日志、文件哈希清单与校验，构建产物仅存在于 DEV01 `Builds/Round6/PC/`（被 gitignore）。
9. **本任务未启动 R7、未扩展游戏内容、未做无关开发**；本报告不构成 Round 6 整体 PASS。
