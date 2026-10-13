# Slot9 trace oracle proposals

这些是从完整 asm 手工选定路径的独立预期轨迹，不是生产 C# 的输出，也不是原 GS 的执行记录。build_trace_fixtures.py 只把明确指定的路径/读值/成功失败组合展开为 JSON；它没有一般性 caller 条件执行模型，不执行原指令。

数值：getter index、WORD、selector、raw32 均为无0x前缀十六进制字符串；count、pair slot 为十进制。INDEX_MAP.tsv首列0..9同时十进制/十六进制一致。

初态构造：填充448 B checker为0xa5，再写pending_count至+0x1bc和十个cache WORD至+0x168..+0x17a；其余所有字节包括既有/未活动pending槽保留哨兵。oracle new_pairs只覆盖对应指定物理slot，并递增count；cache_word_updates以checker相对偏移为键。必须对整份448 B和外侧canary做验证。

trace观测范围：
- player_mask：完整0x4b9eee边界，0或0x200正常值。
- owner_resolver：完整0x5ffb94外部边界，仅player_mask非零才调用。该调用内部自己再读player flag，不允许用第一次flag结果替代。其返回值在caller被丢弃，返回null不阻止随后属性循环。
- getter：唯一实际读取边界，按index及事件先后消耗脚本队列。stage是测试预期注释；不能让生产实现根据stage预先提供两份快照。相同index可能读取一次或两次。
- append5330c8：源码逻辑调用点。可以通过测试内可观测包装或getter轨迹加完整状态推导，不要求生产增加公共trace接口或可替换helper。
- return：仅oracle诊断，不是原函数返回bool/状态码。null、循环完成、helper零返回均是正常返回路径。

比较语义：cache先读WORD、符号扩展成signed32；与第一次getter完整32bit结果比较相等。可将cache转换为unchecked((uint)(int)(short)word)，再与rawGetter32比较。不同才再次getter。第二次值即使已经与旧cache相同也不得重比/取消；交现有helper取低16并缓存/追加。

case next_visit 的初态只规定缓存/逻辑count；若组合测试要证明物理stale-pair保留，应把前一个case的实际整份末态送入CheckerDrain正常完成，再喂下一次slot9，不能用哨兵重建替代该组合断言。

实施时另补NEW异常边界测试建议：首次getter抛出、第二次getter抛出、前项已成功后后项getter抛出、player probe/owner resolver抛出。无未经证明的finally drain/reset、catch重试或前项回滚；这些仅检验管理式编排的未吞异常边界，不声称原C++异常/fault等价。
