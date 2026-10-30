# 默认模式原任务追踪 HUD 接线候选

## 范围

基线 main `8927943` 已发布 normal full-composite Talk/Kill；六个修改的既有文件都通过官方固定 ref fetch_file 验证精确 Git blob/字节。候选 **10 个生产文件**：六个既有 Business 窄改、一个新增 Main.TaskTracker partial、两个原 HUD 组件源码和一个原 10 节点子集 JSON。**Main.cs 没改**，没有新 wire/schema/启动开关，没有混入尚未发布的 motion wire 接线。构建 stage 包含 main 已发布的 motion5 组件依赖，但默认运动行为仍原基线。

最终完整 Client `3b1f826775f8839a206a355cfb1a1f64f180308af8a0d6ddfb2e4cb3e7b13ce9`；稳定owner最终 full 109.19 秒、0 Warning/0 Error。候选已接默认 Main 创建/绑定路径，但**本报告尚未实际运行完整网络 Main**；仍需真实 Main owner 单独验收，不能借用 d645 三杀/提交结果。

## 行为和边界

- 复用已审原 MainWindow/RoleTaskWindowItemSlot template。来源证据见独立 source-task-tracker 报告，原10节点 JSON未再改。首行恒为“上次核验 · 非实时进度”；不伪造自动杀怪更新、不以怪物 HP 推断任务计数，不称原版 QUEST_UPDATE/GoToQuester 已还原。
- 当前只接 normal generic Talk/Kill（1204/1205/1207/1208），未接既有1201/1202/1203追踪；默认Career1和来源职业条件不变。目前只缓存最近一条经实际 typed reducer 验收的 **Inspect Active/Ready** 任务。NotAccepted、Accept/ACK Commit、未匹配包、旧 scope/非法 owner、Rejected 都不能产生新“已核验活动任务”显示。
- Kill目标/进度取来源定义和服务端 CreditedCount；Talk取来源核验 NPC/服务端进度。没有加经验、奖励、能力或攻击执行。
- 两 coordinator 在现严格 state.Receive 成功后导出只读 observation。经过验收的 Completed/NotAccepted Inspect 只退休同任务旧活动缓存，不假称发奖；持久化 Completed Commit 同样清理。Rejected/旧包不能伪造终态。
- Main 独立缓存的真实连接/receive generation/服务器角色 generation/角色/地图 epoch/NPC generation 必须持续有效。死亡入口明确清缓存；重新 Bind 明确清缓存；map/角色/连接/实体失效后 adapter 永久退休该 snapshot，恢复生命/地图不会复活旧行。
- 单纯走动可保留“上次核验”显示，但读取必须复用 DefaultGenericContext 全部准入，并额外要求两个 typed 任务窗均关闭、无共享 mutation unknown、当前真实 NPC 同 source/generation、水平距离 ≤1.5。超距离不可点，tooltip明确先接近原来源NPC；本轮不自动寻路、不远程 Inspect。
- 点击原行仅显式 Activate→Inspect，Kill保留实际 KillTaskOwner 接收租约；没有绕过现 state/server scope/CAS/来源条件。打开原 TaskForm 后行禁点，用户仍需原按钮执行后续动作。
- exact HUD snapshot 一次读取锁不因 Close/re-show 清除。只有精确已退休 **只读** 请求的失败/Close/超时通知才能生成新 stale revision 以支持再试；Execute/ACK 未知不产生此通知，CanInspect 共享未知锁不能被 stale revision 绕开。
- 本地资源构造失败由新的 typed NewSourceTaskTrackerResourceException 捕获为状态提示，只清本地 HUD；基本模型/owner和后续 controller Refresh 验证都在资源 catch 外。不会用 malformed owner 冒充缺资源而保持非法状态。

## 验证

同最终 Client 闭包：

- 原 HUD native **24**，含 4 分辨率、真实指针、重放/关闭/owner变更、420字70行目标非实时首行、资源缺失 typed cleanup、controller错误不入资源catch。
- 原 Kill TaskForm + tracker export/native Main 内部缓存适配器 **66**。Context/权威回复是夹具；Main缓存适配器使用明确 synthetic owner predicates，**不是 live Main/TCP/RootDeath/ACK 回放**。
- 实际 Talk coordinator 源码 pure **37**，加 Active Inspect 导出/未匹配终态忽略/Completed Inspect清行/Rejected只退休读取/unknown mutation不发readproof。
- 原 Talk TaskForm/Dialogue native **22**。
- 原中性 TaskForm 生命周期 native **38**。

全部最终 native 无 ERROR/WARNING/leaked；六份 Client DLL精确一致。Tracker harness 使用默认引用最终完整 Client 类型，**未传 CompileTrackerSources**，实际验证不存在发布后 CS0436 同名源重复编译问题。

## 保留的失败/对照

