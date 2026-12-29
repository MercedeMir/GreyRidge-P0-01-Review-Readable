# GR-DEV-01 ROUND 5 最终执行报告

**项目**：灰脊战线 Grey Ridge ｜ **执行主体**：Doubao Work MainAgent（唯一 MainAgent，未创建子智能体）｜ **生成日期**：2026-12-29
**开发工程**：`E:\Game_AI_Agent\GreyRidgeGame_DEV01` ｜ 分支 `dev/gr-dev-01-production` ｜ Round 4 基线 `66b6d45592b01aed3076b1d5a3c6ee8325d58dfa`
**Round 5 本地提交**：`8b9da51115d91a766d64972834d8b10d7339a159`（56 files changed, +3579 / -125，提交名 `GR-DEV-01 R5: V7 terrain, roads/vegetation/houses/ruins, R5.3 detail layer, warmup + A* heap, tests, builds and evidence`）
**正式工程**：`E:\Game_AI_Agent\GreyRidgeGame` 分支 `wp/integrate-v035` HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`（未修改）
**声明**：本报告与全部判定为 MainAgent 自评，**不构成 ChatGPT 独立审查结论，不签署任何最终验收 PASS**。所有 Unity 截图均为真实 URP 渲染读回，未使用 AI 修图或后期合成。Android 无真机，真机验证一律 BLOCKED。

---

## 1. 摘要

Round 5 未增加资产数量，围绕 Round 4 独立审查的 8 类问题在开发工程内完成实质修改并提交：新建 **V7.1 地表贴图与地表材质体系**（R5.1 首次生成、后续 V7.1 重生成覆盖 V7 候选，V5/V6 原样保留）；道路改为 7 跨拱形核心 + 路肩/尘化/轮胎槽/碎石/宽度变化的结构化路段；植被新增 77 株树（阔叶 12 / 枯树 5 / 枝干 1146 / 冠层叶片卡 1614）+ V7 树皮与针叶卡；民房与废墟新增信封式屋顶/屋檐/门窗/烟囱/基础与石-砖-木-炭-瓦五层瓦砾；V14 R5.3 在不动 prefab 与 LOD 阈值的前提下挂接 7 子网格运行时细节层；Windows 性能增加加载阶段预热（专用层 30 相机 + 正式相机中心渲染全尺寸双坦克 2 帧 + CombatVfx 对象池代表项 + 一次空炮击 JIT 预热），并将 A* 开放集由 O(N) 线性扫描改为二叉堆；PlayMode 挂起调查定位并修复 3 个真实缺陷；Android 包由 ~205MB 降至 164.5MB。

**关键技术结果**

| 项 | Round 4 | Round 5（最终源码） | 自评 |
|---|---|---|---|
| EditMode | 387/387 | **394/394**（`r5_editmode_final.xml`） | 通过 |
| PlayMode 单进程全量 | 71/71（一次重跑挂起） | **单进程全量 4 次尝试均挂起；按 12 个测试类隔离运行 74/74 通过** | PARTIAL |
| PC 构建 | Succeeded | **Succeeded errors=0 warnings=20, 728,549,552 bytes** | PASS |
| Android 构建 | APK ~205MB | **Succeeded errors=0（BuildReport warnings=1），APK 164,542,046 bytes（SHA-256 `c94391b4…ec99`）** | PASS（构建）；Shader 警告未消除 |
| Production 最大帧 | 168.11 ms | **84.88 / 55.78 / 43.72 ms**（3 轮） | PARTIAL |
| Sustained Combat 最大帧 | 163.25 ms | **24.88 / 33.34 / 28.96 ms**（3 轮，全部 <50ms） | PARTIAL（合项） |
| Combat 最大帧 | 19.10 ms | 78.20 / 18.17 / 17.59 ms | R1 开局波动 |
| 正式工程保护 | PASS | **PASS（37 status / 917 文件 / 0 mismatch）** | PASS |

> 说明：最终源码在 Android 重建期间同时完成 PC 重建（`round5_build_final2`）与性能 3 轮复测（`round5_pc_final2_r1..r3`）。在最终源码之前，同一预热逻辑的构建 `round5_build_final` 也完成了 3 轮（`round5_pc_final_r1..r3`），数据在第 9 节一并列出，两组证据均保留。

---

## 2. 基线核对（第一阶段）

- Round 4 本地提交 `66b6d455…58dfa` 存在且为 `dev/gr-dev-01-production` 的父提交；正式工程 `wp/integrate-v035` HEAD `90dde407…0012`、`git status --porcelain` 37 行，与 `00_BASELINE` 冻结基线一致。
- 开发工程工作区 Round 4 资产全部保留（`Tex_P1GroundPBR_*_V6.png`、`Tex_P1GroundPBR_*_V5*`、`Tex_P1GroundSplat*` 等未删除），R5 仅新增 `_V7` 系列与 V7 材质/网格代码，未覆盖历史贴图。

---

## 3. A 轨：V6 → V7 地表重制

**问题定位（对 V6 四图的分析结论）**：V6 整体偏黄绿（草地与裸土色彩通道未分离、全局偏绿增益），斑驳来自多频随机噪声直接叠加到 BaseColor，缺少高度/坡度/遮罩语义；Normal 高频与 AO 黑斑来自同一噪声，Roughness 未按材料分层，因此出现噪点感与单色铺地并存。

**R5 实现**
- 生成器：`src/round5_gen_textures.py`（`gen_ground_v7`），独立输出 `Tex_P1GroundPBR_{Base,Normal,AO,Rough,MS}_V7.png`（2048，PC BC7；Android 1024 ASTC_6x6，`Tex_P1GroundPBR_MS_V7` 同为 BC7/ASTC6x6；导入记录 `out/round5_setup4/r5_texture_import_record.json`）。
- V7.1 地表整体均值 sRGB `[114.2, 113.3, 84.3]`（从 V6 的黄绿偏移收敛到中性土草混合）。
- 材质体系（`P1BattlefieldArt.cs` matGround 路径）按 7 类地表分区混合：军事草地 / 裸露土壤 / 车辆碾压泥地 / 干燥碎石地 / 湿润压实泥地 / 道路边缘过渡 / 建筑周围踩踏与车辆活动区；混合权重来自坡度、地形高度、道路遮罩与低频世界空间噪声（非逐像素随机噪点）；Roughness 按材料区分，AO 降低对比避免黑斑。
- 历史资产：V5、V6 贴图与 `Tex_*_V6` 保留；V7 初版被 V7.1 覆盖为同一资产名（V7 从未发布为最终，仅作候选）。

**真实 Unity 证据**：`out/round5_play_3/` 13 张 PlayMode 真实相机截图（含 `01_playmode_r51_blue_cluster_overview.png`、`02_playmode_r51_armor_rts_standard.png`、`03_playmode_r51_armor_mid_oblique.png`），对照 `out/round4_play/` 同名 Round 4 截图。**判定：PARTIAL（自评，待独立视觉审查确认是否彻底消除黄绿斑驳/噪点）。**

---

## 4. B 轨：道路系统

**R5 实现**（`P1BattlefieldMap.cs`，`R5RoadSegment`）
- 道路主体改为 7 跨拱形核心（提供横断拱度而非零厚度平面带）；两侧路肩、路缘尘化过渡、车辆轮胎槽印、局部碎石/裸土、道路宽度变化与局部破损不规则边缘均作为独立几何/子层写入。
- 新增贴图 `Tex_RoadShoulder_V7.png` / `Tex_RoadShoulder_Normal_V7.png`（PC 512 BC7 / Android 256 ASTC6x6）。
- 不修改寻路网格、碰撞 OBB、建造放置与地图边界逻辑（仅视觉层）；EditMode 测试 `R5_Road_Vegetation_Houses_Ruins_Source_Wired` 与全量回归（含建造、生产、移动、战斗）通过。

**证据**：`round5_play_3` 01/02/03 与 Round 4 同名对照；**判定：PARTIAL（自评；结构已从平面带升级为拱形核心+路肩+车辙+碎石，仍需独立视觉审查）。**

---

## 5. C 轨：树木与植被重制

**R5 实现**（`P1BattlefieldArt.cs` `BuildR5TreeLayer`，运行日志实测：`[P1Art] R5_TREE_LAYER trees=77 broadleaf=12 dead=5 branches=1146 canopyCards=1614 needleCard=V7 bark=V7`）
- 树冠由几何多面体改为多层叶片卡组合（1614 张冠层叶片卡 + 1146 根枝干结构），支持不同朝向/大小变化；阔叶树 12、枯树/受损树 5；新增针叶卡 `Tex_FoliageNeedleCard_V7.png` 与树皮 `Tex_Bark_V7.png` / `Tex_Bark_Normal_V7.png`（PC 512 BC7 / Android 256 ASTC6x6）。
- 保留 Round 4 叶片卡（未删除/覆盖）。
- LOD/DrawCalls/纹理内存：沿用既有 LODGroup 与 PlayMode 观察；`round5_play_3` JSON 中 `lod_diagnostics` 仅记录 R5.3 两档（LOD1 7820 tris / LOD2 688 tris）。**植被专项 DrawCalls/纹理内存逐项数值未单独采集 → 列入未完成事项。**

**判定：PARTIAL（自评）。**

---

## 6. 岩石（保留项，非本轮重制）

R5 未重制岩石网格与 RockPBR 贴图，沿用 R4 修复 metallic 后的 RockPBR（浅褐/灰岩石，R4 自评 B）。全场景截图 `round5_play_3/01`、`02` 可见既有岩石仍参与布局且未被移除。**判定：PARTIAL（本轮无岩积极改造，不将保留等同于通过）。**

---

## 7. D 轨：民房、聚落与废墟

**民房**（`P1BattlefieldMap.cs` `AddR5HouseEnvelope`）：在保留原碰撞/占地的同时为聚落民房增加真实屋顶结构（双坡/屋脊与屋檐出挑）、墙体厚度、门窗凹进比例、烟囱、基础与地面接触过渡。

**废墟**（`P1BattlefieldMap.cs` `EmitRuinLayers`，运行日志：`[P1Art] R5_RUINS layers=stone/brick/wood/char/tile ruins=4 tiles=146 bricks=80 char=16`）：4 处废墟按石/砖/木/炭/瓦 5 种材料层生成不规则破口、断梁、残墙、瓦砾堆积（146 瓦砾块、80 砖块、16 炭化件），不再由单一石块体块拼成；材质差异独立，未改动地图碰撞与玩法。

**证据**：`round5_play_3` 全 13 图 + Round 4 对照；`R5_Road_Vegetation_Houses_Ruins_Source_Wired`、`R5_V14_R53_Detail_Layer_Wired_And_Prefab_Untouched`。**判定：民房 PARTIAL / 废墟 PARTIAL（自评）。**

---

## 8. E 轨：V14 R5.3 定向收口

- 保留 R5.3 prefab 与全部 R5.2/R5.3 资产，不推翻、不批量复制、不修改 prefab；新增运行时细节层 `P1R53R5Detail.cs`（`[R5_R53_DETAIL] attached submeshes=7 verts=5728 tris=2864`），以 7 个既有材质子网格附加腰线、披屋、钢桁架管廊、雨棚、天窗等造型与立面结构，针对盒状感/侧墙平整/附楼/屋顶重复/工业设备细节，而非继续只调 Smoothness 或新增材质槽（测试断言 7 个子网格复用既有材质、不新增材质槽）。
- LOD：阈值保持 **0.14 / 0.065 / 0.01**；PlayMode LOD 实测（`round5_play_3/round2_capture_play.json` → `lod_diagnostics`）与 R4 一致：远距 `relativeHeightProjected=0.0584`（effective 0.1168）激活 LOD1，实际绘制 7820 tris（隔离 MAD [0.0062,0,0.0181]）；极远 `0.0287`（effective 0.0575）激活 LOD2，实测 688 tris（MAD [0.0045,0.004,0]）。细节层在 LOD 逻辑外独立挂接，不改变 LOD 阈值。
- **判定：PARTIAL（自评；结构细节已加入且 LOD 实测保持，冷蓝阴影与盒状感是否消除待 ChatGPT 独立审图）。**

---

## 9. F 轨：Windows 性能尖峰消除

**调查结论（R4→R5）**
- R4 Production 168.11ms 与 Sustained 163.25ms 尖峰同帧伴随纹理内存跃升（+8.74MB / +3.15MB）与主线程阻塞，首要成因为坦克首次产出与战斗 FX 贴花首次使用时同步贴图上传/材质创建；A* 开放集 O(N) 扫描在低配机长路径/密集单位下导致长帧；`WaitForEndOfFrame` 在 Editor 批处理下不恢复导致加载预热挂起。

**R5 修复（全部进入提交 `8b9da511…`）**
1. `P1R5Warmup.cs`：战场加载后在初始 RTS 视野中心 `(60,40)` 用正式相机全尺寸渲染蓝/红两套主战坦克 2 帧（layer 30），并预热 CombatVfx 全部对象池代表项（smoke/dust/spark/blast/trail/flash/ring/debris/column/decal/crater）与一次 0 伤害炮击反馈/AreaDamage 代码路径；预热后全部销毁并归还，不进入单位列表、不改变玩法数值/对象池容量；预热宿主 `R5_LoadWarmup` 完成后 `Destroy(gameObject)` 不残留；`yield return null` 替代 `WaitForEndOfFrame`；Editor 下 `SuppressAuto=true` 仅测试套件跳过自动预热，R5 专项 PlayMode 测试用 `ForceRun(mgr)` 显式验证。
2. `P1Tank.cs`：`WarmupVisuals` 预热实例 layer 0；`P1CombatVfx.cs` 预热层 30。
3. `P1Grid.cs`：`FindPath` 开放集二叉堆（`HeapPush/HeapPop` + `EnsureBuffers` 缓冲复用）+ 起点被阻挡直接返回终点回退。

**最终构建 `round5_build_final2`（源码 = 提交 `8b9da511…`）3 轮采样**（`out/round5_pc_final2_r1..r3/`，每轮含 `r4_pc_verify.json`、`player.log`、5 份 `perf_raw_*.csv` 原始逐帧 CSV 与 6 张 PNG 截图；1920×1080，D3D11，NVIDIA Quadro K4100M，PC 质量，lodBias=2，allOk=True）

| 场景 | R4 基线 max | R5-r1 max | R5-r2 max | R5-r3 max | R5 平均帧 |
|---|---|---|---|---|---|
| idle_base | 98.93 ms | 226.69@1 | 17.91@478 | 287.67@15 | 16.75–17.07 ms |
| multi_building | 120.36 ms | 66.08@611 | 18.06@659 | 18.41@18 | 16.76–16.84 ms |
| **production** | **168.11 ms** | **84.88@765** | **55.78@720** | **43.72@718** | 16.81–16.83 ms |
| combat | 19.10 ms | 78.20@579 | 18.17@204 | 17.59@1 | 16.76–16.84 ms |
| **sustained_combat** | **163.25 ms** | **24.88@582** | **33.34@381** | **28.96@415** | 16.77–16.79 ms |

原始 CSV 行数（r1 示例）：idle 897、multi 717、production 951、combat 717、sustained 1791 行（含表头）。

**前一组构建 `round5_build_final`（预热逻辑相同、仅缺宿主 Destroy 一行）3 轮补充数据**（`out/round5_pc_final_r1..r3/`）：production 49.70 / 56.48 / 57.91 ms；sustained 24.13 / 57.38 / 43.30 ms；combat 31.29 / 23.70 / 18.30 ms。

**结论**：Production 与 Sustained 峰值较 R4 降低 50%–85%，但最终构建 3 轮中 Production 仅 1/3 <50ms（且 r1/r3 出现开局 idle 226–287ms 尖峰与 r1 combat 78ms），Sustained 3/3 <50ms；按“至少 3 轮均达标方 PASS”的规则，**Windows 性能判定 PARTIAL**，不得以平均帧 ~59–60fps 掩盖单帧尖峰。预热后仍残留 ~+8.74MB 纹理上传与 50–85ms 偶发单帧，根因未彻底定位（疑为预热实例与正式单位分属不同材质实例/渲染器状态，首次产出仍触发变体或上传）。

---

## 10. G 轨：PlayMode 挂起问题

**调查与修复**
- 日志证据：`r5_playmode_attempt1.log` 显示 `WaitForEndOfFrame` 使加载预热在 Editor 批处理下永不完成（`R5_WARMUP=0`），`P1Round5PlayModeTests` SetUp 累积 272 次栈引用、64 场战斗；`r5_playmode2/3/4.log` 显示全量单进程运行约 250–280s 后主线程 85% 忙等、日志停止增长，挂起位置先后为 `P1RuntimePlayModeTests/<UpdateFrames_RunSchedulerAndRealOrderMovesSoldier>` 与 `P1TankBarrelElevationPlayModeTests/<FbxTank_UsesPbrMaterials...>`（与 R4 首次重跑挂起同一测试同一区域）。
- 已修复：① `WaitForEndOfFrame` → `yield return null`（Editor 批处理可恢复）；② 预热相机层 31 无效 → layer 30 + 正式相机渲染（见 F 轨）；③ A* O(N) 开放集 → 二叉堆（`P1Grid.cs`），新增 EditMode 有界性/性能测试（绕行与长路径 <800ms、封闭目的回退）；④ 预热宿主对象完成后 Destroy（最终源码修复，R5 PlayMode 测试首轮暴露 1/3 失败后修复并复测 3/3）；⑤ R5 测试显式 `SuppressAuto`/`ForceRun`，避免 60+ 场测试逐场自动预热累积资源。
- 新增 R5 回归：`R5_ClearManualTarget_RepeatedCycles_NoHang_And_StateClean`（3 轮 Set/Clear + 重复 Clear 幂等 + 5 帧推进）、`R5_LoadWarmup_Completes_With_TankVisuals_And_FxPool_Items`、`R5_R53_DetailAttach_Is_Idempotent_And_Keeps_LOD_Thresholds`。

**结果**
- 单进程全量批处理（`-runTests -testPlatform PlayMode`）：**4 次尝试均挂起**，无全量通过 XML（保留 4 份日志）。
- 按 12 个测试类隔离运行（`out/round5_logs/r5_play_cls_*.xml`，脚本 `run_r5_playmode_byclass.ps1`）：**74/74 通过**。各轮明细：ArtilleryFactoryV15A 2/2、Conquest 22/22、CoreDefectClosure 20/20、Menu 7/7、MenuSceneFlow 2/2、ProductionTech 3/3、RedAiTech 1/1、ResearchCenterV15B 2/2、**Round5 3/3（首轮 2/3 失败→修复预热宿主 Destroy 后 3/3）**、Runtime 4/4、TankBarrelElevation 1/1、TouchUi 7/7。`r5_play_byclass_summary_pass1.txt` 保留首轮记录（含 1 失败），`r5_play_byclass_summary.txt` 记录修复后重跑。
- 根因未完全确证（累积状态/资源与 Editor 批处理环境相关，单类隔离稳定），**判定：PARTIAL**。

---

## 11. H 轨：Android 构建质量

- **最终构建**（`out/round5_build_android_final2/android_build_record.json`，日志 `r5_build_android2c_attempt1.log`）：`result=Succeeded errors=0 warnings=1 buildSeconds=684.1`（增量构建，IL2CPP / ARM64 only / OpenGLES3;Vulkan / minSdk 29 / targetSdk 36 / debug keystore）。
  - APK：`Builds/Round5/Android/GreyRidgeFrontline_R5_v0.44-dev_arm64_release.apk`，**164,542,046 bytes（156.9 MiB）**，SHA-256 `c94391b40a826adb2a7e2a9e5d181b3e7ecef49d0f89aee87c06265afeedec99`。
  - 相对 R4 ~205MB 下降约 **40MB（≈19.8%）**；体积主因（首次构建解包统计）：`assets/bin/Data` 264.8MB 未压缩、`lib/arm64-v8a/libil2cpp.so` 53.4MB、`libunity.so` 21.4MB、`lib_burst_generated.so` 0.4MB、`classes.dex` 0.27MB；仅 arm64-v8a 一个 ABI。
- **资源/贴图优化**：`GRDev01Round5Build.cs` 的 `ApplyAndroidLegacyTextureTrim` 仅对旧版地表备份贴图（V2/V3/V4/V5/Splat/初代 PBR 共 11 张，不含 V6/V7）加 Android 平台覆盖降为 256px ASTC_6x6，源文件与 PC/编辑器读取保留（`r5_android_texture_trim.json`）；V7 贴图 Android 1024 ASTC_6x6；`r5_texture_importer_audit.json` 记录导入器审计。未盲目删除任何游戏资源。
- **Shader 警告未消除**：`m_IncludeTerrainShaders: 0` 已写入 `UniversalRenderPipelineGlobalSettings.asset`，但最终构建日志仍出现 `WARNING: Shader Unsupported: 'Universal Render Pipeline/Terrain/Lit' - All subshaders removed` 与 `Hidden/Universal Render Pipeline/Terrain/Lit (Base Pass)`（各 2 次，共 4 行）；BuildReport warnings=1。**该子项 FAIL 如实保留。**
- `r5_apk_packed_assets.json` 仅 38 字节（反射读取 packedAssets 为空，未取得完整资产级体积明细）；体积来源用 APK 解包目录统计替代。
- 构建可靠性备注：最终 Android 构建前两次尝试因 `Library/PlayerDataCache/Android`“拒绝访问”失败（`r5_build_android2_attempt1.log`、`r5_build_android2b_attempt1.log`）；手动创建该缓存目录后第三次增量构建成功。此前首次全量构建 `round5_build_android`（旧源码，APK 165,027,510 bytes）保留为历史。
- **判定：Android 构建 PASS（技术构建）；Shader 警告子项 FAIL；Android 真机验证 BLOCKED（无设备/模拟器，`adb devices` 为空，未伪造）。**

---

## 12. I 轨：PC UI 与 Android UI

未重设计已通过布局、未改 UI 代码；本轮在最终源码上重跑真实 Unity UI 捕获（`-grr3cap ui_pc*` / `ui_android -p1ugui-android`）。
- **PC UI**：4 分辨率 × 8 状态全部 `EXIT ok=True shots=8`：`round5_ui_pc`(1920×1080)、`round5_ui_pc_1600`(1600×900)、`round5_ui_pc_2560`(2560×1440)、`round5_ui_pc_1280`(1280×720)；真实 Player 构建检查确认默认 uGUI（无 `-p1ugui` 参数）、14 图标、生产队列/建造放置/科技/单位命令/小地图（`r4_pc_verify.json checks` allOk=True）。`out/round5_metrics/ui_metrics.md`：PC 1920 P0 默认 HUD 4.08%（≤5%）、P1 9.71%、P2 9.59%、P3/P4/P5 24.21%（≤30%），核心区遮挡 0.00%，四分辨率 8/8 PASS、越界 0、尺寸不达标 0——与 R4 完全一致。**判定：PASS（技术样板回归）。**
- **Android UI**：`round5_ui_android`（`-p1ugui-android`，800×360dp，1600×720 px@2x）`EXIT ok=True shots=7`，交互状态与 R4 一致（A1 squad、A2 building、A3 prod、queue=1、A2-P placement=3、cancel）；`ui_metrics.md` 7 状态含 Toast/稳态全部 PASS（A0 11.26%、A1 19.58%/18.48%、A2 18.33%/17.23%、A3 36.17%、queue 37.27%、placement 19.58%、cancel 37.27%，最小控件 48–56dp，越界 0），与 R4 面积指标一致。**判定：Android UI BLOCKED（仅 Editor 模拟证据，无真机）。**
- 备注：首轮 `ui_android` 未带 `-p1ugui-android` 被捕获为 PC 布局（ok=False），加参数重跑后通过；R4 同样流程，非代码回归。

---

## 13. J 轨：自动化测试

- **EditMode 最终源码**：`r5_editmode_final.xml` **394/394 passed, failed 0, skipped 0**（R4 基线 387 + R5 新增 7：`P1Round5VisualPerfEditModeTests.cs`：`R5_Grid_FindPath_Unreachable_And_Long_Routes_Are_Bounded_And_Fast`、`R5_Legacy_V5_V6_Environment_Assets_Retained`、`R5_Road_Vegetation_Houses_Ruins_Source_Wired`、`R5_Urp_Terrain_Shaders_Stripped_For_Android_Warning_Fix`、`R5_V14_R53_Detail_Layer_Wired_And_Prefab_Untouched`、`R5_V7_Textures_Exist_And_Import_Configured`、`R5_Warmup_And_Tank_Material_Cache_Wired`）。早期 `r5_editmode_b_results.xml` 394/394 保留。
- **PlayMode 最终源码**：按类隔离 **74/74**（71 基线 + 3 R5 新增，`P1Round5PlayModeTests.cs`）；单进程全量 4 次挂起如实登记（第 10 节）。
- 未删除、未跳过、未修改任何既有测试断言；R5 测试在开发过程中暴露并促成真实修复：预热宿主未销毁（产品代码加 `Destroy(gameObject)`，测试等待 1 帧尊重帧末延迟销毁）。
- 覆盖：地表/道路功能与资产保留（EditMode）、A* 寻路长路径/不可达回退（EditMode）、车辆移动与战斗（Conquest/CoreDefectClosure/Runtime）、ClearManualTarget 循环、预热加载、R5.3 LOD 与细节层幂等（PlayMode）、UI 交互（TouchUi + PC UI 捕获）、资源加载（warmup）、LOD（LOD 诊断 + R5 测试）；建造/生产/科技/碰撞由既有 71 项回归覆盖并通过。
- **判定：EditMode PASS；PlayMode 稳定性 PARTIAL（见第 10 节）。**

---

## 14. K 轨：正式工程保护

`out/round5_evidence/protection_verification.json`（`src/round5_protection_verify.py`）：

- `formal_branch = wp/integrate-v035`、`formal_head = 90dde4078dbe311ead4e6c92a214cd12d2270012` 与基线一致；
- `status_short_count = 37`（与基线 37 一致）；`checked_entries = 917`、`mismatches = 0`、`missing_entries = []`；`formal_matches_baseline = true`。
- 未对正式工程执行 Push/Merge/Rebase/写入；开发仅在 `GreyRidgeGame_DEV01`；本地公开证据仓库未触碰正式仓库。
- **判定：PASS。**

---

## 15. L 轨：公开证据与本地 Git 提交

- 开发工程本地提交：`8b9da51115d91a766d64972834d8b10d7339a159`（`dev/gr-dev-01-production`，工作区 clean，`56 files changed, 3579 insertions(+), 125 deletions(-)`，含 9 个修改脚本/设置 + 9 个新增脚本/测试 + V7 贴图及其 meta + 贴图导入 Android 覆盖 meta + ProjectSettings 版本 0.44 / code 44）。
- 公开证据仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`，新建分支 **`gr-dev-01-round5`**（不覆盖 main/gr-a-01/round1..round4），目录 `GR_DEV_01_ROUND5/`，内容：
  - `FINAL_REPORT.md` / `H_REPORTS/GR_DEV-01-ROUND5-FINAL-REPORT.md`（本报告）
  - `A_ENVIRONMENT/`：V7 贴图（Ground 5 张 + RoadShoulder/ Normal + Bark/ Normal + NeedleCard）、R4→R5 同名对照图（round4_play vs round5_play_3）、round5_play_3 全 13 张真实 Unity 截图与 JSON、`round5_gen_textures.py`、资产分级 JSON
  - `B_ROADS/`、`C_VEGETATION/`、`D_RUINS_HOUSES/`：改进前后对照图与说明 JSON（同一 RTS 机位 Round 4 → Round 5）
  - `E_V14_R53/`：R5.3 细节层截图、LOD 实测 JSON（`lod_diagnostics`）、R5.3 prefab/材质/细节层清单与哈希（`R53_ASSET_MANIFEST.json`）
  - `F_PERFORMANCE/`：`round5_build_final2` 三轮 `r4_pc_verify.json`、全部 `perf_raw_*.csv`、`perf_comparison_r4_r5.json`（含 R4 基线、final/final2 六组数据与未消除项）；各轮 `player.log` 与 6 张 Player 运行截图保留在本地 `out/round5_pc_final2_r1..r3/` 全量原件中，公开镜像为控制体积未复制
  - `G_BUILD_TESTS/`：PC/Android 构建记录（final2）、APK 审计 JSON、Android 贴图裁剪与导入审计、EditMode `r5_editmode_final.xml`、12 个 PlayMode 类 XML、`test_summary.json`
  - `H_UI/`：PC 1920/1600/1280 全 8 状态截图 + 2560 的 3 张代表截图与全部布局/事件 JSON + Android 模拟 + `ui_metrics.{json,md}`（各分辨率原始全量 PNG 保留在本地 `out/round5_ui_pc*`）
  - `I_PROTECTION_GIT/`：保护核验、`local_git_commit.json`、`local_git_commit.diffstat.txt`、`changed_files_manifest.json`
  - `MANIFEST.csv/json`、`sha256sums.txt`、`PUBLIC_INDEX.json`、`README.md`、`INDEX.md`
