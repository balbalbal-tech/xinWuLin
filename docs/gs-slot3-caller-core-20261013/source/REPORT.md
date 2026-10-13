# slot3 caller 0x5302f8：完整静态契约与隔离实现就绪性

## 结论

**完整slot3可以作为下一片隔离恢复：八项全部闭合，没有真实复杂getter缺口，不需要截前缀或用stub补尾部。** 前五项是NPC直接字段读取，后三项是已确认的raw32数组getter。八项cache都是WORD，但存在两种不同的比较语义，必须保留。

- 读取次序：NPC+1814 DWORD → +1818 WORD → +181c DWORD → +1820 WORD → +1822 WORD → attr[2a] DWORD → attr[30] DWORD → attr[90] DWORD。
- selector依次为2f/30/31/32/33/39/3a/3b，全部调用helper53284a，单pair。
- 第2/4/5项作原始16位相等比较；其余五项把cache16符号扩展成32位，与完整source32比较。统一缩成short或统一无符号扩展都不正确。
- 每项先读cache，然后首次来源；只有判异后才再次读同一来源。helper使用第二次来源，不重比较，不预取后续项。
- flag→可选owner resolver的原有读链仍会执行，但返回owner仅存栈、从未使用。不能省略读链，也不能增加“非player/无owner不处理”的限制。
- caller不预检查容量；helper0才停止。前序成功保留，尾项成功/失败均统一退出。caller没有稳定bool返回值。

本轮只读原ELF，产出契约、精确source bytes、静态校验、宽度goldens及独立source oracle/fixtures；未实现production caller、未占SDK、未执行或指令仿真GS、未上传Git/Library、未接Host或NEW32/36。源SHA256：ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。

## 1. 函数及归属证据

动态符号`_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc`的入口0x5302f8、大小743B。完整函数为[5302f8,5305df)，尾后5305df为NOP，下一函数5305e0。不是依赖objdump的“最近符号+偏移”猜测边界。

constructor在52f280从GOT1e8b0a8加载指针，52f287存checker+30，52f28f把+38调整量置0。GOT的R_X86_64_GLOB_DAT重定位指向上述动态符号。GOT文件内初值0不能当成运行时空指针。

本次重新捕获并逐字节检查6个完整函数：slot3、helper53284a、attribute getter4d483a、flag4b9eee、owner resolver5ffb94、pool lookup4d4f3c。caller共16个直接call：flag1、owner resolver1、generic getter6、append helper8。前五项的10次直接内存读取不会出现在call表中，另由逐项契约验证。

## 2. 入口、flag与owner读取顺序

1. 530309检查NPC指针，null在53030e跳5305d8。无source/cache/helper访问、无checker写入；不要求checker.owner非空。
2. 非null先在530314把rbp-18本地owner置null，530323调用4b9eee。后者4b9efa读NPC+138 DWORD，4b9f00返回rawFlags & 200。
3. 外层flag为0则53032f跳530341，仍执行八项。非0于530338调用5ffb94。
4. resolver在5ffba7再次调用flag getter，不能复用外层bool。内层flag为0则直接返回null，不读owner index/global/pool。
5. 内层非0：5ffbb9读取NPC+13c DWORD → 5ffbbf从GOT1e8e4c8取g_GlobalVariable地址 → 5ffbc6从global+12a9e0读pool指针 → 5ffbd2调用4d4f3c。已重新核验global重定位到1f67ea0。
6. pool lookup先判断signed32 index<0；负index不读pool字段，但此前global pool指针已加载。非负则读pool+8 signed32 count，要求index<count；合法才读pool+0数组指针，再读QWORD entry[index]。index0合法，null entry直接返回null。
7. 53033d将resolver返回值存rbp-18，之后无读取。全caller该栈位置仅两次写；没有owner字段访问、owner gate或checker+1a0读取。

owner外层/内层flag不同、index负数、pool边界或null条目都不会改变随后八项的处理规则，前提是实际执行到的内存读取有效。无效pool指针并无原始防护，不能宣称可以安全继续。对象可读性是正常域前提。

## 3. 完整八项

地址、selector和偏移均十六进制。全部cache保存16位。attr的base为NPC+1c0，其4d484f仅执行DWORD[base+signext32(index)*4]读取，无范围/加成/钳制或其它调用。

