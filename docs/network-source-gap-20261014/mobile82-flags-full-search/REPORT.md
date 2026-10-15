# Creature 82 flags：固定全仓有限核查

结论：六个 opaque 槽的原服含义/初值仍未恢复；全仓源码核查支持评估一个**明确 NEW、版本化、受控 ordinary profile 的保留字段策略**，无需永远 missing-provider 空壳。该策略不是原 GS 默认还原，也不改变82格式或同步时机。本次只读，未实现、未SDK、未Git。

## 1. 搜索范围与停止条件

固定 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。非截断 recursive tree 共2024 regular blobs、2022 C#、7,140,802 B。初始提交21页GET重建1991个完整patch，33个缺失/不完整项按精确blob补读。所有2024项逐文件验证Git blob SHA与大小，路径无绝对路径、`..`或symlink；工作缓存只在workspace。非原源码发布包。

全量身份索引SHA256 `7a4dd69e8c1ec9cfd44c458f3e43de299a50fe86fc7f00b3450fd768759aa3e1`。全树缓存/远端原始响应/2024路径索引仅本地审计，不进入最小交付清单。

全2022 C#检索六常量、全部属性API、底层数组、创建/增量接收、属性通知订阅与反射入口。184行匹配属性API（含声明、UI同名方法，不是184个业务调用）；六槽直接业务访问为0。代码搜索API连已知ObjectDef常量都返回空，未把其空结果当证据。停止条件为全树blob闭合、所有非literal属性入口与Creature相关通知链读完；不扩展到原服务端反编译或未知资产热更。

## 2. 六槽逐项结果

| 槽 | 定义位置 ObjectDef.cs | 固定仓库业务解释/赋值 |
|---|---|---|
| I32[0] OBJECT_FIELD_FLAGS |42|仅枚举定义；未找到专用getter/setter、mask或初始化常量|
| I32[3] UNIT_FIELD_FLAGS |73|同上；不是OBJECT_TYPE_FLAG.TYPE_UNIT_FLAG=35|
| I64[0] OBJECT64_FIELD_FLAGS |157|仅枚举定义；未找到专用语义|
| I64[1] LOBJ64_FIELD_FLAGS |163|同上|
| I64[2] UNIT64_FIELD_FLAGS |187|同上|
| I64[20] CREATURE64_FIELD_FLAGS |237|同上；不能复制32位Creature mask到此|

`ObjectProperty.cs:9–19` 两数组private；全树仅此文件引用数组名。`:78–90`接收缓冲初始化默认0，`:156–166`完整读取25 I32/24 I64覆盖每槽，**不是服务端默认0依据**。`:270–273` SetObjectType只改独立m_objType；类型标记1059不能写入I32[0]。

## 3. generic / indirect路径及可见行为风险

- `ObjectProperty.cs:169–198`：mask32/64和单槽32/64均可按线上的索引写入上述槽。mask更新每槽调用BoardCastAttrDataChanged；64通知为1000+索引，单槽路径没有此广播。保留它们为原始值存储契约，不能声称这些槽“不会被接收”。
- `GameSessionHandler.cs:978–1010`：84写32组之后还会ResetIcon、发REFRESH_PK_MODE，不论改的是哪个槽。因此“无值解释”不等于“收更新绝无UI副作用”。85/86/87走相应generic读取。
- Creature订阅：`CreatureController.cs:67`→`UnitController.cs:206–212`只专门处理aura13；`UnitIcon2D.cs:863–875`只处理HP1003/1004与aura13。未发现六槽值决定Creature模型/血条/动作/交互的分支。82创建读取本身没有逐槽广播。
- 非literal属性入口全部分类：ObjectProperty自身通用方法；Player.cs:39,178的S64CURRENCY；角色UI/SpellDetail的F64POTENTIAL；三类UI的同名无参SetFlag与ObjectProperty无关。ObjectDef.cs:408–421映射potential为15+type、currency为26+type。正常已声明潜能0..4与货币1..47不落六槽；generic函数没有全域索引约束，不能声称任意错误枚举/反射参数也安全。
- 全树反射/SendMessage搜索112行。`MainBehaviour.cs:29–51`及HotfixBehaviour派生为生命周期函数绑定；`PropertyReference.cs:10–13,253–254`目标为Unity Component；`EventDelegate.cs:38–43,304–329`为Unity对象/组件回调；`CutSceneManager.cs:300–309`复制Component字段；`JsonDataSaveTool.cs:16–20,73–77`只序列化名字含_save的字段/属性；`Utils.cs:266–275`通用clone只搬字段，不解释slot值。未发现指向六槽/private数组的固定仓库反射绑定。ObjectProperty不是Unity Component。
- 以上是固定仓库源码可见路径，不是完整原游戏动态调用证明。外部assembly、未提供的序列化资产/热更数据、任意外部调用公共Get/Set仍不能从这份源码排除。不声称原客户端“仅存储转发”：未发现对象属性82出站serializer，generic通知是实际存在的副作用。

