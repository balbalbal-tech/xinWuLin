# slot6 caller 0x530fb6：源契约与隔离实施就绪性

## 结论

完整九项 caller 的源本体已闭合，可以作为一片独立候选实现的依据。特别核验的 `0x4e291a` 实际只有20字节：读取 owner+0x682c 的 DWORD 后返回，没有下游调用、虚调、边界检查或计算，不能再把它留作不明复杂 getter，也不需要用 stub 猜值。

这是原 GS 的静态源契约与 oracle 设计，并非已实现、已接线或与 NEW 实体等价的结论。本轮未执行/仿真原 ELF，未写生产代码、占用 SDK、操作 Host、修改冻结 NEW32/36、上传 Git/Library。

关键结论：

1. 顺序 `1c,60,59,5a,5b,5c,61,69,70`。前两项 DWORD cache / 双pair；中间四项 unsigned WORD；61与69为 signed WORD；最后70为 DWORD cache 但只输出低16位。
2. 外层没有 NPC null guard；通过 flag/index/pool 解析 owner，owner=null 时全部九项都不执行，最后的 NPC 属性18a也跳过。不读 checker+1a0。
3. 前两项先 cache 后来源，后七项先来源后 cache。61与70仅一次来源读取；其他七项判异后重新读一次，第二值不再比较。
4. 6828 的低/高半字、682c getter 的低/高半字各自独立读取，不能合并为一次 packed snapshot。
5. 61先对 signed32 原值做除60、向零取整，再仅设上限32000；没有负数下限或饱和到0。
6. full reset 把+146设成2，其他八项设0；partial reset保留slot6所有cache。

源 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。所有地址为原ELF VA，数字地址/selector/offset均为十六进制，普通说明中的60与32000为十进制。

## 1. 可复核范围

精确动态符号 `_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc` 为 `0x530fb6`、785 B；独立 `.eh_frame` FDE 同样给出 `[530fb6,5312c7)`。保存的反汇编含尾部一个对齐NOP到5312c8，不把下一函数算入caller。

捕获并逐字节验证10个完整函数，共3475 B（包括两个对齐NOP）：caller、helper532e00、getter4e291a、flag、owner resolver、pool resolver、数组getter、constructor、full reset、partial reset。后面三项只证明与本槽相关的初始化/reset/slot索引，未把其所有下游容器调用宣称为本轮全量闭合。

caller共有16个静态直接call点：外层flag1、可选resolver1、682c getter4、NPC数组getter1、helper9。helper和682c getter本体没有call。实际调用数由owner gate、判等与容量早退决定。

constructor在 `52f2d1` 读 GOT `1e8e058`，`52f2d8`写checker+60，属于16字节方法条目的slot6。GOT重定位类型 `R_X86_64_GLOB_DAT` 精确指向该动态符号。另核 global GOT `1e8e4c8` 指向 `g_GlobalVariable` / `1f67ea0`。文件中未重定位GOT为0不等于运行指针为null。

`EVIDENCE.json` 包含完整源bytes、VA/PT_LOAD文件offset、哈希、FDE文本、85项switch完整表、GOT/rela/dynsym/符号名原bytes和91个人工审查语义锚点。`DIRECT_CALLS.json` 对16处E8独立解码相对目标；不依据objdump“最近符号+偏移”猜业务名称。`INPUTS.json`固定复用helper/reset既有证据哈希，验证器再次把本槽helper的cache、容量、type次序及完整switch表与上游核对。

## 2. NPC / owner入口

