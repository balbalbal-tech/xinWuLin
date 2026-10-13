# slot4 caller 0x5305e0：完整静态契约与实施就绪性

## 结论

**完整 slot4 的九项 caller 可作为下一片隔离实现；所有来源都通过已逐字节核验的原始 DWORD 数组 getter，不存在需要截断、猜值或 stub 的复杂 getter 缺口。** 这只代表原 GS 源契约闭合，Host、真实 NPC/属性生产点、scheduler/发送链及 NEW32/36 接线仍未完成。本轮没有生产代码、SDK、Git/Library 上传，也没有执行或仿真原 ELF。

关键结论：

1. 九项顺序为 `12,13,14,15,16,(9e→9d),1b,1a,e4`，selector 为 `34,35,36,37,38,3d,3e,3f,4f`。
2. 九项 cache 都是有符号 WORD，先读并扩展为 32 位后再读来源；helper 存低16位。非符号规范的稳定 raw32 会在每次有容量的访问中重复追加，不能擅自改成 unsigned 比较或全 DWORD cache。
3. 复合项每轮先读 9e、左移8位，再读9d做32位加法。**没有字节mask，不是OR，不饱和**；比较不同才重新按同序读取两个属性，第二组计算值直接传 helper。
4. **入口没有 NPC null guard**，立即进入 flag 读取；不能照抄 slot2 的 null 静默返回。owner resolver 内部再读 flag，返回的 owner 只保存在栈中，从未读取。
5. 每项 helper5329b2 只追加一个pair，正常 count0..4成功，count5拒绝。caller 没有提前容量检查，失败项第二次 getter 已经执行；前缀成功保留，后续停止。
6. full reset 清全部九个WORD；partial reset 0x52fab2 **只清前八项，保留最后 +0x104 / selector4f**。局部reset也不清slot、count或pending。

源 SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

## 1. 证据边界与调用覆盖

精确 dynsym 记载 `_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc` 在 `0x5305e0`，1059 B；独立 `.eh_frame` FDE 同样界定 `[5305e0,530a03)`。捕获包括末尾单字节NOP，至 `530a04`。完整 caller 有31个直接call：外层flag1、可选owner resolver1、getter20、helper9；执行数量随分支变化。

本目录捕获9个完整函数范围，共3419 B（含caller对齐NOP）：caller、helper、attribute getter、flag、owner resolver、pool resolver、constructor、full reset、partial reset。constructor/reset仅用于构造与reset字段证据，不将其未展开的所有下游调用宣称为本轮闭合内容。

constructor `52f29b` 从GOT `1e8dc50`加载函数地址，`52f2a2`写checker+40，对应16字节成员函数条目的slot4。GOT的R_X86_64_GLOB_DAT重定位指向精确dynsym入口；文件内GOT初值0不是加载后函数为null。global GOT `1e8e4c8`也独立核验到`g_GlobalVariable`符号值`1f67ea0`。

`EVIDENCE.json`保存完整source_hex、PT_LOAD/file offset、函数哈希、FDE文本、完整28项switch表、GOT/rela/dynsym/name原始bytes；`DIRECT_CALLS.json`保存每个E8的原始字节与独立相对目标解码。没有根据objdump“最近符号+偏移”给getter或字段猜业务名。

## 2. 入口与 owner 读取轨迹

- caller在`5305f3`初始化局部owner为null；`530602`不经任何NPC空指针判断，调用flag getter `4b9eee`。
- flag getter `4b9efa`读取`NPC+138 DWORD`，`4b9f00`按`0x200`与运算。外层为0时跳过resolver，继续九项。正常调用域必须有可读NPC，以及分支实际触达时可读的global/pool/array；本契约不将null当作正常空操作。
- 外层非0时`530617`调用`5ffb94`；resolver的`5ffba7`再次调用flag。第二次为0直接返回null，不读index/global/pool。两次flag不能合成一次snapshot。
- 第二次非0：`5ffbb9`读`NPC+13c DWORD`，`5ffbbf`读global GOT对象地址，`5ffbc6`读global+12a9e0的pool指针，然后`5ffbd2`调用`4d4f3c`。
- pool lookup先判断index signed32<0，负值直接null，不读pool字段；但上一步global/pool指针加载已经发生。非负才在`4d4f51`读取pool+8 count，以signed32比较要求count>index；合法时`4d4f5d`读pool+0数组指针、`4d4f6d`读array[index] QWORD。index0合法，null数组项直接返回null。
- caller `53061c`保存返回owner到rbp-18。全函数该栈位只有初始化/保存两次写，没有后续读取；owner为null或非null不控制九项、不读取owner字段、不读checker+1a0。不能因为结果没用就删掉已执行的读取链。

