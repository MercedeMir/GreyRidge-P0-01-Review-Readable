# GR-P0-06R — FINAL BUILD PROVENANCE RECONCILIATION & RELEASE CANDIDATE VERIFICATION

## 0. 执行身份

唯一执行主体：Doubao MainAgent。

不创建、不调用、不委派任何子智能体。

本轮不是新一轮美术制作，不是 P1 开发，不允许借机扩大项目范围。

本轮唯一目标：

1. 解决 GR-P0-06 最终构建记录与实际源码版本之间的冲突。
2. 修复提交记录中的占位符。
3. 建立可以独立复核的源代码、构建输入、最终 EXE、运行验证之间的完整证据链。
4. 在保护文件恢复机制下重新生成正式标记为 GR-P0-06 的 Release Candidate。
5. 对已经完成的美术资产进行只读冻结，不再随意返工。

## 1. 正式工程基线

工程：
E:\Game_AI_Agent\GreyRidgeGame

分支：
wp/integrate-v035

进入基线：
ce35eaa613d85ef019d8a85305966d6777031cde

GR-P0-06 主提交：
00e826737cfec46dcc0f3338a44d0db4d67182f1

GR-P0-06 证据补提交：
0852206b40fb1290e94feaac8a93d19c9c6753ef

GR-P0-06 匿名回读提交：
82fcdb76fe2c72fe5705d3192e1d03003b8cc01e

以上提交必须先实际核验存在性、父子关系、分支和文件范围。不得只复制本指令中的字符串作为证明。

## 2. 绝对禁止事项

1. 不 Push。
2. 不 Merge。
3. 不 Rebase。
4. 不启动 P1。
5. 不创建子智能体。
6. 不重建 V14/V15A/V15B。
7. 不修改 R4 模型、材质、FBX。
8. 不重新设计 V5 地表。
9. 不删除 R2/R3/R4 或旧版资产。
10. 不清空 Library、DataStore 或 Assets。
11. 不修改 8 个保护文件的最终内容。
12. 不覆盖用户原有未提交修改。
13. 不使用 git add -A 或 git add .。
14. 不要求用户上传附件、ZIP、日志或图片。

所有 Unity 自动化继续通过 WMI Win32_Process.Create 隔离启动。

## 3. 任务 A：最终构建来源调查

调查并解释：

当前公开证据：
GR_P0_06/10_WINDOWS_BUILD_RUN/build_attempt18/pc-build-record.json

其中存在以下字段：

- task = GR-P0-05
- outputPath 指向 P0_05_EVIDENCE
- defines = GR_P0_05_VERIFY
- bundleVersion = 0.44-p0-05-pc-verify
- gitHead = ce35eaa613d85ef019d8a85305966d6777031cde

但 GR-P0-06 Closeout 声称该构建包含 P0-06 全部最终脚本。

必须查明：

1. Build attempt18 实际使用的源代码是否包含 P0-06 最终修改。
2. 构建时工作区是否存在未提交的 P0-06 修改。
3. 构建脚本是否从固定基线 SHA 读取 Git HEAD，却从工作区读取实际源码。
4. Build attempt18 的实际输出路径、文件大小和 SHA-256。
5. p006_attempt6 实际启动的 EXE 路径、EXE SHA-256。
6. 两者 SHA-256 是否完全一致。
7. P1CombatVfx.cs 的 SoftSmoke Shader 修复是否确实包含在最终 EXE 中。
8. P0-06 V5 地表、地形投影、道路、弹坑、聚落修改是否确实包含在最终 EXE 中。

不能只依据报告自述。

必须结合：
- 构建日志。
- Player 日志。
- 源代码文件哈希。
- Git 工作区状态。
- 构建产物 SHA-256。
- 实跑 EXE SHA-256。
- 运行时日志。

如无法证明旧 attempt18 来源，必须明确将其标记为 PROVENANCE_UNVERIFIED，不得强行解释为 PASS。

## 4. 任务 B：正式 GR-P0-06 Release Candidate 重建

如果旧 attempt18 的构建来源无法得到完整证明：

创建新的独立构建目录：

Docs/Evidence/GR_P0_06R/build/

不得覆盖旧 attempt18 和旧 p006_attempt6 证据。

新的构建必须明确使用：

- GR-P0-06 最终源代码。
- 当前正式分支实际 HEAD。
- 明确记录的工作区状态。
- 明确记录的源文件 SHA-256。
- 独立的 GR-P0-06R 验证配置。
- 独立的 P0-06R bundleVersion。
- 独立的 EXE 输出目录。

构建前必须记录：

1. Git HEAD。
2. Git branch。
3. Git status。
4. 本轮 P0-06 代码文件 SHA-256。
5. V5 地表资源 SHA-256。
6. 8 个保护文件起始哈希。
7. 用户既有未提交文件快照。
8. Unity 进程状态。

构建必须由包含所有最终代码修改的工程状态生成。

构建记录不得继续错误标记为 GR-P0-05。

构建后记录：

- task = GR-P0-06R。
- 正式分支。
- 源码 HEAD。
- 源码工作区状态。
- 验证配置。
- bundleVersion。
- Unity 版本。
- EXE 完整路径。
- EXE 字节数。
- EXE SHA-256。
- 完整构建产物总大小。
- Build 结果。
- errors。
- warnings。
- 构建耗时。

如果使用工作区脏状态构建，必须明确列出构建时的脏文件和哈希，不能把 Git HEAD 冒充为实际完整源码版本。

## 5. 任务 C：最终 Release Candidate 实跑

必须实际启动新生成的 GR-P0-06R EXE。

实跑后：

