# slot5 caller 0x530a04：完整静态契约与隔离实现边界

## 结论

完整18项 caller 的原始来源、读次序、cache比较、helper与返回控制流已闭合；**没有需要以0或stub替代的复杂getter**。可开展完整的隔离源契约实现，但生产Host身份、真实属性生产者和GS↔Unity翻译层仍未证实。原owner内存load可以由NEW托管读取端口建模，该端口不是原生callback或发现的ABI。本轮未生产接线、未占SDK、未触碰冻结NEW32/36、未上传Git/Library、未执行或仿真原ELF。

最重要的差异：

1. 17个attribute来源全部先读source32保存到局部，再读cache；判异时复用同一次读取，没有第二次getter。不得把slot4的cache先读或判异二读照搬过来。
2. 第4项是owner+92a90的原始DWORD load：先读cache32，再读owner32，判异才第二读owner32并传helper。第二读可以与第一读不同。
3. 入口无NPC空检查；owner初值null，条件resolver之后也无owner空检查。第4项实际直接解引用owner。不合法来源不能以null静默返回/假owner填补。
4. selector44缓存整个DWORD，只发一个低16位pair；selector47缓存整个DWORD，发46高16→47低16两对。后者正常count只接受0..2，count3即拒绝，即使仍有2格空位。
5. 16个WORD cache用signed16扩展与完整raw32比较。稳定的非符号规范raw32仍可能反复追加；两项DWORD cache无此窄化重复特性。
6. full reset清18项；partial reset不清任何slot5 cache。

源SHA256：ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。

## 1. 完整来源与可复核证据

精确dynsym为 `_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc`，地址530a04、1458 B；独立FDE界定[530a04,530fb6)，末尾530fb5 ret，下一函数从530fb6开始。不是按邻近符号猜边界。

完整caller有37个E8直接call：flag1、条件owner resolver1、attribute getter17、helper18。没有其他调用、虚调或复杂getter。每个E8原始bytes和独立signed relative目标在DIRECT_CALLS.json；所有捕获指令连续覆盖原始字节，含全部分支与尾部。

9个函数共4159 B：caller、helper532b2e、attribute getter、flag、owner resolver、pool resolver、constructor、full reset、partial reset。后三个仅作构造/reset证据，不宣称constructor/full reset所有下游调用已闭合。EVIDENCE.json含PT_LOAD映射、file offset、source_hex、每范围SHA256、FDE原行、helper完整73项表、GOT/rela/dynsym/name原始bytes。

constructor 52f2b6从GOT1e8c458读取函数指针，52f2bd写checker+50；52f2c5写checker+58=0，构成slot5成员函数条目。GOT的R_X86_64_GLOB_DAT精确关联上述dynsym；文件中未重定位的0不能当成加载后的null函数。global GOT1e8e4c8精确关联g_GlobalVariable，符号值1f67ea0。

## 2. owner前奏与无null guard的准确边界

- 530a14把owner局部rbp-48初始化为0。530a23立即调用flag getter4b9eee，之前没有NPC空判断。flag在4b9efa读NPC+138 DWORD，4b9f00按0x200与运算；返回为0/0x200，并非归一化bool。
- 外层为0跳过resolver，owner继续为null；非0才在530a38调用5ffb94，并在530a3d保存返回值。
- resolver 5ffba7再读一次flag。第二读为0时返回null，跳过index/global/pool读取。两次flag不可合并成一次snapshot。
- 第二读非0，依次5ffbb9读NPC+13c DWORD，5ffbbf从GOT取global对象地址，5ffbc6读global+12a9e0 QWORD pool指针，5ffbd2调用pool lookup4d4f3c。
- pool以signed32 index判断：负值直接null，此前global/pool指针加载已发生；非负才4d4f51读pool+8 DWORD count，以signed32 count>index判范围。合法时4d4f5d读pool+0数组QWORD，4d4f6d读array[index] QWORD。index0合法，null数组项直接返回null。不要补原代码没有的pool/array空检查并宣称同源。
- 与slot4不同，owner确实会被使用：rbp-48在530b2d、530b3b读取，随后530b31与530b3f读owner+92a90 DWORD。没有先做任何owner非空判断；caller也未读取checker+1a0。
- 若owner为null且流程抵达第4项，就会触发该无guard读取；在常规未映射低地址进程中无有效读取结果。不可称为正常无事件返回。但如果第1..3项已因helper容量失败返回，就不会触达owner字段。不能把“owner无效”改为函数入口提前拒绝后还声称原始读取trace相同。

正常源码比较域要求所有实际触达的来源可读。NEW若增加无效handle防护，须另列适配层保护及不同退出位置，不能拿它充当原caller证据。本报告不需要制造实际非法指针或运行崩溃测试。

## 3. 全部18项：字段、宽度、读点与发值

下表所有地址、偏移、selector和索引均十六进制。所有属性源DWORD为NPC+1c0+4*index。

