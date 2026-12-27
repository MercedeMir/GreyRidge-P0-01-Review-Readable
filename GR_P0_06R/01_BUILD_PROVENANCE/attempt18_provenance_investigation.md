# GR-P0-06 Build attempt18 构建来源调查报告

- 调查时间：2026-12-28 (UTC+8)
- 对象：`E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE\builds\PC\attempt18\GreyRidgeFrontline_P0_05_Win64.exe`
- 结论：**PROVENANCE_UNVERIFIED（来源无法完整证明）**。旧构建记录存在明确的版本标识冲突；运行时行为与 P0-06 最终改动一致，但构建当时未采集源码文件清单与工作区哈希，无法建立“源码字节 → 构建输入 → EXE”的完整可复核证据链。按要求不强行解释为 PASS，另建 GR-P0-06R Release Candidate。

## 1. 记录冲突（原始证据）

`attempt18_pc-build-record.json` 记录：

| 字段 | 旧 attempt18 记录值 |
|---|---|
| task | `GR-P0-05` |
| attempt | `attempt18` |
| builtAtUtc | `2026-12-27T16:46:50.9842553Z` |
| outputPath | `E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE\builds\PC\attempt18\GreyRidgeFrontline_P0_05_Win64.exe` |
| defines | `GR_P0_05_VERIFY` |
| bundleVersion | `0.44-p0-05-pc-verify` |
| gitHead | `ce35eaa613d85ef019d8a85305966d6777031cde` |
| result | `Succeeded`（errors=0, warnings=24） |
| bytes / sha256 | 575,488 / `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab` |

而 GR-P0-06 主提交 `00e826737cfec46dcc0f3338a44d0db4d67182f1` 的提交时间为 `2026-12-28T00:57:29+08:00`（即 `2026-12-27T16:57:29Z`），比 attempt18 构建时间晚约 10 分 38 秒。

## 2. 逐项调查结论

1. **Build attempt18 实际使用的源代码是否包含 P0-06 最终修改？**
   运行时证据表明包含 P0-06 行为：`p006_attempt6/player.log` 出现 `GROUND_DRESSED terrain=smoothP006_1m_plateaus_craterVisual ... terrainShadow=On_PC groundTex=Tex_P1GroundPBR_Base_V5`、`P006_DRESSING slopeRocks=45 ...`、`P006_SETTLEMENT houses=8 ...`。但因构建时无源码哈希清单，无法字节级证明与 `00e8267` 完全一致。
2. **构建时工作区是否存在未提交的 P0-06 修改？**
   是。构建时间早于 P0-06 主提交，且构建记录仍为 GR-P0-05 元数据；这符合“工作区已含 P0-06 修改、`.git/HEAD` 仍指向 `ce35eaa`”的情形。
3. **构建脚本是否从固定基线 SHA 读取 Git HEAD，却从工作区读取实际源码？**
   是。`Assets/Editor/P0Verification/GreyRidgeP005Build.cs`（提交 `00e8267` 版本）中 `gitHead = TryGitHead(root)` 只读取 `.git/HEAD`（或 ref 文件），不读取工作区状态/文件哈希；`task = "GR-P0-05"`、`EvidenceBuildsRoot = ...\P0_05_EVIDENCE\builds`、`bundleVersion = "0.44-p0-05-pc-verify"`、define `GR_P0_05_VERIFY` 均为硬编码。Unity 构建则编译当时工作区中的实际源码。
4. **Build attempt18 实际输出路径、大小、SHA-256**：
   `...\P0_05_EVIDENCE\builds\PC\attempt18\GreyRidgeFrontline_P0_05_Win64.exe`；575,488 bytes；SHA-256 `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab`；构建日志 `PC_BUILD_REPORT result=Succeeded errors=0 warnings=24`，总产物 546,629,638 bytes。
5. **p006_attempt6 实际启动的 EXE 路径与 SHA-256**：
   由 `p006_attempt6/command.txt` 确认启动同一路径 `...\attempt18\GreyRidgeFrontline_P0_05_Win64.exe`；现场复算 SHA-256 同为 `729e4487...3ab`，bytes=575,488，EXE mtime `2026-12-27T16:46:04.4553599Z`。
6. **两者 SHA-256 是否一致**：**完全一致**（`exeShaMatch=true`）。
7. **P1CombatVfx.cs SoftSmoke Shader 修复是否包含在最终 EXE 中？**
   运行时行为与修复一致：`p006_attempt6/captures/PERF_combat_effects.png` 已无黑方片，说明 Player 中使用了打包的 `GreyRidge/VFX/SoftSmoke` 透明路径；但缺少构建时源码哈希清单，无法做字节级证明，仅列为行为级证据。
8. **P0-06 V5 地表、地形投影、道路、弹坑、聚落修改是否包含在最终 EXE 中？**
   运行时日志证明 V5 地表、PC 地形投影（`terrainShadow=On_PC`）、弹坑浅碗地形（`craterVisual`）和聚落附加（`P006_SETTLEMENT houses=8 pathSegments=40 ... addedBoxes=106`）均生效；道路波浪路缘等仅可由 P0-06 实拍与代码路径间接佐证，缺少构建时源清单。`p006_attempt6/captures/verify.json` 记录 `task=GR-P0-06`、`runtimeChecksOk=true`、`ok=true`、`renderCaptureOk=121`、`screenCaptureOk=9`。

## 3. 为何仍判定 PROVENANCE_UNVERIFIED

虽然 3 个可观察证据（构建时间早于提交、旧构建记录硬编码 GR-P0-05/读取 `.git/HEAD`、运行时出现 P0-06 特征）强烈支持 attempt18 使用的是 P0-06 工作区源码，但当时没有在构建前记录：

- `git status --porcelain` 与工作区文件哈希；
- P0-06 代码文件与 V5 贴图的 SHA-256；
- 构建输入清单与这些哈希的绑定。

因此无法证明“最终 EXE 与 `00e8267` 提交的源文件逐字节一致”，只能按令标记 **PROVENANCE_UNVERIFIED**，不作为正式 Release Candidate。旧记录与旧日志原样保留、未覆盖。

## 4. 处置

- 不修改旧 attempt18 记录、不伪造 Git HEAD、不复制旧截图。
- 在 `Docs/Evidence/GR_P0_06R/build/` 下新建独立 Release Candidate（task=`GR-P0-06R`，bundleVersion=`0.44-p0-06r-pc-verify`，独立 EXE 名，独立输出目录）。
- 构建前记录 Git HEAD/branch/status、P0-06 代码与 V5 资源 SHA-256、8 个保护文件起始哈希、用户既有未提交文件快照与 Unity 进程状态，并写入 `source_manifest.json`、`source_sha256.csv`。

## 5. 原始证据附件（本目录）

- `attempt18_pc-build-record.json`
- `attempt18_build_log_excerpt.txt`
- `p006_attempt6_command.txt`
- `p006_attempt6_verify_summary.json`
- `p006_attempt6_player_log_excerpt.txt`
- `provenance_verification.json`