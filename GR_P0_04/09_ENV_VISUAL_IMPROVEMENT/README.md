# 09_ENV_VISUAL_IMPROVEMENT — 战场环境视觉实质改善与剩余问题

## 已落地修改（基于 GR-P0-03 战场视觉审计，未扩大地图/未新增系统）
1. **地表**：`P1BattlefieldMap.cs` 的 `Geo.Ground` 改世界空间 UV（1 次平铺 = 3.6 m）；`Lit` 增加法线贴图参数并绑定 `_BumpMap/_NORMALMAP/_BumpScale=0.9`。`P1BattlefieldArt.cs` 的 `ApplyGroundPbr` 优先加载 V3 贴图（`Tex_P1GroundPBR_Base_V3/MS_V3/Normal_V3.png`，回退 V2），`_BumpScale=1.25`。`improve_ground.py` 生成 V3，V2 保留。
2. **道路与过渡**：新增 `Tex_RoadDirt.png(+Normal)`，道路改用真实泥土/砂石纹理；路肩宽度 main 0.95–1.55 m、其它 0.65–1.05 m；`P1EnvArt.cs` 增加/调整路肩碎石、车辙、湿地/泥路与草丛分布；虚线颜色降为 `(0.44, 0.385, 0.30)`，避免生硬纯色。
3. **广场与混凝土**：新增 `Tex_PlazaSlabs(+Normal)`、`Tex_ConcreteStain(+Normal)`；广场、路缘、台地、混凝土与民房墙改用对应贴图；蓝方台地 tint `(0.56,0.68,0.86)`、红方 `(0.88,0.58,0.50)`，增强阵营可读性。
4. **民房屋顶与高地**：新增 `Tex_RoofTiles(+Normal)`（`gen_roof_texture.py`）用于民房屋顶（`roofAlt` 蓝灰 tint）；高地 `hillTop` 使用 `Tex_Ground`、`hillSlope` 使用 `Tex_Earth`，世界空间 UV 1 次平铺 = 4 m，替代纯色平涂。
5. **植被与废墟**：草地/泥土/车辙/碎石颜色降饱和（如 envGrassA (0.43,0.50,0.31)、envGravel (0.46,0.435,0.385)、envDryDirt (0.49,0.435,0.355)、envWetMud (0.285,0.235,0.182)、envMudRoad (0.355,0.295,0.232)、envRut (0.295,0.248,0.200)）；树/灌木颜色微调；`matStone` tint (0.80,0.78,0.73)、`matStoneDark` (0.62,0.61,0.57)、`matDebris` (0.265,0.245,0.215) 降低过亮混凝土碎块。
6. **光照/阴影**：`P1LightingV13.cs`：`TunedAmbient=(0.48,0.52,0.57)`、`TunedFillIntensity=0.30`；仅 PC 独立构建（`!Application.isEditor && !Application.isMobilePlatform`）且 Tuned 且非 experiment 时启用主光实时软阴影（`QualitySettings.shadows=All`、`shadowDistance=46`、2 级联、High、`sun.shadows=Soft`、`shadowStrength=0.50`、bias 0.06、normalBias 0.45）。未修改 RPAsset；Editor 测试/移动端保持 Disable/None。
7. **VFX 真实缺陷修复**：`P1CombatVfx.Init` 中 `Shader.Find("GreyRidge/VFX/SoftSmoke")`/`FlameCore` 在构建中因无材质引用被裁剪，曾出现烟柱/烟团显示为不透明白片。新增 `Resources/P1Vfx/M_VfxSoftSmoke.mat`（shader guid `4f6c64f7e1ba63348ade787528b1348d`）与 `M_VfxFlameCore.mat`（guid `e49ab309a032e884f96243f6dd4f0385`），`P1CombatVfx.cs` 在 `Shader.Find` 为空时用 `Resources.Load<Material>(...).shader` 取回。player.log `VFX_INIT atlas=True smokeFrames=16 fireFrames=16 flash=True`，战场截图白片消失。

## 真实画面可见改善
- `08_BATTLEFIELD_INTEGRATION/captures/BF_AllThree_Blue_rts.png`、`BF_BlueRed_battlefield_sameframe.png`、`10_WINDOWS_BUILD_RUN/captures/PC_run_1280x720_battle.png`、`PC_run_1600x900_battle.png`：广场石板、道路泥土/路肩/车辙、废墟与民房屋顶贴图、PC 实时阴影与蓝/红台地 tint 可见；建筑与地面接地阴影强于 P0-03。
- 新纹理预览见 `texture_previews/`（Ground V3 Base/Normal、RoadDirt(+Normal)、PlazaSlabs、RoofTiles、ConcreteStain）；完整 SHA-256 见 `../13_HASHES/ENV_AND_VFX_ASSET_SHA256SUMS.csv`。

## 仍存在/需下阶段继续的视觉问题（诚实记录，不宣称环境已完美）
- 战场整体画面仍偏暗（尤其 PC 实跑 1280×720 对局视角），草地/泥地大尺度明暗层次还可提升；部分阴影仍偏硬/偏深或覆盖不足。
- 两处高地台地/坡面轮廓仍呈明显大块梯形（虽已由纯绿/土黄平涂改为平铺纹理），需要后续地形/斜坡网格或混合材质重塑边缘。
- 地图民房仍偏灰盒、单体建筑重复感较强；道路与草地边缘、车辙与泥地过渡仍可更自然；路面/广场纹理在近景有平铺重复感。
- 废墟重复椭圆贴花/碎块布局的复制感仍存在（本轮仅调材质 tint 与贴图，未重做几何布局）；弹坑边缘/焦土/接触阴影需下一阶段继续。
- 植被打光/接地阴影与不同树种变化仍有限；单位与建筑比例整体合理但建筑 0.92 缩放后的基座与地面接触细节（台阶/基座收边）可在后续微调。
- 下一阶段环境美术改进清单见 `NEXT_STAGE_ENVIRONMENT_BACKLOG.md`；不启动新地图或新系统。