1. `530fc6`把局部owner置null。`530fd5`直接调用 `4b9eee`；此前没有条件判断或NPC空指针检查。
2. flag getter在 `4b9efa`读取 `NPC+138 DWORD`，`4b9f00`与 `0x200`。外层为0便不调用resolver，owner保持null，`530ff8`跳到epilogue，九项、cache、count全不触达。
3. 外层非0，`530fea`调用 `5ffb94`。resolver在 `5ffba7`再读一次flag；若第二次为0，返回null。不得用第一次flag结果代替这次读取。
4. 第二次flag非0：`5ffbb9`读 `NPC+13c DWORD` index，随后加载global GOT以及 `global+12a9e0` pool指针，调用 `4d4f3c`。即使index负值，这两个global/pool指针加载也先发生。
5. pool resolver先判断 signed index<0并直接null；非负才读pool+8的signed32 count，要求count>index。index=0是有效候选。合法时读pool+0数组指针，再读array[index] QWORD，可得到null条目。pool本身或数组指针没有null guard。
6. 返回owner保存到 `rbp-10`。caller在 `530ff3`检查null，null跳过全部九项；非null使用这个解析得到的owner读前八项，最后一项才用原NPC。没有从checker+1a0取得owner，也没有凭调用者身份推断owner必存在。

正常可建模域：NPC与每条分支实际触达的global/pool/array/owner存储均可读，checker对象有效，单次helper内串行无并发突变。缺失内存并非原码“返回0”的证明。NEW适配层可以拒绝失效handle，但属于显式保护差异，不伪造对象/owner或来源0。

## 3. 九项逐项来源、宽度和时序

下表的“比较→判异重读”对于getter项记录call点；实际内存load见随后说明。

|项|selector|来源/转换|cache/比较类型|cache读取|来源比较→判异重读|helper|
|---|---|---|---|---|---|---|
|1|1c|owner+6820 raw32|+134 DWORD raw32|531002|53100c → 53101a|53102c|
|2|60|owner+8718c raw32|+140 DWORD raw32|531042|53104c → 53105a|53106c|
|3|59|owner+6828 DWORD的low16|+138 WORD unsigned|53108f|531082 → 5310a1|5310b6|
|4|5a|owner+6828 DWORD逻辑右移16|+13a WORD unsigned|5310db|5310cc → 5310ed|531104|
|5|5b|getter(owner+682c DWORD)的low16|+13c WORD unsigned|531129|53111d → 531143|531157|
|6|5c|getter(owner+682c DWORD)逻辑右移16|+13e WORD unsigned|53117e|531170 → 531198|5311ae|
|7|61|owner+87198 signed32，除60、上限32000|+144 WORD signed|5311fd|5311c4，仅一次|531219|
|8|69|owner+3a8 raw32|+146 WORD signed|531239|53122f → 531249|53125b|
|9|70|NPC属性18a raw32，即NPC+7e8|+148 DWORD raw32|531287|53127b，仅一次|5312a1|

- 第1/2项先读cache，再读来源。其余项先读来源并转换/保存，再读cache。
- 第3–6项对cache用zero-extension；第7/8项用 `cwde` 把AX作为signed16扩展；第1/2/9项为完整32位位型相等比较，单凭相等运算不额外推断字段signed/unsigned业务类型。
- 第1–6/8项首次比较相等就不重读、不helper；不同则再读来源，直接用第二次转换值调用helper。即使第二次值回到旧cache，仍尝试追加。caller不提前看count，容量失败项的第二次读取已发生。
- 第7项 `5311c4`只读一次，计算保存在rbp-8，比较后从该局部传helper，不能为了通用模板再读一次。
- 第9项只调用一次 `4d483a(NPC+1c0,0x18a)`，raw32保存在rbp-4。getter完整本体用signext32索引做DWORD数组读取，无边界检查/修正/下游调用；此固定索引定位 `NPC+1c0+18a*4=NPC+7e8`。
- 第5/6项的 `4e291a` FDE完整20 B，唯一来源load是 `4e2926: mov eax,DWORD PTR [rax+0x682c]`，之后leave/ret。邻接 `4e292e` 是另一个函数，不能把邻接函数中的写入/日志/上限拼入本getter。

