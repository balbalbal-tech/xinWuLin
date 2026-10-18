# 701 致死回执的完成动作

修正已存在的 NEW actual176 完成提示在致死时漏播。Host 仍按真实结算发176（spell0）→85→171；没有已核 mobile701 的193/194/195，因此本批不是起手时序恢复。

## 现缺口与窄修

- 旧171 MarkHeroDead 会调用 RetireCombatPractice，先清掉末176；即使列表保留，UI早死亡门会提前消费，renderer又拒绝 FinalHp0。
- 新176消费者仅把验证通过的 FinalHp0 回执暂存单个。176/85不推断死亡；真实当前Hero171才在退役旧Combat后发布这一回执并绑定此次 DeathIdentity。除此以外所有旧Combat状态和事件照常退役。
- 重复171不换绑/重发；172、新Hero创建、scope/连接退役清除暂存与已绑定完成回执。新死亡只接新176。待死亡回执保留原接收 Sequence，绝不靠伤害值去重。
- UI早门仍退役输入/施法意图，只把末176的视觉消费留到场景 reconcile 后。此时当前scope、Hero creation、attacker creation/death identity与当前活怪都必须匹配。只支持已有1183/monster_10019模型域。
- FinalHp0 仅在真实当前死亡代次与已显示死亡的Hero上许可怪物完成动作；复活后或下一死亡的旧回执均拒绝。Hero hurt仅在正HP且活着时调用，绝不覆盖Death；不写HP、位置、朝向，不开放死亡输入或施法。
- 怪物动作沿现原 act_274 的导入长度单次播放。没有新资源、占位FX、声音或193/194。

## 原源范围

原 HealthComponent.OnNetDamage 消费CombatLog，Die独立进入Dead，Revive独立回Normal_Stand；该源不证明176是攻击起手。本批明确是既有NEW完成提示的致死覆盖。SOURCE_PINS记固定代码与原模型导出映射。

## 实际有限验证（2026-10-18）

MobileRetaliationLethalClient 链接实际 Networking 消费者、实际 Adventure retaliation 方法，并抽取真实 UI 死帧/游标方法。反射装配已准入 owner；原176→85→171、重复171、172→85、新死亡、83/新82、新creation与scope边界由合成协议输入驱动，人物动画调用用 double 观察。24项检查全部通过，自然 exit0。正HP原行为仍有怪物完成动作与Hero hurt；致死回执只在真实171后绑定当次 DeathIdentity，场景 reconcile 后只消费一次且不覆盖Hero死亡。

- 首次 consumer 编译自然 exit1：仅测试 Program 缺少 Jianxia2.Shared using（CS0103）。保留首日志；单测试叶补 using 后，第二次编译0警告/0错误，自然 exit0。没有修改本批生产代码。
- 首次实际 consumer 运行24项，自然 exit0。
- Godot C# 编译首次0警告/0错误，自然 exit0，耗时1:23.28。
- 本批12叶与2890项保守源码/项目输入编前、编后逐SHA一致；方法抽取另记原源及抽取方法SHA。Bootstrap保留前序多拐点参数/解析增量。

这是生产消费者与提示调用检查及C#编译。未执行本批Host自然实连、真实Godot节点或用户GUI视觉验收；没有重跑旧武器/技能矩阵。此前首编失败与唯一fixture修正均保留。
