# 少林 Route4：从真实283后态接续，而不是复制QA角色

静态核对基线：`xinWuLin@1e366703b6a5400902528e3dd58743ba9c85c749`；原版：`gs@5988037fa7f800370581c30c23d3b12a37655a9c`。本增量只定位转职入口、现有持久化依赖和最小下一步。未修改生产代码，未运行Lua、原GS、SDK、Host或游戏。逐文件身份、原字节重算和行证据见 [evidence.json](evidence.json)。

## 后续发布状态（2026-11-15，固定至 `92be13e769e07106667810811f86e6b6205363c5`）

本节更新下面 2026-11-11 的“当前/下一步”状态，不改写其原版证据与历史验证范围。**发布源码、类型编译和有限纯检查不等于真实角色可玩或原版验收。**

- **293–295 不再只是计划。** 当前已有默认关闭、同一有限出生身份的接受/完成事务、真实收据、经验尾链、Host 与客户端接线。[293](https://github.com/balbalbal-tech/xinWuLin/tree/92be13e769e07106667810811f86e6b6205363c5/server-business/Online/Quest293Transactions)、[294](https://github.com/balbalbal-tech/xinWuLin/tree/92be13e769e07106667810811f86e6b6205363c5/server-business/Online/Quest294Transactions)、[295及验证边界](https://github.com/balbalbal-tech/xinWuLin/tree/92be13e769e07106667810811f86e6b6205363c5/tests/Quest295Continuation)。这不表示已完成后续296–302、Route4或技能学习链。
- **294/295 暂勿启用。** 服务端少林场景可提供第四个伙工头，但本固定版本客户端 World NPC 数量预算仍为三；独立预算修复尚未发布。已发布的冷缓存伙工头只读入口不绕过此阻断。真实保存、冷加载、重放、联机与原生流程仍未验收。
- **普通成长不再以12为实现上限。** [显式 v2 基础能力及验证](https://github.com/balbalbal-tech/xinWuLin/blob/92be13e769e07106667810811f86e6b6205363c5/qa/new-ordinary-growth-through48/README.md)支持同一普通角色至48；旧 wire1 与历史入派窗口仍限12，升13前须有已验证的入派账本。现有有限经验来源不足以达到11级，所以48不是当前玩法可达等级；不授经验、不自动改Route、不开放39/42。旧v1收据及来源身份保留，v2容器迁移有独立前缀兼容。Lua桥只编译、链接并静态核符号，未执行回调或真实存档迁移。
- **装备与物品也有独立增量。** [头饰来源差距](../../source-gap-headgear-defense/README.md)所述12/4仍只是原字段证据；已发布的有限头饰采用明确NEW的+5攻击输入，不宣称减伤或原公式等价。合法制作绷带已能被普通行囊接纳，并可按[精确制作收据进入既有仓库](../../ORDINARY-BANDAGE-STORAGE.md)；不代表治疗已实现。仓库只核新增revision时序，未实际运行Store或原生存取。
- **仍须保持身份域隔离。** 普通角色现有35/36学习账本、Route0成长和上述任务链不能借用Mobile的39/42试点权限。原302、教师路线门与39→42学习条件继续按下文及既有专题分别核对。未发布的后继日志和其他候选不计入本节完成范围。

---

## 原版入口在哪里

原任务表第257行名为“加入流派-少林武宗”，ID302，玄慈接取、玄苦交付；奖励761确实调用 `SetPlayerRoute(4)`，不是根据“武宗/武僧”名称猜ID。玄苦技能脚本第98–102行则先要求Faction1/Route4才显示学习入口。它是转职后的教师门，不是授予Route4的实现。[原任务行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/gtask/gtask_main.txt#L257) · [Route4奖励](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/gtask/gtask_prize.txt#L654) · [玄苦](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E4%B8%AD%E5%8E%9F%E4%B8%80%E5%8C%BA/%E5%B0%91%E6%9E%97/npc/%E7%8E%84%E8%8B%A6.lua#L98-L102)。

已存在的 [DetachedShaolinQuest](../../DetachedShaolinQuest/README.md) 完整保存283、293–303的有限任务规则，勿重写这套planner。本次仅复核会影响实现的边界：

- 283：`(等级条件347 OR 完成282条件302) AND 条件822 AND Sex1 AND 3359<=20`；347是转生数×100+等级≥10。822调用CheckPlayerRoute分支，不能当“Route必须1”。完成283的奖励是500EXP、`SetPlayerFaction(1)`，未在该奖励串显式写Route4。
- 293接在283之后，非292。294–300的条件1是前一任务完成，不是常量true。八次接受293–300使3360从0累计至8；302接受条件是已完成300且3360==8，接受再加1。302完成条件字段为空，交付时不能重新要求8。3格/50余重是接受与交付的预检，不是费用。
- 302的奖励顺序为261、981、761、793、794、782、851：飞鱼手完整参数、统计、Route4、技能33、技能34、ResetProperty、师门推荐信。不能只改Route而省略其余owner，也不能凭空赠39或42。302这组表条件/奖励中没有另加等级48、180000经验或铜钱扣费；那些是独立的42学习条件，详见已有42专题。
- 原 `FinishGTask` 先处理完成状态再调用奖励；`tGtPrize:command` 执行字符串，没有展示原生操作成功的事务回执。此处可证调用和顺序，不能据此声称原版原子提交、失败回滚或DB已经持久化。

`TB_FACTION_ROUTE[1]=1`只是原表映射。现有选定资料未提供同版本 `SetPlayerFaction`、`SetPlayerRoute`、`ResetProperty` 的原生函数及保存调用链，故283执行后原生Route实际值保持未知，不能把原表1或NEW的0当成已证原版后态。现有PlayerBaseBlock仅读取Route字节，亦非setter/DB写者。原全局任务脚本包含204和按目标NPC名分派；它与玄苦教师main的引擎调度优先级仍未闭合，不能把教师Route4门错误套到302交付上。

## 当前真实角色已经走到哪里

**已有真实283事务，不应再称入门身份只能QA构造。** 当前 [Transaction.cs](https://github.com/balbalbal-tech/xinWuLin/blob/1e366703b6a5400902528e3dd58743ba9c85c749/server-business/Online/Quest283Transactions/Transaction.cs#L119-L175) 从完整OnlineState私有副本形成任务、500EXP、Sect1、v3历史凭据，经全Store校验、owner/preimage复核、整体保存，再原位发布；Route仍0。第213行明确未调用旧v2 StageShaolinProfile。

其NEW入口要求真实普通男性261–282完成链，允许实际等级1–12，保存真实成长/潜能历史，不用等级10替代282收据。Host已有选中连接、generation、双revision、位置revision、session/epoch、Ready、停止、忙碌和接触检查：map100野叟接受，204/Away/Fight1玄慈完成。默认开关仍关闭；[既有v3报告](../../quest283-host-registration-v3-20261009/REPORT.md) 是历史专项证据，本轮不新增运行或当前完整玩家验收。

**下一段293也已有真实Store只读计划。** [Quest293FlowPlan.cs](https://github.com/balbalbal-tech/xinWuLin/blob/1e366703b6a5400902528e3dd58743ba9c85c749/server-business/Online/Quest293Planning/Quest293FlowPlan.cs#L60-L136) 校验实际283完成收据、generation/revision、Sect1/Route0、任务槽、3360、库存和未完成活动，预览接取3360+1及完成20EXP。无需另造“完成283=true”输入或再建helper。但它既不是任务事务，也不是生产Host可直接调用的服务：

1. 第163–171行遇聚合保存callback非空即拒绝；需要受真实Host门保护的adapter，不能清空callback或绕过未发布快照检查。
2. 第38–45行列明缺真实293收据/Store验证、两阶段接触、整体写入/冷恢复和玄明来源；完成预览假设中间无状态变化，不得直接回写。
3. [Quest283 Models第127–147行](https://github.com/balbalbal-tech/xinWuLin/blob/1e366703b6a5400902528e3dd58743ba9c85c749/server-business/Online/Quest283Transactions/Models.cs#L127-L147) 的经验尾链只接成长成本、兔子死亡和283完成。真正293的20EXP必须加入可校验事件，不能仅改余额或删除旧尾链校验。
4. 当前OrdinaryProgression和283校验器都仍要求Route0及已赚潜能；302的Route4、技能33/34、属性重置需要新版本兼容域和完整资源/分配账本，不能直接修改字段后继续冒用旧policy。

本次核到的ActiveSkills Route4写者 `PrepareIsolatedQaCore` 明确仅限fresh `qa35_` 测试身份，直接写Sect1/Route4/等级12并预学34/35。它没有完成293–302链，技能集合也不是302的33/34；不能作为玩家转职或学习授权。这是该入口的准确范围，不是声称所有仓库Route写者均已穷尽。

## 最小可实施顺序

1. 继续使用真实已完成283的普通角色和现293来源/计划，先实现版本化293接受、交付两次事务：保存接取收据；交付时重新读取当前已保存接受态，校验玄明接触，再发20EXP。保留3360、四组槽、其他完成位、真实成长及返程revision预留。先补whole-save owner adapter、经验事件和冷读验证，再接菜单/网络，不复用完成预览充当授权。
2. 此后按原293–300链推进。297/298的实际物品消费、299外装包是不可省略的后续依赖；到302前集中闭合飞鱼手、推荐信、技能33/34、Route历史与ResetProperty的具体owner。只有任务位或一个教师菜单均不足以授予Route4。
3. 原setter/ResetProperty没有精确原生证据的部分继续标unknown；若实现NEW原子规则，应版本化并明确与原版区别，不伪称已还原原生持久化语义。
4. 当前MobileBootstrap第231–242行显式拒绝Quest283/FactionTravel/ShaolinNavigation组合。普通角色前置链不是当前Mobile练习profile的无条件迁移通道；维持旧MobileEligible和施放权限，另行设计审查owner/profile兼容。此处不扩张39只读学习显示的权限，也不授权42。

下一验证应是“同一真实283后态接293→到玄明→交付→冷读”，并覆盖保存失败、丢回包重放、换owner、移动/切图、尾链交错和返程预留。它是未来验证目标，不是已跑结果；后续302仍不能据此宣称玩家转职完成。

## 对旧文档只做两项必要纠偏

- DetachedShaolinQuest旧生产阻碍第3项的v2/等级10–12方案仍保留作历史，但不代表当前283入口；当前是上述真实v3，接续点在293。
- Quest293Planning旧README“六文件逐字节固定hash检查”不能当作当前loader行为。当前SourceCatalog第49–76行将SourceDigest保留为历史目录身份，实际文件摘要另列，Load检查选定表行，没有逐文件与固定hash作相等比较。本次研究独立对原字节计算Git blob及SHA256，未靠VerifiedFileCount或SourceDigest属性名证明来源真实性。这里不改变现行资源策略。

其余详细任务链、42学习条件和历史716/342等组件结果沿用旧文档，不复制，也不升级为当前玩家验收。
