# Slot2 caller 独立最终审阅

## 结论：限定 PASS，无阻塞项

已对最终production源码、真实测试consumer、冻结source/oracle身份、最终actual JSON、SDK日志、负向变体和恢复后状态完成只读复核。覆盖完整八项隔离caller，在声明的正常域及NEW端口边界内通过；不等同Host集成、真实GS运行、网络可达或上线验证。

研究方于2026-10-13 17:42:00 UTC冻结oracle后，才开始读取slot2 production。完整来源与冻结记录保留于 `gs-slot2-readiness-20261013/oracle/PROVENANCE.md`。审阅方没有占用SDK、运行原ELF或指令仿真。

## 最终身份

- production：`server/GS/Slot2AttributeCaller/Recovered_Slot2AttributeCaller.cs`，SHA256 `2e002ffc7cb2b3ea121abf45b4634923e2cb9be1b8010f8acd5e4bbad5d8baad`
- consumer：`tests/GsSlot2AttributeCaller/Program.cs`，SHA256 `6da696ab38b28bcb6f92cff965b075b248e5daeee218fd17ce658ebea1a58251`
- 原ScalarPair helper：SHA256 `ce7c0340bd2ea66307c73fc12a5f2dce14f8843578eb1e33b82ada38b88e7574`，与先前冻结manifest及原文件、verification-tree三方相同
- 223单次fixture：SHA256 `22a29f590d1c19b218f54f019bf75ccdc36dc15cc82c44788d189a8da23cf17c`
- 16组连续双次fixture：SHA256 `3439079008f41a01621c90542ddd096fc07abcc844e03fc65a51c813c53473c5`
- 最终actual JSON：SHA256 `d45ebc208b1cc4d8176c37de2d29d65e65d49c23892991ce484d9a5914d29e8f`

原始readiness manifest及其26个索引文件与candidate source副本逐字节一致。11个依赖代码/项目/原测试文件与复用源保持一致，未为slot2修改helper。

## 源控制流审阅

- 八项为01,0e,10,11,1f,1e,21,20；分别先读完整DWORD cache再调用比较getter。判异后保留第二次getter，第二值直接传同一个原helper532334。
- 无容量预先截断、全字段快照、第二次值重比或按索引排序。前七项helper0立即停止，保留成功前缀；末项忽略helper结果然后结束，公开入口为void。
- 外层flag及resolver内层flag均独立读取并掩码0x200。条件owner index/global/pool/count/array/entry读取顺序正确，signed index/count边界与index0保留，owner结果不作为属性执行门槛。
- GlobalAddress/PoolPointer等端口明确为NEW原始读取抽象。原GS相应位置是内存load，没有同名callback。该细粒度边界不反证先前slot1预绑定稳定pool、slot9外部完整resolver错误。
- null NPC出口在source及storage访问之前，未借此放宽非null NPC下的storage/pointer要求。非null输入的shape/count/alias检查、missing owner-memory异常均清楚标为NEW防护，未声称原native异常域等价。
- 正常域维持初始化存储、稳定身份、串行、无重入/alias。测试mutation只用于证明cache-before-getter次序，不宣称真实并发安全。

## 实际观察与oracle独立性

consumer的所有actual事件均从真实production端口回调产生；没有构造cache-read、compare、append、helper、exit等内部actual标签。raw返回值来自冻结注入队列，调度和次数由实际caller决定。

每次snapshot从候选真实cacheSpan、全部5个Pair和真实ref count重构可变区；其它原生checker字节只是保留输入模板，不冒称模块持有完整原checker。mutation先记录真实before，再改真实cache，随后抓真实after。最终状态亦由实际storage取得。

16组双调用复用首轮的同一个实际State，仅将Count外部置0后续跑；未把第二轮expected cache/pairs回灌。独立Python审阅再次逐条比较最终actual JSON与冻结合同，核验223条单次、32次连续调用、共2381个真实port事件及全部final_state/consumed，完全一致。stop_reason等source诊断标签没有被加入actual或当成原native返回值。

## 运行与负向结果

审阅实际日志，而非只采信汇报：

- slot2：223条source scenarios、16组双调用、19 NEW guard cases、3709断言PASS
- ScalarPair原回归：14,079,507 helper calls，50,094,729断言PASS
- AttributePackets原回归：1,179,894断言PASS
- 3个项目均0 warning / 0 error；6份assets.json仅project依赖、空package sources、零外部package
- 14个源码语义变体全部成功编译，再由真实运行测试拒绝；覆盖删除内层flag、删除unused-owner解析、错误owner gate、拒绝index0、unsigned count、前移negative-index gate、删二读、二读后重比、WORD cache、满容量提前返回、排序读取、cache读后移、漏末项、去掉alias防护
- 单次与连续fixture各自缺失/空集合均拒绝，共2 missing + 2 empty，不能无fixture假PASS
- 变体后production source恢复原哈希，重新build并再次运行223+16+19/3709全通过；overlay和verification-tree最终production/consumer身份相同

原helper内部写序来自已闭合helper的同一文件身份及既有源审/回归。端口前后snapshot和最终字节不独自证明每条中间机器store的指令排序，不扩大此处观测证据。

## 可复算与未覆盖

`python3 gs-slot2-caller-independent-review-20261013/verify_review.py --final` 只读复核来源哈希、candidate副本、实际JSON、编译/负向日志、恢复身份和离线assets，不调用SDK。

仍未验证：真实Host/NPC属性生产点、pool/owner映射及生命期、scheduler接线与drain、packet发送、网络送达、原GS进程行为、异常损坏内存域。本轮未读写NEW32/36或战斗/UI主线文件，没有上传Git/Library。
