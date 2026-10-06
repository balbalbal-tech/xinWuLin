# 通缉怪 OnDeath：原调用者与玩家上下文的有限静态证据

2026-10-06。本片只读原 ELF 和固定原脚本，未运行原 GS、旧 Lua VM、战斗或任何服务器。所有新文件仅在本证据目录；无生产代码、构建、GitHub 写入。

## 结论

**原通缉 NPC 的 `OnDeath` 使用被归属 actor 对应的玩家上下文，首参数是死亡 NPC 的当前槽索引。不是任务领取人自动获得上下文，也不是仅凭 task1105 匹配就证明击杀合法。**

- 实际普通 NPC 的玩家归属调用点为 **0x5b82bf → 0x4b15e4 → 0x4b170c**。
- 旧 `COMBAT_HP_BOUNDARIES.md` 所举 **0x5b7e7d 是玩家受害者分支**：0x5b7361 的 0x4b9eee 检查 `T+0x138` 的 bit0x200，假才跳往 NPC 分支 0x5b8096。不能把前一调用点移作通缉怪消费者。其 `+0x10fc`、返回值和免死处理也不能直接套在这条 NPC 脚本调用上。
- 当前 `T+0x1240` 提供归属 actor 槽索引；有效 actor 经 0x5d0b8c 单层归属解析，再通过 bit0x200 与 0x5ffb94 获取 KPlayer。
- 业务包装器明确写入 `PlayerIndex=P[+0x0c]`、`PlayerId=P[+0x08]`、`SubWorld=LookupNpc(P[+0x178])[+0x74]`，随后才调用 `OnDeath`。
- 传给 `OnDeath` 的首参数是 `%d` 格式化的 **T[+0x0c]**；不是攻击方索引、PlayerIndex、NpcId 或模板号。脚本第22行 `tonumber(NpcIndex)` 后与该上下文玩家的 task1105 比较。

这里 P 是包装器取得的 KPlayer，T 是死亡函数 0x5b6bfe 的 this。函数入口将 this 存于 rbp-0x148。最近导出符号名称常与真实函数无关；ASM 已去掉这些误导性的最近符号标签，地址和机器字节保留。

## 1. 绑定的来源与 SetNpcScript 原宿主

固定 GS commit：`5988037fa7f800370581c30c23d3b12a37655a9c`。三个原 GBK 文件均校验 Git blob 与 SHA256，见 manifest。

`killer_talk.lua` 第26行先要求当前 `npcID == task1105` 且 task1100==1；其非逃跑分支第41行设置 `\\script\\task\\killer\\killer_fight.lua`，第42行再调用 ChangeNpcToFight。这里只证明源分支，不宣称这个分支在任意目标上实际执行成功或已经具有攻击许可。

原函数表两个 `SetNpcScript` 项位于 0x1e9ae20/0x1e9c860，均绑定名字0x154db1d和实现0xe4af64。接受路径：

1. 参数数至少2、目标索引正且小于容器上限；查到目标且其+0x0c为正
2. `flag0x80000000 && kind6` 分支拒绝；不展开其日志业务
3. 0xe4b155–0xe4b18c 将第二个字符串参数拷入 T+0x1058，长度上限0x50，并令 T+0x10a7=0
4. 0xe4b198–0xe4b1ab 将该字符串哈希写入 T+0x10f8

原 NPC OnDeath 消费者读取的正是 T+0x1058。**+0x10f8 不是旧玩家死亡片段的 +0x10fc。** 本片没有借 NPC 配置列或同名脚本猜绑定。

## 2. NPC 回调的准确身份链

NPC 分支前置调用0x4cbe3a，以及所有死亡前缀/事件的业务效果仍不由本片解释。以下描述到达0x5b8188时的当前对象状态，不假定前置调用没有副作用：

1. 0x5b818f–0x5b8197：T[+0x1240]必须>0，否则跳过本回调区域
2. 0x5b81a4–0x5b81c2：从 `g_GlobalVariable+0x12a9e8` 的 actor 表按该槽取指针；0x4bb42e仅检查索引范围并取表项
3. 0x5b81d4调用0x5d0b8c：普通kind返回原指针；kind7/13改查 A[+0xe8]，若查到对象但其+0x08不等于 A[+0xec]则返回null。无递归追溯。这里只保留原kind数字，不擅自将它们全部命名为宠物
4. null跳过；结果C的bit0x200为真才进入0x5b8207玩家路径。0x5ffb94用C[+0x13c]从玩家表取P。包装器再要求有效的P/C/脚本
5. 先执行0x4fff7a(P+0x5f00,-1,T)，然后检查T[+0x1058]首字节。这个前置调用未展开，不得从上下文闭合推成它无效果
6. 0x5b8267的0x4b9edc返回T[+0x0c]；用原字串0x13875fe=`%d`格式化
7. 0x5b82bf传入C、T+0x1058、`OnDeath`、上述字符串、返回值数量0；0x4b15e4按路径取得脚本并哈希，转0x4b170c

结果C不是玩家时走0x5b8424–0x5b84be另一个调用0x7edc15，其参数含T所在SubWorld及C索引。本片保留其存在，但不扩展它或把它伪装成拥有玩家任务上下文。

## 3. PlayerIndex 到 GetTask 的闭合

0x4b170c通过对象虚槽区分传入KPlayer/KNpc。KNpc的vtable数据及true/false小函数已保存，所选NPC路径把C留在局部-0x28，0x5ffb94(C)的P放在局部-0x20。