6828在第3项判异后可能读两次，到第4项又重新读一次、判异再读一次；682c同理。两半最多各用四个不同时间点的raw32，wire允许混合时期的低/高半值。不能捏造成一次原生packed事务、原生snapshot或一次虚拟回调。每一处load应映射成NEW的显式只读端口/脚本化读取事件；这只是可测试适配边界，不声称原GS的内存读取本来就是native callback。

## 4. 第7项：有符号除60与单向上限

来源n按signed32解释。原操作序列 `5311ca..5311e2` 为：

- 有符号乘常量 `0x88888889`，取64位乘积高32位h
- 32位h+n，再算术右移5
- 减去n的算术右移31结果
- 若所得signed32 q>32000，则改为32000；否则保留q

等价值是 `v=min(trunc_toward_zero(n/60),32000)`。没有下限，没有float，没有unsigned除法或按round/floor向负无穷取整。

### 完整signed32域的算术论证

令 M=-2004318071，K=M+2^32=2290649225，则 `K/2^32 = 8/15 + 7/(15*2^32)`。因此 h+n = floor(n*K/2^32)，它约为8n/15，在signed32范围内，不会因该加法回绕。再右移5得到：

`floor(n/60 + 7n/(480*2^32))`。

扰动绝对值不超过 `7/960`，小于 `1/60`。n≥0时它不会跨过下一整数；n<0且非60整倍数时也不会跨过前一整数，再加1即向零除法；n<0且为整倍数时floor会比整数少1，而符号修正恰好加回1。n=0返回0。这覆盖全部signed32输入，不以随机样本代替全域解释。

`verify_arithmetic.py`另外用逐步整数公式对比独立abs整数除法，复算433795项确定性输入与41个冻结golden。它是手工提取公式的独立计算，不是执行/仿真原GS或production测试。

关键边界：

- -59→0、-60→-1、-61→-1；floor或unsigned解释均错误。
- 1919999→31999、1920000→32000、1920059→32000、1920060算出32001后clamp到32000。
- INT_MIN→-35791394，仍是负数，没有下限clamp。
- n=-1966139除60得到-32768，可由signed WORD表示；n=-1966140得到-32769，helper缓存low16=7fff，下一轮比较是+32767，稳定来源会继续判异。

## 5. cache收敛与packed语义

第3–6项来源已投影到unsigned16，再比较unsigned16 cache，因此保存后同一投影可收敛，不能套用slot4的signed WORD重复发送规律。高半变化不会触发对应低半项；但它可能在稍后独立高半读取中产生差量。

第7项仅当计算后v属于signed16范围才可按稳定来源收敛。上限32000保证正数不会越过+32767；负值低于-32768仍重复。第8项比较完整来源raw32与signext16 cache；稳定来源只有等于其low16符号扩展时才收敛。例如00008000/0000ffff/00010000会重复；ffff8000/ffffffff可收敛。

第1/2项完整DWORD cache保存raw32，输出高pair后低pair，同值可收敛。

第9项完整DWORD cache也保存raw32，却只输出一个type70/low16 pair。例如从00010001变00020001仍判异、追加相同wire value0001并更新cache为00020001；之后稳定00020001便不发。不能把这项cache缩为WORD，或为它凭空补高pair。

## 6. helper532e00容量、写序与失败

helper入口在 `532e12`读count BYTE，signed `count<=4`才继续；先容量判断再selector switch。正常域count=0..5。85项表覆盖selector1c..70，只有九个有效case，其余76个表项及范围外返回0，无对象写入。

- 1c / 60：再次读count，必须严格满足 `5-count>2`，正常仅0/1/2成功。count3虽然物理剩2格仍拒绝，不可“修正”为剩2格允许。
- 其他七项：正常count0..4成功，count5拒绝。
- selector1c成功输出 `(type1d, high16)` 再 `(type1c, low16)`；selector60输出 `(type5f, high16)` 再 `(type60, low16)`，不能统一按type升序。
- 双pair顺序：高type、高value、count+1、DWORD cache、低type、低value、count+1。失败发生在任何这些写入之前，不存在半个双pair成功后回滚。
- 单pair顺序：cache（59/5a/5b/5c/61/69为WORD，70为DWORD）、type WORD、value low16 WORD、count+1。
- 公共尾部每次寻址重新读count；type写在533062、value写在53308d、count写在5330a4、返回1在5330aa。pending起点+1a8，5个四字节pair。完整helper已覆盖，没有网络发送、去重或失败cache更新。

