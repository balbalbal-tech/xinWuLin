# slot0 广播属性 caller 的静态可实现契约

## 结论

**可推进独立纯核；不能据此直接接到 jian2Code/Host。** 原 GS `0x5318ce` 的18项流程、实际使用的全部 getter/lookup 本体与 indexed append helper 已闭合到明确的、只读的内存边界。本轮没有未知直接或间接 callee，也没有需要猜测的百分比计算。

- 15 个完整函数，3,070 B 源指令，65 个直接调用点，18项type表，3项GOT重定位；`verify_static.py` 全部PASS。只做静态字节、表、调用闭合验证，不是运行原GS的等价测试。
- `0x64e624` 是15个条件的flags重打包，范围0..0x7fff，**不是血条百分比**。`0x5188ba/0x5175e6/0x4d4854` 是直接DWORD读取。
- 比较必须保留“有符号16位cache vs 完整32位结果”，不能统一先截16位。只有index0/16/17使用low16相等判定。index8/9/10/13在判异后再次读取，第二次结果直接追加，不再次比较。
- 无玩家标记或owner查找失败不会让整个slot安全跳过。最早owner字段读取在第9个检查项index7，原代码没有null保护。可以描述早退前缀，不能伪造全NPC安全模式。
- **没有数学/位级闭合缺口；未闭合的是业务生产者语义、对象生命周期、表的动态改写可能性、以及原GS↔jian2Code翻译层。** 不再索要缺失文件，不将这些未知用stub补零。

只新增本目录研究契约、源证据与静态核验脚本；无production、SDK、Git/Library发布，未碰Host或冻结NEW32/36。

## 记法、入口与正常域

地址/偏移/type以0x表示十六进制；index/position是十进制。C=checker，N=传入NPC，P=caller在栈上新解析的player指针，**P不是直接读取C+0x1a0**。A(k)=DWORD(N+0x1c0+4*k)，由`0x4d483a`读取；该getter只是signed32索引寻址，不做范围检查、百分比换算或生产者计算。本文不从objdump最近符号给无名函数推业务名称。

`u32`表示32位模运算；`sx8/sx16`表示符号扩展。实现C/C++版本需显式unsigned运算，不能借有符号溢出的未定义行为模拟机器指令。移位后相加均是32位结果；不能改成OR或给输入隐含8位/4位截断。

`0x5318ce(C,N)`以void行为建模，没有稳定的成功bool返回协议：ret时EAX受最后路径残留影响。N=null在0x5318e6直接返回，不读cache/count，不做任何getter。N非null至少需有效、足够大的读取区域；C需已初始化且可写。计数正常域signed8(C+0x1bc)∈0..5。checker、源对象、manager/table不发生非法别名覆盖；源读取和写入串行且所有实际解引用有效。

完整round要求P可读到+0x92aa0及需要的源字段；VIP内部null和lookup失败是被明确支持的值域。未同步对象失效、负count、无界index、坏指针不是“会安全返回失败”的正常输入。纯核若加安全拒绝，可作为工程保护另记，不能声称等同原分支。

## 1. owner与NPC分支

入口0x5318fb调用`0x4b9eee`读取DWORD N+0x138，取mask0x200。

- 为0：P保留null，继续stage0。
- 非0：0x531910调用`0x5ffb94`，**再次读取同一个flag**。如果这次为0，返回null。
- 第二次flag仍非0：读取signed32 N+0x13c，再从g_GlobalVariable+0x12a9e0取player manager，调用`0x4d4f3c`。
- lookup先拒绝index<0；否则读signed32(manager+8)，若length<=index返回null；否则读QWORD(manager)得到指针数组，再读array[index]。array元素也可能是null，caller不再检查。

最早使用P在`0x531c0d -> 0x5188ba`，读P+0x5fd0+0x38=P+0x6008。因此非player/nullP只有在index7之前因容量失败而返回的前缀可能仍安全。即便count一开始5也不能认定安全：如果前8项全相等，仍会走到P解引用。

外层常规tick的`0x52f74e`由C+0x1a0解析N后调用slot，但没有在slot前再次证明N的0x200标记与反向player映射一致。其已恢复证据只说明设计上的正常player路径，不能升级为全生命周期证明。见已有`../gs-attribute-helper-closure-20261013/init/evidence/52f74e.asm`及init报告。

## 2. 全18项精确契约

每项cache都是WORD(C+0x17c+2*index)。下表按**真实检查顺序**而不是index排序。`s16`列表示sx16(cache)与完整u32表达式逐位比较；`lo16`表示只比较低16位。表中所有公式都保留机器的读取顺序。

