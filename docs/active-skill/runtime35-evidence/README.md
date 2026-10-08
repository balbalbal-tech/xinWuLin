# GS35 罗汉拳：有限静态运行规则补证

2026-10-06。只读原文件、有限反汇编和独立局部算术向量；没有加载/运行原 GS，没有生产代码、服务器、构建、发布或新环境。未读取暂停的 NPC column16/settings/npcs.txt/parser 或旧 Lua STDERR/rehash 分支。本包**不能作为 GS35/177/178 已可玩、动画/特效一致、整次技能金向量或真实视频验收**。

## 本片结果

- DamageType1 的固定/比例防御槽是目标 `0x1a/0x9d`，不是既有 DamageType0 的 `0x1b/0x9e`。非双方 flag0x200 域仍用攻击方 `0xd1` 修正固定防御。
- `state_fetter` 是 **state-magic ID103**。完整具名 handler 忽略传入效果值，按状态4计数、设置 `actor[0xa8]` 的 bit0x2，并维护 deadline。因此子招178的 `Z0` 不能被解释为没有定身。
- `cost_gas_point` 映射到技能属性索引36，gas 当前量是 actor slot `0xbd`，减耗是 `0x10e`。原生局部成本分支区分检查/扣除；不足扣除模式会把 gas 写0并继续，不支持把整次施法一概当事务回滚。
- `GetWorldPos` 将 native X/Y **向零截断除32**；`CreateNpc` 第8参数缺省0的坐标分支将第4/5参数乘32。已读的 UseRange 目标编码−1比较使用同一 native 坐标尺度。未经修饰的96/144对应名义3/4.5脚本坐标单位，**不能用已截断的 GetWorldPos 返回值反推精确距离**。

## 身份与复核

来源：`balbalbal-tech/gs`，commit `5988037fa7f800370581c30c23d3b12a37655a9c`。

