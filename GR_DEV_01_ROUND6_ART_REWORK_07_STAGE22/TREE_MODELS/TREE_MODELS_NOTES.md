# TREE MODELS（树木模型）

- 代码位置：`Assets/_Project/Scripts/Runtime/P1/P1Round6Art.cs` → `GenConiferKits(..., int variant = 0)`、`BuildReworkForest`。
- 变体：
  - 0 不规则云杉：`rad *= 0.72 + 0.56*|sin(1.73w + 0.7*seed)|`，随机抽层 ~11%。
  - 1 伞冠松：跳过 t<0.42 全部轮生枝（下部裸干）；上部 `rad = (0.30 + 2.70*sin(lerp(0.14,0.93,ct)*π)) * scale * (0.78 + 0.40*|sin(1.31w+0.7seed)|)`；抽层 ~22%；整体缩放 ×0.93。
  - 2 宽冠残顶冷杉：`rad *= 1.10 + 0.32*sin(0.93w + 0.4seed) + 0.18*sin(2.1w + seed)`，t>0.78 后收窄到 0.30 倍。
- 分配：`variant = (i*7+3) % 3`（i 为林带布局索引），阔叶树沿用 `i%5==4 || i%13==7`。
- 实测：`TREES_REWORK trees=83 renderers=5 tris=351060`（上一轮 443,278）。
- 仍为合并批次共享 5 材质（Bark / Leaf / LeafB / Needle / NeedleB），无逐树材质实例。