1. 对实际启动 EXE 计算 SHA-256。
2. 与 Build 记录中的 SHA-256 比对。
3. 两者必须完全一致。
4. 运行时确认 V5 地表加载。
5. 运行时确认 PC 地形投影。
6. 运行时确认 V14/V15A/V15B R4 六座建筑加载。
7. 运行时确认 R4 材质槽和贴图无 fallback。
8. 确认弹坑和烧痕无黑色方片。
9. 确认 HUD、科技面板和结算。
10. 确认 1280×720。
11. 确认 1600×900。
12. 运行结束后 Player 进程归零。

必须保留：
- verify.json
- verify.log
- Player 完整日志
- 运行截图
- 进程清理记录
- EXE SHA-256
- 运行时资源核验结果

不得用旧 p006_attempt6 的截图冒充新 Release Candidate 实跑证据。

## 6. 任务 D：测试回归

如果本轮仅修复证据脚本和构建元数据，且不修改运行时代码：

仍必须至少完成：
- CompileCheck。
- EditMode 全量。
- P0 专项 PlayMode。
- 全量 PlayMode。
- 新 Windows Build。
- 新 Windows 实跑。

如果修改任何运行时代码：

必须重新执行全部测试。

不得删测试、跳过测试、修改测试断言以制造通过。

旧失败记录全部保留。

## 7. 任务 E：Git 记录纠错

修复：

GR_P0_06/12_GIT_PROTECTION/commit_info.md

不得保留：

$h

必须准确记录：

- 主提交 SHA。
- 证据补提交 SHA。
- 匿名回读提交 SHA。
- 每个提交的父提交。
- 提交时间。
- 文件数量。
- 变更路径。
- 正式工程分支。
- 当前 HEAD。
- 未提交工作区状态。

核验三个提交是否确实属于同一条本地提交链。

如果某个 SHA 不存在或父子关系不符，必须如实记录，不得编造。

不得重写历史提交。

不得 Push。

## 8. 任务 F：保护文件与用户修改

必须保持 8 个保护文件最终内容不变：

- PC_RPAsset。
- Mobile_RPAsset。
- UniversalRenderPipelineGlobalSettings。
- ProjectSettings.asset。
- EditorBuildSettings.asset。
- version-counter.json。
- 00_MainMenu.unity。
- 01_GreyboxBattle.unity。

逐项验证起始与最终 SHA-256。

必须保留：
- README.md。
- PC_RPAsset 原有用户修改。
- Mobile_RPAsset 原有用户修改。
- 历史未跟踪目录和文件。
- P0-02、VISUAL14E、R2/R3 等历史工作区内容。

禁止混入本轮提交。

不得执行清理未跟踪文件的命令。

## 9. 任务 G：性能结果归档

保留 P0-06 已有真实 PC 性能采样。

明确注明测试硬件：

Quadro K4100M / i7-4800MQ / 1280×720 / VSync Off。

不得把该结果推导成所有 PC 配置的性能保证。

不得声称 Android 性能通过。

Batches 继续保持 NA/null，不得估算伪造。

如果新构建的性能与 P0-06 数据明显不同，必须解释差异。

## 10. 任务 H：证据发布

本地目录：

Docs/Evidence/GR_P0_06R/

公开仓库：

MercedeMir/GreyRidge-P0-01-Review-Readable

新增目录：

GR_P0_06R/

必须发布：

- REVIEW_ACCESS_INDEX.md
- GR_P0_06R_CLOSEOUT_REPORT.md
- build_record.json
- build.log
- source_manifest.json
- source_sha256.csv
- build_exe_sha256.txt
- runtime_exe_sha256.txt
- verify.json
- verify.log
- Player 日志
- 测试 XML
- Git 提交关系记录
- 保护文件哈希
- 进程清理记录
- 匿名回读 JSON
- SHA-256 总清单

所有证据必须公开可读。

不要求用户上传任何附件。

匿名回读必须明确区分：
- 仓库文件树总数。
- GR-P0-06R 新增文件数。
- 核心文件数量。
- PNG 数量。
- HTTP 下载成功数。
- SHA-256 匹配数。

不得把不同统计口径混为一个比例。

## 11. 美术资产冻结

本轮不再修改：

- V14 ArmorFactory R4。
- V15A ArtilleryFactory R4。
- V15B ResearchCenter R4。
- V5 Ground。
- 地形主体。
- 道路主体。
- 民房 A/B/C。
- 现有植被和弹坑系统。

除非发现严重技术缺陷，否则只读冻结。

本轮不是美术返工任务，不得擅自新增模型和装饰资产。

ChatGPT 尚未签署最终美术 PASS，必须保留这一状态。

## 12. 最终停止条件

完成后：

1. 新 Release Candidate 构建成功。
2. 新 Release Candidate 实跑成功。
3. EXE Build SHA 与 Runtime SHA 一致。
4. 构建来源和工作区状态可复核。
5. 测试回归通过。
6. 8/8 保护文件 MATCH。
7. 用户既有修改未被覆盖。
8. Git 提交关系准确。
9. 公开证据完成匿名回读。
10. Unity/Player 残留进程为 0。
11. 不 Push/Merge/Rebase。
12. 不启动 P1。
13. 不自行签署美术 PASS。
14. 不自行签署 GR-P0 最终 PASS。

提交 GR-P0-06R Closeout 和公开审查入口后立即停止，等待 ChatGPT 独立审查。

## 13. 执行原则

本轮不是再做一轮无限返工。

GR-P0-06 已完成的美术工作必须保留。

唯一重点是把最终源码、最终构建、最终运行和公开证据锁定在同一个可验证版本上。

如果旧构建来源无法证明，就诚实标记旧记录并生成新的 Release Candidate。

绝不通过修改报告文字、伪造 Git HEAD、复制旧截图或覆盖旧日志来制造 PASS。