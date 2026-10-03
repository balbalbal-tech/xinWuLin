# GS 战斗公式静态恢复结果

2026-10-03 UTC

## 结论

已经从用户上传的 GS 二进制中恢复了**命中率、暴击率、暴击增伤、技能因子计算、M 上限哨兵、普通单类型防御阶段及随机判定**的可核对逻辑。以下结果来自实际机器指令、数据表和调用关系，不是仅凭技能脚本注释猜测。

**仍未恢复完整最终战斗结算。** 主结算函数还含大量状态、元素、反弹、吸收、附加伤害、伤害转换和死亡处理分支。本次提供可单独验证的公式片段与边界；不把它们冒充完整原服源码，也不直接移植到不同版本的 Unity/Godot 宿主。

## 样本和静态恢复

源仓库：[balbalbal-tech/gs 固定版本](https://github.com/balbalbal-tech/gs/tree/5988037fa7f800370581c30c23d3b12a37655a9c)。目标：[SO2GameSvrD](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/SO2GameSvrD)。

- 上传原件：4,940,324 字节
- Git blob SHA-1：`dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`，与仓库固定版本完全一致
- 原件 SHA-256：`882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`
- 外层：ELF64，小端，x86-64，无节表，入口 `0x50b4ac0`，可见 UPX 包装字符串
- 只用现有 Python 标准库对五个 LZMA 数据块进行静态解压；未运行包装入口、原服务器、加载器或模拟器，未安装分析软件
- 两个原存 UPX 校验值均匹配：压缩数据 `0x4e5924b4`，解压数据 `0x9934b7d0`
- 派生 ELF：26,589,960 字节，SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- 内层：ELF64 x86-64，动态链接，解释器 `/lib64/ld-linux-x86-64.so.2`；无常规 `.symtab`，保留 `.dynsym`，`nm -D` 共 2,948 行，包括 C++ 游戏导出符号
- GNU Build ID：`89802bf6f9431c8a89b21b19955acd50bf4a07c7`
- Go Build ID：`X61gvEBqayQBVHw9E1Ye/rzy5d3x66L1YsJfGOqFZ/fEKGEXcm4yhIbNIMhJSh/cINKhxHYXLoy-yi2IVMP`；它不能证明整服用 Go 实现，实际战斗代码及导出接口为 C++
- 游戏发行版本/完整构建日期仍不明确

原件保持不变。所有恢复文件位于独立分析目录，未改当前游戏工程。

解压格式依据：[UPX v4.2.1 LZMA 源码](https://github.com/upx/upx/blob/v4.2.1/src/compress/compress_lzma.cpp)、[ELF 布局源码](https://github.com/upx/upx/blob/v4.2.1/src/p_lx_elf.cpp)。这些源码只用于阅读格式；没有编译或执行下载的代码。

## 计算记号和证据强度

`T(x/y)` 表示有符号除法向零截断，**不是对负数取 floor**。`F32` 表示 IEEE float32 舍入。`clamp(v,l,h)=min(max(v,l),h)`。

指令中的多数乘加先按 32 位整数执行，溢出会影响结果；部分最终伤害使用 64 位整数。附带数学转写保留这些宽度及浮点顺序。未声明对任意异常对象、无效指针、竞态或所有特殊状态都与原服务器等价。

- **已验证指令语义**：地址范围中的比较、常量、取整、乘除和写入
- **有交叉引用支持的字段解释**：由原生导出名、配置键、表解析和调用者共同定位
- **未验证**：与 Unity 字段的映射、完整系统执行结果、原服动态采样对比

## Lua 与原生宿主的真实连接

[`script/skill/skillfunctions.lua`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/skillfunctions.lua) 的 `GetSkillLevelData` 确实被原生代码调用：

1. `0x6a6d56` 取回调字符串 `GetSkillLevelData`，`0x6a6d65` 调用脚本对象虚接口
2. `0x13b4980` 的六个类别依次是 BASE、COST、MISSLE、MAGIC_DAMAGE、MAGIC_STATE、MAGIC_IMME
3. 三类普通属性进入 `0x6a7146`；三类魔法属性进入 `0x6a7396`
4. 魔法解析器先读名字，再用 `strtok` / `atoi` 读取 10 个伤害因子和 5 个概率因子
5. 魔法记录步长 `0x48`：概率 A/B/C/D/X 位于 `+0x00..+0x10`；伤害 A/B/C/D/E/F/M/X/Y/Z 位于 `+0x14..+0x38`；属性 ID 位于 `+0x3c`；计算后的概率和值写入 `+0x40/+0x44`
6. 名称表 `0x13b5c60` 确认 `damage_life=10`、`damage_life2=11`、`damage_life_monster=12`、`damage_life_player=13`

**脚本旧注释漏了 M，实际脚本和原生解析都包含 M。** 使用旧注释的字段顺序会把之后的数据全部读错。该脚本文本以 GBK 还原后为 7,016 字节，重新计算 Git blob 与 `2df0ce373692db6a3e2b807351070e50c304bce7` 完全一致。

`GameScriptFuns` 位于 `0x1e98900`，大小 `0x3e40`，包含 **996 项名称→函数地址**。表在 `0x9918bf..0x9918cc` 被传入注册处理函数 `0xf680ee`。完整映射见 `evidence/game-script-bindings.json`，例如：

| 脚本名 | 原生函数地址 |
|---|---:|
| ReloadSkill | `0xe54de4` |
| GetSkillLevel | `0xe63469` |
| CastState2Npc | `0xe4680c` |
| ModifyNpcData | `0xe457d9` |
| GetToNpcDamage | `0xe6042d` |
| SetNpcHurtScript | `0xe68820` |

这些地址证明绑定入口；不代表每个 API 的全部参数与行为已经恢复。

## 技能原始值与成功率

入口 `0x5b5670`；伤害计算核心 `0x5b581c..0x5b5a45`。令 `B0` 为调用者传入的基础攻击量、`W0` 为武器攻击量、`L` 为技能等级，`S_A..S_E` 为选定属性来源的五项值。

```text
S = T(S_A*A/100) + T(S_B*B/100) + T(S_C*C/100)
  + T(S_D*D/100) + T(S_E*E/100)

V0 = trunc_to_int32(
       T(B0*X/100)
       + (1.0 + L*Y/100.0) * S
       + T(W0*F/100)
       + Z
     )
```

关键差异：基础攻击项和五个属性项先各自截断；不是把整个式子最后一次取整。比如两项 `55×50%` 产生 `27+27=54`。`B0=24,X=180` 在此处已经得到 43，不保留 43.2。

随后 `0xcc214e` 按技能/属性查修正记录；无记录时原样返回，有记录时：

```text
F(v) = flat + T(v*(100+percent)/100)
V = F(V0)
if M > 0: V = min(V, F(M))
```

上限判断见 `0x5b5ae5..0x5b5b82`。**M≤0 表示不执行上限裁剪**，不是零伤害。修正记录的全部来源/叠加规则不在本次恢复范围内。

普通非类别13攻击者的成功率核心见 `0x5b5b82..0x5b5cc1`：

```text
delta = attackerLevel - defenderLevel
if delta < 0: delta = min(delta + grace, 0)
P = max(0,
      T((T(B0*pA/100) + delta*pB + T(L*pC/100))*pD/100)
      + pX)
```

此处 pA 使用传入的 B0，**不是前面算出的 V**；pB 项直接乘等级差，**没有 /100**。实际代码不能被脚本注释替代。主结算调用点 `0x5c5f4b..0x5c5fd4` 传入的 grace 在目标类别5时为20，否则为5。类别13另有从所属对象取等级并追加 `20×delta` 的分支；类别7/13也可能从有效所属对象取五维属性。附带普通概率函数明确排除这些特殊类别。

## 命中与闪避

原生属性读取函数 `0x4d483a` 直接返回 `int32_array[index]`。NPC 属性数组基址为对象 `+0x1c0`。

| 值 | 原生属性索引 |
|---|---:|
| 最终闪避点 D | `0x1d8` |
| 最终命中点 H | `0x1d9` |
| 防方闪避百分比调整 Da | `0x1d1` |
| 攻方命中百分比调整 Ha | `0x1d3` |

`0x5cfbe0` 用两方对象 `+0x138` 的 `0x200` 标志选择玩家分支：两方均有该标志时调用 `0x5cfd98`，否则调用 `0x5d00dc`。两个非空对象的主体公式：

```text
denominator = F32(F32(A) * max(F32(D), 1.0))

玩家分支 Q = trunc_to_int32(double(F32(F32(H)/denominator)) * 100.0)
其他分支 Q = trunc_to_int32(double(F32(H))*100.0 / double(denominator))

HitPercent = clamp(B*Q - Da + Ha, MinHit, MaxHit)
```

省略式中的 `100-(100-...)` 仅为阅读方便；转写保留指令的32位中间值。

以下配置值取自固定仓库的松散文件，未通过运行验证 PAK/热更的覆盖顺序。固定仓库 [`settings/datacfg/gblvar_cfg.ini`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/datacfg/gblvar_cfg.ini) 给出：

- 玩家 A=5，B=5，命中下限5，上限95
- 其他 A=10，B=10，命中下限5，上限95

不能简单约掉 A/B 或把浮点顺序合并。例如 H=8、D=20、调整均0：按玩家指令路径得到35，按其他指令路径得到40；这由截断位置和 float32 精度造成。

`UseAR` 从技能表写入对象 `+0x40`（`0x6a5cec..0x6a5d13`），虚属性 getter 的索引14也读取该偏移。`0x5b5083..0x5b50e5` 在需做命中检查的分支读取 UseAR、计算命中率，并调用百分比抽样。该流程另有状态、强制命中/跳过判定路径，不能认定每次伤害必定经过此命中检验。

### 命中点与闪避点来源

`0x60fc44` 计算闪避点，`0x6101e8` 计算命中点。存在玩家数据对象时，它们依次累加转生相关量、`(等级+1)`、力量/身法/内功/根骨/洞察的配置系数项，每项先按 double 除100，再转 float32，累计也用 float32，最后加点数修正并向零截断。

固定配置中闪避等级系数为800，五维系数均100；命中等级系数为500，五维系数均85；转生系数均0。无玩家数据对象时分别使用 `slot[0x30]+slot[0x1d0]`、`slot[0x2a]+slot[0x1d2]`。此处恢复的是 GS 属性链，不能替代 Unity 缺失的属性表。

## 暴击与天命修正

非空攻防对象的暴击率入口 `0x5cf79c`：

```text
CritPercent = clamp(BaseCrit + attacker[0x1cc]
                    + attacker[0x1ca] - defender[0x1cb], MinCrit, MaxCrit)
```

固定配置为 BaseCrit=0、MinCrit=0、MaxCrit=50。导出 `FUNC_CRITICAL_POINT_INCREASE` 等状态处理函数确认这些属性的作用。

暴击额外伤害百分比入口 `0x5cf9be`：

```text
Extra = clamp(BaseExtra + attacker[0x1cf]
              + attacker[0x1cd] - defender[0x1ce], MinExtra, MaxExtra)
```

固定配置为 BaseExtra=10、MinExtra=0、MaxExtra=300。`0x5cb7a6..0x5cb861` 先做暴击率抽样，成功后执行：

```text
D = T(D*(100+Extra)/100)   // 该乘法阶段为64位
```

因此基准暴击是此阶段1.1倍；额外百分比300时是4倍。**不是固定2倍暴击**，也不能把该阶段数值直接叫最终扣血。

紧接着 `0x5cfc74` 与 `0x5cb86b..0x5cb8e6` 执行天命千分修正：

```text
K = clamp(1000 + attacker[0x1db] - defender[0x1dc], Kmin, Kmax)
D = max(1, T(D*K/1000))
```

固定配置的 PVP/PVE 两组界限目前均为600至1150。后面仍有吸收等处理。

## 防御减伤的已验证普通分支

下面仅对应 `0x5c97fc..0x5c9c02` 的普通**单类型**伤害路径。攻击方属性 `0x13a>0` 时可能分拆内外伤害，不能使用本段替代。

令 S 为进入防御阶段时已经修正并保证至少1的伤害，F 为防方点数防御，R 为防方百分比防御：

- DamageType=0 读取 F=`defender[0x1b]`、R=`defender[0x9e]`，对应外功防御链
- DamageType=1 读取 F=`defender[0x1a]`、R=`defender[0x9d]`，对应内功防御链
- 其他类型在此分支减免为0

`IgnorePointDefencePercent` 导出处理函数确认攻方 `0xd1` 为无视点数防御比例 Ip。攻方 `0x1d6/0x1d7` 分别是外功与内功防御忽略修正 I，但本段仅在双方均有 `0x200` 标志时使用。

```text
Lcorr = 0
if 双方均有0x200标志 且 攻方等级>防方等级
   且 攻方等级>=80 且 防方等级>=75:
    Lcorr = min(25, 3*(攻方等级-防方等级)+7)

Reduced = T(F*(100-Ip-Lcorr-I)/100)
        + T(R*S*(100-Lcorr-I)/10000)

if 双方的对象类别字段(+0x15c)均为5:
    Reduced = clamp(Reduced, 0, T(85*S/100))
else:
    Reduced = clamp(Reduced, 0, S)

Ddef = S - Reduced
```

注意点数忽略 Ip 不出现在第二项。85%上限使用的是“类别字段均为5”检查；等级和 I 修正使用的是 `0x200` 标志检查，不能擅自把两个条件合成一个布尔值。

这是防御阶段值。其后存在无视防御抽样、反弹、追加、元素、吸收、伤害转换、暴击/天命等分支。完整函数 `0x5c5d52..0x5cdbf8` 有32,422字节；本报告未逐一恢复每个状态的来源与交互顺序。

## 随机判定

`0xf628c6` 的有界随机函数：

```text
if n==0: return 0                 // 不推进状态
seed = (seed*0xF25 + 0x7385) mod 2^32
return uint32(seed) % uint32(n)
```

`0x4d4a00`：取 Random(100)，结果严格小于阈值时成功。因此正常范围是0..99，等于阈值不成功。它不独立裁剪阈值。该算法是共享状态线性同余发生器；不应宣称每个取模结果完全独立均匀。初始化时机、并发次序、所有调用消耗尚未恢复。

## 交付与验证

- `recovered_formulas.py`：以上有界数学转写；明确不构成完整战斗宿主
- `test_recovered_formulas.py`：6组、41个断言，覆盖阈值边界、浮点路径区别、分项截断、M哨兵、概率B项、普通防御上限、暴击与天命片段
- `evidence/static-unpack.json`：五块解压及两项校验匹配记录
- `evidence/function-*.asm`：对应函数的地址化静态反汇编
- `evidence/game-script-bindings.json`：996项脚本入口
- `evidence/gblvar_cfg.connector.json`：固定配置，GBK还原后匹配 Git blob `731d804eeb117a70dc8915f658f98133861d1769`

运行数学测试：`python3 test_recovered_formulas.py`。全部通过。它们只检验独立数学转写和预期边界，**没有运行 GS 作黑盒验证**。

## 采用这些结果之前

1. 明确要兼容本 GS build，还是 Unity 当前版本；同名怪物不代表同版
2. 为属性索引、DamageType、对象类别和玩家标志建立明确跨版本映射
3. 提供各级角色/装备/状态的真实输入、技能等级及对应全局配置
4. 继续逐支恢复主伤害结算、RNG消耗顺序、效果前后处理，并建立可审阅的期望样本
5. 未满足前，不替换 Unity 当前被明确标注为 NEW 的测试宿主规则

已知版本差异仍然存在：GS 天阴死卫是80级/HP500000，Unity entry1087是1级且缺失原生属性/AI表。**本次证明“GS里确有可恢复公式”，不证明“这些就是Unity当前客户端对应的完整原服公式”。**