|次序|index|cache|wire type|源读取/表达式|比较|判异后重读|
|---:|---:|---|---|---|---|---|
|0|0|+17c|1e|flags(N)，见下一节|lo16|无；传sx16结果|
|1|1|+17e|1f|A(2d)|s16|无|
|2|3|+182|20|A(67)|s16|无|
|3|2|+180|2c|先A(9a)，后A(99)；u32((前值<<8)+后值)|s16|无|
|4|4|+184|21|先sx8(N+d3)，后sx8(N+d2)；u32(前值+(后值<<8))|s16|无|
|5|5|+186|22|A(a8)|s16|无|
|6|6|+188|23|A(c1)|s16|无|
|7|8|+18c|3c|**先读cache**，再A(9f)、A(a0)；u32((前值<<8)+后值)|s16|按同顺序重新读两项并重算|
|8|7|+18a|50|先DWORD(P+6008)，后A(bd)；u32((前值<<8)+后值)|s16|无|
|9|9|+18e|54|**先cache**，再A(105)|s16|重新A(105)|
|10|10|+190|55|**先cache**，再A(106)|s16|重新A(106)|
|11|11|+192|45|先A(e3)，后A(e5)；u32(前值+(后值<<8))|s16|无|
|12|12|+194|52|先DWORD(P+5fd8)，后DWORD(P+5fdc)；u32(前值+(后值<<4))|s16|无|
|13|13|+196|64|**先cache**，再A(17c)|s16|重新A(17c)|
|14|14|+198|66|x=A(17d)；(x&fff)+((x&f0000)>>4)|s16|无|
|15|15|+19a|67|x=A(17e)；同上压缩|s16|无|
|16|16|+19c|80|`0xd13e9e(P+92aa0)`；完整DWORD结果|lo16|无；传完整32位|
|17|17|+19e|81|`0xd13ee4(P+92aa0)`；先截WORD局部值|lo16|无；传sx16局部值|

除index8/9/10/13外，每个stage均先计算源结果，再读cache比较。具体22个首次getter调用、5个条件性再次调用的VA都在`CONTRACT.json`，直接调用源字节在`SOURCE_EVIDENCE.json`。

index8/9/10/13只以**第一次**读取决定是否更新；若第二次值又等于旧cache，仍追加。第二次值不同于第一次时，追加第二次值。即使count=5，这些重读也发生在helper拒绝之前。因此不得全量预取所有字段、提前count==5就返回、或把四项优化成只读一次。

## 3. flags(N)逐本体闭合

`0x64e624`入口保存但从不使用this。caller仍会先读g_GlobalFunction GOT并形成+0x2950参数，不应把原始GOT文件零值当运行时空对象。所有mask通过`0x4d48e2`**每次重新读取**DWORD N+0x1448并返回0/1。

按读取顺序，source mask→输出bit：

`4→2, 800→20, 2000→10, 2→8, 100→4, 4000→40, 8→100`；
然后读BYTE N+d1，**仅等于1**时加1；
接着`20→80, 40→200, 200000→400, 800000→800, 20000000→4000, 8000→2000`；
最后读DWORD N+19d8，非0时加1000。

共13次mask字段读取+2次独立字段读取。15个输出bit互异，结果0..7fff，所以这里的加法等于这些条件bit的OR。但不能据此把可动态变化的13次原始读取折叠成一次snapshot。getter独立被传N=null时返回0；slot入口已经先排除了这个分支。

完全没有除法、乘100、最大生命值、比例clamp、四舍五入或血条特殊0/100规则。A(2d)等字段的生产者可能有业务含义，本次source仅证明“直接读取已有DWORD”；未追所有writer，不能给字段强加百分比语义。

## 4. 三个小getter与VIP两项

- `0x5188ba`: read32(this+38)，slot传P+5fd0，实际P+6008。
- `0x5175e6`: read32(this+8)，实际P+5fd8。
- `0x4d4854`: read32(this+c)，实际P+5fdc。
- 这三者均无null检查、无其他callee、无object写入。

`0xd13e9e / 0xd13ee4`流程相同，末端字段分别+19dc / +19e0：

1. 读QWORD(P+92aa0)。为null返回0。
2. 非null则**再次读同一QWORD**，以第二次指针Q调用`0x4e3452`。此处不能未经证明将Q替换为P。
3. 读signed32(Q+178)，<=0返回null；>0则**重新读取Q+178**作为NPC index。
4. 加载g_GlobalVariable+12a9e8的NPC manager，调用`0x4bb42e`。它与player lookup同构：index<0或者signed32(manager+8)<=index返回null；否则读取指针数组元素。0x4e3452对null元素也返回null。
5. getter收到null NPC返回0；否则直接读取该NPC的DWORD+19dc / +19e0。

两项独立调用、独立解析，不共用上一次查到的NPC，且找到的NPC不必等于slot的输入N。Q+178第一次正、第二次0时，leaf lookup接受index0（如果manager length>0）；不要把上层的第一次>0门槛错误搬成第二次也>0。第二次为负时由leaf拒绝。若首个QWORD非null后被改成null，原函数会解引用null；这种不安全失效不属正常动态read tape。

