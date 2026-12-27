# GR-P0-04 关闭执行报告（Visual Quality Finalization & Battlefield Integration）

- 执行日期：2026-12-27（Asia/Shanghai）
- 执行主体：Doubao MainAgent（唯一执行主体；未创建、调用或委派任何子智能体）
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`
- 分支：`wp/integrate-v035`
- 基线：`ab5d96d60985b494edba6d1c298407dad7fd90f6`（GR-P0-03 主提交 `3f256f79c62c3b725c33a1432c3abc8578ef1674`）
- 最终状态：**本轮授权工作已执行完毕，技术证据已闭环；三座建筑美术与整体画面结论等待 ChatGPT 独立审查。MainAgent 不自签建筑美术 PASS，不自签 P0 最终 PASS，不启动 P1。**

> 在线审查入口：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_04`
> 本报告及全部证据均为仓库内可直接读取的明文件，未使用加密 ZIP，不要求用户通过对话上传任何附件或搬运文件。

## 1. 本轮目标与完成情况

| 验收项 | 结果 | 证据 |
|---|---|---|
| 任务 A：UDS 稳定性与隔离启动 | 稳定完成（沿用 P0-03 根因结论与 WMI 隔离方案） | `01_UDS_RECOVERY/README.md`、`01_UDS_RECOVERY/final_jobs/` |
| 任务 B：三座建筑 R3 返工与旧版回退 | 已完成资产重制、材质重做、Unity 实跑取证；美术结论待审查 | `05_*`、`06_*`、`07_*`、`R3_SOURCE/` |
| 任务 C：正式战场独立接入 | 已完成（`P1Base`/`P1BaseArt` 运行时加载，真实 `01_GreyboxBattle` 六座蓝/红建筑验证） | `08_BATTLEFIELD_INTEGRATION/README.md`、`08_*/captures/`（29 张） |
| 任务 D：战场环境视觉改善 | 已实质改善地表/道路/广场/混凝土/屋顶/高地/光照，并记录剩余问题与下阶段清单 | `09_ENV_VISUAL_IMPROVEMENT/README.md`、`10_WINDOWS_BUILD_RUN/` |
| 任务 E：HUD 与流程回归 | 1280×720 与 1600×900 布局、科技面板、结算均通过 | `11_HUD_AND_FLOW/README.md` |
| EditMode 全量 | **362/362 Passed**（exit 0） | `02_EDITMODE/editmode.xml`、`job_result.json`、`unity.log` |
| PlayMode 专项（P0 核心缺陷） | **20/20 Passed**（exit 0） | `03_PLAYMODE_TARGETED/playmode_targeted.xml`、`unity.log` |
| PlayMode 全量 | **71/71 Passed**（exit 0，最终 attempt4） | `04_PLAYMODE_FULL/playmode.xml`、`job_result.json`、`unity.log` |
| Windows Development Build | **Succeeded**（attempt8，0 error / 0 warning） | `10_WINDOWS_BUILD_RUN/pc-build-record.json`、`build_unity.log` |
| Windows 实跑与自动验收 | **exitCode=0，verifyOk=true，57 captures（55 PNG + verify.json/log）** | `10_WINDOWS_BUILD_RUN/pc_run_result.json`、`captures/`、`verify.log` |
| Git 保护与本地独立提交 | 全部保护文件恢复基线；不混入历史工作区；不 Push/Merge/Rebase 正式工程 | `12_GIT_PROTECTION/README.md` |
| Android | **BLOCKED**（无真实设备运行验证；未更改签名配置/未索取私钥；未把 Debug 自动签名称为正式签名） | `12_GIT_PROTECTION/ANDROID_BLOCKED_STATUS.md` |
| P1 | **NOT STARTED** | 全文与 Git 状态 |

## 2. 工程边界与安全执行摘要

