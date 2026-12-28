# GR-DEV-01 ROUND 3 — 执行报告（V14 R5.2 / PC 默认 uGUI / Android UI 收口 / 技术验证）

项目：**灰脊战线 Grey Ridge**（Unity 6000.7.0f1）
执行主体：Doubao Work MainAgent（唯一执行节点，未创建子智能体）
开发分支：`dev/gr-dev-01-production`
Round 2 基线：`6e826fb7559ac675444996f23e02c4a7de9cbe1c`
Round 3 本地提交：`0d55cfd4a901df5841d10651b534270f9a481cd1`
公开审查分支：`gr-dev-01-round3` → `GR_DEV_01_ROUND3/`

> **声明：本报告是执行结果与证据索引，不自行签署最终美术 PASS、UI PASS 或整体产品 PASS。** 所有结论以列出的原始文件/日志/实测数据为准，最终质量结论由独立审查给出。

---

## 1. 总体状态

| 轨道 | 状态 | 实际结果摘要 |
|---|---|---|
| A 轨 V14 Armor Factory R5.2 | **已交付候选资产，待独立美术审查** | R5.2 预制体 + LOD0/1/2 FBX + 14 个 URP/Lit 材质 + 34 张贴图接入正式战场；真实 Unity Lab 20 张 + PlayMode 13 张渲染；阴影冷蓝在中性光下明显减弱；A6 邻近大色块已查明并替换为结构化集装箱；LOD 阈值矛盾已按 Prefab 原文与运行时实测统一为 `0.14 / 0.065 / 0.01`。正式游戏光照下蓝方阴影面仍偏冷、整体偏硬朗风格化，列为残余问题，未自评 PASS。 |
| B 轨 PC uGUI 默认启用与适配 | **功能与实测通过（待独立 UI 审查）** | 不传 `-p1ugui` 直接进入 uGUI 并实跑成功；12 类必需图标 + 8 个扩展图标全部为 32×32 专用 sprite；1920×1080 / 1600×900 / 2560×1440 / 1280×720 四分辨率各 8 状态全部指标通过，核心战区遮挡 0.000%。 |
| C 轨 Android UI 收口 | **Editor 模拟交互全部达标（真机 BLOCKED）** | 保持 800×360dp 独立布局；压缩单行 Toast 后 7 个捕获状态（含 4 个 Toast 瞬时态及各自稳态）全部达到 GR-A-01 §4.2 面积上限；小地图折叠键 56×56dp 的正式 HUD 归属写入规范且纳入并集统计、未排除。**没有 Android 真机，未做真机验证，不得称为真机 PASS。** |
| D 轨 性能/技术质量/构建 | **采集与回归完成，真机项 BLOCKED** | Development Player 中 ProfilerRecorder / FrameTimingManager / Memory API 均返回有效值（非 -1），5 场景含 20s 持续采样；EditMode 382/382、PlayMode 71/71；Windows PC Development Player 构建并实跑 13 项检查全通过；Android Release APK 构建成功（IL2CPP/ARM64/ASTC，0 error/14 warning，Debug Keystore 仅开发 QA）。 |

**本轮明确未做/未通过的事项**：未将 R5.2 批量复制到其他建筑；未宣布 B/C 质量门槛最终 PASS；未获得 Android 真机任何运行证据；未做正式商店签名；未更换/清理正式工程。

---

## 2. 工程保护

| 项 | 实测值 | 结果 |
|---|---|---|
| 正式工程路径 | `E:\Game_AI_Agent\GreyRidgeGame` | 未修改 |
| 正式分支 | `wp/integrate-v035` | 与基线一致 |
| 正式 HEAD | `90dde4078dbe311ead4e6c92a214cd12d2270012` | 与冻结基线一致 |
| 正式工作区 status 条数 | 37 | 与基线 37 一致 |
| 基线哈希文件逐项校验 | 917 / 917 检查，mismatches = 0，missing = 0 | `formal_matches_baseline=true` |
| 隔离开发工程 | `E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production` | 本轮提交 `0d55cfd4a901df5841d10651b534270f9a481cd1`；提交后 dirty = 0 |
| 正式工程操作 | 无 Commit / Push / Merge / Rebase / 覆盖 | 符合保护要求 |

- 原始证据：`C_TECH/protection/protection_verification.json`（由 `SRC/round3_protection_verify.py` 生成；输出前已核对 Round 2 既有保护记录未被改动）。
- 历史资产保护：R2 / R3 / R4 / R5 / R5.1 全部目录与文件保留；R5.2 新增在独立 `R5_2/` 路径下（`Resources/P1Buildings/R5_2/`、`Materials/R5_2/V14/`、`Textures/Buildings/R5_2/V14/`），未删除或覆盖 R5.1（13 材质 / 31 贴图仍在工程中）。
- 公开仓库 `main`、`gr-a-01`、`gr-dev-01-round1`、`gr-dev-01-round2` 均未重写/覆盖，仅新增 `gr-dev-01-round3` 分支。

