# GR-P0-04 / GitHub 匿名回读核验记录

- 核验时间：2026-12-27（本地时间，UTC+8）。
- 公开审查仓库：`https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable`（分支 `main`）。
- 核验时公开仓库 HEAD：`b6e238fffb9102849c1ee383996f779523bb2c02`。
- 匿名访问方式：未使用 GitHub 登录凭据；通过 GitHub REST API（`api.github.com`）与 `raw.githubusercontent.com` 读取。
- 说明：由于一次性推送 174.4 MB 时两次出现网络 `Connection was reset`，公开审查仓库将同一批 `GR_P0_04/` 文件按目录拆分为以下等价提交分批推送；正式工程 `E:\Game_AI_Agent\GreyRidgeGame` 的提交与保护状态不受影响，正式工程未 Push。

## 1. 公开仓库提交（`ab243ca..HEAD`）

| # | Commit | Message |
|---|---|---|
| 1 | `2e4d3ee` | Add GR-P0-04 core reports, lab captures, UDS/test evidence and hashes |
| 2 | `744fee8` | Add GR-P0-04 targeted PlayMode evidence and log |
| 3 | `70c2ac3` | Add GR-P0-04 real battlefield integration captures and runtime diff |
| 4 | `158520e` | Add GR-P0-04 environment texture previews, next-stage backlog and HUD flow evidence |
| 5 | `d865a9b` | Add GR-P0-04 Windows Development Build records, player logs and 55 real captures |
| 6 | `bae2c61` | Add GR-P0-04 full PlayMode XML (71/71), historical failed XML and contract update patch |
| 7 | `b6e238f` | Add GR-P0-04 full PlayMode Unity log |

## 2. 全量文件存在性与字节数（GitHub API recursive tree）

- `https://api.github.com/repos/MercedeMir/GreyRidge-P0-01-Review-Readable/git/trees/main?recursive=1`，`truncated=false`。
- `GR_P0_04/` 下 Git blob 数：**335**；本地证据文件数：**335**；缺失 **0**、多余 **0**、字节数不一致 **0**。
- 追加本回读记录文件后，公开仓库 `GR_P0_04/` 文件数为 336；本文件经 raw 匿名读取与本地 `Docs/Evidence/GR_P0_04/13_HASHES/GITHUB_ANONYMOUS_READBACK_VERIFY.md` 字节一致。

## 3. 关键审查入口匿名 raw 回读（44/44 SHA-256 一致）

