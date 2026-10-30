# 当前发布组合：移动中点击攻击单次诊断

精确 Client `844a1b6c` / Host `acaeb02ac`，未含1206。原完整回放75项全部通过，engine 26.656秒、外层38.13秒；原三击、自然死亡、复活和显示断言均保留。只增加只读点击意图状态观察，不修改产品、不注入攻击或位置、不等待Terminal规避问题。

第三个真实鼠标攻击请求在18.448秒发出：世界版本15、怪物pose9，玩家RouteActive=true且Terminal=false。18.464秒收到原AttackResult `Committed`、CombatRevision3。最终目标A50/B75，玩家自然死亡后原界面复活100；没有第四击。

这与旧active-click-run3捕获的移动中成功攻击一致，排除“移动Active必定拒绝”。旧multi-queue-run1只记录请求3的pose8、随后观察pose9及未落盘，没有捕获该次AttackResult，因此不能从现存证据确定旧失败是pose CAS、距离、冷却或其他拒绝。当前单次未复现不等于旧问题已修复，更不证明全部时序无竞态。

当前Host对匹配世界作用域的攻击先终止路线，然后保持严格pose版本、目标生命版本、距离、冷却、几何与落盘校验。当前点击意图在明确非Committed回复后终止；没有证据支持加自动重试、放宽CAS或强制等待Arrived。本轮无产品补丁，无延迟传输试验。实际独立Store核验另附。

`READONLY_FINDING_AND_PLAN.json`保留运行前证据边界。`RESULT.json`记录本次匹配请求/原回复；原回放结果及wire日志保留完整。所有结果仅云端Linux headless，不是Windows或GPU像素验收。
