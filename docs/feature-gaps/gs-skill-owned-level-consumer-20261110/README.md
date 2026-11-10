# 原学习前置：当前来源汇总与历史递进

本包当前为14份文本（含manifest），仅静态来源取证，不执行原GS/Lua，不改NEW玩法。下方早期四函数笔记原样保留为历史，不代表当前停止点。

## 当前已核范围

- **六个短消费者/包装函数共2352字节**：GetSkillLevel631、HaveLearnedSkill425、等级byte选择器132、拥有槽检查77、LearnSkill468、LevelUpSkill619。四个原Lua函数名称均以固定注册表实际指针绑定，不依赖反汇编最近符号名称。
- **另新增一个完整升级函数698字节**：6b395a..6b3c14。两阶段合计7个FDE、3050字节。安装函数2577字节及下游64c6ea的84字节仅核边界/大小，未展开其完整体。
- 原skill_tree.lua的Calfroskill/canlearnskill/yeslearn调用链按固定SHA与Git blob核验；可读文本是GB18030转码，原字节身份单列。NativeLinearValue已在既有后续文档闭合，本包不重复把早期经验文档的止点当当前缺口。

## 对技能移植最有用的新结论

1. HaveLearnedSkill检查同一容器lookup槽索引>0，不能未证就改成GetSkillLevel>0。GetSkillLevel实际第三参数为true，选择child+0x39+8slot的无符号byte。
2. LevelUpSkill先检查拥有槽，调用升级器的参数为(id,1,1)，成功后getter(false)取child+0x38+8slot的另一byte给64c6ea。原玩家脚本查询等级和升级成功后的下游参数确实来自不同byte。64c6ea的网络/持久化语义未证。
3. 新核升级器在正值改变时先做有Player与无Player两条不同cap路径，分别调用6c3fbc和5d71b8；signed cap<新值即拒。通过后于6b3ad8写child+0x38+8slot低byte，再调用6b57ee更新，随后读取另一等级用于进一步工作。这里证明写入与cap门的顺序，不证明Player cap的具体公式或来源表。
4. 既有独立NPC701恢复已经证明非Player有限路径base2/effectiveFF及同getter(true)读255，因此不能笼统写成两byte在全项目均未知。本包的新连接是玩家脚本查询/升级包装器使用同一选择器；不可将NPC null-Player上限或有效FF公式迁到玩家，也不能未经证据把两byte直接对应Unity spellLevel/extLevel。

## 仍未闭合，不得据此授技能

Player安装器完整分支、Player cap6c3fbc公式、6b57ee的Player有效等级更新、升级副作用及持久化/失败回滚仍未完整取证。Lua yeslearn先ModifyExp再Pay再Learn/LevelUp且不检查其返回，只证明该层调用顺序，不足以判定跨子系统原子性。当前NEW准备普攻没有因此获得原学习账本、前提、MP或技能权限。详细边界见KNOWN-NPC-PRODUCER-BOUNDARY、LEARN-UPGRADE-BOUNDARY和UPGRADE-WRITE-AND-CAP-BOUNDARY。

---

## 历史第一阶段笔记（四FDE1265字节，原样保留）

# 原学习前置：拥有标记与等级读取不是同一判断

静态来源候选，不运行原 GS 或 Lua，不修改 NEW 玩法或技能权限。固定 GS 5988037，注册表、四个完整短 FDE 共1265字节及原 skill_tree.lua 身份见 evidence.json。

## 已闭合的消费者链
原 Calfroskill 首先以 HaveLearnedSkill(id)==1 放过已有技能的前提检查，未学才按 levelless 的 OR/AND 规则逐项调用 GetSkillLevel。canlearnskill 另比较玩家等级/经验/现金；yeslearn 再调用该门禁后，依次 ModifyExp、Pay、根据 HaveLearnedSkill==0 选择 LearnSkill 或 LevelUpSkill。这里只证明调用顺序，不证明扣费、学习与持久化是同一原子事务，亦不推失败回滚。

原 Lua 注册 GetSkillLevel 指向 e63469，HaveLearnedSkill 指向 e589c2。二者经玩家+178索引解析 manager+12a9e8 的角色，再使用角色+14d8容器。ID有效数值范围1..65535；非法/无法解析角色走共同返回helper。注册名称证明的是原服务器脚本API，不是客户端表字段。

HaveLearnedSkill 调用56d5ee，仅以容器+248 lookup 的返回整数槽索引>0作为有/无，随后向Lua压入数值1或0。GetSkillLevel 调用4f24e6时第三参数固定1：lookup索引<=0返回0，否则读取容器+8*(index+6)+9处无符号byte；第三参为0的另一分支读邻接+8 byte。本包没有证明lookup helper是否有写副作用，亦未给两byte强行命名基础/额外/最终等级。

## 对当前 NEW 的具体缺口
当前 schema14 准备普攻的显式协商、目标/提交绑定不是原技能学习账本。接真实技能时，拥有记录存在、原脚本所取等级、快捷栏等级与客户端 spellLevel/extLevel 必须分开，不能把 HaveLearned 简化成返回等级>0，也不能擅把两个byte与客户端两字段一一对应。

## 下一个有限证据点
需追容器lookup与条目+8/+9写入者、LearnSkill/LevelUpSkill成功/失败和实际持久化；本包不宣称这些已恢复。原NativeLinearValue已经有后续完整文档，早期experience文档的未闭合说明是历史，不重复列作当前缺口。客户端目录可查、原Lua显示和当前NEW授予均不代替GS学习权威。
