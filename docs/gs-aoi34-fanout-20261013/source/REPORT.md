# AOI 0x34 modifier 绑定与路由静态就绪性

2026-10-13。仅静态读取原 ELF、已存证据及只读调用索引；本目录是新增证据/契约，不含 production 实现。没有 SDK、运行或仿真 GS、Git/Library/Host 接线、NEW32/36 或 GS↔jian2Code 翻译。

## 结论

**已闭合正常 constructor 默认绑定下的 0x34 AOI 行为：0x34 没有 modifier 函数，表项为 `(NULL, 0)`；分派器只读取首 QWORD 后返回。** 这不是从包格式猜“不变”，也不是发现了一个空函数。对应源链为：

- `GOT[0x1e8c9e8] → g_GlobalFunction 0x210aec0`。
- `0x4b9b08 → 0x4bf784`，在 `0x4bf7b3` 取对象 `+0x2950`，`0x4bf7bc` 调用 `0x6483e4`。
- `0x6483e4` 清零 `0xad0` B，即 173×16 B 的 member-function-pointer table；只设置 index `0x25` 和 `0x6d`。
- table 基址 `0x210d810`；index `0x34` 位于 table+`0x340` = global+`0x2c90` = `0x210db50`。其两个 QWORD 均留零。
- `0x6d1556..0x6d1564` 每次获准的玩家接收者都重新取得全局 table，然后 `0x6503aa..0x6503b1` 对首 QWORD 判零，不读取 this-adjustment、不调用 modifier。

**可以实现“constructor-owned、0x34 保持默认 null 绑定”的正常域 AOI 核，到同步 sender 调用边界。** 不足以宣称已恢复任意运行期 table 重写/任意 C++ member-pointer ABI，更不等于真实 socket 成功送达。

本轮检查相关固定地址使用，没有发现第二个 table 写入口。但“整个进程生命周期没有别名写、动态/外部补丁或内存破坏”仍未证明。不能把默认表升级为不可变 native 常量。如果实现接受可变 native table，遇到非零 slot34 必须保留未支持边界，不能悄悄当作 no-op。

另外五个明确结果：

1. budget100 限制的是遍历的接收节点总数，过滤掉的节点也消耗一次，两个链表及九个 region 共用。
2. 玩家链没有排除本人；source/recipient NPC 指针相同可绕过负 link 或 flag4 gate。
3. modifier 前后不复制、恢复 packet；同一个可变 packet 跨接收者、两条链及各 region 复用。一般 modifier 的写入会保留给后续接收者。
4. sender 取 `global+0x130b20`，每次发送重新读取；传原入参 length，不重新读取 packet+1。modifier 与 sender 返回值都不控制继续遍历。
5. budget 耗尽后仍调用后续 list-head、读取邻 region 表；只停止 recipient body。提前 return 整个 AOI 会改变源读取次序。

## 1. 输入与验证

原 ELF：`gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`，SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

先读已有 `gs-checker-composition-readiness-20261013/REPORT.md`、`gs-first-world-sync-20261013/asm/{64844a,6d1478}.asm`、`gs-movement-authority-evidence-20261013/asm/650380.asm`，再定向追踪 constructor、其全局绑定、直接相关 table 使用、遍历 helper 与 sender 注册。没有导出整个 ELF 反汇编树，没有复制 ELF/数据库。

`STATIC_VERIFICATION.json` 是 **PASS_STATIC_EVIDENCE**：21 个小型范围、796 行机器字节、2855 B、5 个 GOT relocation、4 个数据 witness、10 个冻结输入通过；另核验 784 个 table 直接调用站点和 159 个目标的有界汇编摘要。它不是运行/组合/互通测试 PASS。

- `EVIDENCE.json`：函数范围、机器码及文本哈希、relocations、vtable/ctors/jump 数据、冻结依赖。
- `TABLE_DIRECT_CALL_SCAN.json`：与 table 基址构造直接相关的定向扫描；存调用点、保存 this 后的使用片段，不存整树。
- `CONTRACT.json`：最小正常域边界与 source 地址。
- `TEST_MATRIX.json`：后续实现所需测试，全部 NOT_RUN。
- `verify_evidence.py`：只读复核脚本。

