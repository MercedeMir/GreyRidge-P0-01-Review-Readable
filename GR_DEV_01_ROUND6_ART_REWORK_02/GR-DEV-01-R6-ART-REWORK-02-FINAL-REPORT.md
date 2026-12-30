# GR-DEV-01-R6-ART-REWORK-02-FINAL-REPORT

**任务：** `GR-DEV-01-R6-ART-REWORK-02` — 灰脊战线写实军事场景质量突破与黄金样板重建  
**执行主体：** Doubao Work MainAgent（唯一执行节点，未创建、未调用、未委派任何子智能体）  
**执行日期：** 2026-12-30（UTC+8）  
**本轮交付状态：** **PARTIAL（等待 ChatGPT 独立审图）**。MainAgent 不自行宣布美术 PASS；Round 6 不因本轮技术测试通过而结项；不启动 R7；不开展全地图资产替换。

---

## 1. 结论摘要

本轮在隔离的 DEV01 工作区 `E:\Game_AI_Agent\GreyRidgeGame_DEV01`（分支 `dev/gr-dev-01-production`，本地新增提交 `a5bd29cd2b938a227779ac7ede932de5eed0b047`，父提交 `aea4c6f8ad244b128f8af1926dfb13880f7d4c8b` 保留）改变自然资产生产方法并重建了统一的写实军事“黄金样板”取证场景：

- **真正重做**：地表材质与 Shader（新 `GreyRidge/GroundR2`、离线烘焙 88 m × 74 m 地表 + 4 层 PBR 细节层 + 新地面网格/远场裙边）；植被（37 个 CC0 扫描 FBX 模型：阔叶树、针叶树、枯树、灌木、蕨、杂草）；岩石（17 个唯一 CC0 扫描岩石，不再重复缩放单个圆润模型）；道路/车辙/弹坑/厂区/废墟爆炸尘土均已烘焙进地表与地表细节。
- **精修而非整体重制**：民房与废墟仍是 REWORK-01 的 C# 程序化网格，本轮主要替换/调校 PBR 材质、灰色板岩瓦屋面、墙体基础与瓦砾堆、碎块数量；V14 装甲工厂仍是原 Prefab/网格（14,756 三角形），本轮仅运行时替换 9 个渲染器的 CC0 PBR 材质并增加程序化厂区设施（2 个立式储罐、管廊、木箱堆、油桶堆、2 路灯、配电柜、装卸口），未更换厂房主体模型。**这一点必须在独立审图中按“精修/仅换材质与加附属设施”认定，不能算作主体模型重做。**
- **旧资产处理**：旧集装箱、旧蓝圆顶研究楼、旧基地建筑群及旧展示区在黄金样板取证会话中通过 `HideLegacyVisuals` 运行时隐藏 500 个渲染器（仅禁用 Renderer，不删除对象、不改碰撞/功能），因此本轮 22 张实拍中不出现；但它们仍存在于正式地图中，本轮没有重制或删除。
- **统一视觉基准**：22 张 1920×1080 PNG 全部来自同一场景 `01_GreyboxBattle`、同一 `PC_RPAsset`、HDR/MSAA4/阴影、同一太阳与后处理、同一 `R2_GOLD_SAMPLE_ZONE`；仅相机机位不同（见 `CHANGES/CAMERA_SPECS.json`）。132 个样板实例，0 个生成失败。
- **技术检查**：EditMode 399/399 PASS；PlayMode 首次 73/74（1 项冷启动 warmup 计时失败），无代码改动立即重试 74/74 PASS；Shader/资源引用检查 PASS；Windows StandaloneWindows64 Release 构建成功（0 errors，30 warnings，79.7 MB build，83.5s）。
- **尚未执行/未解决**：真实帧率/GPU 性能实测 **NOT RUN**；Android 构建与真机验证本轮 **NOT RUN**；历史 Android `Shader Unsupported` 与 Android 真机 UI 问题**仍未解决、未升级为已解决**；PlayMode warmup 冷启动 flaky 未修复（仅如实记录首次失败与重试通过）；黄金样板尚未接入正常游戏流程/Prefab，Windows 构建不是可玩黄金样板关卡。
- **独立审图风险**：民房/废墟/厂房主体轮廓仍有程序化/旧 Prefab 痕迹；D3 远景地平线有低矮平坦草丘且背景较空；C5 左前墙脚有小暗缝；C1/C4/C11 民房基础有细蓝灰饰带；针叶树偏瘦稀；单场景静态三角形约 451.9 万、运行时贴图估算约 2.05 GB，样板偏重。若 ChatGPT 认定仍存在“积木式废墟 / 装饰模型式厂房 / 单调地表 / 风格不统一”等，任一硬门槛不通过即可判定本轮 FAIL 或继续 PARTIAL。