| 文件（相对 `GR_P0_04/`） | 字节 | SHA-256（本地与 raw 相同） | 状态 |
|---|---:|---|---|
| `GR_P0_04_CLOSEOUT_REPORT.md` | 21908 | `af780b7552be520d1f4e7a95b0c5d0c8e0fefbcadf68713a5403f5e9679304ee` | MATCH |
| `GR_P0_04_REVIEW_ACCESS_INDEX.md` | 6819 | `53b382949d6a3d634046417462ca935c45f194db1d61adabd7b2f4acf52b0952` | MATCH |
| `12_GIT_PROTECTION/README.md` | 3518 | `5ff9f1ed72abc6185bc0f962e13fe4352bc7386f1465729dd170598f3253a7e5` | MATCH |
| `12_GIT_PROTECTION/COMMIT_INFO.md` | 1979 | `34cbc031c640e2ecb166bd5ac6901f664a9f7d3a15fc4489bb1e05bdc04fafb9` | MATCH |
| `12_GIT_PROTECTION/P0_04_COMMIT_FILES.txt` | 56056 | `2dea2a6cd6c26f8b1b0809362591705488aa96d993693cc4c97ca4be2beec4ab` | MATCH |
| `12_GIT_PROTECTION/protected_hash_pre_post_restore.json` | 3540 | `813a295e9461d5f35dd9e78b94f1d5a44263d1d2d3b023672a743865c43dfd15` | MATCH |
| `12_GIT_PROTECTION/ANDROID_BLOCKED_STATUS.md` | 615 | `b1c03d3bc5fc6f57e8f90ce1e00551b80a6aabd0540efd7cc564d0fa4c694eca` | MATCH |
| `02_EDITMODE/editmode.xml` | 292594 | `9022deb86c72edafc49cd5161b4e0ad77d0b6411f7fd886300114e1ef2342eb7` | MATCH |
| `02_EDITMODE/job_result.json` | 1841 | `8f1025ef07acf141d722cf0506f78c9ab820fcd8c0e96511c2e1fad92b56347e` | MATCH |
| `02_EDITMODE/README.md` | 901 | `7d201aed9db638438ac27dd82ed6ef8cb1f23b242ce7259cf7bb9f80c903baa3` | MATCH |
| `03_PLAYMODE_TARGETED/playmode_targeted.xml` | 312818 | `9a831db8cfd4d8e6596298f92b25979de0d452e4d2e71a8c7ae6a56a7967628e` | MATCH |
| `03_PLAYMODE_TARGETED/job_result.json` | 2032 | `bd4ad60a87a78fc2586220887a7de8061774b355a9e7b39cd285acb5787f13ce` | MATCH |
| `03_PLAYMODE_TARGETED/README.md` | 581 | `f05380ad00278d28f954b68057b546aafc37843437951b0ea8f660af1af5f666` | MATCH |
| `04_PLAYMODE_FULL/playmode.xml` | 4004550 | `e908cfd919d486c184da4ea15ddd0296f078360a6ba0ffe6735d95e9ab6f9997` | MATCH |
| `04_PLAYMODE_FULL/job_result.json` | 1843 | `f256855034cb37acda6d9a5d8a322f992227002032ec8aa42ff827797f3e79e6` | MATCH |
| `04_PLAYMODE_FULL/README.md` | 1724 | `8e4b88dbd92a009fd30359e968ce0927407a7e74b809bd95c36a7886d043ee1c` | MATCH |
| `04_PLAYMODE_FULL/P0_04_TEST_CONTRACT_UPDATE.patch` | 9054 | `4d36defaa962f34dbf64b88d6a26c782cbd2d42c6ef2bf82b3343370426dd592` | MATCH |
| `10_WINDOWS_BUILD_RUN/pc-build-record.json` | 1039 | `a3cd512fce550e0ff819fb93d9cc9ba8d3716b1dc63451f146a086a863452f2c` | MATCH |
| `10_WINDOWS_BUILD_RUN/build_job_result.json` | 1560 | `6187bfcdb290b0119d759b5a2b3099b6155f0f0eea5c80640866f621d52a54ca` | MATCH |
| `10_WINDOWS_BUILD_RUN/pc_run_result.json` | 10536 | `63fa4995562fc71ef9af46e7a6fad63541179d02fc278bc8fb0b9652a359bbd7` | MATCH |
| `10_WINDOWS_BUILD_RUN/verify.json` | 17465 | `87b53c703feb6686358fb3c0223448db8b9d33bb3f37c44b3ee77d6f23e6c1a7` | MATCH |
| `10_WINDOWS_BUILD_RUN/verify.log` | 9283 | `f1d565dcb64a04ecefe7a11f62cd60440e90f905c5fd567ccbc0aa2513b60f1e` | MATCH |
| `10_WINDOWS_BUILD_RUN/README.md` | 3074 | `0b3e2a8a3d6401e57d5f0aadbe58038ef5e2c3844d7bd99e5524b35b21719525` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/README.md` | 3316 | `1227bccaeb0b86aa11ece382edcdc14e8ab4c16e8bb6b76f82f7f99ddf9105bf` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/verify.json` | 17465 | `87b53c703feb6686358fb3c0223448db8b9d33bb3f37c44b3ee77d6f23e6c1a7` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/verify.log` | 9283 | `f1d565dcb64a04ecefe7a11f62cd60440e90f905c5fd567ccbc0aa2513b60f1e` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/P0_04_RUNTIME_CODE_DIFF.patch` | 27348 | `a4e4dbc07f943021159ad19afdbdc3f0fc099cd88e4032b26112fc310523ce62` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/README.md` | 4520 | `203c639388afb4e1a0e8fb9e33dba022037b8c7b278ffba171925ecf8c826139` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/NEXT_STAGE_ENVIRONMENT_BACKLOG.md` | 1527 | `e932ed3276995c2de1fd6e7267661911ff37f85c06aea49c59d10f98f4c00fca` | MATCH |
| `11_HUD_AND_FLOW/README.md` | 1349 | `cf63146f37319a4f24b9c72ce6b38f73865925bb1135fc67f088aa8c4ac09a36` | MATCH |
| `11_HUD_AND_FLOW/hud_checks_extracted.txt` | 3494 | `b75ca297938085f468c2d214d7bc7dfdacd6c46bde464b2685d6a05e71f8b6d0` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/README.md` | 1625 | `242a7cb7e55b11be785b9bec393bf58aefb4fb69a7dac25146c46618cf5b2742` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/asset_hashes.csv` | 17412 | `eaba33fa28e97f727044889077a502dcbfb50c656f75d6a2f3e104ef08e3661b` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/README.md` | 1748 | `22e78057483d451b5dcc4ec69540fa8d4d7daacefa014b4b72f7907817953504` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/asset_hashes.csv` | 17533 | `cf3e13010d80fcbff1d74d38c413c917d9bbba7d0f474a1c06a1e5f76e72c0a8` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/README.md` | 1699 | `95b0b7bc8b31db0d988c334b0319d9d20dd14d1b955f006dae359b570acb1d35` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/asset_hashes.csv` | 17528 | `38ba5b7e36fa0deef698988f8b8dbe126d77e3fcbf881f72b50564394196416e` | MATCH |
| `13_HASHES/README.md` | 939 | `5b368dde295908b5010b9818924407d91eb645bcc82ac3d3b8f5e173108f30a2` | MATCH |
| `13_HASHES/R3_ASSET_SHA256SUMS.csv` | 52423 | `8c714eaa64663a27888837a5796d60b65381b6b67e7a4cecab75ae68a5fad51c` | MATCH |
| `13_HASHES/ENV_AND_VFX_ASSET_SHA256SUMS.csv` | 3744 | `caddd4691405581eac14491f4294e5f5f1bdc5f8e80d15f06105b56ca1efb022` | MATCH |
| `13_HASHES/CODE_SOURCE_SHA256SUMS.csv` | 1459 | `b5b7068e49891dcd57816981bcebc207686be6f70304d5669e3502589c74ecea` | MATCH |
| `13_HASHES/GR_P0_04_SHA256SUMS.txt` | 42264 | `52381d934ae6b96fbcbdef825ac15c6a9827a0cc44f8abc80909ad3180e53547` | MATCH |
| `R3_SOURCE/README.md` | 1310 | `904a880b25b4b05624ac327a75c74c7093d6c245649979df28d0b29295942b45` | MATCH |
| `R3_SOURCE/R3_SOURCE_SHA256SUMS.txt` | 15782 | `db1b0d1d7ffb0197ff4e5191fb3e00140095cd1c25b5863b4b836435ac34d2aa` | MATCH |

