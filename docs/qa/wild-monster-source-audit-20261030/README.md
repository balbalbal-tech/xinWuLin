# Map1／Map3 野外怪AI：来源与现行NEW边界

只读保留JSON／C#，不运行原GS、Lua或旧二进制，不重试held Related，不改刷怪位置与数量。

最窄候选是 **map3／prototype1183 无赖／model4058，共40个原实例**。map3共164怪；1184流氓47可后续但本次不扩大。map1共218怪：1087天阴死卫210，其余8个原型各1且sourceUndead=true，排除这些boss。Race2同时出现在无赖、兔子和木桩，不是人形或敌对判定。

保留canonical1183记录有templateLevel9、camp0、walk0.5/run1；它的spawn28732是旧map8用途，不能拿来改map3位置。map3只用registry40行的完整来源身份。反应能力源1183为JoinCombat、非Undead、非KeepDirection、非StaticBody、RunSpeed1；木桩KeepDirection=true/StaticBody=true/RunSpeed0，不应被扩成主动敌对。

当前所读1183投影未含isSensePlayer／senseRadius／combatRadius：**未知，不是false，也不是true**。已知2009的6／12主动感知证据只属于另一个Field/map93配置，不能借给1183。因此pilot的发现距离、敌对与目标选择必须明确NEW opt-in临时规则，不能声称恢复原版AI。

Field已保留1183显示关系11971→11989→effect1832，act与raw时序0／500／500／0、range1.5、rawCD500、MP0、NpcPuGong1路径；originalSkillLevel仍null。它不是普通入口实际技能所有权、有效冷却或伤害依据。现行普通反击25伤害、首延迟1000ms／冷却1000ms／距离1.5、追击tick200ms／速度2／停距1.2／leash12全部是明确NEW。

另有GS文本“无赖”“流氓”raw技能槽701／等级2／几率100，以及701主表NPC近外功攻击字段；但mobileTemplateId=null，不能跨命名空间接到Unity1183。SourceMonsterSkillCallerConfiguration自身标RuntimeEnabled=false、EffectiveRangeAvailable=false，raw UseRange96／BurstTime17不可当当前米／毫秒。

客户端最小支持建议：继续现有权威pose/motion/life显示，不创造新skill RPC、伤害预测或“原版技能已用”标签。实际Main只读记录首次玩家攻击前的服务器发现→追击→伤害证据，验证Source实例不变与墙／距离／生命／换图边界；生产动作由server窄policy控制。