---

## 3. R5.2 实际资产成果

### 3.1 交付资产（独立 R5_2 路径，保留 R5.1）

| 类别 | 数量 | 路径 / 说明 |
|---|---|---|
| Prefab | 1 | `Assets/GreyRidge/Art/Resources/P1Buildings/R5_2/ArmorFactory_R5_2.prefab` |
| LOD FBX | 3 | `ArmorFactory_R5_2_LOD0.fbx`（13,018 tris / 7,923 verts）、`LOD1.fbx`（7,820 / 4,803）、`LOD2.fbx`（688 / 440） |
| LOD JSON | 3 | 同名 JSON 记录三角/顶点/bounds；LOD0/1 bounds 与 R5.1 一致（min `[-3.92,-2.495,0]` max `[4.102,2.58,5.02]`），LOD2 min `[-3.90,-2.46,0]` max `[4.05,2.56,5.02]` |
| URP/Lit 材质 | 14 | `Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R5_2/V14/`：Body_Blue/Red、Roof_Blue/Red、Stripe_Blue/Red、Concrete/Concrete_Red、Metal、**Galv（新增镀锌）**、Dark、Wood、Canvas、Glass |
| 贴图 PNG | 34 | `Assets/GreyRidge/Art/Textures/Buildings/R5_2/V14/`（Base/Normal/Mask 组；4 张 2048²、11 张 1024²、19 张 512² 源图；PC override BC7、Android override ASTC_4x4 并降最大尺寸） |
| 资产清单 | — | `A_V14_R52/R52_ASSET_MANIFEST.json`（每个资产字节数与 SHA-256），`A_V14_R52/setup_verification.json` |

### 3.2 本轮的实质变化（相对 R5.1）

- **保留 R5.1 有效结构基础**：工业主体、山墙与附楼、后侧锅炉房、装卸区、屋顶设施、LOD 结构、Prefab 功能接口、碰撞体和占地均保留；没有推翻重建全部模型。碰撞体 `BoxCollider size (8.022, 5.075, 5.020)`、center `(-0.091, 0.043, 2.510)` 与 R5.1 一致。
- **PBR 材质体系**：在 R5.1 基础上新增镀锌金属 `M_BldGalv` 与对应 Base/Normal/Mask 贴图；材质槽由 R5.1 的 13 个调整为 10 个网格槽映射到 14 个材质资源（R5.2 运行时 `BLD_REMAP team=0/1 sub=R5_2/V14/ slots=27 pbr=27 fallback=0`，无 fallback）。
- **贴图分布与材质差异**：重新生成/调整 Base 贴图灰斑与锈点分布，锈蚀集中到连接处、排水区、边缘、损伤位置而非均匀噪点；Mask 通道约定 `R=Metallic, G=AO, B=1.0, A=Smoothness(1-Roughness)`；区分钢板、镀锌、涂装金属、混凝土、玻璃、木材、屋面、管线等粗糙度/金属度响应，避免统一塑料高光。
- **结构细节**：墙板分段/接缝、檐口、通风帽、散水、门窗与附楼层次等在 Lab 近景可见；未无限堆小零件。
- **光照与阴影**：调整光照方向/环境光/阴影颜色，并在**中性受控光照**与**正式游戏光照**两套条件分别 Lab 实拍对照（`13_blue_neutral_front`、`14_blue_neutral_rear_shadow` 为中性光；`01`–`12`、`15`–`20` 及 PlayMode 13 张为正式游戏光照）。

### 3.3 视觉质量变化（实测画面判断，供独立审查）

- **已实际改善**：中性光照下阴影冷蓝明显减弱，阴影更接近中性；中性光正面/后侧阴影中可见不同材质（涂装钢板、镀锌件、屋面、混凝土、玻璃）的反光差异；墙板接缝、檐口、通风帽、散水、锅炉房/附楼体量关系在中近景可辨；原有平色大盒被结构化集装箱替换后，装甲工厂旁不再出现无意义的橙褐/灰色大方块。
- **仍存在（未解决/残余）**：**正式游戏光照下蓝方阴影面仍偏冷**；整体造型仍偏硬朗、风格化，离 Defilade 写实军事工业氛围仍有差距；R5.2 是质量改进候选，不是最终美术 PASS。
- **未采用的取巧**：没有靠提高整体曝光/饱和度/整体亮度来变亮；没有后期修图；所有截图均为 Unity 真实渲染（Lab / PlayMode / Windows Player）。

### 3.4 RTS 实际视角验证

