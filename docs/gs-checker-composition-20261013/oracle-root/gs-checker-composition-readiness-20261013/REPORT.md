# GS checker 组合核就绪性审计，2026-10-13

## 结论

**已有源证据足以设计“真实各 slot caller → 单槽推进 → 0x34 构包/路由边界”的隔离组合核，但当前已测模块不能不经适配便宣称端到端恢复完成。** 本轮只读现有源码/汇编和原 ELF 数据，新增本报告及静态核验文件；没有实现或修改 production，没有 SDK、原 GS 执行/仿真、Git、Library 或 Host 接线。

必须补的是**可审计的状态/读取适配代码和组合验证**，不是让测试桩提供已经算好的属性差异、关系值或成功包。最重要的四项：

1. slot1..6/Scalar/three-pair 的独立 `ref int count` 必须增设**原位 BYTE count**路径。不能整槽复制 cache、pending 或 count 后末尾 copyback。
2. checker owner、NPC pool、各 slot source、slot1 尚抽象掉的 GOT/pool 读、slot9 的 whole-owner-resolver、0x34 builder/self 路由，必须用已有源链实作同步 adapter，不能仅给预解析结果。
3. slot7 必须使用持久的关系状态绑定；当前逻辑 `List` 与 448 B 中的 vector words 并非自动同一状态。full reset 的 `finish=begin` 必须使下一次 slot7 活动前缀为空，同时保留旧 backing entries/cache/容量。
4. 每个 0x88 在 slot7 返回前直接调用 sender；之后才有 slot7→8，之后才可能有外层 self 0x34。不得缓冲到 drain 后，不得改装成通用 pairs。

最窄可信终点是：真实源派生 caller/helper/关系算法和 0x34 encoder 都已实际运行，最后到达明确的同步 `DirectSender130b20` / `Aoi64844a` 外部边界。它不包含真正 AOI fanout、modifier-table 绑定、socket、客户端消费或原 GS↔jian2Code 翻译。若把“端到端”扩大到这些环节，还必须继续补对应 source 和实现；不能把外部 no-op 叫作恢复的网络发送。

slot7 源闭合已读 `gs-slot7-readiness-20261013`；审计开始时实现尚在验证中，结束前已读到`gs-slot7-production-review-20261013/FINAL_REVIEW_RESULT.json`的独立PASS，production SHA256为`a8782d1d986c8286a054d54aec4e745e71a658da9e4db788ecbeffd78c0ffa5d`。这解除“待独立验收”的进度依赖，仍不代替新的组合层验证。

## 1. 输入与本轮核验

工作根：`/workspace/scratch/82170c2f696a`。未发现本地 `AGENTS.md` 文件；遵循本次任务提供的 AGENTS 指令与工程 skill，继续既有指定工程环境，不创建其它执行环境。

- 原 ELF：`gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`，SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 本轮 `verify_readonly.py` 仅解析 ELF headers/PT_LOAD/RELA/SYMTAB，逐行核对现有 asm 的机器字节；没有执行模型、模拟 CPU 或调用 GS。
- `STATIC_VERIFICATION.json`：312 个冻结依赖、180 个 asm 文件、11,828 行机器字节、47,006 B（含重复证据）全部核对通过；十槽 constructor GOT relocations、18 项默认 table 和 5 个 indexed 默认 globals 通过。
- AttributePackets 三个 `.cs`、Scalar、Indexed、CacheReset 共六个源文件，与本地对应已发布 v116/v118/v122/v119 payload 逐字节相同。精确路径见 `DEPENDENCIES.json`。这里只读本地，未访问 Library/Git 服务。
- 旧 caller/drain 独立报告和测试是**已存在的证明**；本轮未重新运行，也没有任何尚未实现的组合测试 PASS。

证据文件：

- `DEPENDENCIES.json`：精确相对路径、字节数、SHA256；slot7初期在途观察另列，结束时最终源码/证明纳入冻结依赖。
- `ADAPTER_SOURCE_MATRIX.json`：slot0..7/9 原有逐阶段契约及 asm 精确路径，不用摘要替换实际读取点。
- `TEST_MATRIX.json`：拟实施矩阵，全部明确 `NOT_RUN`。
- `STATIC_VERIFICATION.json`：本轮静态结果。

## 2. 十槽原分派与 448 B 布局

