# GR-P0-06V — VISUAL EVIDENCE REVIEW ACCESS & ART GATE · EXECUTION REPORT

- Stage status: **`VISUAL_REVIEW_ACCESS_READY`**（仅表示视觉审查证据访问包已整理并发布；**不是**美术 PASS、整体战场 PASS 或 GR-P0 最终 PASS）
- Report generation time: 2026-12-28 (UTC+8)
- Formal project: `E:\Game_AI_Agent\GreyRidgeGame`
- Formal branch: `wp/integrate-v035`
- Formal start HEAD: `200c8272b15662dc117070c181ed3c3fb420f5d6`
- Formal payload local commit: `d87889780022a7b4cf9f6a190bc77127cb210d4d`（仅包含 `Docs/Evidence/GR_P0_06V/` 的 80 个文件；未 Push / Merge / Rebase）
- Source stage: `GR-P0-06R`（公开源提交 `f4f32259b5d44716f8f4f11fd0a97f7e18e7370d`）
- Public review repository: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable` / branch `main`
- Public payload commit: `96721be4cac1a0dfd33a924e66677b8731b6a1bd`
- Public stage directory: https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_06V

## 1. 执行边界与声明

- 本轮唯一执行节点：Doubao Work MainAgent；未创建、调用或委派任何子智能体。
- 未启动 Unity，未启动 Blender，未重新构建，未重跑测试，未重新截图，未重新渲染；本轮只整理和发布 GR-P0-06R 已有真实 Unity 运行截图。
- 未修改任何正式游戏美术资产、运行时代码、场景、ProjectSettings、渲染管线配置、已有阶段证据或原始 PNG。
- 未要求用户上传 ZIP / PDF / 图片 / 日志或任何附件；全部材料通过公开 GitHub 仓库匿名可读链接交付。
- 未启动 P1；Android 继续 `BLOCKED`。
- 未自行签署任何建筑美术 PASS、整体战场美术 PASS 或 GR-P0 最终 PASS；最终独立技术与美术裁定提交 ChatGPT。
- JPEG 审查副本只做允许的等比例缩放与 JPEG 压缩；未使用 AI 重绘、AI 超分、AI 修复、Photoshop 美化、Blender 重渲染或任何替换/合成画面；未修改亮度、对比度、饱和度、色温、阴影、光照、背景或构图。

## 2. 视觉审查访问包产出统计

| 项目 | 结果 |
|---|---:|
| 原始 PNG 总数量（GR-P0-06R） | 130 |
| 原始 PNG 核验通过（字节/分辨率/SHA-256 对 capture_manifest 与 GR_P0_06R_SHA256SUMS） | 130/130 VERIFIED |
| 入选独立 JPEG 审查副本 | 60 |
| JPEG 转换成功 / 失败 | 60 / 0 |
| 分类联系表 | 4 |
| JPEG 副本总字节数 | 2,622,994 bytes |
| 单张最大 JPEG | 81,803 bytes（`PC_run_1280x720_tech_expanded.jpg`） |
| 单张最小 JPEG | 15,193 bytes |
| JPEG 尺寸上限 | ≤960×540；1280×720→960×540；1600×900→960×540；无放大 |
| JPEG Quality 参数 | 70（全部 60 张均满足目标 ≤250 KB） |
| 转换工具 | Pillow 13.0.0（Python 3.13.16）；LANCZOS；RGB/sRGB；optimize=true；4:2:0 |
| 原始 PNG 前后哈希不变核验 | 130/130 PASS |

类别覆盖：

| 类别 | 入选数量 | 覆盖内容 |
|---|---:|---|
| Battlefield | 8 | 蓝红同屏全景、蓝/红方 RTS 全景、NC 高地、A/B 同镜头 overview、整体光照、建筑与道路连接 |
| Buildings | 20 | V14 / V15A / V15B 正面（蓝/红）、侧面、斜上、RTS、蓝红同框；建筑与地形融合（V14/V15B） |
| Terrain | 10 | NW 高地正面/斜上、NC/NW 斜坡近景、草地、泥地/弹坑土壤、混凝土、草甸 RTS、弹坑低角度/近景 |
| Roads | 4 | 道路近景、RTS、波浪路缘近景、道路 A/B 对照 |
| Vegetation | 4 | 北侧/西侧植被近景与 RTS |
| Settlement | 5 | 民房 A / B / C 近景、聚落排景、北侧聚落 RTS |
| Ruins | 3 | 北侧/南侧废墟近景、东侧废墟 RTS |
| Gameplay | 6 | 1280×720 战斗 HUD、1600×900 战斗 HUD、科技面板、结算、多单位、战斗特效 |
| **合计** | **60** | 满足至少 30 张与建议 40–60 张；满足全部必选类别 |

说明：A/B 名称含 `Legacy_P0_04` 的对照图来自 GR-P0-06R 官方实跑采集目录，并明确标注为同机位 Legacy 基线对照；不作为当前版本唯一画面。

## 3. 公开审查入口

- 审查访问索引：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/REVIEW_ACCESS_INDEX.md
- 视觉审查报告：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/VISUAL_REVIEW_REPORT.md
- 视觉审查清单（60 张）：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/VISUAL_REVIEW_MANIFEST.csv
- 全部 130 张原始 PNG 来源清单：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/SOURCE_MAPPING/source_png_manifest.csv
- 原始 PNG→JPEG 映射（130 行）：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/SOURCE_MAPPING/source_png_to_jpeg.csv
- JPEG SHA-256 清单：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/SOURCE_MAPPING/jpeg_sha256_manifest.csv
- 转换日志：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/SOURCE_MAPPING/conversion_log.txt
- SHA-256 sums：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/SHA256SUMS.txt
- 匿名回读验证 JSON：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/blob/main/GR_P0_06V/GITHUB_READBACK/visual_readback_verification.json
- 联系表（4 张）：
  - `GR_P0_06V/CONTACT_SHEETS/Battlefield_Overview.jpg`
  - `GR_P0_06V/CONTACT_SHEETS/Three_Core_Buildings.jpg`
  - `GR_P0_06V/CONTACT_SHEETS/Terrain_Road_Vegetation_Settlement.jpg`
  - `GR_P0_06V/CONTACT_SHEETS/HUD_Gameplay_VFX.jpg`

## 4. 匿名回读、SHA-256 与 Git Blob 核验

发布 payload 提交 `96721be4cac1a0dfd33a924e66677b8731b6a1bd` 后，使用匿名 GitHub API（commit-pinned tree）与 commit-pinned raw URL 逐文件回读，未使用登录凭据：

| 指标 | 结果 |
|---|---:|
| GitHub API 仓库文件树总 blob 数 | 1,627 |
| `GR_P0_06V/` 在该提交的文件数 | 80 |
| 待核验文件数（排除自生成回读 JSON） | 80 |
| 独立 JPEG 代理文件数 | 60 |
| 联系表文件数 | 4 |
| CSV 文件数 | 6 |
| Markdown 文件数（payload 提交时） | 2 |
| 其他文件数 | 8 |
| HTTP 成功数（排除自生成回读 JSON） | 80/80 |
| SHA-256 匹配数 | 80/80 |
| Git Blob SHA 匹配数 | 80/80 |
| 失败文件数 | 0 |

说明：首轮回读时 `GITHUB_READBACK/visual_readback_verification.json` 尚未存在于被校验提交，因此 `self_generated_readback_json_present_in_github_tree=false`；该自生成 JSON 明确不纳入自身验证对象与匹配合计。随后将本报告、`GIT_PROTECTION/commit_info.md` 与最终回读 JSON 追加到公开仓库，最终 JSON 将在包含这些文件的提交上重新匿名回读，覆盖全部 82 个非自生成文件（60 JPEG + 4 联系表 + 6 CSV + 4 Markdown + 8 其他），自生成回读 JSON 仍单独排除。以同目录最终 `visual_readback_verification.json` 中的计数与 `failed_files` 为准。

## 5. Git 保护与用户工作区核验

- 8 个保护文件逐项哈希比对：**8/8 MATCH**（见 `GIT_PROTECTION/protected_hashes_start.csv` 与 `GIT_PROTECTION/protected_hashes_final.csv`）。
- 用户既有未提交文件快照（GR-P0-06R `00_PREFLIGHT/user_uncommitted_snapshot.csv`）：**718/718 MATCH，0 MISMATCH，0 MISSING**（见 `GIT_PROTECTION/user_snapshot_preservation_check.json`）。
- 原始 PNG 转换前后：**130/130 unchanged**（见 `SOURCE_MAPPING/original_png_immutability_check.json`）。
- 正式工程本地提交仅包含 `Docs/Evidence/GR_P0_06V/`（提交 `d87889780022a7b4cf9f6a190bc77127cb210d4d`，80 文件），未混入既有用户修改；未使用 `git add -A` / `git add .`；未 Push / Merge / Rebase / 重写历史。
- 未启动 Unity、Blender 或构建进程；未清空 Library / DataStore / Unity 缓存；未删除 Assets / ProjectSettings；未删除或覆盖旧版建筑、R2/R3 回退资产。
- 8 个保护文件清单：`PC_RPAsset`、`Mobile_RPAsset`、`UniversalRenderPipelineGlobalSettings`、`ProjectSettings.asset`、`EditorBuildSettings.asset`、`version-counter.json`、`00_MainMenu.unity`、`01_GreyboxBattle.unity`。

## 6. 状态与下一步

- 本轮最终目标状态：**`VISUAL_REVIEW_ACCESS_READY`**。
- 不宣称美术 PASS、整体战场 PASS 或 GR-P0 最终 PASS；等待 ChatGPT 独立审查节点进行视觉审查与技术/美术裁定。
- 不启动 P1；Android 保持 `BLOCKED`（未获得真实设备运行证据）。
- 按既定流程，已将本轮完成摘要与公开审查入口提交网页版 ChatGPT，并将 ChatGPT 回复中面向 Agent 的执行令原样转交当前对话后停止。