- 原 packed SHA256：`882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`
- 已恢复静态 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`，26,589,960 bytes
- 在第一次字节使用前对照相邻 `RESTORED-STATIC-ONLY.json` 核验；捕获脚本每次再次核验
- `binary-evidence.json`：43个不重叠的必要片段，共5,794 bytes，每片含VA、文件偏移、原字节、SHA256和对应反汇编
- `golden-vectors.json`：7个防御块、8个gas块独立固定期望值；`coordinate-vectors.json`：13个坐标/局部距离向量
- `static-validation.json`：本机静态核验通过；哈希一致不等于完整语义一致
- `capture_runtime35_evidence.py` 只读原 ELF，并调用工具 `objdump`，从不执行原生输入

源技能配置继续以相邻 `inventory/skill35-contract/` 的固定原始文件、manifest及层级向量为准。关键源文件：罗汉拳.lua SHA256 `43cf934188f3603fe8d9838f789fdb1d48466772c3b33ac7d168eda96c1ed734`；(子).lua `3246497cb994822365ec6268956c9d7584f5085f778fa80d029c30be75fc652e`；(招).lua `950318e396f5f1b0f7d77db7859cecfebeecf1d534c2422f191869e26d55e881`。本片不改另一工作线的契约。

## 1. DamageType1 防御局部

记 A为攻击方、T为目标，`actor[i]` 表示通过 `actor+0x1c0` 的属性 getter读取slot i。`T0` 为有符号向零截断。F是**已通过前置factor和caller修正**的正整数，不能将攻击值、X或F混为一项。

范围 `0x5c97fc–0x5c9971` 初始化并有条件修改三个局部量：等级穿透L=`rbp-0x208`，外功额外穿透=`rbp-0x200`，内功额外穿透I=`rbp-0x204`。双方flag0x200条件不成立时三者保持0。双方条件成立时，I读取A[0x1d7]；等级分支还要求攻击方等级大于目标、攻击方>79、目标>74，L=min(3×等级差+7,25)。这些不是本片向量的默认状态。

`0x5c9971` 的Type0判断之后，`0x5c9a48` 检查Type1。Type1块到 `0x5c9b1a`：

```
fixed = T0(T[0x1a] * (100 - A[0xd1] - L - I) / 100)
percent = T0((T[0x9d] * F) * (100 - L - I) / 10000)
defense = fixed + percent
```

全部乘法和加减中间量为32位；本片只给无溢出域期望值。不得先约分或提前扩大类型，然后宣称原溢出域一致。

`0x5c9b26–0x5c9c09`：非双方kind5时先max(defense,0)，再min(defense,F)，最后32位相减并符号扩展到64位保存。双方kind5另有T0(F×85/100)的上限分支，未纳入本片向量。

例如明确F95、T[0x1a]=20、T[0x9d]=30、A[0xd1]=10、L=I=0：18+28=46防御，局部余量49。F125时18+37=55，余量70。**这不是最终HP扣量**；既有 `COMBAT_HP_BOUNDARIES.md` 的前后修饰、五行、暴击、天命、盾、保护及回调排除条件仍适用。

X95…125等源曲线可供上游通用Factor计算，但没有在本片中把现有仅接受DamageType0/X100的 `ResolveSettlement` 放宽，亦未证明真实命中/属性/随机消费链。

## 2. state_fetter 的精确绑定和效果顺序

### 名字到ID

`0x6a7533–0x6a7587` 从0开始，比较 `0x13b6120 + index×64` 的状态名字，匹配后把index写入该magic记录的+0x3c。`0x13b7ae0`为state_fetter，差值/64=103。

独立名称解析 `0x70f2fe–0x70f34b` 使用另一份相同布局表 `0x13db100`；`0x13dcac0`亦得103。构造器 `0x709f15`清dispatcher+0x18起的member-pointer数组；`0x70ac22–0x70ac43` 将GOT `0x1e8c130`（动态符号 `KSpecialAttribute::Fetter(int, KNpc*, int)`，VA `0x716a68`）安装于+0x688，正好 `0x18+103×16`。damage魔法和state魔法不是同一命名空间。

### 完整handler：0x716a68–0x716cc4，604 bytes

令B=actor+0x1c0；count4位于B+0xc28，deadline4位于B+0xcb8。小helper `0x735a9e–0x735b90`和`0x735c82–0x735ccc`直接证明这些地址及读写。

共同前缀先读取actor[0xa8]保存旧flags，再调用 `0x5ffb94(actor)`取得可选通知对象。本片不假造该对象或其通知成功。

第四参数=0路径的原顺序：

1. count4递增；非正结果强制为1（无溢出域是max(count4+1,1)）
2. 请求把actor[0xa8]写为旧flags OR 0x2
3. 读deadline4并与actor[0x129]比较；仅当前deadline较小时，写入actor[0x129]
4. 若步骤3延长且通知对象非空，调用 `0x64c4f2`，state参数4、启用参数1、剩余量=`deadline4 - g_GlobalVariable[+0x1c]`
5. 通知对象非空时，还通过 `0x64c262`发送以0x22为首字段、含当前flags低16位的消息

第四参数非0路径：

1. count4递减并夹到最低0
2. count4仍非0则直接返回，不清flags/deadline，也不走末尾通知
3. 计数为0才请求写actor[0xa8]=旧flags AND ~0x2，再写deadline4=0
4. 通知对象非空时调用 `0x64c4f2(state4,disabled,0)`；随后发送上述flags消息

效果值（第二参数）只在入口保存，后面不读取。因此**只要状态magic103真正进入该handler，值0和值1走相同handler逻辑**。它不证明源178必然入选、状态一定通过抵抗、概率抽样顺序，或每次命中都派发状态。

另一个具名 `ImmuneFetter`完整小函数 `0x72095e–0x720a15`将正效果值增/减actor[0xf6]，减后夹0。它是免疫属性的写者证据；Fetter自身不读0xf6，实际免疫门槛仍在未展开的上游。

**停止点：** raw persist2如何成为actor[0x129]/deadline4、时间单位、上游成功率/免疫/抵抗、定身bit的移动/施法消费者、状态入选/叠加策略、到期调度和死亡/消失清理均未闭合。handler参考计数和max-deadline行为不能代替整套状态系统。不能把source tooltip“2秒”或raw BurstTime强制统一成18fps。

## 3. gas 成本局部和非事务行为

`0x6a6aa3–0x6a6b2b`在cost名字表 `0x13b4d40 + n×32`中匹配后以n+25写入每等级属性。`0x13b4ea0`的cost_gas_point是n11→index36(0x24)，紧接cost_gas_percent是index37(0x25)。

函数 `0x69ea1c` 的入口保存第四参数低8位于−0x104，第五参数低8位于−0x108。只读取其gas片段 `0x69f573–0x69f7ba`，没有展开整个约5.6KB成本函数。以下语义只作用于已到达此片段的执行：

- 初始化G、cost、percent为0
- 第五参数非0时跳过本片gas读值和计算，因此cost保持0
- 第五参数0时先读取actor[0xbd]为G；通过技能虚槽+0x20，索引0x24、等级、actor取得resolved point cost P；再减去actor[0x10e]
- percent直接从每等级原属性index37读出；`0x4a2a40`确认为signed max helper
- `cost = max(P - actor[0x10e], 0) + T0(percent * G / 100)`，乘法仍是32位；没有证据允许把缺失percent或actor减耗默认为0
- cost<=0直接继续，不写gas
- cost>0时重新读取gas。若不足：第四参数非0立即return0；第四参数0请求把gas直接置0，令局部aggregate result=0，继续到下一个资源分支
- 足够时：第四参数非0继续且不扣；第四参数0调用 `0x60abe0(actor+0x1c0,0xbd,-cost,1)`扣除
- 成功扣除之后先取cost×raw index13的低8位调用 `0x5d769c`，再调用 `0x5ce1d8`；两者含义和后续效果未在本片展开

`KSpecialAttribute::GasCostReduce` (`0x7223d8–0x72248f`)独立绑定减耗属性0x10e；具名 `AddGasProbability` (`0x71be18–0x71be90`)比较当前0xbd和上限0xbc，并在当前低于上限时增加0xbd，支持gas槽身份，不证明玩家初始量或UI格数。

精确直接call索引只作为后续入口，不扩整条caller：5ac3a1、5ac3d7、5c2ffe、69c9c3、6a1cda、6a98c0。已取最小两个站点：6a1cda显式第四=1/第五=0（本片gas检查）；69c9c3显式第四=0/第五=1（本片gas跳过）。它们证明调用者可能选择不同模式，**没有证明哪条就是GS35主招/177/178的最终扣耗时机**。

**停止点：** 真实技能getter修饰、GS35 actor属性来源、整个施法准入→扣除→命中/中断顺序、退款、子招是否复扣、其它资源失败前后效果均Unknown。源码raw cost1不等于任何状态下一定扣1。

## 4. 坐标单位：有限×32证明

### GetWorldPos和CreateNpc

原函数注册数据 `0x1e98ff0`将字符串 `0x154bee3`的GetWorldPos绑定wrapper `0xe477c9`。该wrapper经player→actor查找后调用 `0x640600`输出原坐标；后者与actor坐标helper `0x5ffc8a`把同一组actor字段+74/+7c/+80/+84/+8c/+90传给**同一个转换函数0x6d99d0**。本片未展开地图转换引擎。

`0xe4793b–0xe47977`逐轴在负数时加31，再算术右移5，准确等于signed `T0(native/32)`。Lua返回不是完整native精度。比如144和145都返回4；−31返回0而非−1。

注册 `0x1e9a450`把CreateNpc绑定 `0xe3923a`。`0xe392d7–0xe3930d`读取Lua第4/5参数并向零转换到int32；第8参数在 `0xe393c9`默认0。模式0在 `0xe3952c–0xe3953e`逐轴左移5，将结果传到 `0xe39919–0xe39940`的spawn调用边界。只在无溢出域说乘32；模式1/2包含另一些位置选择操作，本片不恢复、不以缺省模式替代它们，也不跟进spawn内部或任何暂停NPC字段。

### UseRange比较

`0x6a62ac–0x6a6301`把原UseRange键写到每等级+0xa4，即通用属性base+0x98的index3。对应名字表 `0x13b4a80`为skill_use_range（该base名字表的下标2，名字表下标不直接等于运行属性ID）。`0x6a227d–0x6a22b9`调用技能虚槽+0x20/index3取得resolved range R，只在R>0时进入下面逻辑。skill字段+0x18==27另有分支；actor[0x16e]可按高16位匹配技能ID、低16位正百分比修饰R，见 `0x6a22c9–0x6a2370`。因此raw144不能代替实际R。

目标编码−1分支 `0x6a238e–0x6a23c6`调用 `0x4ca0a4`，再判断**distance>R**，相等不在此分支判超距。该456B小helper：

- 同region：`dx=(A[+80]-T[+80])*32 + arithmetic_shift_right(A[+8c]-T[+8c],10)`，dy对+84/+90相同
- 不同region：分别用 `0x5ffc8a`取得完整native坐标后相减，和GetWorldPos除32之前的坐标接口一致
- 距离为先算signed32 `dx*dx+dy*dy`，转binary32、扩大到binary64，sqrt，再向零转int32；不能悄悄改成double坐标平方而扩大有效域
- 双方已知有效且同地图为必要前提；不同地图返回−1，不能把−1直接当“在范围内”。null/非法对象不作为本片可执行域

因此这条有限range比较是native尺度。144名义约4.5脚本坐标单位，96约3。由于整数距离截断、GetWorldPos截断、属性修饰和其它门槛，不能把这句话升级为完整技能合法范围策略。比如native轴距145返回distance145，对R144失败，但GetWorldPos可能仍显示同一个4单位差。

**停止点：** GS35实际目标编码和完整caller准入、障碍/地图/阵营资格、所有UseRange分支、出生后原位置归一化、亚格坐标持久化和客户端到native输入变换仍Unknown。当前NEW UI位移映射0.32/−0.16没有参与原单位证明。

## 可复用结论与验收边界

可供下一阶段实现审查的只有明确受限的Type1局部防御公式、state103身份与已派发handler操作序、gas局部计算/写入序、以及已选分支的原坐标尺度。未知前提必须显式提供或继续拒绝；不得用统一NEW默认0排除未知状态。

GS35主招及177/178、定身、动作、特效仍须作为同一技能链逐一验证。没有发生原生cast运行，没有录制视频，没有提交可玩完成声明。
