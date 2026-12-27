# GR-P0-02 Review Access Index

- 项目：GreyRidgeGame / 灰脊战线
- 阶段：GR-P0-02 — CORE DEFECT CLOSURE & QUALITY RECOVERY
- 公开镜像目录：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_02`
- 本地原始证据目录（只读保留）：`E:\Game_AI_Agent\GreyRidgeGame\Docs\Evidence\GR_P0_02\`
- 工作根目录（含完整大日志、构建产物、APK）：`E:\Game_AI_Agent\GreyRidge\P0_02_EVIDENCE\`
- 原始交接 ZIP：不适用；GR-P0-02 未制作新的加密 ZIP，未修改 GR-P0-01 原始加密交接包与原始证据。
- 预检 HEAD：`c5ff493b99dd882b4b13234d3d3be43db062576b`；本阶段本地提交：`ab5d96d60985b494edba6d1c298407dad7fd90f6`

## 1. 镜像概况

| 项目 | 值 |
|---|---|
| 镜像文件数（含 README/INDEX/SUMS/GR_P0_02_SHA256SUMS/12_HASHES 说明） | 104 |
| 镜像总大小 | 约 26 MB |
| 从本地原始证据目录逐字节复制文件数 | 99 |
| 镜像新增说明/哈希文件数（README/INDEX/REVIEW_ACCESS_SHA256SUMS/GR_P0_02_SHA256SUMS/12_HASHES README） | 5 |
| 发生格式转换文件数 | 0 |
| 无法公开文件 | PlayMode attempt6/7 完整 unity.log（约 40 MB/个，保留本地；镜像保留 job_result 与失败摘要）；PC build 目录（约 429 MB）与 APK（约 122 MB）二进制未推入 GitHub（保留本地，哈希与构建记录已公开） |

## 2. 来源追溯与转换说明

- 本目录所有文件均从本地 `Docs/Evidence/GR_P0_02/` 逐字节复制（`Copy-Item`），未编辑报告内容，未删改不利结论，未把 PARTIAL 改写为 PASS，未删除 Android Debug 证书、UDS 数据库错误等风险说明，未将 MainAgent 自检伪装成 ChatGPT 独立审查。
- `12_HASHES/README.md`、`README.md`、`REVIEW_ACCESS_INDEX.md`、`REVIEW_ACCESS_SHA256SUMS.txt`、`GR_P0_02_SHA256SUMS.txt` 为本次镜像新增的说明/清单文件（非原始证据），已如实说明。
- 所有文件 `converted=false`；无转换前后哈希差异。
- 源文件路径与镜像路径一一对应：镜像相对路径 `<rel>` ↔ 本地 `Docs/Evidence/GR_P0_02/<rel>`（`12_HASHES/README.md` 及镜像根目录下 README/INDEX/两个 SHA256SUMS 除外，为镜像新增说明/清单）。`REVIEW_ACCESS_SHA256SUMS.txt` 列出镜像除自身外的全部 103 个文件；`GR_P0_02_SHA256SUMS.txt` 为本地证据清单（排除自身与 REVIEW_ACCESS_SHA256SUMS.txt，避免循环哈希），两者分别用于镜像回读与本地证据核验。

## 3. 文件清单与 SHA-256

| 镜像相对路径 | 原始来源相对路径 | 字节 | SHA-256 | 格式转换 |
|---|---|---:|---|---|
| `00_PREFLIGHT/git_diff_before.patch` | `00_PREFLIGHT/git_diff_before.patch` | 5623 | `67e1b40ef5b89487e11b89575420c7da811b31c0a7dcc576ffda720b228ae234` | no |
| `00_PREFLIGHT/git_head_before.txt` | `00_PREFLIGHT/git_head_before.txt` | 117 | `9c5c4bc5d203032a983eb37f15affded4bd323afba1a23777c0545188617ef7c` | no |
| `00_PREFLIGHT/git_status_before.txt` | `00_PREFLIGHT/git_status_before.txt` | 1481 | `13544e7fc74e0a31757c82f48c3e142d7e70efbdbccdec909b857be25f6bb956` | no |
| `00_PREFLIGHT/preflight_report.md` | `00_PREFLIGHT/preflight_report.md` | 2522 | `b29821d7b1bc15580b4691d31dea070045f835817ef14db5ee8172a7c38c415f` | no |
| `00_PREFLIGHT/protected_hashes_before.csv` | `00_PREFLIGHT/protected_hashes_before.csv` | 1659 | `76e7b345dff25886c9c1328dc4885b600c78f5b673a1c290f1031c62a662ec6b` | no |
| `00_PREFLIGHT/rp_asset_hashes_before.csv` | `00_PREFLIGHT/rp_asset_hashes_before.csv` | 247 | `9100dc2e5635921246b96f4fc3f945a5570270c9c9e1f463e103f92fe9cad8b4` | no |
| `00_PREFLIGHT/test_baseline.json` | `00_PREFLIGHT/test_baseline.json` | 1068 | `606d5a36316a37a1aeec1738c08250e9fdd8fc589b62d489adddc3a564cc2cd8` | no |
| `00_PREFLIGHT/unity_version.txt` | `00_PREFLIGHT/unity_version.txt` | 84 | `7cdd3fa8ea7859516ae91f6e5a91b703f328b82244a6adb96b608e5e4c9f3653` | no |
| `00_PREFLIGHT/workspace_snapshot_before.csv` | `00_PREFLIGHT/workspace_snapshot_before.csv` | 77166 | `45dc12b2c47aeb46ad27aea75a745853503d8b8644252d22033b1697578fe045` | no |
| `01_P0_D01_ELIMINATION/README.md` | `01_P0_D01_ELIMINATION/README.md` | 1495 | `30be04dd9e6fff94740baf8fcfb8f3e76a813386a663e20b77745216e351d84c` | no |
| `02_P0_D02_RED_AI/README.md` | `02_P0_D02_RED_AI/README.md` | 1230 | `83207c9642d6baf7931e3130f55d6d2a0ad88b1283998db2c594653d5e04df7d` | no |
| `03_P0_D04_ARTILLERY/README.md` | `03_P0_D04_ARTILLERY/README.md` | 1251 | `c75d5c430aef3e56fc67383a06f74073459ee6f5468d9ce4b81a877cbe73c052` | no |
| `04_P0_D05_HUD/1280x720_battle_prod_expanded.png` | `04_P0_D05_HUD/1280x720_battle_prod_expanded.png` | 802110 | `077888dc0e2a2c7799dd640701171a7e7875a31185b28c2548d978eae60ef5d9` | no |
| `04_P0_D05_HUD/1280x720_pause.png` | `04_P0_D05_HUD/1280x720_pause.png` | 769225 | `b6523a980b69f35f95f69bbb3482c2db2157c6e36b4d4884fd103ee98090791c` | no |
| `04_P0_D05_HUD/1280x720_settlement.png` | `04_P0_D05_HUD/1280x720_settlement.png` | 786889 | `3c2dfdcaaf7ba0f8847849b9e668684e6cce02d16a1928a4f79685e9a9538793` | no |
| `04_P0_D05_HUD/1280x720_tech_expanded.png` | `04_P0_D05_HUD/1280x720_tech_expanded.png` | 803014 | `7a6987f6d5c2e4af9a36332f95a1c8a1beb96950fad426caeb57c511b05dd29e` | no |
| `04_P0_D05_HUD/1280x720_unit_selected.png` | `04_P0_D05_HUD/1280x720_unit_selected.png` | 797562 | `a8ffc053aca15adfb47473db8d4746c8f304420468b91c1576d38272ea9acacb` | no |
| `04_P0_D05_HUD/1920x1080_battle_prod_expanded.png` | `04_P0_D05_HUD/1920x1080_battle_prod_expanded.png` | 1573392 | `02d4476318d71fa6d10c4602e747eae076a54ff029192e8abdda97de3edba1b4` | no |
| `04_P0_D05_HUD/1920x1080_pause.png` | `04_P0_D05_HUD/1920x1080_pause.png` | 1507178 | `960243c83a4743cd95d693b37aaa228e6e2a9c866daae1516ea4ecf71c77eb7e` | no |
| `04_P0_D05_HUD/1920x1080_settlement.png` | `04_P0_D05_HUD/1920x1080_settlement.png` | 1540034 | `3cb52bdcdb2bab25fbe2b3f93a9b58b739db6b365e1ba45beb86cf16a6d33930` | no |
| `04_P0_D05_HUD/1920x1080_tech_expanded.png` | `04_P0_D05_HUD/1920x1080_tech_expanded.png` | 1573390 | `bfbb7d2cfefe89ef4eaf4eea69837ec3ba297ad40c193357580a71a44713dbc1` | no |
| `04_P0_D05_HUD/1920x1080_unit_selected.png` | `04_P0_D05_HUD/1920x1080_unit_selected.png` | 1565709 | `e0b12c55b4e0c460c765e10461d38ee7bce3566ab192f0e0218985476db9630a` | no |
| `04_P0_D05_HUD/pc_run_result_attempt3.json` | `04_P0_D05_HUD/pc_run_result_attempt3.json` | 5737 | `c310f0811394d98f19dc897e33c6d5ecfa80024f3757354adad2a192aa0fa6c6` | no |
| `04_P0_D05_HUD/verify_attempt3.json` | `04_P0_D05_HUD/verify_attempt3.json` | 13333 | `31ec299e310f8fa7a331fea060fdb277d2a5a32886c14d45b2b85ad3e642128f` | no |
| `04_P0_D05_HUD/verify_attempt3.log` | `04_P0_D05_HUD/verify_attempt3.log` | 5023 | `2c825a611dccce5e1e8e41387f1f95cf6975f7c06637ff5ac2f4d431f8dd12db` | no |
| `05_DESIGN_BASELINE/02-GDD.v1.0.historical.before.md` | `05_DESIGN_BASELINE/02-GDD.v1.0.historical.before.md` | 8285 | `86a1b21ebb64fa12a602ca720244ac1f06744efd6213f19cbf4f907676c436e6` | no |
| `05_DESIGN_BASELINE/02-GDD.v1.2.authoritative.before.md` | `05_DESIGN_BASELINE/02-GDD.v1.2.authoritative.before.md` | 30430 | `9feb5824b306a74b4c501f19861e4147ab9a6cdc0c6c5d6afcd5d10281271600` | no |
| `05_DESIGN_BASELINE/DOC_HASHES_AFTER.csv` | `05_DESIGN_BASELINE/DOC_HASHES_AFTER.csv` | 1127 | `e2964d994f5edb7f68bf09a72e6752c02aff4706815cfdbe6625c71e1fa0a2cd` | no |
| `05_DESIGN_BASELINE/DOCS_CHANGES.diff` | `05_DESIGN_BASELINE/DOCS_CHANGES.diff` | 14483 | `f269dfa5e4c497a36893919d2cb8030c4d9be3da1d978dbc0b771f6314e2ca5b` | no |
| `05_DESIGN_BASELINE/GDD_v1.2_AUTHORITATIVE_BASELINE.md` | `05_DESIGN_BASELINE/GDD_v1.2_AUTHORITATIVE_BASELINE.md` | 3413 | `50f3645a627cfb98ddb994a3ca2015030cb5c3d1c667c12b983db9937d784cef` | no |
| `05_DESIGN_BASELINE/GR_DESIGN_BASELINE_DECISION.before.md` | `05_DESIGN_BASELINE/GR_DESIGN_BASELINE_DECISION.before.md` | 13144 | `4c80cd216a1aaf99247c79257ae7ab3488a1a26deb1b47b6a7fba6df4148749e` | no |
| `05_DESIGN_BASELINE/GR_GAME_DELIVERY_ROADMAP.before.md` | `05_DESIGN_BASELINE/GR_GAME_DELIVERY_ROADMAP.before.md` | 30977 | `722afa1d60031e3261e9a7b81709bb1420c5a0f3946c28c177277ebe80a24874` | no |
| `05_DESIGN_BASELINE/README.before.md` | `05_DESIGN_BASELINE/README.before.md` | 2840 | `804ba6c3e88807466b017d1ee333ead5a3b9030880e7e21496db789af0b29a8d` | no |
| `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Blue_game_rts.png` | `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Blue_game_rts.png` | 290538 | `ac4a972ddae49bd8fede3df337fa4c65099dd384fffb89e1ef86baffd045c162` | no |
| `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Blue_hero.png` | `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Blue_hero.png` | 517627 | `85bb15dc7af34bc769474b4124af97c5f908a30a7866ef16bab4c5da4dadafb3` | no |
| `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_BlueRed_game_rts.png` | `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_BlueRed_game_rts.png` | 355133 | `7a69c13284361b356a2317ee55377922bfa7827df8f97d2a86e2a09315804fe7` | no |
| `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Red_game_rts.png` | `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Red_game_rts.png` | 295431 | `be3e7e43ac4ea6e6761449fc19b6a9dff1c0ce9de83b301cc05713a396241b80` | no |
| `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Red_hero.png` | `06_VISUAL_REVIEW/V14_ARMOR_FACTORY/V14_ArmorFactory_Red_hero.png` | 538984 | `5c343b1e62b5e6188115de507de33371dce8163390d75dc29f25c6fb007c747f` | no |
| `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Blue_game_rts.png` | `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Blue_game_rts.png` | 420553 | `eff6c4a7bd9b306faaecc8dfc3e958aa9437878c081d4adbf0164a7b179f8ff1` | no |
| `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Blue_hero.png` | `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Blue_hero.png` | 605848 | `1e6929abe273ef8ed6ec6946a783f75c89593cfe5da78bb023c091cc935abb32` | no |
| `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_BlueRed_game_rts.png` | `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_BlueRed_game_rts.png` | 474267 | `2d82d01a2fe2c05a60e0667f69dffe04078465839160dbf21a9fc996b5df5947` | no |
| `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Red_game_rts.png` | `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Red_game_rts.png` | 416397 | `611298144c5f973f6fda9ac97a7c7e033226e8133484fc752e4c0e1b8d4d0097` | no |
| `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Red_hero.png` | `06_VISUAL_REVIEW/V15A_ARTILLERY_FACTORY/V15A_ArtilleryFactory_Red_hero.png` | 615454 | `0059180301cbdc520c50846d2f1f4535cd741c3030849779b2593dcd1c535fc2` | no |
| `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Blue_game_rts.png` | `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Blue_game_rts.png` | 335289 | `d827748385a4a184b38e47ba4ff62f7546e91e6ed287e6515672f8587f671533` | no |
| `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Blue_hero.png` | `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Blue_hero.png` | 560050 | `84013d95f4cebe285bd27bc3a65dba1a35158f5c85459a9b3281cb503da54aa1` | no |
| `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_BlueRed_game_rts.png` | `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_BlueRed_game_rts.png` | 393466 | `caa5f92e52991f515963f421d566761ab7d85c505f27b8f6e4b600484bedb01e` | no |
| `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Red_game_rts.png` | `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Red_game_rts.png` | 334741 | `6ca09b8d9e23a64c1f2ab29d9076b98a91a32db5b10baafb31afb48bf220af1a` | no |
| `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Red_hero.png` | `06_VISUAL_REVIEW/V15B_RESEARCH_CENTER/V15B_ResearchCenter_Red_hero.png` | 562073 | `23bea03cd6cd1a2b92ded72bdd41f741dda35c50e13102a8a50877956a367f24` | no |
| `06_VISUAL_REVIEW/verify_attempt3.json` | `06_VISUAL_REVIEW/verify_attempt3.json` | 13333 | `31ec299e310f8fa7a331fea060fdb277d2a5a32886c14d45b2b85ad3e642128f` | no |
| `06_VISUAL_REVIEW/verify_attempt3.log` | `06_VISUAL_REVIEW/verify_attempt3.log` | 5023 | `2c825a611dccce5e1e8e41387f1f95cf6975f7c06637ff5ac2f4d431f8dd12db` | no |
| `07_EDITMODE/editmode_full_attempt2.xml` | `07_EDITMODE/editmode_full_attempt2.xml` | 292639 | `1920c14579420e2a2e697801db7af982e0231d4ef48310dfd31f4f0a4ef3d547` | no |
| `07_EDITMODE/job_result_attempt2.json` | `07_EDITMODE/job_result_attempt2.json` | 1040 | `fbd92c3e1539c85e46facdb38089131349db77c21f5992ff2fafd76c52e0fe3e` | no |
| `07_EDITMODE/unity_attempt2.log` | `07_EDITMODE/unity_attempt2.log` | 189477 | `f4f5b1f9dca8dad63e6004436918fcbaac3bcbddd48f25d70f72417da88a643a` | no |
| `08_PLAYMODE/earlier_failed_attempts/playmode_targeted_attempt2_14of20.xml` | `08_PLAYMODE/earlier_failed_attempts/playmode_targeted_attempt2_14of20.xml` | 490357 | `aaaf067b76d30644a19d33e66191cad5da54344c5c6461b4e565948a17a3eadc` | no |
| `08_PLAYMODE/earlier_failed_attempts/playmode_targeted_attempt3_19of20.xml` | `08_PLAYMODE/earlier_failed_attempts/playmode_targeted_attempt3_19of20.xml` | 315741 | `0a142bd8e5151e2295f8624d316082ff0862454ac06cbf7b7e66dd2101c697f0` | no |
| `08_PLAYMODE/job_result_attempt4.json` | `08_PLAYMODE/job_result_attempt4.json` | 1115 | `f6ec19c896e9770652fa88c37c885df173011d0646a35165bf80594a57d840bc` | no |
| `08_PLAYMODE/job_result_attempt5.json` | `08_PLAYMODE/job_result_attempt5.json` | 1043 | `6c423f13d2e49ff6d6e230b05c6759590119d5ae57c2a8ad0cd79363c32c8153` | no |
| `08_PLAYMODE/job_result_attempt6_UDS_hang.json` | `08_PLAYMODE/job_result_attempt6_UDS_hang.json` | 1037 | `dc618929cfb1707286fc67f468228d41545423f0354a96440a69428878de70e6` | no |
| `08_PLAYMODE/job_result_attempt7_UDS_hang.json` | `08_PLAYMODE/job_result_attempt7_UDS_hang.json` | 1036 | `3f0d8266909dbffef86a9083a093f2c24f2f13be0e438f3b4e80cbb8418c63f2` | no |
| `08_PLAYMODE/playmode_full_attempt5_71of71_pre_final_hud.xml` | `08_PLAYMODE/playmode_full_attempt5_71of71_pre_final_hud.xml` | 3941731 | `175771908bb9d475c143e3f02dab67926b625d45bd2e61fe225f0133bbbe4cf8` | no |
| `08_PLAYMODE/playmode_targeted_attempt4_20of20.xml` | `08_PLAYMODE/playmode_targeted_attempt4_20of20.xml` | 314374 | `1b2646d2113eb938fdc3b81f2596d24a694ebe0c858fbb93d65fbffd50183999` | no |
| `08_PLAYMODE/playmode_targeted_attempt4_test_cases.csv` | `08_PLAYMODE/playmode_targeted_attempt4_test_cases.csv` | 4267 | `0e8f4e21408158fe9c280686aa020a447f674ed85be18b40347d0d7711576436` | no |
| `09_WINDOWS_BUILD/job_result_attempt6.json` | `09_WINDOWS_BUILD/job_result_attempt6.json` | 953 | `da577e012a4d3bb2a7a58b614dfbc9b20547b42ed85aa36e249f6e5854b0815e` | no |
| `09_WINDOWS_BUILD/pc-build-record.json` | `09_WINDOWS_BUILD/pc-build-record.json` | 1040 | `330fc212a3292ff6aec40fc9d5acfd1891395bf0a2cb4cabf06a39bfcda71f0f` | no |
| `09_WINDOWS_BUILD/player_attempt3.log` | `09_WINDOWS_BUILD/player_attempt3.log` | 1292744 | `05efd85f5b6156875b6f45f956479fd23c76d6debfedcea3f2938683f4bde04a` | no |
| `09_WINDOWS_BUILD/unity_build_pc_attempt6.log` | `09_WINDOWS_BUILD/unity_build_pc_attempt6.log` | 74174 | `2f88fad963c3e9b5d1498918dc801ed357c3c84036d6a889090af821dd2c85a7` | no |
| `09_WINDOWS_BUILD/verify_attempt3.json` | `09_WINDOWS_BUILD/verify_attempt3.json` | 13333 | `31ec299e310f8fa7a331fea060fdb277d2a5a32886c14d45b2b85ad3e642128f` | no |
| `09_WINDOWS_BUILD/verify_attempt3.log` | `09_WINDOWS_BUILD/verify_attempt3.log` | 5023 | `2c825a611dccce5e1e8e41387f1f95cf6975f7c06637ff5ac2f4d431f8dd12db` | no |
| `10_ANDROID_BUILD/android_build_record_attempt2.json` | `10_ANDROID_BUILD/android_build_record_attempt2.json` | 1046 | `43467fa2d7305921036482c45209673e77aa607e5361422d035b47bd2eee5ddb` | no |
| `10_ANDROID_BUILD/job_result_attempt1_timeout.json` | `10_ANDROID_BUILD/job_result_attempt1_timeout.json` | 960 | `d2d6600cbac8d4ef77305a9a8945e010c51abee217c9f97c72ce444b1f29e04b` | no |
| `10_ANDROID_BUILD/job_result_attempt2.json` | `10_ANDROID_BUILD/job_result_attempt2.json` | 961 | `5de5e6d7614b9fd36a6bc2f84aa0e239199062faf09486807056485bb58c19bb` | no |
| `10_ANDROID_BUILD/unity_build_android_attempt2.log` | `10_ANDROID_BUILD/unity_build_android_attempt2.log` | 71865 | `0aa9e496c74a458ea34f43eacab7fe12181bbcd8f714507112bcbf3d2a1061c4` | no |
| `10_ANDROID_BUILD/verification/aapt2_badging.txt` | `10_ANDROID_BUILD/verification/aapt2_badging.txt` | 1126 | `3e5bbe145e2c2b9991437ec451db3d654fcab7800b56d3af6188d705baafdd96` | no |
| `10_ANDROID_BUILD/verification/aapt2_manifest_xmltree.txt` | `10_ANDROID_BUILD/verification/aapt2_manifest_xmltree.txt` | 9197 | `be2fc5405582daeab1283804346799035a9fe2dd004955007c272cc3acf0af38` | no |
| `10_ANDROID_BUILD/verification/android_verify_summary.json` | `10_ANDROID_BUILD/verification/android_verify_summary.json` | 1407 | `3769424945cd1fbf0283d72c8873274636376c7363c734e1d8dcf0d80c96bd26` | no |
| `10_ANDROID_BUILD/verification/apk_zip_verify.txt` | `10_ANDROID_BUILD/verification/apk_zip_verify.txt` | 185 | `747b84e485ecca926f26aafbd2126cb24ee2501c2ae0ca685e13b90d0faa672e` | no |
| `10_ANDROID_BUILD/verification/apksigner_verify.txt` | `10_ANDROID_BUILD/verification/apksigner_verify.txt` | 972 | `9b926fbcfe356ea3131423f5d084266409e3cf1b696d97607aed99eab289d40a` | no |
| `10_ANDROID_BUILD/verification/device_check.txt` | `10_ANDROID_BUILD/verification/device_check.txt` | 527 | `e2ea4be2f7adea10de86cd62752e4b33e85a48209fe0f44281e5ff11f70adb54` | no |
| `10_ANDROID_BUILD/verification/zipalign_check.txt` | `10_ANDROID_BUILD/verification/zipalign_check.txt` | 41203 | `3c7ffb87189b0e4fb0cb006859d62cc1dbd5f918225569f3cb1a4dd464c61a49` | no |
| `11_GIT_PROTECTION/git_diff_after.patch` | `11_GIT_PROTECTION/git_diff_after.patch` | 6445 | `c9529b7925d1e25168ad0218cabe00b743a820653f9ed02c332dac20c2872b72` | no |
| `11_GIT_PROTECTION/git_head_after.txt` | `11_GIT_PROTECTION/git_head_after.txt` | 42 | `ce9683a79ef26d1ef633dcee3f2c8746991539fda93ade844e45d11b07b38ec1` | no |
| `11_GIT_PROTECTION/git_status_after.txt` | `11_GIT_PROTECTION/git_status_after.txt` | 1586 | `3fee3c5636630fa6e49d33b178c351de38f4c0c830decfaf966dbf88e2ea112f` | no |
| `11_GIT_PROTECTION/local_commit.txt` | `11_GIT_PROTECTION/local_commit.txt` | 42 | `ce9683a79ef26d1ef633dcee3f2c8746991539fda93ade844e45d11b07b38ec1` | no |
| `11_GIT_PROTECTION/preexisting_25_status_check.csv` | `11_GIT_PROTECTION/preexisting_25_status_check.csv` | 2351 | `1519a769387a0cb3f95347f371342271644b11afb4a57c42cabe45bb915376ad` | no |
| `11_GIT_PROTECTION/protected_hashes_after.csv` | `11_GIT_PROTECTION/protected_hashes_after.csv` | 1737 | `9eacfa9569b63433166933318767c619cb64b9f02122a046fecccde763a714d6` | no |
| `11_GIT_PROTECTION/protected_hashes_auto_before_restore.csv` | `11_GIT_PROTECTION/protected_hashes_auto_before_restore.csv` | 1743 | `56240f6ee3a5e68e94be5e1e3d33cd8e37f03557d1be3ae1e590b5e288b03ab2` | no |
| `11_GIT_PROTECTION/rp_asset_hashes_after.csv` | `11_GIT_PROTECTION/rp_asset_hashes_after.csv` | 423 | `a5f2972d5a14b936c67e488273345c391c6ce311c4e8395ca5c8ec4d359e6547` | no |
| `11_GIT_PROTECTION/rp_asset_hashes_auto_before_restore.csv` | `11_GIT_PROTECTION/rp_asset_hashes_auto_before_restore.csv` | 424 | `44e6f47edb40c514958dbdf50c05d89e76646c7fb00c8424aee9244b12ef6172` | no |
| `12_HASHES/README.md` | `MIRROR_GENERATED_INDEX_ONLY (not source evidence)` | 263 | `20d18a923495c0a568a7447d3a23164399eaf5ca2af9dbbe4e2b7fa3fc3a864c` | no |
| `diffs/CHANGE_MANIFEST.csv` | `diffs/CHANGE_MANIFEST.csv` | 2064 | `0a13779ec61cbee0616dfb5f1ea2682076f235cdd20232aa609ec2f731d70b49` | no |
| `diffs/GR_P0_02_MODIFIED_TRACKED.patch` | `diffs/GR_P0_02_MODIFIED_TRACKED.patch` | 90555 | `5bcd551fa0e7366011b4a7f94a45cc69cbfb6700d04ce00cb1dee3971134b27b` | no |
| `diffs/new_source_snapshots/GreyRidgeP0_02Build.cs` | `diffs/new_source_snapshots/GreyRidgeP0_02Build.cs` | 14286 | `4974522680b4ccb76124f8c4620c0e106f7fd6bcc4449bccf9531f8e1c8ffa17` | no |
| `diffs/new_source_snapshots/GRP0_02Verify.cs` | `diffs/new_source_snapshots/GRP0_02Verify.cs` | 37048 | `2c9dce1f45aae22c6139c01fc71360896ae16a981473721cf98bd1518e79eb7f` | no |
| `diffs/new_source_snapshots/P1CombatUnit.cs` | `diffs/new_source_snapshots/P1CombatUnit.cs` | 1398 | `f31601f376cf1acbb53a550cade5431bf061eeb2d4ac1bcbd7bb91fd328c1c60` | no |
| `diffs/new_source_snapshots/P1CoreDefectClosurePlayModeTests.cs` | `diffs/new_source_snapshots/P1CoreDefectClosurePlayModeTests.cs` | 34842 | `628e637d52c1893c5e3ff834c20b510c71af24c744688851dc91666ca6aac0d5` | no |
| `GR_P0_02_CLOSEOUT_REPORT.md` | `GR_P0_02_CLOSEOUT_REPORT.md` | 9975 | `453c7c92e4fdc7dc39321d9247fc1b600b0ca094a3ea4c635af184830fd6bce6` | no |
| `GR_P0_02_DEFECT_REGISTER.md` | `GR_P0_02_DEFECT_REGISTER.md` | 7228 | `4bacb79e7dd7c6790fc2c40786a679515dcf5ddfcc3a28b3d6533675869ced9a` | no |
| `GR_P0_02_GIT_PROTECTION_REPORT.md` | `GR_P0_02_GIT_PROTECTION_REPORT.md` | 7448 | `460258d0cfebed525adc0242be3bb22f3c8fa9115ba4914dc93f6ad34cee5122` | no |
| `GR_P0_02_TEST_REPORT.md` | `GR_P0_02_TEST_REPORT.md` | 12531 | `f3cf45dae326cb9118c5c222c168e0482786b45041f54391d3326cd4d26fa666` | no |
| `GR_P0_02_VISUAL_REPORT.md` | `GR_P0_02_VISUAL_REPORT.md` | 6372 | `93d5af6bbe817ba4d6f73317d940f2ca477dd28e2e5a38382ba11c3165af96db` | no |
| `README.md` | `README.md` | 7154 | `65626dab7cef8188ba2883ccbc8f0caca0f5bfb94a432633b00b76adfa3e8a66` | no |

## 4. 匿名访问验证结果

- 验证时间：2026-12-27（UTC+8）。
- 匿名 Raw URL 实际读取：对发布快照全部镜像文件执行匿名 HTTP GET，并逐个核对响应体 SHA-256 与本地文件：**103/103 一致，HTTP 全部 200，失败 0**（结果留存本地 P0_02_EVIDENCE/github_verify/raw_verify_all.csv）。
- 核心文件实际读取（8 份）：README.md、GR_P0_02_CLOSEOUT_REPORT.md、GR_P0_02_DEFECT_REGISTER.md、GR_P0_02_TEST_REPORT.md、GR_P0_02_VISUAL_REPORT.md、GR_P0_02_GIT_PROTECTION_REPORT.md、REVIEW_ACCESS_INDEX.md、REVIEW_ACCESS_SHA256SUMS.txt。
  - GitHub 文件页面：8/8 HTTP 200，页面内容包含 GR_P0_02 标记。
  - Raw URL：8/8 HTTP 200，响应体 SHA-256 与本地一致。
  - GitHub Contents API：8/8 HTTP 200，base64 解码后 SHA-256 与本地一致。
  - 结果留存本地 P0_02_EVIDENCE/github_verify/core_pages_api_verify.csv。
- 目录页：https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable/tree/main/GR_P0_02 HTTP 200。
- 无法访问文件数：0；未发现凭据、令牌、私钥或签名密钥泄露。
- 说明：INDEX 与 SUMS 自身在验证后有一次元数据更新（补录本节验证结果及更新 SUMS），随后再次推送并匿名复核最终快照；文件清单以 REVIEW_ACCESS_SHA256SUMS.txt 为准。




