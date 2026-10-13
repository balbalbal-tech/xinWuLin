# KPlayerSyncCheck 初始化、重置与引用边界

审计源：`SO2GameSvrD.unpacked.elf`（由--elf显式指定），SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。只读静态分析，未执行原 ELF；没有 runtime/SDK/账号配置操作。地址均为 ELF VA，范围右端不含。无精确符号的函数仅依地址命名，不使用 objdump 最近符号推断函数名。

## 已闭合的要点

1. `0x52f1e4` 构造并不是整对象 memset：先初始化 +0x150 容器，`0x52f211` 调 `reset(this,null)`，再将前 0xa0 B 方法表清零并写十个成员函数指针，最后再写 slot=0。
2. `0x52f3a2` 完整 reset 绑定 owner、slot=0、pending count=0，恢复已观察到的全部属性 cache。唯一非零 cache 初值是 WORD +0x146=2。未找到一个“读取了但完整 reset 漏掉”的正常标量 cache。
3. 物理 pending 数组 +0x1a8..+0x1bb 的20 B 不初始化/不清空；它只以 count=0 逻辑清空。另有19 B未写间隙，不得把整对象表示为全零。
4. 另有实质不同的局部 reset `0x52fab2`，由 `KProtocolProcess::C2S_Notify` subtype **0x0e** 调用。它既不改 slot，也不改 pending count；只清31个不同 cache 存储位置。不能将客户端这条请求写成“全量重同步/slot归零”。
5. 全可执行段指令边界扫描及数据指针候选扫描与索引一致：constructor仅1个直接入口引用，完整reset仅2个，局部reset仅1个。无跨函数直接跳入这些函数内部；未发现其地址的静态绝对32/64位指针常量。任意运行时计算的间接调用不能因此全局排除。

## 1. 构造、绑定与真实调用点

- `0x4d9010` 写 KPlayer vtable并逐成员构造；`0x4d9143` 取 player+0x5cf0，`0x4d914c` 调 checker constructor `0x52f1e4`。
- KPlayer constructor直接上游两处：`0x4bbc36`（函数0x4bbbaa的new[]/循环构造，步长0x92e90），及 `0x64a137`（函数0x64a10a的栈上临时KPlayer）。不能把 checker constructor调用等同每次登录。
- `0x52f1e4..0x52f381`：0x52f200构造关系容器；0x52f209使esi=0，0x52f211调用完整reset；0x52f227 memset(this,0,0xa0)；随后写slot0..9指针，第二QWORD均0；0x52f349再次slot=0。0x52f35c起为异常清理路径。
- 完整reset不重写前0xa0 B方法表。其唯一另外的直接调用是 `0x4dafa4`，位于player reset `0x4dacd6`：this=player+0x5cf0，第二参数=player。`0x4cb372` 是0x4dacd6唯一直接上游；0x4cb325取得可用player、返回值非0后执行reset，然后0x4cb462才写owner NPC index +0x178。这里闭合到分配/复用准备路径，不凭此单一静态链覆盖所有账号/场景生命周期。
- checker析构 `0x52f382` 只处理 +0x150容器，没有slot或pending归零；异常与player析构引用不能误计成reset。
- 正常tick唯一直调 `0x4dc7f3 -> 0x52f74e`。该函数的owner读取0x52f75f后直接解引用+0x2fc，不检查owner=null；构造后null状态不可直接进入此正常tick。负link或找不到NPC的早退既不推进slot，也不清pending。

## 2. 完整 reset 的全部存储

具体每个地址/宽度/值见 `INIT_STORES.json`、`INIT_CONTRACT.json`，均有源字节。63条立即数写，62个不同(offset,width)，+0xd4重复写两次。

