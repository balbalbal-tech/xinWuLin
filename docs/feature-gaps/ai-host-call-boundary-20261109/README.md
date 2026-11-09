# 固定710af630：原AI组件与实际Host调用的首个缺口

本轮只读固定技能分支提交 `710af630ef354a3cf90cfd9ee37242e4e6072072`，不把工作目录或其他分支组件当作该提交运行结果。原58b392与Table5后筛选来源沿用FEATURE-GAPS FG-AITICK、208、209，不重复取证或新增原版语义。

## 已有，但不等于Host已接入

- `server/GS/WalkStep/NewNativeTable5PairWorld.cs:23–35` 提供两个显式有限pair工厂。其 `:204–213` 确实调用 `EvaluateAcquisitionPostfilter` 并在合格后应用F20/EFC/F00/F24四项来源写入；这不是“只有纯布尔筛选”。代码中的历史返回说明也不能单独当作所有后续partial文件均无实现的证据。
- 全部受Git跟踪的C#源码中，这两个工厂除声明外的显式符号引用均位于tests。`server-business` 没有这些工厂、`EvaluateAcquisitionPostfilter`、`Recovered_Ef8DetachedBinding` 的显式引用。结论限定此固定提交和显式源码调用，不以文本扫描否定反射或未来动态加载。
- 因此第一个确切接入缺口在实际Host会话构造处，不是在筛选结果后再补一次伤害：Host尚没有以当前认证会话建立该有限pair及其原AI上下文的显式调用边。

## 实际Host已有另一条NEW链

`server-business/Online/New_ConfiguredWorldHost.cs:179–183` 先由已选保存配置决定mapScoped/field模式，`:222` 的CreateCombat在该条件成立时建立 `NewConfiguredMapScopedFieldCombatSession`，`:731–740` 对当前field调用TickRuntime并仅发送真实contact.After。这里是条件路径，不宣称默认启动总会进入mapScoped。

该session的TickRuntime（`:141–168`）调用 `ai.Tick`、`TryIssueStrike`；无playerHealth则生成cue，有health则走显式windup/impact或TryContact。控制器的Clock（`:294–306`）是TimeProvider经过毫秒，StrikeEligible使用NEW冷却，不是58b392原uint帧调度。`NewMapScopedFieldSkillDispatch` 消费当前permit后生成展示cue；`NewFieldMonsterSkillCue` 明确OriginalExecutionRecovered=false且不是HP/MP回执。可选 `NewMapScopedPlayerHealthAuthority.cs:36–54` 通过healthPolicy的MapOwnedDamage写会话health状态；这不证明原技能level、执行器或原伤害公式接通。

## 可实施最小下一步与冻结边界

建议技能路线先做无写入的**模式/调用合同回归**：固定当前Host分支选择与两条链的分离，验证cue不得被当作原施法或HP收据，拒绝把NEW毫秒冷却解释成原帧间隔。可以作为现有组件测试的小扩展，但本轮未编写/运行该测试。

若目标是实际原AI接入，下一个必需产物是显式Host适配设计：认证owner、原NPC/Player池、生命周期、帧源、坐标/模板身份的来源清单和拒绝策略，确认全部已支持后才讨论构造调用。不能直接把有限pair测试工厂挂到普通地图，不能把postfilter通过换成NEW StrikePermit，也不能为闭合这条边启用冻结701、旧被拒追击/回位或跨来源身份推定。现有证据尚不支持一个安全的原技能实际伤害接入小补丁。

`verify.py` 记录固定源码摘要及显式引用分类；只是静态闭合核查，不是构建、Host运行或端到端验收。