### 2.1 constructor 默认方法表

`gs-checker-tick-contract-20261013/evidence/52f1e4-checker-constructor.asm` 先初始化 relation vector、调用 full reset、清前 0xa0 B，再写十个 `(method, this_adjustment)` 二元组。每项 16 B，adjustment 均为零。真实 ELF relocations 已直接核验：

|槽|函数|GOT|组合执行目标|
|---|---|---|---|
|0|0x5318ce|0x1e8e0e0|Slot0AttributeCaller，18阶段广播属性|
|1|0x52fc68|0x1e8db90|Slot1AttributeCaller，7阶段|
|2|0x52ff94|0x1e89d50|Slot2AttributeCaller，8阶段|
|3|0x5302f8|0x1e8b0a8|Slot3AttributeCaller，8阶段|
|4|0x5305e0|0x1e8dc50|Slot4AttributeCaller，9阶段|
|5|0x530a04|0x1e8c458|Slot5AttributeCaller，18阶段|
|6|0x530fb6|0x1e8e058|Slot6AttributeCaller，9阶段|
|7|0x53159a|0x1e89770|Slot7RelationCaller，独立关系 direct 0x88|
|8|0x5317c6|0x1e895d0|原空体，仍消耗一次槽调用|
|9|0x5317d4|0x1e8dc98|Slot9AttributeCaller，默认10项|

tick 通过旧槽选一个方法，**不是每轮执行十槽**。原 `0x52f7c8` 还存在零方法指针跳过，以及 member-pointer 虚方法/this-adjustment ABI 分支；默认已构造十槽皆非零，组合核可固定此表，但不能声称恢复任意表修改/虚表 ABI。byte view 前 0xa0 B 是保留区，不转换成可执行指针。

### 2.2 数据视图

|范围|源状态|组合规则|
|---|---|---|
|0x000..0x09f|十项 native member-pointer表|只保留；固定受证分派在托管 registry，不执行这些字节|
|0x0a0..0x0a3|signed32 slot|只有 scheduler/full reset 改；正常0..9|
|0x0a4..0x0a7|未恢复为字段的间隙|保持哨兵，不拿来放新状态|
|0x0a8..0x14b|Scalar cache 原始窗口，164 B|所有槽共享同一切片；不得拆成按selector独立字典|
|0x14c..0x14f|间隙|保持|
|0x150/0x158/0x160|relation begin/finish/capacity-end QWORD|opaque words，配独立受控arena绑定|
|0x168..0x17b|slot9十个cache WORD|source caller只触及index0..9|
|0x17c..0x19f|broadcast十八个cache WORD|同一原始view|
|0x1a0..0x1a7|bound owner QWORD|opaque owner identity，不能当NPCID/客户端ID|
|0x1a8..0x1bb|五个物理pair，各type16/value16|即使count=0也保留旧20 B|
|0x1bc|signed native BYTE pending count|正常0..5；每次helper增量原位提交|
|0x1bd..0x1bf|尾部间隙|保持，禁止把它们当count32高字节|

448 B 是这些核共同的投影 view，不是 C# native struct ABI 声明。原嵌入 checker 起于 player+0x5cf0，下一个成员起于+0x5eb0，差0x1c0；见 `gs-attribute-helper-closure-20261013/init/evidence/4d913f-4d9163.asm`。

必须保留的重叠：`Append5330c8DefaultGlobals` helper 接受 index0..10，index10写+0x17c，正好与broadcast index0重叠；原slot9 caller只枚举0..9，组合层不得假造第11项。Scalar `531ff6/0x0f` 的32位输入 sign-extend→QWORD cache，与slot1真正使用的`53326c`完整64位cache也共享+a8，不能按helper名称拆出两份cache。

## 3. 一次真实组合调用的控制顺序

1. 验证托管 view 形状（NEW）；按原链读 bound owner/link。link<0则全状态保持。
2. **重新**读bound owner，读owner+0x178，查NPC pool。NPC为空全状态保持，包括已有pending；不运行slot7。
3. 到此才检查slot0..9（已有drain的NEW guard），以同一个已解析NPC对象/opaque token调用一个真实caller。
4. caller helper容量拒绝是正常return，已经提交的prefix保留，不能变成调度失败。slot7在这里真实lookup/evaluate/erase/hash/encode并逐项direct88。slot8这里为空体。
5. 正常返回后重新读slot，先写slot+1，>9再写0；不能使用缓存oldSlot或返回bool。
6. signed BYTE count仅1..5时构建0x34。route取**推进后的slot==1**；因此正常旧slot0走AOI，旧slot9→0仍self，旧slot7→8仍self。
7. builder正常返回后重新读signed count，>5走原诊断边界，随后仅写+1bc=0；保留cache和全部20 B pair字节。source中的构包被self资格过滤、sender正常返回0/-1都不会回滚。

