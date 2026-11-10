# 玩家技能四类权威：短对照

2026-11-10 静态；不运行原GS/客户端，不将目录等同获技能。原槽三源码见相邻 default-skill-slot-dependency 审计；本节三份原冷却源另逐字节SHA/Git blob复核，当前7源码pins固定。

| 项 | 原版已证输入及边界 | 当前默认 Configured schema14 | 可复用与不得冒称 |
|---|---|---|---|
| 已学等级 | SpellChoseForm从SpellState.allSpellLearnInfos读spellLevel+extLevel后枚举，未学隐藏。只证明原客户端消费链，未在本节核原学习包生产/持久化 | 无原技能学习账本。旧Business PlayableSkillRegistry/ActiveSkillState有35/36学习记录，但不同owner | 默认可由明确NEW能力协商授一个训练slot，不称已学原35，不从SpellStudy存在授等级 |
| 槽位 | 先选已学等级，再UserChangeSpell本地事件带id/level/slot；Hero.SpellPage及第一页轻功限制。未证明原服务端快捷栏保存 | 现1键/按钮为NEW普通攻击；新准备slot尚未成为默认Host/UI | 可复用当前选中目标生命与modal/pending门；先固定单槽，不仿造九槽学习/拖放持久化 |
| 资源消耗 | 所核原槽源不提供MP/气值扣除权威。现有来源成本实现另核GS技能行/脚本/等级：RuntimeSkillCostSource从固定lua-level-cost或server-table-default读取并逐项校Amount；成本元数据本身不授权扣款 | PlayerLife仅生命号/HP等，TrainingDamage记录实际当前装备来源绑定；无当前MP/气值余额、恢复或施法借记分区 | 可复用伤害binding与聚合事务；不能借旧Business gas或Mobile MP余额。若新增消耗必须明确NEW余额来源/上限/原子借记/重放及离线恢复；首槽零资源成本比伪造原法力更诚实 |
| 冷却 | SpellCooldownInfo.Load从NetPacket读取RecoveryTime/StorageMax/elapsed/MoreCount等，转换到Unity实时钟；GetCooldownRecoveryTime还消费Hero字段14/13修正，CanCast按剩余/储存数。CoolDownMgr另有技能/类别/全局管理 | CombatSnapshot.LastAcceptedAttackAtMilliseconds持久记录，core使用既有750ms普攻冷却；PreparedStrike300ms仅NEW准备，不等于冷却 | 初步继续沿用同一普攻冷却，UI投影不能到期自行授权或自动施放。若新增技能独立CD，必须另有持久化deadline/恢复语义，不能原样搬Unity时钟或误称完整原类别/充能恢复 |

建议后续最小规则：同一默认schema14实际目录owner，显式协商NEW零资源单槽，300ms可取消准备，结算沿原普通攻击伤害/750ms冷却，未知结果保持锁定。它是玩家施放生命周期基础设施，不承诺原技能或战术收益。当前固定旧DLL首包通过与真实默认当前Store/WorldSave/Host/UI贯通是不同里程碑，须分别验证。

原版还原分界：先取得精确学习授权及GS↔Unity技能映射，再接实际资源余额与同事务成本，再接技能/类别/全局冷却及效果身份。不能仅增加SourceSkillId字段就宣称完成以上链条。旧Business的局部气值10、ActiveSkillService的GasBefore/After和CooldownUntilMs确实可参考设计，但不共享当前默认聚合，不可直接读入或迁移玩家状态。
