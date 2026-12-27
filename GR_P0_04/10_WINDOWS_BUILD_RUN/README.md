# 10_WINDOWS_BUILD_RUN — Windows Development 构建与实际运行

## 构建（attempt8，最终有效）
- 入口 `GreyRidge.Editor.GreyRidgeP004Build.BuildPcDevelopment -grp004Attempt attempt8`；Unity 6000.7.0f1，StandaloneWindows64，Development，Mono2x，Direct3D11；场景 `Assets/_Project/Scenes/00_MainMenu.unity;Assets/_Project/Scenes/01_GreyboxBattle.unity`；仅 Standalone 定义 `GR_P0_04_VERIFY`（无 `-grvP004VerifyOut` 时 inert）。
- 结果 `Succeeded`，errors=0，warnings=0，totalTime `00:00:55.80`；作业墙钟 107.11 s，exit 0，`postUnityFamilyProcessCount=0`。
- exe：`GreyRidgeFrontline_P0_04_Win64.exe`，bytes=575,488，sha256=`729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`；totalSize=514,415,031 bytes；bundleVersion=`0.43-p0-04-pc-verify`。
- 完整构建产物保留在本机 `E:\Game_AI_Agent\GreyRidge\P0_04_EVIDENCE\builds\PC\attempt8\`（约 490 MB，不提交公开仓库以免超限；exe 校验和与全部运行截图/日志已发布）。

## 实际运行（run attempt5，使用 attempt8 构建）
- 命令：`GreyRidgeFrontline_P0_04_Win64.exe -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -grvP004VerifyOut ...\captures -logFile ...\player.log`
- 结果：exitCode=0，timedOut=false，verifyOk=true，duration=52.7 s，captures=57（55 PNG + verify.json/log），player.log 1,344,276 bytes，postPlayerProcessCount=0。
- 关键日志（`verify.log`）：
  - `BOOT unity=6000.7.0f1 version=0.43-p0-04-pc-verify platform=WindowsPlayer gfx=NVIDIA Quadro K4100M api=Direct3D11 quality=PC rp=PC_RPAsset startScene=00_MainMenu screen=1280x720`
  - `R3_BUILDING` 三座（V14/V15A/V15B）蓝红均 `ok=True ... blueTris/redTris=14012/15180/16132`，`fallback=0/0`
  - `BF_BUILDING` 六座蓝红全部 `variant=R3 model=True slots=8 r3Slots=8 fallbackOrMissingTex=0 ok=True`
  - `VFX_INIT ...`、`HUD_LAYOUT ... overlaps=0 outOfBounds=0`、`TECH_PANEL expanded=True`、`RESOLUTION_HI 1600x900 dimsOk=True`、`RESOLUTION_RESTORE 1280x720 resolved=True`、`SETTLEMENT gameOver=True reason=tickets result=DEFEAT - RED WINS`
- 截图目录 `captures/`：55 张 PNG = 三座建筑 lab 各 7 张共 21 张 + `BF_*` 真实战场 29 张 + `PC_run_*` 5 张（1280×720 battle/tech/settlement、1600×900 battle/tech）；另有 `verify.json`、`verify.log`，合计 57 个 capture 文件。`pc_run_result.json` 列出全部文件名、字节数与 SHA-256。
- `verify.json` 结构化记录 `ok=true`、`renderCaptureOk`/`screenCaptureOk`/`r3Buildings` 等。

## 历史构建/运行尝试
- BuildPc attempt1/attempt3 因验证器编译错误失败并已修复；attempt4/5/6/7 曾成功但为中间状态（attempt7 构建于 R3 FBX `isReadable` 修正前，运行时 tris=0 不可验证）；attempt8 为最终有效构建。
- PC run attempt1–3 `verifyOk=false`（旧检查器不支持已映射材质名/缺 spawn 等，已修复）；attempt4 成功但使用 attempt7 构建；attempt5 为最终有效运行。
- 原始历史记录保留在本机 `P0_04_EVIDENCE/{jobs,builds,pc_run}/`。