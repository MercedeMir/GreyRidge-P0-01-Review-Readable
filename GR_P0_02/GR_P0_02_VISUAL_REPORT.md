# GR-P0-02 视觉资产质量复核报告（GR_P0_02_VISUAL_REPORT）

- 审查对象：V14 ArmorFactory（装甲工厂）、V15A ArtilleryFactory（炮兵工厂）、V15B ResearchCenter（研究中心）
- 渲染来源：Windows Development 播放器 attempt6 的实际 Unity URP 运行时相机渲染（Direct3D11 / PC_RPAsset / NVIDIA Quadro K4100M），非 Blender 视口、非材质 Inspector、非 Figma/Photoshop 合成
- 运行验证：`P0_02_EVIDENCE/pc_run/attempt3`（exit 0，23.75 s，`verifyOk=true`）
- 原始日志：`06_VISUAL_REVIEW/verify_attempt3.log`、`verify_attempt3.json`
- **本阶段独立验收状态：三座建筑均为 `PENDING_CHATGPT_REVIEW`（MainAgent 不自行签署 PASS）**

## 1. 真实 Unity 渲染与技术要求审计

| 建筑 | 视角 | 尺寸 | 三角面 | 材质槽 | PBR Lit 槽 | Base/Normal/MetalSmooth 三贴图齐全 | 运行时 fallback | 包围盒 (m) |
|---|---|---:|---:|---:|---:|---:|---:|---|
| V14 ArmorFactory | 蓝/红各 1 个展示视角 + 蓝/红/双阵营各 1 个实际 RTS 镜头，共 5 图 | 1280×720 | 25,896 | 8 | 8/8 | 8/8 | 0/0 | 15.17 × 4.31 × 5.06 |
| V15A ArtilleryFactory | 同上，共 5 图 | 1280×720 | 28,212 | 9 | 9/9 | 9/9 | 0/0 | 13.80 × 3.30 × 5.34 |
| V15B ResearchCenter | 同上，共 5 图 | 1280×720 | 35,204 | 8 | 8/8 | 8/8 | 0/0 | 13.00 × 3.60 × 4.54 |

说明：V15A 当前资产实际为 9 个材质槽（不是 8 个）；验证脚本按真实槽位逐槽审计并全部 PBR Lit，三贴图齐全，无 fallback。每张截图均为独立文件，非同一图复用；展示视角已隐藏另一阵营，双阵营 RTS 图同时显示蓝/红两座建筑且不再裁切。

## 2. 逐建筑自检

### 2.1 V14 ArmorFactory

- 轮廓：由蓝/红两座完整厂房组成，双坡屋面、烟囱、通风/采光窗、卷帘门、门前堆垛与混凝土基座构成完整体积；无不自然缺块或悬浮主体。
- 结构逻辑：蓝/红双阵营采用相同结构与不同涂装，具有可辨识工业厂房逻辑；无双阵营模型互相穿插或重复堆叠方块制造复杂感。
- 材质：8 槽均为 PBR Lit，金属屋面/涂装/混凝土/木材/玻璃具有可区分的色相、粗糙度与反射层级；未用高金属度或高光掩盖结构粗糙。
- 实际 RTS 视角：轮廓清楚、阵营色可辨，蓝/红 RTS 图与实际战场视角可读；无“积木拼装”式明显堆叠缝隙。
- 自检结论：**未发现明确结构硬伤；按“无明确结构问题不无意义重制”保留现有资产。仍存在风格化简化，最终是否达到审美要求由 ChatGPT 裁定。**

### 2.2 V15A ArtilleryFactory

- 轮廓：长条主厂房 + 多跨桁架/坡屋面 + 警示条、采光窗、屋顶设备、门前路缘与混凝土基座构成完整工业设施，体量与附属结构比例合理。
- 结构逻辑：屋架、墙面分缝、门窗、路缘与设备具有可读的军事工业建筑层次；未见明确悬空、空洞、重复模块、穿插或基座断层。
- 材质：9 槽均为 PBR Lit，金属结构、金属屋面板、混凝土、玻璃/窗、涂装、警示色有明确区分；粗糙度与反射差异可辨。
- 实际 RTS 视角：蓝/红双阵营在俯视角下轮廓与警示色可辨；双阵营 RTS 图中两座建筑完整、无裁切。
- 自检结论：**未发现明确结构硬伤；保留现有资产，不自行签署 PASS，等待 ChatGPT 独立审美裁定。**