- Lab 20 张（1600×900，PC D3D11）覆盖：hero quarter、标准 RTS、中距斜俯、正立面/左山墙/附楼东侧/后侧锅炉/屋顶 HVAC/低角度近景、LOD1 远距、LOD2 极远、强制 LOD2 近景、蓝红 RTS 对比、红方 hero/RTS/正立面/后侧、中性光正/后、阴天光照。
- PlayMode 13 张覆盖：蓝方建筑集群概览、R5.2 标准 RTS、中距斜俯、正立面/山墙/附楼/锅炉/屋顶近景、蓝红双方对比、LOD1/LOD2、坦克比例对比、集群生产状态。
- 运行实测：`[P1BaseArt] BLD_REMAP team=0 sub=R5_2/V14/ slots=27 pbr=27 fallback=0` 与 `team=1 ... fallback=0`；R5.2 Prefab 在正式战斗场景默认加载。

---

## 4. 邻近场景几何体处理（A6）

| 对象名 | 资源路径/来源 | 世界位置（中心）与朝向 | 功能/归属 | 处理 |
|---|---|---|---|---|
| `container_iron_blue` | 无 Prefab 资产；运行时由 `Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs` 的 `BuildBaseProps → BuildBase → BuildDetailedContainer` 程序化生成（Round1/R2 为 `geos[iIron].Box` 平色盒） | (41.5, 63.6)，yaw 90°，占地 2.5×5.2（半尺寸 1.25×2.6） | 蓝方基地入口集装箱（旧占位式无贴图平色盒，灰色调） | 保留 OBB 障碍名/位置/朝向/体量；渲染网格替换为结构化波纹钢板集装箱（约 87 盒段：壳体、角柱、上下框、波纹肋、双开门、锁杆、把手、铰链、顶筋、角件、叉车槽）；材质 `envContainerOlive` + `envContainerSteel` |
| `container_rust_blue` | 同上（`geos[iRust]`） | (44.4, 63.2)，yaw 84°，2.5×5.2 | 蓝方基地入口集装箱（Round2 截图中大型橙褐色块即其平色锈色顶面/侧面） | 同上，材质 `envContainerOxide` + `envContainerSteel` |
| `container_iron_red` | 同上（红方对称 `BuildBase(88,58,-1,...)`） | (78.5, 63.6)，yaw -90°（对称），2.5×5.2 | 红方基地入口集装箱 | 同上 |
| `container_rust_red` | 同上 | (75.6, 63.2)，yaw -84°，2.5×5.2 | 红方基地入口集装箱 | 同上 |

- **遮挡/重叠关系**：Round 2 已查明旧固定截图机位 `(40,64)`/`(46,68)` 与入口集装箱重叠，并已用 `P1EnvArt.IsBasePropBlocked`（OBB SAT）在 `P1Base.CheckPlaceFor` 中返回 `overlaps_env_prop`；Round 3 保持该规则，`old_capture_spots_check` 仍为 `valid=false`；蓝/红装甲工厂均在合法新落点（蓝 `(34.75,65.5)`、红 `(93.1423,64.1284)`）。
- **未删除/未隐藏未知对象**：4 个集装箱的障碍注册、名称、位置、朝向、占地继续保留（`playmode/round2_capture_play.json → env_obstacles` 与 R2 一致），只替换渲染几何与材质；旧平色盒代码由 git 历史保留（未删除历史资产）。
- **验证**：`playmode/01`、`02`、`06`、`09` 等截图显示入口处的橄榄/氧化红结构化集装箱，原先被误读为“无意义大色块”的占位体不再破坏画面。

---

## 5. LOD 实际数据与矛盾口径统一（A7）

**Round 2 矛盾**：报告写 `0.14 / 0.065 / 0.01`，`setup_verification.json` 写 `0.09 / 0.045 / 0.008`。**Round 3 以实际 Unity 结果为准，三者现已统一为 `0.14 / 0.065 / 0.01`。**