全部已列getter/lookup只写自己的栈，不改源对象，无network、未知callback或隐藏业务计算。

## 5. indexed append、容量与失败点

helper`0x5331aa`原始table18为：

`1e,1f,2c,20,21,22,23,50,3c,54,55,45,52,64,66,67,80,81`。

GOT 1e8d988经本ELF relocation解析到1e95560。表为DWORD项，wire只取低16。caller传固定signed32 index0..17；helper自己不检查index。

- 先读signed8 count，只有count<=4进入写路径。正常0..4接受，5拒绝返回0；**slot0每项都是单pair，count4可成功**。其他helper的双pair严格`5-count>2`不能套在此处。
- 成功顺序：cache WORD写低16 → 再读count → 读table pointer/table[index] → 写pending type WORD → 再读count → 写pending value WORD → 再读count → BYTE count+1 → 返回1。
- 所有pending偏移为+1a8+4*n的type与+1aa+4*n的value。旧物理槽没有清零。
- caller在该次helper返回0后立即终止，不再读后续stage。失败stage不改cache/pending/count；**之前成功的stage保持成功结果，没有事务回滚**。
- 不变项不调用helper。所以即使count5，caller还可以读过任意多个相等项；在第一个不等项才拒绝。追加到5也不立即终止，会继续比较后续项直到下一次不等或走完。
- 原helper非法负count可能形成负索引；非法index可能先写坏cache再读table，不能宣称安全拒绝。

slot caller本身不推进调度slot、不清pending、不发包。外层tick才推进、构造发送并清count；缓存更新不以网络ACK为条件。

## 6. reset与可直接实现的最小接口

完整reset `0x52f3a2`清18 WORD broadcast cache、count=0；pending物理20 B保留。局部reset `0x52fab2`只清广播index1/2/8，保留其他15项、count/slot/pending。初始值全0不是强制全量哨兵；当前也是0的项首次不发送。沿用既有init证据，不重复大文件。

最小忠实纯核可分为：

1. 18 WORD cache、signed8 count、五个物理pair槽的checker状态。
2. 明确位宽的NPC原始字段/属性数组，player字段，player/NPC lookup的length及指针元素，VIP内部指针与其NPC index。
3. 一个有序、带字段身份的读取接口；稳定快照输入是允许的子域，read tape用于证明重读与门槛次序。getter应依本契约从**原始字段**推导，不能将slot0输出值直接注入当作getter闭合。
4. flags打包、raw32算术、四处条件性重读、两种比较规则、严格的遇首个容量拒绝即停止。
5. 复用已有`0x5331aa`索引helper契约；保持未活动物理pair槽和未访问cache字节。

这是具备全部18项的最小契约，**无需为任一复杂getter设stub**。为了开发拆分先做部分stage可以，但必须标明partial并在未实现项停止，不得补0继续且声称slot0完成。唯一可按需不建的模块是明确调用边界之外的调度、发送、生产者游戏逻辑与Host翻译层。

## 7. 仍未证明的边界

- 原GS业务属性枚举与jian2Code实体/装备/玩家字段的对应，尤其同名/同数字协议跨层关系。不能从原值或wire type号推出翻译。
- raw字段的真实游戏允许范围、所有writer、是否长时维持nibble/byte值域。这里原始32位算术全定义，生产者语义未命名。
- player manager、NPC manager、VIP内部指针的全生命周期和并发同步。显式正常域可以闭合纯核，不能作全服务器内存安全证明。
- GOT遵循本ELF定义时的重定位已核；type表的所有潜在动态写入、运行时替换或别名未全局证明不存在。
- 网络送达、接收端含义、原GS动态运行结果均未验证。没有执行/仿真源ELF，没有“真实GS oracle已通过”的结论。

## 8. oracle设计与复核

`ORACLE_DESIGN.md`说明独立纯规格oracle、原始port轨迹和边界。`spec_oracle.py`及主fixture在读production前冻结：1093场景（1058正常域、35单列仪器probe），每次外部read记录完整448B前状态；另有7链40步/22次caller。`ORACLE_FREEZE.json`与`CHAIN_FREEZE.json`分别记录gzip和未压缩canonical双hash；只落gzip，共约1.15MB。外部port边界明确复用既有Indexed默认table，原helper的table读取保留在规格内部但不计入caller的external读列表。`ORACLE_VECTORS.json`是额外手算锚点。它们都不是运行源程序采样，任何纯核结果也不能声称原GS动态oracle通过。

只读复核（不做全ELF大反汇编）：

`python3 gs-slot0-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`

脚本逐指令连续覆盖校验15段，检查所有直接callee在闭合集合内，验证index参数立即数、全部18个append调用点、44个关键宽度/算术/lookup见证、flags13个mask次序、完整18项table及3个loader重定位；SOURCE_EVIDENCE还保留每个范围与asm的SHA256。引用的旧证据须与本目录一起可读。无未声明的GS执行、GS仿真或SDK测试。
