# 属性 helper 静态闭合

## 结果

9 个相邻 helper 的本体全部覆盖，其中 6 个 switch helper 的 277 张表入口（含默认项）、59 个有效 selector 分支闭合。逐函数反汇编覆盖17段、12,526字节（9 helper + 8 caller）；固定表/GOT重定位与77个直接调用点同时核验。无 GS 执行、指令仿真、SDK或运行代码改动。

最需要保留的差异：
- 双 pair 不只在 `0x531ff6/0x532334`：`0x532b2e selector0x47`、`0x532e00 selector0x1c/0x60`同样要求 `5-count>2`。
- `0x531ff6 selector0x0f`接受32位输入，符号扩展至完整64位cache `+0xa8`，仅发 `0x0e/0x0f`；与已实现的 `0x53326c selector0x0f`（64位输入、三pair）绝不能合并。已知slot1不调用这条旧双pair分支。
- 双pair机器写入逻辑次序为“高pair→count加1→cache→低pair→count加1”，不是统一的cache先写。容量拒绝发生在任何这些写入之前。
- `0x5330c8`边界是 `index<=10`，真实caller是 `index<10`。第11个接受值会覆盖广播cache首项。`0x5331aa`完全不检查index。

原ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。地址为ELF VA，offset/type/selector以下均十六进制。反汇编的“最近符号+偏移”不用于命名。

## 共同契约与正常域

- `rdi=this`；普通helper的`esi=selector32`，`edx=value32`。全DWORD selector比较，先截为WORD再分派会产生错误别名。
- `checker+1bc`是有符号BYTE count。第一关`cmp al,4; jle`；正常count=0..5，单pair收0..4，双pair还要求`5-signext8(count)>2`，因此仅收0..2。count=3/4尽管剩2/1个位置仍拒绝双pair。追加型helper在count=5一律先拒绝；恒成功stub `0x5330b2`不在此共同规则内。
- `pending+1a8+4*n`写type16，`+1aa+4*n`写value16。每写完一对，物理BYTE count加1。
- scalar正常成功：写对应cache → pending type → pending value低16 → count加1 → 返回int1。双pair成功：高type、`(raw32>>16)&ffff`、count加1 → cache → 低type、`raw32&ffff`、count加1 → 返回1。其中`0x532e00 selector1c`高type是1d、低type是1c，不能假定数值升序。
- 下表所有默认selector与容量拒绝均返回0，保留cache、count和全部5个物理pair槽。没有“部分双pair写入后容量失败”的分支。
- helper不做新旧值比较，不读getter、owner或network；重复传同值且容量足够仍追加。去重/本slot失败后退出属于caller。没有网络ACK、发送结果或回滚。
- 正常内存域另要求有效checker、存储互不受外部改写、串行调用。原代码没有保护`count=128..255`这些负BYTE位模式；它们通过第一关且形成负索引，不能把此域称为安全拒绝。NEW若拒绝非法count，必须记录为工程保护。
- 所有value32位模式均能按位描述；业务取值范围未恢复。WORD cache读回时有的caller符号扩展，与宽getter比较可能继续判异，不能在helper自行加入值钳制、规范化或去重。

## 全部 switch selector

全部映射和逐条写入见证在`CONTRACT.json`，完整默认项与source hex在`EVIDENCE.json`。以下每组未列selector均返回0；`→ +offset/width`为cache，`[types]`为发送次序。单pair值为low16；双pair依次high16、low16。

### 0x531ff6，caller 0x52fc68（slot1）

|selector|cache|wire types|
|---|---|---|
|0f|+a8/QWORD，signext32(v)|0e,0f|
|13|+b0/DWORD|12,13|
|17|+b4/DWORD|16,17|
|1a|+b8/DWORD|1a|
|1b|+bc/BYTE=bits8..15；+bd/BYTE=bits0..7|1b|
|40|+be/WORD|40|
|41|+c0/WORD|41|

`1b`用`sar eax,8`后存BYTE，最终等于取bits8..15；wire仍是原v低16。已知caller实际selector为13,17,1a,1b,40,41；0f分支本体确定但无当前直接调用见证。

### 0x532334，caller 0x52ff94（slot2）

|selector|cache|wire types|
|---|---|---|
|11|+c4/DWORD|10,11|
|15|+c8/DWORD|14,15|
|18|+cc/DWORD|18|
|19|+d0/DWORD|19|
|25|+d4/DWORD|24,25|
|27|+d8/DWORD|26,27|
|29|+dc/DWORD|28,29|
|2b|+e0/DWORD|2a,2b|

18/19缓存完整32位但只发低16，不能从cache宽度推断pair数。

