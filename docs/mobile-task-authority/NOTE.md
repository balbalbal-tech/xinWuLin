# 有限持久化任务 override（NEW）

仅 fresh TaskInitializationVersion=1 角色允许额外保存 825、826、2597、2598；原44个初始键及既有3017条件仍须满足，其他额外键拒绝，旧档不迁移。Absent=0 只来自现有fresh构造策略。

可信服务器内部入口 CommitMobileTaskOverride 接收真实 CaptureMobilePlayerSender lease，锁内检查账号/选角epoch/registry/runtime/P lifetime及当前任务读桥。请求必须给 expected-old。整份Store proposal先校验并持久化，再一次替换live Tasks与revision；没有P缓存副本写入。正常后当前任务读取仍fresh解析Store。拒绝过期/退休owner；未知的原mission/event/sender依赖没有被置ready，当前Player runner、Lua及网络命令均未接此入口。

这是NEW durable override事务，不是完整7e6212 SetSaveVal：原函数先写task内存（同值也写），再36 mission遍历；changed且needSync时Fire event_player_taskvalue_change，最后needSync及fresh owner/link资格下发送原PC0x50（同值仍发）。原异常保留已写内存前缀。本适配先落整份持久化再publish；不确定replace/发布失败沿既有whole-transition规则锁定冷重载，不重试/假回滚。完整源setter不能被此接口替代。

原PC0x50为9字节 opcode/keyI32/requestedI32。mobile80是邮件，mobile134是questTypeID+byte参数键/I64值，无已证四个GS key通用同步consumer；本批不发任何mobile任务包。原事件watchgraph及非空mission dispatch仍未闭合。

验证：单Debug编译及真实TCP fresh创建/选角取得lease，四键实际Store保存、生产Store重新打开；核原合法键不变、旧值冲突/非法键/退休lease拒绝及legacy拒绝。没有启动完整Player updater。

执行结果：driver3182自然exit0；Debug 0 warnings / 0 errors；23项检查PASS。日志保留于候选logs/build.log与run.log，不入发布包。
