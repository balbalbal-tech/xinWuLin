# 原 GS 2439／2438／2440 目标与范围静态证据

日期：2026-10-13。只读ELF、SQLite索引及已有原表摘录；没有执行ELF，没有新增运行实现。本批保留报告与精简元数据，不附ELF、索引或反汇编文件。

## 结论

**本次证明了 GS 根技能的字段加载、可由 Lua 覆盖的等级属性、以及脚本显式 NPC 目标的命令提交入口。没有闭合三招最终范围中心、实际半径、目标上限、敌我过滤或脚本连锁。到外置 LvlSetScript 缺失边界停止，不把通用引擎能力当作具体技能行为。**

2438 魇蛊、2439 麒麟蛊、2440 踏影蛊的原行均为 Type=1、TargetType=2、ValidObject=128、UseRange=600、EffectRadius=1、MissleID=626；NextSkillID、SubSkill1ID、SubSkill2ID 都为空。它们分别绑定 `\\script\\skill\\五毒蛊师\\魇蛊.lua`、`麒麟蛊.lua`、`踏影蛊.lua`。这些空列只证明当前表没有配置显式 Next/Sub 边，**不证明没有 Lua、missile 或其他运行时连锁**。

## 1. 来源与定位方法

- ELF：`SO2GameSvrD.unpacked.elf`（原研究输入，未随附），SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 索引：`architecture.sqlite`（原研究只读索引，未随附）。以明确字段字符串引用、已命名 KSkill vtable、脚本注册表为种子，只导出相关函数。
- 行数据：[GS原行](gs-skill-rows.json)；三招完整行以ID 2438／2439／2440定位，原输入身份另见[来源清单](source-provenance.json)。其原 skills.txt 哈希为 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`。
- `objdump` 输出的 `<KMissleSet::~KMissleSet()+大偏移>` 等标记只是最近的已导出符号，**不是函数名恢复结果**。本报告依据 SQLite 的 eh_frame 边界和引用地址标识未命名函数。未命中 CastSkill dynsym 不等于引擎不存在该能力。

## 2. 根、Next 与 Sub 的字段身份

原 `vtable for KSkill` 地址 0x1c228a0，函数指针项 0x1c228d8 指向 0x6aa77e；后者在 0x6aa7b3 调用公共字段解析 0x6a59b6，在 0x6aa7fb 调用等级字段解析 0x6a6200。见[关键地址证据](gs-address-evidence.json)；其中保留原研究`6aa77e.asm`的函数区间与哈希，反汇编本身未随附。

|字段|原字符串引用|写入 KSkill 偏移|说明|
|---|---|---|---|
|TargetType|0x6a5c64|+0x30|独立于等级 ValidObject|
|NextSkillID|0x6a5dae|+0x50|默认 0|
|FollowingSkillID|0x6a5de5|+0x54|独立字段|
|FollowingSkillTargetType|0x6a5e53|+0x5c|不可偷换成 Next 的目标继承语义|
|SubSkill1ID|0x6a5e8a|+0x60|默认 0|
|SubSkill2ID|0x6a5ec1|+0x64|默认 0|

技能管理器加载函数 0x6bed0e 也在 0x6bf58e、0x6bf5d8、0x6bf622、0x6bf66c 分别读取 Sub1、Sub2、Next、Following。它能交叉确认四种字段分别存在；本次不把加载关系推成“Next/Sub 必继承根目标”或“独立重新选敌”。三招没有表配置边，故不扩展别的技能作推断。

## 3. EffectRadius 双值读序与 Lua 覆盖

以等级索引 L 表示 0x6a6200 的第三个参数，以下为 **KSkill 对象起点** 的偏移（已包含反汇编中最后的 +8）：

|属性|原属性表地址／序号|内存位置|
|---|---|---|
|skill_valid_object|0x13b4a40／1|+0x9c + L×0x160|
|skill_use_range|0x13b4a80／3|+0xa4 + L×0x160|
|skill_effect_radius|0x13b4aa0／4|+0xa8 + L×0x160|
|skill_effect_void_radius|0x13b4ac0／5|+0xac + L×0x160|
|skill_nextskill_wait_time|0x13b4cc0／21|+0xec + L×0x160|

EffectRadius 解析的确切步骤（原研究`6a6200.asm`，未随附；区间及哈希见[关键地址证据](gs-address-evidence.json)）：

1. 0x6a66c9 将 radius 清零，0x6a66fe 将 void_radius 清零。
2. 0x6a673e 引用 `EffectRadius` 字符串，0x6a6748 调用表字符串读取。
3. 0x6a6758 调用 strtok，分隔符地址 0x13b43cc，原字节为 `2c 00`，即逗号。
4. 第一 token 经 0x6a677f 的 atoi 后，于 **0x6a67ae 写入 +0xa8 + L×0x160**。
5. 0x6a67bd 取第二 token；不存在则 0x6a67d0 跳过。若存在，**0x6a6835 把先前 radius 值复制到 +0xac + L×0x160**；第二 token 经 0x6a6846 的 atoi 后，**0x6a6875 再写 +0xa8 + L×0x160**。

因此单值 `1` 在这一初始化阶段得到 radius=1、void_radius=0；双值 `a,b` 得到 radius=b、void_radius=a。这是字段解析顺序实证；本次没有恢复几何执行器，不能据名字进一步断言其距离单位、中心、边界或环带算法。

**这些只是 Lua 前的初值。** 0x6a6c57 读取 `LvlSetScript`；0x6a6c8e 用该路径获取脚本；0x6a6d56 引用 `GetSkillLevelData`，0x6a6d65 调用该入口，0x6a6f3a 将返回字符串交给 0x6a7146。后者在 0x6a71f7 从 `skill_valid_object` 开始扫描原属性名表，在 0x6a7249 按匹配属性序号写回同一个等级数组，因此明确可覆盖上述 ValidObject、UseRange、radius、void_radius 以及 Next wait 属性。

成功处理脚本后，0x6a6fac–0x6a7015 还会对正 UseRange 加 32；这更说明原行 600 不是可以无条件照搬的全部运行时规则。该操作不作用于 EffectRadius，亦不能据此推导现代地图尺度。本次没有解析末尾 0x69dbec 的后续处理。

**结论：原表 EffectRadius=1 不能当作麒麟蛊最终半径，也不能与 Unity FocusEnemies/Circle 的 `[2]` 相等或互相换算。**

## 4. DoSkill2Target：只证明到命令提交

精确读取原 ELF 数据注册表得到：

- 0x1e97990：`DoSkill2Pos`（字符串 0x14675fa）→ 函数 0x9dda0a。
- 0x1e979a0：`DoSkill2Target`（字符串 0x1467606）→ 函数 0x9ddc14。

即使 SQLite refs 没记录数据指针，实际注册数据仍存在；未命中 refs 不能说脚本绑定不存在。

在 0x9ddc14 中，四个脚本参数被读取为施法 NPC 索引、技能 ID／名、技能等级、目标 NPC 索引。目标对象在 0x9ddd92 通过索引查找；0x9ddde8 获取目标标识；0x9dddd6–0x9dddde 组合 level<<16 | skill ID；**0x9dde22 调用 0x5aca52，命令类型=3，第一目标参数=-1，第二参数为目标标识，技能参数为组合值**。

0x5aca52 中，0x5acc2b 取命令队列项，0x5acc46／0x5acc4f／0x5acc59／0x5acc63 写入类型与目标／技能参数。因此这里证明脚本 API 可提交一个显式 NPC 目标施法命令。**没有证明命令执行后的影响对象只有一个，没有证明该目标必为范围圆心，也没有证明三招各自 Lua 会调用此 API。** 不把命令提交结果当命中或伤害完成。

## 5. 仍未闭合与停止位置

|问题|本次最高证据等级|
|---|---|
|2439 最终中心|未闭合：没有对应 Lua 和实际 selector 执行闭环|
|2439 最终半径、单位、开／闭边界|仅有 Lua 前 GS 初值与可覆盖机制；未闭合|
|目标上限、排序、截断规则|未闭合；不能把 MissleNum=1 或 EffectRadius=1 解释成一目标|
|ValidObject=128 的敌我／玩家／NPC 语义|仅数值与独立属性身份；未追到该位的最终过滤实现，不跨引擎套枚举|
|根到 Next/Sub 的运行时目标继承|本次三招表均无配置边；不作有链或无链的绝对结论|
|2438/2440 的矩形／扇形、状态与连锁|不能由三招相同 GS 基础行推出相同运行时几何；需对应脚本|

已有有界文件名检索没有取得这些Lua，范围及源记录哈希见[来源清单](source-provenance.json)。此处沿用其“目前证据缺失”的边界，不声称所有来源中永远不存在。按任务要求停在外置脚本边界，不扩大 native 代码搜索，也不扩技能。

两个易误用检索结果已排除：`CastSkillState` 的引用 0xb8f38e 属于 pet_changemodel.lua；`DoSkillRangeLimit` 的引用 0xb279a6 属于宠物属性配置加载。相应两个原研究asm（未随附，地址与哈希保留在关键地址证据中）仅为排除证据，不用于证明本三招范围。

## 6. 本批证据与复核

- [关键地址证据](gs-address-evidence.json)：字段字符串与xref、精确脚本注册表、KSkill vtable、本报告涉及的属性序号与偏移、函数区间及原研究反汇编哈希。
- [GS原行](gs-skill-rows.json)：三招与七招审查中所需的原始根／子链行；没有改数值、空字符串或原脚本路径。
- [来源清单](source-provenance.json)：ELF、SQLite、原表与固定客户端来源身份。
- [MANIFEST](MANIFEST.json)：原研究输入SHA256、本批转换说明与输出SHA256。原研究的16份定向反汇编、capture.py和extract_metadata.py均未随附。

仅进行了静态证据复核与JSON读取校验。没有声称通过原GS运行测试或范围行为测试，也不计入任何runtime通过数。相关结论见[范围几何复核](area-geometry.md)和[README](README.md)。
