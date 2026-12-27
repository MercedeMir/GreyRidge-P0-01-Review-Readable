# GR-P0-01 证据清单（Evidence Manifest）

- 任务：`GR-P0-01 / FOUNDATION-STABILIZATION`
- 生成日期：2026-12-27（Asia/Shanghai）
- 治理根目录：`E:\Game_AI_Agent\GreyRidge`
- 本轮证据根目录：`E:\Game_AI_Agent\GreyRidge\P0_01_EVIDENCE`
- 全量逐文件清单（379 个文件、总 598,446,760 B，含 PC 构建全部运行时文件）：`P0_01_EVIDENCE\manifests\p0_evidence_inventory.csv`（列：`relative_path,category,bytes,sha256,last_write_time`）与 `p0_evidence_inventory.json`
- 说明：全量 CSV 在 `manifests\` 下清单文件自身生成前采集，故不含 `manifests\` 内清单文件；`GR_P0_EVIDENCE_MANIFEST.md` 不列自身哈希；全部 7 份最终交付文档的哈希另见 `P0_01_EVIDENCE\manifests\final_deliverables_sha256.txt`。

## 1. 阶段交付文档（`E:\Game_AI_Agent\GreyRidge\`）

| 文件 | 字节 | SHA-256 | 状态 |
|---|---:|---|---|
| `GR_DESIGN_BASELINE_DECISION.md` | 13,144 | `4C80CD216A1AAF99247C79257AE7AB3488A1A26DEB1B47B6A7FBA6DF4148749E` | 已生成；建议待 ChatGPT 裁定 |
| `GR_VALIDATION_PROTOCOL.md` | 10,931 | `523DA378575930ACC54B5A96A33E6010763A78C7E3F408951E6A3ABFAAB77A93` | 已生成 |
| `GR_UDS_STABILITY_PLAN.md` | 7,890 | `1AB21AB0C775609719E23DB6F614CF243778FF2DBE511569747E41457686AB71` | 已生成 |
| `GR_P0_DEFECT_REGISTER.md` | 19,700 | `AA2A2209EAF82CF332C788A78EC0CA9EAADE8E8A47140A6D9A77D0A830925D46` | 已生成；未执行修复 |
| `GR_P0_BASELINE_VERIFICATION.md` | 24,963 | `B00FADA90206AD5D66A96FD341EA70D0FAB6098DA41B3F9AAC71BCDFE1F94942` | 已生成（含 P0-01I 视觉状态整理） |
| `GR-AUTONOMOUS-CYCLE-REPORT.md` | 19,518 | `EA292DE7EBF70F5949EB3014CBC25B0E6D9EAEF07F8AA2885227673D25841431` | 已生成（本阶段报告） |
| `GR_P0_EVIDENCE_MANIFEST.md` | 本文件 | 见 `P0_01_EVIDENCE\manifests\final_deliverables_sha256.txt` | 已生成（本清单） |

### 1.1 正式工程授权修改 / 新增（4 个路径）

| 路径 | 字节 | SHA-256 | 说明 |
|---|---:|---|---|
| `E:\Game_AI_Agent\GreyRidgeGame\README.md` | 2,840 | `804BA6C3E88807466B017D1EE333EAD5A3B9030880E7E21496DB789AF0B29A8D` | 修改：修正 G0 阶段状态漂移 |
| `E:\Game_AI_Agent\GreyRidgeGame\Assets\Editor\P0Verification\GreyRidgeP0Build.cs` | 14,385 | `29B78A2A8425B4AE9974CACFBBDC26E57D8A85C85804F19B5530DA8E3113931B` | 新增：Editor-only P0 验证构建入口 |
| `E:\Game_AI_Agent\GreyRidgeGame\Assets\Editor\P0Verification\GreyRidgeP0Build.cs.meta` | 59 | `FA3A2B1903AC3C60B8A2B06DBE5ABB1F31F97138584ABA2AD84890081C2BB2FD` | Unity 自动生成 `.meta` |
| `E:\Game_AI_Agent\GreyRidgeGame\Assets\Editor\P0Verification.meta` | 172 | `EDAFA081EA6B45B0FCCA49D6974C1F4C111FEEEF00EEF0AA3DDBE5010455FB83` | Unity 自动生成目录 `.meta` |

## 2. 本轮验证证据（2026-12-27 实测）

### 2.1 测试

| 文件（相对 `P0_01_EVIDENCE\`） | 字节 | SHA-256 | 摘要 |
|---|---:|---|---|
| `jobs/EditMode/attempt1/editmode.xml` | 292,627 | `A1FADD7F1077192DAABADE599D1E2C6C3D9CA5CE9BA681A8FA3625935A4B7315` | total=362 passed=362 failed=0 skipped=0 inconclusive=0 result=Passed |
| `jobs/EditMode/attempt1/unity.log` | 297,737 | `890E50CFF61E9E3B42CD652BF256B573B93E34441D2D2FC1581EC18B2B33DBB3` | exit 0；`Test run completed. Exiting with code 0 (Ok)` |
| `jobs/EditMode/attempt1/job_result.json` | 1,041 | `33F4B0C112DB01D006B7255A7853FD410A54A6D7774D1C2CF66717DCE56750DA` | 11:08:30→11:11:52，202.36 s，exit 0，timedOut=false，postProcs=0 |
| `jobs/PlayMode/attempt1/playmode.xml` | 3,697,173 | `E82C235F143D72C10C6BB2432D67CC582C9F509DECD0C61556A7534F83248C44` | total=51 passed=51 failed=0 skipped=0 inconclusive=0 result=Passed |
| `jobs/PlayMode/attempt1/unity.log` | 39,432,533 | `D87D2F2544CA7CCE1F7EF7F1E41A57D10ABC92DFA1DE4154FB6DB3206191A919` | exit 0；`Test run completed. Exiting with code 0 (Ok)` |
| `jobs/PlayMode/attempt1/job_result.json` | 1,044 | `05CED661E3257DD35B8CC1A2E5E6B3F11C659829A2683631D9C0A333A2C0FED5` | 11:12:10→11:16:17，247.88 s，exit 0，timedOut=false，postProcs=0 |

### 2.2 构建、播放器与 Android 包核验

| 文件（相对 `P0_01_EVIDENCE\`） | 字节 | SHA-256 | 摘要 |
|---|---:|---|---|
| `builds/PC/attempt1/GreyRidgeFrontline_P0_01_Win64.exe` | 575,488 | `729E4487C655A72B64E6C69E5BBACC3B61FC2B672497017D4F0B624D585EB3AB` | Windows Development 构建 exe；record totalSize 428,962,515 B；errors=0 warnings=0 |
| `builds/PC/attempt1/pc-build-record.json` | 1,009 | `577D6B2582145A9256AB5782E01CC113EAA42D626574FA44220445041C75395D` | `result=Succeeded`；bundleVersion `0.40-p0-01-pc-verify`；Mono2x/D3D11 |
| `jobs/BuildPc/attempt1/unity.log` | 516,528 | `593BF452BDB5FE0BAFCFC7DB1DD5B7D757FDBF2CB5DA5DFD3A82E3CBADC56129` | 含 `[GRP0] PC_BUILD_START/PC_BUILD_REPORT result=Succeeded/PC_BUILD_OK`；`Exiting batchmode successfully now!` |
| `jobs/BuildPc/attempt1/job_result.json` | 949 | `4E7C89CB19AE89E97C3CC3757C42E72896D2FFF814452246628CDA14C18E76CB` | 11:16:58→11:22:26，328.54 s，exit 0，timedOut=false |
| `jobs/PCPlayer/attempt1/pc_verify.json` | 6,231 | `C020661A2996C539F349B25D452694A14224E6F2F0C7C4D0A4D209D831FEC81C` | `ok=true`；6/6 图像 true；蓝/红各 8 槽 8 PBR 8 三通道 0 fallback；D3D11/PC_RPAsset |
| `jobs/PCPlayer/attempt1/pc_verify.log` | 3,356 | `67B390589B578E244AE743CEBFEFD18056C5CF5B97761BCBBCE12C744D9D9205` | 播放器自检日志 |
| `jobs/PCPlayer/attempt1/player_runtime.log` | 420,857 | `976B82170F1EC5EF361FDD2B43124EE282F658D0A5075D9FAADB91F64C66B261` | 实际播放器运行日志 |
| `jobs/PCPlayer/attempt1/player_job_result.json` | 2,237 | `0AAFE858EEFDC917E6B73BFC6666298FC41BDD3EFB38C0059357C2744BFDF265` | 11:23:47→11:24:06，19.46 s，exit 0，pcVerifyOk=true |
| `jobs/PCPlayer/attempt1/png_verify.txt` | 1,020 | `D155C89BEA1750D1E608DDF12135797DEFEEFBF389BE245B97D26E1F98AB6796` | 6 张 PNG 全部有效 PNG 1280×720 |
| `jobs/PCPlayer/attempt1/pc_player_mainmenu.png` | 39,168 | `49011E209E0F3AEE3150E9676709ABB43EA1EB1AD81BC5D76AC9B4D5090B4939` | 1280×720 PNG |
| `jobs/PCPlayer/attempt1/pc_player_battle.png` | 853,631 | `909F76791D0EFF63F214D495F8C08F806421470D2A013340AF680C361F320443` | 1280×720 PNG（真实战斗 HUD 截图） |
| `jobs/PCPlayer/attempt1/pc_player_blue_hero.png` | 558,023 | `D3C67584E4A27A5BB7643C93F3525665B86CC59FAA21D90CDB6360BEC0AC8BB2` | 1280×720 PNG |
| `jobs/PCPlayer/attempt1/pc_player_red_hero.png` | 555,974 | `ED75CE121896A11E47C92AAAD442D1E62F6613BC77D6EA1DBDD9F4F0F428A3D4` | 1280×720 PNG |
| `jobs/PCPlayer/attempt1/pc_player_blue_red_hero.png` | 357,849 | `2257407828F0F5610759975F7277AEA857BA27ECC2DADBE8A20072628AD9D64C` | 1280×720 PNG |
| `jobs/PCPlayer/attempt1/pc_player_blue_red_rts.png` | 62,067 | `60D6295F9F629303EF85E43E691BEB530376BB580ABEA4AD0F986451B8C36B6B` | 1280×720 PNG |
| `builds/Android/attempt1/GreyRidgeFrontline_P0_01_Android.apk` | 121,889,456 | `93CE93E2648627185970FE7253277266665E256F19F3FF38106BBB250E57D3B5` | Android Release 配置构建 APK；IL2CPP/ARM64；Debug 证书自动签名（非生产发布） |
| `builds/Android/attempt1/android-build-record.json` | 1,020 | `7FD1E4999BF4515E0A5B2011F822FFC1CBFA3C1C234EF2A17B9413764FBCF13D` | `result=Succeeded`；errors=0 warnings=13；versionCode 40；bundleVersion `0.40` |
| `jobs/BuildAndroid/attempt1/unity.log` | 186,644 | `B42B361FA03CFEFDA0140ECCC7360E487215FDFB21959A29DA67FC03D70F9D4B` | 含 `[GRP0] ANDROID_BUILD_OK`、`Build Finished, Result: Success.`、`Exiting batchmode successfully now!`；1 条 worker 0 连接超时警告未阻塞 |
| `jobs/BuildAndroid/attempt1/job_result.json` | 960 | `D7B18A259C1583A286567916CC455801E54616EE75EA9958990488D4619DB258` | 11:24:55→11:35:18，622.63 s，exit 0，timedOut=false，postProcs=0 |
| `builds/Android/attempt1/verification/aapt2_badging.txt` | 1,126 | `9748DC33A30856C41D26D87F082E57DC47EAB9C6C0E7A3E21F683AC5D91D5B41` | 包名/versionCode 40/versionName 0.40/minSdk 29/targetSdk 36/arm64-v8a |
| `builds/Android/attempt1/verification/aapt2_manifest_xmltree.txt` | 9,198 | `9F54106BA5666487C0FBE832DB8A5B9D51F6B7CB152B452738AD9377E7720A35` | manifest package/minSdk/targetSdk；无 debuggable |
| `builds/Android/attempt1/verification/apksigner_verify.txt` | 972 | `9B926FBCFE356EA3131423F5D084266409E3CF1B696D97607AED99EAB289D40A` | `Verifies`；v2=true；CN=Android Debug；证书 SHA-256 `d86e7406…a570` |
| `builds/Android/attempt1/verification/zipalign_check.txt` | 41,125 | `85897F5788CC7E3AD8B378A1BDDB4D79398A0DC780C999BA3741E0E4F42CD193` | `Verification successful` |
| `builds/Android/attempt1/verification/apk_zip_verify.txt` | 185 | `1C97D2384AF627129DCADEE88F3889FB190214976A637070670B7A77933186B2` | 537 entries CRC OK；仅 `lib/arm64-v8a` 3 个 .so |
| `builds/Android/attempt1/verification/device_check.txt` | 686 | `2A191A6BA26BDE8968E496F067AD19107839957A7325EC3BEB99CC2A6B2BD0BE` | adb 设备列表为空；emulator.exe 不存在；NOT TESTED / BLOCKED |

> PC 构建目录还包含 `GreyRidgeFrontline_P0_01_Win64_Data\`、`MonoBleedingEdge\`、`D3D12\`、`GreyRidgeFrontline_P0_01_Win64_BackUpThisFolder_ButDontShipItWithYourGame\` 等运行时文件（300+ 个），已在 `manifests\p0_evidence_inventory.csv` 逐文件列出 SHA-256。

## 3. 工程保护证据（`P0_01_EVIDENCE\protection\`）

| 文件（相对 `P0_01_EVIDENCE\`） | 字节 | SHA-256 | 说明 |
|---|---:|---|---|
| `protection/protection_before.json` | 3,717 | `23B1380083F8E2D60BA4D43B1F0FC0951997796B491C483CE8F8F2ECFD18CE9A` | before 快照：branch/head/version/rpOk=true，status 25/25，diff 0，protectedOk=true |
| `protection/protection_before.md` | 2,362 | `7993AB6958877CB3CAA36CC44C1CD6CA7B7771E795452437918129677D190624` | before 可读报告（11:00:57） |
| `protection/protection_after.json` | 4,135 | `F3A5B7205C516645112FF09C9DDE19647F92C0D662285F60476C8D9F955585C5` | after 快照：branch/head/version/rpOk=true，status 28/25，diff +3/-0（全为授权新增），protectedOk=false（严格口径） |
| `protection/protection_after.md` | 2,570 | `C2C32E2E3D1DD87579EEDE7D7B5782B770BBC8333B2B4B11EC54F0DD46D787DA` | after 可读报告（11:37:25） |
| `protection/formal_status_before.txt` | 1,395 | `55365367A763550139EDDE29CF210F676E2E313A9F35FB30A9973398732C5B89` | 25 条原始 status |
| `protection/formal_status_after.txt` | 1,481 | `13544E7FC74E0A31757C82F48C3E142D7E70EFBDBCCDEC909B857BE25F6BB956` | 28 条 status（原 25 条 + 3 授权） |
| `protection/rp_hashes_before.txt` | 246 | `24BBF286A31E2024C377F59F73DE4B596CC9501778AD73A4EB2C1E25BE24F854` | before RP SHA-256 + Unity 版本 |
| `protection/rp_hashes_after.txt` | 246 | `24BBF286A31E2024C377F59F73DE4B596CC9501778AD73A4EB2C1E25BE24F854` | after 与 before 同哈希 |
| `protection/baseline_files_manifest.json` | 2,454 | `F2AAAD84C7858552A90757530D51B639B6F494E3DFCE296EE2EBF38FC48D3C92` | 8 个保护文件逐字节备份的字节数/哈希清单 |
| `protection/auto_modified_after_build_pc/baseline_vs_unity_auto_modified.diff` | 6,743 | `5F570047A5906CF990300553E315B4B466C857FDB3F183446367F02A36187604` | PC 构建期间 Unity 自动改写 3 文件 vs 基线差异归档 |
| `protection/auto_modified_after_build_android/baseline_vs_unity_auto_modified.diff` | 1,259 | `C229C5B5C5642893E11DE5EC9812C3A74088B050E2C0CFC9EE25B05E49D47582` | Android 构建期间 Unity 自动改写 2 文件 vs 基线差异归档 |

**8 个保护文件基线副本（`protection/baseline_files/`，全部与恢复后正式工程逐字节一致）：**

| 备份文件名 | 字节 | SHA-256 |
|---|---:|---|
| `Assets__Settings__PC_RPAsset.asset` | 4,909 | `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` |
| `Assets__Settings__Mobile_RPAsset.asset` | 4,889 | `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6` |
| `Assets__Settings__UniversalRenderPipelineGlobalSettings.asset` | 35,035 | `72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5` |
| `ProjectSettings__ProjectSettings.asset` | 27,854 | `6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541` |
| `ProjectSettings__EditorBuildSettings.asset` | 494 | `47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6` |
| `BuildConfig__version-counter.json` | 31 | `397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709` |
| `Assets___Project__Scenes__00_MainMenu.unity` | 4,821 | `61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270` |
| `Assets___Project__Scenes__01_GreyboxBattle.unity` | 4,834 | `368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7` |

## 4. 本轮验证脚本（`P0_01_EVIDENCE\scripts\`）

| 文件 | 字节 | SHA-256 | 用途 |
|---|---:|---|---|
| `scripts/run_unity_job.ps1` | 5,886 | `19303BD4DB027C34372B18EE61952B349F59DA9F59BABBF254BB2622A1ACB713` | 串行 Unity 任务包装器（15 分钟超时/本次进程树终止/残留记录/`job_result.json`） |
| `scripts/run_pc_player.ps1` | 4,381 | `7CFBF6CBA4896111D611FAD2030F8B5919EC00694A11D746F3A593097AC72B05` | PC 播放器验收启动与元数据记录 |
| `scripts/verify_pcplayer_pngs.py` | 718 | `5D5326E7064BBCC3566C7A4E77DE5AF14BB59F1F9A78373EEA38051BBD22996E` | PNG 签名/IHDR/IEND 与哈希核验 |
| `scripts/verify_apk_zip.py` | 658 | `968AB984143F8C77026C2548FC2D8EA7EAB4293A558562C1DBFDE2BC75037180` | APK ZIP CRC / `lib/` 架构核验 |

另有治理脚本 `E:\Game_AI_Agent\GreyRidge\scripts\gr_protection_check.ps1`（保护前后检查）。

## 5. 历史只读引用（未覆盖、未删除、非本轮结果）

| 历史证据 | 路径 | 引用内容 |
|---|---|---|
| 基线审查/执行令原文 | `E:\Game_AI_Agent\GreyRidge\GR_CHATGPT_REVIEW_GR-PROJECT-BASELINE-01.md` | ChatGPT 独立审查与 `GR-P0-01` 执行令 |
| 上轮基线报告 / 路线图 | `E:\Game_AI_Agent\GreyRidge\GR_PROJECT_BASELINE_REPORT.md`、`GR_GAME_DELIVERY_ROADMAP.md` | 只读基线，未改写 |
| V15A / V15B 历史测试 XML、构建记录、审图包 | `GreyRidgeGame\Docs\Evidence\VISUAL_15A*\`、`VISUAL_15B*\`（含 `VISUAL_15B_CLOSEOUT\ACCEPTANCE_REPORT.md`、`VISUAL_15B_CLOSEOUT\VISUAL_REVIEW.md`、`VISUAL_REVIEW_PACK.zip` 等） | 历史 362/362、51/51、历史 PC/Android 构建与独立美术未闭环证据；本轮未替换 |
| V14 / 其它历史审计 | `GreyRidgeGame\Docs\Evidence\VISUAL14E\`、`GR_VISUAL_AUDIT_02\`、`GR_VISUAL_PIPELINE_01\`、`ART-PIPELINE-01\` | 历史基线/证据目录保留 |
| V15B 临时 GitHub 审图交付（前项） | `C:\Users\kenan\AppData\Local\Temp\GR_VISUAL_15B_GITHUB_HANDOFF\{GITHUB_IMAGE_HANDOFF.md, handoff_manifest.csv, verification_results.json}`；临时仓库 `https://github.com/MercedeMir/gr-visual-15b-temporary-review-handoff`、Issue `https://github.com/MercedeMir/gr-visual-15b-temporary-review-handoff/issues/1`、评论 `https://github.com/MercedeMir/gr-visual-15b-temporary-review-handoff/issues/1#issuecomment-8109853309` | 6 张审图 PNG 附件已交付并匿名校验 6/6 PASS；ChatGPT 独立视觉结论未闭环；未获授权不得清理 |

## 6. 清单自检

- 本轮证据目录 `p0_evidence_inventory.csv`：**379 个文件、598,446,760 B**；分类：`builds`（PC 构建 300+ 文件 + Android APK/verification）、`jobs`（5 个任务各 4 个核心文件/截图）、`protection`（before/after/基线备份/自动改写归档）、`scripts`（4 个本轮脚本）。生成耗时 23.6 s，全部 SHA-256 由 `Get-FileHash -Algorithm SHA256` 实算。
- 关键原始日志/XML/构建记录/APK/PC exe 均与清单逐项一致；无删除、截断或重命名隐藏失败；本轮 4 个 Unity 任务均为 attempt1 成功，无失败/超时尝试日志需要保留。
- 最终交付文档哈希另写入 `P0_01_EVIDENCE\manifests\final_deliverables_sha256.txt`（在全部文档定稿后生成）。