# 奔雷剑诀131：真实generic单技能场

GS131奔雷剑诀在全新隔离存档完成一次真实原控件施放。六阶段通过，2026-10-11 23:55:56.237452 UTC自然释放。游戏316项与独立只读121项分别计数，组件纯504另列。

实际Saved默认剑0/2/14219，装备转换none。槽0绑定131、目标白兔；一次真实地面Down→Move→同序号Saved停点，一次原HUD Down，产生7条CombatTest回执＋1条Move。Cast零基索引5、返城6，四次库存快照revision [5,5,6,7]。注册和建角等会话行为另计。

- 实际Damage50，白兔50→0，MP70→69、Stamina100→99，玩家HP3000保持。
- 39条输入观测完整保留；只有一次HUD按下和一次cast，无追加请求。
- 49件库存守恒、原剑未换，三种药各990、Uses0。
- 正常返城和登出，Client/Host自然exit0；原九buffer、停机保存与3对Client/14对Host身份前后核验通过。

131没有对应专属原图。本次从技能页到HUD始终绑定自身131，图标采用明确generic和文字标记，source显式null图键被严格规范为空字符串。七项真实显示策略检查全部通过；originalControlAndIconBound=false，originalControlBound=true，originalIconDisplayBound=true。generic来自原菜单技能图标，不借其他技能专属图，也不把显示成功写成原图恢复。

原GS条件：Faction13/Route14、MaxLevel8、本次level1、WeaponLimit4/type2、UseRange600→当前6.0、HorseLimit1、CastInCity0、CastInLeftKey1、UseAR0；SpecialStateLimit原空串保留。Sub255、原弹道、多段、打断/施放间隔和专属动作FX没有恢复。当前NEW仍为单impact代理；未测最大射程边界、像素或听觉。本场实际命中，没有为覆盖Miss另补施放。

本场与前置三根1030/2410/2411使用相同实际Client DLL/PDB/MVID与普通Host产物，独立manifest及不同保存文件。另行只读跨场消费再次核两份九buffer、前后metadata、准确前驱和至少30秒间隔；结果见TWO_BATCH_AGGREGATE.json。两场各自708和316项，保持原运行结果，不拼成一次场景检查数。

本包只增加131的真实覆盖，前置32项快照保留。累计33个历史实际ID包含有限集合之外35/36；有限31个ID全部已有跨producer、跨场历史实际观测。来源1245、当前136代理、有限31能力和历史33覆盖是不同口径，不能由learn-all或准入替代逐技能真实施放。

机器摘要另见RESULT.json、CAST_AND_DURABLE_EVIDENCE.json、IDENTITIES.json、BOUNDARIES.json。代码及两manifest随三根正式包发布，本包只含脱敏文档，不重复源码，不含私有存档、日志和运行账户/角色/操作标识。
