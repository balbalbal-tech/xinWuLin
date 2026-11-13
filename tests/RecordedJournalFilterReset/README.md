# NEW 任务记录本：一步清除本地筛选

在当前、可见且拥有键盘焦点的任务记录本中，Ctrl+Backspace 一步返回“全部记录”。Tooltip 说明该操作。原三档按钮循环、记录概览、选择回退、已确认正文及权限不变；不刷新服务器，不导航、不接取/提交/领取。

只改一个 View 文件的两处：tooltip 与 _UnhandledKeyInput 前置组合键分支。只接受按下、非 echo、Ctrl 单修饰的 Backspace。无已确认快照、pending、失效 owner、关闭、隐藏/排队控件、外部面板焦点不消费。已在“全部”时仍消费有效快捷键，但不重建行。既有翻页方法主体逐字保留。

## 实际证据与边界

- 6 组受控检查，整份 before/candidate View，真实 Filter/Presentation/Selection/State/Protocol，显式 managed UI facade。10 源、163 BCL；compile/run 均 0，1.432s。真实处理方法被调用，但未模拟 native 输入路由。
- 独立 fixed 48bd3320 + 唯一 View 候选 API-only 编译：1844 known、1538 Client/component + 1 wrapper、167 refs；41.343s，2480 生成文件，12 既有 info、0 warning/error。真实 Godot _UnhandledKeyInput 桥及 ScriptPath 已核。未加载输出 DLL。
- 受控执行基准仍是 11a72723；API 基准是已包含 NPC27、Cancel29、Observed39 的 48bd。准备发布时官方 3690137f3046217743f41dee036fbed4881bd692 的 View before 相同，但后续地图、容量、SkillSync 五源不在固定 API 图内。不是当前 main 综合编译。
- 未运行 native/Godot/Main/网络/资源构造/任务结算，没有原版等价承诺。旧 89156 仍 UNKNOWN_AFTER_ENVIRONMENT_LOSS。只保留 runner 同窗 process-group closure，不宣称旧 flock/PID-start/RSS 证明。

## 读取和复现准备

`python3 -B tests/RecordedJournalFilterReset/verify_evidence.py --repo-root . --self-test`

只读核对已保存源码/日志/记录；不执行 C#，不重算未附带的 DLL/PDB，API 完整 known 图和 SDK 不复制进仓库。仅无 repo-root 的模式校验本包冻结的历史 fixture；指定 repo-root 则还要求匹配生产身份。

`python3 -B tests/RecordedJournalFilterReset/prepare.py --sdk /path/to/dotnet-8.0.428 --out /fresh/output`

只生成隔离 env、RSP、runtimeconfig 和命令文本。使用固定 SDK/163 refs 哈希；不下载、不启动进程。实际运行仍需独立超时/8MiB 日志与进程组监督。该 portable recipe 仅做准备自检，未重新执行；换路径不保证相同二进制哈希。它只准备受控 10 源，不重建整图 API。

## 旧测试兼容

旧 RecordedJournalCombined14 reader 在 matched before 只读通过，在 Reset overlay 因生产 View SHA 不同而拒绝。此拒绝保留，不能称当前 checkout 的旧命令通过。仅追加其 README 历史匹配说明；不修改 reader/预期/旧 fixture 或日志。AwaitingFilter 已有历史身份说明。旧 filter60/progress74/MainNotice 是执行时快照，不是本次重跑。旧 native harness 的 Tab/Enter/翻页序列未包含新 Ctrl+Backspace，输入序列与原翻页主体不变，但 native 未执行。所审目录未见可执行的统一 aggregate；未运行全仓库/native aggregate。

RECORDED.json 分列原日志 hash 与路径投影 hash；API 日志仅用 source/ 替换原统一源码根。生成桥记录保留原完整文件 hash 和精确片段；完整库存留原实际证据。此 reader 不把声明的原 binary/完整库存 hash 当作重新检验。
