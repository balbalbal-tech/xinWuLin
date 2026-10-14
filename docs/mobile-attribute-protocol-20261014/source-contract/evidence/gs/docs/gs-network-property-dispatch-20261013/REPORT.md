# GS 属性、生命与死亡/重生同步：静态闭环补充

## 结论与证据边界

本报告仅来自 `SO2GameSvrD.unpacked.elf`，SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。只读二进制/索引、局部 objdump 和派生模型测试；不执行 GS，核验不修改 runtime。地址均为 ELF VA。objdump 的“最近符号+偏移”标题不等于该函数真实名称；下文以地址为准，只有实际符号明确时才命名。

核心链已闭合：Region 玩家循环 → 玩家更新 → 一次检查一个 slot → 当前 getter 与该玩家持有的 cache 比较 → 容量允许时更新 cache 并追加 pair → 当次检查末尾发送 S2C 0x34 → pending 清零 → 独立网络缓冲/flush。生命当前值/上限在本人专用 slots；旁观者已证路径是有损 HP 比率、伤害事件、动作命令和对象状态，不是逐观察者绝对生命 cache。

## 1. cache 身份、初始化和调度

- 玩家内嵌 checker 在 `player+0x5cf0`。`0x4daf93..0x4dafa4` 把其地址及 player 本身传给 `0x52f3a2`，`0x52f3ba` 写 `checker+0x1a0=player`。
- `0x52f3a2` 将 slot `+0xa0`、pending count `+0x1bc`及本报告的六个生命/资源 cache 置零（其它字段不一概为零，例如+0x146置2）；`0x52f695` 对 `+0x17c` 的 36 B 广播 cache 清零。它是每个源玩家一份 cache，不以接收者为键。零值也是真正初始 cache，不存在已证的 invalid/force-full 标志。
- 构造 `0x52f1e4` 写十个 16 B C++ member-function-pointer 槽，第二 QWORD 均 0。顺序见 `CONTRACT.json`。
- 主链 `0x67b442 → 0x6e7f4e → 0x6d9762 → 0x6ce6a4`。Region 的 NPC 模拟在玩家循环前；`0x6ceda7` 取 `Region+0xc8` 链，节点 `+0x18` 为 player index，`0x6cede9` 解析，`0x6cedf8` 调 `0x4dc0c2`，`0x6cee0f` 前进。局部证据 `evidence/6ceb90-player-loop.asm`。
- 正常玩家更新 `0x4dc7f3` 调 checker；缺失 NPC、`player+0x8720c` 的 bit 0x10、退出/状态/倒计时分支会绕过它。不能声称每个玩家每个全局 tick 都执行。
- `0x52f74e` 先检查 owner link `+0x2fc >=0`（`0x52f76e`），再解析 owner NPC index `+0x178`，空则返回（`0x52f7a6`）。这些早退不推进 slot。
- `0x52f880` 只调用当前一个 slot；`0x52f893` 加一，`0x52f8a3..0x52f8b3` 大于9归零。十次合格调用才绕一轮。若用前期已证默认目标18Hz作估计，理想重访约10/18秒；不是所有字段的最大延迟保证。

## 2. diff 与容量：何时重试、何时不重试

这里的 diff 是 getter 当前值 != cache 的比较，不是已恢复的全局 dirty bit 集合。多数检查先读一次比较、不同再读一次传 helper，故不是统一时刻的原子快照。

1. 通常 helper 先用有符号 byte count 检查 `count>4` 则失败。
2. 正常调用域内，单 pair 先更新 cache 再追加；双 pair 先写高 pair 并加 count，再更新 cache、写低 pair 并加 count；0x53326c 三 pair 先更新 cache 再逐对追加。容量拒绝不改 cache/pending，slot 结束本轮余下检查。完整顺序与边界见[helper 细化报告](../gs-network-attribute-helper-closure-20261013/helpers/REPORT.md)。
3. 下一次访问同 slot 从第一项重新比较，不保留“上次处理到第几项”的游标。未被容纳的项在仍与 cache 不同时再尝试；期间变化可合并/消失，不是事件队列，也没有已证防饥饿机制。
4. `0x531ff6`、`0x532334`、`0x532b2e/selector0x47`及`0x532e00/selector0x1c,0x60`中的双 pair 分支均要求 `5-count>2`，即正常 count 至多2才接收；尽管实际仅写2对，恰好只余2个位置仍拒绝。
5. `0x53326c` 要求 `5-count>3`，即 count至多1才接收；实际写3对。
6. 例：slot1 第一项 NPC+0x1800 变化会写3对，随后 HP 双 pair 因仅余2位置而失败，HP/cache保持旧值，下轮再试。若第一项每轮都变化，后续项可持续被推迟。