| 证据源 | 实际值/读数 | 文件 |
|---|---|---|
| 最终 Prefab YAML `m_LODs` | `screenRelativeHeight: 0.14`（LOD0）、`0.065`（LOD1）、`0.01`（LOD2）；`m_FadeMode: 0`（None）；`m_AnimateCrossFading: 0`；`m_Size 8.022` | `R5_2/ArmorFactory_R5_2.prefab` |
| Unity 接入时 `LODGroup.GetLODs()` 回读 | `[0.14, 0.065, 0.01]`，`prefab_lods_source: LODGroup.GetLODs() read-back at setup time`；无 `0.09/0.045/0.008` | `A_V14_R52/setup_verification.json` |
| Prefab LOD 配置核对（EditMode 测试） | 3 层阈值、Renderer 绑定与三角预算断言通过 | `C_TECH/tests/editmode_results.xml` |
| Lab 运行时（lodBias=2） | 标准 RTS 蓝方 `relH=0.2038` → 实际激活 LOD0（MAD `[0, 0.0975, 0.4028]`，13,018 tris）；红方 `relH=0.2038` → LOD0（MAD `[0, 0.0894, 0.3797]`）；`10_blue_lod1_far_rts` `relH=0.0584` → 实际 LOD1（MAD `[0.0071, 0, 0.0264]`，7,820 tris）；`11_blue_lod2_vfar` `relH=0.0287` → 实际 LOD2（MAD `[0.0066, 0.0061, 0]`，688 tris）；`12_blue_lod2_forced_near` 强制 LOD2 生效 | `A_V14_R52/lab/render_metadata.json` |
| PlayMode 运行时实例 | `10_playmode_r51_lod1_far_ortho64`: projected relH 0.0584 × lodBias 2 = 0.1168 → `activeLodByRenderDiff=1`，`isVisibleAfterRender=[False, True, False]`，drawn tris 7,820；`11_...lod2_vfar_ortho130`: 0.0287 × 2 = 0.0575 → `activeLodByRenderDiff=2`，`isVisibleAfterRender=[False, False, True]`，drawn tris 688 | `A_V14_R52/playmode/round2_capture_play.json` |
| LOD 阈值来源 | 逐机位相对高度、预期/实际 LOD 与 MAD 证据详见 `A_V14_R52/LOD_ACTUAL.md` | `A_V14_R52/lod_actual_verification.json` |

- 结论：Prefab 配置、运行时 LODGroup、实际激活/绘制 LOD 与 setup 验证记录全部一致（`0.14 / 0.065 / 0.01`，fadeMode None，lodBias=2）；未通过“只改文档”消矛盾，而是以 Prefab 原文 + `LODGroup.GetLODs()` + RenderDiff/MAD + `isVisibleAfterRender` 实测闭环。

---

## 6. PC UI 实际运行（B 轨）

### 6.1 默认启用与核心交互

- **不传 `-p1ugui`** 启动 uGUI 成功：`r3_pc_verify.json` 中 `pc_ui_default_without_p1ugui_arg`（`commandLineHasP1ugui=False`）、`ugui_active_default`（`layout=pc screen=1920x1080`）均为 `true`；`GRDev01Round3Verify` 在 Windows Development Player 中 13 项 checks 全为 `true`、`allOk=true`。
- 交互实测通过：菜单（`pc_r2_01_mainmenu`）、初始战场、单选步兵（`ui_select_squad`）、选装甲工厂（`ui_select_armor_factory`）、打开生产面板（`ui_production_panel_open`）、队列生产坦克（`ui_queue_tank`，`queue=1 supply 1168→1018`）、坦克出厂（`production_tank_rolled_out`，`producedTanks 0→1`）、放置模式与蓝图、科技面板、小地图、命令条、取消/关闭均由 `B_UI/PC/1920x1080` 的 8 张实拍与 `ui_events_pc_1920x1080.jsonl` 覆盖；基础战斗伤害观测 `redTotalHp 200→180`。
- 旧 IMGUI 保留为受控兼容回退（不传参数不再需要旧路径；未删除旧实现）。

### 6.2 图标系统（B2）

- `Assets/_Project/Scripts/Runtime/P1/P1UiIconSet.cs`：32×32 专用程序化 sprite（简洁军事符号语言、统一线宽与配色），**12 个必需键**：步兵、坦克、反装甲、野战炮、工程单位、资源、建筑、生产、建造、科技、命令、小地图标记；另有 8 个扩展键（关闭、确认、取消、旋转、队列、升级等）。测试断言 `required=12 version=1`，并校验旧 `≡`/`×` 文本按钮已替换为图标按钮（`StringAssert.DoesNotContain`）。
- 所有按钮由图标+文字/纯图标组成，非 Unicode 字符堆砌；`pc_01`–`pc_08` 截图可见。

### 6.3 多分辨率适配（B3）

- 基准 1920×1080，CanvasScaler `ScaleWithScreenSize`、`match=0.5`、`referenceResolution=1920x1080`；4 分辨率均在真实 Player/捕获流程中出图并解析 layout dump：

| 分辨率 | 状态数 | 核心战区遮挡最大 | HUD 占屏范围 | 越界控件 | 尺寸不达标 | 判定 |
|---|---|---|---|---|---|---|
| 1920×1080 | 8/8 | 0.000% | 4.08%–24.21% | 0 | 0 | PASS |
| 1600×900 | 8/8 | 0.000% | 4.08%–24.21% | 0 | 0 | PASS |
| 2560×1440 | 8/8 | 0.000% | 4.08%–24.21% | 0 | 0 | PASS |
| 1280×720 | 8/8 | 0.000% | 4.08%–24.21% | 0 | 0 | PASS |

- 1920 逐状态 HUD 占屏：P0 default 4.08%、P1 unit 9.71%、P2 building 9.59%、P3 production 24.21%、P3 queue toast 24.21%、P4 placement 22.06%、P4 placed 24.21%、P5 tech 24.21%；核心战区（20%×80% 中央 60% 区域）遮挡均为 0.00%。缩放前后占屏比例一致说明是布局响应缩放而非固定像素拉伸；四套 layout JSON + 截图 + events 均在 `B_UI/PC/`。

