# 原生 GS NPC / AOI 同步静态证据

范围：仅静态反汇编 SO2GameSvrD.unpacked.elf（版本与输入SHA见 [GS来源](REPORT.md#来源与版本边界)）；未执行 ELF、未改生产。地址是本 ELF VA，以下长度为游戏消息长度，不包含尚未证明的传输层包头。objdump 缺失符号时显示的“最近符号+巨大偏移”不是函数真实名称，应以函数起始地址为准。

## 直接结论

1. 0x64a1ae 是带位置的最小 NPC 构包器：opcode 0x25，17 bytes；0x64a790 为不带位置最小包：opcode 0x6d，9 bytes。两者支持目标连接号 >=0 时直发、<0 时区域广播。
2. 0x6495a0 是详细 NPC 包构包器：opcode 0x24，实际发送 `300+strlen(npc+0xac)` bytes。名称从消息 +299 开始。不能把其简单叫“所有进入视野事件主动发的整包”。已找到的是 C2S_Notify subtype 0 请求补全路径。
3. 广播 0x64844a 确实遍历主体所在 Region 加其 8 个有效邻区，非全服广播。Region sender 0x6d1478 遍历玩家，按消息 opcode 调用 per-recipient modifier 后调用发送回调。
4. 原生代码明确存在压缩位、名称字节串、NPC ID、格子/固定点坐标以及 subtype 请求补全。它不是 Unity RPC 对象序列化协议。若重建采用 Unity RPC，必须显式转译语义；不能把这里的裸二进制包直接交给 RPC 解码。
5. 退出视野/删除的精确 opcode 本轮没有达到证据标准；不能编造 despawn 包，也不能声称原版没有退出消息。

## 0x25 / 17 bytes 带位置最小包

构造 0x64a280 写首字节 0x25；0x64a623/0x64a647 将长度 0x11 给广播；0x64a681 将同长度交给直发回调。NPC getter 0x4b9eca 确认读取 NPC+8 的 DWORD。

| 消息偏移 | 宽度 | 可证数据 |
|---|---:|---|
| +0 | u8 | 0x25 |
| +1 | u32 LE | npc+8 ID |
| +5 | u32 LE | X + (Y << 24)，32位截断 |
| +9 | u32 LE | ((Y & 0xffff00)>>8) + (ratio8<<16) + ((npc[0x94]&63)<<24) + flag16*0x40000000 |
| +13 | u16 LE | 紧凑属性/状态/关系标记 |
| +15 | u16 LE | attr[0xc1] 的特定位及相关状态 |

X/Y 来自 0x640600 -> 0x6d99d0。已证坐标计算：X=Region[+0x168] + (npc[+0x80]<<5) + arithmetic_shift(npc[+0x8c],10)；Y=Region[+0x16c] + (npc[+0x84]<<5) + arithmetic_shift(npc[+0x90],10)。npc+0x74 是 subworld index，npc+0x7c 是 region index。有效坐标下可据此反解 X24/Y24；负数和边界需照原版截断语义处理。

ratio8 的精确公式：A=attr[1], B=attr[2]；A>10000 时 `(B/(A/100))&255`；0<A<=10000 时 `(B*100/A)&255`；A<=0 时0。很可能是生命百分比，但本轮仅凭结构不把 attr1/2 的语义当作已命名事实。

+13：低3位为 attr[0x9b]&7；bit4 为两个检测(5,6)均为零；bit6 对应原 NPC flag 0x200000；bit3 与玩家 flag4 有关；bits8..11 是 NPC+0x133c 或 getter0x5cdbf8 的低4位，分别用bit13或bit12标记分支。+15 bit0来自attr[0xc1]&2，attr[0xc1]&0x4000时还放入 getter0x5d0d24低4位<<1。

NpcSyncMinModifier 0x64a6a0 不创建包，仅改 +13：关系查询返回8时置0x20清0x80；返回4时置0x80清0x20；其余或主体=观察者时清0xa0。查询使用双方 NPC+0xd8 的对象标识。不能仅凭数值8/4命名友好/敌对。

## 0x6d / 9 bytes 无位置包

构造0x64a862，发送长度证据0x64aacb/0x64ab05。

+0=0x6d，+1 u32=npc+8，+5 u32打包：ratio8；npc[0x94]&63移8；flag16移14；两个检测5/6均零移15；attr[0x9b]&7移16；NPC flag0x200000移19；getter0x5cdbf8低8位移20；玩家flag4移28。

NpcSyncMinWitoutPosModifier 0x64ab20：关系8 OR 0x20000000；关系4 OR 0x40000000。注意它仅 OR，不像位置版清理旧关系位；逐观察者复用 buffer 时必须复核原函数分发上下文，不能擅自改为同一段逻辑。

## 0x24 全量与 C2S 请求路径

0x6496e3 对 npc+0xac 调 strlen，0x6496e8 加300；0x6496f3减1后先截uint16，再扩展为u32写包+1。0x64a0e9按原总长发送。因此包+1代表 total-1，并不是payload-only长度。

基础稳定字段：+0 opcode；+1 u32 lengthMinus1；+5 u32 npc ID；+9/+13同0x25的坐标压缩与ratio/方向区；+19 u32=npc+0x1380；+23 u8=npc+0x15c；+24 u8=npc+0xd0；+60=0x5a1cd6返回值；+61 attr0x99低字节；+62 attr0x9a低字节；+63 u16 attr0x2d；+65 attr0x9f低字节；+66 npc+0xd2；+67/71/75/79/83分别读取npc+0x12f4/12f8/12fc/1300/1304。后续大量外观/玩家附加字段有条件分支和数组，不能直接由单条写入推断最终完整结构。

+267是npc+0x1360复制的32字节字符串；+299是npc+0xac复制的名称（最多32字节，最后置0）。包发送长度到名字末尾NUL，名称编码未经确认，不能假设UTF-8。

C2S_Notify 0x6648f8 在消息+1取 subtype，跳表基址0x13ab0c0；表项0指向0x664a05。普通玩家路径从消息+2读DWORD，经0x4cde1e查询NPC，成功后0x664bbc调用0x6495a0；特殊负玩家路径经0x64140a查找后0x64a10a包装调用同构包器。外层 C2S_Notify opcode 需接总协议分发表确认，本报告不猜。

这支持“发现未知NPC ID后请求完整资料”的两阶段协议设计，但客户端收到最小包是否一定自动请求、失败重试/超时如何处理仍需客户端代码或抓包证明。静态直呼图不覆盖所有间接调用，故不能从目前两个 direct xrefs 推导绝对唯一入口。

## AOI 与周期刷新

0x64844a读取NPC的subworld/region，访问subworld结构步长0xc70，Region步长0x1f88；先调用当前Region的0x6d1478，再循环8个邻区索引（Region+0x128起），负索引跳过。默认限制参数100，位置包当npc+0x15c==6时为1024；该参数按发送遍历递减，不应未经验证称为距离。

0x6d1478 对每个接收玩家先调用0x650380(opcode,buffer,sourceNPC,receiverNPC)执行注册的modifier，再从 g_GlobalVariable+0x130b20读取回调，用 player+0x2fc的连接号发送。直接调用分支没有该逐观察者处理，和AOI广播路径不可混淆。

0x6ce6a4 是区域循环的有力候选：NPC链表遍历、按Region+0x1f70/2匹配当前序号且计数器为奇数时进行补充最小同步；非特殊种类调用0x64a1ae(-1)。计数达到2*链表数量归零。这是轮询摊销刷新，不足以推导毫秒频率或进入视野瞬间行为。

另外特殊构包器0x64abac为0x40/25 bytes；0x64acea为0x7e/21 bytes。后者在npc+0x15c==14分支使用，不应把所有NPC强行当0x25。

## PlayerSyncCheck 不是 AOI membership

CheckBoardCastElem 0x5318ce读取当前属性，与this+0x17c..0x19e的18个u16缓存比较；发生变化则调用0x5331aa(index,value)。此helper把类型/值追加到this+0x1a8处每条4字节的队列，并增加this+0x1bc计数；计数>4拒绝追加。故已证每批最多5条的属性增量队列，不能仅看函数名称把它叫进出视野管理器。原审计保存了CheckSyncElem1..9反汇编，但其最终消息发送链尚未完全复原；该组探索反汇编不在本次最小发布范围。

## 待补证据

- 原生客户端S2C处理器、未知ID补全请求和移出视野清理。
- C2S_Notify外层opcode、精确接收长度表。
- Npc template/resource ID字段和外观字段最终覆盖顺序。
- 属性增量队列最终opcode、实际tick频率。
- Unity RPC版本的接口/参数序列与原生转换层对照，需独立客户端材料。

原审计关联证据文件：npc-sync-builders.asm、npc-modifiers.asm、npc-coordinates.asm、npc-coordinate-transform.asm、npc-full-request.asm、npc-region-broadcast.asm、npc-region-sync.asm、npc-sync-checks.asm、npc-more-sync.asm。本次仅发布该NPC报告，上述NPC探索反汇编未随附；随附14份关键函数反汇编属于 [登录技能/发送缓冲链](REPORT.md)，不应充当本节全部地址的证据。其他探索反汇编不能仅按文件名当结论（例如npc-remove-path只是候选，未证删除）。已披露的缺口保持开放，详见 [发布范围](../README.md)。