额外工程null检查或invalid-handle拒绝可以作为NEW保护设计，但必须标记为适配层保护，不宣称原caller行为。不要制造假owner以遮盖真实Host缺口。

## 3. 九项逐项源契约

下表地址、偏移、索引、selector为十六进制。

|次序|属性索引 / NPC源偏移|cache WORD / 读点|比较getter → 发值getter|比较点|selector / helper call|
|---|---|---|---|---|---|
|1|12 / +208|+f4 / 530624|530640 → 530660|530645|34 / 530673|
|2|13 / +20c|+f6 / 530689|5306a5 → 5306c5|5306aa|35 / 5306d8|
|3|14 / +210|+f8 / 5306ee|53070a → 53072a|53070f|36 / 53073d|
|4|15 / +214|+fa / 530753|53076f → 53078f|530774|37 / 5307a2|
|5|16 / +218|+fc / 5307b8|5307d4 → 5307f4|5307d9|38 / 530807|
|6|9e→9d / +438→+434|+fe / 53081d|530839,530857 → 53087b,530897|530860|3d / 5308ab|
|7|1b / +22c|+100 / 5308c1|5308dd → 5308fd|5308e2|3e / 530910|
|8|1a / +228|+102 / 530926|530942 → 530962|530947|3f / 530975|
|9|e4 / +550|+104 / 530987|5309a3 → 5309c3|5309a8|4f / 5309d6|

所有call都指向`4d483a`，base=NPC+1c0；getter在`4d484f`返回`DWORD[base+signext32(index)*4]`。完整本体只有索引地址计算和读取，无范围检查、加成、虚调、clamp或下游复杂getter。

每项先 `movzx eax,WORD[cache]`，接着 `movsx ebx,ax`，将低16位作为signed16扩展到32位。然后才执行比较getter，与EBX做完整32位相等比较。相等不重读、不helper、不检查容量。不同则重新读来源，第二个结果不再比较，直接传helper。即便第一次读11判异、第二次回到旧cache10，也仍追加10。

cache先于getter读取还意味着：测试若在getter边界模拟cache突变，当前比较仍使用已读EBX。此类故障注入仅验证读次序，不证明原系统并发/重入被支持。

### 第6项的准确算术

比较组：先`9e`读结果留R12D，`530841 shl r12d,8`；再读`9d`，`53085c lea eax,[r12+rax]`取低32位。发值组同序读，`530882 shl ebx,8`，`53089c lea edx,[rbx+rax]`取低32位。两组均为：

`v = ((raw32(9e) << 8) + raw32(9d)) mod 2^32`

这不是两个unsigned byte拼接。例如9e=0x1、9d=0x100得到0x200；OR会错误得到0x100。9e=0x1、9d=0xffffffff得到0xff。9e=0x01000000、9d=0左移回绕得到0。任何提前截低字节、signed checked overflow、饱和、64位不回绕或更换读序都改变原语义。

## 4. 窄cache与稳定重发

helper九种selector均缓存`low16(v)`，发一个`type16=selector,value16=low16(v)`。后续比较却是`signext16(cache)`与完整来源raw32。因此相同来源能够稳定不发，当且仅当来源raw32等于低16位的符号扩展：`00000000..00007fff`或`ffff8000..ffffffff`。

- `00007fff`、`ffff8000`、`ffffffff`成功保存后能收敛。
- `00008000`、`0000ffff`、`00010000`、`80000000`即便稳定不变也继续判异；只要轮到它且有空间，会重复发同样低16位。
- 第6项按计算结果判断是否符号规范，不能只看9e/9d单项范围。9e=80、9d=0算得8000会重复；9e=00ffff80、9d=0算得ffff8000可稳定。
- 狭窄cache重复追加还会消耗前缀容量，推迟后项；不能把这种行为“优化”成只发一次而仍称同源恢复。

## 5. helper、容量、失败和返回边界