- 0x4b1935保存P[+0x875a8]并设置当前脚本ID
- 0x4b194f–0x4b1979：P[+0x0c]经0x4dcef4及数值压栈包装器，以名字`PlayerIndex`设置脚本全局
- 0x4b197e–0x4b19c7：P[+0x08]设置`PlayerId`
- 0x4b19cc–0x4b1a0f：由P的actor索引+0x178取得actor+0x74，设置`SubWorld`
- 0x4b1b28–0x4b1b5d：原格式字符串0x135df6f=`sd`，传首个字符串和额外整数0。`killer_fight.OnDeath(NpcIndex)`只使用首参数
- 0x4b1c06–0x4b1c1e恢复脚本栈及P[+0x875a8]；**本片不声称三个全局变量具有通用重入/异步恢复语义**

两个额外前置门槛0x4b18aa/0x4b18c6和0x4b18f6/0x4b1912可提前返回。其+0x6838对象及全局+0x170c60业务未命名、未假作恒假。只有实际走到设置上下文和调用的路径才有上述结论。

`GetTask`注册项0x1e9ad70绑定0xe3b51d。只有一个脚本参数时0xe3b578调用0xe3526a，从原字符串0x154a79e=`PlayerIndex`取当前全局，验证0<index<=0x707、玩家指针和玩家actor索引范围，然后访问该P+0x68f8任务容器。故OnDeath中省略玩家参数的GetTask不自动查任务创建者。

## 4. 最后一条记录、最大伤害与组队的有限边界

普通伤害函数保存攻击方A在rbp-0x720；0x5c5e0e把A[+0x0c]保存在局部-0x32c。0x5ccbd3对HP条目调用0x5e0a46(T+0x1240,A.index,本次扣量,附加量)。该helper入口要求actor有效、扣量>0，否则返回0。它在到达尾部后：

- 普通攻击方kind不在7/13/4/14时，0x5e15b8直接覆盖记录首字段，即T[+0x1240]=A.index，**没有在该写点比较累积最大伤害**
- kind7/13尝试+0xe8/+0xec配对；kind4/14尝试+0x1348/+0x1344配对；有效关联对象且不是受害者自身才写关联索引，否则保留本攻击方索引。这是字段级条件，不给原kind附加未经验证的类型名
- 0x5e15c7把本次扣量写入记录+0x0c；后续三槽贡献累计与死亡时0x5e1949–0x5e19cd的最大项循环是不同字段/数据流
- 死亡前缀0x5b70e0取得0x5e1774的返回值并保存局部-0xf0；NPC OnDeath地址0x5b81a4却直接读T+0x1240，不读取-0xf0。不能用“看见最大值循环”就把本脚本归属称为最大伤害者

这只能支持**在此写点完成、没有后续改写且消费者已到达**的限定“最近一次符合条件的记录”归属。另0x5b5e8c也会写T+0x1240，说明它不是只由普通HP扣量唯一维护。完整写者、特殊伤害、事件内再入、死亡前置副作用均未封闭，不能升格为整个游戏无条件最后一击规则。

0x5b82bf本调用只传一个已解析C；所读调用者/包装器没有队员循环。这不是完整组队奖励规则证明。其他事件、前置0x4fff7a、经验分配与任务扩散均不在本片；不以队伍成员持有同任务就自动广播OnDeath。

## 5. 脚本副作用顺序与停止点

原 `killer_fight.lua` 在检查task1100/task1105前已有GetTask、random(3,5)、getKillerParModeID和GetWorldPos。`killer_head.lua` 第287–291行的getKillerParModeID还会抽样并在第290行写入该玩家task1106。`killer_fight.lua` 第25–26行在此前调用均正常返回的前提下、不受后面的任务匹配门槛保护地SetNpcLifeTime(NpcIndex,0)、SetNpcScript(NpcIndex,"")。第28行才要求该上下文玩家state==1且其task1105等于传入的死亡NPC槽索引，随后任务完成与经验奖励。**不能用在宿主入口先匹配task1105/提前返回替代完整脚本前缀，也不能把任务匹配当攻击授权。**

本片已给出最小consumer/context绑定，不再扩展整个Breathe、AI或32KB伤害函数。尚缺的运行等价门槛是：

1. 合法目标与普通命中，及死亡前缀到底被该实例触发的证据
2. T当前实例与已领任务的可靠关联；原回调参数及task1105只比较槽索引，没有在该Lua比较中携带generation。不能把自有逻辑目标ID直接当原槽索引，也不能宣称已排除槽复用
3. 到达回调前T+0x1240、script与P仍有效且未被其他效果改写；上述前置helper、包装器门槛、完整owner-kind来源未闭合
4. 完整奖励、灵石、复仇同伴、尸体消失、删除、重生与组队效果，仍需各自有限来源；本片未运行或移植它们

Npc column16/settings/npcs.txt、旧Lua STDERR/rehash/VM、worlddb权威、原GS进程均未使用。

## 验证

`capture_and_verify.py`仅以stdlib读取ELF PT_LOAD数据和原脚本，用objdump生成有限静态汇编。默认模式对冻结manifest、二进制片段、ASM文件和原文件逐份校验；不会加载或执行原输入。详见`validation.json`。

```bash
python3 capture_and_verify.py \
  --elf /path/to/SO2GameSvrD.unpacked \
  --source-root /path/to/verified/original/gs
```

hash通过证明原字节身份；不证明全部语义、现实攻击资格或运行验收。
