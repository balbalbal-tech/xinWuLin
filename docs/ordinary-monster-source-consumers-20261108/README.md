# 来源怪物字段到普通生成/反击策略的消费矩阵

main基线b40e2c87871573553ad2340f415fc12a3b67d7a2。本项只读现有跟踪文件：6097个31图Monster registry行、64个完整prototype支持记录、3376行reaction能力表，以及实际普通Host消费代码。未读取外部原资源或guding，未开启任何攻击。

## 已被消费的规则，不要重复恢复

CombatMapRegistry以SourceJoinCombat且非SourceUndead分出6088个可伤害候选，其余9个只读。ReactionSource再要求来源/model匹配、JoinCombat、非Undead、非KeepDirection、非StaticBody、RunSpeed>0。本数据中额外83行因KeepDirection被排除，6005行符合反应门。这是静态配置条件统计，不是6005个NPC实际运行测试。

现有ORDINARY_REACTION报告已解释来源移动/方向能力与NEW反应策略，包含实际历史Host证据；本项不重做或改标其结果。允许被打、具备移动能力、能够反击以及主动发现敌人是不同层级，JoinCombat不是“主动攻击”许可。

## 新定位的投影断点

完整source-support保留aiScriptId、senseRadius、combatRadius、speedRun、minRespawnTime/maxRespawnTime等原型字段；其canonical SHA逐个与registry行中的prototype摘要匹配。但MonsterRow与生成器没有投影aiScriptId/senseRadius等字段，普通Host也没有通过此模型执行该脚本ID。

因此数据没有完全丢失，断点在完整原型支持记录→runtime行/调度语义。下一步可以先增加有来源摘要的只读诊断或显式未知字段投影，让后续恢复知道待查脚本/半径，而非立即把它们当可执行策略。Unity aiScriptId不是已证明的PC GS AI类型、四技能槽或技能ID；既有反应报告已明确禁止这种混用。

## 三个可验证反例

1. **主动pilot不是源sense恢复。** 原型1183的aiScriptId=457、senseRadius=0、speedRun=1；普通主动获取明确是NEW map3/1183/model4058、Detection=6的有限试验。1184的sense也是0；1186的sense=6却源spawn Respawn=false。不能以sense非零扩展主动攻击，也不能把当前Detection6改称原值。
2. **来源正速度只做能力门。** 6005个符合反应门的实例，其来源runSpeed全部为1，且reaction表与完整原型speedRun匹配；普通追击策略统一Speed=2。源码证明NEW常量与来源能力字段不同，不证明两者单位一致；不能直接替换为1或声称原版速度已恢复。
3. **OutCombatRevive不是当前死亡Respawn开关。** 6088可伤害行中46行SourceOutCombatRevive=false，其中44行Respawn=true：map8/prototype1958有43行，map14/prototype1263有1行。另map3/1186及map105/2500各1行Respawn=false。原始flag逐行匹配source-support，但Core死亡复活实际只看Respawn及NEW时限。不能用前者覆盖后者。

当前普通死亡复活使用NEW30秒策略；source原型保留的min/maxRespawnTime是原字段原值，单位/调度调用者未由本项验证。result列出64个原型的原值，不把它们换算秒。来源OutCombatRevive真实处理时机、是否回血/脱战/重置等仍须追原调用者，不能凭英文名实施回满血。

## 反击还不是原技能执行

普通retaliation嵌入的是NEW damage25、first delay1000ms、cooldown1000ms、range1.5配置。生成实例后原型来源身份与伤害资格门确实存在，但没有因保留aiScriptId而自动获得原生技能槽/等级/概率/耗费/目标选择。

本项未找到可以不猜语义就安全启用的新攻击规则。可行动的小项是先补来源诊断/可追溯只读投影，或为OutCombatRevive与Respawn的独立性补防误映射测试；所有攻击许可和NEW常量保持原状。恢复具体行为必须另有原调用者、值域/单位和生命周期证据。

## 分支与证据边界

对已保存的最新322-head快照排除两条隔离FEATURE分支，检查320个heads的MonsterRow合同、生成器、整个OrdinaryReaction目录及ChasePolicy精确tree：260个同main，60个无路径，没有不同版本。仅证明这些路径未出现另一消费策略，不排除其他模式/文件、未发布代码或之后提交。

运行 python3 docs/ordinary-monster-source-consumers-20261108/verify.py /path/to/repository。30项静态检查包括13文件摘要、6097行原型canonical身份、flag来源匹配、能力统计与实际源码条件；result.json还列64个原型待恢复字段和46个反例实体。重复结果一致。未执行Host/Client/Godot、原GS、原始脚本或历史测试。新增仅小文本，复用树，磁盘保持2GiB以上。
