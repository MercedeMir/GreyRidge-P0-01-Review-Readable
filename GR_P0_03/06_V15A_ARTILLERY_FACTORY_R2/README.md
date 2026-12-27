# GR-P0-03 / 任务 C2 — V15A ArtilleryFactory R2（炮兵工厂）

> **审查状态：WAITING_ChatGPT_ART_REVIEW** — 本报告只陈述制作内容与真实 Unity 渲染事实，MainAgent 不自签美术 PASS。最终质量结论由 ChatGPT 独立审查。

## 1. 版本与保护

- 新版本：`V15A ArtilleryFactory R2`
- 源工程：`Tools/Blender/P0_03_R2/models/ArtilleryFactory_R2.blend`（`build_r2_buildings.py` 生成）
- Unity 资产：`Assets/GreyRidge/Art/Resources/P1Buildings/R2/ArtilleryFactory_R2.fbx`
- 旧 V15A 资产与 P0-02 证据未覆盖；旧版对照见 `legacy_P0_02/`。
- 同 V14：R2 仅进入独立验证构建渲染，未改正式运行时预加载路径。

## 2. 设计重制内容（减少重复金属模块）

在保留炮兵工厂“工业机械/测距/装药/吊装”特征的前提下，重制为三跨锯齿采光厂房＋前门架＋侧塔楼的非对称工业体量：

- **主体轮廓**：三跨北向采光锯齿屋面主厂房（墙体高约 3.20m，屋脊最高约 6.5m 级），高侧垂直采光玻璃面朝 +Y 正立面，后端坡屋面收檐；前设通长装卸平台与台阶、右端坡道与铁轨。
- **屋顶与结构**：三跨重复节奏但每跨有高侧玻璃天窗、屋脊压顶、后檐沟、屋面檩条；山墙三角收口；外置钢柱、混凝土扶壁与高侧窗；前立面通跨重型钢桁架门架（格构桁架、支腿混凝土基座、小车、链条与吊钩）。
- **左塔**：左前钢格构测距雷达塔（约 6.55m 平台），含格构腿/斜撑、顶部平台栏杆、雷达/传感舱、碟形天线，并有飞桥/悬臂跨越主厂房屋面。
- **右附楼**：右后锅炉/装药附楼（2.35m），屋顶/侧旁压力罐、双排气管钢支架、支撑斜撑、钢双开门、窗、爬梯。
- **地面设施**：木箱、托盘上的炮弹、油桶、混凝土防爆墙、沿东墙油桶；替换旧版零散重复的金属方块。
- **材质分区**：8 槽 M_BldConcrete / Body / Stripe / Metal / Roof / Glass / Dark / Wood；512px PBR 四通道；V15A 调色 `ware=1.25, clean=0.0, hazard=hazard`（比 V14 更重磨损与工业警示）；统一降高光系数（Body 0.86、Roof 0.74、Stripe 0.85、Concrete 0.90、Metal 0.86、Dark 0.85、Wood 0.85、Glass 0.90）。
- **修正项**：锯齿高侧采光立面朝向 +Y 正立面，使正立/斜上/RTS 视角可见连续采光带；防爆墙位置修正，避免遮挡入口/穿插平台。

## 3. 模型与材质核验

来源：`r2_model_manifest.json`、`r2_unity_assets_manifest.json`、`unity_verify_entry.json`、`../04_PLAYMODE/windows_pc/verify.json`

