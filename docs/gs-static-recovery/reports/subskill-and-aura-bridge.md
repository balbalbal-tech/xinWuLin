# 子技能概率与 Aura 脚本桥

日期：2026-10-03 UTC。范围：旧 GS 静态指令、Unity 源码及已解码技能参数之间的可证明关系。

本报告在恢复环境中重新编写。它不是先前临时文档的逐字恢复。旧 GS 指令已用重新取得的同哈希样本复核，并重新导出 `evidence/subskill-selected.asm`。Unity 部分依据环境变更前已读取并记录的源文件和数据；本轮是否重新取得原文见 `VALIDATION.md`。

## 可以直接用于实现决策的结论

1. Unity effect type 201 的 `0,213,11027`、`0,213,1038` 中，213 是脚本 ID。已见 Lua 参数函数名是 `RunAuraScript1`。现有证据没有证明存在名为 `RunAuraScript213` 的函数。
2. 旧 GS 的 `skill_sub_skill1_factor` / `skill_sub_skill2_factor` 参与触发阈值计算。把 Unity 的 factor=20 直接解释为伤害乘 20% 没有依据。
3. 本次追到的旧 GS 施放分支最多选一个子技能；找到子技能后替换当前技能指针，再施放。此分支不能解释成主技能之后额外再打一次。
4. 该分支使用 NPC 自身的三个字节状态产生随机判定，并非旧战斗报告中的全局 Random。初始化和实际调用顺序未恢复，不能将基础参数30宣称为独立、均匀的30%最终触发率。
5. 以上不证明 Unity 1038、11027、11033 与旧 GS 对应实现相同。213 的脚本分发和实现、Unity 子技能参数的执行消费者仍缺失。

## 样本与证据等级

旧 GS 来源为仓库 `balbalbal-tech/gs`，提交 `5988037fa7f800370581c30c23d3b12a37655a9c`。

- 原程序 4,940,324 字节；SHA-256 `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`
- 静态数据解码产物 SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- 本文地址均为该产物的虚拟地址；原程序和派生产物均未运行
- A：指令或原始数据直接支持；B：源码/名称与指令共同支持；U：尚未证明的映射或含义

反汇编中的 `某符号+大偏移` 可能只是 objdump 选择了最近的已导出符号，不是所分析函数的原始名称。本文用地址标识尚未恢复名称的函数。

## Unity：213 的位置与参数函数

源码提交：`10997606fbcb870f23762487239e6a5fa9f7db72`。

`Assets/Scripts/Assembly-CSharp/Combat/SpellDef.cs` 第52–75行，`GetSpellEffectScriptID(pSpellProto, buffIdx)` 先取 `buffIdx-1` 对应效果，再按类型跳过指定数量的逗号，解析下一段整数：

| 类型 | 名称 | 跳过字段数 | ID字段（从0计） |
|---|---|---:|---:|
| 200 | RunScript | 0 | 0 |
| 201 | RunAuraScript | 1 | 1 |
| 202 | RunAuraTickScript | 3 | 3 |

所以 type 201、args=`0,213,11027` 的 ID 是213，最后的11027不被这个取 ID 函数消费。最后一项的完整宿主含义仍需脚本213证明。

`Data/Scriptable.cs` 定义 `scriptId:uint`、`scriptType:uint`、`scriptFile:string`，表名 `scriptable`，主键 `scriptId`。此前核查的 Unity worlddb 中缺少该表；并未找到213到脚本文件的映射。

11033 的 Lua 路径是 `skills/shaolin_sujia/ZhuFaKongXiang.lua`。函数按 argName 返回 cost、cooldown 和 `RunAuraScript1` 参数。后者返回 duration=3600000、percent=50、count=999；这只是参数返回，不是 Aura 的实际执行程序。

| effect ID | type | args | 已知选择元数据 |
|---:|---:|---|---|
| 104 | 201 | `0,213,11027` | selectType=1, selectNumber=1, stage=2, chance=1 |
| 3839 | 201 | `0,213,1038` | selectType=13, selectNumber=1, stage=2, chance=1 |
| 3656 | 301 | `0,0` | SFX参数 `sfx_sl_skr1004_sf|true|self` |

不能仅凭这组数字断定 Aura 的叠加、消耗次数、作用对象、是否提升子技能概率，以及三个效果如何共用参数。

`Combat/SpellLevelArgs.cs` 的201类型名字为 `RunAuraScript`。`FillSubSkillArgs` 第213–228行读取 startIndex 和成对 double；`FillEffectSubSkillArgs` 第259–295行从 startIndex-1 遍历效果，跳过 isSubSkillDisable，并构造 `_subskill{j+1}` 后缀。当前源码的 Lua 调用处是 `string text = null`。此前全局检索没有找到其他 `subSkillArgs` 执行消费者。

1038 `TuMoDaoFa.lua`、11027 `WuBuDaoFa.lua` 各有一个子技能，startIndex=1：

```text
probability = {{1,30},{1,30}}
factor      = {{1,20},{1,20}}
```

1038 的主 attack1 五系数各1611、子 attack1_subskill1 各2014；11027 分别2227和2783。仅有这些数据不能确定宿主选择规则。

可定位输入：