---

## 2. 工程保护与隔离

| 项目 | 结果 | 证据 |
|---|---|---|
| 正式工程路径 | `E:\Game_AI_Agent\GreyRidgeGame` | `PROTECTION/protection_verification.json` |
| 正式工程分支 / HEAD | `wp/integrate-v035` / `90dde4078dbe311ead4e6c92a214cd12d2270012`，与冻结基线一致 | 同上 |
| 正式工程基线哈希核验 | 917/917 条目存在且大小/SHA-256 一致；0 mismatch、0 missing；git status 条目数 `37` 与 baseline 一致（`status_count_matches_baseline=true`，`-uall` 条目 917 亦一致） | 同上 |
| 工作区隔离 | 正式工程与 DEV01 为物理分离 worktree（不同 git top-level） | 同上 |
| 正式工程修改 | 无；本轮未修改正式工程、未 Push、未 Merge、未 Rebase、未改 main | `protection_verification.json`、`CHANGES/CHANGED_FILES_IN_DEV01.json` |
| DEV01 提交 | 单次本地提交 `a5bd29cd2b938a227779ac7ede932de5eed0b047`，父提交 `aea4c6f8ad244b128f8af1926dfb13880f7d4c8b` 保留；537 个新增文件；无历史重写；未推送正式工程 | `PROTECTION/DEV01_GIT_COMMIT.json` |
| Round 1–5 与 REWORK-01 历史证据 | 未修改、未覆盖；旧保护脚本未直接运行，本轮使用新脚本 `src/round6_art_rework02_protection_verify.py` 写入新输出目录 | `PROTECTION/README.md` |
| 用户电脑操作 | 未自动操作用户桌面、Chrome、键鼠、GUI 或远程桌面；未要求用户上传任何附件 | 本轮仅本地命令行/Unity 批处理 |

**DEV01 修改范围**：只新增 `Assets/Editor/VisualProduction/GRDev01R6Rework02{Import,Capture,Verify}.cs(.meta)`、`Assets/GreyRidge/Art/Rework02/`（37 FBX、213 张贴图、4 张地面烘焙图、Provenance 副本及 meta）、`Assets/GreyRidge/Art/Shaders/GRGroundR2.shader(.meta)`、`Assets/_Project/Scripts/Runtime/P1/P1GoldSampleR2*.cs(.meta)`。**未修改任何既有 tracked 文件**（源码、Prefab、场景、UI、导航、LOD、碰撞、原有材质、设置均未 tracked 修改；完整清单见 `CHANGES/CHANGED_FILES_IN_DEV01.csv`，共 537 行）。

---

## 3. 资产盘点与生产方法变化

### 3.1 盘点结果

- 可继续利用的高质量模型：原工程无 AAA/扫描自然资产；原 `P1Round6Art` 类自然物为程序化低模，无法在轮廓和叶片结构上满足本轮要求，因此不作为最终植被/岩石使用。
- 可合法使用的真实扫描资源：采用 **Poly Haven CC0 1.0** 公开模型与 2K PBR 贴图；所有 37 个 FBX 与 213 个贴图文件均逐一记录来源、作者、许可证、商业使用、修改、再分发权限及实际文件 SHA-256。
- 外部资源处理流程：Blender 4.2.3 将 Poly Haven glTF 转 FBX、按比例减面但保留真实枝干/叶片/岩石几何和材质槽；枯树由 CC0 `tree_small_02` 扫描树删除叶片材质面得到，不发明新几何。
- 地表：`bake_ground_r2.py` 离线用 CC0 Poly Haven 2K 实拍纹理合成 88 m × 74 m 宏观反照率/法线/ARM/Control，并叠加世界平铺 4 层细节；不使用 AI 概念图代替。
- 民房、废墟、V14 工厂：沿用项目内 C# 网格构造器与既有 V14 R63 Prefab，本轮做材质与局部结构精修；没有引入来源不明模型。

### 3.2 真正重做 / 精修 / 未改资产

