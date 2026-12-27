# GR-P0-03 / 任务 C3 — V15B ResearchCenter R2（研究中心，REWORK）

> **审查状态：WAITING_ChatGPT_ART_REVIEW** — 本报告只陈述制作内容与真实 Unity 渲染事实，MainAgent 不自签美术 PASS。最终质量结论由 ChatGPT 独立审查。

## 1. 版本与保护

- 新版本：`V15B ResearchCenter R2`（针对 P0-02 审查 `REWORK` 的整体重设计）
- 源工程：`Tools/Blender/P0_03_R2/models/ResearchCenter_R2.blend`（`build_r2_buildings.py` 生成）
- Unity 资产：`Assets/GreyRidge/Art/Resources/P1Buildings/R2/ResearchCenter_R2.fbx`
- 旧 V15B 资产与 P0-02 证据未覆盖；旧版对照见 `legacy_P0_02/`。
- 同前：R2 仅进入独立验证构建渲染，未改正式运行时预加载路径。

## 2. 设计重制内容（全新科研建筑视觉语言）

不再沿用“方块主体＋附加设备”的工厂语汇，改为以**圆筒鼓座＋12 肋半球穹顶天文台**为核心的科研综合体：

- **整体轮廓**：左侧圆筒玻璃鼓座（下部混凝土基环、鼓身、腰线、上部环形玻璃采光带＋12 根竖梃＋水平横档）承托 12 肋半球穹顶；穹顶落于带部分栏杆的观景环台；穹顶通过放射状结构混凝土翼墙与右侧两层实验翼、后侧附楼及地面自然连接。
- **实验翼**：右侧两层实验室翼（墙面 0.46–2.95m），正面连续带形窗（上下两道 ribbon window）、竖向遮阳肋/百叶、上部窗眉挑板、平屋面＋女儿墙、团队色檐口条带；屋顶设天窗、HVAC、太阳能/热工板；后右屋面设小型仪器穹顶＋倾斜望远镜筒。
- **入口中庭**：正面玻璃中庭＋悬浮挑檐雨棚＋细柱；双开玻璃门框；中庭后方连接块与圆筒鼓座/实验翼衔接。
- **附属体量**：后左实验室附楼＋屋顶热泵；实验翼与前庭之间的竖向仪器塔/桅杆（传感球、航标灯、侧装卫星碟形天线）；右前玻璃楼梯塔（高约 3.65m，含斜屋顶与东侧室外金属梯）；入口平台、大台阶、花池、长凳与路桩。
- **材质分区**：8 槽 M_BldConcrete / Dark / Body / Metal / Glass / Stripe / Roof / Wood；512px PBR 四通道；V15B 调色 `ware=0.34, clean=0.65, hazard=clean_accent`（明显低于两工厂的磨损，更干净、偏科研设施）；统一降高光系数（Body 0.86、Roof 0.74、Stripe 0.85、Concrete 0.90、Metal 0.86、Dark 0.85、Wood 0.85、Glass 0.90）。
- **辨识度设计**：圆穹顶＋环形玻璃鼓座＋两层带形窗实验翼＋玻璃中庭的组合，在剪影与立面语言上均与 V14 双坡厂房、V15A 锯齿厂房＋桁架/塔架明确区分。

## 3. 模型与材质核验

来源：`r2_model_manifest.json`、`r2_unity_assets_manifest.json`、`unity_verify_entry.json`、`../04_PLAYMODE/windows_pc/verify.json`

