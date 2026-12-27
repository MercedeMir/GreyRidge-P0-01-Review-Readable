# GR-A-01-REVIEW-FIX-01 — 修订单与修订记录（Limited Revision Record）

| 项目 | 内容 |
|---|---|
| 修订令 | `GR-A-01-REVIEW-FIX-01`（ChatGPT 独立审查结果：PARTIAL，等待限定范围修订） |
| 修订日期 | 2026-12-28（UTC+8） |
| 修订前公开状态 | 公开审查仓库 `MercedeMir/GreyRidge-P0-01-Review-Readable` 分支 `gr-a-01`，HEAD `066d3c390e36b9916ad2453cc1b2d8c0892d8f62`；七份正式文档内容提交 `3a840da49c45c9b72b74bc13e57c922fdf550f81` |
| 修订后发布 | 仍在原独立分支 `gr-a-01`，以新增提交发布（不改写/不删除历史提交）；新 commit SHA、公开 URL、匿名回读与文件哈希见随后提交的 `GR_A_01_REVIEW_FIX_01_PUBLISH_VERIFICATION.md` |
| 本轮状态 | **READY_FOR_REVIEW**（FIX-01 / FIX-02 / FIX-03 与 X 裁定写入均已完成，提交 ChatGPT 复审；**不是 PASS**，不自行宣布 ChatGPT PASS） |
| 正式工程 | `wp/integrate-v035` / HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012` 未改；`GR-P0-06W DEVELOPMENT FREEZE` 继续有效 |

## 1. 修订范围与变更文件

本轮严格只修订执行令指定的三个问题，只改以下 3 份文档并新增本记录与发布核验文件；其余文档、历史证据、正式工程均未改。

| 文件 | 修订前（`3a840da`） | 修订后（本轮本地实测） | 修订内容 |
|---|---|---|---|
| `GR_A_01_ART_DIRECTION_BIBLE.md` | 41,151 bytes；SHA-256 `2F02BBDF76022D5FC01A672EA2701E15D6A22B884990D090FBD4C74CCAFCD732` | **51,831 bytes**；SHA-256 `2C92113D55546CA192EB8F2C8E3C7F67B4945DFDBB183ECD21CB4563CC825777` | 文档版本升为 V1.1；仅响应 **FIX-03**：新增 §5.1.1（Roughness/Smoothness 换算、Metallic/Smoothness 通道定义、`T_PBR_Mask` 打包、URP Lit 实际槽位、资产卡记录、PC/Android 压缩后通道一致性检查）；§5.1 第 1–3 条、§5.2 材质表新增 `Smoothness = 1 − Roughness` 目标列、§10.1 Asset Review 材质检查项同步 |
| `GR_A_01_PC_ANDROID_UI_SPEC.md` | 50,851 bytes；SHA-256 `A6DE919BDF4B5522BDF1093562000C886AF9E84576BCFF9E07ECDC6FD1FEEFDC` | **58,666 bytes**；SHA-256 `E2D00C3E0639BF978C9A4EC9A892220CE5657D63CD3875258B70D689C50F927C` | 文档版本升为 V1.1；仅响应 **FIX-01 + FIX-02**：§3.1/§3.2 把四类指标分列；新增 §5.1.1 四类独立指标；重写 §5.2 为 11 个核心区外探针 + 1 个核心区内对照探针及独立统计；§7 修订控制更新 |
| `GR_A_01_P0_STAGE_CROSSWALK.md` | 33,024 bytes；SHA-256 `308964656348C49D2FA70802995096629442544CCE9F275DBFC16CC533EF91F4` | **33,342 bytes**；SHA-256 `5B175C8A9A1857E38C299EE529C552E2DC307677FA7AE28498D6A5B6872C4467` | 文档版本升为 V1.1；§1.2 改为正式裁定登记，写入 X-01/X-02/X-03 已裁定口径（不再待审）；同步 §3 读表规则与 §5 F 阶段行 |
| `GR_A_01_REVIEW_FIX_01_RECORD.md`（本文件） | 新增 | 哈希/字节数见 `GR_A_01_REVIEW_FIX_01_PUBLISH_VERIFICATION.md` | 简明修订记录 |

**未修改文档**（保持原提交）：`GR_A_01_ASSET_DISPOSITION_SPEC.md`、`GR_A_01_PLATFORM_PERFORMANCE_BUDGET.md`、`GR_A_01_QUALITY_ACCEPTANCE_STANDARD.md`、`GR_A_01_EXECUTION_REPORT.md`（以上仍在 `3a840da`），以及 `GR_A_01_PUBLISH_VERIFICATION.md`（仍在 `066d3c3`）。本轮未重写七份文档、未改 V1.1 战略规划 V1.0/V1.1、未改资产处置等级、未扩大 P0 范围、未修改已通过的性能指标。

**口径优先级说明**：因执行令禁止改写未指定文档，上述未修改文档中仍可能保留 V1.0 时期的旧表述（如 X-01/X-02“待审查确认”、原 12 探针等）。这些旧表述不构成本轮裁定后的执行口径；凡与修订后三份文档不一致处，**以本轮修订后的 `GR_A_01_PC_ANDROID_UI_SPEC.md` V1.1、`GR_A_01_ART_DIRECTION_BIBLE.md` V1.1、`GR_A_01_P0_STAGE_CROSSWALK.md` V1.1 为准**，待后续授权同步。

## 2. FIX-01 — PC UI 遮挡指标（已修订）

修改文件：`GR_A_01_PC_ANDROID_UI_SPEC.md`（§3.1、§3.2、§5.1、§5.1.1）。

- 明确区分四类**独立**指标，不得互相替代：
  1. **HUD 实际矩形并集面积**：`A_HUD = area(∪ 当前状态真实 HUD 矩形)`；保留既有各状态预算：P0 84,520 px²（4.08%）、P1 172,600（8.32%）、P2 169,960（8.20%）、P3 456,152（22.00%）、P4 428,712（20.67%）、P5 387,752（18.70%）；阈值：默认≤5%、选中≤10%、任意单面板展开≤30%；不擅自扩大面板。
  2. **全屏可见战场面积**：`A_vis = 2,073,600 px² − A_HUD`；按现有预算计算：P0 1,989,080（95.92%）、P1 1,901,000（91.68%）、P2 1,903,640（91.80%）、P3 1,617,448（78.00%）、P4 1,644,888（79.33%）、P5 1,685,848（81.30%）；标注为设计计算值、全部【未验证】。
  3. **核心战区遮挡率**：`area(Core ∩ A_HUD) / 746,496 × 100%`；**所有 PC 状态必须 0%**（任一 HUD 实际矩形与核心战区相交即失败）。
  4. **核心区外探针可观察性与可选择性**：按 §5.2 探针级统计（见第 3 节）。
- **已移除**“全屏 95% 无遮挡 / 中央无遮挡可交互 ≥95%”作为所有面板状态共同硬指标的错误表述；仅在 P0 默认态保留计算值 95.92% 作为 P0 参考，并说明 P3–P5 几何上不可能达到全屏 95%，不得用面积替代可观察/可选择实测。
- 未改 Android 布局/触控指标，未改既有各状态 HUD 面积预算，未改其他已通过指标。

## 3. FIX-02 — PC 探针分类（已修订）

修改文件：`GR_A_01_PC_ANDROID_UI_SPEC.md`（§5.1、§5.2）。

- 原 12 个探针明确拆分为：**11 个核心区外探针 + 1 个核心区内对照探针**。
  - **核心区外 11 个**：3 个可选中单位（左带≥2、下带≥1；至少 1 个非己方或不同兵种）+ 4 个道路（左带路面 2、下带路面 1、上带或左/下带另一处 1；≥2 命令下达点、≥2 可读性识别）+ 4 个战术目标（左/下/上带或屏幕外缘可见带，左带与下带各≥1）。
  - **核心区内对照 1 个**：固定位于核心战区内部且与任何 HUD 无交集的可选中单位，用于验证相机/场景/输入基线。
- **预注册固定**：12 个探针在测试前按 1920×1080 基线写入布局 JSON 与脚本，其他分辨率按同一缩放系数映射；同一分辨率下 P0 及 P1–P5 各状态共用同一组坐标，不得按状态移动/重摆；被 HUD 遮挡即记录失败，不得改坐标规避。
- **分别统计**：
  - 核心区外**可观察 11/11（100%）**；
  - 核心区外**可选择 11/11（100%）**，每探针连续 3 次重复，共 33/33 一致；
  - 核心区内对照**单独报告**：可观察 1/1、可选择 1/1、重复 3/3；不并入核心区外 11 个的分子/分母；对照失败则该状态测试基线无效，不能替代核心区外结果；
  - 保留真实输入、连续重复、面板空白区 ≥20 次点击 0 吞点击、操作步数/耗时与可读性要求；
  - 明确禁止移动/重摆探针、隐藏/关闭 HUD、缩小不可读、裁剪/后处理截图或调整相机移出截图规避验收。

## 4. FIX-03 — PBR Roughness / Smoothness（已修订）

修改文件：`GR_A_01_ART_DIRECTION_BIBLE.md`（§5.1、§5.1.1、§5.2、§10.1）。

- 明确 **`Smoothness = 1 − Roughness`**（`Roughness = 1 − Smoothness`）；禁止把 Roughness 数值直接写入/当作 Smoothness；§5.2 表新增 `Smoothness 目标（= 1 − Roughness，写入 Mask.A）` 列（如涂装金属 R 0.50–0.70 → S 0.30–0.50；混凝土 R 0.85–0.95 → S 0.05–0.15；玻璃 R 0.08–0.25 → S 0.75–0.92）。
- **Metallic 通道定义**：`_MetallicGlossMap.r` = 金属度 0–1（0=非金属，1=裸金属）；**Smoothness 通道定义**：`_MetallicGlossMap.a` = 光滑度 0–1（线性 = 1 − Roughness）；`_OcclusionMap.g` = AO。
- **贴图打包**：标准 `T_PBR_Mask` RGBA 线性贴图：R=Metallic、G=AO、B=保留常量 1.0、A=Smoothness（= 1 − Roughness）；`_BaseMap` RGB=sRGB BaseColor，A 不承载 Smoothness；`_BumpMap` 为切线法线；非 URP ORM 等打包必须先重映射。
- **URP Shader 实际槽位**（以正式工程只读核对为准）：核心建筑 R4 材质使用 `Universal Render Pipeline/Lit`（GUID `933532a4fcc9baf4fa0491de14d08ed7`，`_WorkflowMode: 1`）；实际属性 `_BaseMap`、`_BumpMap`、`_MetallicGlossMap`、`_OcclusionMap`、`_EmissionMap`；`_METALLICSPECGLOSSMAP` + `_SmoothnessTextureChannel = 0` 时 `metallic = _MetallicGlossMap.r`、`smoothness = _MetallicGlossMap.a × _Smoothness`；`_OcclusionMap` 读 G 通道。
- **新资产强制设置**：`_Smoothness = 1.0`、`_SmoothnessTextureChannel = 0`；非 1.0 标量需按 `Mask.A = 目标 Smoothness ÷ _Smoothness` 反算并记录/审查。**只读现状警示**：R4 样例当前 `_Smoothness = 0.36`，最终光滑度 = Mask.A × 0.36，仅作事实记录，不是新资产默认值，也不代表 R4 达标（仍为“大幅重制”）。
- **资产卡记录**：分列 Roughness（源值）与 Smoothness（写入值 = 1 − R），记录打包贴图/哈希、Shader/GUID/关键字、实际槽位映射、标量、平台压缩设置、源通道校验、压缩后通道核验、视觉证据。
- **PC/Android 压缩后通道一致性检查**：两端同主贴图同通道语义；Mask 均线性/sRGB OFF、含 Alpha（PC BC7 RGBA；Android ASTC RGBA；禁止 BC1/DXT1 或 RGB24 等无 Alpha 格式）；`_SmoothnessTextureChannel = 0`；压缩后解码回读与主贴图比较：R/A/AO 相关系数 ≥0.98、MAE ≤5/255、无 R/A 互换/A 全 1/灰度直通；粗糙度阶梯最终值 mip0 偏差 ≤0.03 且方向正确、两端一致。当前检查结果全部【未验证】。

## 5. X-01 / X-02 / X-03 裁定写入（已更新交叉表）

修改文件：`GR_A_01_P0_STAGE_CROSSWALK.md`（§1.2、§3 读表规则、§5 F 阶段行）。

- **X-01**：ChatGPT 裁定**接受**——F 在 E PASS 等既定入口满足后启动；F 内按 **M1→M2→M3→M4 严格串行**实施和独立验收；四项全部通过后 F 阶段 PASS。
- **X-02**：ChatGPT 裁定**接受**——M5 为 **F PASS 后、G 启动前**的独立里程碑，必须另行授权和独立验收；G 入口要求 F PASS + M5 验收完成。
- **X-03**：ChatGPT 裁定**接受**——区分视觉/UI 依赖产出与产品功能实施阶段（M2 消费 E 单位/特效/音景及 B 美术语言；M3 消费 D 地图美术与 C UI 基本态；M4 消费 C UI 规范与 E 音景；批量替换仍只在 D/M5 授权范围）。
- §1.2 标题、列头、三行内容与读表规则已改为“已裁定/正式执行口径”，不再存在“等待 ChatGPT 裁定/待确认”的状态标记。

## 6. 合规与冻结声明

- 本轮仅文档修订：**未修改正式工程**（`wp/integrate-v035` / HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`；本地 `git status --short` 保持原 37 条，与修订前一致）；未启动 Unity；未构建；未测试；未运行 Player；未重新截图；未修改现有美术资产/受保护文件；未 Push/Merge/Rebase 正式工程；未启动 P1；未创建子智能体；未删除/覆盖/移动任何历史证据与用户工作区文件；未要求上传附件；未重做画廊/联系表/截图；未覆盖 V1.0/V1.1 或旧文档历史提交。
- 除对正式工程与 V1.1 的只读检查外，未作其他调查/制作；唯一对外写入为公开审查仓库 `gr-a-01` 分支的新增提交。
- **GR-A-01-REVIEW-FIX-01 完成不代表 ChatGPT PASS，也不代表解除 GR-P0-06W DEVELOPMENT FREEZE。正式工程继续冻结；等待 ChatGPT 对修订的独立复审与用户明确授权后，才能进入下一阶段。**

**END OF GR-A-01-REVIEW-FIX-01 — LIMITED REVISION RECORD**