|范围/位置|行为|
|---|---|
|+0x1a0 QWORD|0x52f3ba存第二参数owner|
|+0xa0 DWORD|0x52f3c5写slot=0|
|+0x1bc BYTE|0x52f41a写pending=0|
|+0xa8 QWORD|0x52f3d3写0|
|+0xb0,+0xb4,+0xb8,+0xc4,+0xc8,+0xcc,+0xd0,+0xd4,+0xd8,+0xdc,+0xe0 DWORD|全部0|
|+0xbc,+0xbd BYTE|全部0|
|+0xbe,+0xc0 WORD|全部0|
|+0xe4..+0x108每2 B WORD|全部0；包含+0xee和+0x104|
|+0x10c DWORD，+0x110 WORD，+0x114 DWORD|全部0|
|+0x118..+0x130每2 B WORD|全部0|
|+0x134 DWORD，+0x138..+0x13e每2 B WORD|全部0|
|+0x140 DWORD，+0x144 WORD|全部0|
|+0x146 WORD|0x52f676写2|
|+0x148 DWORD|0x52f6b1写0|
|+0x150..+0x167容器三指针|0x52f68c执行clear，见下文|
|+0x168..+0x17b，10 WORD|0x52f747 memset20 B=0，slot9 cache|
|+0x17c..+0x19f，18 WORD|0x52f6a8 memset36 B=0，广播cache|

关系容器闭合：constructor `0x53920a -> 0x53942e -> 0x539a78`，在0x539a94/0x539a9f/0x539aab分别写begin/finish/capacity_end为null。先行allocator构造最终0x539eca为空。reset `0x539292`读取begin，再经`0x53950e`将finish置begin（0x53954c）；begin与capacity_end保留。元素destroy链`0x5394e4 -> 0x539b04 -> 0x539d74`最终为空函数，旧元素字节不擦除。故reset保证逻辑空，不保证物理容器存储清零。

### 确认未写的区域

构造完整正常返回后，下列区域未由该构造/reset链赋值：
- +0xa4..+0xa7、+0xc2..+0xc3、+0x10a..+0x10b、+0x112..+0x113、+0x132..+0x133、+0x14c..+0x14f：共16 B，在恢复的正常cache访问中是未引用的对齐间隙
- +0x1a8..+0x1bb：20 B pending pair存储，只有append时写活动前缀
- +0x1bd..+0x1bf：到下一个player成员+0x5eb0前的3 B尾间隙

这不声称分配器从不返回零字节，而是证明本初始化链不保证这些字节为零。没有把NPC对象的+0xd2/+0xd3、owner的+0x178等同checker字段。已恢复正常标量、slot9、广播cache均有初始化覆盖；不能把间隙叫成“缺失属性初值”。

## 3. slot/pending 正常域与清零时点

slot写点为constructor0x52f349、reset0x52f3c5、tick增量0x52f893及越9归零0x52f8ac。正常构造/绑定后，以slot∈[0,9]归纳；tick在**取函数指针之后**才增量和比较>9，不能当成对任意损坏slot的入口保护。构造十slot目标为5318ce,52fc68,52ff94,5302f8,5305e0,530a04,530fb6,53159a,5317c6,5317d4；十个GOT位置的原始文件值均为0，加载器按对应R_X86_64_GLOB_DAT和本ELF dynsym定义解析到上述目标；不能直接将GOT原始零字节当成运行时方法地址。逐项relocation、dynsym和名称源字节见`DYNAMIC_SLOT_POINTERS.json`及源manifest。在正常使用本ELF定义的重定位结果这一边界下，slot指针均为偶数、this-adjustment=0，因此member-pointer的虚表分支不是本构造表的普通行为。

pending除了完整reset外，tick在0x52f952无条件置0，但owner-link/NPC早退绕过这一点。仅1..5时0x52f91d调用builder；>5报警后仍清0。普通helper/caller在count=0起步、各容量分支约束下，得到0..5；这不是对负signed-byte/损坏计数的安全保证。clear不擦pair数组，也不回滚已经更新的属性cache。

full18发送函数0x52f964只读cache，不重置slot/pending。关系添加/移除入口0x5312c8、0x5314a4仅改+0x150容器，本次确认的外部checker地址形成点还含e61b1a/e61c67调用它们；未出现额外slot/pending重置。