- 所有 Unity Editor 自动化作业（EditMode、PlayModeTargeted、PlayMode、BuildPc）均通过 `P0_04_EVIDENCE/scripts/run_unity_job.ps1` 的 WMI `Win32_Process.Create` 包装启动，未从 Agent Shell 直接启动 Unity；每个最终 `job_result.json` 均为 `launchMode=Wmi`、`postUnityFamilyProcessCount=0`。
- 正式工程未执行 Push / Merge / Rebase；本地提交只包含本轮明确授权的 P0-04 文件，未使用 `git add -A` 或 `git add .`。
- 保留 25 条历史工作区内容与既有未提交修改（README、PC_RPAsset、Mobile_RPAsset 等）；保留旧版 V14/V15A/V15B 与 P0-03 R2 资产（回退路径）。
- 未删除 Assets / ProjectSettings，未清空 Library 或 DataStore，未修改 RPAsset 内容，未改 Android 签名配置，未启动 P1。

## 3. 任务 A：UDS 稳定性（沿用 P0-03 根因，P0-04 用 WMI 隔离验证）

P0-03 已定位根因：Doubao sbox 注入链在 `Unity.DataStore.exe` 启动后约 0.9–3.0 秒以 `0xC0000005` 崩溃；将 Unity 作业通过 WMI `Win32_Process.Create` 启动、绕开 Agent sbox 注入链后，UDS 正常完成 DataStore 初始化与 Asset Pipeline Refresh。本轮未重新进行环境根因实验，复用 P0-03 已验证的隔离启动脚本，并将所有授权 Unity 作业串行执行（同一时刻仅一个 Unity 族进程）。最终作业均无 UDS 异常、无残留 Unity 进程。

| 最终作业 | attempt | exitCode | 墙钟耗时 | Unity 版本 | 说明 |
|---|---:|---:|---:|---|---|
| EditMode | attempt2 | 0 | 47.23 s | 6000.7.0f1 | 362/362 |
| PlayModeTargeted | attempt2 | 0 | 66.01 s | 6000.7.0f1 | 20/20（P1CoreDefectClosurePlayModeTests） |
| PlayMode | attempt4 | 0 | 154.60 s | 6000.7.0f1 | 71/71（最终有效 XML） |
| BuildPc | attempt8 | 0 | 107.11 s | 6000.7.0f1 | Development，Mono2x，D3D11 |
| CompileCheck | attempt1 | 0 | — | 6000.7.0f1 | 预检编译检查 |

每个作业的完整 `job_result.json`、`command.txt`、`uds_summary.txt` 在 `01_UDS_RECOVERY/final_jobs/`；启动/包装/PC 实跑脚本副本在 `01_UDS_RECOVERY/scripts/`。`uds_summary.txt` 记录 `Unity Data Store running and initialised` 与 `Asset Pipeline Refresh ... Total` 正常完成。

## 4. 任务 B：三座建筑视觉重制（R3；用户指令中称 R2 返工版）

### 4.1 资产与版本保护

三座建筑均以独立 `R3` 目录生成，未覆盖旧版 V14/V15A/V15B 或 P0-03 R2：

- FBX：`Assets/GreyRidge/Art/Resources/P1Buildings/R3/{ArmorFactory_R3,ArtilleryFactory_R3,ResearchCenter_R3}.fbx`（旧 `R2/` 与旧版 prefab 保留）
- 材质：`Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R3/{V14,V15A,V15B}/` 各 12 个 URP/Lit `.mat`（共 36 个；含 `.meta`）
- 贴图：`Assets/GreyRidge/Art/Textures/Buildings/R3/{V14,V15A,V15B}/` 各 44 张 512×512 PNG（Base/Normal/MetalSmooth/AO；共 132 张；含 `.meta`）
- 源脚本与 manifest：`Tools/Blender/P0_04_R2/`（`build_r2_buildings.py`、`gen_r2_textures.py`、`make_r2_unity_assets.py`、`gen_battlefield_textures.py`、`improve_ground.py`、`gen_roof_texture.py`，`models/`、`out/`、`textures/r2_texture_manifest.json`）
- 每座建筑完整文件 SHA-256 见 `05/06/07_*/asset_hashes.csv`，总清单见 `13_HASHES/R3_ASSET_SHA256SUMS.csv`（342 个资产/元文件）。
- `unity_verify_entry.json` 记录实际运行时材质槽、贴图与包围盒检查；所有蓝/红实例均为8槽、8 PBR、8 三通道贴图命中、0 fallback。