|次序|来源索引 / 物理来源|cache偏移 / 比较宽度|source调用或load地址|cache读 / 比较点|selector / helper call|
|---|---|---|---|---|---|
|1|attr 92 / NPC+408|106 / signed16→raw32|530a53|530a5f / 530a67|42 / 530a7b|
|2|attr a2 / NPC+448|108 / signed16→raw32|530a9f|530aab / 530ab3|43 / 530ac7|
|3|attr 3c / NPC+2b0|10c / raw32|530aeb|530af7 / 530afd|44 / 530b11|
|4|owner+92a90|114 / raw32|530b31 → 530b3f|530b27 / 530b37|47 / 530b51|
|5|attr 33 / NPC+28c|110 / signed16→raw32|530b75|530b81 / 530b89|48 / 530b9d|
|6|attr 35 / NPC+294|118 / signed16→raw32|530bc1|530bcd / 530bd5|4a / 530be9|
|7|attr 34 / NPC+290|11a / signed16→raw32|530c0d|530c19 / 530c21|4b / 530c35|
|8|attr b4 / NPC+490|11c / signed16→raw32|530c59|530c65 / 530c6d|4d / 530c81|
|9|attr b3 / NPC+48c|11e / signed16→raw32|530ca5|530cb1 / 530cb9|4e / 530ccd|
|10|attr 1ca / NPC+8e8|120 / signed16→raw32|530cf1|530cfd / 530d05|82 / 530d19|
|11|attr 1cd / NPC+8f4|122 / signed16→raw32|530d3d|530d49 / 530d51|83 / 530d65|
|12|attr 1cb / NPC+8ec|124 / signed16→raw32|530d89|530d95 / 530d9d|84 / 530db1|
|13|attr 1ce / NPC+8f8|126 / signed16→raw32|530dd5|530de1 / 530de9|85 / 530dfd|
|14|attr 1d0 / NPC+900|12c / signed16→raw32|530e21|530e2d / 530e35|86 / 530e49|
|15|attr 1d2 / NPC+908|12e / signed16→raw32|530e6d|530e79 / 530e81|87 / 530e95|
|16|attr 10e / NPC+5f8|130 / signed16→raw32|530eb9|530ec5 / 530ecd|88 / 530ee1|
|17|attr 1db / NPC+92c|128 / signed16→raw32|530f05|530f11 / 530f19|89 / 530f2d|
|18|attr 1dc / NPC+930|12a / signed16→raw32|530f4d|530f59 / 530f61|8a / 530f75|

### 17个单读attribute项

getter4d483a完整26 B，只把index作为signed32扩展，4d484f返回DWORD[base+index*4]。没有界限检查、clamp、额外加成或调用。17个固定索引均正值；本报告不推测它们的业务名称。

每项顺序为getter→保存EAX到局部DWORD→读取cache→比较。相等继续下一项，无helper/容量检查。不同从同一局部读取EDX，直接调用helper；没有第二次getter、重比较或源快照批量预取。

16个WORD cache先movzx再cwde，把原cache当signed16扩展至32位；完整32位位型相等决定是否变化。WORD helper缓存low16(v)。因此后续稳定不发的来源范围为00000000..00007fff与ffff8000..ffffffff。00008000、0000ffff、00010000、80000000稳定时仍判异并在有容量时重复追加。非符号规范值的重复会消耗前缀容量，影响后项；不能悄悄改成unsigned16比较、source截低16再比或32位cache。

第3项selector44例外：cache+10c是DWORD，完整source32比较、缓存完整source32，却只发44/low16(v)一个pair。高16变化、低16相同也只会发同一个低16值一次，随后cache32能收敛。不能自动加一个猜测的高16 selector。

### 第4项owner双读

530b27先把cache+114 DWORD读到EDX；530b31读owner+92a90 DWORD到EAX，按完整raw32比较。相等不二读；不同530b3f重新从同一个已解析owner读DWORD到EDX，不重新解析owner。第二读直接传helper47，不再比较。

如果cache=A、第一读B判异、第二读回到A，仍追加A的两对；如果第二读是C，就存/发C。不是把第一次读缓存下来，也不是把原内存load包装成一个被发现的native callback。

## 4. 算术与packed字段

本caller没有数值加减、shift、除法、饱和clamp或packed子字段提取。计算只有属性地址(base+4*index)与比较所需sign extension。不要从slot4引入复合属性拼接，也不要从slot6引入packed owner字段拆解。

唯一32→16拆分发生在helper47：unsigned逻辑右移16产生46/high16，然后47/low16；cache+114保存完整第二读DWORD。示例00010002→[(46,0001),(47,0002)]，8000ffff→[(46,8000),(47,ffff)]，ffffffff→[(46,ffff),(47,ffff)]。helper44没有高16对。

## 5. helper532b2e的容量、写序和失败

