# 普通跨图旧后台读取退休修复

修复两处真实闭环问题，仅Host和Client Main各一源，NPC footer5不变。

原E3在合法1→25 Travel已持久提交后收到旧Manual Read而断线。Host现捕获真实普通owner快照，只丢弃严格匹配退休owner的只读消息；跨Roster所有页共享64总计数，含原warning/inventory优先分支。65、错误owner、当前/未来epoch、写请求明确拒绝，MapScoped/legacy未扩。Snapshot是只读，既有伤害/保存/升级策略不变。

仅Host修复后，实际Main已经完成三页ACK与map25装载，但仍因旧pending Read等待回复阻断新账本读取而整体FAIL，原证据保留。Client现在换图调用既有SuspendWorldEntryReads，退休旧后台Read而不清已写Open/Confirm或unknown锁、不自动重发mutation；新Read等待完整ordinary入场。ReadAfterRoster的refresh在门禁未满足时保留，目标Health/Life/admitted成立后每帧TryRead发送，不是跳过后永久失效。

新实际验证：Host构建157.55秒、Client109.44秒均0警告/错误；Host helper pure34，Client状态pure12；真实Host socket16例含跨页64/65、混合inventory/VisibilityCancel、owner/epoch/mutation拒绝，逐根独审没有合法Travel之后额外提交。可信socket测试不等于Main或renderer。

最终combined E3-02真实Main285检查通过，Main56.368秒/driver75.98秒，Host正常退出。完整relay确认旧Read67(map1/epoch6/rev140)被退休，新Read68(map25/epoch7/rev141/empty capability)真正发出并恢复70XP账本，默认warning能力null且零warning帧。源E2 prefix0–79字节不变、最终147 map25/HP100/earned70/spent0/level1，原唯一奖励保持，没有重复Travel/任务/升级。

两次旧FAIL没有改成PASS。测试保持原20秒启动、85秒Main/90秒engine及300秒wrapper等边界；不通过执行旧scope读取、扩大队列或清未知mutation掩盖问题。图形renderer与warning默认启用仍HOLD。
