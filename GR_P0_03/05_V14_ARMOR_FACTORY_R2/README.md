# GR-P0-03 / 任务 C1 — V14 ArmorFactory R2（装甲工厂）

> **审查状态：WAITING_ChatGPT_ART_REVIEW** — 本报告只陈述制作内容与真实 Unity 渲染事实，MainAgent 不自签美术 PASS。最终质量结论由 ChatGPT 独立审查。

## 1. 版本与保护

- 新版本：`V14 ArmorFactory R2`
- 源工程：`Tools/Blender/P0_03_R2/models/ArmorFactory_R2.blend`（由 `build_r2_buildings.py` 生成）
- Unity 资产：`Assets/GreyRidge/Art/Resources/P1Buildings/R2/ArmorFactory_R2.fbx`
- 旧 V14 原始资产（`Assets/GreyRidge/Art/Resources/P1Buildings/V14*` 等）与 P0-02 证据**未覆盖**；旧版 hero / RTS 图存于 `legacy_P0_02/` 仅作对照。
- R2 资产未接入 `01_GreyboxBattle` 正式运行时加载路径（`P1Base.cs`/`P1BaseArt.cs` 保持原样），本阶段通过独立验证构建加载 `Resources/P1Buildings/R2/ArmorFactory_R2` 进行真实 URP 渲染；保留后续正式接入与回退空间。

## 2. 设计重制内容（对照旧版方块拼接感）

在保留“装甲工厂＝军事工业厂房”属性前提下，R2 改为连续倒角、多材质分区的完整建筑体量：

- **主体轮廓**：大跨双坡主厂房（檐口约 3.32m、屋脊约 5.15m）＋左侧低矮翼楼（2.46m）＋右侧混凝土附楼/掩体（2.15m）＋右后高塔式悬臂吊＋左后烟囱，形成“主厂房—翼楼—附楼—塔架”的高低错落轮廓，减少简单长方体堆叠。
- **屋顶**：双坡金属屋面（带肋条、檐口收边、山墙三角通风/阁楼）、前后坡采光天窗、屋脊通风器、后坡排气口与天线；翼楼带高侧窗与通风器。
- **墙面与入口**：正面大卷帘装配门＋两侧警示色门柱/门楣＋悬挑雨棚/雨棚灯＋混凝土装卸坡道；另有办公室窗、人员门、窄窗、侧墙横向带窗与管线；墙角扶壁柱、钢柱、檐口装饰带。
- **工业过渡**：右附楼屋顶变压器与双排气管、塔式悬臂吊（格构塔身、桁架吊臂、配重、小车、吊钩、航标灯）、烟囱、沿墙管线、地面木箱/管材/油桶/托盘/路桩。
- **材质分区**：M_BldConcrete / Body / Stripe / Metal / Roof / Glass / Dark / Wood 共 8 槽；512px PBR 贴图（Base / Normal / MetalSmooth / AO），V14 调色 `ware=1.0, clean=0.0, hazard=blue_yellow`；降低过曝风险：Body Smoothness×0.86、Roof×0.74、Stripe×0.85、Concrete×0.90、Metal×0.86、Dark×0.85、Wood×0.85、Glass 0.90。

## 3. 模型与材质核验

来源：`r2_model_manifest.json`、`r2_unity_assets_manifest.json`、`unity_verify_entry.json`、`../04_PLAYMODE/windows_pc/verify.json`

| 项目 | 数值 |
|---|---|
| FBX | `ArmorFactory_R2.fbx`，258,924 字节 |
| 三角面 / 顶点 | 13,180 tris / 7,304 verts（Blender manifest；**仅作几何规模记录，不以面数作为质量依据**） |
| 材质槽 | 8（Concrete、Body_Blue/Red、Stripe_Blue/Red、Metal、Roof_Blue/Red、Glass、Dark、Wood） |
| 包围盒（Blender） | size X=9.11, Y=6.40, Z=6.378 m（Unity bounds `9.11, 6.38, 6.40`） |
| 贴图 | 44 PNG / 变体（11 套 × 4 通道，512×512） |
| Unity 材质 | 12 个 URP Lit `.mat` / 变体（模型实际使用 8 槽） |
| Unity 自检（蓝/红） | slots 8/8、pbr 8/8、tex3 8/8、fallback 0/0、renderers 1；蓝红均通过 |
| Glass AO | Glass 无 AO 贴图（`occl=False`），Base/Normal/MetalSmooth 三图齐备；其余 7 槽 4 图齐备 |
| `verify.json tris` | 0：因 FBX 未启用 Read/Write，验证器不读取三角面索引；真实面数见上表与 Blender manifest |

