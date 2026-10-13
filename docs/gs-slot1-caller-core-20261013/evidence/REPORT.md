# 原 slot1 caller 0x52fc68：闭合范围与实施就绪性

## 结论

**完整 slot1 caller 的静态控制流与原始数值契约已经足够闭合，可以作为下一个隔离恢复片；不必只截 HP/mana 前缀后用 stub 代替尾部。** 本函数没有尚未闭合的复杂 getter：仅有原始QWORD/DWORD读取、简单属性数组读取、player flag/pool owner链及可精确描述的整数折算。真实NEW对象、owner/pool、link与GS↔jian2Code映射仍是独立接线缺口。

本轮没有生产实现、SDK、原GS执行/仿真或上传。源ELF SHA256为 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。完整caller范围 `[0x52fc68,0x52ff94)`；7段本体共2308 B，包括两个真实helper与所有本函数getter/owner直接依赖。19个caller直接call全部列在DIRECT_CALLS.json。

最易误实现的五点：

1. HP/mana、QWORD、owner字段和末尾两个WORD字段：先读cache和当前值比较，判异后**再次读取来源**，第二次值传helper。容量已满也不提前跳过这些读取。
2. type0x1b不同：按attr4→attr3各读**一次**并折算，再读两个BYTE cache；判异后复用折算结果，没有第二次getter。
3. type0x40/0x41是signed WORD cache对full DWORD比较，type0x1b是signed BYTE cache对完整折算值比较。截断可导致相同值持续重复发送，不能把getter先截窄再比。
4. type0x1b组合是 `(q4<<8)+q3`，不是OR或独立截字节；负低分量会向高字节借位。
5. slot1无稳定的bool返回契约；只有helper的0/1用于提前结束。不得将函数尾部残留RAX解释为成功/失败。

## 1. 入口与owner前奏

- `0x52fc79/0x52fc7e`检查传入NPC指针；null立即到0x52ff8d返回，不读来源、不改checker。不检查checker.owner、link或pending容量。
- 本地owner先置null。`0x52fc93`调用0x4b9eee读取 `(NPC+0x138 DWORD)&0x200`；为0不解析owner，但**并不跳过整个slot**。
- 非0才在`0x52fca8`调用0x5ffb94。该函数于`0x5ffba7`再次调用相同player flag读取；第二次为0也返回null。不能把这两次读取折叠为一个bool快照。
- 0x5ffb94第二次flag仍非0时，读取NPC+0x13c signed32，查global player pool。0x4d4f3c先要求index>=0，再要求index<pool+8的signed count，然后从pool首指针数组取QWORD；越界或该项为null则owner为null。index0本体允许，不能自行改为index>0。
- 此owner解析发生在所有属性检查之前，结果保存在本地变量，后续不再解析。它只控制第四项owner+0x87180检查。owner为空时继续执行其余各项；本函数不检查owner.link或owner.NPCIndex。
- owner来源是传入NPC反查player，不是直接读取checker+0x1a0。是否同一对象要由将来的真实接线证明。

## 2. 七项检查的精确顺序

