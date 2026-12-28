# GR-DEV-01 ROUND 2 — 最终执行报告

- 项目：灰脊战线 Grey Ridge（Unity 6000.7.0f1，Windows 10，NVIDIA Quadro K4100M）
- 执行主体：Doubao Work MainAgent（唯一 MainAgent，无子智能体）
- 执行日期：2026-12-28（UTC+8）
- 开发 worktree：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`，Round1 基线 HEAD `bf3bf4408ae5305ae3b333c42edfa8251a5e47b1`，Round2 本地提交 **`6e826fb7559ac675444996f23e02c4a7de9cbe1c`**（提交后工作区干净，dirty 0）
- 公开审查分支/目录：`gr-dev-01-round2` / `GR_DEV_01_ROUND2/`
- 审查入口：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round2/GR_DEV_01_ROUND2`

> 本报告只陈述可核验事实与已知问题；**不自行签署美术 PASS、UI PASS 或技术 PASS**，所有结论交由 ChatGPT 独立审查。

---

## 1. 整体状态

- **执行状态**：Round 2 已按执行令完成一轮实质开发并发布公开证据；A 轨 R5.1 候选资产、B 轨 PC/Android uGUI 样板、C 轨自动化测试/Windows 构建/Windows Player 实跑/性能/**Android Release APK 构建与结构核验**均已产出真实产物与运行记录。
- **Android 构建结果**：Release（`Build Options=None`）、IL2CPP、ARM64、ASTC 的 APK 构建 **Succeeded**（0 error，14 warnings），产物 186,226,460 bytes，SHA-256 `44384b1a5b3081fccdbb667a9f6d00f9f4be8d37b20008e7c83937bfafd7fb3f`；`aapt2`/`apksigner`/`zipalign` 结构核验通过（v2 签名、16KB 页对齐、arm64-v8a）。签名使用 Unity 默认 Debug Keystore（仅开发 QA）。真机运行仍 **BLOCKED**（无设备）。详见第 10 节。
- **待独立审查**：R5.1 视觉是否达到写实军事工业标准、PC/Android UI 样板是否达到 GR-A-01 标准，均由独立审查判定；技术测试通过不等同于美术/UI PASS。
- **已如实标注的限制**：Android 真机验证 `BLOCKED`（`adb devices` 无设备）；Windows Player 的 CPU/GPU 帧时间与纹理内存指标返回 `-1`（非 Development Player 不可用）；Android UI 为 Editor PlayMode 1600×720px（800×360dp）模拟指针验证；UI 瞬时 toast 峰值与规范预算外小地图折叠键存在指标张力（第 7 节）。
- **未发生**：未修改正式工程、未 Push/Merge/Rebase 正式工程、未删除/覆盖 R5/R4/R3/R2 历史资产、未用 AI 修图或后期合成冒充游戏画面、未吞异常或关闭日志。

---

## 2. 工程保护

### 2.1 正式工程（全程未改动）

复核记录：`C_TECH/protection/protection_verification.json`（由 `SRC/round2_protection_verify.py` 重新计算生成）。

| 项目 | 基线（Round1） | Round2 复核 | 结果 |
|---|---|---|---|
| 分支 | `wp/integrate-v035` | `wp/integrate-v035` | 一致 |
| HEAD | `90dde4078dbe311ead4e6c92a214cd12d2270012` | 同左 | 一致 |
| `git status --short` 条数 | 37 | 37 | 一致 |
| 工作区文件哈希条目（`formal_workspace_file_hashes.csv`） | 917 | 917 全部重算 | 0 缺失，0 不符 |
| `formal_matches_baseline` | — | — | **true** |

- 未执行 `git reset --hard`、`git clean -fd`、删除 Library、清空 Assets/ProjectSettings、覆盖正式工程工作区、未授权 Push/Merge/Rebase 正式工程。
- 开发 worktree 位于独立目录 `E:\Game_AI_Agent\GreyRidgeGame_DEV01`，Round2 改动仅在隔离分支本地提交（见第 14 节）。

### 2.2 历史资产保护

- R5 上一轮资产（`P1Buildings/R5/`、`Materials/R5/V14/`、`Textures/Buildings/R5/V14/`）完整保留；R5.1 使用独立目录 `P1Buildings/R5_1/`、`Materials/R5_1/V14/`、`Textures/Buildings/R5_1/V14/`。
- 运行时加载优先级在隔离分支中调整为 **R5_1 → R5 → R4 → R3 → R2**，回退链保留（`P1Base.cs`、`P1BaseArt.cs`）。
- R2/R3/R4 历史资产未删除、未移动、未覆盖。

---

## 3. R5.1 实际成果

### 3.1 独立资产与接入

资产清单：`A_V14_R51/R51_ASSET_MANIFEST.json`（共 52 个文件，全部带 SHA-256）；接入核验：`A_V14_R51/setup_verification.json`。

| 类别 | 数量 | 说明 |
|---|---:|---|
| Prefab | 1 | `ArmorFactory_R5_1.prefab`，独立 LODGroup，阈值 `0.14 / 0.065 / 0.01`，fade None，BoxCollider size `(8.022, 5.075, 5.02)` |
| FBX | 3 | LOD0 / LOD1 / LOD2 独立 FBX（+3 个 LOD JSON 统计） |
| 材质 | 13 | `M_Bld{Body_Blue,Body_Red,Roof_Blue,Roof_Red,Stripe_Blue,Stripe_Red,Concrete,Concrete_Red,Metal,Dark,Wood,Glass,Canvas}.mat`，R5.1 专用材质目录 |
| 贴图 | 31 PNG + manifest | 重新生成/修订的 BaseColor / Normal / Mask（R=Metallic, G=AO, B=1, A=Smoothness 打包约定不变） |
| 网格规模（各 Mesh 预算，非 GPU 相加） | — | LOD0 11,610 tris / 9 mats；LOD1 6,732 tris / 7 mats；LOD2 640 tris / 8 mats |

### 3.2 结构返工（对应执行令 A2）

R5.1 由 `Tools/Blender/V14_ArmorFactory/build_r5_1/build_v14_r5_1.py` 重新生成（Blender 4.2 后台），保持 R5 占地/接口/体量基准，按真实工业结构增补：

- **混凝土基础/檐口过渡**：左山墙与后墙勒脚压顶、山墙柱下混凝土独立基础、前后檐沟、檐口牛腿/椽尾、后侧落水管，闭合墙体—屋面缝隙。
- **左侧山墙**：全高门窗侧柱/窗台柱、腰带梁/窗台梁/窗楣梁/檐口梁、下部覆板分缝、左跨进风百叶、右跨竖向桥架/线槽并在檐下转折、山墙檐口钢端框支架。
- **附楼东立面（x=+3.78）**：混凝土墩+钢立柱将 3.55m 立面分跨；勒脚到覆板混凝土墙裙与钢腰带/顶梁；下部覆板分缝；东侧检修门（混凝土踏步、深色门框、门扇、观察窗、把手）；门上方高位排风百叶；女儿墙下带支架桥架与变压器柜竖向引下；后右角落水管。
- **后侧锅炉房**：锅炉披屋外围后侧钢框架、混凝土基础台、补给水箱、水箱→锅炉/烟囱的汇流管路、主厂房后墙→烟囱基座烟道、锅炉屋面泄压管、后墙电气控制柜。
- **正面装卸区**：装卸平台调平钢板+铰链+警示边标、卷帘门两侧橡胶防撞块、门上装卸信号灯、左跨消防水带卷盘、人员门右侧控制/接线箱及竖向套管线、雨棚前檐板+出线口、人员门踏步扶手。
- **屋面**：屋脊安全生命线立柱、檐沟出水口接入落水管、LOD0 专用细部（檐沟吊卡、柱脚底板/锚栓、落水管管卡、水箱液位计/阀门杆、装卸区地面导向条、卷帘门左侧控制箱及信号灯线缆、主烟囱爬梯立杆）。
- 所有新增几何绑定到既有结构（柱、梁、勒脚、门、檐口、烟囱、水箱）并有功能归属，未采用散点堆砌小零件。

### 3.3 材质返工（对应执行令 A3）

- `Tools/Blender/V14_ArmorFactory/build_r5_1/gen_textures.py` 重新生成 R5.1 全套 31 张贴图：区分钢板、混凝土、木材、玻璃、帆布、金属、屋面、深色钢构与阵营色带材质响应；重新检查/修订 BaseColor、Normal、Mask；压缩随机锈点，锈蚀集中到边缘/连接/排水区，采用宏观—中观—微观层次，降低无意义高频噪点。
- 中性测试环境（无雾、纯白主光+补光、无过度曝光）与阴天对照见 `A_V14_R51/lab/13_blue_neutral_front.png`、`14_blue_neutral_rear_shadow.png`、`20_blue_overcast_lighting.png`。
- 未采用整体提亮/漂白材料来掩盖问题；正式 PC 场景的全局光照设置未做未经验证的大改（`PC_RPAsset` / `Mobile_RPAsset` / URP GlobalSettings 的 diff 为 Unity 6000.7 序列化版本升级与构建默认项，未修改场景灯光/后处理参数）。

### 3.4 光照与阴影检查（对应执行令 A4）

- 在 Lab 内分别做 **标准 / 阴天 / 中性** 三套受控照明对照（主光方向、补光方向/强度、环境光、阴影强度、雾），用于单独检查贴图 BaseColor/Normal/Mask 与阴影侧可读性；详见 `lab/render_metadata.json` 与截图 `13/14/20`。
- 正式 PC 场景 PlayMode 截图（`A_V14_R51/playmode/`）仍采用游戏原有场景光照；未对其它场景资产做全局光照修改。

### 3.5 尺度与 RTS 镜头兼容（对应执行令 A5）

- 保持 R5 功能/占地/接口；运行时对 R5_1 采用与 R3/R4/R5 相同的 0.92 缩放：R5.1 成品包围盒约 `8.02×5.02×5.07m`，缩放后约 `7.38×4.62×4.67m`，与 8m 格网、6.4m 场地底板、坦克/人员比例保持一致（`A_V14_R51/playmode/12_playmode_r51_tank_scale_comparison.png`）。
- 标准 RTS 镜头（`02_playmode_r51_armor_rts_standard.png`、`03_playmode_r51_armor_mid_oblique.png`）检查轮廓、体量层级与战场融合。

### 3.6 证据文件

- **Lab 20 张**：`A_V14_R51/lab/01..20_*.png` + `render_metadata.json` + `lab.log`（标准 RTS、中距斜俯视、正立面、左山墙、附楼东侧、后侧锅炉房、屋顶设施、低角度、LOD1/LOD2、强制 LOD2 近景、中性/阴天对照、蓝红各角度）。
- **PlayMode 13 张**：`A_V14_R51/playmode/01..13_playmode_r51_*.png` + `round2_capture_play.json`（蓝方集群、标准 RTS、中距斜俯视、正面/左山墙/附楼/后侧锅炉/屋顶近景、蓝红对比、LOD1 远景、LOD2 极远、坦克比例、集群生产状态）。
- 所有图均为 Unity 真实渲染的 1280×720 PNG，无 AI 修图/合成。

---

## 4. R5.1 视觉问题（未自签 PASS）

以下问题如实保留，不因测试通过而掩盖：

1. **阴影侧仍偏冷/偏蓝**：正式 PC 场景阴影侧在部分角度仍有冷色偏移；Lab 中性/阴天对照用于定位但未以整体提亮或过饱和掩盖。
2. **远景材质/轮廓仍受 RTS 视角限制**：极远正交（ortho 130）LOD2 仅保证剪影可读（坡屋顶/主厂房/附楼/烟囱），细节不可辨；中远景覆板高频细节仍偏软。
3. **近景细部精度上限**：新增结构（桥架、管路、门、水箱、落水管、生命线等）为硬表面工程化几何，但与专门手工制作的高精度 3A 建筑资产相比，小倒角/焊缝/铭牌/破损等次级细节仍有限。
4. **整体色调一致性**：红蓝双方与不同角度之间屋面/墙面材质区分在标准 RTS 下可读，但阴影面与受光面反差仍可在独立审查中进一步收紧。
5. 以上仅列为待审查事实，**不自行给出美术 PASS 或 FAIL 结论**。

---

## 5. LOD 验证（对应执行令 A6）

完整调查：`A_V14_R51/verdicts/A6_LOD2_investigation.md`；运行数据：`round2_capture_play.json` → `lod_diagnostics`、`lab/render_metadata.json`。

### 5.1 结论

Round1 的 `10_blue_lod2_vfar.png` 几乎无建筑，**不是** LOD2 丢失、Renderer 禁用、Bounds/轴向错误、材质丢失或相机未对准。原因是旧 R5 Lab LOD2 阈值（0.09/0.045/0.008）与相机相对高度使 LOD2 在极远景只占极小像素，加之旧 LOD2 网格过简、Lab 雾色低对比。R5.1 重做 LOD2 并调整阈值后，真实运行中可证明 LOD2 激活且剪影可读。

### 5.2 实测数据（PlayMode 真实运行，PC 质量，LOD Bias=2）

| 截图 | 相机目标 / pitch / yaw | 相机相对高度 | 正交尺寸 | 有效相对高度 | 激活 LOD | 实际可见 Renderer | 当前绘制三角形 | Renderer 状态 |
|---|---|---|---:|---:|---:|---|---|---:|---|
| `10_playmode_r51_lod1_far_ortho64` | `(34.75, 0.60, 65.50)` / 50° / 10° | 29.71m | 64（projected 0.0584） | 0.1168 | **LOD1** | LOD1 可见（LOD0/2 不可见） | **6,732** | 三级 enabled=true，activeInHierarchy=true |
| `11_playmode_r51_lod2_vfar_ortho130` | 同上 | 29.71m | 130（projected 0.0287） | 0.0575 | **LOD2** | LOD2 可见（LOD0/1 不可见） | **640** | 三级 enabled=true，activeInHierarchy=true |

- LODGroup 阈值：`0.14 / 0.065 / 0.01`，fade None。
- 激活 LOD 判定不是推测：在同一相机下逐个开关 Renderer 做像素差分（LOD1 隔离 MAD `[0.0095, 0, 0.0274]`，LOD2 `[0.0071, 0.0062, 0]`），直接证明实际绘制者。
- 相机 `LookAt` 指向建筑实际落点 `(34.75, 0.60, 65.50)`；正交 64/130 可见建筑，无意外视锥剔除；材质 Opaque 未丢失；无导入轴向问题。
- **口径声明**：`11,610 / 6,732 / 640` 是各 LOD Mesh 预算，**不**相加称 GPU 实际绘制面数；当前激活 LOD 的绘制三角形分别记录为 6,732 与 640。
- 附加证据：`12_blue_lod2_forced_near.png`（强制 LOD2 近景，可审查 LOD2 几何形态）与 `lab/12_blue_lod2_forced_near.png`。

---

## 6. PC UI 实际成果（B 轨）

### 6.1 旧 IMGUI 检查与保留

- 保留既有 `P1BattleManager`、`BaseSystem`、命令/输入/资源/生产队列/科技/小地图等业务逻辑；旧 IMGUI 未删除，PC 未带 `-p1ugui` 时仍可回退使用。
- 新 uGUI 层通过窄桥接读写同一套状态（`QueueUnit`、`BeginPlacement`、`TryPlaceAt`、`StartResearch`、squad/tank 选择等），不是静态展示壳子。

### 6.2 统一设计系统实现

主实现：`Assets/_Project/Scripts/Runtime/P1/P1UgUiLayer.cs`（约 995 行，纯代码构建 uGUI，无第三方资源包）。实际实现内容：

- **字体**：动态 OS 字体回退链 `Noto Sans CJK SC / Noto Sans SC / Source Han Sans SC / Droid Sans Fallback / Microsoft YaHei / SimHei / PingFang SC / Arial Unicode MS`（最终回退 LegacyRuntime.ttf），中文清晰可读。
- **色彩**：克制军事写实色板（`PanelBg #0D1317E0`、`PanelBg2 #162027E8`、`Line #2A3941`、`TextMain #E9EEF0`、`TextMuted #A7B5BA`、蓝方 `#3F86C6/#6FB4E8`、红方 `#C95642`、警示 `#D3A84B`、按钮 idle/selected/warning 三态），无花哨装饰。
- **组件**：统一面板、按钮（选中/禁用/警示反馈）、资源条、单位/建筑信息块、生产队列、建造/科技进度条、状态提示、瞬时 toast 提示、选中高亮、小地图 RawImage（实时纹理）、tooltip/说明文字。
- **PC 独立布局（1920×1080）**：顶部资源/状态栏，左侧选中单位/建筑信息与命令区，右侧可切换生产/建造/科技面板，右下角小地图，底部/中部放置模式提示，必要状态提示与 toast。
- **真实数据连接**：资源（补给/人力）、选中单位（步兵班等）、选中建筑（`Blue_ArmorFactory` 等）、生产队列（主战坦克/火炮等，队列计数与进度）、建造放置（`BeginPlacement`/`TryPlaceAt`）、施工状态、科技研究、战斗/生产状态提示、小地图实时刷新。
- **真实输入**：Windows Player 实跑中 6 次按钮点击 `handled=true`；另在 Editor PlayMode 捕获 8 张不同状态（见 6.3）。

### 6.3 PC 布局实测指标（GR-A-01，1920×1080，核心战区 746,496 px²）

数据源：`B_UI/ui_metrics.json/.md`（由 `B_UI/PC/ui_layout_pc_*.json` 运行 dump 复算）。

| 状态 | HUD 并集 px² | 占全屏 | 核心区遮挡 | 阈值 | 判定 | 最小控件 | 尺寸不达标 |
|---|---:|---:|---:|---:|---|---:|---:|
| P0 初始战场 | 84,520 | 4.08% | 0.00% | ≤5% | PASS | 44px | 0 |
| P1 选中单位 | 201,400 | 9.71% | 0.00% | ≤10% | PASS | 44px | 0 |
| P2 选中建筑 | 198,760 | 9.59% | 0.00% | ≤10% | PASS | 44px | 0 |
| P3 生产面板 | 501,992 | 24.21% | 0.00% | ≤30% | PASS | 36px | 0 |
| P4 放置模式 | 457,512 | 22.06% | 0.00% | ≤30% | PASS | 36px | 0 |
| P4 已放置蓝图 | 501,992 | 24.21% | 0.00% | ≤30% | PASS | 36px | 0 |
| P5 科技面板 | 501,992 | 24.21% | 0.00% | ≤30% | PASS | 36px | 0 |

- 全部 7 个状态 **核心区遮挡 0%**、**尺寸不达标控件 0**、面积均低于阈值（7/7 PASS）。
- 截图（`B_UI/PC/`）：`pc_01_battle_initial.png`、`pc_02_unit_selected.png`、`pc_03_building_selected.png`、`pc_04_production_panel.png`、`pc_05_production_queue_active.png`、`pc_06_placement_mode.png`、`pc_07_placed_blueprint.png`、`pc_08_tech_panel.png`；配套 7 份 `ui_layout_pc_*.json`、`ui_events_pc.jsonl`、`round2_capture_ui_pc.json`。

### 6.4 Windows Player 真实点击验证（同一套 PC uGUI）

- 运行记录：`C_TECH/build_pc/runtime_verify/pc_verify.json`，日志 `pc_verify.log`。
- 启动参数含 `-p1ugui -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -force-d3d11`；结果 `allOk=true`，11 项检查全通过（详见第 9 节）：uGUI 激活 `layout=pc 1920x1080`、选中步兵班、选中 `Blue_ArmorFactory`、打开生产面板、下达坦克队列（supply 1110→960）、6.77s 后坦克实际下线（0→1）、基础战斗造成红方总血量 560→540。
- 6 次点击（`pc_squad_btn`、`pc_cmd_4`、`pc_bld_cycle`×2、`pc_bld_build`、`pc_prod_tank`）全部 `handled=true`；对应 6 张 1920×1080 截图（`pc_r2_01..06_*.png`）。

### 6.5 PC 已知问题

- PC uGUI 当前为**通过 `-p1ugui` 启用**的正式样板，尚未替换为无参数默认 UI（旧 IMGUI 保留默认）；是否切换默认属于下一阶段决策。
- 按钮图标未引入专用位图图标集，以中文标签+色条/几何块为主；`pc_08_tech_panel` 右侧面板标题仍为「生产与建造」，未针对科技页单独换标题；部分冷却/禁用态视觉层级仍可增强。
- 仅按 1920×1080 采样；16:9 以外分辨率与 DPI 缩放的 PC 适配未在本轮验证。

---

## 7. Android UI 实际成果（B 轨）

### 7.1 独立布局与交互

- 独立 `BuildAndroid()` 布局，CanvasScaler 参考分辨率 **800×360dp**（非 PC 缩放）；UI 基于屏幕安全边距自布局，底部控件缓冲 24dp 起、生产 Sheet 底部 124dp。
- 结构：顶部资源/状态栏、左侧圆形 FAB 动作入口、单位/建筑选择摘要条、生产/建造/科技底部 Sheet（可打开/关闭）、放置模式底部操作条（确认/取消/旋转等三按钮，实测尺寸 120×64dp / 170×64dp / 112×64dp）、可折叠小地图、瞬时 toast 提示、触控目标最小 48–56dp。
- 真实数据连接与 PC 共用同一 `P1UgUiLayer` 桥接：初始资源、单位选择、建筑选择、生产 Sheet（队列/按钮实际触发 `QueueUnit`）、放置模式（`BeginPlacement`/`TryPlaceAt`/取消）、科技 Sheet。
- 捕获由 Unity Editor PlayMode（1600×720px = 800×360dp）通过 EventSystem 模拟指针完成；**不是 OS 真触控、不是真机**。

### 7.2 Android 布局实测指标（GR-A-01 §4.2 四态汇总，按面积判定）

数据源：`B_UI/ui_metrics.json/.md`（由 `B_UI/Android/ui_layout_android_*.json` 复算；稳态并集不含瞬时 toast）。

| 状态 | HUD 稳态并集 dp² | 占全屏（稳态） | 含瞬时 toast | 阈值 | 稳态判定 | 含 toast | 最小控件 | 底部缓冲 | 尺寸不达标 |
|---|---:|---:|---:|---:|---|---|---:|---:|---:|
| A0 初始 | 32,416 | 11.26% | 11.26% | ≤12% | PASS | PASS | 56dp | 24.0dp | 0 |
| A1 选中单位 | 53,216 | 18.48% | 22.76% | ≤20% | PASS | 略超 (+2.76pp) | 56dp | 28.0dp | 0 |
| A2 选中建筑 | 49,632 | 17.23% | 21.51% | ≤20% | PASS | 略超 (+1.51pp) | 56dp | 28.0dp | 0 |
| A3 生产 Sheet | 104,160 | 36.17% | 40.44% | ≤40% | PASS | 略超 (+0.44pp) | 48dp | 124.0dp | 0 |
| A2-P 放置子态 | 53,216 | 18.48% | 22.76% | ≤20% | PASS | 略超 (+2.76pp) | 56dp | 24.0dp | 0 |

- 稳态 5/5 PASS；全部 0 个尺寸不达标控件。A3 稳态含规范预算外的地图折叠键（56×56dp = 3,136dp²；去除此键为 101,024dp² = 35.08%）。
- **已知 UI 细节/规范张力（如实记录，不自签 PASS）**：
  1. 瞬时 toast 条（实测 880×56px = 440×28dp）出现时，A1/A2/A3/A2-P 并集面积略超阈值 0.44–2.76pp；toast 为 1.5s 级瞬时反馈，稳态无此问题，但按严格峰值口径未达标。
  2. 规范预算外的小地图折叠键（56×56dp）在 Android 各态实际存在；A0 的中央 60%×60% 相交 3.02% 来自规范自身 FAB 与核心带 8dp 几何重叠（PC 的 0% 核心遮挡规则未套用 Android；按面积+控件尺寸判定）。
  3. 长时操作疲劳、115%/130% 字号缩放、安全区（刘海/挖孔/手势条）真机表现未验证。
- 截图（`B_UI/Android/`）：`a_01_initial.png`、`a_02_unit_selection.png`、`a_03_building_selection.png`、`a_04_production_panel.png`、`a_05_production_queue_active.png`、`a_06_touch_placement_mode.png`、`a_07_touch_after_placement_cancel.png`；配套 5 份 `ui_layout_android_*.json`、`ui_events_android.jsonl`、`round2_capture_ui_android.json`。

### 7.3 真机状态

- **Android Release APK 已构建成功**（见第 10 节：IL2CPP/ARM64/ASTC、v2 签名、16KB 对齐），但 `adb devices` 无设备且未连接真机，因此安装/运行/触控/安全区/多指/长时疲劳验收仍 **BLOCKED**，不以 Editor 模拟指针或模拟器替代真机验收。证据：`C_TECH/build_android/android_device_and_toolchain.txt`、`C_TECH/build_android/android_verification.md`。

---

## 8. 自动化测试

完整 XML 与汇总：`C_TECH/tests/editmode_results.xml`、`playmode_results.xml`、`test_summary.json`。

| 套件 | 总数 | 通过 | 失败 | 跳过 | 结果 |
|---|---:|---:|---:|---:|---|
| EditMode | 370 | 370 | 0 | 0 | 全通过 |
| PlayMode | 71 | 71 | 0 | 0 | 全通过 |

- EditMode 包含新增 `P1Round2V14R51EditModeTests`（8/8 通过：R5.1 资源加载、LOD 数据/阈值、材质槽映射、贴图通道与导入器设置、Prefab/Collider 尺度、回退链等）。
- PlayMode 覆盖生产/科技/三座工厂/基地摆放/战斗等既有回归；首轮 7 项失败均因 A7 新增 `overlaps_env_prop` 阻挡测试中旧硬编码落点，已同步更新测试落点后重跑 **71/71**。
- **口径**：这是 EditMode + PlayMode 自动化测试全量结果，不等同于整体游戏或美术/UI 验收 PASS。

---

## 9. Windows PC 构建与实跑

### 9.1 构建

记录：`C_TECH/build_pc/pc_build_record.json`。

- 入口：`GreyRidge.Editor.VisualProduction.GRDev01Round2Build.Run -grr2build pc`；Unity 6000.7.0f1 batchmode。
- 结果：`Succeeded`，`totalErrors=0`，`totalWarnings=0`，耗时 859.5s（含首次 URP shader 变体编译）。
- 产物：`Builds/Round2/PC/` — 196 个文件，合计 **556,648,945 bytes**；主程序 `GreyRidgeFrontline_R2_Win64.exe`，575,488 bytes，SHA-256 `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`。
- 版本/标识：`bundleVersion 0.41-dev-round2`，`AndroidBundleVersionCode 41`，Standalone 应用标识 `com.greyridge.frontline`，默认分辨率 1920×1080，`runInBackground=1`、`resizableWindow=1`、`fullscreenMode=3`（窗口化）。
- 构建排障记录：初版 `GRDev01Round2Verify.cs` 在 Player 编译遇到 `ScreenCapture` CS0103、`GetInstanceID()` CS0619、`P1OrderSource` 不可见、`P1OrderSource.Player` 不存在等编译问题，逐一改为 `ReadPixels+EncodeToPNG`、`GetHashCode()`、移除仅 Editor/测试可见引用、改用 3 参 `IssueOrder(P1UnitMode.Attack, targetPos, _mgr)` 后构建成功；未禁用日志或跳过错误。

### 9.2 Windows Player 真实运行验证

记录：`C_TECH/build_pc/runtime_verify/pc_verify.json`、`pc_verify.log`、6 张截图（`pc_r2_01_mainmenu.png` 至 `pc_r2_06_combat.png`）。

- 启动参数：`-p1ugui -grr2VerifyOut <out> -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -force-d3d11 -logFile <log>`；进程退出码 **0**，`allOk=true`。
- 11 项检查全部 `true`：
  1. `scene_loaded`：活动场景 `01_GreyboxBattle`
  2. `ugui_active`：`layout=pc 1920x1080`
  3. `armor_factory_built`：`Blue_ArmorFactory state=2`（建成）
  4. `armor_r51_variant`：`variant=R5_1`（运行时确实加载 R5.1）
  5. `old_capture_spot_blocked`：`(40,64)` `valid=False reason=overlaps_env_prop`
  6. `ui_select_squad`：选中 `selectedSquad=0`
  7. `ui_select_armor_factory`：选中 `Blue_ArmorFactory`
  8. `ui_production_panel_open`：`pcPanelOpen=True`
  9. `ui_queue_tank`：队列=1，队首=101，补给 `1110->960`
  10. `production_tank_rolled_out`：产坦克 `0->1`，用时 6.77s，队列归零
  11. `basic_combat_damage_observed`：红方总血量 `560->540`，用时 0.627s
- 玩家日志 `pc_verify.log` 与 `pc_verify_player.log` 的异常关键词（`NullReferenceException|ArgumentException|MissingReferenceException|StackOverflow|error CS`）计数 **0**。
- 截图均来自 Windows Player 实跑：主菜单、初始战场、多建筑、生产队列、坦克下线、战斗；均 1920×1080，未见 uGUI 缺失或大面积遮挡。

---

## 10. Android 构建及真机状态

详细记录：`C_TECH/build_android/android_verification.md`、`apk_verification_raw.txt`、`android_build_record.json`、`r51_texture_importer_audit.json`、`android_device_and_toolchain.txt`、`unity_round2_build_android.log`。

### 10.1 构建结果

| 项目 | 结果 |
|---|---|
| 构建入口 | `GRDev01Round2Build.Run -grr2build android -grr2buildOut <dir>`（Unity 6000.7.0f1 batchmode） |
| 结果 | **Succeeded**，`totalErrors=0`，`totalWarnings=14`，`buildSeconds=3793.9`（约 63 分 14 秒；attempt2 由 Unity PID 6092 完整执行） |
| Build Options | `None (Release)`（非 Development） |
| 后端/ABI/图形 API | IL2CPP / ARM64（`arm64-v8a`）/ OpenGLES3; Vulkan |
| 场景 | `00_MainMenu.unity`、`01_GreyboxBattle.unity` |
| 最小/目标 SDK | minSdk 29，targetSdk 36，compileSdk 36 |
| 应用标识/版本 | `com.greyridge.frontline`，versionCode 41，versionName `0.41-dev-round2`，应用名「灰脊战线」 |
| APK 路径（开发工作区） | `Builds/Round2/Android/GreyRidgeFrontline_R2_v0.41-dev_arm64_release.apk` |
| APK 大小 / SHA-256 | **186,226,460 bytes** / `44384b1a5b3081fccdbb667a9f6d00f9f4be8d37b20008e7c83937bfafd7fb3f` |
| 启动 Activity | `com.unity3d.player.UnityPlayerActivity` |
| 签名 | `apksigner`：**Verifies**；v1=false，**v2=true**，v3/v3.1/v4=false；证书 `C=US, O=Android, CN=Android Debug`，SHA-256 `d86e7406e84a1ee44ae5c77c3f3033c3e6a31f2532dc02dbb6b9c5d26cb8a570`，RSA 2048；**Debug Keystore，`useCustomKeystore=false`，仅开发 QA，不是商店发布签名** |
| 对齐 | `zipalign -c -P 16 -v 4` 退出码 0，1037 条条目全部通过，末行 `Verification successful`（含 16KB 页对齐） |
| ZIP 结构 | 1035 条目，未压缩 371,837,729 bytes，压缩后 186,045,174 bytes |
| 原生库（arm64-v8a） | `libil2cpp.so` 53,277,256 bytes、`libunity.so` 21,434,896 bytes、`lib_burst_generated.so` 418,848 bytes、`classes.dex` 270,944 bytes |

### 10.2 ASTC 纹理压缩核验

1. **构建配置**：日志 `ANDROID_BUILD_START ... backend=IL2CPP abi=ARM64 gfx=OpenGLES3,Vulkan subtarget=ASTC options=None(Release)`。
2. **导入器审计**（`r51_texture_importer_audit.json`）：R5.1 全部 **31/31** 张贴图的 Android 平台覆盖格式为 **`ASTC_4x4`**；`androidMaxSize` 分布 256×16 张、512×11 张、1024×4 张（源尺寸 512/1024/2048，alpha 按源记录）；编辑器/PC 平台为 BC7。
3. **APK 内容探查**：`assets/bin/Data/` 中哈希命名数据分片经 Unity `binary2text.exe` 解析样本可识别为 `ClassID 28 (Texture2D)` 对象；但发布包剥离 TypeTree，无法逐字段输出 `m_TextureFormat`，**不宣称已逐张字节级解码 ASTC 块**。ASTC 结论基于构建 subtarget 配置 + 31 张导入器覆盖，仍待真机 GPU 渲染最终确认。
4. **字段说明**：`android_build_record.json` 的 `androidBuildSubtarget` 为构建结束写记录时读到的 `Generic`（Unity 构建后刷新导入缓存重置），以构建启动日志的 `subtarget=ASTC` 为准。

### 10.3 构建警告与限制

- **14 条警告**（无 error）：既有 C# 警告 CS0108/CS0219/CS0618/CS0414；UAC0009（`DEVELOPMENT_BUILD` 已弃用）、UAC1001（`P1Unit.cover` 缺少 `[Serializable]`，Unity 自动补类型树）；Android 平台 `URP/Terrain/Lit` 与 `Hidden/URP/Terrain/Lit (Base Pass)` 全部 subshader 被剔除警告——Android 上若使用该 Terrain 着色器会回退，需真机确认地形表现。
- **Android 真机状态：BLOCKED**。`adb devices` 列表为空，`physical_device_count=0`；未连接真机，未执行安装/启动/运行截图/触控与安全区真机验证，未做 Android 设备性能测量；未用模拟器结果冒充真机。

---

## 11. 性能数据

数据源：`C_TECH/perf/pc_perf.json` / `pc_perf.md`（Windows Player `GRDev01Round2Verify` 3 秒采样，`GR_DEV01_ROUND2/`）。Android 无真机，设备性能测量 **BLOCKED**。

| 场景 | 帧数 | FPS | 帧均 ms | 帧最大 ms | 主线程 ms | CPU帧 ms | GPU帧 ms | DrawCalls | SetPass | 三角形（每帧） | 纹理内存 | 保留内存 B | Renderer | 材质数 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 空闲基地 `idle_base` | 179 | 59.64 | 16.77 | 25.79 | 16.82 | -1 | -1 | 563.5 | 69.7 | 1,561,518 | -1 | 568,131,584 | 670 | 180 |
| 多建筑 `multi_building` | 178 | 59.12 | 16.91 | 27.95 | 16.92 | -1 | -1 | 873.7 | 109.7 | 1,838,472 | -1 | 568,131,584 | 694 | 204 |
| 生产场景 `production` | 176 | 58.66 | 17.05 | 38.86 | 17.08 | -1 | -1 | 916.8 | 150.3 | 1,839,740 | -1 | 570,228,736 | 751 | 258 |
| 战斗场景 `combat` | 179 | 59.57 | 16.79 | 24.65 | 16.82 | -1 | -1 | 872.4 | 136.7 | 1,894,402 | -1 | 570,228,736 | 750 | 257 |

- 测试机：NVIDIA Quadro K4100M / Direct3D11 / 1920×1080 / Quality PC / lodBias=2。FPS 受垂直同步/帧率上限限制约 59。
- `DrawCalls`/`SetPass`/`三角形` 为 Unity `ProfilerRecorder` Render 类别每帧均值；三角形为引擎渲染统计（非 LOD Mesh 简单求和）。
- **不可用指标（未伪造）**：`cpuFrameTimeMs=-1`、`gpuFrameTimeMs=-1`（FrameTimingManager 仅在 Development Player 可用）；`textureMemoryBytes=-1`（该 Player 构建 ProfilerRecorder Texture Memory 无有效值）；`totalReservedBytes` 为 `Profiler.GetTotalReservedMemoryLong()`（进程分配器保留总内存，不是纹理内存）。

---

## 12. NullReferenceException 处理（对应执行令 A8）

完整调查：`A_V14_R51/verdicts/A8_NRE_investigation.md`。

- **复现来源**：Round1 截图过程中日志 `logs/editor/unity_p1prodcap_pc.log` 出现 2 次 `NullReferenceException`。
- **完整栈**：
  - `P1Unit.TickStuckDetector () (at Assets/_Project/Scripts/Runtime/P1/P1Unit.cs:1704)`
  - `P1Unit.Tick () (at Assets/_Project/Scripts/Runtime/P1/P1Unit.cs:1665)`
  - `P1BattleManager.Update () (at Assets/_Project/Scripts/Runtime/P1/P1BattleManager.cs:1419)`
- **根因**：单位收到纯 `Move` 指令时 `cover == null` 且 `remaining <= 0`，`TickStuckDetector` 的解卡测量逻辑仍解引用 `cover.standPos`。属于**运行时生产/单位系统**，不是截图工具或 UI。
- **修复**：`P1Unit.cs:1704` 改为 `measure = remaining > 0f ? remaining : (cover != null ? FlatDistance(transform.position, cover.standPos) : 0f);`；未关闭日志/吞异常。
- **回归**：Round2 全部 Unity Editor 测试/捕获日志与 Windows Player 日志异常关键词计数为 0；PlayMode 71/71、Windows Player 11/11 检查含生产和基础战斗。
- **剩余边界**：本次修复针对已复现的该栈；其它潜在 null 路径未做全局重构，后续以日志与回归持续监控。

---

## 13. 场景重叠处理（对应执行令 A7）

完整调查：`A_V14_R51/verdicts/A7_scene_overlap_investigation.md`。

- **橙色平顶体块来源**：既有蓝方基地入口环境杂物（集装箱/物资箱/发电机/沙袋等旧环境摆件）中的集装箱类网格；属于旧环境资产，不是 P1 建筑或测试专用模型。
- **重叠原因**：这些旧摆件只有视觉网格、没有占位碰撞/阻挡。Round1 测试捕获点蓝装甲工厂 `(40, 64)` 正好落在既有橙色集装箱/杂物占地内；属于**正式地图布局规则缺口**（允许建筑合法落点压入旧环境摆件），测试捕获点只是将其暴露。
- **修复（正式地图规则，非简单删资产）**：
  - `P1EnvArt.cs` 为蓝/红基地入口的 14 个旧环境摆件注册 OBB 障碍并新增 SAT 查询 `IsBasePropBlocked(x,z,footprint)`；
  - `P1Base.CheckPlaceFor` 在道路走廊检查后调用该查询，落点重叠返回 `overlaps_env_prop`（建造/放置/测试共用）；
  - 旧环境网格未删除、未隐藏，画面保持原样，只阻止建筑非法压叠。
- **落点调整**：旧蓝装甲捕获点 `(40,64)` 及 `(46,68)`、`(36,70)` 均被正确拒绝；新合法落点：蓝装甲 `(34.75, 65.5)`、蓝炮兵 `(48, 58)`、蓝研究 `(25.87, 52.86)`、红装甲 `(93.1423, 64.1284)`（红兵营常量 `AiRedBarracksZ` 由 58.0 调至 58.7 以避开红方入口沙袋障碍）。
- **同步更新**：`P1ProdCapture.cs` 与 3 个 PlayMode 测试中旧硬编码落点同步改为新合法点；PlayMode 71/71 通过；Windows Player 实测 `old_capture_spot_blocked=true`，新点正常建造且画面无橙色体块穿插（`A_V14_R51/playmode/01_playmode_r51_blue_cluster_overview.png`、`C_TECH/build_pc/runtime_verify/pc_r2_03_multi_building.png`）。
- 同步修改 `P1ProdCapture` 与测试坐标，不掩盖真实对局中的摆放冲突。

---

## 14. 公开证据与本地提交

- **公开仓库分支**：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/gr-dev-01-round2`（新增分支，不修改 `main`、`gr-dev-01-round1`、`gr-a-01`）。
- **目录**：`GR_DEV_01_ROUND2/`；文件清单见 `MANIFEST.csv`（每文件相对路径/字节/SHA-256）与 `sha256sums.txt`；所有证据匿名可读，无 Token/密钥/个人凭据，不需要对话上传附件。
- **内容规模**：R5.1 Lab 20 张 + PlayMode 13 张 + PC UI 8 张 + Android UI 7 张 + Windows Player 实跑 6 张 = 54 张真实 PNG；3 份专项调查；2 份测试 XML；UI metrics/events/layout dumps；PC/Android 构建记录与日志；Android 核验记录（aapt2/apksigner/zipalign/ASTC 导入器审计/真机状态）；性能 JSON/MD；保护复核；R5.1 52 文件资产清单；复现脚本。
- **本地提交**：隔离分支 `dev/gr-dev-01-production` 本地提交 **`6e826fb7559ac675444996f23e02c4a7de9cbe1c`**（`GR-DEV-01 round 2: V14 R5.1 candidate, PC/Android uGUI UI prototype, LOD2/env-prop/NRE fixes, tests and builds`，182 files changed，13947 insertions(+)，58 deletions(-)）；提交后工作区 dirty 0（Unity 构建产生的 `ShaderGraphSettings.asset` 仅换行差异已恢复）；未 Push 正式工程。`C_TECH/protection/protection_verification.json` 的 `dev_worktree` 字段记录该 HEAD 与 dirty 0，同时正式工程 917 项哈希复核 `formal_matches_baseline=true`。临时诊断脚本 `GRDev01Round2Diag*.cs(.meta)` 已删除，不包含在提交与发布证据中。

---

## 15. 下一轮开发内容（建议，待独立审查后确认）

1. **R5.1 美术收口**：依据独立审查意见修正阴影侧冷色、材质细节/对比与近景硬件精度；是否保留 R5.1 或继续迭代 R5.2 由审查结论决定。
2. **UI 样板收口**：把 PC uGUI 切为默认 UI（保留回退）、补专用简洁图标集、统一科技页标题；消除 Android toast 瞬时超阈与规范外折叠键（改到规范预算内或按评审调整），完成安全区/字号缩放/横竖屏适配。
3. **Android 真机验证**：接入实体设备后完成安装启动、触控/多指、安全区、长时疲劳、真机 UI 截图与性能采集；如环境仍无设备，明确维持 BLOCKED。
4. **技术补强**：用 Development Player 或外部工具补 CPU/GPU 帧时间与纹理内存；将性能采样纳入回归门禁；持续检查日志异常。
5. **内容扩展**：在 R5.1 与双端 UI 样板通过独立审查后，再扩大建筑与游戏内容生产（不提前启动 P1）。