---

## 7. Android UI 实际运行（C 轨，Editor PlayMode 模拟，1600×720px = 800×360dp）

### 7.1 Toast 超阈修正（C1）

- 不推翻 Android 独立布局：初始态/稳态原本已达标，仅针对瞬时 Toast 做收口：Toast 面积压缩为紧凑单行（208×20dp 级别，含文字后的整体高度由 layout dump 复算）、文字精简（“指令：攻击”“放置：装甲工厂”“已取消放置”等）、显示时长缩短（1.8s）、字号 16sp 保持可读、不增加新的占屏层。`round3_ui_metrics.py` 按路径最后一段匹配 `a_toast*`（含 bg 与子文本）并同时输出含 Toast 与稳态两列，**小地图折叠键等真实控件全部纳入并集，未排除**。
- 实测（A1/A2/A2-P 上限 20% = 57,600 dp²；A3 上限 40% = 115,200 dp²；A0 上限 12%）：

| 状态 | 含Toast并集 dp² | 占全屏（含Toast） | 稳态并集 dp² | 占全屏（稳态） | 阈值 | 含Toast判定 | 稳态判定 | Toast |
|---|---|---|---|---|---|---|---|---|
| A0 idle | 32,416 | 11.26% | 32,416 | 11.26% | ≤12% | PASS | PASS | 无 |
| A1 unit selected | 57,376 | 19.92% | 53,216 | 18.48% | ≤20% | PASS | PASS | 有 |
| A2 building selected | 53,792 | 18.68% | 49,632 | 17.23% | ≤20% | PASS | PASS | 有 |
| A3 production sheet | 104,160 | 36.17% | 104,160 | 36.17% | ≤40% | PASS | PASS | 无 |
| A3 queue feedback (toast) | 108,320 | 37.61% | 104,160 | 36.17% | ≤40% | PASS | PASS | 有 |
| A2-P placement | 57,376 | 19.92% | 53,216 | 18.48% | ≤20% | PASS | PASS | 有 |
| A3 placement cancelled (toast) | 108,320 | 37.61% | 104,160 | 36.17% | ≤40% | PASS | PASS | 有 |

- **结论：Android 全部捕获状态（含 Toast 与稳态）均达到各自上限，不是“排除 Toast 后宣布 PASS”。** 最小控件 48dp（A3 生产页）/56dp，其余状态 56dp；越界 0；尺寸不达标 0。原始数据：`B_UI/Android/ui_layout_*.json`、`ui_events_android.jsonl`、`B_UI/ui_metrics.{md,json}`。

### 7.2 小地图折叠键（C2）

- 控件：key `a_mm_toggle`，1600×720 截图中 rect=(1472,16) 112×112px = **56×56dp**，距右边缘 8dp、距上边缘 8dp；触控目标满足 ≥48dp；显示图标+“地图”文字；折叠/展开状态与可见性在 `ui_layout_android_*.json` 与 `ui_events_android.jsonl` 中有记录。
- 正式归属已写入 `GR_A_01/GR_A_01_PC_ANDROID_UI_SPEC.md` §4.1 顶部信息条新增段落“小地图折叠键正式归属（GR-DEV-01 Round 3 收口）”：**正式常驻 HUD 控件**，明确位置/安全区、尺寸/触控、折叠/展开语义，以及“不得以独立浮层/快捷控件为由排除在 HUD 面积并集统计之外”。本轮 metric 将其计入并集（A0 11.26% 含该 56×56dp 控件）。
- 小屏可读性：800×360dp 下 56×56dp 按钮与 16sp 文字在 `a_01`–`a_07` 可读；与安全区距离 8dp；真机安全区/刘海/挖孔无法验证（BLOCKED）。

### 7.3 Android 实际适配边界（C3）

- 保持 800×360dp 独立布局（`UI_LAYER layout=android captureScale=2 persistentRT=1600x720`），不是缩小 PC 布局；必须带 `-p1ugui-android`（未带时按 PC 布局，捕获流程已显式传参）。
- 已验证：初始战场、单位选择、建筑选择、生产页、建造放置子态、取消放置、小地图、命令/反馈、UI 状态切换；`a_07` 显示取消后回到建造 Sheet 并出现 Toast。**Editor PlayMode 模拟指针/触控事件，不是 Android 真机触控，不伪造真机 PASS；`adb devices` 为空，真机项 BLOCKED。**

---

## 8. 性能采集结果（D 轨，Windows Development Player）

