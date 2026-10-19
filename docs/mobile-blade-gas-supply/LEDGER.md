# 显式补满测试气（NEW）账

## 状态
基已封145的账6，统一第五Host编译0警告/0错误、真实TCP82（含8组private clone）自然exit0。本账生产和helper保持首锁字节；复用现MobileBladeCooldown项目与同Root入口。客户端/UI结果由对应作者另列。

## 来源与范围
恢复的usable.txt共481行（含表头），四个药效属性列未见gas/juqi恢复字段。续命丹(1,0,42)原字段为imme_life_percent_add=60，无常散(1,0,45)为imme_mana_percent_add=60；两条说明文字中的“聚气”实际对应防御/伤害状态，不据文字冒充恢复气。这里只描述已读来源，不宣称原游戏不存在任何补气机制。

现BusinessStore.MobilePracticeSupply已有明确NEW练习野叟补气事务和AfterCastSequence穿插账，可作为账设计参照。本批选择K旁用户显式点击“补满测试气（NEW）”，不接NPC或原药品，不启旧Practicecap。仅Gas补10，不补HP/MP/AP，不改CD、怪物、RNG、装备或既有施法/伤害账。

## 145现档兼容与唯一状态迁移
保catalog18/world48–50、十三项完整definition和全部hash/旧档提示原字节。原StoredMobileTumoCasts缺省GasSupplies=null严格解释为空，GasPolicyId=null解释为原NEW-root-gas10-no-refill-v1。读档本身不写字段、不补资源。

首次成功补给receipt冻结GasBefore旧策略和GasAfter新NEW-root-gas10-explicit-refill-v1，owner才显式保存新策略；之后的施法冻结当前策略，旧cast快照保持原值。后续补给只允许新→新，不能靠写入新policy字段授气。cold从初始Gas10/rev1/旧policy按cast序列穿插补给重算，验证所有成本、两次revision、完整before/after、operation、owner、时间和scope审计字段；只验证，不重放恢复或伤害。

## 事务与拒绝
MobileBladeGasSupplyStorePolicy.StageSupply只操作私有proposal；Host持有真实current owner/selection/lifetime与idle/无pending证明跨wholecommit。请求绑定expected owner/Gas revision及current值。新操作要求Root合法owner、无pending、Gas<10、有效session/map及非回拨时间；同operation+requestHash在pending/full/stale/time门前只读重放，冲突拒绝。施法和补给operation不能撞号。

唯一成功变更为cast owner Revision+1、GasRevision+1、Gas=10、新策略和追加一条receipt；NextCastSequence、所有旧cast、player/actor/metric资源、装备、RNG完全不改。补给允许技能仍在冷却，但ReadyAt不变；后续施法仍由原绝对UTC截止与回拨门控制。MaximumAcceptedMs包含补给时间，禁止回拨后新增交易越过已记录补给。每条供给必须在对应cast结束后、下一cast接受前；供给最多1024条，不截断历史。

## 有限验证
同原TCP项目验证真实耗气→显式补给→继续耗气/冷开，原结果按实际hit/miss记录，不重技能矩阵。8组私有clone检查：真实旧→新穿插账、旧v50缺字段冷开、Gas-only变化、重放/满气/冲突、pending/stale/owner/回拨、冷账篡改、Gas0补10且CD继续、cold不重放及policy-only拒绝。clone不冒实际耗尽或命中证据。


## 实际有限链与输入复核

- 实际69项目/1302输入/28联合叶、14运行输入（含旧145冷档验证前置）、3外部输入/26前置/25配置探测全部逐SHA/大小复核一致；本账6与受测树全同。第五Host0/0、TCP82含8clone自然0。
- 实际已封145的v50冷档只读Open/Validate通过；有限链先以旧格式Gas10开局，用真1005完成38，再把Gas8、null新字段的实际耗气档关闭重开。登录仍Gas8，旧cast完整保留，不要求重建角色或新fresh目录。
- 第五首38实际hit19，HP1440→1421；sampleAttack28/weapon31/raw22，5概率抽/2外抽。Gas10/rev1→8/rev2，MP100→100。实际pending补给拒绝不撤销既有扣费。
- stale、满气、保存BeforeReplace注入失败均实际拒绝；失败没有半补。用户显式请求后，receipt Sequence1/AfterCastSequence1，owner revision4→5、Gas8/rev2旧策略→10/rev3新策略，只增加2气。同一Host gate的写盘后/发布前审计核HP/MP、actor/metric、旧cast、十三CD、双RNG、装备不变。
- 补给时服务器观察时间1792387165109早于既有ReadyAt=1792387166357，还剩1248ms；补给没有清CD。同operation回原receipt，不二次补；满气再次请求拒绝。回包2963先于状态2961，无历史阶段/伤害重放。
- 冷开后以实际map8当前位置确认当前Enemy82，再刷新2960；到原CD截止后第二38实际hit27，HP1440→1413，sampleAttack38/weapon24/raw30，5概率抽/2外抽。该次HP1440来自已有Host冷启的目标实例，补给事务未刷新怪物。Gas10/rev3→8/rev4，MP100→100；双RNG在两cast间连续，供给不抽样。
- 最终cold为catalog18/world50，两条resolved cast、一条供给、owner revision8/NextSequence3、Gas8/rev4新策略；真实三件实例与原存档框架保留，未自动补气或重放伤害。第五2hit/0miss，无死亡/540；本链共耗4气、显式补2气、0MP。
- 8组私有clone覆盖Gas0补10、冷却继续、重放/冲突/owner/回拨/篡改/容量边界与cold不执行，单独列示，不冒充实际耗尽或所有目标/技能矩阵。

## 首失败与必要修复历史

1. first：输入锁runner的未定义legacy变量报NameError，runner exit1；未build、未TCP。
2. second：build0/0，TCP134停在初始满气拒绝等待2963。夹具Probe缺2962上传/2963下载观察，保原日志，随后补精确观察码。
3. third：build0/0，TCP134仍在同处；源码闭出实际生产MobileOutboundAllowed遗漏Root2963，Peer.Enqueue在出站门丢包。唯一相关生产修只给Root新增2963，Demo不开放。
4. fourth：build0/0，TCP134在已完成耗气旧档冷开、拒绝/保存失败/成功补给/重放之后，缺当前known Enemy前置。仅Program补实际map8当前位置导航/当前82确认/2960刷新及nullable诊断。该轮首38真实自然miss：roll95≥95、伤害0，概率1抽/external0抽，RawFactor和Settlement为空、外部seed未变；不是合成miss，也不是完整链成功。
5. fifth：必要增编0/0、同一有限TCP82自然0，原先失败均保留；本账6生产/helper从首锁至最终零运行改动。

证据为mobile-blade-gas-supply-host/validation下五轮原日志/exit及第五BUILD_INPUTS、POST_READBACK，本批FINAL_INPUT_READBACK、PUBLIC_RESULTS和FINAL_VALIDATION_RECEIPT。此文只验账与Host有限真实链，不宣称NPC、原药品补气或GUI全场验收。