`0x52f8c1..0x52f8d2` 仅对 `1<=count<=5` 调 builder；检查后 slot 已推进，因此 `nextSlot==1`（`0x52f8de`）正好表示刚执行slot0，设广播=true。`0x52f91d` 调 `0x64c262`，`0x52f952` 无条件清 pending。没有发送结果/ACK 驱动的 cache 回滚。因此“容量不足后重试”不能泛化为“发送失败后重试”；接收者被过滤、广播预算未覆盖或网络回调失败，也未发现本链逐观察者补发。

## 3. S2C 0x34、slots 和精确生命/资源字段

`0x64c262`：`+0 u8=0x34; +1 u32LE=length-1; +5 u32LE=NPC+8 ID; +9` 起 N 对 `(u16LE type,u16LE rawValue)`。长度 `9+4N`。本 checker 普通 drain N=1..5；这不是此 opcode 的全局最大值，另有 N=18 的全量子集路径。

|slot|函数|输出路径|
|---|---|---|
|0|0x5318ce|18项广播子集的变化；pending 0x34 AOI|
|1|0x52fc68|本人当前HP/内力及其它值；pending 0x34|
|2|0x52ff94|本人上限/体力及其它值；pending 0x34|
|3|0x5302f8|本人标量；helper 0x53284a|
|4|0x5305e0|本人标量；helper 0x5329b2|
|5|0x530a04|本人单/双 pair；helper 0x532b2e，selector0x47为双 pair|
|6|0x530fb6|本人单/双 pair；helper 0x532e00，selector0x1c/0x60为双 pair|
|7|0x53159a|关系检查自身直发 S2C 0x88/13B，不经pending|
|8|0x5317c6|空函数|
|9|0x5317d4|attr[0x191+i], i=0..9 → type0x72+i；cache+0x168+2i；pending|

slot3..6 的业务枚举不在本报告强行命名，完整局部指令已随附。slot9 常量来自 `0x1e955b4/0x1e955b8/0x1e955bc`。其 cache WORD 被符号扩展后与 getter32比较；单pair写入不等于属性本身只有16位。

|语义|NPC attribute编号|slot / cache offset|wire type 顺序|位操作/证据|
|---|---:|---|---|---|
|当前HP|0x02|1 / +0xb0 DWORD|0x12,0x13|32位原始比特的高16、低16；52fcf9比较，52fd44调用531ff6|
|最大HP|0x01|2 / +0xc4 DWORD|0x10,0x11|高16、低16；53002c调用532334|
|当前内力|0x0f|1 / +0xb4 DWORD|0x16,0x17|高16、低16；52fda5|
|最大内力|0x0e|2 / +0xc8 DWORD|0x14,0x15|高16、低16；53008d|
|最大体力|0x10|2 / +0xcc DWORD|0x18|只写低16；5300ee|
|当前体力|0x11|2 / +0xd0 DWORD|0x19|只写低16；53014f|

语义证据：命名 `AddLifePoint` 0x713d2c 用 attr1-attr2 限制生命恢复；`AddNeiLiPoint` 0x714138 用 attr0x0e-0x0f；`AddStaminaPoint` 0x714636 用 attr0x10-0x11。本表描述原始比特传输，不能从 helper 入参宽度自行补上 signed/unsigned 业务范围。

slot1 特殊首项：源 `NPC+0x1800` 按 QWORD 读取并与 `checker+0xa8` QWORD 比较。helper `0x53326c` 在 `0x5332ca` 缓存完整64位，却只发：
- type0x0a = `(v & 0x0000ffff00000000) >> 32`（0x53330e..0x53332f）
- type0x0e = `(v & 0x00000000ffff0000) >> 16`（0x533385..0x5333a2）
- type0x0f = `v & 0xffff`（0x5333bf..0x533418）
这条序列确定不包含bits48..63；尚未证明字段真实业务域是否原本仅48位，不能称“完整64位属性同步”。仅高16位改变也会触发三对重复低48位输出及完整QWORD cache更新。

slot1检查顺序还包括 player+0x87180→type0x1a，attr4/3的折算组合→type0x1b，attr0x17→type0x40，attr0x44→type0x41。折算业务单位未命名。slot2随后 attr0x1f/0x1e/0x21/0x20 → 成对0x24/25、26/27、28/29、2a/2b。

## 4. self、AOI 与 full18 的区别

`0x64c262` 的 self 分支要求 NPC player flag `(NPC+0x138)&0x200`（0x4b9eee）、0x5ffb94解析owner非空且owner NPC index不为0，最终 `0x64c3f3` 按 owner link 直发。绝对HP/内力/体力在上述checker路径只走这个分支。slot0 的18项不含这些绝对资源值。