- 采集载体：`Builds/Round3/PC/GreyRidgeFrontier_R3_Win64.exe`（Development Build，Mono2x，D3D11，NVIDIA Quadro K4100M，1920×1080，`enableFrameTimingStats=true`）。每个场景采样 10s（持续场景 20s），以 `GRDev01Round3Verify` 内嵌采集并输出 `r3_pc_verify.json`。
- 数据来源（逐指标记录在 JSON）：帧时间/帧率来自 Player Loop 计时；`mainThreadMs` = `ProfilerRecorder:Internal/Main Thread (ns->ms)`；`cpuFrameTimeMs` / `gpuFrameTimeMs` = `FrameTimingManager.GetLatestTimings` 的 `cpuFrameTime` / `gpuFrameTime`（samples > 0）；`drawCalls`/`setPassCalls`/`triangles` = `ProfilerRecorder:Render/*`；`textureMemoryBytes` = `ProfilerRecorder:Memory/Texture Memory`；内存总量 = `Profiler.GetTotalAllocatedMemoryLong/GetTotalReservedMemoryLong/GetMonoUsedSizeLong/GetAllocatedMemoryForGraphicsDriver` per-frame max。**本轮无 -1 替换或估算。**

| 场景 | 帧数 / 时长 | FPS | 平均帧 ms | 最差帧 ms | MainThread ms | CPU FrameTime ms | GPU FrameTime ms | DrawCalls | 三角数 | TextureMem MB |
|---|---|---|---|---|---|---|---|---|---|---|
| idle_base（空闲基地） | 547 / 10.02s | 54.61 | 18.31 | 98.93 | 18.33 | 18.33 | 11.93 | 689.1 | 1,658,677 | 192.16 |
| multi_building（多建筑） | 555 / 10.00s | 55.48 | 18.02 | 120.36 | 18.02 | 18.03 | 13.56 | 904.5 | 1,848,491 | 244.28 |
| production（生产） | 546 / 10.01s | 54.55 | 18.33 | 389.60 | 18.33 | 18.34 | 13.58 | 836.5 | 1,858,539 | 244.28 |
| combat（实际战斗） | 575 / 10.00s | 57.48 | 17.40 | 162.34 | 17.48 | 17.80 | 13.79 | 874.7 | 1,944,762 | 248.26 |
| sustained_combat（持续战斗） | 1142 / 20.00s | 57.09 | 17.52 | 234.25 | 17.51 | 17.52 | 13.59 | 839.2 | 1,911,008 | 253.02 |

- 说明：以上为**单机开发构建**在 Quadro K4100M 上的结果；未做 Release 包性能、未做低端机/Android 真机帧率，不能当作全平台性能验收；`production` 场景 `frameMaxMs=389.6` 为瞬时尖峰（含生产状态切换/GC 或场景切换路径待后续定位），平均帧 18.33ms 正常。详见 `C_TECH/perf/pc_perf.md`。

---

## 9. 自动化测试（D3）

| 测试集 | 结果 | 时间 | XML |
|---|---|---|---|
| EditMode（最终代码重跑） | **382 / 382 Passed，failed=0，inconclusive=0，skipped=0** | 2026-12-28 17:43 | `C_TECH/tests/editmode_results.xml` |
| PlayMode | **71 / 71 Passed，failed=0，inconclusive=0，skipped=0** | 2026-12-28 16:56 | `C_TECH/tests/playmode_results.xml` |

- Round 2 基线：EditMode 370/370、PlayMode 71/71。本轮新增 `Assets/Tests/EditMode/P1Round3R52EditModeTests.cs` 12 项回归：R5.2 Prefab 存在与 LOD 阈值 `0.14/0.065/0.01`、setup 报告口径、LOD Renderer/三角预算、10 材质槽含 `M_BldGalv`、Collider 与 R5.1 一致、14 材质 URP/Lit + Galv 贴图引用、34 PNG、R5.2 隔离/R5.1 保留/运行时接入/结构化集装箱、默认 uGUI/回退、12 必需图标、Toast 压缩与预算、Android 800×360dp 与小地图键。
- 没有删除失败测试，没有跳过测试；两次过程中失败均通过修代码/测试/配置解决（`fadeMode` 断言改用 `LODFadeMode.None`；Galv/Roof 光滑度需比对 Mask 引用而非 scalar；`bundleVersion` 改为 `0.42` 满足菜单中文版本号断言；`P1UgUiLayer.OnDestroy` 清理 Canvas/EventSystem 解决重复测试累积孤儿 Canvas 导致的 PlayMode 卡死）。最终 EditMode 在 `OnDestroy`/bundleVersion 修改后重跑 382/382；PlayMode 71/71 同属最终运行时代码。

---

## 10. Windows 构建