### 4.2 三座建筑实际数据（来自 attempt8 Windows 实跑 verify.log / verify.json）

| 建筑 | 运行时资源 | 运行时 tris（蓝/红） | 运行时包围盒 (m) | 材质槽顺序（FBX） |
|---|---|---:|---|---|
| V14 ArmorFactory | `P1Buildings/R3/ArmorFactory_R3` | 14,012 / 14,012 | 9.22 × 6.38 × 6.40 | Concrete, Body, Stripe, Metal, Roof, Dark, Glass, Wood |
| V15A ArtilleryFactory | `P1Buildings/R3/ArtilleryFactory_R3` | 15,180 / 15,180 | 9.35 × 8.22 × 6.83 | Concrete, Stripe, Body, Metal, Roof, Glass, Dark, Wood |
| V15B ResearchCenter | `P1Buildings/R3/ResearchCenter_R3` | 16,132 / 16,132 | 9.10 × 5.95 × 5.86 | Concrete, Dark, Body, Metal, Glass, Stripe, Roof, Wood |

说明：V15A Blender 源三角面为 15,204，Unity 导入后为 15,180（导入差异）；V14/V15B Blender 与 Unity 一致。所有 R3 FBX 已启用 `isReadable: 1`（以便 PlayMode 资产契约测试读取网格并验证真实三角数）。

### 4.3 主要美术返工内容（不把面数/槽位/小零件数量当作质量目标）

- **V14 ArmorFactory R3**：保留双坡主厂房、翼楼、附楼、塔吊和烟囱总体方向；屋面肋条由 7 减至 4、屋顶天窗减为 2；增加混凝土门柱/门楣与卷帘门入口层次；附楼改单坡屋面并以钢梁铰接主厂房；翼楼肋条由 6 减至 3；降低屋顶/金属反射与统一高光。
- **V15A ArtilleryFactory R3**：保留三跨锯齿厂房、雷达塔、桁架吊装结构、锅炉附楼；每跨锯齿屋面重复肋由 3 减为 1 细缝并保留跨间梁，前龙门桁架斜撑由 11 减为 6（跨 W 桁架）；雷达塔改为紧凑方塔并直连主厂房西墙；删除横跨屋顶的 flying bridge/jib；双烟囱降高并由 H 型钢框连接；锅炉附楼屋面肋由 5 减为 2。
- **V15B ResearchCenter R3**：保留圆筒鼓座、半球穹顶、科研实验翼的方向；增加 12 个混凝土 corbel/dome collar 优化穹顶与鼓座衔接；玻璃穹顶肋由 12 减为 10 并改用 `M_BldDark` 降低玻璃反射；实验翼增加 6/5 跨窗带、深挑混凝土墩、腰线、遮阳板与深檐口，避免简单长方体；雨棚改双层板+钢吊杆/后梁回接实验翼。
- **统一 PBR 参数**：整体降低 metallic/smoothness（Body 0.55 / Roof 0.40 / Stripe 0.48 / Concrete 0.48 / Metal 0.52 / Dark 0.46 / Wood 0.50；玻璃 smoothness 0.72、Emission 降至 `(0.012, 0.020, 0.026)`），保留自然粗糙度与反射变化，避免用强高光掩盖模型问题。
- 每座建筑 7 张真实 Unity URP 截图：`front_Blue`、`side_Blue`、`elevated_Blue`、`game_rts_Blue`、`front_Red`、`elevated_Red`、`BlueRed_same_frame`，位于各建筑目录（来自 attempt8/run attempt5，1280×720，NVIDIA Quadro K4100M D3D11，`PC_RPAsset`，与战场相同渲染配置）。