- `unity_initial_skills.json` SHA-256 `e30b1cfceac4707c84825a747c6c45a0562bc7c4c8fb8516ff3f0796162974a2`
- `worlddb` SHA-256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`
- `script.bin` SHA-256 `ececaca03d542ecc22567c10d0bbfa2f3489487cfa1593a25ac63ed18b9ca1e3`
- ZhuFaKongXiang.lua 原文473字节，解码体区间378962..379435（结束不含），SHA-256 `e83111f32a9126544b1649fae746c5b014884de5c3bc1b5b5c70857fbd1f69c7`

## 旧 GS：参数表与 getter（A/B）

KSkill 虚表地址 `0x1c228a0`；对象虚调用地址点偏移 `+0x10` 为固定属性 getter `0x6b13e4`，`+0x18` 为等级属性 getter `0x6b1400`。

```text
fixed(index)       = i32[skill + 8 + 4*index]
level(index,level) = i32[skill + 8 + 4*(level*88 + index + 0x24)]
```

加载器 `0x6a59b6` 在 `0x6a5e8a` 读取 `SubSkill1ID` 到 skill+0x60，固定索引22；在 `0x6a5ec1` 读取 `SubSkill2ID` 到 skill+0x64，固定索引23。

基本参数名表位于 `0x13b4a40`，每项32字节，等级索引为表序号+1：

| 等级索引 | 参数名 | 名字地址 |
|---:|---|---|
| 9 | skill_sub_skill1_probability | 0x13b4b40 |
| 10 | skill_sub_skill1_factor | 0x13b4b60 |
| 11 | skill_sub_skill2_probability | 0x13b4b80 |
| 12 | skill_sub_skill2_factor | 0x13b4ba0 |

`0x6a7146` 的基本参数解析分支把名字和值写入此等级布局。相关旧提取位于 `combat/evidence/selected-functions.asm`。

## 旧 GS：触发阈值（A）

施放相关函数范围 `0x5bfcb6..0x5c0fbc`。已知进入点来自 `0x5ab1b0` 的即时 NPC 命令分支等。它还有技能可用性、玩家状态和冷却等前置门控；此报告只转写进入以下分支后的行为。

NPC 属性数组基址为 NPC+0x1c0，访问器 `0x4d483a`。下式的 attr 数字是槽索引，未确定的含义保持原样。T 表示向零截断，乘法和加法按32位有符号指令回绕。

```text
p1 = 0，若 SubSkill1ID > 0 则：
p1 = clamp(P1 + T(i32(attr[0x9f] * F1) / 100)
           + attr[0x105] + attr[0xe3]
           + signed16(perSkillBonus+4) + unsigned8(NPC+0x13c0), 0, 100)

p2 = 0，若 SubSkill2ID > 0 则：
p2 = clamp(P2 + T(i32(attr[0x9f] * F2) / 100)
           + attr[0x106] + attr[0xe3]
           + signed16(perSkillBonus+6) + unsigned8(NPC+0x13c0), 0, 100)
```

`P1/F1` 是等级索引9/10，`P2/F2` 是11/12。`0x4e6812` 从玩家+0x87260处的映射按原技能 ID 取16字节记录；不存在则为零记录。

关键指令：`0x5c04df` 取 P1，`0x5c04f8` 取 attr9f，`0x5c0520` 取 F1，`0x5c0525` 做32位乘法，随后用常数0x51eb851f实现带符号除100；`0x5c0556` / `0x5c0572` 取105/e3，`0x5c057a` + `cwde` 将16位 bonus 符号扩展，`0x5c058b` 取无符号字节。第二子技能在 `0x5c05eb..0x5c06a4`；上下限在 `0x5c06a7..0x5c06df`。

因 attr9f 的完整属性来源尚未恢复，不能从 Unity probability=30 / factor=20 推出唯一最终阈值。即使为旧 GS，阈值还受独立增益、单技能增益和 NPC 字节影响。

## 旧 GS：优先级、一次选择、替换（A）

`0x5c06f5` 以阈值50调用 NPC chance helper。结果为真时先测 p1，失败再测 p2；为假时顺序相反。最多选择一个槽，返回选择0/1/2。

`0x5c0786..0x5c07af` 根据槽取固定索引22或23；`0x5c07ce` 通过技能管理器 `0x6c0140` 以相同等级查子技能；若查到，`0x5c07e2` 替换当前技能指针；`0x5c081e` 将该指针交给 `0x6a2804`。若选中但查找失败，则保留原指针。

此证据只支持这个分支中的替换施放，不排除其他路径另有追加攻击。

## 旧 GS：NPC chance helper（A）

`0x5d764a` 调用 `0x5ce05a`。令 A=signed8(NPC+0x1440)，B=unsigned8(NPC+0x1441)，C=unsigned8(NPC+0x1442)：

```text
x = ((A*B + 50)*C + B) & 255
C = 1 if oldC == 255 else oldC+1
result = (x % 100) < signed32(threshold)
```

取模在机器码中为 `q=(41*x)>>12`，`r=(x-100*q)&255`；对全部256种输入验证 r 等于 x%100。比较使用严格小于。阈值为0仍消耗状态更新。优先级需要一次取样，候选检测再需一次或两次。

该 helper 与全局 `0xf628c6` 算法不同。初始种子、状态写入者和其他调用点顺序未恢复，不能断言生成值独立或均匀。`subskill_contracts.py` 保留该状态及抽取顺序，用来验证局部语义。

## 允许转写与仍需输入

可转写：旧 GS 的阈值算术、NPC 随机字节、优先/回退顺序，以及 Unity 已知效果类型的脚本 ID 字段选择。本目录测试覆盖整数截断、溢出、符号扩展、状态消费和严格比较，不执行目标程序。

接入 Unity 前仍需：脚本表213的真实映射和代码；Unity 子技能宿主消费者；attr9f/105/106/e3及增益来源的跨版本语义；NPC随机初始化；目标效果/子技能绑定；一次替换与追加效果的协议呈现。

目前主技能重建的可编辑五属性全1属于 NEW 策略，不能伪装成恢复出的原属性。GS同名天阴死卫80级与Unity1087的1级实体也不能互换。建议继续保留缺失宿主的明确禁用状态，直到以上输入有证据。