slot0 table `0x1e95560` 的18个DWORD，按cache索引为：
`1e,1f,2c,20,21,22,23,50,3c,54,55,45,52,64,66,67,80,81`（全为hex）。cache是 `+0x17c+2*i`，实际比较顺序是 `0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17`。原始来源映射见CONTRACT。许多WORD cache比较用符号扩展；不能推断越界输入自动规范化。

slot0 drain的 `0x64c37d → 0x64844a` 是当前Region+8邻Region，遍历预算100。`0x6d1478` 的Region+0xc8玩家链通常要求 `(link>=0 && !flag4) || receiverNPC==sourceNPC`，然后逐收件者modifier0x650380再发送；预算按遍历递减，不是只按成功发送递减。另遍历Region+0xf8辅助接收者链：对象+0x150>=0且+0x198!=0，按+0x150发，无同样modifier。辅助对象业务名未恢复，不能把全部接收者笼统写成“在线玩家”。AOI是否可见/迁移/移除的更完整条件见 `docs/gs-network-visibility-lifecycle-20261013/REPORT.md`。

`0x52f964` 全18对：N=18、81 B、lengthMinus1=80，直接给传入目标player link。它取同一checker的18个cache值（0x52fa53），不是当场读NPC getter，也不推进slot/重置cache/强制补全。当slot0尚未检查或因容量跳过时，可能传旧cache或初始零。Notify subtype0的调用链在 `0x664bbc →0x6495a0` 详情、`0x664bdc→0x60ce14` 状态、`0x664c20→0x52f964` 广播属性子集，见 `docs/gs-network-first-world-sync-20261013/REPORT.md`；不能称为全角色全部属性。

slot7关系变化：`0x53159a` 遍历checker+0x150容器，改变时更新entry+0x80，在0x5316fa构造 S2C 0x88：+1/+5两项经0xf566e9取得的32位键，+9关系raw32；0x531772按owner link发13B。键业务名未完全证实。该0x88是发出方向，与C2S incoming opcode/长度目录必须分开。

## 5. 旁观者生命与独立事件

既有最小状态0x25/17B、0x6d/9B，以及详情0x24，写 attr2/attr1 的8位有损HP比率；精确整数公式来自最小状态builder（0x64a1ae；相关对象发送链见 `docs/gs-network-first-world-sync-20261013/REPORT.md`）：A=最大HP，B=当前HP，A>10000用`(B/(A/100))&255`；0<A<=10000用`(B*100/A)&255`；否则0。整数运算与溢出边界应依指令，不擅自改为浮点round/clamp。Region最小状态是摊销轮询，非每实体每tick全量。

`DamageLifeDirectly` 0x7297b4 是另一个明确见证：允许该分支且扣减>0时，0x729845先调整attr2，随后0x72984a构0x35，0x7298a5 AOI发送。布局：+0=35，+1 NPC ID，+5本次扣减raw32，+9类型（该分支NPC+0x15c==5为0否则2），10B。因此伤害事件与绝对HP有不同数值语义和发送时点。此函数内未见直接调用死亡转换；不展开伤害算法。

自有完整状态0x23/273B（0x648bae）另有六个绝对资源字段：+31 maxHP32、+35 HP32、+39 max内力32、+43 内力32、+47 max体力低16、+49 体力低16。写点648e71..648f19。完整结构及未写孔洞继承 `docs/gs-self-state-20261013/SELF_STATE_CONTRACT.json`；本次只复核相关资源字段。

## 6. 死亡与重生不是仅靠0x34

### 死亡动作

- `0x5aa094` 正常NPC tick在0x5aa980读attr2；生命<=0的合格路径于0x5aaa32队列加入 command8，0x5aaa6a消费队列。
- `0x5af3cc` 要求有队列项且0x5ae9ee资格通过，然后0x5af494调用执行器0x5ae43e。相对跳表VA0x1387714的[8]→0x5ae673，0x5ae6a8调用死亡处理0x5b6bfe，随后该命令分支把成功返回设1（0x5ae6c9），并不透传死亡处理返回值。
- 0x5b6bfe具有OnDeath/event_player_death证据；普通分支0x5b6ee6设置state5，0x5b85c8把attr2置0；0x5b86a5/6b6清1358/135c；0x5b86c7置18ac=54、0x5b86d8清18b0。特殊逻辑/回调失败等分支可恢复状态/早退，不能把此序列套在每种死亡上。
- 消费器执行成功分支最终走标准S2C0x26命令builder0x64935a：非player位于0x5afb01；player还需owner非空、owner+0x5b20 != NPC ID，位于0x5afa98。command8不走仅command3/25的中间重写。此处有既有动作包，不应凭空新增死亡opcode，也不能把执行器成功等同所有死亡副作用均成功。