每个callback是同步借用，不允许async-void、保留span后异步读取、重入或者别名写入；也不增加timer/flush/ACK/重试。只读readport可以在调用点观察checker的已提交prefix，这也是延迟copyback不可接受的直接证据。

## 4. 必須新增的原位 BYTE storage 路径

### 4.1 为什么旧API不能直接拼

`Recovered_CheckerDrain`、Indexed、Reset接受完整448 B；slot1..6/Scalar接受cache切片+五个`Recovered_RawAttributePair`+独立`ref int`。cache可直接借用 `[0xa8,0x14c)`，pairs可借用原20 B，但int不能借作native BYTE：

- `ref int`覆盖+1bc会把+1bd..1bf作为计数高字节读取；哨兵非零时旧guard即错误拒绝。即便先清零使count合法，清/改padding本身已新增状态写入。
- count局部变量、完整caller后copyback：后续source read看不到前helper已增加的native count；若第k个getter抛出，先前cache/pair已提交而native count仍旧，破坏prefix。
- 给整slot加finally copyback只是又造异常补偿，并不能恢复helper内部/后续getter之间的真实状态序。
- 每次helper之后才copycount仍丢失多pair helper内部count提交顺序；更不能复制cache到小数组后一次回写。

这些问题独立于“常见正常返回最终字节可能相同”。本组合目标包含状态提交序和每次真实source读取时的prefix，不接受只比最后count的弱化版本。

### 4.2 最小 additive overload 计划（本轮未改代码）

修改/新增入口的八个已测类：

1. `Recovered_ScalarPairAttributeHelpers`：六个`Recovered_Append53xxxx(int,uint,Span<byte> checker)` overload。
2. `Recovered_ThreePairAttributeHelper`：`Recovered_Append(int,ulong,Span<byte> checker)` overload。
3. `Recovered_Slot1AttributeCaller`至`Recovered_Slot6AttributeCaller`：各加`Recovered_Run(Span<byte> checker, 原source参数...)`入口，走byte-count helpers。

旧独立API保留，并继续跑旧全部fixtures。可以把不含数据读取的selector映射/算术以及caller共同分支抽到共用内部路径，但**不要为复用旧入口而先调用旧int helper再copyback**。一种可审计实现是内部borrowed storage view：cache字节、pair字节以及“真正的一字节count”或“旧独立四字节count”两种存储策略；每个源逻辑写入点调用对应即时写方法。它不得把count缓存至整个helper/slot结束；纯局部算术临时值可以保留。若重构旧路径，旧API验证结果也必须重新确认。

native overload直接用little-endian WORD/DWORD/QWORD字节读写，避免强依赖`record struct`未显式声明的4 B布置。若选择`MemoryMarshal.Cast`借用pairs，必须在最终SDK测试中证明little-endian、pair size=4、两个字段offset=0/2及所有20 B保持，不能单靠源码名字断言。

写序不可归一化：

- 单pair Scalar：cache → pair type/value → BYTE count+1。
- 双pair Scalar：high pair → BYTE count+1 → cache → low pair → BYTE count+1，且严格需要**超过2**个空位。
- ThreePair 53326c：cache完整64 → type0x0a/pair → count → type0x0e/pair → count → type0x0f/pair → count，严格需要**超过3**个空位，仅count0/1接受。
- Indexed 5330c8：cache WORD → type WORD → value WORD → BYTE count。
- Indexed 5331aa：cache WORD → 默认type-table读取 → type/value → BYTE count。

上述说的是源逻辑提交序，不承诺JIT微指令、原子性、跨线程可见性或每个machine-store级别的C++ABI等价。new writer的测试探针必须独立、只观察实际写入，不能把expected事件拼接成actual trace。