|序|cache / 读点|来源 / 宽度|首次来源 → 第二次来源|比较点 / 模式|selector / helper调用|
|---|---|---|---|---|---|
|1|+e4 / 530345|NPC+1814 / 32|530353 → 530361|530359 / sx16(cache)比raw32|2f / 530373|
|2|+e6 / 530389|NPC+1818 / 16|530394 → 5303a4|53039b / raw16比raw16|30 / 5303ba|
|3|+e8 / 5303d0|NPC+181c / 32|5303de → 5303ec|5303e4 / sx16(cache)比raw32|31 / 5303fe|
|4|+ea / 530414|NPC+1820 / 16|53041f → 53042f|530426 / raw16比raw16|32 / 530445|
|5|+ec / 53045b|NPC+1822 / 16|530466 → 530476|53046d / raw16比raw16|33 / 53048c|
|6|+ee / 5304a2|attr[2a], NPC+268 / 32|5304be → 5304de|5304c3 / sx16(cache)比raw32|39 / 5304f1|
|7|+f0 / 530507|attr[30], NPC+280 / 32|530523 → 530543|530528 / sx16(cache)比raw32|3a / 530556|
|8|+f2 / 530568|attr[90], NPC+400 / 32|530584 → 5305a4|530589 / sx16(cache)比raw32|3b / 5305b7|

第1/3项先movzx cache WORD到EAX，再movsx到EDX，加载source DWORD到EAX，cmp EDX,EAX。第6/7/8项cache符号扩展到EBX跨getter保存，与完整getter EAX作cmp。第2/4/5项把cache/source WORD分别movzx到EDX/EAX，但最终是`cmp dx,ax`，只比较16位。均是相等判断，不可从CMP推断业务正负范围。

第2/4/5项判异后，第二次来源WORD经movsx EDX,AX传helper，即8000→ffff8000、ffff→ffffffff；高16位虽然不影响helper的低16写入，仍是实际helper实参，应在trace里保留。其余五项第二raw32原样传EDX。

所有项都先读cache再读来源；首次相等不发生重读与helper调用。首次不同则必重读，第二次即使变回旧cache也仍尝试append，不再比较。禁止以“字段最终没变”为由省略。直接字段同样存在两次独立load，不只三个getter项需要此规则。

第2/4/5项读取宽度就是WORD，不能改成DWORD再mask：这可能读取不属于该字段的相邻字节，且破坏读取轨迹，尤其+1820与+1822为相邻WORD。+181a以及+1824之后并不是本slot在该步的读取范围。

## 4. 算术及窄cache重复发送

没有合成属性、乘除、加成、裁剪、饱和或动态getter算术；只有以上明确的符号扩展，helper取低16位写cache/wire。

对第1/3/6/7/8项，稳定source32能收敛的精确条件是：source32 == raw32(signextend16(low16(source32)))。

|稳定source32|成功后的cache16|下次扩展后比较值|下次是否仍判异|
|---|---|---|---|
|00007fff|7fff|00007fff|否|
|00008000|8000|ffff8000|是|
|ffff8000|8000|ffff8000|否|
|0000ffff|ffff|ffffffff|是|
|ffffffff|ffff|ffffffff|否|
|00010000|0000|00000000|是|
|00011234|1234|00001234|是|

对第2/4/5项，全部65536种WORD值成功保存后都能在稳定来源下收敛，包含8000和ffff。不能把其它五项的窄cache持续重发规则套到它们，也不能把它们的16位比较套回raw32项。

这是原行为，不是本轮获准修复的缺陷。本轮不为source32虚构合法范围，也不假定业务永远不超signed16。WIDTH_GOLDENS.json按每项列出65条独立宽度测试向量，供未来实现复核；不是production测试结果。

## 5. helper53284a、容量与失败边界

helper完整为[53284a,5329b1)，5329b1为NOP。53285c读取checker+1bc BYTE，532863按signed8与4比较，<=4才到selector分派。正常count0..4成功，5拒绝；八项都是单pair，因此count4可填第五格。

switch表136d9f0有13个相对项，对应selector2f..3b。2f/30/31/32/33/39/3a/3b有效，其余34..38默认跳532937返回0。out-of-range也到default。容量检查先于selector分派。

每个有效selector写对应WORD cache，然后共用尾部：

1. cache低16写入（5328ad/c2/d4/e6/f8、53290a/1c/2e）
2. 532942重新读count，signextend8，532962写type16到1a8+4*count
3. 53296b重新读count，signextend8，53298d写value16到1aa+4*count
4. 532996重新读count，5329a4写count+1的BYTE
5. 5329aa返回1

正常序列化访问下是cache→type→value→count。不能颠倒为append后才更新cache。helper没有去重。所有正常容量拒绝/default都在第一次object写入前返回0，完整cache、5个物理pending槽和count保持原样。

