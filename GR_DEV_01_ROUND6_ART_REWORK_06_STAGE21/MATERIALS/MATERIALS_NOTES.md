# MATERIALS（地表 / 道路掩码）

- `GRGroundV9.shader`：`GreyRidge/GroundV9`，URP HLSL。世界空间噪声扭曲 + 双尺度混合的六层地貌地表；位于 `Assets/GreyRidge/Art/Resources/P1Battlefield/`，Player 内用 `Resources.Load<Shader>("P1Battlefield/GRGroundV9")` 加载（与项目既有 `EnvWater` 相同方式；此前 V8.1 用 `Shader.Find` 被构建裁剪，从未在 Player 生效）。
- `Tex_R7_GroundMask.png`（1024x768 RGBA，x∈[-60,180] z∈[-52,132] 世界 1:1）：R 路肩尘化晕（半宽外 0→3.2m，噪声外缘）/ G 路侧沟渠湿泥线（半宽+0.55~1.75m，噪声断续，路口、广场 12m、基地 12.5m 内断开）/ B 焦土（4 处废墟椭圆 + 10 处弹坑 2.5r）/ A 林下落叶（可玩区矩形外 0→7m）。
- `Tex_R7_ZoneMask.png`：R 院落压实 / G 潮湿泥地 / B 自然裸土 / A 枯草。
- `Tex_R7_Noise.png`（512 可平铺）：R/G/B 三级 fbm + A 细胞团块。
- `Tex_R7_DryGrass_Color.jpg` / `Tex_R7_Litter_Color.jpg`：自合成 512 颜色贴图。
- 掩码为 gamma 编码（v^(1/2.2)）存储，使 sRGB 采样解码后近似还原目标线性权重。
- 全部由 `round6_art_rework06_stage21_bake_ground.py` 生成，种子固定，可复现。