| 项目 | 数值 |
|---|---|
| FBX | `ArtilleryFactory_R2.fbx`，297,420 字节 |
| 三角面 / 顶点 | 15,400 tris / 8,536 verts（Blender manifest；不以面数作为质量依据） |
| 材质槽 | 8（Concrete、Stripe、Body、Metal、Roof、Glass、Dark、Wood，蓝红各一套 Body/Stripe/Roof） |
| 包围盒（Blender） | size X=9.35, Y=6.81, Z=8.50 m（Unity bounds `9.35, 8.50, 6.81`） |
| 贴图 | 44 PNG / 变体（11 套 × 4 通道，512×512） |
| Unity 材质 | 12 个 URP Lit `.mat` / 变体（模型使用 8 槽） |
| Unity 自检（蓝/红） | slots 8/8、pbr 8/8、tex3 8/8、fallback 0/0、renderers 1；蓝红均通过 |
| Glass AO | Glass 无 AO（`occl=False`），其余通道齐备；其余 7 槽 4 图齐备 |
| `verify.json tris` | 0：FBX 未启用 Read/Write，验证器不读三角面索引；真实面数见上表与 Blender manifest |

## 4. 真实 Unity URP 渲染证据

- 来源：`P0_03_EVIDENCE/pc_run/attempt3`（Windows x64 Development 构建，Unity 6000.7.0f1，D3D11，PC_RPAsset，1280×720）。
- 统一条件与 V14、V15B 完全一致：Flat ambient (0.440,0.480,0.540)，太阳 Euler(38,318,0) 强度 1.42，正交相机；地面 90×90m；front 8°/yaw 0°/dist 42/ortho 5.6；side 8°/yaw 90°/dist 42/ortho 5.6；elevated 28°/yaw 35°/dist 44/ortho 6.4；game_rts 52°/yaw 45°/dist 46/ortho 6.6；蓝红同屏：蓝 x=0，红 x=+10m，pair 52°/yaw 45°/dist 54/ortho 8.6。
- 本目录 `captures/`（7 张）：
  - `V15A_R2_front_Blue.png` — 正面展示（蓝）
  - `V15A_R2_side_Blue.png` — 侧面展示（蓝）
  - `V15A_R2_elevated_Blue.png` — 斜上方展示（蓝）
  - `V15A_R2_game_rts_Blue.png` — 实际 RTS 镜头（蓝）
  - `V15A_R2_front_Red.png` — 正面展示（红）
  - `V15A_R2_elevated_Red.png` — 斜上方展示（红）
  - `V15A_R2_BlueRed_same_frame.png` — 蓝红阵营同屏对比
- `legacy_P0_02/`：`V15A_ArtilleryFactory_Blue_hero.png`、`V15A_ArtilleryFactory_BlueRed_game_rts.png`（旧版对照）。

## 5. 可见变化与仍待独立审查的点

**可观察到的变化（基于本目录 Unity 截图目检，仅作事实描述）**：
- 相比旧版 V15A 的对称双坡＋重复窗格/金属模块，R2 呈现三跨锯齿采光屋面、正面重型桁架门架与吊钩、左侧格构测距塔＋雷达碟、右侧锅炉附楼＋双烟囱＋压力罐的非对称构图；正立面有连续高侧采光玻璃带，金属/玻璃/混凝土/警示涂装差异较清楚；RTS 52° 俯视下轮廓（锯齿顶＋塔＋烟囱）辨识度明显提高。

**仍待 ChatGPT 独立审查/可能被要求返工的点**：
- 建筑最高点 8.50m，高于 V14（6.38m）与 V15B（5.95m）；作为炮兵工厂/测距塔有功能解释，但正式接入前需核对与 RTS 网格/其他建筑的比例是否合适。
- 正面桁架与锯齿采光带形成较强水平重复线条，是否仍被判定“模块重复感”需独立审查。
- 目前仅 lab 中性底面渲染，未在真实战场地形/道路/光照下验证融合；`01_GreyboxBattle` 运行时仍加载旧版资产。

## 6. 文件清单

- `README.md`（本文件）
- `captures/` 7 张 Unity 真实 URP 渲染
- `legacy_P0_02/` 2 张旧版对照
- `r2_model_manifest.json`、`r2_unity_assets_manifest.json`、`unity_verify_entry.json`、`unity_render_log.txt`
- `asset_hashes.csv`