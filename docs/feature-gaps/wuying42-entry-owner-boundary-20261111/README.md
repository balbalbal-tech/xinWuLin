# 无影脚42：真实玩家入口与最小接线依赖

基线：`xinWuLin@031072598611092e3f40d5339e8a6569fe071e36`；原GS：`5988037fa7f800370581c30c23d3b12a37655a9c`。本次只做静态源码对照，不运行Lua、SDK、Host或客户端。前一专题已核42的教师、技能表、五份Lua与等级效果；这里专查现有入口、学会身份、气值和目标。

## 结论：已有可点击入口，缺的是兼容的玩家身份契约

**当前不是“没有按钮或三击实现”。** 客户端已有K技能面板、1–6槽、网络187请求、Host受理、气值借记和三次效果提交源码。真正阻断原42学习接入的是：当前施放owner要求角色**1级、无门派路线、经验0、铜钱0、已学列表为空**；三击算术还独立要求同一有限角色域。原教师要求的48级/Route4角色不能直接塞进这条链。

因此不能通过“给按钮加已学判定”“删掉Eligible中的限制”或“再写一套三击”完成原玩家移植。最小工作应先确定新的玩家授权域，复用已有传输、目标和效果部件，同时保留旧有限模式的约束。

证据文件 [evidence.json](evidence.json) 保存25份完整来源的字节身份、48段精确行号。文中的“已接”仅指源码调用，不代表本次已运行或玩家已验。

## 1. 已有入口确实通向施放，不是仅有图标

