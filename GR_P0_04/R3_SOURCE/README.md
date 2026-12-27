# R3_SOURCE — GR-P0-04 R3 资产与代码源副本

本目录为公开审查镜像，复制本轮 R3 源资产/脚本/代码（未复制 132 张 PNG 原始贴图，以控制仓库体积；贴图逐文件 SHA-256 见 `../13_HASHES/R3_ASSET_SHA256SUMS.csv` 与各建筑 `asset_hashes.csv`，贴图本体在正式工程 `Assets/GreyRidge/Art/Textures/Buildings/R3/`）：

- `Assets/GreyRidge/Art/Resources/P1Buildings/R3/`：3 个 R3 FBX 与 `.meta`
- `Assets/GreyRidge/Art/Resources/P1Buildings/Materials/R3/`：36 个 URP Lit 材质与 `.meta`
- `Assets/GreyRidge/Art/Resources/P1Vfx/`：M_VfxSoftSmoke.mat、M_VfxFlameCore.mat 与 `.meta`
- `Assets/_Project/Scripts/Runtime/P1/`：7 个修改的运行时脚本
- `Assets/_Project/Scripts/Runtime/QA/GRP0_04Verify.cs`、`Assets/Editor/P0Verification/GreyRidgeP004Build.cs` 与 `.meta`
- `Assets/Tests/PlayMode/`：2 个更新后的建筑契约 PlayMode 测试
- `Tools/Blender/P0_04_R2/`：全部生成/优化脚本（`build_r2_buildings.py`、`gen_r2_textures.py`、`make_r2_unity_assets.py`、`gen_battlefield_textures.py`、`improve_ground.py`、`gen_roof_texture.py`）、3 个 `.blend`、模型/材质/贴图 manifest 与构建日志

`R3_SOURCE_SHA256SUMS.txt` 为上述副本的 SHA-256 清单；所有美术/技术结论等待 ChatGPT 独立审查。