## 2. modifier table 初始化、使用与重写边界

### 2.1 初始化精确绑定

`asm/modifier_constructor.asm`：

|地址|行为|
|---|---|
|0x6483f4..0x648401|memset(this, 0, 0xad0)|
|0x64840a..0x648411|读 GOT[0x1e8cca8]，写 table+0x250|
|0x64841c|table+0x258 = 0|
|0x64842b..0x648432|读 GOT[0x1e8a338]，写 table+0x6d0|
|0x64843d|table+0x6d8 = 0|

实际 ELF `R_X86_64_GLOB_DAT`：

- `0x1e8cca8 → 0x64a6a0 KNetCommand::NpcSyncMinModifier(char*, KNpc*, KNpc*)`，index0x25。
- `0x1e8a338 → 0x64ab20 KNetCommand::NpcSyncMinWitoutPosModifier(char*, KNpc*, KNpc*)`，index0x6d。

它们是不同 opcode 的有写行为函数，不能挪用为 0x34 modifier。证据保留这两个短函数，避免以“modifier全是空”替代精确绑定。

全局对象绑定证明见 `global_constructor_binding.asm`、`global_functions_constructor.asm`。ELF `.ctors` 中 `0x1c1c7b8` 保存 `0x4b9c55`；该 wrapper 向 `0x4b3dbb` 传 `(1,0xffff)`，满足其初始化 gate。这里只列相关全局构造片段，不宣称任意先前 constructor 异常后仍完成启动。

### 2.2 相关写入口搜索的实证与限度

定向静态扫描原 executable PT_LOAD 内精确指令模式：

`mov rax,QWORD PTR [rip+GOT] ; lea rdi,[rax+0x2950] ; call target`

共 784 处，全部前置 GOT 为 `0x1e8c9e8`，全部 direct-call 与已有架构索引相符，指向 159 个 KNetCommand 相关方法。逐方法提取保存的 this 栈槽及其所有显式使用：

- 130 个方法保存 this 后不再读取。
- 28 个只将 this 重新传给该集合中的方法，相关片段无通过该指针写 table。
- 1 个为 `0x650380`，读取 table 并调 member pointer；本体不写 table。
- constructor 的 `add rax,0x2950` 在 `0x4bf7b3`，另行完整读取，已知写入口是 `0x6483e4`。

这是相关固定形成方式和保存 this 的静态使用证据，不是一般性全程序别名分析。精确 `+0x2c90` / absolute table地址模式未发现额外直接使用，也不能排除动态计算或写入其它 alias。没有把这些扫描阴性当作不可写性的证明。

最小恢复可以拥有私有、按原 constructor 初始化的绑定状态，明确不开放其它未恢复写入口；这项正常域限制须写入实现说明。更广域需继续证明/实现真实 mutation API、间接别名来源和同步规则。

### 2.3 dispatcher 的通用行为

`0x650380(this, signed32 opcode, packet, sourceNpc, receiverNpc)`：

1. 读 `QWORD[this + sign64(opcode)*16]`，为零直接返回。
2. 非零时再次读 method；低位0为直接代码指针，低位1为虚 member pointer。虚分支以 `this+adjustment` 读 vtable，并取 `vtable+method−1`。
3. 最后再次取 `adjustment`，以 `this+adjustment`、packet、source、receiver 同步调用。

调用者的 opcode 来自 `BYTE[packet]` zero-extend，且每个符合玩家 gate 的接收者重读，不是整个 fanout 只取一次。表长0xad0只覆盖0..0xac，而 dispatcher没有长度门；不能把任意u8输入都当安全正常域。0x34在表内。对于默认0x34，只发生第1项首QWORD读取。

## 3. AOI 外层 0x64844a

参数为 `(this, sourceObject, packet, signed32 length, signed32 budget)`。本体保存 this 后不用；region 内的 modifier table始终另从 g_GlobalFunction取得。