| 资产 | 分类 | 本轮实际改变 |
|---|---|---|
| 地表 | **真正重做** | 新 `GRGroundR2.shader`：宏观贴图 + 草地/砾石干土/泥地/林下落叶 4 层世界平铺细节，双向镜像 UV 防越界与接缝，地面受阴影环境填充；新地面网格 103,680 tris + 远场裙边 51,000 tris；烘焙草地、林下、裸土、车辙、泥泞道路、道路边缘、厂区砾石/混凝土/油渍、废墟弹坑/烟尘/抛射物。 |
| 阔叶树/针叶树/枯树 | **真正重做** | 34 个 CC0 扫描 FBX（`tree_acacia`、`tree_oak_a/b`、`tree_jacaranda`、`tree_fir_a/c`、`dead_log` 等）+ 3 个由 CC0 扫描树派生的立枯树 FBX；总计 37 个 FBX、1,020,827 三角形（导入资产合计）；叶片/枝干为真实扫描几何，非低模锥体或平面叶片团簇；叶片材质强制金属度 0、光滑度 0.42。 |
| 灌木/蕨/杂草 | **真正重做** | CC0 `shrub_02/03`、`wild_rooibos_bush`、`fern_02`、`weed_plant_02` 扫描模型；近景 `fern_b`、杂草与地表细节连贯。 |
| 岩石 | **真正重做** | 17 个唯一 CC0 扫描岩石（`boulder_01`、`namaqualand_boulder_02/03`、`rock_face_01`、`rock_moss_set_01/02` 共 13 块）单独摆放旋转缩放，保留自然断裂/风化轮廓；未用单个圆石头反复缩放。 |
| 民房 | **精修（未整体重做）** | 仍为 REWORK-01 程序化网格 15,514 tris；本轮更换灰色板岩瓦屋面（`PH_grey_roof_tiles_02`）、墙/木/砖/石/混凝土/金属均换 CC0 PBR 并按材质分区、修正屋面颜色过饱和、增加院墙/踏步/柴堆等已有附属细节的一致性；主体几何/门窗构造未换为扫描模型。 |
| 废墟 | **精修（未整体重做）** | 仍为 REWORK-01 程序化断墙 20,142 tris；本轮加前墙连续砖基础并令墙底顶点跟随弹坑/坡地向下延展（不改变墙高）、增加瓦砾堆高度（前 0.82 / 内 0.65 / 右 0.40 / 后 0.36 m）、碎块增至 88 砖 + 22 瓦 + 14 混凝土、灰泥/焦砖/焦木/旧石墙面材质调整。断墙仍由程序化墙段/盒体构成，不是扫描废墟或物理坍塌模拟。 |
| V14 装甲工厂 | **保留原 Prefab，精修材质 + 增加附属设施** | 保留 `V14_ArmorFactory_R63` 原网格（27 renderers，14,756 tris）、Prefab 接口、碰撞、生产交互、建筑占地；运行时对 9 个渲染器替换 CC0 旧砖/压型钢板/混凝土/镀锌钢材质，屋面改灰色旧压型钢板；新增程序化厂区附属设施 23 renderers / 4,424 tris（2 立式储罐及管廊、木箱堆、油桶堆、2 路灯、配电柜、装卸口）。厂房体量仍方盒、窗仍金属百叶/格栅，未更换主体工业建筑模型。 |
| 旧集装箱/蓝圆顶研究楼/旧基地 | **未修改，样板中运行时隐藏** | 不删除、不破坏功能；`HideLegacyVisuals` 在捕获会话隐藏 500 个旧渲染器，仅保留工厂子物体与单位渲染器；正常游戏逻辑中它们仍存在，本轮未处理其全地图替换。 |

### 3.3 资产来源与许可证（全部按要求记录）

