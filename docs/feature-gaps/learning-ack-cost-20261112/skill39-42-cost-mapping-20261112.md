# 39/42与原客户端技能配置：映射有据，学习费用不得混用

固定来源分别为资源 `jx2Res@80d85636`、客户端源码 `jian2Code@28a9d045`、GS脚本 `gs@5988037`、当前实现 `xinWuLin@1198e24f`。完整提交、文件身份、原行字节与源码摘录见 [证据](skill39-42-cost-mapping-evidence-20261112.json)。本补充沿用已核worlddb，不新增下载，不把这些版本视为天然等同。

## 一、可证明的身份关联，不是按数字拼接

同一worlddb中，`spell_info`完整1,851行与`auto_spell_study`完整395行均按独立固定的原序列化源码解析到精确末尾，键不重复。关键原行如下：

| 原客户端ID | spell_info原字段 | auto_spell_study原字段 | 当前明确映射 |
|---|---|---|---|
| 11073 | spellLevelScript=`skills/shaolin_wuseng/WenShuChuYunTui.lua`；spellIconId=30043 | Id307；genreId3；userLevel31；costSpell=[11070]；costSpellLevel=[4] | GS39→11073，文殊出云腿 |
| 11076 | spellLevelScript=`skills/shaolin_wuseng/WuYingJiao.lua`；spellIconId=30048 | Id310；genreId3；userLevel48；costSpell=[11073]；costSpellLevel=[6] | GS42→11076，无影脚 |

两学习行还有 `studyLevel=9, maxLevel=19, levelRequire=2, costType=0`。原CostType枚举0是None，但所查StudySpell条件分支仍调用isReady(0)，会检查上述第一前置和角色等级，不能把None译成“无学习条件”。所查升级可用性分支使用基础spellLevel与studyLevel9，不由maxLevel19自动开放19级。

当前 [PlayerSkillCatalog.Generated](https://github.com/balbalbal-tech/xinWuLin/blob/1198e24f6fba6cad5d6b5448adafb9cb81b346ba/shared/PlayerSkillCatalog.Generated.cs#L62-L69) 显式声明两个映射；当前39动作定义、42目录定义继续使用同一对ID。原[玄苦教师52–79行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E4%B8%AD%E5%8E%9F%E4%B8%80%E5%8C%BA/%E5%B0%91%E6%9E%97/npc/%E7%8E%84%E8%8B%A6.lua#L52-L79)有同名GS39/42，39前置36/L4、42前置39/L6，玩家等级关键点从31/48开始。当前目录另将11070映射36。

因此可以沿用这两组**有配置交叉佐证的技能/展示身份关联**；这不等于原协议ID互译、同版本费用交易或当前角色已学授权。spell_info的限制脚本参数是另一个字段域，本补充不把它当作已执行的学习条件。

## 二、费用数字对得上，字段角色却不能直接对齐

原auto_spell_cost中：

- 11073/L1：`costMoney=28000, costExp=14000`。该技能本对象仅有L1–8费用行。
- 11076/L1：`costMoney=180000, costExp=90000`。该技能本对象有L1–9费用行。

17条完整原行均已核。若仅为算术比较，令原GS当前等级为客户端费用目标等级减1，原教师的28000/4000与180000/30000两组参数代入helper公式后，`costMoney`均等于GS的`needExp`，`costExp`均等于其一半。**这只是有条件的整数对应，不是费用语义一致或运行结果。** 缺少11073/L9行也不证明免费、不可升或服务端遗漏。

GS [技能树helper25–36、102–129行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/%E6%8A%80%E8%83%BD%E6%A0%91%E6%93%8D%E4%BD%9C.lua#L25-L129)的准确位置/调用为：

1. `SKILLS[id][1][3]`作为经验基数；若第二关键点存在，加 `floor((skillLevel-1)*skillLevel*SKILLS[id][2][3]/2)`。
2. `ModifyExp(-needExp)`，注释为扣除经验。
3. `Pay(floor(needExp/2))`，注释为扣除金钱。
4. 再调用LearnSkill或LevelUpSkill。callee实现、持久化原子性与退款没有由这些顺序自动得到证明；未学状态GetSkillLevel的实际返回值也未在本轮运行验证。

客户端 [JinJiePage确认路径](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L679-L714)明确把 `entry.costExp`赋给num2，把`entry.costMoney`赋给money；然后向`Text4UI.SkillUpgrad_Text_1`模板依次传入`MoneyFormatAllString((long)money)`、num2，升级确认也相同。各字段读取有对应m_NeedExp/m_NeedMoney非空条件。

**已取得的是字段名、消费者赋值、格式化参数次序及GS调用/注释；尚未取得该版本实际本地化模板字符串、现场控件标签/绑定或419/418真实服务端扣费handler。** 因而不得据此直接判“原程序把钱和经验写反”，也不得擅自交换原表两列以制造一致。

## 三、给后续实现的短决策表

| 项目 | 可沿用的证据 | 仍需明确选择或补证 |
|---|---|---|
| 技能身份 | 39↔11073、42↔11076；名字、原脚本路径、图标与学习前置互相佐证 | 仅用于该明确映射域，不增加学习、施放或Peer授权 |
| 学习条件 | 原客户端31/48等级、前置11070/L4与11073/L6；GS教师对应条件 | 若接现2级练习角色，须声明NEW获取规则/成长profile，不能伪称原条件已满足 |
| 等级 | 当前39 writer严格L1；原客户端studyLevel9/maxLevel19分离 | 升到39/L6及42的writer/收据/恢复需另做；不按maxLevel19放开 |
| 学习收费 | 两原源的字段、整数与调用语义分别保留 | 先选GS经验/铜钱规则或明确NEW规则，并核单位、余额owner、提交/恢复；不能照搬或交换客户端字段 |
| 施放费用 | 当前39/42目录分别使用气2/气3，是施放领域 | 不与学习costMoney/costExp合并，也不因ManaCost0称免费 |
| 回执/显示 | 当前39有真实学习收据；原客户端确认参数次序已核 | 本地化标签、419/418服务端事务仍未核，UI提示不能补齐服务端事实 |

当前固定实现中，MobilePractice owner仍是等级2、Potential3、Sect0/Route0、经验0/现金0的限定成长域；Cost10是实际升2收据要求，不是从该原表恢复的39学习费用。39的Stage writer与收据仍强制L1；OwnsRoot白名单没有42。原身份映射与费用表的新增证据均不改变这些边界。

最小下一步是先选定“保持NEW练习获取”或“新建可承载原31/48级条件的学习profile”，再定义一套明确的学习/收费/保存合同。此文件只提供来源与决策输入，不修改生产、不授技、不执行SDK/Host或原脚本。