|顺序|来源与cache|比较 / 重读|helper与wire次序|
|---|---|---|---|
|1|NPC+0x1800 QWORD ↔ cache+0xa8 QWORD|先cache0x52fcb5，再源0x52fcc0；64位精确相等，异则0x52fcd0重读源|0x53326c/selector0x0f，0x52fce3；types0x0a,0x0e,0x0f|
|2|attr0x02 ↔ cache+0xb0 DWORD|cache0x52fcf9先于getter0x52fd11；32位比特相等；异则getter0x52fd31重读|0x531ff6/0x13，0x52fd44；types0x12,0x13|
|3|attr0x0f ↔ cache+0xb4 DWORD|cache0x52fd5a先于getter0x52fd72；异则0x52fd92重读|0x531ff6/0x17，0x52fda5；types0x16,0x17|
|4|已解析owner+0x87180 DWORD ↔ cache+0xb8 DWORD|owner非null才处理；cache0x52fdc2，源0x52fdcc；异则从**同一owner**于0x52fdda重读|0x531ff6/0x1a，0x52fdec；单type0x1a|
|5|attr4/attr3折算后q4/q3 ↔ cache+0xbc/+0xbd BYTE|getter0x52fe10读4，0x52fe47读3；各一次。之后+bc符号扩展比较q4；只有相等才读+bd符号扩展比较q3|0x531ff6/0x1b，0x52fea9；单type0x1b|
|6|attr0x17 ↔ cache+0xbe WORD|cache0x52febf经0x52fec6符号扩展；getter0x52fedb full32比较；异则0x52fefb重读|0x531ff6/0x40，0x52ff0e；单type0x40|
|7|attr0x44 ↔ cache+0xc0 WORD|cache0x52ff20经0x52ff27符号扩展；getter0x52ff3c full32比较；异则0x52ff5c重读|0x531ff6/0x41，0x52ff6f；单type0x41|

属性getter0x4d483a完整本体仅返回 `DWORD[attributeBase+signext32(index)*4]`，没有钳制、枚举转换或范围检查。caller传attributeBase=NPC+0x1c0。这里的HP/mana名称沿用已有attr0x02/0x0f独立证据，其余原始字段不强行补业务名。

“第二次值”不能被优化成比较时的值，也不能重新比较后取消追加。例如cache10，第一次getter11、第二次getter10：依原码仍把10传给helper并追加。相反首次相等就不会再读一次。各source读取不是全slot原子快照。

## 3. QWORD、DWORD、窄cache的数值边界

- QWORD以全部64位比较和缓存，但输出只含bits32..47、16..31、0..15。仅bits48..63改变也会发送三对与原来相同的低48位值，并更新完整cache；不能把cache改成48位。
- HP/mana缓存完整DWORD并输出high16→low16；相等比较只关心32位比特，不需要发明正数、上限或生命范围限制。
- owner+0x87180缓存完整DWORD但只输出low16。仅高16改变可能发出相同low16一次，随后稳定值与cache相等；这不同于窄cache的持续重复。
- type0x40/0x41缓存low16，但下一次以signext16(cache)与getter完整32位比。getter raw0x00008000会在cache0x8000后持续判异；raw0xffff8000则相等。raw0x0000ffff与cache0xffff仍判异；raw0xffffffff则相等。
- 不得将这些行为改成钳制、按low16判同或无条件unsigned扩展；即使NEW认为更合理，也不是这一源契约。

## 4. type0x1b折算：全部32位输入的精确式

两次相同算术分别在`0x52fe15..0x52fe32`和`0x52fe4c..0x52fe69`：

1. `n = sign32((rawGetter32 + 11999) mod 2^32)`。原32位LEA先回绕，不能在64位中加11999再除，也不能在checked默认下抛溢出。
2. `q = floor((n * 0x057619f1) / 2^40) - (n >> 31)`，右移为算术移位。
3. 这个式子对**所有signed32的n**等于 `truncTowardZero(n / 12000)`。原字段的业务单位仍未知，不能把12000解释为某个玩法常量。

等价证明：`0x057619f1*12000 = 2^40+224`，且`224*2^31 < 2^40`。因此近似误差小于1/12000，小于任一非零余数步长；正数floor等于整数除法，负数floor后加1等于向零截断，n=0也成立。此证明覆盖全32位范围，而非只凭随机样本。

只有原输入非负且加11999不发生signed32回绕时，才可把结果解释为常见的向上取整除12000。对负数或接近INT_MAX的输入直接调用ceil会错。例如原值-12000得到0；2147471649加11999回绕为INT_MIN并得到-178956。

随后`0x52fe95`左移q4八位，`0x52fe9a`**加**q3，形成raw32：

`packed = ((q4 << 8) + q3) mod 2^32`