- **外部模型**：Poly Haven（https://polyhaven.com）CC0 1.0 Universal；商业使用允许、修改允许、再分发允许（无需署名，项目自愿记录）。37 个 FBX 逐项清单、作者、来源页、原始来源对象、减面比、导出三角形、DEV01 实际字节与 SHA-256 见 `PROVENANCE/MODELS_SOURCE_LICENSE.csv`。
- **外部贴图**：Poly Haven CC0 1.0（同上权限）；213 个 DEV01 实际贴图文件逐项映射到来源贴图、作者、来源页、许可证、分辨率、用途与处理方式见 `PROVENANCE/TEXTURES_SOURCE_LICENSE.csv`；0 个文件未匹配来源/许可证。
- **地面烘焙图层**：全部来自 Poly Haven CC0 2K 照片贴图，图层来源与合成方式见 `PROVENANCE/GROUND_SOURCE_LICENSE.csv`、`PROVENANCE/RAW_REGISTRIES/ground_bake_meta.json`、`PROVENANCE/GENERATOR_SCRIPTS/bake_ground_r2.py`。
- **原始来源登记**：`PROVENANCE/RAW_REGISTRIES/` 保存 Poly Haven API 原始登记（含原始文件 URL、上游 SHA-256、作者、许可证字段）、Blender 导出 manifest 与 staged 文件哈希清单。
- **项目内原创**：`GRGroundR2.shader`、P1GoldSampleR2 系列 C# 程序化民房/废墟/厂区附属设施网格、捕获与验证 Editor 脚本均为项目内编写。
- **AI 概念图/合成图**：没有把任何 AI 生成概念图、效果图或合成图片冒充 Unity 资产或实拍截图；22 张图均为 Unity 6000.7.0f1 batchmode 真实渲染。

---

## 4. 统一视觉基准与取证组成

- 场景：`Assets/_Project/Scenes/01_GreyboxBattle.unity`（DEV01），Unity 6000.7.0f1，PC_RPAsset，HDR=True，MSAA=4，shadows=All，shadowDist=72，cascades=4，太阳欧拉 (43, 324, 0)，强度 1.36，阴影强度 0.74，环境 RGBA(0.550,0.565,0.560,1)，后处理安装启用；工厂 `PLACE_FACTORY_EXACT at=37.8,31 yaw=0`。
- 全部 22 张 1920×1080 PNG 由 `GRDev01R6Rework02Capture.cs` 同一捕获入口生成（最终实拍日志 `out/rework02_import/capture18.log`），无拼图、无文字水印、无后期拼接、无 AI 概念图。
- 黄金样板共 132 个实例，0 个失败；旧渲染器隐藏 500 个（剩 14 个全为工厂子物体）；工厂运行时换材质 9 个渲染器；地表网格 52,297 顶点 / 103,680 三角形。
- 预览通道：每张 PNG 独立生成 1280×720 JPEG（q85，无裁剪/无文字/无水印/无装饰）+ 单行 ASCII Base64 `.txt`，Base64 逐字节解码回 JPEG 并通过 SHA-256 校验；清单 `REVIEW_ACCESS/PREVIEW_MANIFEST.json`。

### 4.1 22 张实拍与五类观察视角

| 类别 | 镜头文件 | 实际机位类型 | 说明 |
|---|---|---|---|
| RTS 标准俯视 | `A_rts_top_gold.png` | 正交，pitch 82°，yaw 180°，ortho 25 | 样板正上方俯视，检查地表分区、屋顶、树冠、废墟与工厂布局 |
| RTS 斜俯视 | `B_rts_oblique_gold.png` | 正交，pitch 47°，yaw 192°，ortho 23 | 标准 RTS 斜俯视，检查资产体积、接触阴影与风格统一 |
| 黄金样板完整环境 | `E1_gold_full_rts.png` | 正交，pitch 55°，yaw 188°，ortho 26 | 黄金样板全貌（民房+废墟+岩石+植被+道路+工厂） |
| 真实 RTS 视距 | `F1_real_rts_distance.png` | 正交，pitch 55°，yaw 188°，ortho 18.5 | 更接近正常 RTS 操作缩放视距的实拍 |
| 中距离环境融合 | `D1_environment_mid.png`、`D2_environment_oblique.png`、`D3_factory_environment_mid.png` | 透视，fov 32/16.2/38，dist 26/84/25 | 民房—废墟—岩石—植被—道路中景与工厂中景环境融合 |
| 近距离资产 | `C1_ground_close`、`C2_ground_transition_mid`、`C3_house_front_close`、`C4_house_corner_close`、`C5_ruin_front_close`、`C6_ruin_oblique`、`C7_rocks_close`、`C8_broadleaf_close`、`C9_conifer_close`、`C10_deadwood_shrub_close`、`C11_shrub_close` | 透视，fov 36–46，dist 2.9–20 | 地表草/裸土/道路过渡、民房、废墟、岩石、阔叶树、针叶树、枯树、灌木蕨类 |
| 工业建筑专项 | `G1_factory_front`、`G2_factory_side`、`G3_factory_rts`、`G4_factory_yard_close` | 透视/正交 | V14 厂房正面、侧面、RTS 视角与厂区院落近景 |