1. sourceObject空先返回；packet空再返回。length和budget没有这里的正数预检。
2. 调 `sourceObject.vptr+0x10`。非零即直接视为 sourceNpc。否则调 `vptr+8`；零则返回，非零则用 sourceObject+0x178 经 global+0x12a9e8 的 `0x4bb42e` 找 sourceNpc。此返回值没有判空。
3. 保存 sourceNpc+0x74 的 signed world index 和 +0x7c 的 signed region index。region<0返回；world没有范围门。
4. `GOT[0x1e8df68] → g_SubWorldSet 0x210e300`，读其首QWORD为 subworld array，定位 `array + sign64(world)*0xc70`。
5. 读 subworld+0x18 为 region array，先对 `regions + sign64(region)*0x1f88` 调一次0x6d1478。给它同一 packet、原length、同一remaining引用、sourceNpc。
6. 依次 k=0..7 读取当前region的 `+0x128+4*k` signed neighbor index，<0跳过，>=0调用该邻region。没有排序、去重、排除自身或本人的分支。

原 NPC vtable `0x1c22560+0x10` 是 address point，address point+0x10 的 `0x5d74e8` 返回1。正常已构造 KNpc 因此走直接 NPC 分支；不能混同它与 `NPC+0x138 & 0x200` 的“所属玩家”属性测试。

**source 读取细节：** world和region index保存一次；subworld对象指针保存。region-array指针在每次取neighbor时重新读取。neighbor≥0以后，又读取两次 subworld+0x18，并重新读取该neighbor index，再计算目标指针。不得一次预取完整八邻表；不得额外过滤index0。

## 4. region 两条链与 recipient gate

### 4.1 链表与 pool leaf

`0x6d1478` 先遍历 region+0xc8 的链，再遍历 region+0xf8 的链。都是嵌入哨兵链头，非直接存放first指针的可替换 List。

`0x4f23a8(head)` 调 `0x4f230c(head)`：先读 node+8；若空返回null；再次读取node+8，再读取该next+8；若空返回null；否则第三次读node+8作为返回值。尾部哨兵next为空，所以不会作为recipient body处理。静态模型可以受控arena保存这种原始节点布局，不能把所有链节点一次预解析为recipient数组。

每个活动节点取 `signed32[node+0x18]` 作为 pool index。三个 pool leaf (`0x4d4f3c` 玩家、`0x4bb42e` NPC、`0x4d53e0` 第二链对象) 都是：负index→null；否则读pool+8 signed count，index>=count→null；否则读pool首QWORD，再读8字节项。index0合法。

### 4.2 第一链：玩家

精确顺序：

1. 节点index → GOT global → global+0x12a9e0 → 玩家pool lookup。
2. **不判玩家空**，读player+0x178 → 再读global+0x12a9e8 → NPC pool lookup。
3. 读 signed player+0x2fc link；仅link>=0才调用0x4d49b8(player,4)，读取 `DWORD[player+0x8720c] & 4`。
4. gate：`(link>=0 && flag4==0) || (receiverNpc == sourceNpc)`。
5. gate真：从packet[0]取opcode，重新取得modifier table，调0x650380。
6. **modifier返回后**重新读global+0x130b20取得sender；使用之前保留的player重新读+0x2fc，调用 `sender(link, samePacket, originalLength)`。
7. 无论gate真/假，remaining减1；随后调用Next(currentNode)，即使remaining刚降到0。

self比较是对象指针身份，不是NPC ID比较。负link但self命中仍可将负值交sender；本层不保证底层接受。没有AOI额外距离、阵营、属性type、隐身等gate。不能在本层额外拒绝负link的self。

### 4.3 第二链

节点index → global+0x1307a8 → 0x4d53e0，随后无空门。

- 读 signed对象+0x150 link；负值跳过发送，且不读+0x198。
- link>=0时读DWORD对象+0x198，零跳过发送。
- 非零时读global+0x130b20 sender，再从同一对象重读+0x150，按原length和相同packet发送。
- **不调用 modifier**，没有source-self例外。
- 每个活动节点照样扣remaining并取Next。

不凭这些字段替第二链猜业务类型；最小契约命名为 secondary recipient。

### 4.4 remaining与读取次序

每条链先获取Head，然后循环判断 node!=null && signed remaining>0；因此即便剩余0仍执行Head。第一链结束一定取得第二链Head。外层始终完成八邻index循环，对非负邻region调用两条链的Head；没有remaining<=0时退出AOI的分支。

