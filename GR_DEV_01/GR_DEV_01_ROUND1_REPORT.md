# GR-DEV-01 Round 1 — V14 Armor Factory R5 实装与取证记录

- 轮次：GR-DEV-01 Round 1（任务 A–E）
- 日期：2026-12-28（UTC+8）
- 执行主体：Doubao Work MainAgent（唯一 MainAgent，无子智能体）
- 开发工作树：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`
- 开发分支：`dev/gr-dev-01-production`（基线 HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`）
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`，分支 `wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，全程只读未改
- 本轮自评状态：**READY_FOR_REVIEW（仅表示可提交 ChatGPT 独立审查；不代表 ChatGPT PASS，也不代表 GR-DEV-01 完成）**

## 1. 分项状态

| 任务 | 状态 | 说明 |
|---|---|---|
| A 工程隔离与保护基线 | PASS | 只读记录正式工程 37 条工作区状态（3 modified + 914 untracked 文件，953,660,401 bytes），生成 917 条文件级 SHA-256；建立独立 worktree；收尾复核 917/917 哈希一致、37 条状态一致、HEAD 一致 |
| B 现有 V14 资产调查 | PASS | 确认旧 R4 路径、Prefab/材质 remap 约定、硬编码烟囱/受损烟锚点、0.92 缩放与 8m 格网；旧 R4/R3/R2 资产全部保留未动 |
| C V14 装甲工厂 3D 重制与 Unity 集成 | PARTIAL | R5 模型（LOD0/1/2）、31 张 PBR 贴图、13 个 URP/Lit 材质、Prefab、碰撞体与 LODGroup 已生成并接入；运行时日志确认 R5 加载与 24/24 材质槽命中。缺口：未做 Windows/Android 出包，Android ASTC 压缩数据通道一致性未实测；LOD0 8,504 tris（未按面数堆量） |
| D Unity 实际场景视觉检查 | PARTIAL | 16 张 Unity URP EditMode 实验室实拍 + 8 张真实 PlayMode 战斗场景截图；确认红方工厂/生产段因批处理帧率过低被截断；批处理屏幕级 HUD 抓取为空；未测 FPS/DrawCall |
| E 公开证据与 ChatGPT 独立审查提交 | 本轮完成发布与提交 | 公开仓库分支与匿名回读核验见公开 README；不自行签署任何美术 PASS |

## 2. 实际完成内容

### 2.1 生产级 R5 模型（Blender 4.2.3 → FBX → Unity Prefab）
- 文件：`Assets/GreyRidge/Art/Resources/P1Buildings/R5/ArmorFactory_R5_LOD{0,1,2}.fbx`、`ArmorFactory_R5.prefab`
- 结构：双坡立边咬合金属屋面主厂房（屋顶通风天窗、2 处采光板、HVAC、3 个涡轮通风帽）、正面卷帘大门 + 雨棚 + 装卸平台 + 木箱/帆布、右侧附楼（混凝土基座 + 金属墙板 + 女儿墙 + 门/窗 + 外挂爬梯 + 屋顶检修口/天线/HVAC/双日间油箱）、后侧锅炉附房 + 双烟囱、左山墙窗带/百叶/外露钢架/低位管架、后墙侧门与百叶
- 网格：LOD0 8,504 tris / 5,098 verts；LOD1 4,250 tris；LOD2 456 tris；单网格多材质槽 9 个（LOD1 无 Wood/Canvas，LOD2 精简）
- 包围盒（Blender）：X -3.92..4.102，Y -2.46..2.56，Z 0..5.02；Unity 运行时 0.92 缩放后 bounds 约 7.38×4.62×4.62 m
- 碰撞体：root BoxCollider center (-0.091, 0.050, 2.510)，size (8.022, 5.020, 5.020)（FBX 轴本地空间）
- LODGroup：3 级，阈值 0.30 / 0.10 / 0.03（由首跑 0.50/0.18/0.05 调整）
- 旧资产：R2/R3/R4 及原 FBX/材质/贴图均未修改或删除；P1Base 对 ArmorFactory 采用 R5 → R4 → R3 → R2 回退

### 2.2 贴图与材质
- 31 张 PNG：`Assets/GreyRidge/Art/Textures/Buildings/R5/V14/`（Body 2048、Roof/Concrete 1024、其余 512；含 Base/Normal/Mask）
- Mask RGBA 规范：`R=Metallic, G=AO, B=1.0, A=Smoothness(=1-Roughness)`
- 13 个材质：`Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R5/V14/*.mat`（Body_Blue/Red、Roof_Blue/Red、Stripe_Blue/Red、Concrete、Concrete_Red、Metal、Dark、Wood、Canvas、Glass；URP/Lit，`_Metallic=1`、`_Smoothness=1`、`_SmoothnessTextureChannel=0`、`_GlossMapScale=1`、keywords `_METALLICSPECGLOSSMAP|_NORMALMAP|_OCCLUSIONMAP`，`_MetallicGlossMap` 与 `_OcclusionMap` 共用 Mask）
- Unity 导入：Standalone BC7；Android ASTC_4x4；Android 最大尺寸 Body 1024、Roof/Concrete/Metal 512、其余 256
- PC BC7 回读通道核验（setup 日志）：11 个 Mask 的 R/A 平均差异显著且相关正常（如 Body Mask: corrR=0.9907, corrA=0.9110, meanR=20.54, meanA=91.57, maeR=0.80, maeA=0.59；Metal Mask: meanR=212.90, meanA=84.58；Concrete Mask: meanR=4.99, meanA=29.39），未发现 R/A 互换；B 通道为常量 1.0（corrB=0 属常量通道所致）
- **未验证**：Android ASTC 实际压缩数据的通道一致性（未构建/未读取 Android 平台压缩数据）