完整相机姿态与哈希见 `CHANGES/CAMERA_SPECS.json`、`SCREENSHOTS/rework02_capture_manifest.json`。

---

## 5. 五种视角实际表现与真实 RTS 视距质量

以下为执行方对最终 capture18 实拍的如实观察，**不构成美术 PASS 判定**，最终以 ChatGPT 独立审图为准。

1. **近距离资产画面**
   - 地表（C1/C2）：大面积纯绿色平面和生硬草/裸土分界已不存在；近景可见草地、干土、泥地、碎石/砾石道路边缘的自然过渡与细节法线；道路车辙、水洼与路面中央草带在 C2 可辨；但单张 4096 宏观图在极近特写仍依赖世界平铺细节层，细节层重复周期在更大场景可能显现。
   - 民房（C3/C4）：灰色板岩瓦屋面统一、不过饱和；灰泥、裂纹灰泥、旧砖、石基、木门窗/檐廊材质分区清楚；墙面有水渍/污渍层次；仍可见基础处细蓝灰饰带，门窗与墙厚是程序化构造，近看不是扫描/AAA 级细部。
   - 废墟（C5/C6）：连续灰泥墙、露砖区、焦砖/焦木、断梁、瓦砾堆与砖基础已摆脱早期规则方块堆叠外观；但仍由程序化墙段构成，C5 左前墙脚仍有小暗缝，严格审图可能仍视为“装配式废墟”。
   - 岩石（C7）：17 块不同扫描岩石轮廓、断裂面、风化与大小差异明显，贴地关系较自然；未再出现重复圆润石头堆叠。
   - 植被（C8/C9/C10/C11）：阔叶树为扫描枝干+叶片几何，树冠轮廓和体积自然；蕨/灌木/杂草真实扫描模型，近看不再像塑料片；针叶树（C9）仍偏瘦高稀疏，扫描叶片 alpha 边缘在极近景可见。
2. **中距离环境融合画面（D1/D2/D3）**
   - D1/D2：民房、废墟、岩石群、阔叶/针叶/枯树、灌木与地表道路处在同一光照与后处理下，色调与材质语言较 REWORK-01 明显统一；建筑与地面接触阴影、破损区烟尘/弹坑、瓦砾边界有改善。
   - D3：厂房与新增储罐/管廊/木箱/油桶/路灯/配电柜/装卸口形成工业院落感；但厂房整体仍偏方盒，窗户仍为百叶/格栅；远景地平线两侧可见低矮平坦草丘，裙边以外背景较空。
3. **RTS 斜俯视（B）**
   - 样板布局（民房—废墟—岩石—植被—道路—工厂）在斜俯视下可读；旧蓝圆顶/黑顶旧屋不再混杂，屋面统一为灰瓦/灰钢板；植被不再是锥形低模；但树木数量在样板边缘仍偏疏，整体像“精致样板岛”而不是完整战场。
4. **RTS 标准俯视（A）**
   - 俯视下可见烘焙道路/车辙/厂区地面/弹坑痕迹，地表不再平涂均匀绿色；17 块岩石和不同树冠分布可辨；厂房灰色屋面与院落设施可读；但地表宏观拼贴在大俯视下仍偏均质，边缘远场平坦，缺少战场大尺度自然地貌层次。
5. **黄金样板完整环境（E1）**
   - 所有样板要素处在同一场景/同一光照/同一后处理下，形成完整样板环境；但旧地图其余渲染器被隐藏，Gold Sample 尚未接入正常关卡流程，E1 是独立取证场景而非正式可玩关卡。
6. **真实 RTS 视距（F1）**
   - 在正交 18.5 视距下，屋顶灰瓦、墙体砖石/灰泥、废墟瓦砾、扫描树冠、岩石和道路过渡仍可读，没有明显低多边形锥树；但 F1 也暴露样板边缘植被稀疏、远景空、厂房体量偏简单等不足。

---

## 6. 技术测试

### 6.1 EditMode

- 命令：Unity 6000.7.0f1 `-runTests -testPlatform EditMode -buildTarget StandaloneWindows64`，隔离 DEV01。
- 结果：**399/399 PASS**，failed=0，skipped=0，inconclusive=0，耗时 20.85 s，时间 2026-12-30T09:20:19Z–09:20:40Z。
- 证据：`TESTS/editmode_results_PASS_399of399.xml`、`TESTS/LOGS/editmode.log`。

### 6.2 PlayMode