- 构建：`Builds/Round3/PC/GreyRidgeFrontier_R3_Win64.exe`，BuildOptions `Development`，Mono2x，D3D11，defines `GR_CLOSEOUT_VERIFY;GR_DEV01_ROUND3_VERIFY`，`enableFrameTimingStats=true`；结果 `Succeeded`，总大小 **674,937,586 bytes**，errors 0，warnings 16，耗时 362.6s；exe 575,488 bytes，SHA-256 `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`（`C_TECH/build_pc/pc_build_record.json`）。
- 实跑：`C_TECH/build_pc/runtime_verify/r3_pc_verify.json`（exit 0，allOk=true，13/13 checks，6 张 1920×1080 截图 `pc_r2_01_mainmenu`…`pc_r2_06_combat`；截图文件名沿用 `pc_r2_*` 历史命名，实际内容为 Round3 R5.2 + 默认 uGUI）。验证了无参数默认 uGUI、12 必需图标、R5.2 变体、R5.2 运行时、旧捕获点被拒、UI 选择/生产/出厂、基础战斗伤害。

---

## 11. Android 构建及 BLOCKED 项目

- **构建成功**：`Builds/Round3/Android/GreyRidgeFrontline_R3_v0.42-dev_arm64_release.apk`，BuildOptions `None`（Release 配置），IL2CPP + ARM64，OpenGLES3/Vulkan，minSdk 29 / targetSdk 36，`Succeeded`，errors 0，warnings 14，总大小 1,142,340,159 bytes（构建报告口径），耗时 1322.1s（`C_TECH/build_android/android_build_record.json`）。
- **APK 审计**（`C_TECH/build_android/android_apk_audit.json` / `android_verification.md` / `android_apk_audit_raw.txt`，来自 `apksigner`/`aapt2`/zip 检查）：
  - 大小 **190,062,914 bytes**，SHA-256 `b3a17001c8cde8c5b05640ee6de86d9ba3891a54871e946fa9044192a352c25f`。
  - 包名 `com.greyridge.frontline`，application-label `灰脊战线`，versionName `0.42` / versionCode `42`；native-code 仅 `arm64-v8a`；权限 `INTERNET`、`VIBRATE`；原生库 `libil2cpp.so` 53,308,928 B、`libunity.so` 21,434,896 B、`lib_burst_generated.so` 418,848 B。
  - 签名：`apksigner verify` 通过，仅 **APK Signature Scheme v2**（v1/v3/v3.1/v4=false）；证书 DN `C=US, O=Android, CN=Android Debug`，证书 SHA-256 `d86e7406e84a1ee44ae5c77c3f3033c3e6a31f2532dc02dbb6b9c5d26cb8a570`。`useCustomKeystore=false`，**Unity 默认 Debug Keystore，仅开发 QA，不能作为正式商店交付包**。
  - ASTC：构建起始日志 `ANDROID_BUILD_START ... subtarget=ASTC`；R5.2 34 张贴图导入审计全部 `AndroidOverride=true / ASTC_4x4 / Compressed`（Android 最大尺寸 256/512/1024），PC override BC7；APK `assets/bin/Data` 的 784 个 >4KB 数据块中 725 个字节数与 ASTC mip 链尺寸匹配（ETC2 不匹配），作为 APK 内纹理族指纹。**口径说明**：`android_build_record.json` 中 `androidBuildSubtarget` 字段为 `Generic`，原因是构建脚本在 `BuildPipeline.BuildPlayer` 返回后才读该属性（Unity 已重置为 Generic）；权威构建起始日志与 APK 数据块指纹均为 ASTC，详见审计文件 `buildRecordDiscrepancy`。
  - URP Terrain/Lit 警告：构建日志出现 `Hidden/Universal Render Pipeline/Terrain/Lit (Base Pass)` 与 `Universal Render Pipeline/Terrain/Lit` 的 `Shader Unsupported ... All subshaders removed`；全工程 `Assets` 下 `.mat/.unity/.cs/.asset` 对 `Terrain/Lit` 或 `TerrainLit` 的引用为 **0**，判断为未使用的 URP Terrain 着色器在 Android 端被剔除；游戏地形为 MeshRenderer + URP/Lit 自定义网格。无真机，无法做实机画面确认。
- **BLOCKED（真机缺失，禁止伪造 PASS）**：
  - `adb devices` 为空，无 Android 真机/模拟器连接 → 未执行真机安装、启动、触控、多指、安全区/挖孔、字号缩放、性能（FPS/内存/发热）、连续运行稳定性、实机 UI 画面验证。
  - 所有 Android UI 证据为 Unity Editor PlayMode 1600×720px（800×360dp）**模拟交互**，只能说明 Editor 布局/逻辑与面积指标达标，不等于真机通过。
  - 正式商店签名未配置（仅 Debug keystore）；Android Release 性能未采集；URP Terrain 警告在真机上的实际影响未验证。

---

## 12. 公开证据链接