**美术声明：以上为资产变化与实拍证据，不构成美术 PASS；V14/V15A/V15B R3 与整体画面结论等待 ChatGPT 独立审查。**

## 5. 任务 C：正式战场独立接入与真实 `01_GreyboxBattle` 验证

- `P1Base.cs` 增加 `P1Building.modelVariant`（`"R3"` / `"R2"` / 空）；三座核心建筑优先 `Resources.Load("P1Buildings/R3/<Kind>_R3")`，失败回退 R2/旧版；R3 实例 `localScale=0.92`。
- `P1BaseArt.cs` 按 `modelVariant` 选择 `Materials/R3/V14|V15A|V15B/`、`Materials/R2/...`、旧目录，并逐槽回退共享材质；运行日志 `BLD_REMAP team=0/1 sub=R3/V14|V15A|V15B slots=8 pbr=8 fallback=0`。
- 真实 `01_GreyboxBattle` 场景（Windows Development 构建）通过 `GRP0_04Verify` 调用真实 `P1BaseSystem.SpawnBuilding` 生成蓝/红两方三座建筑并扫描验证：

| 建筑 | 蓝方 team=0 | 红方 team=1 | 运行时验证 |
|---|---|---|---|
| V14 | pos (22,0,50) | pos (86,0,66) | `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 tris=14012 ok=True` |
| V15A | pos (42,0,50) | pos (93,0,67) | `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 tris=15180 ok=True` |
| V15B | pos (22,1,60) | pos (96,0,58) | `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 tris=16132 ok=True` |

- 真实战场截图共 29 张：`BF_V14/V15A/V15B_Blue/Red_{front,side,elevated,rts}.png`、`BF_V14_Blue_road_connection.png`、`BF_V14_Blue_terrain_fusion.png`、`BF_V15B_Blue_terrain_fusion.png`、`BF_AllThree_Blue_rts.png`、`BF_BlueRed_battlefield_sameframe.png`（位于 `08_BATTLEFIELD_INTEGRATION/captures/`）；同时 `10_WINDOWS_BUILD_RUN/captures/PC_run_1280x720_battle.png` 为主摄像机实际对局画面，能看到真实蓝方建筑进入正式战斗场景。
- 旧版资产与回退路径保留：`Assets/GreyRidge/Art/Resources/P1Buildings/R2/`、`Materials/R2/`、旧版 `Materials/V14|V15A|V15B/` 及旧 prefab 均未删除/覆盖。

## 6. 任务 D：战场环境视觉改善

本轮在任务 D 授权的环境美术范围内修改（未扩地图、未开发新系统）：

