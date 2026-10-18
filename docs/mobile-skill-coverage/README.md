# 技能实际覆盖速查

**当前可用的是分能力的六技与四刀，还不能说“所有技能都能用、动作特效都齐”。** 菜单12不包含所有技能；legacy 116个显示项和子技能借用的 family 图标不等于116个可施放根技能。

当前已发表快照：**2026-10-18 22:27 UTC，第185批 / 本地121**，main `daf8abdbd83d42d50b038d7d9769e73b7fab58be`。本页更新当前结论；旧第179批文档的21:07快照仍保留在Git历史，不能再据旧表判断斩魔/燃木尚未接入。下表“已接”只指明确的有限生产通路，不表示完整原版机制、原Unity粒子一致或已做Windows人工画面/听音验收。

## 四刀：菜单22与23–25不要选混

- **22 / BladeActionDemo：** 原目录2，仅屠魔、无怖；动作与实际耗蓝演示，**无伤害**，原独立档保持。
- **23 / BladeRootCombat：** 目录5四刀，NEW单主根试验战斗，单个无赖目标。
- **24 / BladeRootField：** 同四刀，服务器最多29条真实known目标；手动选目标，非29并发压测或完整AI。
- **25 / BladeRootEndurance：** 同四刀，仅单个无赖的服务器确认NEW `144×10=1440` 耐打策略；不改23/24怪血。

23–25须各自独立的 **catalog5新档**；启动器默认目录已带 `-catalog5`。旧目录档保留、不会迁移，须对应原版本读取。每次只开一个客户端：I装备本档真戒刀，经原门户到府西8，K显式选技能，手动选当前活目标后按1；选中本身不攻击。MP、当前目标生命及资格均来自服务器。

| 名称：GS → 显示ID | L1耗蓝 | 已接动作 / 声音 | Ready / Go / Hit及子链边界 |
|---|---|---|---|
| 屠魔刀法：2359 → 1038 | 1 | 原skill_sl_1005动作；原zmdf | **原Ready/Go/Hit/missile均空**，不是缺件；未接子链 |
| 无怖刀法：2360 → 11027 | 1 | 原skill_sl_01动作；原zmdf | **原sfx_ks_hit的Shape19/null未闭**；未接2364／Missile620／扇区子链 |
| 斩魔刀法：24 → 11036 | 2 | 原act_j2_m1动作；原zmdf | 已接手部Ready刀光1000ms；**Go/Hit键确切映射未闭**，未接子链；不是屠魔1038 |
| 燃木刀法：27 → 11037 | 5 | 原skill_sl_1009_m1动作；**原Channel声音为空** | 已接手部Ready1033ms；**原Go/Hit为空**；rmdf只属未接missile，不补造声音或命中特效 |

耗蓝表列当前服务器L1配置，实际界面仍读服务器descriptor，不按图标或客户端静态表猜数。22的两项不因上表四行而扩成四项。

**真实伤害边界：** 23–25四刀都只接NEW单主根实伤，可未命中；真实176数字/存活hurt/死亡与原命中粒子分开。沿现NEW基础属性、命中与防御规则和有限调度，未恢复完整原版平衡、子技能链、missile或范围攻击。斩魔/燃木不再只有legacy本地演示；当前新通路依服务器实际187/188、193/194/195/197及伤害账，旧666ms代理回调不作为实伤证明。

## 六技：独立能力与学习门保持

菜单列代表入口，不表示同一项同时含六技。GS与显示ID是两套编号；**36是迦叶腿，38是韦陀拳**。

| 名称：GS → 显示ID | 当前入口 / 必要cap | 动作 | 声音 | 命中特效及其它视觉缺口 | 伤害 | 子链范围 |
|---|---|---|---|---|---|---|
| 罗汉拳：35 → 11069 | 8、12；双人14–16；自身收尾17/18；CombatPractice | 已接原3011动作 | 已接原lhq打击声 | 已接原Hit网格/层；有限Godot兼容 | 已接L1试验伤害，NEW时钟 | 177/178规则已接；当前L1概率域有限，不等于所有等级招式 |
| 迦叶腿：36 → 11070 | 8、12；双人15/16；收尾18；CombatSecond | 已接原3010动作 | 已接原jyt打击声 | 已接原Hit网格/层；有限兼容 | 已接L1试验伤害，NEW时钟 | 179/180规则已接；当前L1域有限 |
| 伏虎气功：46 → 11046 | 6–8、12；双人16；收尾18；CombatFuhu（相应Timing/Stop） | 已接原2001及阶段/读条 | 已接原bwqC打击声 | **缺：Hit的Shape19/null Sprite语义未闭**；无替代粒子 | 已接主根试验伤害，仍NEW结算适配 | 当前仅46；195/196未开放为完整子链 |
| 韦陀拳：38 → 11072 | 2、4、8、12等；CombatWeituo | 已接原3008动作 | 已接原wtq打击声 | **部分**：Ready与Hit已接；Go别名未闭，粒子随机/容量为NEW兼容 | 已接有界missile碰撞/伤害账 | 38→182已接；183未准入 |
| 文殊出云腿：39 → 11073 | **无现成编号预设**；须专用CombatWenshu＋Practice并真实学习 | 已接原3007动作 | 已接原wscyt打击声 | **部分**：原Hit网格/时序已接；粒子调度为NEW兼容 | 已接有界missile碰撞/伤害账 | 39→184已接；185未纳当前实际阶段 |
| 大须弥掌：41 → 11075 | 4、12；CombatDaxumi；韦陀结束后NEW4秒一次窗口 | 已接原3014动作 | 已接dxmzA施放声、lhq打击声 | Ready/Hit原为空；**Go Shape19未接** | 已接单阶段有界碰撞/伤害账 | 当前单根41；4秒窗口是NEW测试规则 |

- 六技与四刀是不同档/能力；23–25不授予六技，菜单12也不含文殊。文殊有代码通路但无现成编号预设，不能直接当菜单内已开放项。
- 空手普通攻击另用11或12、原显示11001，须真实武器槽空；不代表全武器普攻已开放。20/21女琴/笛/灵枝为换装与移动，不算新增战斗技能。

## 实测范围与来源

本次仅更新文档，不重跑SDK。燃木批实际Host158、consumer25、Godot0/0、原actor32、K节点111、PS93/菜单240均自然成功；它们分别证明协议/账、消费、编译、有限原资源节点、UI与配置，**不是Windows玩家端人工画面或听音验收**。六技沿此前各批实证，未借燃木测试宣称全矩阵重测。原资源须按发布路径实际恢复；“已接”不等于所有材质、随机粒子、声音混音与原版逐像素一致。

- 当前入口/成本/目录：`scripts/Start-MobileTestMenu.ps1`、23–25各preset；`shared/MobileBladeActionProtocol.cs`、`MobileBladeRootCombatProtocol.cs`（目录5）、Field/Endurance契约。
- 六技ID/通路：`client/Business/MobileCombatShortcutBook.cs`、`CombatTestSkillIconCatalog.cs`、`BusinessMain.MobileCombat.cs`及`client/SkillVisual/`对应原SourceData/Mobile*Visuals。
- 四刀：`server-business/Online/ActiveSkills/BladeRootCombatDefinitions.cs`、各主根算术；`client/SkillVisual/Tumo/TumoDemoReceiptPresentation.cs`。详细边界见[斩魔](../mobile-zhanmo-root/SOURCE_BOUNDARY.md)、[燃木](../mobile-ranmu-root/SOURCE_BOUNDARY.md)、[燃木实际验收](../mobile-ranmu-root/UI.md)。
