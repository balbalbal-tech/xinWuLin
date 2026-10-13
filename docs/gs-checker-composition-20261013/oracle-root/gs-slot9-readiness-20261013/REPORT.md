# GS slot9 caller 0x5317d4：最小闭合就绪性

2026-10-13 UTC。结论：**现有静态证据足以实施一个独立、同步、默认 globals 快照域的 slot9 caller 纯核。** 应直接复用已验证的 indexed helper，并把同一 NPC 的逐次读取及入口 probe 保留为外部边界。不需要先实现所有 NPC/owner/Host 映射，也不能把测试读端口当成这些映射已经完成。

本轮仅静态研究与独立 trace oracle 建议：没有生产实现、SDK运行、原 GS 执行/指令仿真、Host/client 修改、上传。源 ELF SHA256 为 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

## 1. 最重要的四个语义限制

1. **cache 是 signed WORD，getter 是完整 DWORD。** `0x53183a movzx`随后`0x53183f movsx ebx,ax`使缓存先符号扩展；`0x531860 cmp ebx,eax`比较完整32位。不能把getter先截16位，也不能把cache当unsigned16。
2. **每个判异项条件性二次读取。** 第一读仅用于判同，第二读才传helper；不重比第二次值。即使第二读回到旧cache，也照样调用helper。
3. **满count不阻止getter。** caller没有入口容量检查。一次判异仍先完成两个getter，再进helper发现count5并返回0；caller这时才提前正常返回。之前成功项不回滚，之后项不再读。
4. **每次都从i=0开始。** 没有slot内游标。drain后重访会重新比较首项，不保证最终访问到尾项：若getter稳定返回0x0000ffff而cache为0xffff，则signed cache=-1与getter65535持续不同，前五项可反复占满队列，使后项一直无法提交。

## 2. 完整调用顺序与入口 probe

原函数范围`0x5317d4..0x5318cd`，完整70条指令、249字节。

- `0x5317e5/ea`：NPC参数为null直接到epilogue；不读取checker、flag、owner或属性。
- `0x5317ff`：调用`0x4b9eee`。该getter读NPC+0x138 DWORD并AND 0x200；caller判断返回值是否非零。
- 非零时`0x531814`调用`0x5ffb94`，返回指针仅在`0x531819`写局部变量[rbp-0x20]。该局部变量之后从未读取；owner=null不阻止属性循环。
- `0x5ffb94`本体又调用一次`0x4b9eee`，再按结果读取NPC+0x13c并查player pool。若以整个owner resolver为边界，必须实际调用该边界一次，不能拿第一次flag结果/预先缓存owner替代。
- `0x53181d`初始化i=0，先跳到loop guard。
- `0x5318af/b5/b8`每轮从global读取limit并以signed i<limit判断；默认limit10。
- 先读当前cache WORD并符号扩展，再调用第一次getter；相等跳到i++，完全不调用第二getter或helper。
- 不相等则重新读取getter-base global、重新调用同一getter索引；以第二次完整DWORD结果调用`0x5330c8`。
- helper返回0，`0x5318a9`转到epilogue；非零则i++继续。

完整函数只有五个静态直接call点：flag一次、owner resolver一次、getter两处、helper一处。没有发送、清count、推进slot、sleep、scheduler或可靠投递逻辑。原caller结果不被checker调度用于判断是否推进；建议管理式接口返回void，不创造Recovered success/failure协议。

## 3. 十项映射和取值宽度

默认globals：

- caller getter base `[0x1e955b4]=0x191`。
- caller helper selector base `[0x1e955b8]=0x72`。
- caller exclusive loop limit `[0x1e955bc]=10`。
- 复用helper另依赖`[0x1e955a8]=0x72`和inclusive index limit`[0x1e955ac]=10`。

每个i=0..9：

- getter raw signed index = 0x191+i，即0x191..0x19a（十进制401..410）。
- getter receiver = 同一传入NPC+0x1c0；本体`0x4d483a`对index符号扩展后按4倍寻址读取DWORD，无范围检查、钳制或原生写副作用。
- 默认域NPC相对DWORD地址 = +0x804..+0x828，步进4。这只是原偏移证据，不是NEW对象字段映射。
- cache WORD = checker+0x168+2*i，即+0x168..+0x17a。
- wire/helper selector = 0x72+i，即0x72..0x7b。
- 成功由既有helper将第二getter值取低16写cache和pending。比较前不截断。

完整逐项表在`oracle/INDEX_MAP.tsv`。caller不会生成0x7c；helper本体接受的第11项index10→+0x17c重叠保持原helper契约，不能因此把caller扩展成11项。

可直接用32位位模式描述比较：将cache转为`unchecked((uint)(int)(short)rawWord)`，与第一次rawGetter32比较相等。举例：

- cache8000 / getterffff8000：相等，不追加。
- cache8000 / getter00008000：不同，即使低16相同仍追加。
- cacheffff / getterffffffff：相等。
- cacheffff / getter0000ffff：不同。
- cache0000 / getter00010000：不同；若第二读00020000，成功写cache0000并追加value0000。

## 4. 建议接口：最小闭合但保留读取时序

以下仅为设计签名，尚未生产实现：

`Recovered_CheckSlot9DefaultGlobals(Span<byte> checker, IRawSlot9NpcReads? npc) : void`