slot9正常caller的index仅0..9；helper本身可接受10并写+0x17c，属于超出恢复的普通调用域。此结论不得外推成checker的十项cache实为十一项。

## 4. Notify subtype0x0e 的局部reset

`KProtocolProcess::C2S_Notify` 0x6648f8入口0x664932..0x664957对index<=0只允许subtype0/8，所以0x0e须传入player index>0；随后解析player与NPC并判非空。byte packet+1作为switch值，范围<=0x6e。相对跳表基址0x13ab0c0，entry14在0x13ab0f8，原始字节a7 9e 2b ff，signed位移-13918553，目标0x664f67；0x664f6e取player+0x5cf0，0x664f77调用0x52fab2。此分支本身无立即发送/slot调用。

0x52fab2仅清：
- DWORD +0xb0,+0xb4,+0xb8,+0xc4,+0xc8,+0xcc,+0xd0,+0xd4,+0xd8,+0xdc,+0xe0；+0xd4重复写
- WORD +0xbe、+0xe4..+0x102每2 B
- 广播WORD +0x17e,+0x180,+0x18c（索引1、2、8）

保留：+0xa8、+0xbc/+0xbd/+0xc0、+0x104及之后全部其它scalar cache、关系容器、slot9十项、其余广播cache、owner、方法表、slot、pending count和数组。已清到0的项也仍依后续正常轮询比较；当前值本为0不会因本reset自动补发。

## 5. 引用扫描覆盖与限制

`global-reference-scan.json`：GNU objdump -d扫描ELF全部可执行section共3,888,026条指令行；提取入口与内部直接branch，保留字节及caller。对15个关注入口同时扫描全部文件映射PT_LOAD的LE32/LE64精确地址常量，并查询architecture.sqlite calls/refs（索引仅为交叉核验）。constructor/reset/partial-reset、6个selector helper与slot9/广播helper均无静态精确绝对指针候选；0x5330b2没有直接引用，其余helper调用全部来自各自恢复的slot。不存在跨函数直接branch落入constructor/reset/partial-reset内部。

另检索实际操作数的0x5cf0、0x5d90、0x5eac：得到13处+0x5cf0地址形成，没有直接+0x5d90(slot)/+0x5eac(pending)操作数。json只保留已排除符号标题假命中的操作数见证，不含大全局指令索引。

**边界：**上述“全部”限定该ELF正常反汇编的直接引用、精确静态绝对指针候选与已恢复的成员访问路径。未穷举所有relative data table、运行时算址/间接别名写、不同解码或自修改，所以不声称数学意义上全进程绝无其它间接入口/写入。业务真实数值域、全部第三方脚本行为亦不由初始化证明。

## 6. 可复算证据

`SOURCE_EVIDENCE.json` 保存20个完整小函数及11个上游调用局部窗口，共31个源范围；记录所属函数、起止、PT_LOAD映射file offset、完整source_hex、SHA256及局部asm，共4,666 B。所有asm字节逐项与ELF对应源区间比对成功。另保存Notify完整111项相对表、十个GOT位置及其relocation/dynsym/名称，总共41个数据范围。完整函数与局部窗口在manifest明确区分。正常slot全部cache使用端与helpers侧证据交叉核验；本目录不重复附送整段checker反汇编。仅报告和静态证据/核验脚本，不含运行时实现。

从仓库根运行：

`python3 docs/gs-network-attribute-helper-closure-20261013/init/verify_static.py --elf /path/to/SO2GameSvrD.unpacked.elf`

脚本仅依赖Python标准库及GNU objdump；证据路径以脚本自身位置解析，不依赖本地candidate目录、sqlite索引或SDK。默认逐字节验证全部局部asm、源区间/hash、数据表、静态指针候选，并重新扫描全部可执行section直接引用/内部入口/13处checker形成点。显式`--skip-global-scan`仅运行局部与数据验证，输出会标明全局引用未复扫。输入ELF只读且永不执行；脚本不生成或改写证据。