`IndexedAttributeHelpers`、`CheckerDrain`、`CheckerDataReset`、`S2C34Encoder`不需为了count复制而改旧逻辑。真实十槽dispatcher新建明确switch；所有病例必须调用真实caller，只有slot8的空体有源依据。

## 5. 各adapter的实际source读取与证明

令 `N` 为本次外层解析的NPC identity，`P`为各caller自己通过NPC反查并保留的player identity；两者与checker bound owner不是可任意互换的名字。`A(i)`是一次`DWORD[N+0x1c0+4*sign32(i)]`原始读取，无范围钳制和窄化。所有源读取发生时才取值，不能一次预取整个slot。

### 5.1 共同低层读取

建议组合层有明确 `Read8/Read16/Read32/Read64(opaque address)`受控存储接口及NPC/owner包装；token只是字节来源身份，从不在托管进程中解引用原ELF地址。实际外部世界如何填入这些原始对象仍在边界外。

- 原player flag `0x4b9eee`：DWORD[N+0x138]&0x200，不是任意flags!=0。
- whole owner resolver `0x5ffb94`：**再读**player flag；非零才读signed32 N+0x13c → QWORD GOT[0x1e8e4c8] → QWORD[global+0x12a9e0]；之后进入`0x4d4f3c`，负index先退，否则读signed count pool+8，越界退，再读pool首QWORD和table+8*index QWORD。index0可用，结果可空。
- GOT/global pool读取在leaf负index gate**之前**，但pool count/table读取在之后。
- 属性getter0x4d483a是单次DWORD读取；直接WORD/BYTE读取不得用DWORD代替再mask。

完整证明在`gs-slot2-readiness-20261013/asm/{npc_player_flag,npc_owner_resolver,player_pool_resolver,attribute_getter}.asm`，其他slot目录有相同独立输入。外层NPC pool leaf另见drain `asm/npc_pool_resolver.asm`。

### 5.2 每槽输入

|adapter|真正需要的source / 特殊读取序|现有proof / 组合待做|
|---|---|---|
|外层 owner/NPC|checker+1a0→owner+2fc；非负后重新+1a0→owner+178→global+12a9e8 NPC pool|drain `asm/checker_tick.asm`、`npc_pool_resolver.asm`；低层链闭合，新增实际adapter|
|slot0|完整raw memory port已在实现。flags getter多次N+1448、N+d1、N+19d8；A(2d,67,9a,99,a8,c1,9f,a0,bd,105,106,e3,e5,17c,17d,17e)；N+d3/d2 signed BYTE；P+6008/+5fd8/+5fdc；VIP P+92aa0双pointer读、internal+178双读、NPC pool后+19dc/+19e0|`gs-slot0-readiness-20261013/CONTRACT.json`、15个asm；18阶段次序0,1,3,2,4,5,6,8,7,9..17。只index8/9/10/13判异重读，不能统一重复或统一snapshot|
|slot1|flags/owner链；N+1800 QWORD；A(2,f,4,3,17,44)；同一保留P+87180。attr4→attr3各一次，其余dirty时二读|`gs-slot1-readiness-20261013/asm/`与CONTRACT。**旧IRecovered_Slot1PlayerPool只ReadSignedCount/ReadEntry，缺显式GOT/pool loads**；新增raw-owner-memory入口/overload，不能把这些副作用藏在ReadOwnerIndex13c内|
|slot2|共同owner链（结果不用仍要做）；A(1,e,10,11,1f,1e,21,20)，dirty时二读|slot2 `asm/slot2.asm`和CONTRACT；已逐load owner ports可直接接共同raw memory|
|slot3|共同owner链；DWORD N+1814/+181c，WORD N+1818/+1820/+1822；A(2a,30,90)，均dirty二读|slot3 `asm/slot3.asm`和CONTRACT；不得将WORD读扩成DWORD|
|slot4|共同owner链；A(12,13,14,15,16)，然后A(9e)<<8+A(9d)，再A(1b,1a,e4)；dirty重读整个组，无mask/OR/第二次判同|slot4 `asm/slot4.asm`和CONTRACT；无native null NPC gate|
|slot5|共同owner链；按顺序A(92,a2,3c)，P+92a90，再A(33,35,34,b4,b3,1ca,1cd,1cb,1ce,1d0,1d2,10e,1db,1dc)。属性均单读保存，只有owner字段dirty二读|slot5 `asm/slot5.asm`、`NEW_SOURCE_PORTS.md`、CONTRACT。P无whole-slot空门，前三阶段prefix之后到owner读取才触及无效P|
|slot6|共同owner链；P为空整个slot返回。P+6820/+8718c；分别读取P+6828/+682c的高低半，不能共用snapshot；P+87198 signed/60且仅上限32000；P+3a8；A(18a)|slot6 `asm/slot6.asm`、`owner_packed_getter.asm`、CONTRACT。除/60项与最后attr单读，其余dirty二读|
|slot7|bound owner/link/sender gates；vector active entries；exact name→signed pool index→record身份；record+0c；override key/value/expiry与signed64 clock；left record+78；entry名字hash及即时cache/13B|`gs-slot7-readiness-20261013/{CONTRACT.json,EVIDENCE.json,asm/}`已闭合；不用NPC参数，但外层NPC gate仍要先通过。持久arena绑定、最终caller验收待做|
|slot8|本体无source读取，无状态写|`gs-checker-tick-contract-20261013/evidence/5317c6-slot8-empty.asm`；仍推进并处理原pending|
|slot9|flags；conditional whole5ffb94结果不用；A(191+i), i=0..9，cache signed16 vs full32；dirty必二读再helper|`gs-slot9-readiness-20261013/{CONTRACT.json,asm/}`。现有IExternalSlot9NpcReadPort.ResolveOwner5ffb94是明确外部边界，需以共同resolver实作，不能省略/回传预解析null|