### 进入重生等待与到点执行

动作member表VA0x1c225c0：state5→0x5bf086，state6→0x5bf1e6。state5 callback在`18b0>=18ac`（0x5b55b6）、state仍5、NPC type+15c !=5时，0x5bf1af调0x5ba0e0。command9的跳表[9]→0x5ae705也调0x5ba0e0。

0x5ba0e0拒绝type13；正常路径把18ac设为globalTick+18c0，18b0清零，并于0x5ba32d设state6。state6 callback先0x5bf203调用0x5b55e4，条件严格为globalTick>18ac，未到点不执行恢复。

- PLAYER分支（0x5bf24d判player）：依据多个条件恢复HP/内力，存在满值、部分值/1及重定位分支，本次不把它们简化为统一恢复比例。清理/0x5bf80d进入idle后，可调用OnRevive（0x5bf85d）；接着0x5bf877调用0x648bae给本人完整0x23，再0x5bf8a9调用0x64f77a发S2C0x32/subtype0x1a/6B。这个player分支跳过下面非player的0x4c广播。
- NONPLAYER分支（0x5bf8b3）：0x5bf8dd将attr2置为NPC+0x1808，清NPC+138 bit2；0x5bf938先向旧AOI发送0x29/9B。随后计算位置，0x5bfbd9调用0x6401f0（最后两个参数1,1；该重定位函数内仍有资格/坐标/区域分支；旧Region有效且参数r8d非零的分支又在0x640414发送0x29），0x5bfbe8进入idle，可OnNpcRevive（0x5bfc40），最后0x5bfc86 AOI发0x4c/6B，+1 NPCID、+5=1。不能忽略重定位函数自身可能发包及失败条件；这里陈述本层调用次序，不保证网络到达次序。

尸体相关命名函数：NpcCorpseRevival0x72b188增加1358，结果>0才发0x29；NpcCorpseClear0x72b202拒绝player/非state5或6，增加135c后>0发0x29；CollectCorpse0x72b6b4同样资格，增加135c与1358后发0x29。它们本身不是释放NPC/完整复活流程；0x29尾四字节本地builder未写，未知。Region精简同步对这些state和计数的过滤见 `docs/gs-network-visibility-lifecycle-20261013/REPORT.md`。

## 7. drain 与 socket flush 分层

属性pending在每次合格checker调用末尾drain；callback经0x485df4→0x49b88e→0x4a6906入连接缓冲（start+18、tail+20、end+28）。空间不足时0x4a6a76→0x4a6c74可触发发送；不能把0x34构造时点直接当成系统调用/线到达时点。

另有外层统一flush：0x4538c8调0x67b442，其0x67b826返回global+0x1c，0x4538d4存调度对象+0x10；0x453e17取该值，低bit为1时0x453e2b调用0x48643c(-1)。这说明选定外层路径按返回逻辑tick奇偶flush，不证明网络永远精确9Hz，也不排除其它flush入口。

## 8. 未闭合/不可越界项

- 不能以本checker未出现某包证明整个GS不存在其它资源广播；只界定已复核路径。
- 全部属性业务枚举、slot3..6所有字段的命名、关系0x88的两键业务名、NPC+1800的真实数值域未恢复。
- 未证明所有死亡特殊分支、脚本回调与人工复活请求的完整玩法规则；未实现技能或伤害算法。
- cache不是每观察者完整状态，不提供seq/revision/generation/ACK，也未证网络失败重试。
- 0x34 pair数、0x23固定包、0x35事件、0x26动作、0x29移出和0x4c子状态必须按实际方向/路径分开；不能把C2S目录当S2C约束。

## 9. 复算

从仓库根运行 `python3 docs/gs-network-property-dispatch-20261013/verify_static.py --elf <原始ELF路径>`；也可从任意cwd给出脚本路径与ELF路径。ELF不随文档分发。普通核验只读；只有显式 `--write-evidence` 才重写脚本旁的EVIDENCE.json。验证原ELF SHA、每个附带asm指令字节与PT_LOAD映射的源字节一致、十slot指针和广播/动作/命令表、关键分支见证；运行容量/重试/位拆分/包长/slot轮换的Python派生模型测试。模型测试只是恢复逻辑的可复算例，不是运行GS或抓包实测。`evidence/`存放66份局部asm，`EVIDENCE.json`列局部范围和字节hash；`CONTRACT.json`列核心字段与来源。