### 2.3 V15B ResearchCenter

- 轮廓：浅色混凝土/石材主体 + 穹顶 + 屋顶设备/空调/天线/罐体 + 门厅与台阶构成完整科研建筑，体量组合自然。
- 结构逻辑：穹顶与主体、设备与屋面、门厅与主体的衔接清楚；未见明确悬空、空洞、重复方块或异常穿插。
- 材质：8 槽全部 PBR Lit，混凝土/白色涂装/金属穹顶/蓝灰玻璃/木箱/屋面设备具有可区分的粗糙度与反射；无纯色塑料感压平。
- 实际 RTS 视角：RTS 镜头下穹顶轮廓和蓝/红阵营色可辨；双阵营图完整显示两座建筑。
- 自检结论：**未发现明确结构硬伤；保留现有资产，不自行签署 PASS，等待 ChatGPT 独立审美裁定。**

## 3. 本轮是否修改模型/材质/贴图/Shader

- 本轮**未修改**三座建筑的 FBX、Prefab、PBR 材质、贴图或 Shader；未执行“只调颜色/加装饰件/堆重复方块/提高金属度掩盖粗糙”等被禁止做法。
- 理由：依据执行令 8.4“如果模型质量达到要求，保留现有资产；不为追求修改数量而无意义重制”，在真实 Unity 渲染自检中未发现明确的悬空、穿插、重复空洞、积木式硬伤；剩余问题属于风格化简化层级，是否构成不通过由 ChatGPT 独立审美裁定。
- 诚实限制：现有资产仍为程序化/半写实风格化工业建筑，细节密度与写实 3A RTS 仍有差距；MainAgent 不将“FBX 已接入/材质槽齐全/无 fallback”作为美术 PASS 理由。

## 4. 证据文件索引

| 目录 | 文件 |
|---|---|
| `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/` | `V14_ArmorFactory_Blue_hero.png`、`V14_ArmorFactory_Red_hero.png`、`V14_ArmorFactory_BlueRed_game_rts.png`、`V14_ArmorFactory_Blue_game_rts.png`、`V14_ArmorFactory_Red_game_rts.png` |
| `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/` | `V15A_ArtilleryFactory_Blue_hero.png`、`V15A_ArtilleryFactory_Red_hero.png`、`V15A_ArtilleryFactory_BlueRed_game_rts.png`、`V15A_ArtilleryFactory_Blue_game_rts.png`、`V15A_ArtilleryFactory_Red_game_rts.png` |
| `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/` | `V15B_ResearchCenter_Blue_hero.png`、`V15B_ResearchCenter_Red_hero.png`、`V15B_ResearchCenter_BlueRed_game_rts.png`、`V15B_ResearchCenter_Blue_game_rts.png`、`V15B_ResearchCenter_Red_game_rts.png` |
| 审计日志 | `06_VISUAL_REVIEW/verify_attempt3.log`、`verify_attempt3.json` |

## 5. 最终状态

| 建筑 | MainAgent 技术审计 | MainAgent 审美结论 | 最终状态 |
|---|---|---|---|
| V14 ArmorFactory | 真实渲染齐全、技术指标通过、无明确结构硬伤 | 不自签 PASS | **PENDING_CHATGPT_REVIEW** |
| V15A ArtilleryFactory | 真实渲染齐全、技术指标通过、无明确结构硬伤 | 不自签 PASS | **PENDING_CHATGPT_REVIEW** |
| V15B ResearchCenter | 真实渲染齐全、技术指标通过、无明确结构硬伤 | 不自签 PASS | **PENDING_CHATGPT_REVIEW** |