- 地表：`P1BattlefieldMap.cs` 的 `Geo.Ground` 改世界空间 UV（1 次平铺 = 3.6 m）；`Lit` 增加法线贴图参数并绑定 `_BumpMap/_NORMALMAP/_BumpScale=0.9`；`P1BattlefieldArt.cs` 的 `ApplyGroundPbr` 优先使用 V3 贴图（回退 V2），`_BumpScale=1.25`。`improve_ground.py` 生成 `Tex_P1GroundPBR_Base/MS/Normal_V3.png`（保留 V2）。
- 道路/广场/混凝土/屋顶/高地：新增 `Tex_RoadDirt(+Normal)`、`Tex_PlazaSlabs(+Normal)`、`Tex_ConcreteStain(+Normal)`、`Tex_RoofTiles(+Normal)`；道路、广场石板、路缘/台地/混凝土/民房墙、蓝/红台地 tint、民房屋顶（`roofAlt` 蓝灰 tint）、高地 `hillTop`/`hillSlope` 改用对应世界 UV 贴图；虚线颜色降为 `(0.44, 0.385, 0.30)`。
- 植被/废墟：`P1EnvArt.cs` 收窄路肩/草丛尺寸并降饱和调整草地、泥土、车辙、碎石颜色；`P1BattlefieldArt.cs` 调整树/灌木、`matStone`/`matStoneDark` tint（(0.80,0.78,0.73)/(0.62,0.61,0.57)）与 `matDebris` tint (0.265,0.245,0.215)。
- 光照：`P1LightingV13.cs` 升 `TunedAmbient` 为 (0.48,0.52,0.57)、`TunedFillIntensity` 0.30；仅在 PC 独立构建（`!Application.isEditor && !Application.isMobilePlatform`）且 Tuned 且非 experiment 时启用主光实时软阴影（`QualitySettings.shadows=All`、`shadowDistance=46`、2 级联、High、`sun.shadows=Soft`、`shadowStrength=0.50`、bias 0.06、normalBias 0.45）；Editor 测试/移动端保持原设置；未修改 RPAsset。
- 运行时 VFX 真实缺陷修复：`P1CombatVfx.Init` 中 `Shader.Find("GreyRidge/VFX/SoftSmoke")` / `FlameCore` 在构建中因无材质引用被裁剪，曾导致烟柱显示为不透明白色四边形；已新增 `Assets/GreyRidge/Art/Resources/P1Vfx/M_VfxSoftSmoke.mat` 与 `M_VfxFlameCore.mat`，`P1CombatVfx.cs` 在 `Shader.Find` 为空时从 Resources 取回 shader；player.log `VFX_INIT atlas=True smokeFrames=16 fireFrames=16 flash=True`，战场截图中白片消失。
- 环境改善实际可见：新 `BF_*` 截图可见广场石板、路肩/车辙、草丛、废墟/民房贴图、PC 实时阴影与阵营台地 tint；但整体仍偏暗、高地台地/坡面仍呈大块梯形（已用平铺纹理覆盖）、民房与道路/地面融合及光影层次仍有改进空间。详见 `09_ENV_VISUAL_IMPROVEMENT/README.md` 与 `NEXT_STAGE_ENVIRONMENT_BACKLOG.md`（不宣称环境美术已全部完成）。

## 7. 自动化测试闭环与真实失败修复记录

本轮最终测试结果（均为最终代码/资产状态）：

- **EditMode attempt2**：362 passed / 0 failed，exit 0，`editmode.xml`（362 个 `<test-case>`，全部 Passed），Unity 墙钟 47.23 s，测试耗时 1.588 s。
- **PlayModeTargeted attempt2**（filter `GreyRidge.P1.Tests.PlayMode.P1CoreDefectClosurePlayModeTests`）：20 passed / 0 failed，exit 0，`playmode_targeted.xml`（20 个 test-case），Unity 墙钟 66.01 s，测试耗时 28.09 s。
- **PlayMode 全量 attempt4**：71 passed / 0 failed / 0 skipped，exit 0，`playmode.xml`（71 个 test-case），Unity 墙钟 154.60 s，测试耗时 117.656 s；P0-D-01/D-02/D-04/D-05 修复未回退。

真实失败与修复（未归因环境、未删除/跳过测试，保留历史 XML）：

1. **attempt1：66/71（5 失败）**
   - 4 项：`P1ArtilleryFactoryV15APlayModeTests` / `P1ResearchCenterV15BPlayModeTests` 读取 `Mesh.triangles` 时 R3 FBX `isReadable=false` 报 `Not allowed to access triangles/indices`。修复：将 3 个 R3 FBX `.meta` 的 `isReadable` 设为 1 并重新导入；PlayMode 测试契约更新为 R3（`Materials/R3/V14|V15A|V15B`、8 槽、无旧 Canvas 槽、512 纹理、R3 三角数）。
   - 1 项：`P1MenuSceneFlowPlayModeTests.WpS2_05` 版本标签断言失败：构建脚本设置 `PlayerSettings.bundleVersion="0.43-p0-04-pc-verify"` 被 Unity 写回受保护文件 `ProjectSettings.asset`，导致 `Application.version` 含字母；从 `P0_01_EVIDENCE/protection/baseline_files/ProjectSettings__ProjectSettings.asset` 恢复基线（bundleVersion 0.39）后通过；最终构建 attempt8 后再次恢复基线并核验 8 个保护文件 SHA-256 全部一致。
