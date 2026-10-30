# GoTo 到点后缺当前 ledger Read 的窄修

旧 eca529 实际 Main run1 失败保留：远距 GoTo 已真实到 NPC 1.15m、world198、motion Arrived66，但 manual 最后核验 scope197，AuthenticatedCharacterId 为 null，因此严格 TaskTrackerCanInspect 未通过；没有误发 Inspect 或奖励。

源码检查：NewConfiguredManualLevelClient.TryRead 的 issueAllowed 只受原完整入场/生命 roster ACK 约束，不依赖 npcApproach。缺口是默认路径没有通用 world-revision refresh：Main.AcceptPosition 只在 SourceTalkFamilyEnabled 分支调用 RequestRefresh；新的 tracker 自己 FlushMove 没有安排当前 Read。不能靠删除 CAS、缓存旧身份或假造 capability 修复。

本候选仅在仍属当前 tracker continuation、Move 已有真实 State ACK、当前 ledger 身份缺失时，按该意图/worldRevision 排一次现有 RequestRefresh。此方法只设置既有 refresh 标志；旧 Read 尚 pending 时不会额外发送，原 TryRead 在 pending 结束后处理该标志，原拒绝/重试机制不变。允许只读核验早于最终导航到点，不把请求本身当到达：最终仍必须原精确 NativeArrival 与当前 ledger 回复共同通过才消费 continuation 并 Inspect。取消后不安排新请求，已发只读结果仍由原协议准入。

未改变 Accept/Submit/升级 Open/Confirm、CAS、45秒路径界、未知结果锁、默认职业/等级、Lobby Main；旧冻结 source/DLL 未动。实际 QA 原8秒等待不放宽，需完整Client后同输入复测才可称修复。
