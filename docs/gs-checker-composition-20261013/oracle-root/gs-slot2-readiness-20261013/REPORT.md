# slot2 caller 0x52ff94：完整静态契约与实施就绪性

## 结论

**完整 slot2 已具备隔离实现条件。八项来源均为相同的原始 DWORD 数组 getter，不存在尚未闭合的复杂 getter，无需截前缀或用 stub 代替尾部。** 推荐的下一片是完整八项 caller、既有 helper532334、同源 flag/owner 读取边界及独立 trace oracle。真实 Host/NEW 对象与属性对应关系仍需另外接线验证，本报告不宣称已集成。

最重要的契约：

1. 固定次序是属性索引 `01,0e,10,11,1f,1e,21,20`，不是排序后的索引次序。
2. 所有八项 cache 都是完整 DWORD；其中 selector18/19 仍只发低16位。这两项高16位改变可能只补发一次相同 wire 值，随后 cache 可稳定，不是窄cache的持续重发。
3. 每项先读 cache32，再调用 getter；判异后再调用一次相同 getter，第二次 raw32 直接传 helper。不能用 snapshot、把第二次结果换成第一次，或在第二次值回到旧cache时取消追加。
4. 入口真实执行 flag→可选 owner resolver。resolver 内部再次读 flag，可能访问 player pool；解析的 owner 保存到栈后没有任何读取。它不控制属性检查，也不读取 owner 字段，但整个读取前奏仍是原始 trace 的一部分。
5. 没有入口容量预检查；helper 返回0才结束 slot。最后一项不论 helper 结果都走同一出口。caller 无稳定 bool 返回契约。

本轮仅报告、完整源码字节证据、静态核验脚本和 oracle 设计。未改 production、未执行/仿真原ELF、未占SDK、未上传 Git/Library。源 SHA256 为 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

后续按父任务补充：已在读取任何slot2 production之前生成并冻结独立原始内存规格、223条单次调用fixtures及16组连续两次调用fixtures。另一个只读审核者独立复算223条的端口顺序/状态并通过。该结果仍不是production测试PASS；真实候选消费这些fixtures后的结果应另报。

## 1. 函数边界与来源

- 源动态符号直接记载入口 `0x52ff94`、大小867 B，函数本体为 `[0x52ff94,0x5302f7)`；`0x5302f7` 是下一函数前的单字节 NOP。捕获范围明确包括该 padding，至 `0x5302f8`。
- 本次6个完整函数范围（含两处 padding）共2358 B：slot2、0x532334 helper、0x4d483a getter、0x4b9eee flag、0x5ffb94 owner resolver、0x4d4f3c pool lookup。
- caller共有26个直接call：flag1次、owner resolver1次、getter16个静态调用点、helper8个静态调用点。实际执行数量随比较和提前退出变化。
- constructor 的 slot2 归属复用已闭合的 init 材料；本次又独立验证 GOT `0x1e89d50` 的 R_X86_64_GLOB_DAT 目标、原始 dynsym/名称 bytes。GOT 文件初值0不代表正常加载后的函数指针0。
- 除精确动态符号外，不使用 objdump 显示的“最近符号+偏移”给 getter、helper、字段补业务名称。

## 2. NPC 与 owner 前奏的完整顺序

1. `0x52ffa5` 检查传入 NPC 指针。null在 `0x52ffaa` 跳至 `0x5302f0` epilogue，不读 flag/cache/来源，不调用 helper，不修改checker。不要求 checker.owner 非空，也没有 link 检查。
2. 非null先把本地 `[rbp-0x18]` 置null，然后 `0x52ffbf` 调 `0x4b9eee`。该函数仅在 `0x4b9efa` 读 `NPC+0x138 DWORD`，返回 `raw & 0x200`。
3. 外层 flag 为0时跳过 resolver，仍处理完整八项属性。非0在 `0x52ffd4` 调 `0x5ffb94`。
4. resolver于 `0x5ffba7` **再次**调用 flag getter。第二次为0即返回null，不读NPC owner index/pool。不能将两次flag合并为同一bool快照。
5. 第二次非0，按机器顺序读 `NPC+0x13c DWORD`（`0x5ffbb9`）；经 GOT `0x1e8e4c8` 取 `g_GlobalVariable` 对象地址（`0x5ffbbf`）；从该对象 `+0x12a9e0` 读 pool 指针（`0x5ffbc6`）；随后 `0x5ffbd2` 调 pool lookup `0x4d4f3c`。本次验证该GOT的动态重定位到 `0x1f67ea0`，没有把GOT原始零值当成运行时null。
6. lookup先对index做 signed32 `<0` 检查。负值返回null，不读pool字段，但**前一步pool指针的加载已经发生**。非负才读pool+8的signed32 count，要求index<count；count<=index则null。合法时才读pool+0的数组基址，并从index项读QWORD。index0合法，null项直接返回null。
7. caller `0x52ffd9` 把resolver返回值存至 `[rbp-0x18]`，后文没有读取该栈位置。全函数该位置只有初始化和返回值保存两次写。owner为null/非null均不改变属性执行次序，不读取owner字段，也不重复解析。

