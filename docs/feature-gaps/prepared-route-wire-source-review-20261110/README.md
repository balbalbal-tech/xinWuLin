# Prepared route 编号候选与原技能同步来源

2026-11-10静态时点；不修改共享协议、不保留编号、不运行网络。与已冻结17文件文档包分离。

## NEW 编号实查

network-declarations.json记录42个shared/New*.cs文件、100条ushort字面量声明的确切路径/行/SHA（含协商复用）。另检索shared、Online、client/Business及tests/tools当前C#和协议资料，并核0xf65f/0xf660与相邻简单加法：未见63071/63072作为消息编号使用。全docs唯一63071/63074命中是历史pointer-result的`t`时间戳，不是opcode。因此63071 request / 63072 reply可作为本次候选，实施前仍需协调器串行分配及复核其他worker新改动；不是全仓任意表达式的形式化常量求值证明。

普通范围：63000–24世界/名单/1201/战斗/1203；63028–33 All31/升级；63037–42 NPC状态/各Field AI协商版本/生命；63043–48普通对白/家族/击杀；63051–70背包、朝向、普通生命、姿态、移动、目录、1206、警告、装备、日志、停止。中间未见声明的旧空洞不建议占用，以免历史保留语义不明。

独立profile另用63128–48及63150–56：多装备、combined、GS只读、rebind登录/会话/map/guide/taskchannel/movement/unified/level。现63154在New_RebindNpcCandidates.Ready和New_RebindLevel.Request有既有复用，不能作为可用号。63039/40、63041/42也有显式模式版本复用，不应据重复就当空闲。

普通NewConfiguredWorldJoinRequest/Result当前没有PreparedStrikeMode。已有CombatMode/GuideMode/ManualLevelMode、FieldAi及policy、PlayerHealth、GenericTalk与binding、NpcStatus、OrdinaryWarning/Motion、InventoryRead、TrainingEquipment、RecordedQuestLog等准入字段，字段/行另列。新槽需独立明确请求/回显和实际服务端开关，不能用InventoryRead或训练装备协商代替技能许可；目录63059/60也不是技能请求。Prepared session创建必须在真实目录授权、完整Roster ACK后，map/session/life退休；本审计不改变路由。原187、旧Business2140–2144及63028普攻都不得复用为新准备协议。

## 原技能学习与槽同步的更强证据

original-skill-sync-pins.json固定原jian2Code@28a9d045的GameSession/GameSessionHandler/Hero；原字节SHA与Git blob现场吻合。

- Hero:223请求SendGetAllSpellInfo；GameSession:598–606发RPC421，回调LoadAllSpellLearnInfos后发SpellInfoRefresh。比仅看到UI字典更明确：已学清单从服务器响应消费，不是静态SpellStudy自动授予。原响应结构/服务端学习写入此处未重建。
- GameSessionHandler:3807–3811独立HandleSyncAllSpellSlots→LoadAllSpellEquipInfos，注册行4500为185。槽同步与学习RPC分离；本地UserChangeSpell事件不是持久化成功回执，不能用改slot代替学会。
- 同源3949–3973的冷却198/删除199（注册4510–4511）先匹配Hero.Guid，再读类别/键和SpellCooldownInfo入CoolDownMgr。不能将别的角色或旧owner冷却应用到当前角色。
- GameSession:574–589原施法187先FlushAllPathFrags，再写技能/序号/目标/特效位置/SpeedSync/角色真实位置方向；189中断带spellInstGuid。仅提供原消费顺序依据，不授权NEW直接发送原包或假设GS规则已恢复。

下一Host/UI小链应明确“训练能力协商、只读slot状态、准备/终态回执、普通伤害对账”各自owner。若未来恢复原学习与快捷栏，应分别保存学习资格/等级和槽配置，不能把NEW固定槽冒充原完整技能书。