2. **attempt2：68/71（3 失败）**：V15A 运行时 Unity 三角数为 15,180（Blender 源 15,204）；以及 V15A/V15B 红方混凝土暖色断言仍使用旧版 `r > 1.0` 数值假设（R3 暖色派生资产 BaseColor 为 `(1.0, 0.975, 0.94)` 上限 1.0）。修复：测试三角数改为实际 15,180 并注明 Unity 导入差异；暖色断言改为比较暖度 `r/b`（红方 > 中性），符合 R3 色彩派生资产语义。
3. **attempt3：70/71（1 失败）**：V15A 红方测试同样遗漏暖色断言更新；同步修改后 **attempt4 71/71 通过**。

测试契约更新差异见 `04_PLAYMODE_FULL/P0_04_TEST_CONTRACT_UPDATE.patch`。历史 attempt1/attempt3 XML 保存在 `04_PLAYMODE_FULL/historical/`（attempt2 完整日志保留在本机 `P0_04_EVIDENCE/jobs/PlayMode/attempt2/`）。`P1MenuSceneFlowPlayModeTests` 在恢复基线后最终通过，证明不是环境归因豁免。

## 8. Windows Development 构建与实际运行

- 构建入口：`GreyRidge.Editor.GreyRidgeP004Build.BuildPcDevelopment`（`-grp004Attempt attempt8`），Unity 6000.7.0f1，StandaloneWindows64，Development，Mono2x，Direct3D11，场景 `00_MainMenu;01_GreyboxBattle`，仅 Standalone 定义 `GR_P0_04_VERIFY`（无 `-grvP004VerifyOut` 时 inert）。
- 构建记录：result=Succeeded，errors=0，warnings=0，exe=`GreyRidgeFrontline_P0_04_Win64.exe`，exe bytes=575,488，sha256=`729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`，totalSize=514,415,031 bytes，bundleVersion=`0.43-p0-04-pc-verify`，构建耗时 `00:00:55.80`；作业墙钟 107.11 s，exit 0，0 残留 Unity 进程。完整构建产物（约 490 MB 的 Data 文件夹等）保留在本机 `P0_04_EVIDENCE/builds/PC/attempt8/`，不提交 GitHub；构建记录、日志、exe 校验和与全部截图均已发布。
- 实跑（run attempt5）：exe 同 attempt8，参数 `-screen-width 1280 -screen-height 720 -screen-fullscreen 0 -grvP004VerifyOut ... -logFile ...`，exitCode=0，verifyOk=true，耗时 52.7 s，captures=57（55 PNG + verify.json/log），player.log 1,344,276 bytes，postPlayerProcessCount=0，超时=false。
- 实跑日志关键行：
  - `BOOT unity=6000.7.0f1 version=0.43-p0-04-pc-verify platform=WindowsPlayer gfx=NVIDIA Quadro K4100M api=Direct3D11 quality=PC rp=PC_RPAsset startScene=00_MainMenu screen=1280x720`
  - `R3_BUILDING id=V14 ... blueSlots=8 redSlots=8 bluePbr=8 redPbr=8 blueTex3=8 redTex3=8 fallback=0/0 blueTris=14012 redTris=14012 ...`
  - `R3_BUILDING id=V15A ... blueTris=15180 redTris=15180 ...`；`R3_BUILDING id=V15B ... blueTris=16132 redTris=16132 ...`
  - `BF_BUILDING` 六座蓝/红全部 `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 ok=True`（tris 与位置见 §5）
  - `HUD_LAYOUT 1280x720 ... overlaps=0 outOfBounds=0 rightWide=True cardsLeft=True`
  - `TECH_PANEL expanded=True via=header_click`
  - `RESOLUTION_HI request=1600x900 actual=1600x900 dimsOk=True`、`HUD_LAYOUT 1600x900 ... overlaps=0`、`TECH_PANEL_HI ... overlaps=0 outsideOrLegend=0 insideDock=True`、`RESOLUTION_RESTORE actual=1280x720 (resolved=True)`
  - `SETTLEMENT gameOver=True reason=tickets result=DEFEAT - RED WINS`