逐source地址、比较位宽、helper selector、cache offset、reread点应直接采用`ADAPTER_SOURCE_MATRIX.json`指向的原CONTRACT，不用本表的索引集合取代执行顺序。没有新增未知复杂属性getter阻塞这些adapter；外部对象字段生产者、业务语义和真实Host identity仍未因此闭合。

### 5.3 0x34真实encoder与self路由adapter

复用`gs-attribute-core-candidate-20261013/overlay/server/GS/AttributePackets/Recovered_S2C34Encoder.cs`的`Recovered_EncodePending(rawNpcId, activePairs)`。原0x64c262顺序是：计算长度 → opcode0x34/length-1 → **读N+8 rawDWORD ID**（0x4b9eca） → 顺序复制pairs → 路由。因此先读ID，再从活动原字节构成临时输入pair值用于encoder是合法**构包复制**，不是延迟状态copyback；不得先self资格过滤才构包。

原packet为9+4*N B（N=1..5），+0 opcode，+1 uint32LE(total−1)，+5 raw NPC ID，+9起有序WORD pairs。保留重复type、raw值和原order；不使用cached-subset18接口替代pending。

已发布encoder的声明只是完整构包字节，不是原native栈buffer每条store时序：它接受已经读取的raw ID，因此复用时opcode/length的内部私有写入会在raw-ID read之后。正常域没有把这个尚未暴露的临时buffer传给source port，组合只声明外部source-read次序、checker状态与最终packet一致，不伪报逐stack-store等价。若将来要求完整构包内部事件也按原序观察，需再增review过的分步buffer-writer入口；不能由测试人工插入“已写opcode”标签。

`gs-checker-drain-core-candidate-20261013/overlay/docs/gs-checker-drain-core-20261013/asm/s2c34_builder_dispatch.asm`闭合self路径：

1. 若AOI，直接调用整个0x64844a(same NPC, packet, length, budget100)，不先走self gate。
2. self先读player mask；零则正常返回。
3. 调whole5ffb94一次；owner空则正常返回；读**第一次owner**+178，恰为零则返回（负值也非零）。
4. 此时先捕获global+130b20 sender；随后再次调whole5ffb94。
5. 读**第二次owner**+2fc并调用此前捕获的sender。不再次判owner空，也无link<0 gate。successful self route可共读player flag三次。

这与slot7“发送前sender→owner→link重读”的路由都是具体源序，不能共用一个预解析owner/sender快照或以checker bound owner代替NPC反查owner。normal return不携带drain成功boolean。

raw ID证明：`gs-first-world-sync-20261013/asm/4b9eca.asm`。AOI入口和遍历已有`asm/64844a.asm`、`asm/6d1478.asm`，modifier dispatch见`gs-movement-authority-evidence-20261013/asm/650380.asm`。其中mutable modifier-table绑定未由本轮闭合；**不能从0x34格式已证推导AOI发给谁或packet不被modifier改变**。最小组合scope保留whole64844a边界，允许其拥有可变构包buffer，不称它为已实现AOI。

