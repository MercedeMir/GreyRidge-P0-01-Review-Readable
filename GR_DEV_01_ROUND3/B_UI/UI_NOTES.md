# GR-DEV-01 ROUND 3 — UI 说明（PC 默认 uGUI / 图标集 / 多分辨率 / Android 收口）

## PC 默认启用（B1）
- `P1UgUiLayer` 在 PC 默认进入 uGUI；**不传 `-p1ugui`**。旧 IMGUI 保留为受控兼容回退（`P1UgUiLayer.OnDestroy` 同时清理自建 Canvas 与 EventSystem 防止测试残留）。
- Windows Development Player 实跑 `C_TECH/build_pc/runtime_verify/r3_pc_verify.json`：`pc_ui_default_without_p1ugui_arg`（commandLineHasP1ugui=False）、`ugui_active_default`（layout=pc screen=1920x1080）、菜单、单位选择、建筑选择、生产面板、队列、坦克出厂、放置、科技、小地图、命令条均通过（13/13 checks true）。

## 图标集（B2）
- 源文件 `Assets/_Project/Scripts/Runtime/P1/P1UiIconSet.cs`，32×32 专用 sprite，统一线宽/配色军事符号风格。
- **12 必需键**：`infantry`（步兵）、`tank`（坦克）、`antitank`（反装甲）、`artillery`（野战炮）、`engineer`（工程单位）、`resource`（资源）、`building`（建筑）、`production`（生产）、`build`（建造）、`tech`（科技）、`command`（命令）、`minimap_marker`（小地图标记）。
- **8 扩展键**：`close`、`confirm`、`cancel`、`rotate`、`queue`、`upgrade`、`menu`、`attack`（用于关闭/确认/取消/旋转/队列/升级/菜单/攻击按钮，替换旧 `≡`/`×` 文本按钮）。
- 回归测试：12 必需键存在与版本号、旧字符按钮不再出现（`StringAssert.DoesNotContain`）、按钮绑定图标。

## 多分辨率（B3）
- 基准 1920×1080；CanvasScaler `ScaleWithScreenSize`、`referenceResolution=1920x1080`、`match=0.5`；真实捕获四套分辨率并逐状态解析 layout（不是固定像素拉伸/裁剪）。
- 下表来自 `ui_metrics.json`（真实 layout dump 复算）：

| 分辨率 | 状态数 | 最大核心战区遮挡 | HUD 占屏范围 | 最小/最大 HUD% | 判定 |
|---|---|---|---|---|---|
| 1920x1080 | 8/8 | 0.000% | 4.08%–24.21% | 4.08% / 24.21% | PASS |
| 1600x900 | 8/8 | 0.000% | 4.08%–24.21% | 4.08% / 24.21% | PASS |
| 2560x1440 | 8/8 | 0.000% | 4.08%–24.21% | 4.08% / 24.21% | PASS |
| 1280x720 | 8/8 | 0.000% | 4.08%–24.21% | 4.08% / 24.21% | PASS |

核心战区 = 屏幕中央 20%×80% 区域（1920×1080 下 x=384..1536, y=216..864）；四分辨率 8/8 状态核心遮挡均 0.000%，越界控件 0，尺寸不达标 0。

## Android 800×360dp 收口（C1/C2/C3）
- 独立 Android 布局（referenceResolution 800×360，captureScale=2 → 1600×720px），非缩小 PC 布局；捕获时必须 `-p1ugui-android`，指标复算按 layout dump 逐控件复算。
- **Toast 压缩**：`P1UgUiLayer` 中 Android Toast 上限 208×20dp（layout 实测 `a_toast_bg` rect w=416px h=40px = 208×20dp，文字 400×40px=200×20dp，16sp），显示 1.8s（PC 3.0s），文案通过 `CompactAndroidToast` 精简为短句（“指令：攻击”“放置：装甲工厂”“已取消放置”等）；A1 含 Toast 并集增量仅 4,160 dp²（与既有 HUD 重叠）。
- **每状态同时验证含 Toast 瞬时态与稳态**（`ui_metrics.md` 给出 dp² 与百分比）：A0 11.26%/11.26%；A1 19.92%/18.48%（≤20%）；A2 18.68%/17.23%（≤20%）；A3 36.17%/36.17%（≤40%）；A3 queue toast 37.61%/36.17%（≤40%）；A2-P 19.92%/18.48%（≤20%）；A3 cancel toast 37.61%/36.17%（≤40%）。全部 PASS，未排除 Toast。
- **小地图折叠键**：key `a_mm_toggle`（节点 `P1UgUiCanvas/Btn_a_mm_toggle`），rect=(1472,16) 112×112px = 56×56dp，距右 8dp、距上 8dp，含图标 47.04×47.04px 与“地图”文字标签，可交互；处于常驻 HUD 并集内（未排除）。正式归属写入 `GR_A_01_PC_ANDROID_UI_SPEC.md` §4.1“小地图折叠键正式归属（GR-DEV-01 Round 3 收口）”：常驻 HUD 控件、触控目标 ≥48dp、折叠/展开状态切换、安全区策略、统计必须计入并集。
- **边界**：以上全部为 Unity Editor PlayMode 1600×720px（800×360dp）模拟指针交互结果；`adb devices` 为空，没有 Android 真机/模拟器，真机触控/多指/安全区/性能 BLOCKED，不声称真机 PASS。