因此这不是“只有玩家才同步的slot”，也不能因 owner 返回值未使用便删掉原先已经执行的读链。要求相同读取轨迹时，应复用同源 resolver 或保留每个原始读取；不得传入外层flag快照后跳过内部第二次读取。它不读取checker+0x1a0；真实NPC↔player↔checker是否绑定同一身份由Host接线另证。

这里记录的是原机器内存load，不是原版存在同名callback。slot2测试的GlobalAddress/PoolPointer端口是选定的NEW读取抽象；先前slot1预绑定稳定pool对象、slot9以完整resolver作外部边界，在其正常串行、无alias、稳定身份前提下可采用不同层级。没有证据据此宣称先前片段少了正常域业务调用或实现错误。

## 3. 八项读取、比较、重读与 helper

所有地址/索引/偏移为十六进制。每一行共用 `0x4d483a`，实参base=`NPC+0x1c0`，getter在 `0x4d484f` 返回 `DWORD[base+signext32(index)*4]`；本体没有范围检查、钳制、转换、加成或其它复杂调用。

|次序|attr index / NPC偏移|cache DWORD / cache读点|比较getter → 值getter|selector / helper调用|wire type顺序|
|---|---|---|---|---|---|
|1|01 / +1c4|+c4 / 52ffe1|52fff9 → 530019|11 / 53002c|10,11|
|2|0e / +1f8|+c8 / 530042|53005a → 53007a|15 / 53008d|14,15|
|3|10 / +200|+cc / 5300a3|5300bb → 5300db|18 / 5300ee|18|
|4|11 / +204|+d0 / 530104|53011c → 53013c|19 / 53014f|19|
|5|1f / +23c|+d4 / 530165|53017d → 53019d|25 / 5301b0|24,25|
|6|1e / +238|+d8 / 5301c6|5301de → 5301fe|27 / 530211|26,27|
|7|21 / +244|+dc / 530227|53023f → 53025f|29 / 530272|28,29|
|8|20 / +240|+e0 / 530284|53029c → 5302bc|2b / 5302cf|2a,2b|

全部helper目标都是 `0x532334`。具体cmp地址、helper失败出口、cache读点和value参数设置与source bytes逐点对应，见 `CONTRACT.json` / `DIRECT_CALLS.json`。静态核验同时检查8组 getter/index、selector立即数和cache偏移，没有仅凭列表描述判定一致。

- 先将完整DWORD cache读入EBX，再调用getter返回EAX，以 `cmp ebx,eax` / `setne` 比较全部32位。这里只做相等判断，signed/unsigned表示不影响结果；不存在符号扩展16位或8位cache。
- 初次相等就直接下一项，不执行值getter、不检查helper容量。
- 初次不同就重读同一来源，然后原样把EAX传入EDX。第二值不再比较，不能用dirty字典预取全部值。例如cache=10、两次getter依次11和10，仍尝试追加10。
- cache在比较getter之前加载；若测试通过getter注入外部cache修改，比较依然使用原先EBX。这种注入只验证读次序，不证明源系统支持并发/重入。
- 索引顺序1f→1e、21→20不可调换。payload顺序也不可按type排序，必须以caller顺序和实际容量停止点为准。

## 4. cache / wire宽度与重发

八项helper都完整保存第二次getter的32位bit pattern，无范围限制或符号规范化。

- selector11、15、25、27、29、2b：wire为高16→低16；cache保持完整DWORD，所有raw32位模式均可精确往返到这两个pair。
- selector18、19：wire仅低16；cache仍完整DWORD。例旧cache=`0x00001234`，稳定getter=`0x00011234`，会发送同样的wire值`0x1234`一次，并把cache更新为`0x00011234`；下一次相等而不发。
- 对slot2，`0x00008000`、`0xffff8000`、`0x0000ffff`、`0xffffffff`都是不同的32位值；各自成功保存后，只要来源保持同一raw32都能收敛。不要套用slot1/9的窄cache符号扩展规则。
- slot2没有“缩窄cache后持续判异”的分支。此结论仅描述slot2，不授权修复任何其它slot原有的窄cache重复发送行为。

## 5. 容量、写入时点、失败与返回

沿用已闭合helper契约，本次重新捕获完整本体及27个switch表项（8个有效selector、19个default）：