- full1：source-only stage 漏已发布 motion shared 两依赖，补齐原样五组件依赖后解决。
- full2：source-only stage 漏 embedded assets/config，补齐 csproj列出的原输入；没有更改技能功能。所有 EmbeddedResource 路径逐项确认存在。
- full3 101.18秒0W0E。对其实际完整 Client 增加新终态缓存用例后，原控件 negative 第40项 `admitted Completed Inspect retires same quest stale active tracker` 正确失败（前39项PASS）。这是真实候选缺口：原先只收到 Completed Commit清行，Completed Inspect留旧行。
- 修复两个 typed coordinator 的验收后终态分支，并将事件命名为 TrackerRetired；退出保护前 full4/48重新通过（不是本轮最终）。保留旧两coordinator源、旧Client SHA回执及负控日志。不得将负控exit1当作最终通过。

## 真实 Main 验收交接

与冻结 Host `746115c28c48f6a12053fe86a33b42984924a84b34adf0b18a880b186193de59`、同完整 canonical4输入配对。可以复制已获Store前缀审的同版本真实 Active1205首杀或Ready3kill存档，在不改根/marker/角色/进度的前提下继续；不拿Completed档伪造活动进度。

1. 回原玄晦 NPC 接触范围，原任务菜单 Inspect Active/Ready，观察原 HUD 行显示真实已核验1/3或3/3。
2. ESC关任务窗，在同NPC旁真实点 HUD行：只新增Inspect，打开原TaskForm；不自动Submit、不攻击、XP不变。
3. 离开NPC1.5范围行不可点且仍明确旧核验数据；回到范围可重新读，不自动寻路。
4. 死亡/换mapepoch/换角色后旧行退休，复活不自动重开；提交完成后行清除。
5. 真实窗口 resize/缺资源保留世界的集成风险如有，单独修复和重测，不引用本组件夹具替代。

便携四测试套件可指定 ClientAssemblyDirectory；Talk pure额外指向 ProductionClientDirectory。测试资源必须私有copies，含故障注入临时删除，不可符号链接生产资源。原资源闭包沿已验证 MainWindow/Task/Dialogue 资源和新增 LegacyTaskTracker.json；配置不改变。

## 退出顺序保护（本轮最终修正）

旧2f28候选虽已通过常规组件验收，进一步实际Main.PresentTaskTracker离树回调负控证明：HUD ExitTree后若收到只读退休通知，可以再次构造离树原控件。为此暂缓旧候选发布。新候选只在该 Main partial 的 Present 函数加 exiting / IsInsideTree / null 检查，并永久退休缓存；没有动 Main.cs 或任何 motion hook。

首个负控第49失败时测试提前throw，未Free测试自身detached tracker，因此出现泄漏警告；这不能据为自然Main退出泄漏证据。修订测试先Free再断言，旧2f28仍第49准确失败且无原生泄漏（negative-clean）。最终新完整Client以同测试49通过，其他24/37/22/38全重跑通过且无ERROR/WARNING/leaked。

本包 supersedes ui-task-tracker-main 旧27：生产仅额外改这一处退出门槛，原旧候选源/日志/清单保持不变。真实网络Main退出及HUD点击仍交实际Main owner，不借用夹具声称已经玩通。

## 真实 Move 暂时 ledger 落后导致 HUD 丢行（本轮修正）

退出保护候选 f8bf 的真实 Active/Ready 两次 Main 都证明：NPC Inspect、ESC、原 HUD 实际只读点击可走通，但普通移动后 HUD 消失。本轮没有削弱断言。独立原输入诊断逐帧记录：world194/manual194/Auth=true/row=true → world195/manual194/Auth=false/row=false → world195/manual195/Auth=true/row仍false。Store审计没有新任务奖励/credit；不是存档坏了。

根因：Main缓存 OwnerCurrent 错用 manualLevel.AuthenticatedCharacterId，而该属性严格要求当前 worldRevision 的ledger；移动和新后台只读快照之间的正常短暂空窗触发了永久 Retire。后台manual读取已有自动更新，因此不增加新的刷新机制。

本轮唯一个生产差异仍在 Main.TaskTracker partial：准入时捕获实际已验 ordinaryLife.Scope（character/server generation/map/runtime/epoch/instance）和LifeSequence；后续同transport/local/receive lease、同scope、同life且HP>0才保留历史显示。不依赖manual当前worldRevision作为历史owner。真正 CanInspect 函数逐字不变：继续完整 DefaultGenericContext、manual当前rev、来源NPC1.5距离、双typed未知锁，绝不把显示连续性当执行授权。

新增17项原控件回归使用真实 NewConfiguredManualLevelClientState 和 NewOrdinaryPlayerLifeClientState：合法 Authenticate/Join/ObserveWorld/Receive 初始194；Move ObserveWorld195导致真实manualAuth=null，此时同life历史行仍在但按钮禁用；通过实际 Read请求/合法195回复恢复权限，无直接写私有State。另核新life/instance/character/server generation/epoch/map/death七种永久退休及值恢复不能复活。

这是对真实产品失败的窄修；新候选66组件断言不替代第二轮真实 Active/Ready Main，后者仍必须由实际Main owner和Store审计完成。原f8bf失败和诊断全部保留；旧包不发布。