### 2.3 运行时接入（最小改动）
- `P1Base.cs`：ArmorFactory 优先加载 `P1Buildings/R5/ArmorFactory_R5`，variant="R5"，0.92 缩放；`ChimneyLocal` / `DamageSmokeLocal` 增加 variant 重载并保留旧变体坐标；`TickAmbient` 传入 `modelVariant`
- `P1BaseArt.cs`：`bldMatSub` 增加 `R5/V14/` 分支
- 运行日志实证：`[P1BaseArt] BLD_REMAP team=0 sub=R5/V14/ slots=24 pbr=24 fallback=0`；`ModelMesh` 下 LOD0/1/2 渲染器均存在，bounds 与 0.92 缩放相符

## 3. 测试与构建

- 编译：Unity 6000.7.0f1（batchmode）脚本编译成功（仅既有/性质警告 UAL0010/UAL0013/CS0414）
- `GRDev01V14R5Setup.SetupFromCLI`：运行成功，31 张贴图导入设置、13 个材质重建、Prefab 保存、11 个 Mask 通道检查、JSON 报告写出（`setup_verification.json`）
- `GRDev01V14R5Lab.RunFromCLI`（PC）：16/16 张 1600×900 渲染，全部 check=PASS（非全黑/有效方差），场景真实使用 URP/Lit、PC_RPAsset、P1PostFx_Profile
- `P1ProdCapture`（PC，真实 PlayMode）：8 张 1920×1080 截图（01–04、06–09），包含 R5 工厂外观、生产队列中、产出坦克、科研中心；`05_hud_prod_panel` 因 batchmode 屏幕后缓冲为空被原工具记为 HUD_SHOT_EMPTY；红方 AI 建厂等待段因批处理帧率使游戏时钟极慢（约 10 分钟游戏内约 57 s，日志 frame_id≈3180），为控制资源消耗终止进程，未产出 10–12 号截图
- 未执行：EditMode/PlayMode 自动化测试套件、Windows PC 构建、Android 构建、Android 真机运行（无真机则状态为 BLOCKED）

## 4. 视觉质量（以真实 Unity 画面为准，自评不等于 ChatGPT 裁定）

已改善：
- 相较旧 R4 小厂房，R5 具备完整工业建筑构成与更可信的屋顶/山墙/附楼/锅炉房轮廓，立边咬合屋面、采光板、HVAC、爬梯、装卸平台与卷帘门在近景可读
- 蓝/红双方配色一致；Unity 光照下的金属屋面高光较克制，混凝土基座接地明确；24 个材质槽全部命中且无回退

已知缺陷（必须保留给独立审查）：
1. **体量仍偏紧凑、局部盒感**：标准 RTS 视角下主要读到屋顶与蓝灰色块，墙面细节占比小；与商业级写实 RTS 资产相比仍有差距，尤其左侧山墙和附楼侧墙偏大面积平板，缺少更丰富的结构层次与工业管线/破损/设备外露细节
2. **阴影侧材质可读性弱**：附楼侧墙与锅炉房背光面在 PC 光照下接近深蓝黑色，贴图细节与法线层次难辨认
3. **Base 贴图斑驳/锈点观感偏碎**：墙面/屋面局部大块灰斑与红色锈点在高光下略显噪点化，真实感与整洁度需要美术指导取舍
4. **真实战斗场景环境重叠待核实**：PlayMode 截图中 R5 右侧紧邻一块旧场景橙色平顶体块（R5 Lab 单独渲染无此物体，R5 自身网格/材质槽与日志均不含该体块；初步定位为北侧既有聚落/棚屋与 `P1ProdCapture` 固定摆放位 (40,64)/(46,68) 在画面中重叠），下一轮需核实坐标并调整演示摆放或环境清理，避免误判为 R5 资产缺陷
5. **数据注记**：`lab_render/render_metadata.json` 中 `activeTris=13210` 为三个 LOD 渲染器三角面之和（8504+4250+456），并非 GPU 实际绘制面数；实际 LOD0 面数以 FBX manifest 为准
6. **未做 Android 真机/构建验收**；未在 Unity 中跑完整自动化测试；未测 FPS/DrawCall/GPU 耗时

## 5. 工程保护情况

- 原正式工程分支：`wp/integrate-v035`（未改）
- 原正式 HEAD：`90dde4078dbe311ead4e6c92a214cd12d2270012`（未改）
- 原工作区：37 条未提交状态完整保留，917/917 文件 SHA-256 收尾复核一致（见 `00_BASELINE/post_dev_work_formal_protection_verification.json`）
- 新开发分支：`dev/gr-dev-01-production`（从基线 HEAD 建立，未 Push、未 Merge、未 Rebase 正式工程）
- 是否影响原工作区：否；所有构建/测试/渲染仅在独立 worktree 执行

## 6. 下一轮工作（不等待普通子任务重复授权）

1. 根据 ChatGPT 独立审查意见继续修 R5 结构层次（山墙、附楼侧墙、屋面/墙面材质对比与阴影侧可读性），必要时提高几何/贴图表现而非堆面数
2. 补齐 Android ASTC 通道一致性实测与 PC/Android 性能采样；跑 EditMode/PlayMode 测试与 PC 构建
3. 建立 PC/Android UI 样板（统一设计系统、PC 独立布局、Android 独立布局与触控验证）
4. 核实并处理 PlayMode 固定摆放位与既有聚落体块重叠；补拍含 HUD 的真实运行证据（需要非 batchmode 或可读后缓冲的抓拍方案）