## 9. 任务 E：HUD、流程与回归证据

- 1280×720 战斗截图：`11_HUD_AND_FLOW/captures/PC_run_1280x720_battle.png`；科技面板展开：`PC_run_1280x720_tech_expanded.png`；结算：`PC_run_1280x720_settlement.png`。
- 1600×900 高分辨率：`PC_run_1600x900_battle.png`、`PC_run_1600x900_tech_expanded.png`；HUD 逻辑布局 0 overlap / 0 outOfBounds，右侧停靠与卡片列保持；科技面板在 dock 内、无越界/无遮挡 legend；随后成功恢复 1280×720。
- 结算面板：`gameOver=True reason=tickets result=DEFEAT - RED WINS`，截图正常捕获（974,221 bytes，亮度范围 1..255）。
- 未发现因建筑/环境改动导致的 HUD 功能或布局回归；P0-D-05 修复保持。完整 `hud_checks_extracted.txt` 在 `11_HUD_AND_FLOW/`。

## 10. Git 与保护项审计

- 8 个保护文件最终 SHA-256 全部与 `P0_01_EVIDENCE/protection/baseline_files/` 基线一致（见 `12_GIT_PROTECTION/protected_hash_pre_post_restore.json`）：
  - `PC_RPAsset` 4C1324BE5167758A（被 Unity 运行改写后从基线恢复）
  - `Mobile_RPAsset` 78C6EE31DBA885FA（未变）
  - `UniversalRenderPipelineGlobalSettings` 72B6D571B2971780（被改写后恢复）
  - `ProjectSettings.asset` 6093151177C6E94A（被构建/Unity 改写后恢复）
  - `EditorBuildSettings` 47F29A1ADAB4671A（未变）
  - `version-counter` 397FC0986C024DFE（未变）
  - `00_MainMenu` 61000FD4E26206D3（未变）
  - `01_GreyboxBattle` 368C53C5CCC9129B（未变）
- 本地提交只包含 P0-04 明确授权文件：7 个 P1 运行时脚本、2 个 PlayMode 测试、`GRP0_04Verify.cs`（+meta）、`GreyRidgeP004Build.cs`（+meta）、R3 FBX/材质/贴图（含 `.meta`）、P1Battlefield 新纹理（含 `.meta`）、P1Vfx 新材质（含 `.meta`）、`Tools/Blender/P0_04_R2/` 源脚本与 manifest/blend、`Docs/Evidence/GR_P0_04/` 全部证据。README、PC_RPAsset、Mobile_RPAsset 及 25 条历史工作区修改未进入提交。
- 正式工程未 Push / 未 Merge / 未 Rebase；本地主提交 `7d5588e756ffe4794a10f72560b7cba1f9e0bf98`（716 files，A=707/M=9），提交记录与文件清单见 `12_GIT_PROTECTION/README.md`、`COMMIT_INFO.md` 与 `P0_04_COMMIT_FILES.txt`；随后追加 SHA-256 清单与匿名回读 closeout addendum 提交。

## 11. 停止状态与等待独立审查事项

- **已停止**：本轮授权工作全部执行完毕，未启动 P1，未继续任何未授权任务。
- **等待 ChatGPT 独立审查**：
  1. V14 ArmorFactory R3、V15A ArtilleryFactory R3、V15B ResearchCenter R3 的美术品质（含正面/侧面/斜上方/RTS/蓝红同屏/真实战场图）；
  2. 真实战场接入后的整体画面、环境改善程度与剩余问题；
  3. 全部技术证据与测试/构建记录一致性；
  4. Android 保持 **BLOCKED**（无真实设备，不伪造运行验证）；
  5. 本阶段不自行宣布建筑美术 PASS、不自行宣布 P0 最终 PASS。
- 公开审查入口：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_04`（匿名回读校验记录见 `13_HASHES/GITHUB_ANONYMOUS_READBACK_VERIFY.md`）。