初始100是在0x64c371明确传入。一共至多100个 recipient body，每个包括未发送的节点。重复链节点/重复region会被再次访问并再次消耗预算，原代码不去重。若源码对象无效、哨兵布局坏或并发修改，原函数可能异常/越界；这些不在正常域。

## 5. packet、长度、sender与累积状态

0x34 builder `0x64c262` 构造 `9+4*N` B，header+1写total−1，source raw NPC ID在+5，pairs在+9。AOI入口接受相同栈buffer及length；本轮正常checker域N=1..5，因此13..29 B。

从0x64844a到0x6d1478：同一buffer地址用于当前region、每个neighbor、第一链和第二链。没有 memcpy/clone、每recipient重建或send后恢复。若某modifier写packet，这些写给后续recipient继续使用；第二链也看见第一链留下的packet。下一玩家的opcode是重新读packet[0]，所以通用路径还可能改变下一次modifier选项。

对于本轮默认0x34：slot34为null，0x650380没有读取/修改packet内容，AOI外层也没有packet store。因此在**保持默认table且sender不写借用packet**的正常域中，所有sender调用得到同一0x34字节内容。不能从这一结论推断所有opcode不变，也不能容许自定义sender改packet后仍强称0x34专用正常域。

sender必须在每次调用前重新捕获。第一链的捕获发生在modifier之后；捕获后才重读link。第二链的捕获发生在两个资格field通过后。两条链都传函数入参length；不是 `packet[1..4]+1`，不会因modifier改header而重算。

已有常规注册链（冻结证据）：0x452e83..0x452ea3用type1注册0x485df4；type1跳表项0x13ad844指向0x676ab6→0x67b1c8；0x67b1f8写global+0x130b20，另一个callback写+0x130b28。AOI只选+130b20，不选+130b28。0x485df4→0x49b88e再进入0x4a6906的buffer-copy路径；0x4a6aff/0x4a6b68以packet为memcpy source。可复用既有transport证据，但本轮终点仍为同步sender边界，不新增socket/ACK/重试/Host映射。

## 6. 最小可实现正常域契约

可以新增独立 `Aoi34` adapter，以原始受控memory/readport与同步sender连接，不运行native指针：

- 输入：已构包0x34 mutable span、固定length、source KNpc identity；正常checker初始budget100。同一buffer借用持续至整个fanout返回。
- 状态：constructor-owned table identity，slot34保留(null,0)；g_GlobalFunction/global/SubWorldSet绑定真实raw视图。每个eligible player仍按调用点读取GOT、table首QWORD，不把整个modifier步骤变成不读取状态的空callback。
- 世界：source world/region、subworld-array、region-array、八邻signed indices、两条真实哨兵链、三个pool及recipient字段的低层读取，在源调用点发生。不能只传“已过滤recipient列表”。
- sender：明确同步 `DirectSender130b20(link,packet,length)` 外部边界，每recipient重新选择；不得异步持有span、改变source/world/链/table或借用packet。其正常返回值忽略。
- 允许正常路径的空source/空packet/negative source region与无效邻region早退；所有会被源代码无空门解引用的pool返回必须有效，这是正常域前提，不能新增无声skip当作原恢复。
- 原生任意非零slot34、不同opcode、virtual member-pointer替换、并发/重入/任意alias写，不属于此专用核。对非零slot34的托管安全拒绝应标NEW域校验，而非宣称GS原本会拒绝。

这足以把现有whole64844a外部边界进一步缩小到可实现的源派生遍历和sender边界；实现与独立回归仍未运行。

## 7. 未闭合与停止点

- 已证：默认table0x34为空、constructor全局绑定、相关固定table使用未见重写、AOI真实顺序/过滤/预算/长度/可变buffer共享。
- 未证：整个进程任意别名路径对table写入的完整否定；真实运行期table快照、热补丁/并发规则；任意nonzero0x34目标。
- 未做：production、AOI实现测试、SDK、原GS运行/仿真、socket送达、同版本客户端消费、GS↔jian2Code翻译。
- 无匹配桥资源不能靠猜映射消除；本轮不索要资源、不造翻译层。

复核：`python3 gs-aoi-modifier-readiness-20261013/verify_evidence.py --root /path/to/workspace`。上面的“可实现”是正常域source readiness，不是实现完成。