完整helper[532b2e,532e00)。532b40读count BYTE，532b47 cmp al,4并signed jle；正常0..4入switch，5返回0。selector以32位减42后unsigned与48比较，完整73项switch只有18个有效selector，其他55项及范围外走532d86返回0无写。本caller只传有效selector。

17个scalar selector正常count0..4接受。先写对应cache（16或32位），公共尾部再读signed count，写pending[count].type16（532db1）；再次读signed count写value16（532ddc）；再读count低8加1写+1bc（532df3）；返回1（532df9）。pending从+1a8开始，每对4 B，物理5对。

selector47在一般count检查之后，532bc8再次读count并sign-extend；计算5-count，532bdd比较2，532be0 jle拒绝。因此正常只接受0,1,2；count3,4在任何写前返回0。它故意要求剩余空间严格大于2，不能改成>=2。成功写序：

1. 532c05写46/high type16
2. 532c35写第二source的high16
3. 532c4c写count+1
4. 532c59写cache+114完整source32
5. 532c5f仅mask局部发值为low16
6. 公共尾部写47/type16、low16、count+1
7. 返回1

正常helper拒绝保持该次调用前checker所有bytes不变；caller此前成功前缀保留，无回滚。正常域要求串行，helper期间checker不被外部突变；helper的多个count读取不是一个证明过原子性的snapshot。

raw80..ff的count按signed8为负，会通过signed容量检查并形成负索引；不是安全拒绝域。NEW可以单独保护，但不可称为原行为。所有32位来源位型本身都可接受，不加业务值范围猜测。

## 6. caller早停与返回

caller不预读count：每个抵达项都先完成其规定的source/cache比较；不同才进入helper。owner项即使count3，第二次owner load也已经执行后才失败。任何相等项，即使count5也继续扫描。

前17项helper返回0时跳530f83起、每次+3的退出stub；最后第17项为530fb3 NOP。全部到530fb4 leave、530fb5 ret；之后的来源完全不读。第18项helper结果仍执行test/sete/test，但530f81无条件跳epilogue；成功/失败都会结束。

原caller没有统一定义成功bool或业务返回码，不应使用残留RAX作为稳定API结果。NEW oracle可以有diagnostic stop reason，但它不是原ABI。caller不清count/pending，不推进slot，不网络发送，不保存续传游标；下一次重新从第1项开始。

特别容量例：count0且第1..4项均变化，第1..3项用满到count3，owner项第二读后双pair拒绝，后三项成功前缀保留，第5..18项不读。这比“恰好剩两格应能装owner”更严格。

## 7. reset、就绪与未证缺口

full reset52f3a2精确清全部18个cache：16个WORD、2个DWORD。partial reset52fab2完整函数无calls且不覆盖任何slot5 cache，包括+106到+130；其不重置slot5差量状态。RESET_EVIDENCE.json列完整来源地址与宽度。零来源和零cache仍相等；full reset不是强制全属性发送命令。

原GS复杂getter未闭合列表为空：全部17个属性只经闭合数组getter；owner为闭合直接DWORD load，前奏flag/resolver/pool都完整捕获。以下是集成而非getter缺口，仍必须单独提供真实证据：

- NEW中NPC与owner身份及生命周期，对应原flag/index/pool映射
- 17个属性索引及owner+92a90的真实生产点、赋值宽度和时机；目前只证明消费端读法
- GS属性与Unity真实状态/表现之间的翻译；不能按索引顺序猜名称/单位
- scheduler调用、pending生命周期、flush/发送链
- 无效来源的适配层保护策略若要加入，需明确它与原来无guard行为的差异

最低完整隔离边界是全部18项+helper532b2e+保留轨迹的原始来源读取端口，不是只做attribute前缀跳过owner。测试输入可以提供合成owner值来验证契约，但不能拿它冒充真实Host已接线。所有未来owner reader API名字与delegate均属NEW设计，禁止标为原nativecallback。冻结NEW32/36保持不动。

## 8. 复核命令与声明

python3 gs-slot5-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream

默认只读现有证据；--capture显式重建本目录证据。VERIFICATION_RESULT.json记录PASS：9完整函数/4159 B、37 caller calls、73 switch entries、2 relocations、full18/partial0 reset stores。脚本核对原bytes、FDE、call相对目标、完整switch表、重定位与人工审阅的语义锚点；不是对全部解释的自动形式化证明。

ORACLE_DESIGN.md和ORACLE_SCENARIOS.json记录设计；oracle/另有已独立冻结的参考模型、309个基础case及9个linked/reset场景共24次调用。参考自检和冻结复算PASS，不是原GS运行trace或production通过结论。每真实source边界含448B checker SHA256，最终完整bytes按规范比对；canonical corpus仅一份约1.82MB。冻结早于读取slot5候选源码，见FROZEN_ORACLE_MANIFEST.json。此后候选审查必须另报，不能回填参考expectations使它通过。