缺失的原始证据精确为：对应mobile服务端Object/Unit/Creature属性构造与初始化策略、完整82数组序列化来源以及flags更新生产者。PC GS native属性编号/布局不能直接补作mobile槽语义。

## 4. 新找到可恢复的Creature I32[22]命名契约

`CREATURE_FLAG.cs:1–8` 独立枚举：GOSSIP_DIALOGUE=1、PROMPT_DIALOGUE=2、FOLLOW_DIALOGUE=4、TALK_PAUSE=8、FOLLOW_MASTER_HOSTILE=256。

直接数值消费者互证：CreatureController.cs:226–234 测bit2后发送164+CreatureGUID；PlayerController.cs:2209–2220测低两bit任一决定靠近NPC；Creature.cs:92–95测256决定follow-master-hostile。枚举4/8名称已知，但全仓无对应直接消费者，不编造具体动作实现。m_nFlag仅Creature.cs:11声明，无读写，不能当canonical backing。

前研究把I32[22]整体列U过于保守：这五个命名位可作NEW显式能力mask的已知域。枚举无NONE成员；NEW“无这些能力=0”可由真实实例状态定义，不能称找到原服默认0。未定义位仍未知。

## 5. 可用链的最小 NEW 计划（暂不代码）

1. 建版本化ordinary Creature profile，接已发布ordinary registry/adapter；保留旧bootstrap全零tuple限制。使用已证24849→1116配置与实际canonical HP/MaxHP、运动/死亡/能力状态，按原槽编码。
2. 六opaque槽在该profile中定义为**NEW ReservedOpaqueSixV1=0**，显式存于实例初始化记录/策略版本；不称“原无buff/无战斗”，不把未知位赋语义，不在serializer临时填洞。任何导入原状态的非零opaque值须留痕并拒绝进入此受控profile或明确升级策略，不能静默擦除。普通decoder仍保留原raw数据能力。该受控profile不主动生成这六槽的84/85属性更新，避免将未知字段的generic刷新也冒充已恢复同步契约。
3. 该决定的理由是全源码未见这六值的业务解释，且当前受控Godot ordinary显示链可验证；剩余风险是缺失的原服务端语义/外部热更。它是可调整临时适配规则，不是跨版本完全兼容保证。
4. 验收重点为实际canonical实例多次状态变更→82读取新状态→ordinary registry/adapter→HP/model/运动可见结果；创建/83重建保持identity；未知profile/未知mask拒绝；opaque不在发送时凭空生成。可作六槽不同哨兵值的接收保真与显示差分测试，证明受控实现的显示无依赖，但不能把该测试当原Unity运行证明。
5. 继续保留原82布局、原45/42/82时序支持域，不增加ACK/epoch；不将Native Third映AP、不将FakeServer900作正式prototype。无需实现永远缺provider的空壳。

## 6. 最小交付

REPORT.md、KEY_SOURCE_PINS.json、SEARCH_RESULTS.json、scan.py。原始远端响应与全源码缓存留本地供独审复核，不发2024源码/路径附件。SEARCH_RESULTS保留六定义命中、零直接目标访问、所有非literal入口，KEY_SOURCE_PINS包含结论所引关键文件身份。