## 6. relation与448 B的独立绑定契约

### 6.1 身份和ownership

可以独立绑定，而不把map对象、GC地址或未知业务数据塞入opaque pointer字段：

- `CheckerOwner`拥有唯一448 B backing storage和一个稳定checker identity/generation。
- 其`RelationBinding`独占或显式共享一个受控arena，arena保存canonical entry对象/原始64 B左右名称和raw32 cache；同entry在重复访问时是同一对象，无每槽重建copy。
- 绑定记录 `beginToken / capacityEndToken / generation` 与可验证active-prefix对应。+150/+158/+160是既有逻辑native words投影，不是.NET地址；若使用模拟地址空间，映射与132 B stride必须公开为NEW representation，不能声称这些token能在原进程解引用。
- `RecordStore`和`RelationState`可在多checker间明确共享，保留record handle identity和override到期erase；不能每轮深拷贝导致第二entry/下个checker看不到删除。
- bound owner token、由NPC反查的P token、record handle、name-index signed index、record+0c pair字段和wire hash都独立，不互相充作身份。

### 6.2 当前slot7 API的组合差距与最小入口

当前`Recovered_CheckerRelationState.Entries`是自有`List`，`Slot/PendingCount/PendingPhysicalBytes`只是slot7不改它们的哨兵。**它们不是原448 B对应字段的自动视图**，不可把两个count字段当权威，也不能每次调用前后同步一份哨兵值冒充真实共享。

建议新增borrowed vector/binding入口，例如受控`ReadBegin / ReadFinish / EntryAt / Advance132`逻辑界面，使finish读取基于同一checker header/绑定，entry cache在canonical arena原位更新。原有list逻辑入口留作已测独立API。此适配可以复用现有真正的name lookup/evaluator/hash/encode算法，无须重新模拟std::map节点拓扑；其等价域是稳定正常逻辑状态，不是逐次树节点机器load等价。

必须做到：full reset调用既有reset核使+158=+150后，borrowed vector自然呈现empty；旧arena字节/entry cache、begin和capacityEnd均保留。不能只调用raw reset却仍遍历旧List，不能`Clear`并丢弃唯一backing entries，也不能以“每次重建list”遮盖cache丢失。若绑定不一致，作为NEW malformed-binding保护拒绝，不能自动补造关系数据。

partial Notify0e reset保持vector/header与所有relation entry，不得连带清空active extent。

### 6.3 关系副作用和0x88

source关系核必须真的做：左lookup后右lookup（左miss仍查右）；指针身份相等返回4；signed32 pair排序、32位环绕组key且不mask16；exact-byte名称身份而非hash身份；unsigned32 override key；expiry=0不读clock，非零重读expiry并按signed64比较；到期先erase再读左fallback；0在caller归一为1；负cache下轮跳过。raw关系值不预先注入。

每条dirty entry：立即写canonical cache→opcode→左hash/字段→右hash/字段→重读cache/字段→重读sender→owner→link→立即send13→正常返回才advance。0x88/关系到期删除没有五pair容量门。sender正常0/-1不能回滚cache，也不会建立retry状态；同一个slot7之后的0x34另行处理原pending。

## 7. reset、正常域与NEW保护边界

full reset是精确write-set，不能`checker.Clear()`。既有`Recovered_CheckerDataReset`保存method表、间隙、20 B stale pending，置slot/count零、写owner、+146 WORD=2，vector仅finish=begin，slot9十WORD和broadcast18WORD清零。中间scalar空洞必须保存。full initialize只对fresh relation words置零，然后reset；不是live allocation的销毁或可执行native constructor。

Notify0e仅31个distinct cache位置（32次store，+d4重复），保持slot/count/pending、+a8 QWORD、owner/vector以及非目标later cache。它还触及broadcast+17e/+180/+18c，不能因“这是scalar reset”忽略；零current value不自动变成dirty/强制send。

支持域：有效初始化并绑定owner、默认正常方法表、slot0..9、count0..5、所有被触及对象可读、稳定存储和名字、同步serialized、无重入/并发/别名改写、外部边界正常返回。只读观察可以看真实已提交prefix。source返回空/NPC不匹配等有源分支按原保留。