**负signed-byte count不在正常域。** 原比较会允许所有signed-byte负值并形成负索引，不能宣称原函数安全拒绝128..255原始字节；NEW防护需另列工程差异。

caller本身不读count，不做入口或逐字段容量预检查。即便count5，仍执行flag/owner前奏与cache/来源比较；首次发现dirty还完成第二次来源读取，进入helper后才拒绝。

前七项helper0分别跳5305c5/5305c8/5305cb/5305ce/5305d1/5305d4/5305d7，统一至5305d8。后续项不读；此前成功写入保留，无回滚、清count或跳过失败项。第八项5305c3无条件到epilogue，成功和失败均结束。尾声只恢复栈/寄存器并ret，不统一赋返回值，不能把残留RAX/AL解释为caller成功bool。

如果前序成功正好填count5，而后续项全相等，后续仍全部逐项读取，且无helper失败；“count满即停”的替代实现在此不同。下次调用从第1项开始，无内部失败游标。

## 6. reset与最小完整实现

full reset52f3a2和局部reset52fab2都把e4/e6/e8/ea/ec/ee/f0/f2逐个WORD写0；本次又对16条原始store字节独立验证。具体地址见RESET_REFERENCES.json。局部reset不自动清pending/count或推进slot。cache0并不是强制发送哨兵，来源0相等就不发。

建议最小范围就是完整八项RunSlot3(checker, nullableNpc, rawReadBoundary)，caller返回void；诊断stop原因可由NEW另定义但不冒充原返回契约。复用既有闭合helper53284a。

需要按调用顺序可观察的原始边界：ReadNpcFlags32、ReadNpcOwnerIndex32、ReadGlobalPoolPointer64、ReadPoolCount32、ReadPoolArrayPointer64、ReadPoolEntry64(index)、ReadNpcDirect16(offset)、ReadNpcDirect32(offset)、ReadNpcAttribute32(index)。getter具体边界可复用同源slot1/2接口，但必须保留内层flag再次读取。不要通过一个预填对象snapshot绕过重复读，不要因为owner未使用而用固定null消除真实读取。

**真实getter缺口：0项。** 剩余的是独立集成问题：NPC身份和五个直接字段的真正生产端；三个属性索引2a/30/90与NEW对象的真实对应；flag/index/pool关系及生命周期；scheduler/Host/packet接线。这些没有被本次隔离就绪性证明，Host及NEW32/36继续未接/冻结。不能给未证字段补业务名或默认0，然后宣称原版恢复闭合。

## 7. 核验与交付边界

- CONTRACT.json：八项顺序、宽度、来源、读取/比较/helper/失败地址和完整owner/helper契约。
- EVIDENCE.json：6个完整函数raw bytes、PT_LOAD文件映射、hash；13项helper switch；constructor slot关联；16条reset store；GOT/rela/dynsym/name字节。
- asm/：原ELF静态反汇编。
- DIRECT_CALLS.json：16个直接E8 call，独立按rel32解码目标。
- SOURCE_ANCHORS.json：关键控制流、helper写入与getter/owner边界。
- WIDTH_GOLDENS.json、ORACLE_DESIGN.md、oracle/SCENARIO_PLAN.json：独立oracle设计和固定输入要求。
- oracle/oracle_model.py、source_inputs.json、source_scenarios.json、linked_scenarios.json：在未读production前冻结的独立source规格，1713个单次case及74个连续两次case；oracle自检PASS，但未运行production。真实观测仅为NEW raw-read ports及其实际state_before/注入后state/final state/consumed，不把cache/helper静态内部标签伪装成nativecallbacks。
- oracle/FORMAT.md说明具体接口，尤其direct16/direct32按NPC offset区分，attr按index区分；helper第二WORD参数符号扩展无法由低16最终bytes辨别，必须另做静态源码/IL核验，不能声称回调实测。
- oracle/ORACLE_MANIFEST.json：首次冻结的独立规格/输入/expected身份；快照重新构造不得抄用expected可变区域。
- INPUTS.json：helper/init上游及复用ELF解析器来源hash；没有把slot2的宽度/语义结论复制到slot3。

复算：

`python3 gs-slot3-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream`

默认只读；只有--capture显式重建本目录证据。静态核验PASS并非完整语义形式化证明，更不是Host集成/运行成功。未来production应使用本轮先冻结的独立oracle与真实port回调/完整checker字节做比对，并独立静态审阅cache/helper内部语义。helper不暴露观察点时，不能声称其实参或逐store已经回调验证。