## 4. 真实 Unity URP 渲染证据

- 来源：`P0_03_EVIDENCE/pc_run/attempt3`（Windows x64 Development 构建，Unity 6000.7.0f1，D3D11，PC_RPAsset，1280×720）。
- 统一条件（三座建筑完全一致）：Flat ambient (0.440,0.480,0.540)，太阳 Euler(38,318,0) 强度 1.42，正交相机；地面 90×90m 中性底面；front pitch 8°/yaw 0°/dist 42/ortho 5.6；side pitch 8°/yaw 90°/dist 42/ortho 5.6；elevated pitch 28°/yaw 35°/dist 44/ortho 6.4；game_rts pitch 52°/yaw 45°/dist 46/ortho 6.6；蓝红同屏：蓝 x=0，红 x=+10m，pair pitch 52°/yaw 45°/dist 54/ortho 8.6。
- 所有图片均来自 Unity 实际 URP 运行时渲染并落盘，非 Blender 视口、非静态合成图、非材质 Inspector。
- 本目录 `captures/`（7 张）：
  - `V14_R2_front_Blue.png` — 正面展示（蓝）
  - `V14_R2_side_Blue.png` — 侧面展示（蓝）
  - `V14_R2_elevated_Blue.png` — 斜上方展示（蓝）
  - `V14_R2_game_rts_Blue.png` — 实际 RTS 镜头（蓝）
  - `V14_R2_front_Red.png` — 正面展示（红）
  - `V14_R2_elevated_Red.png` — 斜上方展示（红）
  - `V14_R2_BlueRed_same_frame.png` — 蓝红阵营同屏对比
- `legacy_P0_02/`：`V14_ArmorFactory_Blue_hero.png`、`V14_ArmorFactory_BlueRed_game_rts.png`（P0-02 旧版对照，不属本阶段新渲染）。

## 5. 可见变化与仍待独立审查的点

**可观察到的变化（基于本目录 Unity 截图目检，仅作事实描述）**：
- 相比旧版 V14 hero 的“主箱体＋拼块屋顶”，R2 具有连续双坡主屋面、左翼楼、混凝土附楼、塔吊与烟囱组成的完整工业轮廓；正面出现雨棚/坡道/警示门柱/卷帘门等结构过渡；屋面有肋条、天窗与通风器层次；金属/混凝土/涂装/玻璃/木材的粗糙度与反射差异可辨。

**仍待 ChatGPT 独立审查/可能被要求返工的点（如实列出）**：
- 主厂房屋面在统一正交 8° 仰角与太阳 1.42 强度下仍有较明显银白高光，是否仍偏亮需独立审查判断（已通过 Roof Smoothness×0.74 降高光，但未彻底消除）。
- 建筑目前只在独立 lab 中性底面渲染，尚未在 `01_GreyboxBattle` 真实地形/道路/阴影下验证与战场融合；属于下一阶段/后续接入工作，不是本阶段美术 PASS 依据。
- 正立面较紧凑、右侧塔吊体量较高，在 RTS 52° 俯视下主轮廓清晰，但细部（如小窗、管路）在 1280×720 相应缩尺下会变细，需独立审查确认辨识度是否足够。

## 6. 文件清单

- `README.md`（本文件）
- `captures/` 7 张 Unity 真实 URP 渲染
- `legacy_P0_02/` 2 张旧版对照
- `r2_model_manifest.json`、`r2_unity_assets_manifest.json`、`unity_verify_entry.json`、`unity_render_log.txt`
- `asset_hashes.csv`（FBX、贴图、材质及 `.meta` 的 SHA-256）