公开仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`
证据分支：`gr-dev-01-round3`；根目录：`GR_DEV_01_ROUND3/`
- 总入口：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-dev-01-round3/GR_DEV_01_ROUND3/README.md`
- 总报告：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/gr-dev-01-round3/GR_DEV_01_ROUND3/GR_DEV_01_ROUND3_REPORT.md`
- 文件哈希：`GR_DEV_01_ROUND3/MANIFEST.csv`、`GR_DEV_01_ROUND3/sha256sums.txt`
- 原始截图目录：`GR_DEV_01_ROUND3/A_V14_R52/lab/`、`A_V14_R52/playmode/`、`B_UI/PC/*/`、`B_UI/Android/`、`C_TECH/build_pc/runtime_verify/`
- 机器可读核验：`GR_DEV_01_ROUND3/PUBLIC_INDEX.json`（分类索引、真实内容说明、哈希）
- 受保护分支未改动：`main`、`gr-a-01`、`gr-dev-01-round1`、`gr-dev-01-round2` 保持原提交；仅新增 `gr-dev-01-round3`。

---

## 13. 已知缺陷与残余风险

1. **美术（R5.2，未签 PASS）**：正式游戏光照下蓝方阴影面仍偏冷；整体造型/边缘偏硬朗风格化，写实工业氛围仍不足；R5.2 只是质量提升候选，不能当作最终美术验收；未扩散到其他建筑。
2. **Android 真机全部 BLOCKED**：无设备；UI 指标为 Editor 模拟；签名 Debug 仅 QA；真机性能/触控/安全区未知。
3. **Android 构建 record 字段不一致**：`androidBuildRecord.androidBuildSubtarget` 记录为 `Generic`（post-build 属性被重置），应以日志 `subtarget=ASTC`、导入器审计与 APK 指纹为准；未改源码避免重建 22 分钟的构建与证据链变化，已在审计中如实记录。
4. **URP Terrain/Lit Shader 警告**：项目无引用，判断为未使用着色器剔除；真机未验证。
5. **性能**：单机 Development Player（Quadro K4100M）结果，非 Release 包/非低端硬件/非 Android；`production` 与 `sustained_combat` 存在 234–390ms 瞬时帧尖峰，后续需定位；未测更长时间（>20s）稳定性。
6. **截图/报告历史命名**：`playmode/*.png` 仍名 `playmode_r51_*`、捕获 JSON 仍名 `round2_capture_*.json`、Windows Player 截图仍名 `pc_r2_*`，内容全部是 Round3 R5.2/新 UI；索引与 `PUBLIC_INDEX.json` 已标注，避免误读为 Round2 旧图。
7. **Lab 诊断范围**：主动 LOD RenderDiff/MAD 实测在 4 个 Lab 机位（标准 RTS 蓝/红、LOD1 远距、LOD2 极远）及 2 个 PlayMode 机位记录；其余 Lab 机位只记录相机相对高度与预期 LOD，未逐个做隔离 MAD。
8. **材质通道校验口径**：`setup_verification.json` 运行于 `active_build_target=Android`，其 `channel_checks_pc` 实为 ASTC 解压后像素对源 PNG 的通道相关性（非 BC7 像素级）；其中 `M_BldWood_Mask` A 通道相关 0.7270 偏低，PC 目标下的 BC7 通道核验与 Wood 掩码复查列入下一轮。PC/Android 导入格式（BC7/ASTC_4x4）由导入器审计与 TEX 行确认。

---

## 14. 下一轮实际开发任务（建议，未越权执行）

1. 等待 ChatGPT 对 Round 3 的独立审查结论；不自行启动新阶段或批量复制 R5.2 到 ArtilleryFactory / ResearchCenter。
2. 若独立审查认可 R5.2 方法：把经审查的 PBR 材质/贴图与结构做法规范化后再推广；针对“正式游戏光照下蓝方阴影仍偏冷、造型偏硬朗风格化”继续在实际游戏光照下迭代（调光照方向/环境光/阴影色/材质响应，而非提高曝光）。
3. Android 真机验证准备：连接真机后安装 `0.42` APK，实测启动、触控、多指、安全区、UI 面积复核、帧率/内存、URP Terrain 警告影响；正式发布需替换为正式 keystore 并重签。
4. 优化性能尖峰（production/sustained）并做更长时持续采样、Release 包性能与低端硬件基线；清理构建脚本中 `androidBuildSubtarget` 读回时机问题（改为构建前保存变量）。
5. 继续修复遗留的 C# 警告（CS0618/CS0414/UAC1001 等）并保持 382+/71+ 回归；若后续改动代码，重新跑全量 EditMode/PlayMode 并更新证据。

---

*本报告所有数据均来自本机 `E:\Game_AI_Agent\GreyRidgeGame_DEV01`（隔离开发工程）与 `E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\round3_*` 真实输出；`GR_DEV_01_ROUND3/` 为其公开只读副本。未上传任何 ZIP/PDF/图片/日志作为对话附件。*