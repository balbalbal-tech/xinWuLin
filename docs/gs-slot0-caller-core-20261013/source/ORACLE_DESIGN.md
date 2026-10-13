# 独立 slot0 oracle 设计与冻结

## 独立性

`spec_oracle.py`是已静态闭合契约的数学参考，不读取或加载ELF、不解码或仿真指令、不运行GS、不导入production、不调用.NET/SDK、不接Host。两套fixture均在读取production之前冻结；`ORACLE_FREEZE.json`绑定spec、generator、contract、源证据hash。gzip固定mtime=0、无文件名header；压缩与未压缩canonical各有SHA256，只保存gzip。

这是**来源驱动的规格oracle**，不是原GS真实运行采样。与它一致说明实现符合独立转写的契约及场景，不能称原GS运行等价验证。所有虚拟地址仅是身份值，绝不作宿主指针解引用。

## 状态与raw read端口

- 每份输入与最终checker均完整448B。slot0以外标量、未活动pending、owner/方法表/间隙保留确定性非零sentinel，除非该场景显式reset。
- source tape包含address、width_bytes（1/4/8）及原始values。每次读消耗下一个值，末值重复。null指针为整数0，指针为u64地址；signed解释只在原运算处发生。
- NPC N、反向解析的player P、VIP内部对象Q、两个manager及数组、VIP解析出的VN0/VN1/VN2地址均不同。绝不拿N代替VIP NPC。
- 每条实际external read记录address/width/value及**进入port callback之前的完整448B checker**。runner先核对这些，再执行该场景的mutation，最后返回tape值。无需生产observer也能验证成功前缀及读取时点。
- 数学oracle内部仍保留原helper table读取。新caller接口明确复用既有Indexed默认表，因此external read列表过滤helper的GOT1e8d988/table读取。这是分层边界，不是否认原机器读取。
- getter栈/寄存器搬运不是port；实际对象、全局、数组读取都是，包括owner两次flag、flags字段13次读取、VIP内部QWORD两次读取、门槛成立后的index两次读取。

## 比对规则

case通过须满足：实际source读取逐条消费完且没有额外读；每次address/width/value及read前448B完全匹配；最终448B完全匹配。只比count/pairs不足。参考的checked_indices/rejected_index只用于定位，不要求生产暴露内部observer。

链run必须沿用上一步实际state，不能每次从fixture重置。不得将值钳制、cache无符号化、预计算派生stage结果或使用SUT pack/compare/append生成预期。解码fixture驱动raw port是允许的。

## 主冻结数据：1093场景

|分组|数量|重点|
|---|---:|---|
|entry|1|nullNPC零read、state不变|
|capacity|120|全部count0..5 ×18个孤立dirty位置，加allclean/alldirty；晚遇首个差异、满容量继续等值检查、count4成功|
|width_arithmetic|250|16项原始属性×11边界位模式、3个owner字段×11、25种signedBYTE组合及压缩mask边界；回绕/进位/借位/丢弃bit|
|word_compare|51|各项signed16对raw32，及VIP low16例外|
|flags|31|13个mask逐项、忽略bit、BYTE==1、DWORD非0、每次flag读不同|
|conditional_reread|61|4项在count0/4/5；第一次相同不重读，第一次不同/第二次回旧值仍追加，第二次变值实际入cache；index8两输入都变|
|owner_branch|7|外层非player、内层flag改变、负index、index==length、null项、负length及不同player P2；nullP只走安全早退前缀|
|vip|37|完整DWORD边界、strict首次index>0、lookup拒绝、内部null、先正后0、先正后负、两stage不同Q/NPC及使用第二次内部指针|
|random|500|320组完整raw/tape随机+180组孤立后项随机，seed0x5318ce，避免后项因容量前缀长期不被访问|
|instrumentation_only|35|port callback改当前stage cache，区分cache-first/source-first，证明第二次read后不重新比较|

35个mutation probe明确**不属于普通串行无别名的GS正常域**，只用于使读取依赖可观察。其余1058个场景均在声明的正常输入域内。

## 链冻结数据：7条、40步、22次caller

`oracle-chains.json.gz`和`CHAIN_FREEZE.json`独立双hash。每条链携带同一份448B state经过run及显式external setup写入。

1. 18项都dirty，按5/5/5/3排出，第5轮clean；拒绝位置5/10/15验证真实顺序。
2. 六个靠前signedWORD/rawDWORD差异连续四轮不收敛，每轮追加5项后拒绝index8。不会擅自给未处理项公平轮转。
3. 使用既有INIT_CONTRACT的精确partial reset写点；count2和旧pending保留，广播1/2/8清零后补3项到count5，仍检查相等尾部。
4. 完整恢复的full reset写点，关系容器预先合法空，源全0时不强制全量发送。
5. raw正0x8000连续两轮dirty；生产者改raw为0xffff8000后与cache0x8000一致，不再追加。
6. VIP16占第5槽、VIP17拒绝；drain后补VIP17；再仅改高16位，两项均不发送。
7. nullNPC保留count3/pending，之后有效NPC仍可追加，再drain/clean。

external writes是测试setup，不是新caller API，也不声称caller实现调度/reset/send。full/partial写点复用既有init证据；runner可调用已恢复reset纯核实际比对。drain仅写count0，保留物理stale pair。

## 验收与保护边界

读取production前核对两份freeze和静态源证据；之后逐项审查矩阵、身份来源、getter本体及Indexed边界。执行1093主场景和22条链run，逐raw read及完整state比对。非法shape/count、nullmemory、不安全owner/VIP解引用的guard是独立**NEW工程保护测试**，不能标作原GS等价。

纯核通过不等于Host、翻译、网络或生命周期通过。生成本oracle未占SDK、未修改production、未发布到Git/Library。
