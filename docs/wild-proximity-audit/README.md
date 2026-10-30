# 普通野怪 AI 基线与来源边界

基线为 Host `6d996d90…`，其普通分支不是靠近自动敌对：只有真实玩家 Attack 获 Committed、正伤害、目标仍存活且满足 source movement/combat eligibility 时，才进入瞬态 retaliators。追击与反击只遍历该表。未受击的邻近观察不能反推原版 AI 不存在，只能验证当前普通分支的限定行为。

普通现有规则明确是 NEW：200ms 追击 tick、速度2、停距1.2、home leash12；native逐步解析/LOS；反击首延1s、冷却1s、伤害25、实际距离1.5。当前路径绕行上限64拐点/48长度，1s重算；死亡、连接/map/life/generation等边界退休瞬态目标。受击者 HP 与怪物 pose 继续走原同根持久权威，不借 presentation 造伤害。

`JoinCombat`、`Undead`、`KeepDirection`、`StaticBody`、`RunSpeed`只能证明当前源移动/反击资格，不证明原版主动敌对。map3 木桩与动物也有重叠 Race 字段，不能以 Race 或 camp0 推断 faction。

已保留的独立 Field proactive 仅 map93/proto2009/model4343，源码注明 worlddb `isSensePlayer=true / senseRadius6 / combatRadius12`，但其启动/profile与普通入口隔离。map3/proto1183 无赖的 sense 字段在已保留来源中未知。其 Unity 显示技能11971→level record11989、effect1832、act274等是展示关系，不证明原AI选择、原技能级别或伤害；同名GS模板701未恢复 mobileTemplateId 关联，不直接接1183。

父任务批准的本轮试验覆盖早期2/4目标提案：**显式NEW、默认关闭，仅map3/proto1183/model4058原40实例，6m检测+nativeLOS/home6m，每500ms且现有retaliators为空时最多获得1目标**。不限制/替换手动多怪反击，不改原spawn、伤害、范围、leash、技能、协议、schema或默认启动；不新增游荡。原source未知不能被当作false，也不能把本试验说成原版恢复。实现/测试另包记录。

BASELINE_AUDIT.json是实现前只读快照；其中早期待对齐2/4提案保留历史，已被上述max1且空表规则取代。来源与C#/JSON哈希均列在该文件，不依赖执行原GS/Lua/APK。
