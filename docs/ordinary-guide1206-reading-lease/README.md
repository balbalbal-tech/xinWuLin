# Guide1206七页阅读时限修复（NEW规则）

原候选将七页与初始10秒操作能力共用到期时间。真实旧Main/Host在page0静置12秒后窗口退休，未ACK、未接取；快速七页QA通过不能证明正常阅读可用。旧失败证据单独保留。

## 界限

- 初始Accept/Submit能力和客户端等待回复仍为10秒；Core与Store不变，没有全局延长。
- 明确点击Accept并消费短能力后，取消原Core contact。只读Delivery保存不可变的原完整观察（包含root SHA/revision）、原NPC/source/owner/scope、delivery ID、nonce与**Execute时一次性计算的300秒绝对截止时间**。不保存可Confirm的旧Core能力。
- 所有7页共享该固定截止时间；每页remaining只会减少。ACK不续期、不自动ACK、不提前Accept、不发XP。
- 每ACK重核原source/page/nonce、原scope/root与当前真实接触。只有第7页显式ACK在服务端严格早于截止时间时，才在同一hostGate内以**原Before**重新Prepare短能力，重核原scope，再立即Confirm原Before/CAS。不得用新Read刷新expected。
- 300秒限制的是服务端接受最后ACK的时点；一旦最后ACK被准许并结束阅读，随后原短mutation能力仍受10秒Core规则约束。不会在Prepare后偷偷给阅读再续300秒。
- 移动、同位置但root变化、死亡、重连、NPC失配、取消或旧nonce都不能续用Delivery；不确定提交结果继续锁定，不能重试或自动领奖。

这是NEW重建的阅读体验规则，不声称恢复原GS计时。

## 证据分类

`OrdinaryGuide1206ReadingLease`链接真实Host Session，但使用明确的合成backend/单调时钟，26项边界通过；这不是Store/Main证明。Store独立74项覆盖原expected在真实HP/位置/死亡/复活根变化后拒绝。最终真实Main在第0页和第6页各等12秒的正例、其后权威到达/提交/重连另列；旧候选失败不能当通过。

```sh
dotnet build tests/OrdinaryGuide1206ReadingLease/OrdinaryGuide1206ReadingLease.csproj -m:1 -nodeReuse:false -p:UseSharedCompilation=false
dotnet tests/OrdinaryGuide1206ReadingLease/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll config/new-configured-world
```

需与同版本Shared/Host/Client原子组合；旧Client只承认10秒Page remaining，不能配新Host使用。Generic marker和五任务存档语义未改变；普通fresh-v2/no-migration边界继续适用。