## 8. 后续 source-first oracle 准备

按新补充要求新增 `RAW_MEMORY_CONTRACT.md` 和 `ORACLE_FIXTURES.json`，先于未来production准备；没有读取未来实现。最小接口为U8/U32/U64读取加同步sender token映射，文件逐load展开外层、sentinel、pool及sender顺序，并规定NEW非null modifier中止时的prefix保留。

8组人工可审计golden覆盖budget0/1/100、过滤扣预算、self负link、预算耗尽仍18个head、两列表九region、重复/负/零邻region、同buffer生命周期、NEW非null项的中途拒绝、sender每次捕获及link重读。100节点fixture的source-order前缀是region0..6的91项、region7玩家7项和第二链前2项，4项过滤后预计96次send；其余17项不进入body。

`ORACLE_PREPARATION.json`只校验fixture文档的数量、JSON与包字节自洽，不是实现执行或参考算法PASS。所有待实现行为测试仍NOT_RUN。为遵守不运行/仿真GS的本轮约束，oracle准备使用静态expected traces和展开宏，没有执行原GS/CPU，也没有用新模拟器来替代证据。

### 8.1 可接入独立比较的raw fixture冻结

随后与独立实现方对齐实际接口：packet来自Span，opcode直接读Span，不添加虚构raw Read8事件；使用真正的世界/table Read32/Read64事件。新增 `ORACLE_FORMAT.md`、`INPUTS.json`、`EXPECTED_RAW_TRACES.json` 与 `ORACLE_FREEZE.json`，12例在读取未来production之前冻结。

`prepare_raw_oracle.py` 将人工指定的body访问计划按本报告source读取宏展开为期望events；已运行的是声明式期望数据生成，不是candidate测试、原ELF/CPU/GS执行。输入和expected分离；实现方在冻结前只能读取FORMAT/INPUTS。新增两种NEW域拒绝及null source/null packet，implementation实测仍待独立comparison。

原8例静态golden仍保留；raw版共有12例。budget0预期119次raw read且0次send；budget100预期2034次raw read、96次send；两链九region预期443次raw read、18次send。额外的opcode字段由Span读取，不伪装成world-memory event。

封包复核支持显式 `verify_evidence.py --root /path/to/recovered/workspace`，原始ELF和旧证据的精确依赖见 `SOURCE_DEPENDENCIES.json`。table定向扫描的可复核摘要已去除objdump首行本机路径的影响；不需要复制ELF或启动SDK。

正式source目录可以携带10个小型冻结依赖于 `dependencies/<原相对路径>`；verifier优先用该副本，缺少才从--root读取。`--elf`可直接指定原ELF，仍强制相同SHA256。完整原ELF和architecture数据库不打包复制。

## 9. 后续独立candidate验收

另外的 `gs-aoi34-fanout-candidate-20261013` 已按本source契约实现限定域核。本证据作者在oracle冻结后才读取production，未修改production，也没有抢占SDK。`INDEPENDENT_COMPARISON.json` 对12例3552个实际raw/send事件、131次Send逐项PASS；真实packet backing每send都由harness的Unsafe.AreSame独立检查。

`FINAL_REVIEW_RESULT.json` 和 `PE_REVIEW.json` 确认最终production SHA `04f9ede592b11867239b5ec2553911e5946304f9022e1ae2f248dbfa3a60de54`，kernel PE `f87e1c9709bef5bc1adbaeaba6b966b1ca0b97dd279859c4655d35360ffc2a25`；harness实际IL调用production，并引用原InplaceAttributeCallers raw-interface owner及CheckerRouting sender-interface owner。

实现方另完成19组focused raw-arena/domain测试及10个已编译行为mutant挑战；本作者检查源码、测试脚本、结果记录与恢复后的最终PE，未自行重复SDK执行。标准csproj/MSBuild尚未验证。完整十slot checker组合、Host/socket/客户端与桥翻译仍在外部；任意modifier-table恢复仍不成立。

复核candidate：`python3 source/review_final_baseline.py --candidate /path/to/gs-aoi34-fanout-candidate-20261013`。该脚本只读PE metadata、文件哈希及既有actual，并运行独立Python trace比较，不运行SDK/GS。