### 0x53284a，caller 0x5302f8（slot3）

均WORD cache、一个pair，type等于selector：
`2f→e4; 30→e6; 31→e8; 32→ea; 33→ec; 39→ee; 3a→f0; 3b→f2`。

### 0x5329b2，caller 0x5305e0（slot4）

均WORD cache、一个pair，type等于selector：
`34→f4; 35→f6; 36→f8; 37→fa; 38→fc; 3d→fe; 3e→100; 3f→102; 4f→104`。

### 0x532b2e，caller 0x530a04（slot5）

- `47→+114/DWORD`，双pair `[46,47]`。
- `44→+10c/DWORD`，仍只发单pair `[44]`。
- 其余均WORD cache和同selector单pair：
  `42→106; 43→108; 48→110; 4a→118; 4b→11a; 4d→11c; 4e→11e; 82→120; 83→122; 84→124; 85→126; 86→12c; 87→12e; 88→130; 89→128; 8a→12a`。
- cache顺序不等于selector排序，特别保留86..8a最后五项的原偏移。

### 0x532e00，caller 0x530fb6（slot6）

- `1c→+134/DWORD`，双pair `[1d,1c]`。
- `60→+140/DWORD`，双pair `[5f,60]`。
- `70→+148/DWORD`，单pair `[70]`。
- 其余均WORD cache和同selector单pair：`59→138; 5a→13a; 5b→13c; 5c→13e; 61→144; 69→146`。

## 非switch helpers

### 0x5330b2（0x5330b2..0x5330c7）

仅保存寄存器参数到栈，`0x5330c0 mov eax,1`，返回1。不读count、不验证selector、不改cache/pending。全指令边界直接引用扫描与静态绝对指针候选扫描未见其入口引用。不能将它抽象为“成功追加一项”。

### 0x5330c8，caller 0x5317d4（slot9）

`0x5330f2`读base全局 `1e955a8=72`，计算32位差`i=selector-base`；`0x533105 js`拒绝负值，`0x533107/110`读`1e955ac=10`并以`jle`接受相等。因此按原ELF初值helper接受selector72..7c（11项），不是72..7b。容量依然count<=4。

成功缓存WORD `+168+2*i`，再追加 `(selector,low16(v))`。i=10将写`+17c`，恰好覆盖broadcast[0]，是本体真实边界，不能偷偷“修复”后声称完全相同。

真实caller `0x53181d`令i=0，`0x5318b8 setl`实现`i<10`，selector由`1e955b8=72+i`，source getter由`1e955b4=191+i`；所以已证正常调用只触及i0..9，helper额外接受i10不在此正常域。常量初值和直接RIP引用已核，没有把动态全局修改的不存在当作证明。

### 0x5331aa，caller 0x5318ce（slot0）

esi是broadcast cache的signed32 index，不是wire type。除count<=4之外无selector/index验证。

顺序：`0x5331e7`先写WORD cache `+17c+2*i`，随后`0x533200..53320a`用符号扩展i读DWORD type table（GOT `1e8d988`重定位到`1e95560`），最后追加type低16/value低16并增加count。正常i0..17；caller直接给18个固定索引，检查顺序`0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17`。

越界index既不安全拒绝，也不保证失败无副作用：原代码可能在无效表读取前已经破坏其他cache。这不应作为NEW公开API的可接受正常输入。

## 证据完整性、复算与未闭合项

- `asm/`包含9 helper与8完整caller本体；`DIRECT_CALLS.json`逐点记录77个E8 source bytes。绝对指针/全指令边界扫描在`../init/global-reference-scan.json`。该扫描边界不等于证明不存在运行时拼装的函数地址、数据别名写入、动态加载代码或损坏状态。
- 六个switch范围外入口由`sub32; cmp32; ja`拒绝，范围内277项含全部default均解出；59有效case没有凭枚举名称补语义。
- 数据与控制流本体已闭合；未知的是业务enum/输入值域、helper之外完整getter副作用与owner生命周期、无界异常内存域、网络送达保证。此文档不把slot3..6命名为完整业务恢复，也不恢复Host集成。
- `0x53326c`三pair不在本轮新契约，沿用已有纯核的独立证据；本轮未改那个候选或任何GS/NEW/dev文件。

只读复算：

`python3 docs/gs-network-attribute-helper-closure-20261013/helpers/capture_verify.py --elf /path/to/SO2GameSvrD.unpacked.elf`

默认只读，核验ELF SHA、每条指令连续覆盖、源字节、全部switch/table、GOT重定位、201条分支写入见证及77个直接调用。只有显式`--capture --index ...`才重建此目录证据。它不运行或仿真GS，也不是运行时等价测试。