helper在0x53227f写+bc为packed bits8..15，在0x53228e写+bd为bits0..7，并发packed low16。不是先把q4/q3各截成BYTE再拼接。由上述折算得到的q均在[-178956,178956]，所以该具体调用域内左移与求和本身不超过signed32范围；保留式中的32位语义仍比无界/浮点运算可靠。

重复判异有比WORD更隐蔽的例子：attr4=1→q4=1，attr3=-23999→q3=-1；packed=0x000000ff，cache+bc变0、+bd变0xff(-1)。下一次同样q4=1仍与高cache0不等，又发同一0x00ff。即便两个q各自能放signed BYTE，负q3也会借位破坏高项判同。

固定q4/q3、成功写cache后，下一次能同时判相等的充要条件是`-128<=q4<=127`且`0<=q3<=127`。因为低cache相等先要求q3∈[-128,127]；q3<0会使高字节等于q4−1 modulo256，无法同时等于q4。该结论不扩展为业务输入范围限制。

21个折算、10个组合及7个WORD反例见ARITHMETIC_GOLDENS.json。

## 5. 容量、失败、写入与返回

- 正常count0..5，五个物理pair。三pair helper仅接受0/1；HP/mana双pair仅接受0/1/2，严格`5-count>2`；其余单pair接受0..4。
- caller没有预先容量门槛。即使count=5，仍须依原顺序解析owner、比较来源；判异时仍完成第二次读取，随后helper才拒绝。所有值相等时即使count=5仍读完各项，不调用helper，也不清count。
- 前六项helper返回0就跳到各自尾部NOP再统一退出，不检查余下字段；第七项执行test/sete后于0x52ff7b无条件跳到尾部，成功和失败都结束。
- 容量失败不写该项cache/pair/count，不撤销之前成功项。下次slot访问仍从第一项重新开始，无字段游标。
- 三pair成功先cache64再三对；HP/mana双pair是高pair→count+1→cache32→低pair→count+1；其余scalar为cache→pair→count。slot1本身不统一改写这个顺序。
- slot1必须使用0x53326c的QWORD三pair分支，不是0x531ff6 selector0x0f的旧32位双pair分支。
- 0x52ff8d..0x52ff93只有epilogue，无统一EAX赋值；null入口与各比较/失败出口可留下不同寄存器内容。外层tick不读取slot调用返回值。接口应为void或明确NEW诊断结果，不能宣称原slot bool成功。
- 此函数只通过helper改cache/pending，不推进slot、不清pending、不编码/发送数据；调度/drain由独立外层负责。helper失败后正常返回也不意味着发送失败。

## 6. 建议接口与实施边界

建议完整恢复七项caller，而不是只把“HP/mana/三pair”包装成完整slot1。若确实拆前缀，必须标明它只覆盖到0x52fdb7之前，并保留真实尾部continuation，不能生产中将余下四项设成空函数。

隔离接口可以是 `RunSlot1(checkerView, nullableNpc, rawSourceBoundary)`，无网络/计时返回。rawSourceBoundary需要以下原始读取，字段地址/索引明确且可重复调用：

- 读NPC DWORD flag+0x138、owner index+0x13c、QWORD+0x1800
- 读NPC原始attr32[index]，本函数只用2、15、4、3、23、68
- 按signed player index执行原pool lookup并返回可空owner身份
- 从被保留的owner读DWORD+0x87180

如采用完整0x5ffb94作为单独边界，其内部第二次player flag及signed pool范围检查也必须有独立源码实现/证据，不能把“outer flag true”当作owner肯定有效。更透明的低层适配可以让caller显式保留两次flag读取与pool lookup顺序。无论选哪种接口，真实Host/NEW owner映射仍未授权用猜测值代替。

caller直接复用已闭合的两个helper核，不能重新发明dirty字典、值快照、回滚或容量门槛。正常输入count0..5、有效可读存储和同步边界；损坏count/异常/重入的NEW保护单列，不冒充原GS安全行为。

独立oracle设计见ORACLE_DESIGN.md。该文件设计完整场景及实际观察点；本轮只生成数值golden与源字节复核，不宣称尚未实施的完整caller测试已经通过。