1. [启动参数](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/client/Networking/MobileBootstrap/MobileBladeRootCombatLaunchOptions.cs#L3-L25) 有显式 `--mobile-blade-root-combat` 隔离模式，并要求相应移动世界、跨图装备和路径选项。服务端 [40–54行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileTumoDemo.cs#L40-L54) 同样限制入口域与互斥能力。它不是 configured schema14 普攻准备的默认入口。
2. [键盘入口](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/client/Business/BusinessMain.MobileTumoKeyboardInput.cs#L6-L29) 处理K和1–6。面板打开时数字键选择编辑槽；正常可施放状态下快捷键调用当前槽动作。修饰键、文本输入和失焦不当作战斗指令。
3. [客户端主逻辑235–260行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/client/Business/BusinessMain.MobileTumoDemo.cs#L235-L260) 从服务器确认的Definitions绑定本地槽，检查当前选择目标、可用状态，再调 `TryCastBladeRootCombat` 等对应入口。这里绑定的是已确认目录，不是原玩家已学账本。
4. [网络发送96–138行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/client/Networking/MobileBootstrap/MobileBootstrapClient.TumoDemo.cs#L96-L138) 再核装备、资源、CD、目标、idle和服务器状态，构造显示ID、serial、目标、位置、方向及speed epoch请求。发送本身不预测扣气/扣MP、不写学会状态、不自动产生伤害。
5. [Host分发555行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileBootstrap.cs#L553-L559) 将187送入 `HandleMobileTumoCast`。该方法从服务器定义解析技能，再检查实际owner、目标、装备、资源和距离后调用Store提案。现有42/L1效果owner在这一支，不能再按“仅离线公式”归档。

[MobileRootSkillHotbar](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/client/Business/MobileRootSkillHotbar.cs#L3-L37) 明确是本地输入偏好。磁盘上的11076绑定、面板显示、Definitions里有42，都不是“这个玩家已学会42”的证据。

## 2. 学会身份的硬冲突

[MobileTumoDemoPolicy.Eligible 125–138行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessStore.MobileTumoDemo.cs#L125-L138) 同时要求：

- `p.Sect=0`、`p.Route=0`、`p.Experience=0`；
- `a.Level=1`、`a.Potential=0`、`a.Skills.Count=0`、`a.Economy.Cash=0`；
- 不存在该角色的 `ActiveSkills` 或 `CombatSkills` owner，并排除若干成长、旅行和任务状态。

Host `TumoOwner` 调这个谓词，Store `StageAccept` 和补气也再次调用。它不只是UI限制。往普通已学列表写42、把角色升到48级或转为少林武僧，会直接使这个有限owner失效。

更深一层，[WuyingThreeImpactCombatArithmetic 33–42行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/ActiveSkills/WuyingThreeImpactCombatArithmetic.cs#L33-L42) 仍单独要求PlayerLevel1、PlayerRoute0、特定装备实例域和固定属性。**只放宽Eligible仍会在效果阶段拒绝；更不能把真实48级角色伪装成1级输入。**

目录也不是可随意过滤的已学清单。[MatchesCatalogVersion](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/shared/MobileSkillCostDomains.cs#L74-L82) 经v45归一化进入 [完整数量与固定顺序校验](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/shared/MobileBladeRootAdmissionShapes.cs#L35-L49)。直接从现Definitions删掉“未学42”，会破坏当前协议目录形状。需要另立学会/解锁可用性投影，或版本化新的目录契约。

## 3. 原教师哪些门槛实际在Lua中执行

原 [玄苦脚本73–102行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E4%B8%AD%E5%8E%9F%E4%B8%80%E5%8C%BA/%E5%B0%91%E6%9E%97/npc/%E7%8E%84%E8%8B%A6.lua#L73-L102) 定义42学习条目及Faction1/Route4入口；[门派菜单640–648行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/task/faction/faction_head.lua#L640-L648) 路线检查后调 `AllowLearnSkill()`。

同版 [技能树helper](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/%E6%8A%80%E8%83%BD%E6%A0%91%E6%93%8D%E4%BD%9C.lua#L1-L129) 的实际边界为：

- 未学时检查39至少6级；已学时 `Calfroskill` 直接返回通过。
- 玩家等级、经验、铜钱检查有活动代码。若引擎把未学等级返回0，首次学习对应48级、180000经验、90000铜钱。
- 教师第4列1000被用于提示文本，**GetReputation条件被注释，yeslearn没有声望扣除**。不能把提示当实际Lua门槛；也不据此排除尚未核的引擎检查。
- `learnskill` 在确认界面前检查等级上限9；`yeslearn`重新调用 `canlearnskill`，其后按 `ModifyExp → Pay → LearnSkill/LevelUpSkill` 顺序调用。不要把界面前检查当成这个执行函数自行重复了全部边界。
- `AllowLearnSkill`到选择42的引擎回调、真实学会列表格式、底层借记/学习效果及回滚仍未知。仅靠这些Lua不能声明一个原子学习事务已恢复。

原教师学习要求、NEW有限目录可用、客户端本地绑定是三个不同事实，必须分别记录。

## 4. 气值已有单一权威写入者，不要二次扣费

现气值在 `MobileTumoCasts[id].Gas/GasRevision` 中，是独立的**NEW持久测试资源**，不是角色MP/AP，也不是从原气值恢复器证明出的实时属性。

- [新角色创建24–42行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessStore.Adventure.cs#L24-L42) 在相应世界创建Gas10、Revision1。
- [ConfiguredSkillResourceCost](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/ActiveSkills/ConfiguredSkillResourceCost.cs#L4-L30) 把成本与服务器技能表行、source/display/level及当前配置身份核对；客户端不能自报金额。固定基线的 [默认配置233–251行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/config/runtime-skill-costs.json#L233-L251) 明确42/L1为gas3、来源字段cost_gas_point，与原表对应；这是配置字节核验，不是Host已装载证明。
- [StageAccept 403–445行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessStore.MobileTumoDemo.cs#L403-L445) 在同一个私有提案中检查余气，生成GasBefore/GasAfter/GasCost，减气并增GasRevision，与cast receipt、cast序号及角色revision一起保存。扣费发生在受理，不在每个impact再扣一次。
- [Host重放198–202行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileTumoDemo.cs#L184-L239) 和Store同操作分支在新扣费前返回已有结果；冲突payload拒绝。[StageEnd 451–470行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessStore.MobileTumoDemo.cs#L451-L470) 改结束状态，不返还气值。这是明确NEW规则，不冒称原取消退款结论。
- [补气61–93行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessStore.MobileBladeGasSupply.cs#L61-L93) 是另一个显式操作，检查同owner、revision、非pending及历史时间，再写补到10的独立收据。不能当成原自然回气。

接线时应复用这一费用提案边界，或为新的真实玩家气owner明确定义替代边界；不得同时从旧Gas、MP/AP或新的副本再扣一次。

## 5. 作用目标不是“当前UI选中谁就打谁”

[受理209–233行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileTumoDemo.cs#L204-L239) 重查同地图、当前可见对象、创建身份、生命、装备和位置。此有限模式使用地图8及允许的目标域，位置容差和1.2范围属于NEW规则，不等同原表UseRange96。

受理后持有目标对象、creation、session epoch、cast serial/sequence及装备身份。[每次impact 29–72行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileBladeRootCombat.cs#L29-L72) 验证下一ordinal、同一目标、当前health lease、施法者owner、movement serial、装备和距离。鼠标后来改选对象，不能把剩余两击转给新对象；同UID重生也不能继承旧击。

[提交与HP发布84–111行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileBladeRootCombat.cs#L84-L111) 是先提交伤害结果，再用health proof更新实际HP；出现不一致进入恢复。客户端 [impact witness 23–62行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/client/Networking/MobileBootstrap/MobileBootstrapClient.BladeRootCombat.cs#L23-L62) 把伤害包与已受理root和ordinal核对，未把UI动画或HP变化直接当效果授权。

费用/收据也使用 [whole-save提交479–500行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessStore.MobileTumoDemo.cs#L479-L500) 与 [captured owner复核39–81行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileManualGrowth.cs#L39-L81)。写入已尝试或尚未发布的失败会锁定恢复，不能解释为“肯定没发生”而自动补扣、退款或重新施放。

## 6. 可执行的最小移植建议

**近期最小候选是版本化的NEW玩家解锁入口，不是原玄苦学习完成。** 保留当前1级/Route0有限角色和已有三击计算域，用独立的服务端解锁收据授权42/L1；不要把它写成普通原版学习成功。若目标明确要按原教师48级/Route4学习，则需要另一个真实玩家属性、学习和资源owner域，不能通过删除旧约束达到。

实施依赖按顺序：

1. **新的授权记录与profile。** 为角色/代次记录42/L1、授权来源、版本和操作身份；新版本才识别该字段。旧无解锁概念的存档不能靠字段缺失被自动视为学会。是否采用NEW获取方式必须在玩法差异中直说。
2. **目录与可用性分离。** 保持现完整Definitions形状，增加明确的已解锁可用性投影，或建立新版本目录；本地槽只保存选择。UI禁用未解锁42不是服务端授权检查的替代。
3. **服务端接入点。** 在新的profile中，Host解析真实definition及owner后、任何新受理提案前验证授权；Store `StageAccept` 对同一角色/代次/授权revision再验一次。已受理同操作重放仍返回原收据，不因后续可用性变化重新收费或重放效果。
4. **复用费用和效果。** 对仍满足有限角色域的NEW解锁profile，沿用现Gas→cast receipt提交、下一ordinal调度、目标health lease和实际HP发布，不新建第二套三击或费用副本。原48级输入不满足时，另做有证据的角色投影域，而不是截成1级数据。
5. **定义授权变化的边界。** 未受理请求使用最新授权；已受理root沿自己的收据和目标继续或按明确新规则终止，不能因换槽自动换目标、重扣气或“补三击”。取消/死亡/切图及未知提交结果继续分别处理。

建议先完成这一个有限目标，再讨论升级2..9、原子弹55、190/191分支及原施放时钟。当前已有实现无需再造，真正新工作是安全地给它一个玩家授权入口。

## 7. 验收清单与证据停止点

以下是待执行的验收要求，**本专题未运行这些测试**：

- 未解锁的UI按钮、篡改187直发、旧代次授权均不能受理；本地保存的11076绑定不能授予技能。
- 一次有效解锁后正常受理只扣气3一次；相同操作重放、重复包、迟到确认不重扣；不足气拒绝后无新receipt。
- 取消后的气值按NEW不退规则保持，显式补气有单独收据；原退款与自然回气保持未知。
- 新旧profile/目录版本分开，旧存档和旧有限算术不被静默放宽；删除或过滤Definitions必须按新协议处理。
- 目标死亡、同UID换creation、移动、切图、装备变更均不能让旧root作用于新目标；写入后未发布失败不自动重试。
- 组件检查、真实Host接线、真实客户端收发和玩家完整流程分别验收，不能用纯参数或摘录检查替代。

本专题仅把源码中的实际入口和最小依赖闭合到可审查的建议，没有新增代码、学会记录、资源借记、运行验收或发布；旧冻结包不改。