同一个`npc`端口代表本次调用的同一原始NPC观测目标。建议端口仅有：

- `uint ReadPlayerMask4b9eee()`：一次原flag getter边界；正常输出0或0x200。
- `void ObserveOwnerResolver5ffb94()`：一次完整原owner resolver边界的正常返回；原结果未使用，因此不把owner映射或返回对象加入caller核心。命名必须说明它需要真实执行原对应读取，不是可以忽略的日志事件。
- `uint ReadAttribute4d483a(int rawSignedIndex)`：每次调用才读取目标DWORD。不得传入预合成的属性快照、Dictionary、10项列表或预先成对值来充当生产读取接口。

caller核心按完整入口顺序调用这些操作，然后直接复用`Recovered_Append5330c8DefaultGlobals`。不要新增可注入的“任意append成功bool”替代既有helper；测试可以记录逻辑调用，但生产应绑定已闭合实现。

若实施者只选择恢复从`0x53181d`起的循环，必须命名和文档明确LoopOnly，并把前置flag/owner probe列为调用者职责；不能静默删掉这两条边界后声称恢复了整个`0x5317d4`。推荐完整入口版本，成本很小且顺序更可核验。

### 管理式正常域和NEW保护

- npc为null应先直接返回，不读取checker；这是原函数可证的早退。若决定统一提前验证checker，则null+非法视图的行为差异必须单独标NEW，不能称同原版。
- 非空NPC：caller-owned checker视图0x1c0字节，count0..5，串行访问，无重入或外部修改checker。可在任何外部回调前增加长度/count写前异常保护；这属于NEW坏状态域，不是原全路径行为。
- 源端口可以为顺序测试在两次读取间提供不同值。原getter本体只是内存读；这种测试用来防止优化掉第二观察，不宣称原getter有自身副作用。
- 不保证native故障、C++异常、非法地址、进程并发或被修改globals的等价。外部读取未正常返回时，不得凭空增加finally drain、catch重试或成功前缀回滚。
- globals在原函数内多次重读，不能证明运行时不变。DefaultGlobals API只声称原ELF固定初值域，且绑定既有DefaultGlobals helper。将来若支持动态globals，须另起完整契约；不能只开放一份入口快照参数就声称恢复逐次global读取。

## 5. 与CheckerDrain的组合边界

slot9是调度器原slot9的真实执行边界之一。应操作同一checker存储；不得只返回pair列表让外层统一回写cache。

正常顺序：CheckerDrain入口资格/同一NPC解析 → ExecuteSlot9 → slot9正常返回 → 调度slot9推进到0 → 按nextSlot=0选择self drain → builder正常返回后仅count置0。

- slot9 helper容量失败属于slot正常返回，仍由外层推进/drain已有成功前缀。
- slot9本身不推进slot、不清count、不调用0x34编码或网络发送。
- 下一次真正调度到slot9时重新i=0；不保存上一次失败索引，不在同一tick自动继续余项。
- 前五项可被signed/full-width判异反复选中，不能引入防饥饿游标、低16去重、可靠队列或每次优先失败项后声称原逻辑。
- 若某个其它slot未恢复，依然由CheckerDrain显式外部executor负责；slot9实现不扩大为十槽生产链。

## 6. 独立trace oracle建议

`oracle/TRACE_SCENARIOS.json`含12条静态路径预期；详见`oracle/FORMAT.md`。它们由原ASM分支、宽度及既有helper契约手工指定，不读取生产C#，不是GS实跑记录。build_trace_fixtures.py仅展开这些明确路径，不是通用caller执行模型。

覆盖：null早退；count已满但全部signed相等仍读完10项且不调用helper；player probe后owner返回null仍继续；第二读改变；第二读回到旧cache仍追加；getter高16影响判异；ffff符号差异；满count也完成二次getter；count4时保留成功项后失败；十项变化第一轮第六项拒绝；外部drain后重访从首项重查；稳定高值导致尾项饥饿。

实施验收应同时断言getter调用序列/返回脚本消耗和整份checker字节，而非仅断言最终pair集合。其它cache、slot、owner、relation words、padding、未活动pending物理槽均保持。需要覆盖5个可写pending slot、外侧canary、所有合法初始count0..5；映射全10项可复用INDEX_MAP.tsv。

额外NEW异常观测建议：flag/owner resolver、第一/第二getter、前项已成功后的getter分别抛出时，确认没有未经授权的复位/回滚/重试。这些只约束新实现工程边界，不称原C++异常等价。

## 7. 本轮实际验证及交付限制

`verify_static.py`已重新读取匹配ELF，经PT_LOAD定位字节，并用GNU objdump复核5段完整函数602字节/170条指令、33条关键语义见证、5个caller直接call点、5个global初值及其RIP引用、十项静态索引映射。PASS。

EVIDENCE.json内嵌完整连续源bytes、逐条规范指令和函数hash。INPUTS.json记录原闭合/调度readiness/indexed core参考来源身份。MANIFEST.json只列本研究目录文件，不含原ELF、SDK、生产或旧依赖副本。

复算：`python3 gs-slot9-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`。

独立生产实现的证据阻塞项：无（仅上述默认快照/正常域/外部读取边界）。真实NPC/owner/pool/Host接线、原客户端互通、网络送达、运行时globals修改仍未验证，不应被本研究结论覆盖。
