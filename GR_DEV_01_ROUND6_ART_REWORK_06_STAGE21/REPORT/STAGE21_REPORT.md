# GR-DEV-01-ROUND6-ART-REWORK-06-STAGE21 — 地表、道路、植被视觉专项返工 阶段报告

- 任务：`GR-DEV-01-ROUND6-ART-REWORK-06-STAGE21`（Round 6 ART REWORK Stage 2.1）
- 执行主体：Doubao Work MainAgent（单一 MainAgent，无子智能体）
- 日期：2027-01-01（UTC+8）
- 开发工程：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`
- 本轮本地提交：`4effed35506050efc122db5b130668d19caf8863`（父提交 `8b18e208ba386f403c3586050335d5f0642e76d6`，即 Stage 2 提交）
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`，`wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，工作区 37 行 —— 未写入。
- 授权范围：仅 Stage 2.1（地表、道路、植被视觉）。未启动 Stage 3 / R7 / Android；未改玩法、寻路、碰撞、单位交互。

---

## 0. 分项状态（只报实际情况，不由 MainAgent 自签最终美术 PASS）

| 项目 | 状态 | 依据 |
|---|---|---|
| A. 工程技术 | **PASS** | 编译 0 error；Release 构建 Succeeded；EditMode / PlayMode / Player 回归结果见 §5 |
| B. 美术视觉 | **PARTIAL（不是 PASS）** | 地表与道路边缘有实质改善（V9 六层地貌 + 路肩尘化晕 + 路侧沟渠 + 焦土/落叶/院落/湿泥权重，在真实 Player 生效）；**树木模型、灌木立体簇、草簇密度三项本轮未实施**，松林仍是密集针叶丛轮廓 |
| C. 性能 | **PARTIAL** | fps 59.32–59.67（vsync 上限）；Triangles 3.23–4.50 M 回到上一轮基线 3.40–4.66 M 区间（ruins 3.23 M 略低于基线）；SetPass 52→96.1 高于上一轮（village 90.8→96.1），DrawCalls village 1122→1131 |
| D. 自动化测试 | **PASS**（EditMode 399/399、PlayMode 74/74） | `TESTS/` |
| E. 真实 Player | **PASS**（13/13 allOk，10/10 截图，GROUND_DRESSED 显示 GroundV9 已生效） | `PLAYER_VERIFY/`、`SCREENSHOTS/` |
| F. 工程保护 | **PASS** | 正式工程 HEAD/分支/37 行未变；DEV01 干净、1 个本地提交 |
| G. 公开证据 | 见 §8（发布脚本回读结果） | `GR_DEV_01_ROUND6_ART_REWORK_06_STAGE21/` |
| Android | **BLOCKED**（未授权、无设备） | — |

---

## 1. 阶段 1 重新审计（实际检查，不凭报告推断）

审计对象：上一轮 `out\round6_art_rework05_stage2\`（`STAGE2_REPORT.md`、`SCREENSHOTS/`、`PREVIEWS/`、`MAP_AUDIT/`、`PERF/`、`BUILD/`、`PLAYER_VERIFY/`）以及 DEV01 源码与美术资源本体。

| 问题 | 审计发现（证据） | 根因判定 | 本轮处置 |
|---|---|---|---|
| 大面积均质草地 + 规律条纹 | 真实 Player 日志 `[P1Art] GROUND_DRESSED … groundTex=Tex_P1GroundPBR_Base_V8`。`TryApplyGroundV81()` 用 `Shader.Find("GreyRidge/GroundV81")` 取 shader，而自定义 shader 不在 `ProjectSettings/GraphicsSettings.asset → m_AlwaysIncludedShaders`（列表里只有 7 个内置 shader），Player 构建会裁剪该 shader → **V8.1 多层地表在真实运行中从未生效**，地图一直使用单张世界贴图 `Tex_P1GroundPBR_Base_V8`（Lit）。检查资源本体：`Tex_R6Rework_Grass_Color` 是 1K 均质绿色噪声、`Tex_R6Rework_GroundSplat` 是 4 通道旧版权重（R 草地几乎全白）。 | **shader 被裁剪（主因）+ 旧 splat 几乎全草地（次因）** | 新增 `GRGroundV9.shader` 放入 `Resources/P1Battlefield/`，用 `Resources.Load<Shader>` 加载（与项目已有 `EnvWater` 同一做法），Player 日志已确认 `groundTex=GroundV9(R6Rework_GroundV9)` |
| 道路仍是平贴色带 | `P1BattlefieldMap.BuildRoads()` 实际已有路拱核心路面 + 路肩砾石 + 尘土过渡 + 车辙(200) + 泥地(13) + 水洼(16) 几何；`P1EnvArt` 的 `shoulders=0 ditches=0 soils=0` 是另一套 P0-05 旧贴片被抑制，不是道路本体消失。问题在于路外**没有地表过渡与沟渠**，路肩外直接切到草地。 | 缺少路外地面表现层 | 用掩码在 V9 地表里生成路肩外尘化晕（半宽外 0→3.2 m 渐变）与路侧沟渠湿泥线（半宽 +0.55~1.75 m，噪声断续，路口/广场/基地前断开），不改任何道路几何、碰撞与寻路 |
| 树木是明显锥形低模 | `P1Round6Art.BuildReworkForest()` → `GenConiferKits` 为 4 层轮生枝 + 针叶卡，约 5,340 tris/棵（83 棵 443 k）；近景有细节，但 RTS 俯视下合成规则深绿锥形轮廓。 | 模型轮廓规则 + 单株成本高（+1 棵≈+32.6 k counted tris） | **未实施**（见 §6 未完成） |
| 灌木为贴地叶片、草簇为 0 | `CLUTTER bushes=69 tufts=0`；P006 dressing 提供 420 草簇（`P006_Grass_Green/Dry`），`Bushes_Green/Frost` 为球状灌木批 + 叶卡批。 | — | **未实施**（见 §6） |

---

## 2. 阶段 2 技术方案（先定方案再改代码）

- 不引入新渲染管线、不改 URP 设置、不装插件、不改项目设置；沿用现有 URP + 自定义 HLSL shader 的做法。
- 地表：保留 `P1BattlefieldArt` 现有 4 张 1K CC0 平铺贴图（草/土/砾石/路），新增 V9 shader：
  - 世界空间噪声扭曲 UV + 旋转第二层 + 双尺度混合 → 打断规则平铺条纹（NormalGL 正常强度 0.82→0.55）；
  - 六层：草 / 枯草 / 裸土 / 砾石(院落) / 林下落叶 / 潮湿泥地，再叠加 焦土、沟渠湿泥、路肩尘化晕 覆盖；
  - 全区低频道色调漂移（冷橄榄 ↔ 晒枯黄绿），克制饱和度；
  - 掩码贴图离线烘焙（1024×768，覆盖 x∈[-60,180]、z∈[-52,132]，与地形 1:1 世界映射），Python 生成，无外部素材依赖。
- 道路：不改几何，用掩码在 V9 地表上做路肩外尘化晕 + 路侧沟渠湿泥 + 焦土（4 处废墟 + 10 处弹坑）；V9 只换材质，网格/高度/碰撞/寻路 0 改动。
- 纹理压缩/尺寸：新增 3 张数据 PNG（1024×768 / 512×512）与 2 张 512 JPG，均为 8-bit；默认导入，无 mip 特殊设置，未改既有贴图设置。
- 预算：地表 shader 采样数 ≈ 掩码 2 + 噪声 3 + 颜色 8 + 法线 3 = 16次/像素（V8.1 设计为 12 次但从未生效；原生效的 Lit 为 2 次）。实测 GPU 帧时见 §3。

---

## 3. 阶段 3 实际改动（唯一修改的脚本 + 新增资源）

| 文件 | 类型 | 说明 |
|---|---|---|
| `Assets/_Project/Scripts/Runtime/P1/P1BattlefieldArt.cs` | 修改（+51 行） | `Init`：`TryApplyGroundV81(matGround)` 之后调用 `TryApplyGroundV9(matGround)`；新增 `TryApplyGroundV9()`（加载 `Resources/P1Battlefield/GRGroundV9` + 5 张 R7 贴图 + 4 张 R6Rework 贴图，任一缺失返回 false 保持 V8.1 回退）；`GroundTexTag()` 输出 `GroundV9(R6Rework_GroundV9)` 以便日志可证 |
| `Assets/GreyRidge/Art/Resources/P1Battlefield/GRGroundV9.shader` | 新增（221 行） | URP HLSL，ForwardLit + DepthOnly；Shader "GreyRidge/GroundV9" |
| `Assets/GreyRidge/Art/Resources/P1Battlefield/Tex_R7_GroundMask.png` | 新增 1024×768 RGBA | R 路肩尘化晕 / G 路侧沟渠 / B 焦土(废墟+弹坑) / A 林下落叶（gamma 编码后供 sRGB 采样近似还原线性值） |
| `…/Tex_R7_ZoneMask.png` | 新增 1024×768 RGBA | R 院落压实 / G 潮湿泥地 / B 自然裸土 / A 枯草 |
| `…/Tex_R7_Noise.png` | 新增 512×512 RGBA 可平铺 | R/G/B 三级 fbm + A 细胞团块噪声 |
| `…/Tex_R7_DryGrass_Color.jpg` | 新增 512 | 自合成枯草/秸秆色（暗黄褐、低饱和） |
| `…/Tex_R7_Litter_Color.jpg` | 新增 512 | 自合成林下腐殖层（深褐 + 针叶/枯枝亮斑） |
| 离线烘焙脚本 | `GR_DEV_01\src\round6_art_rework06_stage21_bake_ground.py` | 可复现上述 5 张贴图（numpy+PIL，种子固定） |

无 Scene / Prefab / FBX / 材质资产 / ProjectSettings / 包依赖改动；无删除文件。

---

## 4. 修改前后视觉对比（真实 Windows Player，1920×1080）

| 画面 | 修改前（Stage 2 最终版 `pc_map_verify_r2`） | 修改后（`map_capture/`） |
|---|---|---|
| RTS 俯视 `BEFORE_AFTER/r4v_01_*` | 整片亮黄绿均质草地，草纹理重复；道路外直接切草地 | 草地分为冷绿/枯黄/裸土/灰褐压实多块自然过渡斑块；路外有灰褐尘化带；林带外侧（不可玩区）呈深褐林下落叶层；废墟与弹坑周围焦土 |
| 斜俯视 `r4v_02_*` | 同上，地表坡度处纹理重复明显 | 色调分层与微地形阴影一起可见 |
| 道路近景 `r4v_09_*` | 只有路面与灰色路缘 | 路缘外出现渐变尘化带并过渡到草地；沿线可见断续深色沟渠线 |
| 环境综合 `r4v_10_*` | 均质草地 + 灰色地块 | 多地貌分区 |

对比文件：`BEFORE_AFTER/before_*.jpg`（取自上一轮已发布 PNG）与 `PREVIEWS/*.jpg`（本轮 PNG 的 1280×720 JPEG 预览，未改画面内容）。

---

## 5. 验证结果

| 验证 | 结果 |
|---|---|
| Unity 编译 | 构建日志 `errors=0 warnings=40` |
| Windows Release 构建 | `PC_BUILD_REPORT result=Succeeded errors=0 bytes=1027191852 sec=64.2`（`BUILD/pc_build.log`、`pc_build_record.json`） |
| 真实 Player 地表生效 | `[P1Art] GROUND_DRESSED … groundTex=GroundV9(R6Rework_GroundV9)`（`MAP_AUDIT/player.log`） |
| EditMode 全量 | **399 / 399 Passed**，0 failed（`TESTS/editmode_results.xml`） |
| PlayMode 全量 | **74 / 74 Passed**，0 failed（`TESTS/playmode_results.xml`） |
| Player 回归（13 项） | **13/13，`allOk=true`**（`PLAYER_VERIFY/r4_pc_verify.json`：场景、UGUI、图标、建造、生产、出车、选择、战斗伤害全部 ok） |
| 地图审计/截图 | `MAP_AUDIT/r4v_map_verify.json`，10 张 1920×1080 PNG 全部成功 |
| 道路寻路/单位/碰撞 | 本轮未改任何网格、碰撞体、寻路或玩法代码；回归 13 项（建造、生产、出车、选择、战斗伤害）在真实 Player 通过；既有的道路通行/单位移动由 PlayMode 全量覆盖 |
| 植被与建筑/单位冲突 | 本轮未新增植被实例；上一轮的可玩区禁树守卫保持不变 |

---

## 6. 未完成事项与已知问题（如实列出）

### 未完成（本轮授权内的 C / D 项）
1. **树木模型未替换**：仍是 `P1Round6Art` 的轮生针叶 kit（RTS 视距下轮廓偏规则锥形）。未做树冠不规则化 / 冠幅变化 / 换模型。
2. **灌木立体簇未做**：仍是既有球状批 + 叶卡批，未新增立体灌木。
3. **草簇密度层次未做**：草簇仍为 P006 的 420 簇，未做林缘/路缘/低洼分区加密。
4. **可玩区内部地形起伏**：仍为 y=0 平面（沿用 Stage 2 结论，本轮未动）。

### 截图要求缺口
- 要求的 6 组里：① RTS 完整俯视（`r4v_01`）、② 地表近景（`r4v_09`/`r4v_10`）、③ 道路主体+路肩+裸土+沟渠近景（`r4v_09`）、⑥ 道路+植被+单位同屏（`r4v_01`/`r4v_06` 村落）已提供；
  **④ 树木模型近景、⑤ 灌木与草簇近景 没有专门机位**（`GRDev01Round6R4MapVerify` 固定 10 机位中没有树/灌木近景机位），未提供 —— 列为缺口，不以其他画面冒充。

### 已知问题
- V9 使地表整体比 V8 Lit 偏暗偏褐（已把 `_BaseColor` 提到 1.10/1.08/1.04、枯草阈值收紧到 >0.42 后仍偏暖）；
- 道路几何与 V9 地表的接缝靠尘化晕掩盖，未做法线/高度连续性处理；
- 8 处废墟、10 处弹坑的焦土坐标按 `RuinRects` 与已知弹坑表手工写入烘焙脚本，若后续地图改动需重烘焙；
- 编译 warning 40 为既有。

---

## 7. 性能前后对照（真实 Windows Player，1920×1080，Release，NVIDIA Quadro K4100M / D3D11，同脚本 `GRDev01Round6R4MapVerify`，5 区域 8 s）

| 区域 | 版本 | fps | GPU ms | DrawCalls | SetPass | Triangles |
|---|---|---:|---:|---:|---:|---:|
| base_factory | 上一轮最终 | 59.48 | 16.05 | 802.1 | 81.3 | 4,594,475 |
| base_factory | 本轮 V9 | 59.67 | 16.03 | 802.2 | 86.5 | 4,155,749 |
| village | 上一轮最终 | 59.52 | 15.91 | 1122.4 | 90.8 | 4,935,830 |
| village | 本轮 V9 | 59.32 | 15.91 | 1131.2 | 96.1 | 4,495,350 |
| ruins | 上一轮最终 | 59.45 | 13.79 | 198.0 | 47.0 | 3,667,777 |
| ruins | 本轮 V9 | 59.60 | 14.20 | 192.0 | 52.0 | 3,226,153 |
| vegetation_dense | 上一轮最终 | 59.63 | 15.46 | 571.6 | 67.3 | 4,452,071 |
| vegetation_dense | 本轮 V9 | 59.67 | 14.78 | 578.5 | 71.7 | 4,011,089 |
| battlefield_overview | 上一轮最终 | 59.54 | 15.90 | 1038.5 | 85.2 | 4,957,418 |
| battlefield_overview | 本轮 V9 | 59.63 | 15.65 | 1039.2 | 89.4 | 4,520,548 |
| （参照）基线 VALIDATION-01 | | 59.43–59.64 | 13.15–15.97 | 196–1127 | 47–90 | 3.40–4.66 M |

- 植被数量：trees=83（未变）、bushes=69（CLUTTER）+ P006 dressing 243（未变）、草簇 420（未变）。
- Triangles：本轮 3.23–4.50 M，比上一轮最终版 3.67–4.96 M 低约 0.45 M（同一构建内两次采样 v2 与 v3b 的差值也是 ~0.45 M → 该指标在 RTS 相机 LOD/剔除下有约 ±0.5 M 的批间波动，不能当作增益宣称）；回到基线 3.40–4.66 M 区间。
- **SetPass 上升**（village 90.8→96.1，overview 85.2→89.4，+4~5）：V9 多 Pass/多贴图槽带来的代价，已如实列为超标项（未超过历史最高 1127 DC / 90 SP 的记录中的 SP 部分已略超）。
- GPU 帧时 14.20–16.03 ms，与上一轮 13.79–16.05 ms 同量级；fps 全部被 60 Hz vsync 钉住，**不代表有性能余量**。
- Texture Memory / GC Alloc：ProfilerRecorder 在 Release 返回 −1 → **BLOCKED**，未用估算替代。
- 构建大小 1,027,191,852 B（上一轮 1,023,675,468 B，+3.5 MB，来自 5 张新贴图与 shader）。

---

## 8. 公开证据与保护检查

- 证据目录：`GR_DEV_01_ROUND6_ART_REWORK_06_STAGE21/`（仓库 `MercedeMir/GreyRidge-P0-01-Review-Readable`，分支 `gr-dev-01-round6`）
- 结构：`REPORT/STAGE21_REPORT.md`、`SCREENSHOTS/`（10 张 1920×1080 原始 PNG）、`PREVIEWS/`、`BEFORE_AFTER/`、`MAP_AUDIT/`、`MATERIALS/`（5 张新贴图 + shader + 烘焙脚本）、`VEGETATION/VEGETATION_NOTES.md`、`ROAD/ROAD_NOTES.md`、`PERF/`、`TESTS/`、`BUILD/`、`PLAYER_VERIFY/`、`PROTECTION/`、`GIT/`、`MANIFEST.json`、`sha256sums.txt`
- 匿名回读与 SHA-256：见 `PUBLISH_AND_READBACK.json`。
- 保护：正式工程 `wp/integrate-v035` HEAD `90dde40…`、37 行未变；DEV01 提交 `4effed3` 后工作区干净；未 push/merge/rebase 任何工程；未操作用户桌面/Chrome/键鼠；未创建子智能体；未要求上传附件。

