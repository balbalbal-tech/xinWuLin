# 无影脚42：真实学习记录与版本化可用性投影

**静态调查与设计，尚无新代码或协议实现。** 固定当前 `xinWuLin@96b9530b3bf570ac36ca8633861d7a095a0eaad1`，server-business树 `9a949d5d597983305585f713a191555c29e87b7e`。本专题不重复既有187、快捷槽或三击接线报告；新增的是可供下一实现使用的真实学习/保存接口，以及不能混用的角色技能身份。18份生产源码逐Git blob与SHA256核验，原教师条件沿用既有冻结原字节证据，见 [evidence.json](evidence.json)。未执行Lua、SDK、Host或玩家流程。

## 1. 当前可用学习接口的真实范围

### 生活技能字典不是战斗技能账本

[NpcLearningService12–34行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/ModernLua/NpcLearningService.cs#L12-L34)的 `LearningActor.Skills` 是 `Dictionary<int,LifeSkill>`。这个名字不能拿来保存原战斗42或读取前置39。当前该NPC服务的学习调用只允许genre0/id3，创建技能3/L1/max79；[CheckSkillRequest525行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/ModernLua/NpcLearningService.cs#L525-L525)明确拒绝其他ID。原42学习不能通过向此字典插入42完成。

### 已有真实玩家的35与39学习，不是空helper

[MobilePracticeHost39–51行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessServer.MobileCombatPractice.cs#L39-L51)要求已协商能力、当前玩家owner、生命/移动合法和实际等级2。其Store [RequireOwner73–80行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessStore.MobilePracticeSkill.cs#L73-L80)再核角色代次、Potential3、真实升2收据、Cost10和成长policy。

可直接复用的真实调用链：

1. `HandleMobilePracticeLesson` 的Learn分支核当前可学习状态、lesson ID、generation、movement session、actor/player revision和当前NPC token。[210–249行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessServer.MobileCombatPractice.cs#L210-L249)。
2. `CaptureMobilePracticeContactValidator` 捕获当前PlayerConnection、世界/registry、NPC创建身份、位置和60秒接触；在保存持有阶段再次核查，不能用一个远程可复制的“教师ID”代替真实接触。
3. `CommitMobilePractice` 克隆当前OnlineState，调用stage并验证私有提案；再通过 `CommitMobileManualGrowth` 和 `CommitMobileGrowth` 写完整状态、发布、完成publication。[Host96–128行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessServer.MobileCombatPractice.cs#L96-L128)、[实际owner发布围栏39–81行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessServer.MobileManualGrowth.cs#L39-L81)。写入后结果不确定时进入恢复，不能称未发生而重学。
4. `StageMobilePracticeLearn` 授予NEW练习35/L1；`StageMobilePracticeWenshuLearn` 在已有练习owner中授予NEW练习39/L1，保存角色/代次、操作ID、接触、源和profile身份、之前的学习/施放前缀及其hash。[39 writer42–69行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessStore.MobilePracticeWenshuLearning.cs#L42-L69)。
5. `PutMobilePractice` 同时推进player、actor和metric revision，把学习记录放进 `MobileMetricRecords[id].PracticeSkill`。`MobileMetricStorePolicy.Validate` 调真实学习收据验证；不是只把“已学”显示在UI。

当前[OwnsRoot白名单](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessStore.MobilePracticeSecondLearning.cs#L28-L35)覆盖35/36/46/39/38/41，**没有42**。Store StageMobilePracticeRoot在扣费前核OwnsRoot。现有39 writer强制SkillLevel1，未提供39升到6的通用升级接口。

### 两个其他接口不能冒充42的授予器

- 普通非Mobile学习分支只提供35与第二课36，生成自己的真实lesson/ActiveSkills记录；42会被lesson ID门拒绝。[OrdinaryCombat82–91、103–106行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessServer.OrdinaryCombat.cs#L82-L106)。
- `CombatSkillService.Command(LearnOrUpgrade)` 虽名字通用，构造只接受隔离QA模式，Command明确只允许1228。[28–32、99–130行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/CombatSkills/CombatSkillService.cs#L99-L130)。它不是42可调用的通用学习引擎。

这些是所查生产入口和闭合白名单的结论，不是对全仓库所有历史脚本作不存在证明。

## 2. 原42条件与现owner之间仍缺什么

原 `gs@5988037fa7f800370581c30c23d3b12a37655a9c` 的玄苦42条目与技能树helper已有精确原字节身份：教师blob `bb9a06191ce2131ccdeaadbd0004fd435ca76f04`，helper `f29dd8887093ed360db3112f39abd7e5b8ec1c94`。沿用原[73–79、98–102行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E4%B8%AD%E5%8E%9F%E4%B8%80%E5%8C%BA/%E5%B0%91%E6%9E%97/npc/%E7%8E%84%E8%8B%A6.lua#L73-L102)：Faction1/Route4入口，未学42时前置39至少6；若未学GetSkillLevel返回0，首次对应48级、180000经验、90000铜钱。1000只出现在提示所用数据，声望判断被注释，yeslearn没有扣声望。不得新增1000声望门或把其当费用。

当前真实MobilePractice成长域恰好相反：[GrowthPolicy31–68行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessStore.MobileGrowthPolicy.cs#L31-L68)要求学后等级2、Potential3、经验0、现金0、Sect0/Route0。39/L1练习收据不等于39/L6原技能前置，也不证明原HaveLearnedSkill/GetSkillLevel账本。

普通少林成长流程确有 `Sect=1` 的持久写入，但其profile仍要求Route0。搜到的 `Sect=1; Route=4; Level=12` 直接赋值来自[PrepareIsolatedQaCore145–167行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/ActiveSkills/ActiveSkillService.Persistence.cs#L145-L167)，只接收特定新建QA账号，并预授34/35。不能拿它当真实玩家转职或授技入口。

因此还缺：兼容48级/Route4的真实成长owner、39升级账本及有效等级来源、42学习writer及原执行回调，以及对应经验/现金借记与学习结果的保存语义。原yeslearn的ModifyExp→Pay→LearnSkill顺序，不证明整个操作原子或失败退款；本专题不硬补这些未知。

## 3. 最小可实施版本：真实收据驱动的只读可用性

推荐先实现 **NEW-real-owner-skill-availability-v1**，明确选择真实MobilePractice owner，而不是给现42目录补一个永远返回true的解锁helper。它的第一增量应能从实际新角色、实际已学39收据与重连恢复结果产出状态，**不授予42、不收费、不改原条件、不新增施放授权**。

### 放在实际Host数据出口，不另建第二份“已学”保存

入口选 `MobilePracticeView` 所持当前Peer/PlayerConnection及规范actor、AdventurePlayer、MobileMetric。先完成相同owner和save稳定性核查，再从已验证的PracticeSkill收据生成不可变投影。持久事实只有原收据；投影可重建，不把bool写成新的权威数据库。

必须把两个概念拆开：

- **持久拥有状态**：已验证WenshuLearning即NEW练习39/L1，绑定角色/代次/原收据。不存在该profile中的42收据应标记 `NotGrantedInProfile`，不能推导原存档全局“从未学过42”。
- **当前会话可用性**：所需能力已协商、owner/life/地图/资源/冷却等条件满足才可进行对应既有动作。当前[MobilePracticeView148行](https://github.com/balbalbal-tech/xinWuLin/blob/96b9530b3bf570ac36ca8633861d7a095a0eaad1/server-business/Online/BusinessServer.MobileCombatPractice.cs#L138-L165)会按peer能力筛选Learned显示；新投影不能因重连后未协商39就说持久学习已丢失，应保留“已学39/L1，当前会话不支持施放”。

建议投影范围：版本、owner profile、角色/代次、session epoch、actor/player/metric revision、已验证学习摘要、协商版本。每个技能分别给source ID、该profile内等级、拥有状态、证据摘要、definition是否存在、学习/施放领域是否受支持、canLearnNow/canCastNow及原因码。四种拥有状态为GrantedInProfile、NotGrantedInProfile、UnsupportedProfile、EvidenceUnavailable。

内部真实lease、对象引用和生命周期检查保持服务器内部；不把地址或对象引用放进消息。客户端携带的revision或digest只能作关联与过期检查，不能授予技能。新增协商版本的确切wire方案另审，本专题未分配opcode或改协议。

### 42在本增量中的诚实结果

在当前练习owner上：42为NotGrantedInProfile，learningRouteSupported=false、castDomainSupported=false、canLearnNow=false、canCastNow=false。原因包括“没有42学习writer/收据”“现39只有L1”“当前owner为2级/Route0”“既有42算术仍是1级限定域”。不能只给“声望不足1000”，也不能凭Definitions里有11076就显示已学。

旧MobileTumo有限模式及其目录、Eligible和三击保持原样。新投影不接管旧模式的既有许可，也不偷偷把所有旧存档加入新profile。对未识别profile或写入结果不确定的状态，返回UnsupportedProfile/EvidenceUnavailable，不能默认解锁。

这一步能完成真实owner与持久学习身份的接线，**不等于42已经可玩**。若目标要求立刻可施放42，还必须单独定义学习规则与兼容的属性/气owner。可复用已有目标寿命、费用提交、逐击和Unknown处理，但不能把真实2级或48级伪装成1级送入现算术，也不能再造一套三击绕过身份问题。

## 4. 后续writer的前置契约与验收层级

真正42学习writer应在新明确profile中具备：当前角色/代次；真实教师接触或已确认的NEW获取来源；前置技能账本；等级、经验、现金的规范owner；操作唯一身份；原源与新policy版本；完整私有提案、保存和publication围栏；可回放验证的学习收据。首次学习与升级必须分开。未明确取得这些依据之前，不提供可执行授予入口。

后续施放受理应引用确切学习证据/版本，Host与Store各自重核；投影只服务展示和路由，不代替授权。复用单一气借记者和既有三击，已受理root的重放、目标创建身份与Unknown不因学习UI刷新而重新发奖或重扣费。

待执行检查应从真实状态起步：先投影新角色未学；再经当前真实NPC接触和whole-save学习39并投影L1；冷恢复后重建；未协商39能力时仍保留持久已学事实；42仍明确不支持。再核旧代次、旧revision、失效session、保存未发布、伪造LifeSkill42和本地hotbar均不能改变授权。纯组件、真实Host收发、完整客户端和玩家操作分别验收，不把手工组装LearningActor或单测helper当真正学习完成。
