# GR-DEV-01 Round 2 — Android Release 构建与 APK 核验记录

核验时间（UTC）：2026-12-28T06:55Z 之后
工作区：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`（隔离开发分支 `dev/gr-dev-01-production`）
产物：`Builds/Round2/Android/GreyRidgeFrontline_R2_v0.41-dev_arm64_release.apk`

## 1. 构建结果

| 项目 | 结果 |
| --- | --- |
| 构建日志 | `logs/editor/unity_round2_build_android.log`（attempt2，Unity PID 6092 完整执行） |
| 结果 | **Succeeded**，errors = 0，warnings = 14，buildSeconds = 3793.9（约 63 分 14 秒） |
| 构建记录 | `android_build_record.json`（builtAtUtc `2026-12-28T06:49:11.5110868Z`） |
| Unity | 6000.7.0f1 |
| Build Options | `None (Release)`，非 Development |
| Scripting Backend / ABI | IL2CPP / ARM64（`arm64-v8a`） |
| Graphics APIs | OpenGLES3; Vulkan |
| Texture Subtarget | **ASTC**（构建启动日志 `ANDROID_BUILD_START ... subtarget=ASTC`） |
| Scenes | `Assets/_Project/Scenes/00_MainMenu.unity;Assets/_Project/Scenes/01_GreyboxBattle.unity` |
| APK 大小 | 186,226,460 bytes |
| APK SHA-256 | `44384b1a5b3081fccdbb667a9f6d00f9f4be8d37b20008e7c83937bfafd7fb3f` |

说明：`android_build_record.json` 中 `androidBuildSubtarget` 字段为 `Generic`。该字段是在构建结束写记录时读取的编辑器当前 import target，Unity 在 Android 构建完成后刷新了导入缓存并将其重置回默认值；构建启动日志已明确记录 `subtarget=ASTC`，同时 31 张贴图的 Android 平台导入覆盖均为 `ASTC_4x4`（见第 4 节）。两条证据相互独立，未发现 ASTC 设置未生效的迹象。

## 2. APK 结构核验

命令：`aapt2 dump badging` / `apksigner verify --verbose --print-certs` / `zipalign -c -P 16 -v 4`（build-tools 36.0.0）。完整原始输出见 `apk_verification_raw.txt`。

- package: `com.greyridge.frontline`，versionCode `41`，versionName `0.41-dev-round2`
- compileSdk 36，targetSdk 36，minSdk 29
- application-label: `灰脊战线`
- launchable-activity: `com.unity3d.player.UnityPlayerActivity`
- native-code: `arm64-v8a`
- 签名：`apksigner` 输出 `Verifies`；v1=false，**v2=true**，v3/v3.1/v4=false；1 个签名者
  - 证书 DN：`C=US, O=Android, CN=Android Debug`
  - 证书 SHA-256：`d86e7406e84a1ee44ae5c77c3f3033c3e6a31f2532dc02dbb6b9c5d26cb8a570`
  - 公钥算法：RSA 2048
  - **使用 Unity 默认 Android Debug Keystore（`useCustomKeystore=false`），仅用于开发 QA 验证，不是商店发布签名。**
- 对齐：`zipalign -c -P 16 -v 4` 退出码 0，末行 `Verification successful`（1037 条条目全部通过，含 16KB 页对齐检查）
- ZIP：1035 个条目，未压缩 371,837,729 bytes，压缩后 186,045,174 bytes
- 主要原生库（arm64-v8a）：`libil2cpp.so` 53,277,256 bytes；`libunity.so` 21,434,896 bytes；`lib_burst_generated.so` 418,848 bytes；`classes.dex` 270,944 bytes
- 资源数据：`assets/bin/Data/sharedassets0.assets` 543,660 bytes、`sharedassets1.assets` 361 bytes，以及 1018 个 `assets/bin/Data/` 文件

## 3. 构建警告（14 条，已如实登记）

构建日志中的 14 条 warning 包括：

- 既有 C# 编译器警告：CS0108 / CS0219 / CS0618 / CS0414（既有脚本的过时 API、未使用字段/变量、成员隐藏等）
- Unity API Updater 警告：UAC0009（`DEVELOPMENT_BUILD` 已弃用）、UAC1001（`P1Unit.cover` 缺少 `[Serializable]`，由 Unity 自动补类型树处理）
- Android 平台着色器不支持警告：`Hidden/Universal Render Pipeline/Terrain/Lit (Base Pass)` 与 `Universal Render Pipeline/Terrain/Lit` 在 OpenGLES3/Vulkan 下全部 subshader 被剔除

未发现构建 error；URP Terrain/Lit 警告意味着 Android 端若使用该 Terrain 着色器会回退到默认材质，当前建筑/地形主流程是否渲染正常需真机确认（本轮无真机，列为待真机检查项）。

## 4. ASTC 纹理压缩核验

证据分三层：

1. **构建配置（启动日志）**：`[GRR2Build] ANDROID_BUILD_START ... backend=IL2CPP abi=ARM64 gfx=OpenGLES3,Vulkan subtarget=ASTC options=None(Release)`。
2. **导入器检查（`r51_texture_importer_audit.json`）**：R5.1 全部 31 张 PNG 的 Android 平台 `TextureImporterPlatformSettings` 覆盖格式均为 `ASTC_4x4`；`androidMaxSize` 分布：256×16 张、512×11 张、1024×4 张（源尺寸 512/1024/2048，alpha 通道按源记录）；编辑器/PC 平台仍为 BC7。即 Android 构建会把 31 张贴图以 ASTC 4×4 块压缩写入 APK。
3. **APK 内容探查**：APK 的 `assets/bin/Data/` 中，除 `sharedassets0.assets` 外，纹理数据位于哈希命名的数据分片（例如 2,497,992 bytes 的 `f203f95161add7540bd24fed3d6dcbf7`、16,777,492 bytes 的 `26d14def3c95fb1134bda738e030a1d5` 等）。使用 Unity 自带 `binary2text.exe` 解析样本分片可识别为 `ClassID 28 (Texture2D)` 对象，说明 APK 内确为 Texture2D 资产；由于发布包剥离了 TypeTree，`binary2text` 无法逐字段输出 `m_TextureFormat`，因此**不宣称已逐张字节级解码确认 ASTC 块**。当前 ASTC 结论建立在构建 subtarget 配置 + 31 张导入器覆盖均为 ASTC_4x4 的基础上，属于配置与导入层面证据，尚非真机 GPU 采样验证。

## 5. 真机状态与限制

- `adb devices`：设备列表为空，`physical_device_count=0`（见 `android_device_and_toolchain.txt`）。
- **Android 真机安装、启动、渲染、UI 安全区/多指/长时疲劳、设备性能测量：BLOCKED（无真机设备）。**
- 未使用模拟器结果替代真机验收；不声称已在 Android 设备上运行通过。
- 未在真机上验证 APK 安装启动、`libil2cpp.so` 加载、URP Terrain/Lit 回退行为、触摸操作与安全区适配。
- 签发证书为 Debug Keystore，禁止作为商店正式发布包。