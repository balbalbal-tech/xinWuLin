# 技能实际覆盖速查

**结论：还不能说“所有技能都能用，动作特效都齐了”。** 当前是分能力开关的有限技能链；菜单12也不包含所有技能。旧 legacy 的116个显示项、子技能借用的 family 图标，都不代表116个可施放根技能。

快照：2026-10-18 21:07 UTC，已发表第177批，main `3057894aa46fb0b3deb2268420e0b569da68a5de`（含菜单24）；耐打菜单25属**已本地验收114、待对应提交推送**。后续发表不反写本快照。表中“已接”指明确生产通路；“部分”表示有限适配，绝不等于完整原版平衡或原Unity粒子一致。

## 目前 mobile 六技及两刀

菜单只列便于选用的代表项；学习/装备、MP与目标门仍须满足，旧档不会自动新增能力。GS ID与显示ID是两套编号。

| 名称：GS → 显示ID | 当前入口 / 必要cap | 动作 | 声音 | 命中特效及其它视觉缺口 | 伤害 | 子链范围 |
|---|---|---|---|---|---|---|
| 罗汉拳：35 → 11069 | 8、12；双人14–16；自身收尾17/18；CombatPractice | 已接原3011动作 | 已接原lhq打击声 | 已接原Hit网格/层；有限Godot兼容 | 已接L1试验伤害，NEW时钟 | 177/178规则已接；当前L1概率域有限，不等于所有等级招式 |
| 迦叶腿：36 → 11070 | 8、12；双人15/16；收尾18；CombatSecond | 已接原3010动作 | 已接原jyt打击声 | 已接原Hit网格/层；有限兼容 | 已接L1试验伤害，NEW时钟 | 179/180规则已接；当前L1域有限 |
| 伏虎气功：46 → 11046 | 6–8、12；双人16；收尾18；CombatFuhu（相应Timing/Stop） | 已接原2001及阶段/读条 | 已接原bwqC打击声 | **缺：Hit的Shape19/null Sprite语义未闭**；无替代粒子 | 已接主根试验伤害，仍NEW结算适配 | 当前仅46；195/196未开放为完整子链 |
| 韦陀拳：38 → 11072 | 2、4、8、12等；CombatWeituo | 已接原3008动作 | 已接原wtq打击声 | **部分**：Ready与Hit已接；Go别名未闭，粒子随机/容量为NEW兼容 | 已接有界missile碰撞/伤害账 | 38→182已接；183未准入 |
| 文殊出云腿：39 → 11073 | **无现成编号预设**；须专用CombatWenshu＋Practice并真实学习 | 已接原3007动作 | 已接原wscyt打击声 | **部分**：原Hit网格/时序已接；粒子调度为NEW兼容 | 已接有界missile碰撞/伤害账 | 39→184已接；185未纳当前实际阶段 |
| 大须弥掌：41 → 11075 | 4、12；CombatDaxumi；韦陀结束后NEW4秒一次窗口 | 已接原3014动作 | 已接dxmzA施放声、lhq打击声 | Ready/Hit原为空；**Go Shape19未接** | 已接单阶段有界碰撞/伤害账 | 当前单根41；4秒窗口是NEW测试规则 |
| 屠魔刀法：2359 → 1038 | 22 BladeActionDemo；23 BladeRootCombat；24 BladeRootField | 已接原1005动作与193/194/195/197 | 已接原zmdf | **原Ready/Go/Hit/missile均空**，不是缺件；战斗模式有真实伤害数字/存活hurt/死亡 | 22明确无伤害；23/24为NEW单主根实伤，可miss | **未接子链**，不冒完整原机制 |
| 无怖刀法：2360 → 11027 | 同上，K须显式选择；真戒刀资格由服务端确认 | 已接原skill_sl_01动作与四阶段 | 已接原zmdf | **缺：原sfx_ks_hit中Shape19/null未闭**；23/24只接真实数字/hurt/死亡，不借旧fallback冒原Hit | 22无伤害；23/24为NEW单主根实伤，可miss | **未接2364／Missile620／扇区子链** |

- 两刀与六技使用不同独立档/能力，不能把22的动作演示当23的伤害，也不能把菜单12理解成“所有技能”。两刀实际MP1来自服务器；23单目标，24是最多29条真实known目标目录，并非29同时施法或完整AI。
- **菜单25（本地已验、此快照未推）**只复用上述两刀，增加服务器确认的NEW单无赖 `144×10=1440` 耐打策略；不增加新技能/特效/子链，也不改23/24怪血。首轮Host133、客户端consumer36、Godot0/0、原UI73、配置89/菜单212分别有自然终态证据。
- 空手普通攻击是另一个入口（11或12、原显示11001），须真实武器槽空；它不等于全武器普攻已开放。20/21的女琴/笛/灵枝目前是换装与移动，不能据此算新增战斗技能。

## 历史斩魔／燃木不能混入上述可玩清单

| 历史项 | 已恢复表现 | 仍缺／当前入口边界 |
|---|---|---|
| 斩魔刀法：GS24 → 11036 | 原act_j2动作（男/女源映射）、zmdf、Ready手部Xft效果已有旧实现 | Go/Hit键的确切映射未闭；当前mobile六技/两刀目录**没有24**。旧CombatTest的本地代理/666ms回调不能当新协议真实176；也不是屠魔1038。 |
| 燃木刀法：GS27 → 11037 | 原skill_sl_1009男动作、Ready手部效果已有旧实现 | 原Go/Hit及Channel sound为空；missile/rmdf未接。当前mobile目录**没有27**，没有因显示图标或旧演示而获得战斗准入。 |

**实机边界：** 本页只读生产源、菜单和保存的有限自动化证据，没有重新运行SDK，也没有新增Windows玩家端画面/听音验收。“原音频/节点已接”不宣称本轮已人工听到或逐像素看到；资源必须按已发布路径实际恢复。最终视觉效果仍以用户当前版本实机结果核对。

### 核对来源（项目相对路径）
- ID与六技资格：`client/Business/CombatTestSkillIconCatalog.cs`、`MobileCombatShortcutBook.cs`、`BusinessMain.MobileCombat.cs`；`client/Networking/MobileBootstrap/MobileBootstrapClient.CombatPractice.cs`。
- 当前入口：已封113的 `scripts/Start-MobileTestMenu.ps1`、各preset及 `MobileCombinedCombatPreset.ps1`；新25另据已验114。
- 动作/声/特效：`client/Business/AdventureView.MobileCombatVisual.cs`；`client/SkillVisual/`下对应SourceData、Mobile*Visuals、Tumo/Wubu/Ranmu/Zhanmo profile；两刀伤害反馈为 `AdventureView.MobileBladeRootCombat.cs`。
- 伤害/子链：`server-business/Online/ActiveSkills/PlayableSkillRegistry.cs`、`FuhuSource.cs`、`WeituoSource.cs`、`BladeRootCombatDefinitions.cs`；`Online/MobilePracticeMissileSource.cs`。完整文件SHA与官方快照另保只读证据，不作为新生产改动。
