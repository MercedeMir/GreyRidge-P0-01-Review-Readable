# GR-DEV-01 ROUND 3 — A6 邻近大型灰色/橙褐色块来源与处理

## 结论

Round 1/Round 2 截图中 V14 装甲工厂附近出现的“大型灰色、橙褐色块状几何体”，**不是** V14 模型的一部分，也**不是**独立 Prefab 资产，而是既有基地入口环境杂物在运行时由 `P1EnvArt` 程序化生成的两个无贴图平色集装箱占位网格（蓝/红各 2 个，共 4 个）：`container_iron_*`（旧材质 `envIron`，灰调）与 `container_rust_*`（旧材质 `envRust`，橙褐调）。

## 逐项识别

| 对象名 | 资源路径 / Prefab 来源 | 场景位置与朝向（运行时世界坐标） | 功能用途 | 是否旧占位 | 遮挡/重叠 |
|---|---|---|---|---|---|
| `container_iron_blue` | 无 Prefab；`Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs` → `BuildBaseProps → BuildBase → BuildDetailedContainer`（Round2 前为 `geos[iIron].Box(...)`） | 中心 (41.5, 63.6)，yaw 90°，尺寸 2.5×2.55×5.2（OBB 半尺寸 1.25×2.6） | 蓝方基地入口集装箱 | 是（平色盒体占位网格，无贴图） | 属基地入口杂物；Round 2 已查明旧固定位 (40,64) 与之重叠，`CheckPlaceFor` 返回 `overlaps_env_prop` |
| `container_rust_blue` | 同上（`geos[iRust].Box(...)`） | 中心 (44.4, 63.2)，yaw 84°，2.5×2.55×5.2 | 蓝方基地入口集装箱（Round2 橙褐色块即其平色锈色表面） | 是 | 同上；旧固定位 (46,68) 亦被拒 |
| `container_iron_red` | 同上（`BuildBase(88,58,-1,...)` 对称生成） | 中心 (78.5, 63.6)，yaw -90°（对称），2.5×2.55×5.2 | 红方基地入口集装箱 | 是 | 红方入口障碍；红方 AI 建筑已避开入口沙袋/集装箱 OBB 落点 |
| `container_rust_red` | 同上 | 中心 (75.6, 63.2)，yaw -84°，2.5×2.55×5.2 | 红方基地入口集装箱 | 是 | 同上 |

- 位置/半尺寸/名称与 Round 2 的 `round2_capture_play.json → env_obstacles` 完全一致。
- 它们是**正式战场已有环境道具**（不是未知对象、不需要简单隐藏或删除），因此保留障碍注册、位置、朝向、体量与对象名；历史版本由隔离分支 git 历史保留。

## Round 3 处理方案

- 修改 `Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs`：
  - 新增 `ContainerPart` 与 `BuildDetailedContainer`，把 4 个平色盒体替换为结构化波纹钢板集装箱（每箱约 87 个盒段，含内缩主体壳、四角柱、上下纵梁、波纹侧板肋、封闭端波纹、双开门扇/门缝、4 根锁杆与把手、铰链、顶横筋、角件、叉车槽；结构框与主体壳分离，利用真实几何阴影线而非噪点贴图）。
  - 材质由 `envIron/envRust` 改为低饱和军绿 `envContainerOlive (0.285,0.315,0.295)`、氧化红褐 `envContainerOxide (0.405,0.285,0.225)`，新增深色钢框 `envContainerSteel (0.155,0.175,0.185)`；不再使用高饱和橙褐色。
  - `AddBaseObstacle(... "container_iron_*"/"container_rust_*")` 参数未改；`IsBasePropBlocked`/`CheckPlaceFor` 的 `overlaps_env_prop` 规则未改；原始平色盒代码/旧版本保留在 git 历史中。
- 验证：`playmode/01_playmode_r51_blue_cluster_overview.png`、`02_playmode_r51_armor_rts_standard.png`、`06_playmode_r51_annex_right_closeup.png`、`09_playmode_r51_blue_red_comparison.png` 可见入口处橄榄/氧化红集装箱；原大型灰/橙块不再出现；`old_capture_spots_check` 仍拒绝旧点。
