# GR-DEV-01 ROUND 2 — A7 旧场景橙色体块调查

## 现象

Round1 PlayMode 截图（如 `out/ingame_pc/02_armor_factory_closeup.png`、`out/round2_diag/diag_shot03.png`）中，R5 装甲工厂右侧出现橙色平顶体块。

## 调查结果

| 问题 | 结论 |
|---|---|
| GameObject / Prefab 来源 | 既有基地入口环境资产（`P1EnvArt` 生成的旧聚落杂物）：蓝方红侧锈色集装箱 `container_rust_blue`（世界坐标约 x=44.4, z=63.2，半尺寸 1.25×2.6）、铁箱 `container_iron_blue`（x=41.5, z=63.6）；红方对应 `container_iron_red` / `container_rust_red`（x≈78.5 / 75.6, z≈63.6 / 63.2）。橙色平顶即为锈色集装箱顶面。 |
| 是否属于原有聚落棚屋 | 是既有基地入口杂物/集装箱组，非 R5 模型的一部分，也非 P1 新资产。 |
| 与 P1ProdCapture 固定摆放位置的关系 | Round1 旧捕获脚本硬编码把蓝方装甲工厂放在 `(40, 64)`，与 `container_rust_blue`（x=44.4±1.25, z=63.2±2.6 → x≈43.15..45.65, z≈60.6..65.8）发生重叠；旧脚本未做占位校验。红方装甲工厂也存在与红方入口集装箱重叠的风险。 |
| 真实正常对局是否发生重叠 | 修复前：`P1Base.CheckPlaceFor` 只检查道路走廊/其他建筑/资源点，不检查旧环境杂物，因此玩家在基地入口空地放下建筑时**真实对局也会重叠**（不仅是测试摆放问题）。修复后：真实放置被拒绝并给出 `overlaps_env_prop` 原因。 |

## 修复（运行时通用规则，不是只改截图机位）

1. `Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs`
   - 新增 14 个基地入口杂物的 OBB 障碍注册（蓝方 7、红方 7：沙袋×2、集装箱×2、木箱×2、发电机×1），含中心与半尺寸（见 `out/round2_play/round2_capture_play.json` → `env_obstacles`）。
   - 新增 `IsBasePropBlocked(x, z, halfExtent)`：SAT（分离轴）OBB 相交查询。
2. `Assets/_Project/Scripts/Runtime/P1/P1Base.cs` → `P1Base.CheckPlaceFor`
   - 在 `road_corridor` 检查之后调用 `P1EnvArt.IsBasePropBlocked(p.x, p.z, P1BaseRules.Footprint)`，命中返回失败原因 `overlaps_env_prop`。
   - 旧环境网格**未删除、未隐藏、未移动**；完整保留原有聚落资产。
3. 旧固定捕获点验证（`old_capture_spots_check`）：
   - `(40, 64)` → valid=false, `overlaps_env_prop`
   - `(46, 68)` → valid=false, `overlaps_env_prop`
   - `(36, 70)` → valid=false, `overlaps_Blue_ArmorFactory`
4. 合法新落点（真实放置状态=2 已建成）：
   - 蓝方装甲工厂 `(34.75, 65.5)`；炮兵工厂 `(48, 58)`；研究中心 `(25.87, 52.86)`；红方装甲工厂由 AI 自动落地 `(93.1423, 64.1284)`（AI  barracks z 常量 `AiRedBarracksZ` 从 58.0 调至 58.7，避开红方入口沙袋 OBB）。
5. `P1ProdCapture.cs` 与 3 个 PlayMode 测试中的旧硬编码点 `(40,64)`/`(46,68)` 同步改为新合法点，并新增断言旧点被拒。

## 证据

- PlayMode 13 张真实截图（`out/round2_play/`）：`01_playmode_r51_blue_cluster_overview.png`、`02..08` 近景、`12_playmode_r51_tank_scale_comparison.png` 等均无橙块与建筑穿插。
- `out/round2_play/round2_capture_play.json`：`env_obstacles`、`old_capture_spots_check`、`placed`。
- PlayMode 全量 71/71 通过（包含 7 项因旧落点失效而修复的测试）。