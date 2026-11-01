# 243ea98 冻结源的本轮实际复测

本批只追加证据，不修改生产源、默认开关、存档或入口。所测16源与243ea98一致。

- 本轮完整Host150.97秒、Client89.83秒，产品均0警告0错误。
- 默认关闭实际Main：真实新建角色31检查、同一合法角色guide25→3旅行38检查通过。19.81/23.33秒是driver总耗时，Main自身9.256/12.988秒；完整透明relay双方cap字段省略、decoded null，警告63063/63064零帧。
- 初次Godot在Main前因用户数据目录不可写失败，原log保留；随后仅使用工作区XDG目录。旅行初次缺worldmap参数在argparse阶段未执行，其旧log被重跑覆盖，只保留诚实边界记录而不重造旧原件。修正参数已固化。
- 新API-only test Host + actual Main direct-token/map3 headless负向测试：精确mode/owner/目标Start和真正Main子Canvas成立；7组Start→VisibilityCancel→matching End，RenderAdmitted0、Attack0，423个场景样本HP100。这是主动headless取消，不是纯无ACK超时，也不证明server500ms或视觉呈现。
- 独立持久化审计：来源历史commit0–8字节不变，新9–35完整哈希链；9为Resume、10为RootResume，其后只玩家位置/对应revision及原ordinary pose变化，其它对象逐commit不变。HP100、XP0、164目标HP100且死亡0，profile/schema与来源身份保持。

headless测试采用可信API启动并复用真实终态map3存档副本，不额外声称lobby/fresh创建覆盖；默认关闭场景另有31/38证明。测试probe有1条旧未使用字段CS0649警告，产品fullpair仍0警告；不隐藏此区别。

真实renderer、默认启用、普通server CLI opt-in与实际Main pending-warning Travel围栏仍未完成验收。不能用本批的headless拒ACK或可信测试启动代替可见预警通过。