- 首次：74 项，**73 PASS / 1 FAIL**，耗时 334.77 s；唯一失败：
  `GreyRidge.P1.Tests.PlayMode.P1Round5PlayModeTests.R5_LoadWarmup_Completes_With_TankVisuals_And_FxPool_Items`，消息 `P1R5Warmup 必须在加载阶段完成（不得卡死/跳过） Expected: True But was: False`，耗时 15.88 s，断言 `Assets\Tests\PlayMode\P1Round5PlayModeTests.cs:44`。
- 立即重试（两次运行之间**未修改任何代码/资产**）：74 项，**74/74 PASS**，耗时 337.90 s，时间 2026-12-30T09:30:14Z–09:35:52Z。
- 结论：属于 batchmode 冷加载下 warmup 计时型 flaky；首次失败 XML 与日志完整保留，未删除、未改写；本轮**不声称修复** PlayMode warmup 稳定性或历史 PlayMode 挂起问题。REWORK-01 当时同样经历该 warmup 测试重试后通过，说明并非本轮新引入的回归证据，但独立审查仍可要求进一步定位。
- 证据：`TESTS/playmode_results_first_attempt_73of74.xml`、`TESTS/playmode_results_retry1_PASS_74of74.xml`、`TESTS/LOGS/playmode_first_attempt.log`、`TESTS/LOGS/playmode_retry1.log`、`TESTS/TEST_SUMMARY.json`。

### 6.3 Shader 与资源引用检查

由新 Editor 只读检查入口 `GRDev01R6Rework02Verify.Run` 在 DEV01 实际运行：

- `GreyRidge/GroundR2` Shader：找到、`isSupported=true`、`passCount=2`、编译错误 0、警告 0；24 个必需属性全部存在。
- `Universal Render Pipeline/Lit`：找到且支持，错误 0。
- 模型引用：DEV01 `Assets/GreyRidge/Art/Rework02/Models` 37/37 FBX 载入且含 Mesh；0 个缺失 Mesh；0 个空材质引用；共 1,020,827 三角形。
- 贴图引用：`Textures` + `Ground` 共 217/217 贴图资源载入且宽高非空；0 个坏引用。
- 运行时脚本：`P1GoldSampleR2`、`P1GoldSampleR2HouseRuin`（partial 文件）、`P1GoldSampleR2Data` 均存在；`Build` / `HeightAt` 入口存在。
- 构建场景：`Assets/_Project/Scenes/01_GreyboxBattle.unity` 已启用。
- 结论：**PASS**。证据：`SHADER_REFERENCE_CHECK/shader_reference_check.json`、`SHADER_REFERENCE_CHECK/verify.log`。

> 说明：该检查是 Editor 资源级检查；运行时动态创建的 URP Lit 材质有效性还由 capture18 实拍成功（132 实例、0 失败、22 张渲染正常）侧面验证。未对全地图所有旧材质做穷举运行检查。

### 6.4 未执行/未解决的测试

- 本轮 **未执行** 真实性能/A帧率测试、Android 构建、Android 真机 UI 测试、长时间稳定性测试。
- 历史 Android `Shader Unsupported` 与 Android 真机 UI、Windows 旧战斗性能记录、PlayMode 历史挂起等均**未在本轮解决**，不得标记为已解决。

---

## 7. Windows 构建记录