NEW guard包括view长度、shape、overlap、missing required port、slot范围、坏token/binding、无NUL/超长名字、失效pool物理存储等；不能包装成原source的安全null/容量失败。slot0到第9个被检查阶段才需要P，slot5到第4阶段才直接用P，slot6源有全槽P空门；不可把三者统一做入口owner guard。

外层两条早退要先于slot/count的更强检查；不能为统一验证器而改变已证早退顺序。坏count6..127与128..255的signed drain分支只可在无append路径单列测试，不扩展为helpers安全处理损坏对象。抛异常、fault/nonreturn不能说成“send返回失败”；组合不添finally clear/rollback/retry。托管故障prefix测试只证明新实现行为，不伪称原C++异常/UB等价。

## 8. 验证方案与最小落地次序

`TEST_MATRIX.json`给出具体覆盖，关键原则：独立source-derived oracle先冻结；运行器实际构造原始source对象/字节、真实调用caller/helpers/encoder/关系算法。只允许外部raw source reads和最终sender/AOI边界作为显式测试边界。expectation不能被拿来填helper返回、关系结果、slots writes或packet。

落地顺序：

1. 接入前重核slot7最终源码/独立验收以及本报告输入hash。记录现有所有相关production hash，不改Host/NEW。
2. 在新隔离candidate树添加byte-count storage/helpers/caller overload、真实raw-source adapters和十槽dispatcher。只采用小文件/project references，不复制大树/ELF。
3. 先证旧API不变与新storage每阶段prefix；用非零padding、stale pairs、helper index10共享cache反例封死copyback及拆cache实现。
4. 补relation持久binding与reset一致性，再组装真实slot7/0x88和0x34顺序。接口保留外部sender与whole AOI边界。
5. 最终SDK窗口内串行编译/测试所有受影响GS核、全部slot旧fixtures、新组合fixtures和独立actual结果；遵守当前SDK互斥/离线项目规范。本轮没有占用SDK或预判成功。
6. 编译semantic mutants、缺/坏fixture fail-closed、恢复后最终完整复测；另一审阅者只读核对真实assembly/source身份、oracle freeze、actual trace和全部448 B+关系状态，不用test PASS字符串作为唯一证据。

组合验收至少看：逐raw读取时的整个checker、每个helper写序、packet完整字节、slot后read/advance、所有direct88相对34的时间序、正常drain后的count-only clear、arena与override最终状态；10-slot多轮而非只单槽单次。

## 9. 已知gap与不应宣称的范围

|gap|性质|本轮判断|
|---|---|---|
|BYTE-count helper/caller路径|实现/组合验证gap|源写序已证，当前未实现；不能copyback绕开|
|slot1 GOT/pool边界、slot9 whole resolver、outer owner/NPC、34 self adapter|实现gap|实际source已具备，不需预计算结果或补用户资源|
|relation arena/header/owner身份绑定与reset一致性|新增representation/组合验证gap|可以逻辑独立绑定；必须记录ownership和active-prefix，不是未知地址写入|
|slot7最终caller验收|已解除的进度依赖|结束前已读最终独立PASS并冻结最终源码；接入时仍需对照该hash，组合层另验|
|mutable indexed globals/table、任意member-pointer表/virtual adjustment|当前scope之外|仅原ELF defaults/正常constructor表；没有不变性证明|
|关系records与override所有生产者、clock单位/更新、订阅全生命周期、名字编码|source/上游gap|已证读取算法不等于生产系统完整；最小隔离fixture输入可显式提供原始状态|
|AOI 64844a内部modifier绑定/实际收件人、sender安装、flush/socket/client|source+接线gap|入口源已有但本组合终点仍外部边界；不能假设34无modifier|
|原GS↔jian2Code身份/属性/协议翻译、Host/NEW32/36|真正集成gap|没有匹配翻译层，本轮不猜、不接、不称游戏现网完成；不要求用户补件|
|并发/重入/非法指针/异常ABI/分配器失败|正常域之外|NEW guards另列；不以静态核冒充原运行行为|

因此，下一步合理成果名称是“隔离 checker composition candidate及独立验证”，而不是“完整GS服务器/原客户端联网已恢复”。本报告未产生该candidate，不把设计就绪当实现通过。
