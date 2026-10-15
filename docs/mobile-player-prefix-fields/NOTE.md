# Player前置字段有限初始化

复用固定GS ELF与player-counter-lifecycle-study完整constructor/reset证据。实际前置读取所需的四个源写点：P+b0 DWORD0在4d952b；P+bc BYTE1在4d96af，另owner-reset4db102与cleanup4db754也写1；P+144 BYTE0在4d97bf，cleanup4db963同值；P+300 DWORD-1在4d9b87。b0/144供WorkA条件，bc供Prefix每日guard，300供4e22ae elapsed subtraction。只初始化10字节，byte邻接字段仍unknown。

这是现持久owned slot的NEW每次准入支持写集，不是完整4d9010调用，不证明原login全图不会再改这些字段。实际same-P存储可变，复用新wrapper重新初始化，旧wrapper仍拒绝。

raw24和RegionT门禁保持：当前CoreStage仅在MainLoop位置执行NEW每map Visits，未完成原WorldSet SyncSys6e8039、AntiPlug段、mission6e8241，不能借Core调用点跳到6e8267采样。raw24是frame&15为0时fresh time(NULL)低32，写后localtime/d5f93a/d6ec8a仍mandatory。RegionT是6ced9e独立time64，只有实际+c8 Player阶段才采；当前只维护成员链，不启动4dc0c2。P300=-1并不提供raw24，也不把time失败/未知填0。

复用MobileOwnedPlayerPool测试：真实width/值、byte邻居未知、可变storage、地址复用重置、旧wrapper拒绝。无Host调度/包发送变更。

执行：79770自然exit0；实际Host依赖Debug 0 warnings / 0 errors，69项owned storage/lifetime检查PASS。