- 入口：`GRDev01Round6Build.Run -grr6build pc`，在隔离 DEV01 执行，输出目录 `out/round6_art_rework02_build/windows`。
- 结果：**Succeeded**；errors=0；warnings=30；build 总大小 797,101,812 bytes；buildDirTotalBytes 797,102,625；197 files；exe 575,488 bytes；exe SHA-256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`；构建耗时 83.5s；Unity 6000.7.0f1，StandaloneWindows64，Mono2x，Direct3D11，BuildOptions=None（Release 非 Development）；场景 `00_MainMenu.unity;01_GreyboxBattle.unity`。
- 旧 REWORK-01 PC 构建目录在构建前备份到 `Builds/Round6_PC_REWORK01`，避免覆盖历史产物；公开证据中的旧 REWORK-01 记录仍未被修改。
- **范围限制**：该 Windows 构建验证 DEV01（含 REWORK-02 新代码/资产）可编译出包；黄金样板是在 Editor batchmode 捕获入口中运行时搭建取证，**此构建不是可玩黄金样板关卡**，也没有把样板接入正式关卡/生产流程。
- Android：本轮 **NOT RUN**；`BUILD/ANDROID_STATUS.md` 已明确标注。
- 证据：`BUILD/pc_build_record.json`、`BUILD/pc_build.log`、`BUILD/BUILD_LOG_EXCERPT.txt`、`BUILD/BUILD_VERIFICATION.json`。

---

## 8. 性能情况

- **真实帧率 / 帧时间 / GPU Profiler / 运行时 draw-call 性能：NOT RUN。以下数值不是帧率或性能结论。**
- Editor 捕获场景静态计数（`PERFORMANCE/rework02_asset_metrics.json`、`PERFORMANCE/ASSET_METRICS_SUMMARY.json`）：
  - 黄金样板实例 132，生成失败 0；
  - 样板 zone 渲染器 185、draws 300、三角形 4,504,195；活动场景 MeshRenderer 193、三角形 4,518,951；
  - 植被组 40 实例即占约 3,751,498 三角形（主要来自高面数扫描树减面后仍 9 万–12.7 万三角形/棵）；
  - 工厂 V14 14,756 三角形（10 活跃 draws）+ 厂区附属设施 4,424 三角形；
  - 164 个活动贴图，估算运行时未压缩字节 2,053,038,243（约 1.91 GiB / 2.05 GB）。
- 结论：样板当前对全地图直接扩展明显过重；本轮未做 LOD、贴图压缩/流送、批处理或性能优化，不声称性能 PASS。若未来获准扩大，需要先做资产 LOD、共享材质/图集、贴图压缩与性能实测。

---

## 9. 尚未解决的问题（按严重度）

1. **主体模型轮廓未全面替换**：民房、废墟、V14 工厂主体仍是程序化/既有 Prefab 几何；本轮材质与局部结构改善不能等同 AAA/扫描级主体重制。尤其废墟仍可能被独立审图判为“规则块体装配”，工厂仍可能被判为“装饰化盒体工业建筑”。
2. **远场与背景偏空**：88 m × 74 m 内层烘焙之外为平坦裙边；D3 地平线两侧有低矮草丘，缺大尺度地貌与远景植被/建筑；完整战场观感尚未由单样板解决。
3. **局部视觉残留**：C5 左前墙脚小暗缝；C1/C4/C11 民房基础细蓝灰饰带；针叶树偏瘦稀疏；扫描叶片 alpha 边缘近看可见；地面细节层大范围重复周期未在更大尺度验证。
4. **LOD 与性能**：扫描树/岩石均为单 LOD 高面数，无 LODGroup；活动场景约 451.9 万三角形、贴图估算约 2.05 GB；真实帧率未测，必须在实际目标硬件验证后才能讨论扩大。
5. **集成范围**：黄金样板只在 DEV01 的捕获入口中构建；旧地图渲染器在捕获时被隐藏；未接入正式关卡流程/正式 Prefab，也未触碰正式工程；Windows 构建只是工程可编译性验证，不是可玩样板关卡。
6. **PlayMode 稳定性**：首次 warmup 超时失败、重试通过，属未根除的冷启动 flaky；未做长期重复运行统计。
7. **Android / 历史问题**：Android 构建/真机测试本轮 NOT RUN；历史 Android Shader Unsupported、Android 真机 UI、Windows 旧战斗性能等问题均未解决。

---

## 10. 公开证据目录与访问方式

- 仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
- 分支：`gr-dev-01-round6`
- 本轮目录：`GR_DEV_01_ROUND6_ART_REWORK_02`
- 目录入口：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round6/GR_DEV_01_ROUND6_ART_REWORK_02
- Raw 前缀：`https://raw.githubusercontent.com/MercedeMir/GreyRidge-P0-01-Review-Readable/gr-dev-01-round6/GR_DEV_01_ROUND6_ART_REWORK_02/`