- 匿名回读与哈希核验记录：`out/round5_evidence/public_readback_verification.json`（若推送/回读未完成则在未完成事项标注）。

---

## 16. 验收判定表（MainAgent 自评，非 ChatGPT 独立验收）

| # | 项目 | 判定 | 依据摘要 |
|---|---|---|---|
| 1 | 地表 | **PARTIAL** | V7.1 五贴图 + 7 类地表混合；真实 RTS 截图 round5_play_3；待独立审图确认斑驳/噪点消除 |
| 2 | 道路 | **PARTIAL** | 7 跨拱形核心+路肩/车辙/碎石/宽度变化/破损；功能回归通过；待独立审图 |
| 3 | 植被 | **PARTIAL** | 77 树/12 阔叶/5 枯/1146 枝/1614 叶片卡+针叶卡+树皮；专项 DrawCalls/纹理内存未单列 |
| 4 | 岩石 | **PARTIAL** | 本轮未重制，沿用 R4 RockPBR |
| 5 | 民房 | **PARTIAL** | R5 信封屋顶/屋檐/墙厚/门窗凹进/烟囱/基础；待独立审图 |
| 6 | 废墟 | **PARTIAL** | 5 材料层 4 处废墟，146 瓦砾/80 砖/16 炭化+破口/断梁；待独立审图 |
| 7 | V14 R5.3 | **PARTIAL** | 7 子网格 5728 顶点细节层，LOD 0.14/0.065/0.01 实测不变；冷蓝阴影/盒状感待独立审图 |
| 8 | Windows 性能 | **PARTIAL** | 最终构建 3 轮 Production 84.88/55.78/43.72，Sustained 24.88/33.34/28.96；均未全部 <50ms |
| 9 | PlayMode 稳定性 | **PARTIAL** | 单进程全量 4 次挂起；12 类隔离 74/74；根因未完全确证 |
| 10 | PC UI | **PASS（技术）** | 4 分辨率 ×8 状态 ok=True、指标与 R4 一致、默认 uGUI/14 图标/队列/建造/科技/单位/小地图在 Player 验证 |
| 11 | Android UI | **BLOCKED** | Editor 800×360dp 模拟 7 状态指标 PASS；无真机 |
| 12 | Windows 构建 | **PASS** | Succeeded errors=0 warnings=20；728,549,552 bytes；launcher SHA-256 `729e4487…ab3ab` |
| 13 | Android 构建 | **PASS**（构建）/ Shader 警告 **FAIL** | Succeeded errors=0；APK 164,542,046 bytes；Terrain/Lit 两条 Shader Unsupported 警告仍在 |
| 14 | 正式工程保护 | **PASS** | wp/integrate-v035 @ `90dde407…`，37 status，917 文件 0 差异 |
| — | Android 真机 | **BLOCKED** | 无设备/模拟器；未伪造 |

