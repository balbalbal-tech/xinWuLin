# 调息移动权威交接防御

原准入的 Saved/stopped 不能单独证明内部 session authority，未证实正常玩家故障。本修复在写前与提交上下文围栏核 ReadRoute.AuthorityMatches 和空路线；已提交后手交失败保留收据，解绑原 peer movement 并进入既有全局冷恢复。Handler 在普通 View/Reply/World 前只发恢复结果，每次 Handle 至多一份，不代表每个 peer 终身只发送一次。无回滚、重试或 Gas/32 总限/OwnerDomain 变更。

Equipment、Recovery 已作限定源码审查。Online 类型编译于 2026-11-15 19:21:45.370025 UTC 开始，34.387956 秒，退出0，1275输入稳定，无残留进程，stderr空，2条既有CS9236 info，无warning/error。DLL SHA256：53909be86b8673e5700959f288d4c0cc981250526c71eec0f356f0a93ca8abaf，未执行。未运行 Host/Store、故障注入、真实网络或用户IO，不称运行验收。
