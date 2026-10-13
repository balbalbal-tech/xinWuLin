# 原客户端 opcode 65535 独立接收核

## 来源、范围与等价域

来源固定为 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`：

- [Session.cs:160–199](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Session.cs#L160-L199)：普通包直达、同 ID 追加、短片终结、先移组后验头、非递归输出。
- [NetPacket.cs:50–58](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NetPacket.cs#L50-L58)：先读 u32 长度，再读 u16 opcode，最后检查长度下限。
- [NetBuffer.cs:30–38、77–80、230–243、361–425](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NetBuffer.cs#L361-L425)：wpos/rpos、native-endian 读取、追加和失败游标。

文件哈希、Git blob、行号和 golden 身份见同目录 `ORIGINAL_FRAGMENT_RECEIVER_SOURCE.json`。这份核不依赖 `Packet`、业务协议、Unity、Godot、网络、Session、GameConnection 或 Host；不替换普通 FrameCodec。不含发送器、GS 桥、LZ4、ACK、片号、重传、去重、超时、连接关闭、消息队列或 generation 机制。

`shared/OriginalFragmentReceiver.cs` 是新增生产可编译源文件，会被现有 Shared 项目的默认 Compile glob 纳入。隔离的是依赖和调用边界，不是“零生产源变更”或“生产编译隔离”；这份添加没有接收循环/业务入口调用它。

调用者必须已经完成普通帧解析，并已决定当前完整包可以进入接收处理。所有 Receive、查询和 Reset 调用必须串行；输入在调用结束前不得被另一方修改。构造器没有 Session 状态，不能把实例创建或 Reset 理解为原 OnConnected/Idle/Running/Disabled。Reset 只移除本实例所持待组引用和字节计数，不操作连接、其他 receiver 或已交付输出。

可声称一致的是：在完整普通帧、有效数组/游标、LE 主机、资源可容纳、分配/复制成功、串行接收且无外部篡改的源正常域内，inner opcode、应用 unread 字节、同 ID 追加及完成/失败后的组状态一致。不能声称 NetPacket 对象身份、池、GetSize/rpos API、异常类型或真实会话生命周期等价。源协议错误的逻辑失败阶段也逐项保留，但错误类型是 NEW。

原 BitConverter 使用 native-endian。核显式读取 LE，只在原小端支持域比较；不声称复刻大端平台行为。

## 字节与终结契约

传入 Receive 的 body 不含普通帧的四字节外头：

```
普通 wire = u16LE(4 + body.Length) || u16LE(outerOpcode) || body
65535 body = u32LE(groupId) || aggregateSlice
聚合字节 = u32LE(aggregateLength) || u16LE(innerOpcode) || applicationPayload
```

- 普通 body 最大 65531；每个分片均有四字节 ID，所以满片最多携 65527 聚合字节。
- body 恰为 65531 仅追加、等待，绝不根据声明长度提前完成或提前验头。即使聚合头错误，也留到短片才检查。
- body 小于 65531 才终结。先追加，再删除该组，然后读/验大头；只删除该组，其他组保留。
- aggregateLength 包含六字节大头，不含任何 ID 或普通帧头；声明值不是分配长度。
- 同 ID 按调用顺序追加；不同 ID 可以交织；输出顺序是完成顺序。非 65535 普通包可穿插返回。
- 内层 opcode 为 65535 时只返回一次，不递归进入分片识别。
- 可接受的满片形状在聚合长度整除 65527 时需要 ID-only 短片终结。这是接收能力，未证明原发送端会怎样拆片或生成 ID-only 尾片。
- 未完成时复用 ID 仍追加；完成/失败后复用为新组。相同短包可重复交付。重复、丢片或乱序没有额外检测，长度恰相同的内容损坏可被接受。

## NEW owned-buffer 表示

原首片 NetPacket 就是 accumulator，底层仍保留首 ID：完成后 `rpos=10`、`wpos=4+aggregateLength`，应用数据仅是 `[rpos,wpos)`。`GetSize` 返回 wpos，不能直接当 payload 长度。

核用 `Dictionary<uint, byte[]>` 仅存聚合字节，从未将 borrowed 输入数组放入字典。返回 `OriginalFragmentMessage(Opcode, byte[] Payload)` 是 NEW 表示映射；Payload 仅含原 unread 应用字节，不带首 ID 或六字节大头。普通包也复制 body。输出数组与输入、待组、其他输出均无可变别名；非空输出数组的所有权交给调用者。空输出允许共享不可写入内容的零长度数组。Reset 不使旧输出失效。核没有池、归还协议或输出队列。

## NEW 强制资源限额与计量

构造器强制接收四个有限、非负、包含等号的限额，没有默认配置、无限模式或生产推荐数值：

1. MaxPendingGroups：字典组数。短单片也先加入再移除，所以其瞬时组槽同样计入。
2. MaxGroupAggregateBytes：每组聚合字节数，包含六字节头，不含 ID；上限不得超过 Array.MaxLength。
3. MaxPendingBufferBytes：所有字典中 owned byte[] 的实际 Length 之和。精确长度数组没有预留 capacity，因此这里不是忽略 capacity 的逻辑 payload 计数。
4. MaxLiveBufferBytes：单次操作所持可达 byte[] 数据容量峰值，包含旧/新合并数组和正在复制的独立输出。

设追加前所有待组容量为 P，目标旧数组容量为 O，新聚合容量为 N，输出 payload 长度为 X：

| 阶段 | 计量与顺序 |
| --- | --- |
| 初始/追加前 | checked 计算 N=O+suffix.Length；检查组数、单组 N、下一待组 P−O+N；全部先于分配和字典变更 |
| 非空追加或新组复制 | 分配前检查峰值 P+N，旧 O 已包含在 P；分配精确 N、复制成功后替换，待组记 P−O+N |
| 已有组 ID-only | suffix 为零，不分配新聚合，不虚构 P+N 的复制峰值 |
| 短片终结 | 先从字典删除目标并扣除 N；读/验头，此时局部 aggregate 仍活着 |
| 成功头后的输出复制 | 检查其余待组容量+N+X，再分配 X；不会因提前扣除待组而漏计仍活的 aggregate |
| 普通包复制 | 检查 P+body.Length，再复制输出；不改变组字典 |

AppendOwned 是独立且禁止内联的 helper。旧数组局部随 helper 返回离开栈帧；输出分配阶段没有另一个 receiver-held 旧数组引用。复制/替换期间旧+新仍计入峰值。

这四项不是进程物理内存、CLR heap 或 GC 上限。它们不计算数组对象头/对齐、Dictionary 元数据及其扩容临时空间、异常/输出值对象、JIT/栈、GC 尚未回收的不可达旧数组、调用者输入或以前已经交付的输出。组数有限约束元数据规模，但没有声称按字节精确计量这些元数据；Dictionary.Clear 也可保留桶容量。调用者应另行约束输入管线及输出队列。满片不断追加会重复复制整组，最坏累计复制成本二次增长；没有做生产吞吐/GC 压测或性能验收。

所有可预见限额拒绝在相应分配前发生。单组长度的 int checked 加法溢出转为 NEW LengthOverflow。long 预算表达式也使用 checked；在 int 组数和 Array.MaxLength 的有效状态不变量下不会溢出，因此没有另行包装这类不可能由合法 API 状态触发的溢出。真实 CLR 内存不足等错误不被包装成已证明可恢复的结果；不能因为有字节门禁就保证分配一定成功。

## 错误阶段与组状态

`OriginalFragmentException` 是独立 NEW 类型，不默认接入任何 readloop catch。它带 Failure、可用时的 GroupId，以及仅用于源映射的 OriginalPacketReadPosition。后者不是一个实际公开读游标。核不选择断开、清全组、重试、降级或继续接收策略。

| Failure | 源对应/NEW | 报错时目标/其他组 |
| --- | --- | --- |
| ShortGroupId，body0–3 | 源读 ID 失败，源 rpos0 | 尚未访问字典，全部保留 |
| ShortAggregateLength，聚合0–3 | 源读 u32 大头失败，源 rpos4 | 目标先添加/追加再移除；其他组保留 |
| ShortAggregateOpcode，聚合4–5 | 源 u32 已读，u16 失败，源 rpos8；即使声明<6也先报此错 | 目标已移除；其他组保留 |
| AggregateLengthBelowHeader | 两字段已读，源 rpos10，NetPacket:56 | 目标已移除；其他组保留 |
| AggregateLengthMismatch | 两字段已读，源 rpos10，Session:194 | 目标已移除；其他组保留；包括0xffffffff，不按声明分配 |
| BodyExceedsOrdinaryFrame | NEW 外部 API 拒绝源真实普通帧域外 body>65531 | 全部保留 |
| PendingGroupLimit/GroupByteLimit/PendingByteLimit/LengthOverflow | NEW 追加前门禁 | 全部保留，输入未加入/追加 |
| LiveBufferByteLimit，追加/普通复制阶段 | NEW 分配前门禁 | 全部保留 |
| LiveBufferByteLimit，输出阶段 | NEW，短片已移除目标且协议检查通过后 | 目标保持移除；其他组保留，不产生输出 |

NEW 限额拒绝可以先于源本来会发生的协议错误，例如组槽耗尽时收到新的坏短片。只有足够资源下的协议失败阶段才与源比较。原 ArgumentException/ArgumentOutOfRangeException 没有被原接收回调统一捕获的证据；本纯核测试中捕获受控错误后继续调用，不表示原客户端会继续处理下一包。

## 测试与集成边界

`tests/OriginalFragmentReceiver` 是无包依赖的 .NET 8 console test。固定 24 个输入配方/哈希与 29 条原静态 golden 保持原样；SourceOracle 独立转写并先于核实现运行，保留原首片 ID、GetSize/rpos 及对象身份断言。它不是原客户端执行，也不运行原池、网络或完整引擎。

候选核对照 27 条核心/Reset 投影。两条纯 Disabled/重连 Session 轨迹只在 SourceOracle 中验证，不能计作核心生命周期覆盖。另测 ID0–3、大头0–5、字段读取先后、非均匀二进制跨边界、全/短/ID-only、多个满组交织、重复/漏片/ID复用、Reset、输入/输出所有权，以及四项限额等号/超1、append旧+新峰值、终结时其他组+aggregate+输出峰值。int 溢出用无分配内部算术探针验证，未分配极限数组。

调用方未来集成需要单独确定连接代/取消/EOF隔离、错误映射与连接处置、输出队列限额，以及真实 ordinary FrameCodec 与业务消费边界。此文件没有为这些问题提供假初始化、假映射或自动接线；不能据接收核存在认定某个野外断线原因已经证实。