count的0x80..ff会被signed比较视为负数，可能按负索引写在pending之前。它们不属于正常安全域，不能声称原helper会拒绝；NEW额外校验必须记录差异。

caller第1–8项helper失败分别经 `5312af,b2,b5,b8,bb,be,c1,c4` 结束，已成功前缀保留，后续来源不读。最后70无论helper成功失败都结束，`5312ad`为无条件跳转。各返回路径没有统一RAX赋值；诊断stop_reason可以在NEW测试层添加，不属于原caller稳定bool ABI。

## 7. 初始化/reset

`RESET_EVIDENCE.json`保存完整reset本体中逐字段写入点。full reset `52f3a2`：+134 DWORD=0、+138/+13a/+13c/+13e WORD=0、+140 DWORD=0、+144 WORD=0、+146 WORD=2、+148 DWORD=0。constructor调用此reset后建十槽方法表，因此不能给+146默认0冒充原初值。

partial reset `52fab2`完整438 B、无call，全部显式cache写都避开slot6九个字段，没有间接下游清本槽的调用；slot6全部保留。它也保留slot/count/pending。这不会强制本槽补发。full reset影响整个checker的其他字段，oracle的真实reset组合必须调用已闭合reset方法并比对完整写集，不能只把本槽九cache重置后宣称测试了整个reset。

## 8. 最小有用范围与实施边界

本轮可实现的最小完整有用范围是全部九项slot6、同源owner gate及resolver读取、已闭合helper532e00。没有必须屏蔽的getter缺口；无需停在前四项或给后面造默认值。

可设计NEW raw read端口覆盖NPC flag/index、global/pool/array元素、owner各DWORD以及NPC18a；每次真实load保留对应调用次序与次数。可加入测试用load事件脚本验证突变与读取顺序，但这不证明原进程并发/重入受支持，也不证明这些端口已经连接真实NEW生产点。

未证明：NEW实体与原NPC/owner索引的真实身份映射、字段生产点和值域、pool生命周期、调度与slot推进、Host/NEW32/36接线、实际发包或接收确认。报告中的“source closed”不能扩大为整个游戏运行等价。

## 9. 复算

- `python3 gs-slot6-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream`
- `python3 gs-slot6-readiness-20261013/verify_arithmetic.py`

默认只读复核；`--capture`明确重建本目录证据/golden。静态验证为PASS，范围是原字节、FDE、call/table/relocation及已列语义锚点，并非自动证明人工解释。`ORACLE_DESIGN.md`和`ORACLE_INPUT_PLAN.json`说明独立测试设计；实际源oracle已完成见下一节，仍非生产候选通过结果或原GS运行trace。

## 10. 独立源oracle冻结

在未阅读slot6 production代码前，已独立完成260个单调用、67组双调用、1组四调用及8组reset双调用，共414次caller的源期望；第二套事件回放、同源reset存储锚点和模型重新推导全部PASS。`oracle/FORMAT.md`给出输入/观察与真实状态延续要求。五个bulk JSON以确定性gzip保存，manifest同时记录压缩bytes与解压精确JSON bytes的size/hash；不得损坏后回退为空fixture。

为避免重复副本，canonical oracle位于实施候选的 `source/oracle`，本readiness目录的oracle符号链接指向它。实现者只读冻结期望，可在实际执行后另存compact结果，不把期望helper诊断伪装成实际回调观测。source PASS不替代后续production、真实对象接线或运行验证。
