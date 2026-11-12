# 原 worlddb 的 auto_spell_cost 具体行：资源字节已核，服务端扣费仍未闭合

本补充只推进既有学习回执/费用消费者专题中“具体表行尚未取得”的边界。它不替代原专题，也不恢复419/418服务端行为。

## 新增事实

已从固定 [jx2Res@80d85636 的 worlddb.bin](https://github.com/balbalbal-tech/jx2Res/blob/80d85636b0cd82bd5f334a2a6a360f507f4abdb7/vn.adnx.jx2/assets/worlddb.bin) 取得真实对象：3,607,550字节，SHA256为 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`。仓库132字节LFS pointer与实际对象分开核对；这个摘要也与既有NPC来源载体所声明的worlddb摘要一致。该一致性不代表两个仓库/客户端版本天然相同。

按独立固定的 [DBMgr](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/DBMgr.cs#L835-L870) 索引结构，197个表的4,276字节索引及各段长度准确覆盖整个对象。目标 `auto_spell_cost` 的绝对偏移为3,529,799，压缩段12,594字节。该段可作为完整raw DEFLATE流解出57,486字节，无未消费输入或尾随数据；2字节计数为2,053，余下恰好是2,053×28字节。

[SpellCost](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellCost.cs#L1-L35) 固定五字段为 `uint Id, spellId, spellLv; ulong costMoney, costExp`。按该对象的小端字节读取，全部2,053个Id唯一，覆盖304个spellId，全部满足 `Id = spellId * 100 + spellLv`。这不是只抽取若干看似合理的数值。

具体原行（费用为字段原整数，尚不赋予未经核实的服务端货币/经验结算单位）：

- Id1104001：spellId11040、spellLv1，costMoney=2000、costExp=1000。
- Id1104002：spellId11040、spellLv2，costMoney=2000、costExp=1000。
- Id1104003：spellId11040、spellLv3，costMoney=4000、costExp=2000。
- Id1104004：spellId11040、spellLv4，costMoney=14000、costExp=7000。
- 对照行102801为13500/27000；1101802为1000/500；1104201为10000000/20000000。这些是不同原客户端Id，不是GS技能号的默认映射。

worlddb-spellcost-evidence-20261112.json提供压缩/解压摘要、原行序号、解压后偏移和28字节原行hex，以及7份原源码身份和9段逐行摘录。

## 与已核消费者的精确联系

原 [JinJiePage升级确认](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L618-L653) 和[学习确认](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L679-L714) 查询键为 `spellid * 100 + (spellLevel + extLevel) + 1`，技能缓存不存在时等级项为0。因而在此对象与该源码相适配、UI引用/表项非空等条件成立时，11040的无缓存查询会命中1104001，等级合计为2会命中1104003。这里闭合的是“原始资源行 → 客户端查询键/确认文字字段”，不是一次真实学习交易。

不能再无条件说“未取得auto_spell_cost实际数值”；也不能把这些确认文字使用的字段称为419/418服务端已扣费用、每次施法MP或当前NEW规则应立即照搬的数值。

## 尚未闭合与最小下一步

- 尚无同版本419/418真实服务端处理、余额单位、扣款条件、事务/持久化与成功回执的可靠对应证据。FakeServer、客户端缓存成功回调不补这个缺口。
- 原 `Utils0.Decompress` 实现未定位。本次直接验证目标段的raw DEFLATE结构与完整结束，不声称已审该函数体。原NetBuffer使用BitConverter；小端是这个具体对象经完整行结构验证的解释，不是跨平台恒等声明。
- 该表没有numeric39/42，不等于GS39/42无费用、无技能或可学习。现有39持久L1学习、42尚无writer/授权及registry不认证Peer的边界不变。
- 下一步应先给出同版本技能Id/费用单位与服务端handler的明确映射，再考虑单独实现/测试。当前可复核全部原行与查询键，不需要再下载该对象、改生产或启动游戏。