| 子目录/文件 | 内容 |
|---|---|
| `SCREENSHOTS/` | 22 张 Unity 实拍 1920×1080 PNG + `rework02_capture_manifest.json` + `rework02_asset_metrics.json` |
| `REVIEW_ACCESS/` | 22 张独立 1280×720 JPEG 预览 + 22 个单行 Base64 `.txt` + `PREVIEW_MANIFEST.json` + `README.md` |
| `PROVENANCE/` | `MODELS_SOURCE_LICENSE.csv`（37 FBX）、`TEXTURES_SOURCE_LICENSE.csv`（213 文件）、`GROUND_SOURCE_LICENSE.csv`、`SOURCE_LICENSE_REGISTER.json`、`RAW_REGISTRIES/`、`GENERATOR_SCRIPTS/`、`README.md` |
| `CHANGES/` | `CHANGED_FILES_IN_DEV01.csv/json`（537 文件）、`MODEL_MATERIAL_RECORD.md`、`CAMERA_SPECS.json`、`SOURCE_SNAPSHOT/`（7 个关键源码/Shader 快照） |
| `TESTS/` | 3 份实际测试 XML、3 份完整日志、`TEST_SUMMARY.json`、`README.md` |
| `SHADER_REFERENCE_CHECK/` | `shader_reference_check.json`、`verify.log` |
| `BUILD/` | `pc_build_record.json`、`pc_build.log`、`BUILD_LOG_EXCERPT.txt`、`BUILD_VERIFICATION.json`、`ANDROID_STATUS.md` |
| `PERFORMANCE/` | `ASSET_METRICS_SUMMARY.json`、`rework02_asset_metrics.json`、`PERFORMANCE_STATUS.md` |
| `PROTECTION/` | `protection_verification.json`、`DEV01_GIT_COMMIT.json`、`README.md` |
| 根目录 | `README.md`、`MANIFEST.json`、`PUBLIC_INDEX.json`、`PUBLIC_INDEX.md`、`sha256sums.txt`、本报告、`PUBLISH_AND_READBACK.json`（已发布回读） |

所有公开图片均为独立 JPEG + 单行 Base64 公开预览通道；原始 PNG 逐字节保留；无拼图、无文字水印、无 AI 概念图。

---

## 11. 发布与匿名回读

> 发布与匿名回读结果已写入 `PUBLISH_AND_READBACK.json` 并回填本节。

- 发布前分支 HEAD：`116d2ee43a9d2e37ae3e98826e99ed6d66bf10f9`。
- 证据提交：`a49b3cf9e63e44b2f4689dcc9a9c768d4d65c03d`（只追加，未重写历史）。
- 匿名回读结果：**PASS**（匿名访问，未携带任何 Authorization 头）。证据提交 `a49b3cf9e63e44b2f4689dcc9a9c768d4d65c03d` 经匿名 git 部分克隆（`--filter=blob:none --depth 1 --single-branch`，公开 HTTPS，`credential.helper` 清空且 `GIT_ASKPASS=echo`，未发送 Authorization 头、未使用任何已存凭据）稀疏检出任务目录并逐文件校验：**125/125** 文件字节数、SHA-256 与 Git blob SHA-1 均与本地暂存树一致（107,271,154 bytes）。匿名回读关键/预览文件 **72/72** 通过（全部 72 个目标均经匿名克隆得到的字节 + SHA-256 + blob SHA 校验；其中 **7** 个小文本/JSON 文件另由 raw.githubusercontent.com 匿名 HTTPS 直读并 SHA-256 校验）；分支头经匿名 `git ls-remote` 返回 `a49b3cf9e63e44b2f4689dcc9a9c768d4d65c03d`，克隆 HEAD、稀疏树与本地暂存树一致；Base64 预览 **22/22** 全部解码为 1280×720 JPEG，解码字节与匿名克隆得到的同目录 JPEG 预览逐字节一致，且 SHA-256 与 `previewSha256` 一致。
- 本报告与 `PUBLISH_AND_READBACK.json`、`README.md`、`MANIFEST.json`、`PUBLIC_INDEX.json/.md`、`sha256sums.txt` 随后由一条仅追加的元数据提交合入同一目录；最终分支 HEAD 为该元数据提交（用 GitHub API 或 `git ls-remote` 复核），`PUBLISH_AND_READBACK.json` 内的 `evidenceCommit` 为 `a49b3cf9e63e44b2f4689dcc9a9c768d4d65c03d`。
- 逐文件预览 URL、HTTP 状态、SHA-256、回退方式与 Base64 解码结果见 `PUBLISH_AND_READBACK.json`。

---

## 12. 状态声明

- 本轮 **不自行宣布美术 PASS**；黄金样板是否达到写实军事视觉标准由 ChatGPT 独立审图决定。
- 黄金样板未获独立审查通过前，状态保持 **PARTIAL 或 FAIL**；**不启动 R7**；**Round 6 不整体结项**；不开展全地图资产替换。
- 本报告所有技术测试/构建数据均来自本轮实际执行文件；未执行项已明确标记 NOT RUN；历史未解决问题未升级为已解决。