结果：**44/44 MATCH**。另回读 `13_HASHES/GR_P0_04_REVIEW_ACCESS_SHA256SUMS.txt` 本身：字节与 SHA-256 一致（SHA-256=`8684bd4691913f011e85d18f9c668347f0f5f9acfbdcee89718d82123aafbaab`）。

## 4. 全部视觉截图匿名 raw 回读（117/117 SHA-256 一致）

范围为 `GR_P0_04/` 下全部 `*.png`（三座建筑 21 张、真实战场 29 张、Windows 构建/运行 captures 55 张、HUD/流程 5 张、环境贴图预览 7 张；其中部分目录按需重复收录同一运行产物）。逐文件 raw 下载到本机临时目录后计算 SHA-256 与字节数，**117/117 MATCH，0 FAIL**。逐文件结果同时保存在本机 `E:\\Game_AI_Agent\\GreyRidge\\P0_04_EVIDENCE\\github_verify\\readback_png_results.tsv`。

| 文件（相对 `GR_P0_04/`） | 字节 | SHA-256 | 状态 |
|---|---:|---|---|
| `05_V14_ARMOR_FACTORY_R2/V14_R3_BlueRed_same_frame.png` | 422466 | `b00f7a0a09b8163cdde23102bebc4ddcc55040734f79ec2e05c4520c1c927241` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/V14_R3_elevated_Blue.png` | 364788 | `26c37275338d022aa2002d42107396734b0d97ec97b1f14bf6eb8104dc332cc1` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/V14_R3_elevated_Red.png` | 365250 | `45579f5fd13bccfe0dd6243aa4e4b03d14f427ec03b380b1b603bd177ebc5b58` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/V14_R3_front_Blue.png` | 301276 | `27004d5820658f0d5cda4cd3e6c5b0f33807a7ca30e66b02cacb4b2439cfa08c` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/V14_R3_front_Red.png` | 302052 | `d782443532d5fbea5b97a59efee4a6ffdfc8972752a2c9ca6c2f8a6db9d1581a` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/V14_R3_game_rts_Blue.png` | 366701 | `1ef8d72a4f65a732d252dcbe0d12d5d82e2552c9b2c2299798ea5a790af71deb` | MATCH |
| `05_V14_ARMOR_FACTORY_R2/V14_R3_side_Blue.png` | 200134 | `39d0469b911779efdc284a5dd12039adddfad4603ac738def168e09f01087249` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/V15A_R3_BlueRed_same_frame.png` | 423488 | `fdd02684d13b377982e6bd6026a49b22c03f37b48914608440715e6c2c169268` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/V15A_R3_elevated_Blue.png` | 346236 | `eee0e2f0f87aaf6f3589cd80642212906beb7db4cd4db0b3519ab655d019ceb9` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/V15A_R3_elevated_Red.png` | 346271 | `7b6947df1dd4959de1352accf6c09a5d12089f6ec477011bc2c2d2d4d2cf9854` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/V15A_R3_front_Blue.png` | 292849 | `850c091b1b34fafa711fcca9644c57bd71ade25c39ff88e8e6e38bfbb61fd0e5` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/V15A_R3_front_Red.png` | 294107 | `7a97807e937b60f5e93321b3cc991a2c1068e6877d10686b785e0255af6801c6` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/V15A_R3_game_rts_Blue.png` | 370931 | `89fad34977292b0796cd24654d5e637769cd4d8e9b8acead8dcdaab0f41114ad` | MATCH |
| `06_V15A_ARTILLERY_FACTORY_R2/V15A_R3_side_Blue.png` | 219321 | `8cbd7437ad69f484b9b4bd195e1664f2f075fabcd95d1ba0bb37e3b30bdf19f1` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/V15B_R3_BlueRed_same_frame.png` | 355241 | `eba125c726346a1c0c8d4a6126f3298f6450b839fd1e29b9dd41091dcc3ceee7` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/V15B_R3_elevated_Blue.png` | 284966 | `4e5849c4499ea9ebf0b84a58fe7332c2a236e22b2d2d3c579e3a339dccc05e5f` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/V15B_R3_elevated_Red.png` | 284134 | `9423941bdf07a5e82d6ed09f076cfd6b56176d6e6c730edd181c4ae3747bca91` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/V15B_R3_front_Blue.png` | 245058 | `21510512ec296669c6c80251802376a83fb0f0b0cc18230ce3f83b0cb50ec6cf` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/V15B_R3_front_Red.png` | 244012 | `2bd45283d240f20ab7ed85813bad5eef16e149df7acf59350724c9e60ac60d5b` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/V15B_R3_game_rts_Blue.png` | 311296 | `0b2aa4955bb1aeb3c6b6a03e94a23f946475f86a5431b9ffca0ed62834f4b41f` | MATCH |
| `07_V15B_RESEARCH_CENTER_R2/V15B_R3_side_Blue.png` | 144629 | `ca391c7ba41dfc7d079c15663fd1fbb0e2bed56e1d3e6d540da68db417c53059` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_AllThree_Blue_rts.png` | 1187273 | `212cb08be7fa16df1a4c9d374531316508957b963c12b06b86f9d9783e5dbd6b` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_BlueRed_battlefield_sameframe.png` | 1250687 | `a7d4f615ed5458ca758bed98fc7e53828acee345ec02b24182716e915312508a` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Blue_elevated.png` | 1254446 | `ec45341728dc8592b69f5eb06007fc10abe89b228cf29985901de8ee3ab60a9c` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Blue_front.png` | 1073300 | `3541241b205306e55e3a860861f29ac7ef6a068f50382772bef8b109f74aef57` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Blue_road_connection.png` | 1017989 | `d3d357154462e4662b7137aac3f69123c6622e88eacdaa58ba6feeef513dc46d` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Blue_rts.png` | 1209627 | `797091bd807241fdcbdc334825de12dd2ab365bb0321339d807a505b637163c0` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Blue_side.png` | 1072232 | `a701da13992fdcc9cf07faf86bd2f8bbd0ac9a4320d61167f95e08b8b72a2fee` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Blue_terrain_fusion.png` | 1219113 | `943e76e2b723877f8230349743eb75186a12d92d10ad5d9380bf0ee39ccfedf1` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Red_elevated.png` | 1171553 | `4f22fdc78db90cf7c40b9a1e8f014d8718f7b7b339871bcf0b6d1383400b9894` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Red_front.png` | 969481 | `f9dbc327b071ae95ab5e9de8825f95f04d0f02b6d53bbdbc35eee2f2a1590455` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Red_rts.png` | 1130066 | `8f71e291a948b56187f56737eade7af0b278a2330fe58b6fb94d020e57070916` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V14_Red_side.png` | 885580 | `56bd0ae058d0e4361d82be249ebb2054b1e8bc168521e1c8a7927c0e17d05035` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Blue_elevated.png` | 1120913 | `9c2fd174c251e9ecc4cfebf042f4e13c4282ec972b713a56769a86b3de6511ce` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Blue_front.png` | 945859 | `e9b181b1b6fcef25f36c19d296a4648ec75e936a9e2b154d42b5d44cd54c55ec` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Blue_rts.png` | 1032827 | `87f49a81d002d84ce4e03835e356023ee0bf29a3e69c3b61bf48ab8a35048f92` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Blue_side.png` | 1085577 | `0661652f803a4d339ca84858f62d97b46fb25e341eaf7eab04e938ffffacf2fe` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Red_elevated.png` | 1179185 | `53dac422e80b5b37b3bbfaf23297c9c2b1c2e17f7984ef28ab2d5b3667899193` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Red_front.png` | 966238 | `46c74a20f87bd108c71ad4650813b5fc26b5337ef7665aaf81c8377dd9c2954e` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Red_rts.png` | 1005824 | `ebde2ed92c1ba5f85e52f70a82b515fc56e8784c05c8243c61365303322dcd58` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15A_Red_side.png` | 838847 | `a54fb5ea3cc0f08d0043ea8f0092deaf19effdb55046436404b004df53ac044b` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Blue_elevated.png` | 1318630 | `6d635c6ac11fe808487b66d808725d51741451b9ead767ea40423c7fa6016563` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Blue_front.png` | 1014210 | `47c33bcfcf672346d0b6c75836bbc8a99bf429b7963135fec0ecf38ea79e7d5a` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Blue_rts.png` | 1338951 | `df176b921f0387512abfc5a966bfc8ab09db2efa35d05d60f153856381bbdf7d` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Blue_side.png` | 1165362 | `01cda6e6536df67c7fbededb9b02a44439f2729da009afb2daaff4fcc658f757` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Blue_terrain_fusion.png` | 1199321 | `7099769b88ec81e30616e6e1a6d73e158f68ed04bf9fb7db984dc82512d132a1` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Red_elevated.png` | 1198523 | `5225b8dd616a53f64ec3e47234b420e8c0cd6c611329a5c5097d159f4526cf15` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Red_front.png` | 1012367 | `1dd713f83276778da8a15cd7fb2cbf1b8817d3630228d6a79ad0a7010de2d158` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Red_rts.png` | 1139942 | `51bf43c798399469d5c28bff649358728468a3c7c46d595b603678e6b63469cd` | MATCH |
| `08_BATTLEFIELD_INTEGRATION/captures/BF_V15B_Red_side.png` | 861767 | `b3e3b5853b86763c304d2d4124606e7b53e710a4741e3746d58a75fcd686b1c0` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/texture_previews/Tex_ConcreteStain.png` | 302302 | `9e2b69b178cc413834b3d71120217b70ceb6a384a0ba63e385b8faf7a6380d47` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/texture_previews/Tex_P1GroundPBR_Base_V3.png` | 4866195 | `05d10abd03a818b6c237cb71d8a0c1bb28e116f5c2f0081db59ce0fa8808dba0` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/texture_previews/Tex_P1GroundPBR_Normal_V3.png` | 5746356 | `750e98662536a1063bbb26cfde488a40496508dfdb479ec10a6f2b3a951a69d5` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/texture_previews/Tex_PlazaSlabs.png` | 276426 | `4e6444999d62a7998fbfd3af5c07dd05ebbd5e18a000af91f78e4e258d7d4c16` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/texture_previews/Tex_RoadDirt_Normal.png` | 212658 | `a607d45f86e2b5389d175a3116dea3691ee875ff122ed020b23f7fa9983ee8e9` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/texture_previews/Tex_RoadDirt.png` | 362237 | `d68be0efcc738ffc4ca6d02ef936cfdc02980ac0cfdc7cce75285dae3e597852` | MATCH |
| `09_ENV_VISUAL_IMPROVEMENT/texture_previews/Tex_RoofTiles.png` | 373425 | `2f56277391490540ffed44444bafeb7b5b7837ab08f5b106c80c33361b4c27a4` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_AllThree_Blue_rts.png` | 1187273 | `212cb08be7fa16df1a4c9d374531316508957b963c12b06b86f9d9783e5dbd6b` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_BlueRed_battlefield_sameframe.png` | 1250687 | `a7d4f615ed5458ca758bed98fc7e53828acee345ec02b24182716e915312508a` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Blue_elevated.png` | 1254446 | `ec45341728dc8592b69f5eb06007fc10abe89b228cf29985901de8ee3ab60a9c` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Blue_front.png` | 1073300 | `3541241b205306e55e3a860861f29ac7ef6a068f50382772bef8b109f74aef57` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Blue_road_connection.png` | 1017989 | `d3d357154462e4662b7137aac3f69123c6622e88eacdaa58ba6feeef513dc46d` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Blue_rts.png` | 1209627 | `797091bd807241fdcbdc334825de12dd2ab365bb0321339d807a505b637163c0` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Blue_side.png` | 1072232 | `a701da13992fdcc9cf07faf86bd2f8bbd0ac9a4320d61167f95e08b8b72a2fee` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Blue_terrain_fusion.png` | 1219113 | `943e76e2b723877f8230349743eb75186a12d92d10ad5d9380bf0ee39ccfedf1` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Red_elevated.png` | 1171553 | `4f22fdc78db90cf7c40b9a1e8f014d8718f7b7b339871bcf0b6d1383400b9894` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Red_front.png` | 969481 | `f9dbc327b071ae95ab5e9de8825f95f04d0f02b6d53bbdbc35eee2f2a1590455` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Red_rts.png` | 1130066 | `8f71e291a948b56187f56737eade7af0b278a2330fe58b6fb94d020e57070916` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V14_Red_side.png` | 885580 | `56bd0ae058d0e4361d82be249ebb2054b1e8bc168521e1c8a7927c0e17d05035` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Blue_elevated.png` | 1120913 | `9c2fd174c251e9ecc4cfebf042f4e13c4282ec972b713a56769a86b3de6511ce` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Blue_front.png` | 945859 | `e9b181b1b6fcef25f36c19d296a4648ec75e936a9e2b154d42b5d44cd54c55ec` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Blue_rts.png` | 1032827 | `87f49a81d002d84ce4e03835e356023ee0bf29a3e69c3b61bf48ab8a35048f92` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Blue_side.png` | 1085577 | `0661652f803a4d339ca84858f62d97b46fb25e341eaf7eab04e938ffffacf2fe` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Red_elevated.png` | 1179185 | `53dac422e80b5b37b3bbfaf23297c9c2b1c2e17f7984ef28ab2d5b3667899193` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Red_front.png` | 966238 | `46c74a20f87bd108c71ad4650813b5fc26b5337ef7665aaf81c8377dd9c2954e` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Red_rts.png` | 1005824 | `ebde2ed92c1ba5f85e52f70a82b515fc56e8784c05c8243c61365303322dcd58` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15A_Red_side.png` | 838847 | `a54fb5ea3cc0f08d0043ea8f0092deaf19effdb55046436404b004df53ac044b` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Blue_elevated.png` | 1318630 | `6d635c6ac11fe808487b66d808725d51741451b9ead767ea40423c7fa6016563` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Blue_front.png` | 1014210 | `47c33bcfcf672346d0b6c75836bbc8a99bf429b7963135fec0ecf38ea79e7d5a` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Blue_rts.png` | 1338951 | `df176b921f0387512abfc5a966bfc8ab09db2efa35d05d60f153856381bbdf7d` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Blue_side.png` | 1165362 | `01cda6e6536df67c7fbededb9b02a44439f2729da009afb2daaff4fcc658f757` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Blue_terrain_fusion.png` | 1199321 | `7099769b88ec81e30616e6e1a6d73e158f68ed04bf9fb7db984dc82512d132a1` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Red_elevated.png` | 1198523 | `5225b8dd616a53f64ec3e47234b420e8c0cd6c611329a5c5097d159f4526cf15` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Red_front.png` | 1012367 | `1dd713f83276778da8a15cd7fb2cbf1b8817d3630228d6a79ad0a7010de2d158` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Red_rts.png` | 1139942 | `51bf43c798399469d5c28bff649358728468a3c7c46d595b603678e6b63469cd` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/BF_V15B_Red_side.png` | 861767 | `b3e3b5853b86763c304d2d4124606e7b53e710a4741e3746d58a75fcd686b1c0` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/PC_run_1280x720_battle.png` | 990594 | `7d14eaf47660f7af8f8e7dcb9c4a09a84d5c69fe92c623d7b1a066c64ae51ce7` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/PC_run_1280x720_settlement.png` | 974221 | `c1ed5731f050fba8fc8c606d84a615b18c95aa879e4c464b03f92d4b8e138e7b` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/PC_run_1280x720_tech_expanded.png` | 1028406 | `35627eb0130b24b5eb4a2c007f6fa103657e99fb3204fadafec1f37c92c4f89a` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/PC_run_1600x900_battle.png` | 1525460 | `4e3831c3c953c234decd4dbfc356f93c117589a9508a27cb0ae780fc28a370df` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/PC_run_1600x900_tech_expanded.png` | 1528105 | `107dcd17210ec6bddc1039d9a00c6e30616779dbd0c5ec50f6a07c8e74fc2a06` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V14_R3_BlueRed_same_frame.png` | 422466 | `b00f7a0a09b8163cdde23102bebc4ddcc55040734f79ec2e05c4520c1c927241` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V14_R3_elevated_Blue.png` | 364788 | `26c37275338d022aa2002d42107396734b0d97ec97b1f14bf6eb8104dc332cc1` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V14_R3_elevated_Red.png` | 365250 | `45579f5fd13bccfe0dd6243aa4e4b03d14f427ec03b380b1b603bd177ebc5b58` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V14_R3_front_Blue.png` | 301276 | `27004d5820658f0d5cda4cd3e6c5b0f33807a7ca30e66b02cacb4b2439cfa08c` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V14_R3_front_Red.png` | 302052 | `d782443532d5fbea5b97a59efee4a6ffdfc8972752a2c9ca6c2f8a6db9d1581a` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V14_R3_game_rts_Blue.png` | 366701 | `1ef8d72a4f65a732d252dcbe0d12d5d82e2552c9b2c2299798ea5a790af71deb` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V14_R3_side_Blue.png` | 200134 | `39d0469b911779efdc284a5dd12039adddfad4603ac738def168e09f01087249` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15A_R3_BlueRed_same_frame.png` | 423488 | `fdd02684d13b377982e6bd6026a49b22c03f37b48914608440715e6c2c169268` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15A_R3_elevated_Blue.png` | 346236 | `eee0e2f0f87aaf6f3589cd80642212906beb7db4cd4db0b3519ab655d019ceb9` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15A_R3_elevated_Red.png` | 346271 | `7b6947df1dd4959de1352accf6c09a5d12089f6ec477011bc2c2d2d4d2cf9854` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15A_R3_front_Blue.png` | 292849 | `850c091b1b34fafa711fcca9644c57bd71ade25c39ff88e8e6e38bfbb61fd0e5` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15A_R3_front_Red.png` | 294107 | `7a97807e937b60f5e93321b3cc991a2c1068e6877d10686b785e0255af6801c6` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15A_R3_game_rts_Blue.png` | 370931 | `89fad34977292b0796cd24654d5e637769cd4d8e9b8acead8dcdaab0f41114ad` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15A_R3_side_Blue.png` | 219321 | `8cbd7437ad69f484b9b4bd195e1664f2f075fabcd95d1ba0bb37e3b30bdf19f1` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15B_R3_BlueRed_same_frame.png` | 355241 | `eba125c726346a1c0c8d4a6126f3298f6450b839fd1e29b9dd41091dcc3ceee7` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15B_R3_elevated_Blue.png` | 284966 | `4e5849c4499ea9ebf0b84a58fe7332c2a236e22b2d2d3c579e3a339dccc05e5f` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15B_R3_elevated_Red.png` | 284134 | `9423941bdf07a5e82d6ed09f076cfd6b56176d6e6c730edd181c4ae3747bca91` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15B_R3_front_Blue.png` | 245058 | `21510512ec296669c6c80251802376a83fb0f0b0cc18230ce3f83b0cb50ec6cf` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15B_R3_front_Red.png` | 244012 | `2bd45283d240f20ab7ed85813bad5eef16e149df7acf59350724c9e60ac60d5b` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15B_R3_game_rts_Blue.png` | 311296 | `0b2aa4955bb1aeb3c6b6a03e94a23f946475f86a5431b9ffca0ed62834f4b41f` | MATCH |
| `10_WINDOWS_BUILD_RUN/captures/V15B_R3_side_Blue.png` | 144629 | `ca391c7ba41dfc7d079c15663fd1fbb0e2bed56e1d3e6d540da68db417c53059` | MATCH |
| `11_HUD_AND_FLOW/captures/PC_run_1280x720_battle.png` | 990594 | `7d14eaf47660f7af8f8e7dcb9c4a09a84d5c69fe92c623d7b1a066c64ae51ce7` | MATCH |
| `11_HUD_AND_FLOW/captures/PC_run_1280x720_settlement.png` | 974221 | `c1ed5731f050fba8fc8c606d84a615b18c95aa879e4c464b03f92d4b8e138e7b` | MATCH |
| `11_HUD_AND_FLOW/captures/PC_run_1280x720_tech_expanded.png` | 1028406 | `35627eb0130b24b5eb4a2c007f6fa103657e99fb3204fadafec1f37c92c4f89a` | MATCH |
| `11_HUD_AND_FLOW/captures/PC_run_1600x900_battle.png` | 1525460 | `4e3831c3c953c234decd4dbfc356f93c117589a9508a27cb0ae780fc28a370df` | MATCH |
| `11_HUD_AND_FLOW/captures/PC_run_1600x900_tech_expanded.png` | 1528105 | `107dcd17210ec6bddc1039d9a00c6e30616779dbd0c5ec50f6a07c8e74fc2a06` | MATCH |

## 5. 核验结论

- GitHub API 树核验 335/335 文件在线存在且字节数一致；
- 44 个核心入口文件匿名 raw 回读 SHA-256 44/44 一致；
- 117 张 PNG 截图匿名 raw 回读 SHA-256 117/117 一致；
- 所有材料可直接在线读取，未要求用户上传附件或搬运文件，未使用加密 ZIP 作为唯一交付；
- 正式工程 `E:\Game_AI_Agent\GreyRidgeGame` 保持本地提交、未 Push、未 Merge、未 Rebase。