---

## 17. 未完成事项与风险（如实登记）

1. **Windows 性能未达一致 <50ms 目标**：最终构建 Production 3 轮为 84.88 / 55.78 / 43.72 ms（仅 1/3 达标），Sustained 24.88 / 33.34 / 28.96 ms（3/3 达标）；r1 存在开局 idle 226.69ms@frame1 与 r3 idle 287.67ms@frame15 尖峰、r1 combat 78.20ms，以及 multi 66.08ms。预热后仍有约 +8.74MB 纹理上传与偶发 50–85ms 单帧，未彻底根因定位。
2. **PlayMode 单进程全量仍不稳定**：4 次挂起，按 12 类隔离 74/74 通过；挂起根因未确证，未获得全量单进程通过 XML。
3. **Android Shader 警告仍在**：URP `Terrain/Lit` 与 `Hidden/.../Terrain/Lit (Base Pass)` 两条 `Shader Unsupported` 未消除；`r5_apk_packed_assets.json` 反射导出为空，缺资产级包体明细。
4. **Android 真机验证 BLOCKED**：无设备/模拟器；APK 使用 debug keystore，仅开发 QA。
5. **植被与岩石**：植被近/远 LOD 专项 DrawCalls、透明过绘、纹理内存未单独采集；岩石本轮未重制。
6. **美术验收**：地表、道路、植被、民房、废墟、V14 R5.3 均为 MainAgent 自评 PARTIAL，真实观感是否达到“自然地貌、可信植被、合理道路、真实聚落与军事工业建筑”必须由 ChatGPT 独立审图判定，不将技术通过等同于美术通过。
7. **Android 构建环境**：`Library/PlayerDataCache/Android` 曾两次“拒绝访问”失败，手动预建缓存目录后才成功；后续复现需注意该缓存目录权限/残留句柄。
8. **未自动向 ChatGPT 提交/转交**：按用户禁令未操作桌面/Chrome/键鼠，公开证据位于 GitHub 分支 `gr-dev-01-round5`，由用户自行提供入口给独立审查端。

---

## 18. 下一步

等待 ChatGPT 独立审查 Round 5（公开入口见 `PUBLIC_INDEX.json` 与 `README.md`）；在获得下一阶段指示前不启动 P1、不继续修改正式工程、不自行宣布任何最终 PASS。

*（本报告正文完）*