`5329b2`入口`5329c4`读count BYTE；`5329cb cmp al,4`和signed `jle`接受正常0..4，拒绝5。它先查容量再做selector switch；合法selector只有本caller使用的9个，34..4f范围内其余19个及范围外都返回0无写。表28项已逐字节核验。

每个成功分支先写对应cache WORD（各指令位置见CONTRACT），然后公共尾部依次：

1. 再读并符号扩展count，写pending[count].type WORD（`532adf`）
2. 再读并符号扩展count，写pending[count].value WORD（`532b0a`）
3. 再读count、低8位加1，写回+1bc（`532b21`）
4. 返回1（`532b27`）

pending起点+1a8，每对4 B，物理5对。没有去重、double-pair规则、回滚或value范围限制。本正常域假设串行、helper过程中无人突变checker。负signed BYTE count（raw80..ff）会通过signed容量比较并形成负索引，不能把它们描述为正常安全拒绝；NEW防护必须单列。

caller自身从不预读count，失败当前项已完成发值getter。前8项helper返回0分别跳`5309e4/e7/ea/ed/f0/f3/f6/f9`，然后到`5309fa`epilogue；后项完全不读，之前成功追加保留。第9项仍执行test/sete/test，但`5309e2`无条件到epilogue，成功失败都是结束。下次访问从第1项再开始，没有游标续传、清pending、slot推进或网络发送。

原caller没有统一返回值赋值。不要用残留RAX作为稳定的成功bool，也不要要求production返回oracle的诊断stop_reason。可以暴露NEW诊断，必须注明不属于原ABI。

## 6. 初始化与集成缺口

完整reset `52f3a2`在`52f4ec,52f4f9,52f506,52f513,52f520,52f56f,52f57c,52f589,52f60c`清九个WORD。

partial reset `52fab2`在`52fb8b,52fb98,52fba5,52fbb2,52fbbf,52fc02,52fc0f,52fc1c`清前8项；完整438B函数中没有+104写入、没有calls，没有count/slot/pending修改。因此它不会强制selector4f补发，当前值为0而cache重置为0也不会凭空产生差量。精确完整地址在`RESET_EVIDENCE.json`。

最低有用范围是完整九项slot4 + 已闭合helper5329b2 + 同源flag/owner读取边界。可复用已存在的原始NPC reader/resolver，但必须保留每次读取，不能输入一份预聚合snapshot后声称相同trace。

仍需单独证实：NEW里NPC身份与属性索引真实生产点一一对应、flag/index/pool关系与生命期、scheduler调用及packet发送。没有业务名称缺省值、constant0、dummy owner或局部前缀stub可以代替这些证据。Host和NEW32/36本轮未接且冻结。

## 7. 复算与测试声明

`python3 gs-slot4-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream`

默认只读；`--capture`明确重建本目录证据。`VERIFICATION_RESULT.json`记录静态PASS；`INPUTS.json`固定复用helper/init文件哈希。静态脚本验证完整字节、FDE、call、table、relocation和关键语义锚点，不宣称自动证明全部人工解释。

`ORACLE_DESIGN.md`和`oracle/DESIGN_INPUT_PLAN.json`给出独立测试设计与输入计划；`ARITHMETIC_GOLDENS.json`给出可复算算术边界。这些不是原GS运行trace，也不是production已通过的测试。需要候选实现后，另建独立trace oracle并验证全checker字节、读取事件和helper尝试记录，不能只有最终pair值测试。

## 8. 追加独立可执行 oracle（源先冻结）

父任务追加后完成了355个独立输入、84组双调用count drain、2组三调用和8组真实reset边界组合，共545次caller的源驱动期望。oracle/FORMAT.md为独立v1 schema，oracle/VERIFICATION_RESULT.json记录完整生成复算、另一套事件回放、固定算术/读取顺序与reset写集合检查PASS。所有fixture与model均在未读取slot4 production之前冻结；未执行/仿真GS。原有oracle/DESIGN_INPUT_PLAN.json仍是215项设计计划，不能与355实际单调用fixture混淆。

8组reset组合要求用first的实际输出执行真实reset方法并断言完整字节边界，再运行second；它们只证明caller/reset存储边界，不宣称Host生命周期、NEW32/36、scheduler或网络已接通。候选production仍需独立跑fixture后另行审查。
