# GR-DEV-01-ROUND6-ART-REWORK-08-STAGE23 — 植被补齐与 Player 回归调查 阶段报告

- 任务：`GR-DEV-01-ROUND6-ART-REWORK-08-STAGE23`（Stage 2.3）
- 执行主体：Doubao Work MainAgent（单一 MainAgent，无子智能体）
- 日期：2027-01-01（UTC+8）
- 开发工程：`E:\Game_AI_Agent\GreyRidgeGame_DEV01`，分支 `dev/gr-dev-01-production`
- 起点/终点提交：`0db24969e2e53b0cac0e3f21acc8c8f64a388002`（**本轮未产生任何代码改动**）
- 正式工程：`E:\Game_AI_Agent\GreyRidgeGame`，`wp/integrate-v035`，HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012`，工作区 37 行 —— 未改动。
- 未启动 Stage 3 / R7 / Android。

## 0. 最终状态

| # | 项目 | 状态 |
|---|---|---|
| 1 | 工程技术 | **PASS** |
| 2 | 自动化测试 | **PASS**（提交 0db2496 上 EditMode 399/399、PlayMode 74/74，见 Stage 2.2 证据 `TESTS/`；本轮未改代码故未重跑） |
| 3 | 真实 Player 回归 | **PARTIAL**：同一 0db2496 构建本轮复跑 2 次均 **13/13 allOk**，但 Stage 2.2 记录的同提交 2 次 12/13（`basic_combat_damage_observed`）；结果不稳定，根因未定位到代码层 |
| 4 | 树木美术 | **PARTIAL**（沿用 Stage 2.2 的 3 种针叶轮廓变体，本轮未改） |
| 5 | 灌木美术 | **FAIL**（三种立体灌木形态未制作） |
| 6 | 草簇美术 | **PARTIAL**（760 丛 P006 草丛，沿用 Stage 2.2；无专用近景证据） |
| 7 | 植被分区 | **FAIL**（未建立分区规则系统，仅沿用既有避让与禁树守卫） |
| 8 | 真实 Player 视觉验收 | **FAIL**（未新增专用机位，16 张清单未提供） |
| 9 | 性能 | **PARTIAL**（沿 Stage 2.2 数据；纹理内存 / GC Alloc 仍 BLOCKED） |
| 10 | 工程保护 | **PASS** |
| 11 | 公开证据 | 见 `PUBLISH_AND_READBACK.json` |
| 12 | Android | **BLOCKED** |

## 1. 启动核验

- 正式工程：`wp/integrate-v035` / `90dde4078dbe311ead4e6c92a214cd12d2270012` / `git status --short` 37 行 —— 与预期一致。
- DEV01：`dev/gr-dev-01-production` / `0db24969…` / 工作区干净；`git cat-file -t 0db2496` = commit。
- `git diff --stat 4effed3 0db2496`：仅 2 文件 —— `P1BattlefieldArt.cs`（+2/−1：`clumpTarget 420→760`）、`P1Round6Art.cs`（+25/−2：`GenConiferKits` 变体参数 + `BuildReworkForest` 变体分配）。

## 2. 第一优先级：`basic_combat_damage_observed` 回归调查

### 2.1 测试代码（`Assets/_Project/Scripts/Runtime/QA/GRDev01Round4Verify.cs` L211–248）

- 统计 `_mgr.Units` 中 `alive && team==0 && squadIndex==0` 的数量 → `blueSquad0`（`blueN`）。
- 找最近的 `team==1` 存活单位作为 `target`；`blueN>0 && target!=null` 时对每个蓝方 squad 0 单位调 `IssueOrder(Attack, target.pos)` 并置 `ordered=true`。
- 之后最多等 70 s，观察红方总血量下降 ≥0.5 即 `engaged`。

**结论：`blueSquad0=0 / ordered=False` 表示下达攻击令那一刻，蓝方没有任何 `squadIndex==0` 的存活单位**（不是脚本查找条件写错，也不是攻击令被拒）。脚本本身除读取与下达攻击令外，不触碰蓝方小队。

### 2.2 同提交复跑结果

| 轮次 | 构建 commit | 结果 | `COMBAT_ORDER` 行 |
|---|---|---|---|
| Stage 2.1（上轮） | 4effed3 | 13/13 | `blueSquad0=2 target=Red_S1_U3 dist=48.30 redTotalHp=414.09 ordered=True` |
| Stage 2.2 第 1 次 | 0db2496 | **12/13** | `blueSquad0=0 target=Red_S0_U0 dist=72.91 redTotalHp=664.88 ordered=False` |
| Stage 2.2 第 2 次 | 0db2496 | **12/13** | `blueSquad0=0 target=Red_S0_U0 dist=72.91 redTotalHp=621.46 ordered=False` |
| Stage 2.3 A/B run1（基线） | **4effed3** 重新构建 | 13/13 | `blueSquad0=2 target=Red_S1_U3 dist=47.68 redTotalHp=489.71 ordered=True` |
| Stage 2.3 A/B run2（基线） | **4effed3** 重新构建 | 13/13 | `blueSquad0=2 target=Red_S0_U1 dist=52.37 redTotalHp=460.00 ordered=True` |
| Stage 2.3 A/B run3 | **0db2496** 重新构建 | **13/13** | `blueSquad0=2 target=Red_P0_U0 dist=63.16 redTotalHp=400.00 ordered=True` |
| Stage 2.3 A/B run4 | **0db2496** 重新构建 | **13/13** | 与 run3 完全一致（`blueSquad0=2 target=Red_P0_U0 redTotalHp=400.00`） |

方法与条件：同一台机器（Windows / NVIDIA Quadro K4100M）、同一 `GRDev01Round6Build` 构建入口、同一 `GRDev01Round4Verify` 入口、同一 1920×1080 exclusive 全屏参数；用 `git checkout 4effed3…` → 构建 → 跑 2 次 → `git checkout dev/gr-dev-01-production` → 重新构建 0db2496 → 跑 2 次（过程见 `REGRESSION/`）。

### 2.3 结论与限定

1. **同一份 0db2496 构建可以 13/13 通过（本轮 2/2），同一份 4effed3 基线也会有不同数值（run1 与 run2 的 target / redTotalHp 不同）** → 测试结果存在运行间波动，**不是“0db2496 必然失败”的确定回归**。
2. 代码层排查：`P1BattlefieldArt` / `P1Round6Art` / `P1EnvArt` 中均无 `UnityEngine.Random` 调用；增量只改了 `clumpTarget`（System.Random(20261228) 驱动的纯视觉草丛循环）与 `GenConiferKits` 的树冠半径/抽层（System.Random(seed)）。玩法逻辑批量使用 `Random.InitState(TLogicSeed)`，视觉代码不消耗全局 RNG。草丛与树冠均无 Collider、不进 `clutterOccupied` 之外的玩法读取。
3. **根因未定位**：失败轮次中蓝方 squad 0 在 t≈60 s 前已全灭、红方总血量更高（664 / 621 vs 400–490），指向红方 AI 推进/交战的时序在部分运行里前移；具体触发条件（例如首轮冷启动/磁盘缓存/帧时抖动）**未能复现与证明**。
4. 依执行令：不修改断言、不改测试、不改玩法；该项标记 **PARTIAL / 根因 BLOCKED**，不作“已修复”宣称。

## 3. 其余优先级：未实施的如实清单

- **三种立体灌木**：未做（需新几何/材质与地图集成，本轮剩余预算不足）。
- **植被分区规则系统**：未做。
- **树木/草簇质量复核**：仅沿用 Stage 2.2 的 3 种针叶轮廓变体与 760 丛草簇；本轮的 Player 画面里可见三种轮廓并存，但未提供专用近景机位。
- **16 张专用 Player 机位**：未新增（仍为原 10 机位）。
- **纹理内存 / GC Alloc Release 采集**：本轮未找到新的 Release 采集途径，维持 **BLOCKED**（未填估算值）。

## 4. 工程保护

- 正式工程未写入；HEAD / 分支 / 37 行工作区未变。
- DEV01：A/B 过程中做过 `git checkout 4effed3…`（detached）再 `git checkout dev/gr-dev-01-production` 回到分支；结束时 `HEAD=0db2496…`、`git status` 0 行。
- 未 push / merge / rebase；未操作用户桌面/Chrome/键鼠；未创建子智能体；未要求上传附件。

## 5. 证据结构

`REPORT/STAGE23_REPORT.md`、`REGRESSION/`（4 次 verify 的 json、player.log、构建日志）、`PLAYER_VERIFY/`（Stage 2.2 的两次失败记录）、`PERF/`（Stage 2.2 数据）、`TESTS/`（0db2496 的 EditMode/PlayMode）、`PROTECTION/formal_protection.json`、`GIT/`、`MANIFEST.json`、`sha256sums.txt`。
