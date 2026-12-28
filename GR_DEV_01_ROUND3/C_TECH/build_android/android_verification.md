# GR-DEV-01 ROUND 3 — Android Release APK 核验

- APK：`E:\Game_AI_Agent\GreyRidgeGame_DEV01\Builds\Round3\Android\GreyRidgeFrontline_R3_v0.42-dev_arm64_release.apk`
- 大小：190,062,914 bytes；SHA-256：`b3a17001c8cde8c5b05640ee6de86d9ba3891a54871e946fa9044192a352c25f`
- 包名/版本：`com.greyridge.frontline` / versionName `0.42` / versionCode `42` / label `灰脊战线`
- minSdk `29` / targetSdk `36` / ABI `arm64-v8a` / 权限 `android.permission.INTERNET, android.permission.VIBRATE`
- 签名：`apksigner verify` = True；v2=true（v1/v3/v3.1/v4=false）；DN `C=US, O=Android, CN=Android Debug`；证书 SHA-256 `d86e7406e84a1ee44ae5c77c3f3033c3e6a31f2532dc02dbb6b9c5d26cb8a570`。**Debug Keystore（开发 QA 用），不是正式商店签名。**
- 构建：BuildOptions `None`（Release 配置），IL2CPP + ARM64，OpenGLES3/Vulkan，日志 `ANDROID_BUILD_REPORT result=Succeeded errors=0 warnings=14 bytes=1142340159 sec=1322.1`。
- 原生库：`lib/arm64-v8a/lib_burst_generated.so` 418,848 B；`lib/arm64-v8a/libil2cpp.so` 53,308,928 B；`lib/arm64-v8a/libunity.so` 21,434,896 B

## ASTC 核验
- 构建起始日志：`subtarget=ASTC`（见 `android_build_record.json` 的 `buildRecordDiscrepancy`：记录中的 `androidBuildSubtarget=Generic` 是 BuildPlayer 返回后属性被 Unity 重置的读回值，不是构建时的取值）。
- R5.2 贴图导入审计：34 张，Android 全部 `['ASTC_4x4']`，override [True]，压缩 `['Compressed']`，Android 最大尺寸分布 `{256: 16, 512: 14, 1024: 4}`；PC 侧 `{'BC7': 34}`。
- APK 内 `assets/bin/Data` 资源数据块：784 个（>4KB），其中 725 个的字节数与 ASTC 分块 mip 链尺寸（含数百字节头）匹配；未匹配 ETC2/BC7 尺寸。示例：2,497,996 B×1→ASTC_12x12@4096x4096(+268B)；2,497,992 B×5→ASTC_12x12@4096x4096(+264B)；2,497,988 B×5→ASTC_12x12@4096x4096(+260B)；2,497,984 B×4→ASTC_12x12@4096x4096(+256B)
- 说明：这是 APK 数据块层面的 ASTC 家族指纹，不是逐个资产的格式标签；单张 R5.2 贴图的导入设置由导入器审计逐项证明。

## URP Terrain/Lit Shader 警告
- 构建日志含 2 行 `Shader Unsupported` 警告（`Hidden/Universal Render Pipeline/Terrain/Lit (Base Pass)` 与 `Universal Render Pipeline/Terrain/Lit`，All subshaders removed）。
- 全工程 `Assets` 下 `.mat/.unity/.cs/.asset` 对 `Terrain/Lit`/`TerrainLit` 的引用数：0。该警告属于未使用 URP Terrain 着色器被剔除；游戏地形由 MeshRenderer + URP/Lit 渲染。无设备，无法做真机画面确认。

## 真机状态
- `adb devices` 输出：
```
List of devices attached

* daemon not running; starting now at tcp:5037
* daemon started successfully
```
- **BLOCKED**：无 Android 真机/模拟器连接，未执行安装、启动、触控、安全区、帧率/内存、长时间运行或实机画面验证；所有 Android UI 证据均为 Editor PlayMode 1600×720px（800×360dp）模拟指针测试，不能称为真机 PASS。

## 签名类型
- APK Signature Scheme v2，Unity 默认 Android Debug 证书；仅开发 QA。正式商店交付前必须改用正式发布 keystore 并重新构建。
