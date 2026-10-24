# 普通 CombatTest 的60级六族主伤害桥接

## 实际入口与兼容

这是普通测试NPC → 角色60 → 学习技能1 → 正常装备/移动 → `cast-skill` 的增量，不是 mobile-root 控制模式。不自动分配潜能。城内NPC新增显著按钮：**NEW：均衡分配当前潜能并启用六族主伤害**。

仅真实角色60、route0、已完成学习、333潜能仍未分配、正常NPC接触/菜单令牌/授权/运动会话且无已有profile时接受。一次事务扣实际潜能333→0并写分配owner与激活receipt；同operation重放不重复分配。已有其他加点或未知owner输入不纳入本域。

激活以前的历史和未激活角色仍按旧物理代理回放。激活cursor之后仅35、36、38、39、41、46的技能1使用新机制。2376及其他旧代理技能仍明确保持proxy，不把MP1代理说成2376的气2/2380子链。没有修改旧mobile-root角色1门、默认61–63世界定义、原 source/producer/canonical hash。

## 恢复算术与NEW输入必须分开

恢复部分：已解析六族注册表和pinned技能参数；原五维投影前缀与faction_bounce；Type1魔攻actor范围与原始武器独立抽样；命中/概率/两次覆盖抽样/critical顺序；41额外amplifier概率步骤；46源参数与杖域。公共 `Type1PrimaryKernel` 被旧mobile adapter和本执行器真正共同消费，非按ID复制生产类。

NEW部分：
- 当前普通Store原本没有五维。显式NEW初始基数各10，把源upLevel真实333潜能均分，按力量/敏捷/内功/根骨/洞察顺序分余数，分配67/67/67/66/66，存为77/77/77/76/76。实际Level60/route0进入投影，原表该行五项成长均0。不是原版出生属性或原版自动加点的证明。
- 伤势、cap扩展、flat/percent与零攻击modifier使用明确NEW witness，无宠物/额外状态owner。未知、缺项或非零modifier拒绝，不把原actor未保存值默认当成已证0。仅“学会所有技能”不等于被动效果已经执行。
- 没有恢复dex→accuracy的原生产公式。NEW accuracy=投影敏捷，dodge/bonus/reduction=0，命中算式保留已恢复运算，A/B=10、界限5..95。未借用mobile大乘120。
- 装备来自真实issued/equipped实例、generation、tuple及source目录。使用pinned模板物攻/魔攻区间，不冒充原GS seed/time/quality重建结果。当前Store没有原耐久/Active owner；适配器的eligible=true/no-wear是明确NEW规则。
- 目标身份、等级、HP和内防取实际场内怪。内防映射到固定防御，百分比防御和穿透为NEW0。41的源amplifier步骤仍运行；本域零百分比输入可使其结果为0，不能省略对应draw。
- 成本仍明确NEW MP1/耐力1、1000ms冷却、即时单次主伤害，沿用正常CombatTest受击/反击/死亡/重生生命周期。不声称原气成本、连招、状态、飞弹、chant或Cleanup阶段已恢复。
- 两个随机流以定义分域后的完整accepted身份（world、角色generation、位置、学习、装备、目标、意图、接受时间）派生，独立于旧proxy RNG。接受snapshot/seed/trace随正式resolution持久化，重复/取消不多抽样或扣费。

新profile要求该NEW成本/冷却域的实际executor。未接executor或规则不符时按钮禁用、正常命令拒绝；已有profile在不符规则下冷启动拒绝。未启用profile的旧模式不增加这项规则限制，仍遵循其原RulesSha256历史约束。

## 正式客户端链

Host发cap7和 `new-level60-source-type1-primary`。真实 `CombatTestEnvelope` 识别新NPC动作，`BusinessMain.CombatTestSkills` 使用 `CombatTestSkillBook.FromSnapshot`，九槽Gate和点击默认攻击共享正式能力/等级规则。其他技能保留proxy标签。旧cap0/6编码不变；旧客户端对不认识的新菜单/cap会拒绝，需要匹配的新客户端，不能称旧二进制可直接使用。

UI明确六族源主伤害、NEW属性/MP1/耐力1与视觉未接。SourcePrimary的VisualCoverage为unbound；没有用proxy标签绕过原视觉保护。现有原视觉尚未接受新标签，以下五叶是后续准确接线范围，不属于本批：
- client/SkillVisual/CombatTestVisualReceipts.cs
- client/SkillVisual/CombatTestVisualAdapter.cs
- client/SkillVisual/CombatTestVisualAdapter.Weituo.cs
- client/SkillVisual/CombatTestVisualAdapter.Zhanmo.cs
- client/SkillVisual/Zhanmo/ZhanmoUnityVisuals.Daxumi.cs

后续需验证各真实已保存receipt、原资源/目标/时间门，再接35/36/38/39/41已有表现；46原表现本来未绑定，不能仅放宽字符串就宣称恢复。本批服务器HP/事件结算与这些表现入口独立。

## 持久化与测试边界

Profile用激活receipt cursor保留此前proxy历史；六族source cast必须有匹配snapshot/stamp/定义/seed/trace，旧profile或2376多带source stamp拒绝。潜能守恒、未知state/零modifier域、source装备/目标身份及回放都由存储验证，不依靠显示值。

可复跑测试：`tests/CombatTestSourcePrimary/run.sh`，参数为全新输出目录。先提供已验证.NET SDK和已验证重建Lua桥路径，不运行原GS、不监听、不部署。

覆盖：
- 正常Service角色60/技能1、合法装备与真实移动、六族source+2376proxy、HP/成本和冷读；激活BeforeReplace失败磁盘/活状态不变；授权/contact和executor规则拒绝；重复operation不重复扣点/费用。
- 实际旧proxy35历史→回城NPC激活→新source历史混合账本冷读。
- 有效新/旧对照先冷读，28种损坏数据拒绝，以及3种不符成本/冷却的startup拒绝。
- 实际客户端converter、九槽Gate、默认点击选择与codec/Envelope消费者单元。作者测试使用slot0，非声称九个槽都逐一测过。
- 真实Host私有HandleCombatTest/CombatTestAuthority/contact/scoped movement、技能流、map Ready、cast/source stamp与冷读。反射装配Peer/ticket/selected；NPC只绑定真实Gameplay，地图目录仅用于外围显示；未跑AuthLogin网络、socket listener或GUI。不是实际登录/鉴权网络的端到端证明。
- 全客户端编译额外采用装备目录页冻结client/shared依赖的独立组合构建；这不是把该未发布依赖混入本批19叶，也不是GUI运行结果。

本批基于main bd328479a580492096c5c13eeaa23cccd87637a7，准确19生产叶见发布manifest。只开发与冻结，发布仍由整合审批负责。