| 项目 | 数值 |
|---|---|
| FBX | `ResearchCenter_R2.fbx`，347,276 字节 |
| 三角面 / 顶点 | 15,592 tris / 8,514 verts（Blender manifest；不以面数作为质量依据） |
| 材质槽 | 8（Concrete、Dark、Body、Metal、Glass、Stripe、Roof、Wood，含蓝红变体） |
| 包围盒（Blender） | size X=9.096, Y=5.905, Z=5.95 m（Unity bounds `9.10, 5.95, 5.91`） |
| 贴图 | 44 PNG / 变体（11 套 × 4 通道，512×512） |
| Unity 材质 | 12 个 URP Lit `.mat` / 变体（模型使用 8 槽） |
| Unity 自检（蓝/红） | slots 8/8、pbr 8/8、tex3 8/8、fallback 0/0、renderers 1；蓝红均通过 |
| Glass AO | Glass 无 AO（`occl=False`），其余通道齐备；其余 7 槽 4 图齐备 |
| `verify.json tris` | 0：FBX 未启用 Read/Write，验证器不读三角面索引；真实面数见上表与 Blender manifest |

## 4. 真实 Unity URP 渲染证据

- 来源：`P0_03_EVIDENCE/pc_run/attempt3`（Windows x64 Development 构建，Unity 6000.7.0f1，D3D11，PC_RPAsset，1280×720）。
- 统一条件与 V14、V15A 完全一致：Flat ambient (0.440,0.480,0.540)，太阳 Euler(38,318,0) 强度 1.42，正交相机；地面 90×90m；front 8°/yaw 0°/dist 42/ortho 5.6；side 8°/yaw 90°/dist 42/ortho 5.6；elevated 28°/yaw 35°/dist 44/ortho 6.4；game_rts 52°/yaw 45°/dist 46/ortho 6.6；蓝红同屏：蓝 x=0，红 x=+10m，pair 52°/yaw 45°/dist 54/ortho 8.6。
- 本目录 `captures/`（7 张）：
  - `V15B_R2_front_Blue.png` — 正面展示（蓝）
  - `V15B_R2_side_Blue.png` — 侧面展示（蓝）
  - `V15B_R2_elevated_Blue.png` — 斜上方展示（蓝）
  - `V15B_R2_game_rts_Blue.png` — 实际 RTS 镜头（蓝）
  - `V15B_R2_front_Red.png` — 正面展示（红）
  - `V15B_R2_elevated_Red.png` — 斜上方展示（红）
  - `V15B_R2_BlueRed_same_frame.png` — 蓝红阵营同屏对比
- `legacy_P0_02/`：`V15B_ResearchCenter_Blue_hero.png`、`V15B_ResearchCenter_BlueRed_game_rts.png`（旧版对照）。

## 5. 可见变化与仍待独立审查的点

**可观察到的变化（基于本目录 Unity 截图目检，仅作事实描述）**：
- 相比旧版 V15B 的方块主体＋附加方块设备，R2 具有可一眼识别的玻璃鼓座＋半球肋穹顶轮廓；实验翼带形窗、玻璃中庭与挑檐、小穹顶望远镜、仪器塔/卫星天线共同构成科研设施语言；与 V14 厂房、V15A 锯齿厂房在正立面、斜上和 RTS 视角下剪影差异明显。
- 穹顶玻璃与鼓座环形窗的反射、混凝土翼墙与实验翼的材质对比在统一渲染条件下可见；整体色调比两工厂更干净（低磨损 palette）。

**仍待 ChatGPT 独立审查/可能被要求返工的点**：
- 穹顶玻璃在太阳 1.42 条件下有一块较亮高光反射，是否达到“自然粗糙度与反射”需独立审查。
- 圆筒鼓座与实验翼之间的结构翼墙/连接块体量较小，正式接入后需检查 RTS 俯视下衔接是否足够自然。
- 目前仅 lab 中性底面渲染，未在真实战场地形/道路/阴影下验证；`01_GreyboxBattle` 运行时仍加载旧版 V15B。

## 6. 文件清单

- `README.md`（本文件）
- `captures/` 7 张 Unity 真实 URP 渲染
- `legacy_P0_02/` 2 张旧版对照
- `r2_model_manifest.json`、`r2_unity_assets_manifest.json`、`unity_verify_entry.json`、`unity_render_log.txt`
- `asset_hashes.csv`