# 七技能独立冷却：持久账与明确 NEW 时间政策

## 状态与来源
两Store及本账5叶基正式137前像准备，联合37叶在正式138前驱上验证。Host首构建0警告/0错误，真实TCP78自然exit0，包含本账8组私有clone；源码及fixture运行期间零修。共享合同与Host同批接线，原source reader/伤害算术及旧Demo22保持。

原GS skills.txt七行均有skill_cast_interval且非零，但已恢复绑定只证明读入，未证明其时间单位。顺序2359/2360/24/27/25/28/31原值为1/72/18/54/36/144/108；原UseRange分别144/144/144/300/144/96/200。原Lua不覆盖本七行的cast interval。mobile距离和isCheckCastDist另在SOURCE_PINS保留，不据它们更改本批距离门。

## 唯一 NEW 冷却表
PolicyId=NEW-blade-seven-cooldown-utc-ms-v1，Version1。仅按原相对快慢选择试验档位，不声称原整数除18或原GS毫秒换算。毫秒值集中在shared七行封闭表：

| GS / mobile | 名称 | 原interval值（单位未证） | NEW冷却ms |
|---|---|---:|---:|
|2359 / 1038|屠魔刀法|1|1500|
|2360 / 11027|无怖刀法|72|5000|
|24 / 11036|斩魔刀法|18|2000|
|27 / 11037|燃木刀法|54|4000|
|25 / 11040|封魔刀法|36|3000|
|28 / 11041|无常刀法|144|8000|
|31 / 11038|达摩武经|108|6500|

每档均长于当前基本施法时间，因此正常197之后仍可能冷却。不同技能独立，不新增公共冷却或MP费用。既有单pending限制仍在，不能通过切技能并发施法。

## 时间与事务
- accepted记录完整Cooldown policy/version/duration和绝对UTC毫秒CooldownReadyAtMs=AcceptedMs+DurationMs。只同一次MP/接受账wholecommit发布；失败没有新冷却或MP/seed消耗。
- 同OperationId和完整请求identity先返回旧账。之后新请求才检查全账最大AcceptedMs及同完整definition最近accepted截止。取消、首impact、172/1910后续impact、正常197和登录均不修改原截止。
- Host现Now来自TimeProvider.GetUtcNow().ToUnixTimeMilliseconds。没有把process-local monotonic ticks存到磁盘。UTC回拨时now小于全账最大AcceptedMs会具名拒新接受；冷却等待可能延长。UTC前跳和停服时间计入到期，是明确NEW策略，不是原GS离线语义。现Host StageEnd沿既有Math.Max(Now,AcceptedMs)保护结束账；本批不改现施法阶段时钟，不将私有clone当真实系统回拨测试。
- cold逐条核完整当前definition/policy、截止等式、同技能前次截止及全账接受时间非递减；读取原绝对截止，不从重登重新计时。冷载校账不重放伤害。
- 新catalog12，single30/Field31/Endurance32，新fresh。Catalog11All保存原七完整record；旧27–29精确hash进入具名新档提示，旧3–26历史表达式逐字保持。旧Demo22定义和cast冷却字段必须null。
- 原1024账容量继续拒新、不截断。新policy冻结在accepted账，不增另一份可漂移cooldown ledger。

## 有限检查
同一MobileBladeCooldown实际链覆盖已接受→197后冷却拒绝→到期再接受、另一技能独立、取消保截止、真实cold不重置。网络早拒证明不产生接受账、MP扣费、RNG或施法阶段；未注入存盘失败，deadline边界/回拨/篡改拒绝由私有clone检查。
本账8组私有clone：七档与版本32/单刀/cold；policy/null/duration/deadline篡改；deadline-1拒绝与exactdeadline接受；sameOperation先返回且冲突拒绝；另一未用技能独立；真实cancel及任意followup保截止；UTC回拨/绝对cold/溢出拒绝；旧27–29精确提示与Demo空字段。clone时钟/私有提案不冒真实网络或真实系统回拨观察。

源码与旧hash静态证据在本批LEDGER_SOURCE_PINS、CATALOG11_HASH_PROOF及STATIC_REUSE_CHECK。实际结果如下。


## 真实首链结果

- Host首构建0/0、TCP78自然exit0，其中8组是本账私有clone。实际69项目/1278输入、37联合叶、13运行输入、3外部构建输入、26联合前置与25配置探测已按真实锁逐SHA/大小再核；本账5叶同原候选，零漂移。没有运行修订。
- 无常第一次接受MP100→94，AcceptedMs=1792375496094，8000ms截止1792375504094。正常197在1792375497295结束，仍在冷却。首根28与额外1910各实际hit，伤害42/40；只有父MP6，没有第二次扣费或重置截止。
- 同operation原187重放只回状态，不增账、不重播阶段、不推进RNG。测试随后仅预留客户端发出SN水位，原raw187早请求得到188失败和2961冷却错误；服务器当时距离截止6768ms。实际MP94→94，接受账仍1条，RNG及193/194/195/197/176均未增加。该raw探针为绕过客户端按钮禁用来检查服务器拒绝，不改变服务器时间/资源。
- 屠魔在1792375497376独立接受，此时无常仍冷却；MP94→93，屠魔1500ms截止1792375498876，无常原截止不变。本根实际hit191。整个短链未观测live miss。
- 只把本地单调时钟作为唤醒提示；取得新服务器状态确认UTC到期后，无常于1792375504124再次接受，比上次截止晚30ms，MP93→87。随后真实CharacterLeave在1792375504180取消，尚无首/次impact，保8000ms新截止1792375512124。总共3次接受仅扣13MP。
- cold保持版本32、三条完整接受账、单真刀和双RNG；真实新连接ServerTimeMs=1792375504782时，仍报同一绝对截止，剩余7342ms，没有从登录重新计8000ms，也没有历史阶段或176回放。
- deadline减1/恰好到期、UTC回拨拒新及溢出边界、旧27–29新档诊断与空Demo字段均按实际helper范围记录；这些是私有clone，不声称真实网络在精确毫秒边界或真实系统时钟跳变下验证。没有扩七技能逐项实链、死亡重生或GUI验收。

证据：mobile-blade-cooldown-host/validation/first/build.log、tcp.log与自然.exit；本账FINAL_INPUT_READBACK.json、PUBLIC_RESULTS.json、FINAL_VALIDATION_RECEIPT.json。客户端/界面结果由对应作者另列，本账不提前包含其终态。
