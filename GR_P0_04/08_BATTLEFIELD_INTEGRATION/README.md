# 08_BATTLEFIELD_INTEGRATION — R3 建筑正式战场接入与真实场景验证

## 接入实现（独立、可回退）
- `P1Base.cs`：`P1Building.modelVariant`（`R3`/`R2`/空）；三座核心建筑（ArmorFactory/ArtilleryFactory/ResearchCenter）优先 `Resources.Load("P1Buildings/R3/<Kind>_R3")`；加载失败回退 `R2`/旧版路径；R3 实例 `localScale=0.92`。旧版 prefab/asset 未覆盖、未删除。
- `P1BaseArt.cs`：按 `modelVariant` 选择 `Materials/R3/V14|V15A|V15B/`（R3）、`Materials/R2/...`（R2）、旧目录（旧版），逐槽回退共享材质 `P1Buildings/Materials/<name>`；实际运行日志 `BLD_REMAP team=0/1 sub=R3/V14|V15A|V15B slots=8 pbr=8 fallback=0`。
- 代码差异：`P0_04_RUNTIME_CODE_DIFF.patch`（仅 P1 运行时脚本；未改 RPAsset）。
- 旧版 V14/V15A/V15B、P0-03 R2、旧材质/贴图/prefab 全部保留，可回退。

## 真实 `01_GreyboxBattle` 实跑验证（attempt8 构建 / run attempt5，Unity 6000.7.0f1 URP PC_RPAsset D3D11 1280×720）
`GRP0_04Verify` 在真实 `01_GreyboxBattle` 场景中通过反射调用真实 `P1BaseSystem.SpawnBuilding(kind, team, pos, yaw, 1f, -1f)` 生成蓝/红各三座建筑，等待 0.7 s 后扫描 `modelVariant`、ModelMesh 材质槽与贴图；随后用临时 URP 证据摄像机（带 `UniversalAdditionalCameraData`，`requiresDepthTexture=true`，cullingMask 排除 UI 层 5）拍摄。

| 建筑 | 蓝方 team=0 | 红方 team=1 | 验证结果（verify.log） |
|---|---|---|---|
| V14 | (22,0,50) | (86,0,66) | `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 tris=14012 ok=True` |
| V15A | (42,0,50) | (93,0,67) | `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 tris=15180 ok=True` |
| V15B | (22,1,60) | (96,0,58) | `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 tris=16132 ok=True` |

- 六座全部通过：蓝/红阵营材质正确、8/8 R3 PBR 槽、0 fallback、0 缺贴图；模型比例（R3 bounds 宽约 9.1–9.35 m、高约 5.95–8.22 m；步兵约 1.7 m）在 RTS 视图下合理。
- 真实战场截图（`captures/` 共 29 张，全部来自 Unity 运行时实际 URP 渲染）：
  - 每座 Blue/Red：`BF_V14_Blue_{front,side,elevated,rts}.png`、`BF_V14_Red_{front,side,elevated,rts}.png`；V15A、V15B 同构；
  - 道路连接：`BF_V14_Blue_road_connection.png`；地形融合：`BF_V14_Blue_terrain_fusion.png`、`BF_V15B_Blue_terrain_fusion.png`；
  - 三座同场：`BF_AllThree_Blue_rts.png`；蓝红同屏：`BF_BlueRed_battlefield_sameframe.png`。
- 主摄像机真实对局画面见 `10_WINDOWS_BUILD_RUN/captures/PC_run_1280x720_battle.png` 与 `11_HUD_AND_FLOW/captures/`（HUD 存在时亦可见蓝方 R3 建筑）。
- `verify.json` 与 `verify.log` 为本目录及 10 目录的运行核验记录；实际截图 SHA-256 见 `10_WINDOWS_BUILD_RUN/pc_run_result.json` 与 `13_HASHES/`。

## 备注
- R3 FBX `.meta` 的 `isReadable` 已置 1，运行时验证可读取真实 `tris`；旧 R2/旧版仍保留原导入设置。
- 建筑与 HUD 无视觉冲突（1280×720/1600×900 HUD 检查 overlaps=0/outOfBounds=0）；建筑接地阴影由 PC Development Build 实时软阴影提供（Editor/移动端保持原设置）。
- 美术与整体画面结论等待 ChatGPT 独立审查，MainAgent 不自签 PASS。