- `checker+0x1bc` 是signed BYTE count。正常域为0..5，物理pending是5对，起点+0x1a8，每对type16/value16。
- 全部selector先过 `count<=4`；六个双pair再要求严格 `5-signext8(count)>2`，因此只接受0/1/2。**count3有两个空位仍拒绝双pair**。selector18/19单pair接受0..4。count5均拒绝。
- 双pair成功顺序：高type16→高value16→count加1→完整cache32→低type16→低value16→count加1→返回1。单pair：完整cache32→type16→value16→count加1→返回1。
- 所有正常容量拒绝均在该helper写任何cache/pending/count前返回0；default/out-of-range selector也返回0无写。本caller只使用8个有效selector。
- caller本身不读count，不能因count3/4/5预先跳过flag/getter。在发生helper拒绝前，当前字段已经完成第二次getter；此前相等的字段也已经依次读取。
- 前七项helper返回0分别跳到 `5302dd/e0/e3/e6/e9/ec/ef`，再统一退出，不看后续属性。之前成功追加的cache和pair保留，没有事务回滚、清count或跳过失败项继续。
- 第八项在 `0x5302d4` test、`0x5302d6` sete后，`0x5302db` 无条件到epilogue，成功和失败均结束。
- epilogue只恢复寄存器并ret，没有统一返回值赋值。null入口、相等分支及helper出口的RAX残留不同，不能当作原caller成功bool。外层调用方契约可设计void，诊断结果必须标为NEW自定。
- 下次slot访问仍从第1项开始。本caller既不推进slot、不清pending、不编码packet，也不发network/检查ACK。pending drain是外层职责。

负signed-byte count位模式（原始128..255）不属于上述正常域。原helper的signed比较会接受其中一些状态，并可能形成负索引；不能把它们描述成安全容量拒绝。NEW防护若加入，须单列为工程保护，不冒充原实现。

## 6. 初始化与最小可实现范围

复用已闭合init：完整reset把八个DWORD cache全写0，+d4存在重复写；Notify subtype0e局部reset也把它们写0，但不改变slot/count。不能借此自动清pending或强制补发当前值0。

最小有用、无stub的隔离恢复范围就是完整slot2：

1. 以 `RunSlot2(checkerView, nullableNpcIdentity, rawReadBoundary)` 表达，无slot层成功bool。
2. 原始边界至少提供 `ReadNpcFlags32`（可重复）、`ReadNpcOwnerIndex32`、`ReadPlayerPoolPointer`、`ReadPoolCount32`、`ReadPoolEntryArrayPointer`、`ReadPoolEntry64`、`ReadNpcAttribute32(index)`。若上游slot1已有完整同源resolver，直接复用它并保留内层flag再读，不另造player snapshot。
3. 八项cache通过既有checker存储读取，helper直接复用已发布scalar59中的0x532334对应原始分支；不可用常规“剩余>=2”的batch append替换严格容量规则。
4. 测试接口应能够观测逐次读、helper调用及完整checker字节；不能只给一次取得的属性结构体，再声称复现原逐次getter。

**无源 getter 缺口；仍未闭合的集成项**：NEW中NPC身份与+1c0数组是否一一对应；索引01/0e/10/11/1f/1e/21/20的真实业务生产点；flag/index/pool内存关系的适配；对象生命期/可读性；scheduler到此slot的真实接线与packet发送。正常控制流隔离实现不需要先给这些字段猜测业务名，更不能用常数0、假owner或stub掩盖Host缺口。

## 7. 证据、复算与测试状态

- `EVIDENCE.json` 保存完整函数source_hex、PT_LOAD映射file offset、SHA256，以及helper全表、两个GOT/rela/dynsym/name原始bytes；`asm/`为逐字节反汇编。
- `CONTRACT.json` 为机器可读逐项契约；`DIRECT_CALLS.json` 有26个caller直接call的源bytes和独立E8目标解码。
- `INPUTS.json` 固定复用helper/init文件的哈希，默认核验不要求旧工作区路径；加 `--verify-upstream` 可验证本工作区来源副本。
- `ORACLE_DESIGN.md` / `oracle/FORMAT.md` 描述独立测试边界；`oracle/source_inputs.json` 为原始注入输入，`oracle/source_scenarios.json` 为223条冻结输入/期望；`oracle/linked_scenarios.json` 为16组保留cache/pairs、仅外部count drain后复访的连续两次调用。规格自检和独立复核通过，**不是已通过的production测试**。

静态复算：

`python3 gs-slot2-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream`

缺省只读；只有显式 `--capture` 会重建本目录证据。静态核验PASS与真实Host运行验证严格分开，不能从本报告得出“slot2已上线/已接通”的结论。

独立规格自检：`python3 gs-slot2-readiness-20261013/oracle/verify_oracle.py`。它只运行另行编写的数学/原始内存规格，不调用ELF、SDK或任何production代码。只检查实际端口回调和最终状态；source诊断标签不冒充actual。
