# 剩余原界面资源与实际入口审计

日期：2026-10-03（UTC）。只读审计目标工作树与 `../source/jianxia2`，仅新增本文；没有改 C#、转换器、原资产，没有构建、Godot/GUI、网络或发布操作。

工程固定来源标识为 `10997606fbcb870f23762487239e6a5fa9f7db72`。源资料目录没有可用 Git 元数据；本次以实际文件 SHA-256、Unity YAML GameObject 数和控件原名核验，不把来源标识当作重新完成的 Git 校验。源路径以该资料根目录为基准，目标路径以当前工程为基准。

## 0. 下一轮真实战斗优先索引

### 复活原控件：AvatarReviveForm（9 GameObjects）

- 源 `Assets/Resources/AvatarReviveForm.prefab`，SHA-256 `30149653f7e6b0d6de473a5cbe32b2a91b64e936789a74c74fecd28b0aa07fd9`
- 完整路径 `AvatarReviveForm/$noCost_Btn`（GameObject 段 L839）；`$hint` L398、`$cost_Btn` L513。**原 noCost 按钮 Label 是“拒绝”（L1067），cost 按钮为“接受”（L741）**。源分流/窗消费者缺失，不能凭 noCost 名称就断言“免费营地复活”是原行为；如承载目标 Op.Revive，应明确是已有新宿主合同适配
- 原字体 `Assets/Font/UTM CAFETA_44.ttf`，字节 SHA-256 `04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8`；原 atlas 为 UI_BG / UI_BG_2 / UI_Button，精灵为 bg_0038 / bg_NPCduiHuaKuang_Da / Button_0045。本次名称核验没有发现此窗的缺失 sprite

### LegacyMainWindow 的 BaseSkill1–5 原层级

源 `Assets/Resources/MainWindow.prefab` 的 SHA-256 为 `4041f656a7e2ddebf4ce15f2860f949f1eb9db0ee0fcc1650c998d12707709a4`。下列都是源原名完整路径，`BootomRight` 与问号不得纠正。位置是源 localPosition 的 x/y，不是自行设计的屏幕布局；所有祖先 Transform 仍须保留。

| 完整源路径 | GameObject 段 | 原 local x/y |
|---|---:|---|
| MainWindow/BootomRight/$btnMenuTweener/Group1/$itemQuickUseForm?/$equipSkillGrid?/BaseSkill1 | L77597 | -84, -31 |
| MainWindow/BootomRight/$btnMenuTweener/Group1/$itemQuickUseForm?/$equipSkillGrid?/BaseSkill2 | L79158 | 74, -30 |
| MainWindow/BootomRight/$btnMenuTweener/Group1/$itemQuickUseForm?/$equipSkillGrid?/BaseSkill3 | L80816 | 84, 128 |
| MainWindow/BootomRight/$btnMenuTweener/Group1/$itemQuickUseForm?/$equipSkillGrid?/BaseSkill4 | L82430 | 185, 251 |
| MainWindow/BootomRight/$btnMenuTweener/Group1/$itemQuickUseForm?/$equipSkillGrid?/BaseSkill5 | L84044 | 345, 272 |

同级还存在 BaseSkill0（L76411）与 BaseSkillT1–4，不能把它们默认为五个普通技能槽或无依据分配原 skillId。此表只证明原资源位置和节点身份。

### UnitIcon2D / BattleTipForm 原字体、图集

| 资源 | 原依赖 | SHA-256 / 说明 |
|---|---|---|
| UnitIcon2D（74 节点） | Assets/Font/UTM CAFETA_57.ttf | 04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8 |
| UnitIcon2D | Assets/Resources/UI_BG.prefab | a9da0a61c543dbcec2d5f5ce18a46b47f0e5aa26d13c47b334e10c498142d8fe |
| UnitIcon2D | Assets/Resources/UI_Icon.prefab | 7f95d1f759b0e062701d734cc6097a71dea6c70ce4ee082144aa335708e6dcd6 |
| UnitIcon2D | Assets/Texture2D/UI_BG.png | 9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec |
| UnitIcon2D | Assets/Texture2D/UI_Icon.png | 0329f7e3ca3e45a7586e6105ede2308e1d1627cad6df9e97ae6bad7db72c26aa |
| BattleTipForm（4 节点） | Assets/Font/UTM CAFETA_121.ttf | 04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8 |
| BattleTipForm | 无 mAtlas 引用 | 仅字体标签，不应添加任意飘字图集 |

UnitIcon2D 精确已引用 sprite：UI_BG 的 bg_0033/bg_0038/bg_0048；UI_Icon 的 bangHuiIcon/blue_qiHai-001/chengHao/icon_0005/icon_0027/icon_0097。另一个 task 精灵 icon_task_mrwc 缺 atlas 引用，不能补猜。UI_BG 的过期材质引用恢复已有 `client/assets/ui/source/manifest.json` 全部 216 sprite 元数据一致的证据；纹理已按源字节保留，但这不等于 UnitIcon2D 已运行。

技能状态补记：原 3903 节点资源及 `GameUi.SourceSkills.cs/OpenSourceSkills` 候选绑定就绪，独立 probe 尚待验收，尚未接正式 OpenSkills。普通列表使用服务器条目、保留原 12 树位置、学习禁用；本审计不将其算作已经上线或替换完成。

## 1. 优先结论

1. **仍可达的手工 UI**：Notebook 的地图、技能、社交/好友/队伍/交易、商店/锻造，以及断线弹窗。技能由并行 slice 接管，本报告记录的是接线前快照
2. **入口缺口，不是活跃旧窗口**：设置/帮助仅保留原控件与待恢复提示；聊天接收已显示，输入/频道未绑定；复活按钮藏在不可见状态容器中
3. **native 覆盖层缺口**：名字牌/Torus 圈/HP 差值飘字/战利品标签都已限制为 demo，不能将这些说成仍在 native 显示的替代物
4. **副本不要回退**：demo 已经由原 QuestListForm → TaskForm 保留 Enter/Claim/Leave，native 副本宿主仍未恢复

源 `Assets/Scripts/Assembly-CSharp/UI/Framework/FormManager.cs:103–121` 只加载 `UI/Forms/`；该资源目录仅有 UGUI LoginForm、LoadingForm、MainWindow。下表其他窗为保留 NGUI 资源上的适配，不能宣称被原启动链加载。源 `Assets/**/*.cs` 没有找到这些窗的对应类实现：GameSettingForm、HelpGuideFrom、ChatPanel、FriendsForm、TeamForm、TradingForm、NpcStoreForm、ForgeForm、WorldMapWindow、UnitIcon2D、UnitIcon2DManager、BattleTipForm、MessageBox、WaitingBox、RelifeForm。prefab 存在不等于业务消费者存在。

## 2. 实际入口清单

| 领域 | 目标调用链与现状 | 恢复时的边界 |
|---|---|---|
| 地图 | `GameUi.Source.cs:45` `$WorldMapBtn`、`Main.cs:333` M、demo `DialogueTravel`、Notebook `Tab_maps` → `OpenTravel/RenderMaps` | `GameUi.Views.cs:64–92` 的 1140×740 `JianghuNotebook` / 手工地图卡片仍可达；须覆盖全部入口 |
| 技能 | `$skillFormBtn`、K、Notebook `Tab_skills` → `RenderSkills`（审计时） | 已导出 LegacySkillForm 3903 节点与 LegacyMainWindow 1085 节点。不仅要改 OpenSkills，Notebook 页签还直接调用 RenderSection；并行 slice 完成后重新核对 |
| 社交 | `$Friend`、O、点其他玩家（`Main.cs:349`）、Notebook `Tab_social` → `OpenSocial` | `GameUi.Social.cs:20,56+` 手工好友/队伍/交易三页都可达；行囊 `$tradeBtn` 直接选择 trade 子页 |
| 商店/锻造 | 行囊 `$glodBtn`、demo NPC `DialogueShop/DialogueForge`、Notebook shop/craft 页签 | `GameUi.Progression.cs` 的 RenderShop/RenderCrafting 活跃；native NPC 服务在 `GameUi.SourceQuests.cs:69` 禁用，不能把 demo shop/forge 角色判断当作原服务语义 |
| 断线 | `Main.cs:107` → `GameUi.Disconnected` | `GameUi.cs:105–110` 在 world 且 canResume 时建立 480×260 手工面板与重连/返回登录按钮 |
| 设置/帮助 | 原 HUD 保留 `$Setting/$Setting1/$HelpGuideBtn` | 未明确 BindSource，落入 `BuildSourceWorld` 尾部“原界面入口待恢复”回调；没有活跃手工设置/帮助窗口 |
| 聊天 | `$chatLabel` 显示世界消息；Enter → FocusChat | `BuildSourceWorld` 将 `_chatInput/_chatChannel` 置 null，之后无赋值；SendChat 无绑定。好友私聊/队聊按钮可点击但无法恢复输入或频道选择 |
| 复活 | `UpdateWorld` 设置 `_revive.Visible` | `_revive` 是 `ServerUiState(Visible=false)` 下的隐藏 Button，没有请求绑定；旧 QA 方法存在不证明交互可用 |
| 副本 | `GameUi.SourceQuests.cs:134–160` 的 demo DungeonTask → OpenSourceDungeonTask | 原 TaskForm 上已绑定 Enter/Claim/Leave；旧 RenderQuests → RenderDungeonCard 没有当前分派入口，是死 UI 路径。native 不展示 demo 行 |
| 世界覆盖层 | ActorView.Initialize / Main.ShowDamage / Main.UpdateLoot | `ActorView.cs:52+` 名字牌/Torus 只在非 native 建立；`Main.cs:301` native 不做 HP 差值飘字，`:232` native 不调用战利品标签 |

`RenderInventory/RenderQuests` 留在文件中不代表仍被交付：OpenNotebook / RenderSection 的 inventory/quests 分支已走原资源面板。角色模型预览、未支持原服务等是其他已恢复窗内部的功能缺口，不另算为手工窗口。

## 3. 建议的小片与依赖

### P1：复活、连接、聊天

- **复活**：RelifeForm 有 default/relife 与 costRevive/cost/noCost 两组，AvatarReviveForm 有 cost/noCost。源 `Character/PlayerController.cs:1440–1459` 注释记录 SpecialReviveCost、物品与 map type 14 的分流，实际窗消费者缺失。目标 `Op.Revive` 是新宿主规则；没有费用/物品合同不能启用原付费原地复活。native 在未启用 UnityCombat 时由 `server/UnityRuntime.cs:106` fail closed
- **连接**：MessageBox 13 节点、MessageButton 3 节点、WaitingBox 7 节点、WaitDoForm 9 节点均存在。MessageBox 的 `node` 没有原两按钮布局消费者；`Core/MessageManager.cs:31–98` 仅注释 ONE_BTN/TWO_BTN 参数，WaitingBox 也没有重连按钮。`Network/GameSession.cs:1958–2018` 断线/重登大段被注释。它们是原组件适配候选，不能声称已证明目标双按钮重连流程的原版布局
- **聊天**：完整聊天子树在已导出的 `Resources/MainWindow.prefab`，不是独立 ChatForm。包含 ChatPanel、ordinaryChatInput、btn_send_msg、world/duiwu/siliao、channelSwitchView、WhisperTageView。源 UGUI `MainWindow.cs:129,148,321–324` 明确 ChatPanel/ShowChat 未移植。先适配已有 Op.ChatSend / SocialOp.ChatSend 的 world/party/private；不要凭旧控件名称启用国家/帮会/公告/付费频道。重复 `$chatLabel/$name` 必须按子树限定查找
- **验证**：死亡/重连/输入焦点、失败重试、重复点击去重、Esc/关闭重开、重新进入 world 的绑定回收分别覆盖。不能靠控件显现就宣称业务已恢复

### P2：旅行、社交、商店/锻造

- **旅行**：WorldMapWindow 是世界图，RoleMapForm 是当前地图，MiniMapForm 是小地图，MapPoint/MapTeleportPoint 是标记，OtherAssets/Gui/TeleportTip 是传送/寻路列表候选。原 MainWindow.cs:398–401 只有已注释的世界图 PushForm。目标 MapList/Travel 合同可适配，但地图坐标、原标记到当前 SourceMapId、权限与费用仍需证明
- **动态世界图阻碍**：WorldMapWindow `$Texture` 的组件声明 `m_path=world,m_width=1600,m_height=1200`；实际 world.png 是 788×588。UIItemTexture 消费者缺失，不能凭自然尺寸/主观拉伸猜布局。world.asset 是 Sprite YAML，不能当图片读入
- **好友**：FriendsForm 的 playerPreviewGrid/ChatBtn/AddFriendBtn/DelBtn 对应已有合同；PositionBtn/IgnoreBtn/StealthLogin 不能改作无关功能。TeamForm 有 CreateTeam、myTeamGird（原错拼）、TeamInvite、TeamApplyAccept/Refuse、leave/disband，同时有群组/分配模式，不能据 demo 两人队伍推定完整原系统
- **交易**：TradingForm 的 myBagGrid/targetBagGrid/lockBtn/sureBtn/cancelBtn 与 TradingItemForm 数量窗可复用。必须保留目标 revision-aware offer/confirm、实例 ID、双向确认、取消和存储失败保护；不能将原 lock/sure 两按钮随意并成一次成交。native 交易仍被 `server/UnityRuntime.cs:112` 拒绝，原四种币制与目标单一 Gold 不等价
- **商店**：常规商店是 `OtherAssets/Gui/NpcStoreForm.prefab`，不是元宝商城 ImperialStreetFrom；原子窗错拼为 `$NpcSotreBagForm?`。BuyCostForm 是数量/费用候选，NpcBackBuyForm 是回购。目标只有 ShopCatalog/Buy/Sell，不因原回购/鉴定/修理按钮存在而启用
- **锻造**：普通装备对应 `OtherAssets/Gui/ForgeForm.prefab`，含 EquipForgeForm、CostMoney、CostItemGrid、ForgeBtn、Progress；MountForgeForm/RepairForm/MeltForm 分别是坐骑/修理/熔炼，不能混用。NpcStoreForm/ForgeForm 消费者不存在；native 服务被 `server/UnityRuntime.cs:107` 拒绝。先替换 demo 手工页或等待原价格、NPC 服务、物品、费用合同，不能冒称 native 业务恢复

### P3：设置、帮助、原副本

- GameSettingForm 包括普通设置页、HP/MP 自动恢复、挂机技能格和 Logout/SelectRole/Quit/Host。源 MainWindow.OnClick_Setting 注释直指该窗；配置持久化/自动行为合同仍需单独恢复，完整原窗不代表全部选项生效
- HelpGuideFrom 是任务/装备/升级/其他帮助；GuideFrom 是单人/队伍/活跃/日历活动；TutorialFrom 是遮罩教学。源 `Data/helpGuide.cs`（auto_help_guide，Openform/open/objID1–3）与 `Data/helpEquip.cs`（auto_help_equip，npcId/itemid）只有表结构证据，实际记录/文案/跳转白名单与消费者需另查。不要用手写说明冒充原帮助
- CopyRewardForm 有免费/费用翻牌资源；`Network/GameSessionHandler.cs:2810` 的 PushForm 已注释。现有 bandit_trial 是独立 demo，已用原 TaskForm 适配；导出奖励窗不能解除 native_dungeon_host_unavailable，也不能把 demo 副本改称原副本

## 4. 世界覆盖层、飘字与选中效果

### UnitIcon2D / BattleTipForm

- UnitIcon2D 74 节点含 name、playerHp、captain/teamAssistant、task、guildInfo、title、stallLbl；manager 只有 1 个 NGUI panel 节点。没有消费者证明 world→screen、头顶偏移、遮挡、缩放或生命周期。源 `LocatableController.cs:279–294`、`CreatureController.cs:60–63`、`PlayerController.cs:2681–2687`、`CameraController.cs:951+` 都有 manager 未移植注释；目标虽有 NPC HideName 等字段，仍需对应显示规则
- UnitIcon2D `$task` 的 `icon_task_mrwc` 序列化 `mAtlas.fileID=0`，不能同名任选图集；示例文字也不是运行时数据
- BattleTipForm 4 节点为根、template/showObj/showText，原示例 3333、字号 30。`Combat/HealthComponent.cs:184–219` 有 combatLog→BattleTipType 映射，但调用已注释；`Core/MessageManager.cs:200–230` 仅留 guid/value/subskillid/lifetime/delaytime/offsettype 参数，CreateInfo/AddTips 消费者不存在。不能从 prefab 推出伤害规则、动画、颜色、位置/叠字
- 目标 NativeCombatEvent 有权威 sequence/generation/target/damage，且明确是 NEW 宿主事件。恢复应按命中事件和实体生命周期去重，不为补 UI 重新启用演示 HP 差值推断。现有 NativeCombatPresentation 不提供完整原飘字消费者

### 选中效果的确切资源

- 源 `Character/PlayerController.cs:508–525,693` 实际加载 `sfx_ty1003`，挂到目标、localPosition=0、localRotation=identity。对应 `Assets/AssetUse/Effect/sfx_ty1003.prefab` 4 节点：根、Particle System、两个 mesh 子物体；不应凭相似名称选 sfx_ui_circle，更不能换成 Torus
- 根脚本 GUID `601ddb8832f27cd3e9fabf73af303e3d` 解析为 EffectInstance.cs；prefab 没有 ChoosedRingSFX 组件。PlayerController.ResetChoosedRingSize:785 却访问它，存在原消费者/资源不一致
- ChoosedRingSFX.cs 的 Prefab/Player/quan0–2、BuiltIn/Texture/quan0–2 没有对应纹理文件。不能据其 radius+.3 或 SetRingMaterial 给现有 sfx_ty1003 编造尺寸/材质合同
- 目标 SourceSpellEffects 当前只支持已核验 sfx_d_hit profile，不是通用 selection 效果解释器。需独立恢复 source transform/mesh/材质/粒子及投影顺序，测试取消选择、死亡、重生和切图清理

| 选中资源依赖（源 Assets/ 下） | SHA-256 |
|---|---|
| Mesh/xuanzhong_0.asset | ff2565680ffe09524322a872b183b1da61d35b314af7c9a5e0979914c38277fe |
| Material/white_01.mat | 443ee22f19f8f3e7fa97daa7e5ab91bb3cbdaf08b1a2d79328e7470bfec76a10 |
| Texture2D/white_01.png | 0365e22b7f84c8c2704b0e85bf09fb8149f2a51579700dbe59fc2492188486f0 |
| Material/aureole_01_add.mat | ab1e683d1a680d8c57984e689a504f1b8b368cfc6b148b66ca88747ef792a429 |
| Texture2D/aureole_01.png | 31b1d04266a9b52ae61d80b7dd0170b4c1501e5d71b00fcc8829d8e28327932f |
| Shader/UnlitTransparent.shader | 43f82b23fac9cdc07c65494bd5019d80fbd5960f9f13c427a3d7e0264546a034 |

其他原覆盖资源包括 NpcBubblingManager、PlayerBubblingManager、Castbar、PromptExpBox、ScrollingNewsForm；它们没有本次要替换的活跃 native 手工 UI，不应抢在真实缺口前批量开放。

## 5. 资源转换前必须保留的缺口

这里“无 atlas”指序列化引用为空；“缺失”指 sprite 名在精确引用的源 atlas mSprites 中不存在。本次未检验所有材质/纹理链或运行时像素。

- FriendsForm / TeamForm / WorldMapWindow：UI_BG_5:bg_0157 缺失
- TradingForm：UI_BG_3:bg_0049、UI_Icon:80_80��� 缺失；ForgeForm：UI_Item:bg_0059 和同一乱码 icon 缺失。乱码是源字面字符串，不自行修复
- WaitingBox：UI_BG:meridian_bg2 缺失；MessageBox：closebtn_nor 无 atlas
- GameSettingForm / TradingForm / NpcStoreForm / ForgeForm 等物品模板含无 atlas 的 item_lock/item_quality/item_select/red_mark/grey_mark/baibanbg/fukuang2；ForgeForm 另有 fm1_tro_001a0
- WorldMapWindow 的 PointGreenBtn/baibanbg、RoleMapForm 的 gold_kuang、MiniMapForm 的 channelmapbom、UnitIcon2D 的 icon_task_mrwc 无 atlas
- NGUI panel 脚本 GUID `0e7c3bff608434c7f74859fbc7af5fe1` 在源 meta 索引没有匹配。当前靠字段适配，不是运行原 NGUI 类
- 动态标题纹理：form_tbg.png 为 512×64，form_tbg2/3.png 为 2048×64，与多个 prefab 声明尺寸不同。继续遵守现有 converter“保留依赖、不猜 UIItemTexture 布局”原则
- world.png 为 788×588，SHA-256 `1ffaf34e11403cc9ebd23060d68b3ec926f8a6c13b0d33f94d0fc3c62920ef9a`，路径 `Assets/OtherAssets/Texture/uitexture/world.png`

## 6. 原 prefab 清单与控件证据

以下节点数由 `tools/convert_source_ui.py` 的 `read_docs` 解析后统计 class 1（GameObject），不是 grep 行数/组件数。资源存在不代表已导出/已接线。控制名后的 L 是 GameObject YAML 段起始行，重复名称仅列首次；绑定仍需限定子树。问号、大小写、错拼均保持原名。

### `Assets/Resources/GameSettingForm.prefab`

- GameObjects：364；SHA-256：`845d85fc50b33f5413f1863bbd10bf3f2655e8d97b93abedd5ac71fb333e983a`
- 控件：`$closeBtn` (L262)、`$normalTgt1?` (L588)、`$panel1?` (L1788)、`$hpInput1?` (L8867)、`$LogoutBtn` (L42203)、`$SelectRoleBtn` (L42505)、`$QuitBtn` (L42807)

### `Assets/Resources/HelpGuideFrom.prefab`

- GameObjects：109；SHA-256：`b170fbaeab12072477c24dbd1fc3e75615ba411b22e93e5a587a45029a0d47ea`
- 控件：`$TaskBtn` (L449)、`$EquipBtn` (L1024)、`$UpBtn` (L1599)、`$OtherBtn` (L2174)、`$infoGrid?` (L3926)、`$closeBtn` (L11101)

### `Assets/Resources/GuideFrom.prefab`

- GameObjects：144；SHA-256：`34700abaaeaf8d5ec62b1ef114b6e32901b45cc2dccf3a0cf564f89423539dd3`
- 控件：`$SelfBtn` (L777)、`$TeamBtn` (L1352)、`$ActivationBtn` (L1927)、`$CalendarBtn` (L2502)、`$Gobutton` (L11130)

### `Assets/Resources/TutorialFrom.prefab`

- GameObjects：20；SHA-256：`c86846f5e24378b3fc718da34c86344411e98cb260da9acef6b936737e75fc06`
- 控件：`$Content` (L106)、`$Area` (L1498)、`$Container` (L1629)

### `Assets/Resources/MainWindow.prefab`

- GameObjects：1085；SHA-256：`4041f656a7e2ddebf4ce15f2860f949f1eb9db0ee0fcc1650c998d12707709a4`
- 控件：`$ChatPanel?` (L11056)、`$ordinaryChatInput` (L20605)、`$btn_send_msg` (L19612)、`$btn_world` (L16451)、`$btn_duiwu` (L18209)、`$btn_siliao` (L17623)

### `Assets/Resources/FriendsForm.prefab`

- GameObjects：44；SHA-256：`ad262baf2109bb201fdf80df3573fd15ab1f914ef94e93cc5deda3b0f71586c0`
- 控件：`$playerPreviewGrid?` (L2465)、`$ChatBtn` (L3569)、`$AddFriendBtn` (L3854)、`$DelBtn` (L4310)

### `Assets/Resources/TeamForm.prefab`

- GameObjects：170；SHA-256：`0a240bbd72371af7c237cc6f972bc3bd419cd8119bbe4ba29d1fdc31eab70690`
- 控件：`$CreateTeam` (L1950)、`$myTeamGird?` (L2381)、`$TeamInvite` (L13787)、`$TeamApplyAccept` (L17483)、`$TeamApplyRefuse` (L17157)、`$leave` (L4305)

### `Assets/Resources/TradingForm.prefab`

- GameObjects：188；SHA-256：`be5f75fcbff4d8f37515228ac8f957e129be77082420c3c5f57d1b6f4d101bec`
- 控件：`$targetBagGrid?` (L11340)、`$myBagGrid?` (L13392)、`$lockBtn` (L17571)、`$sureBtn` (L17873)、`$cancelBtn` (L18175)

### `Assets/Resources/TradingItemForm.prefab`

- GameObjects：22；SHA-256：`c807ada12556944c53c413fc6fb500ffd955ce367ae3f8e96840b28dff8e2b90`
- 控件：`$countInputObj` (L2065)、`$countLbl` (L2470)、`$buyBtn` (L1647)、`$cancelBtn` (L1345)

### `Assets/OtherAssets/Gui/NpcStoreForm.prefab`

- GameObjects：133；SHA-256：`df8968f9c0f0a06263625316e54d5b49260a79650284eb2f04a913f73e01e7eb`
- 控件：`$NpcSotreBagForm?` (L9875)、`$buyBtn` (L14417)、`$sellBtn` (L13994)、`$buyBackBtn` (L14840)、`$repairBtn` (L13571)

### `Assets/Resources/BuyCostForm.prefab`

- GameObjects：28；SHA-256：`b273f0637340fb4815cafad4879f97b95145b57847048ca0b00de80d2ba67ae5`
- 控件：`$goldNum` (L1543)、`$countInputObj?` (L2740)、`$buyBtn` (L2322)、`$cancelBtn` (L2035)

### `Assets/Resources/NpcBackBuyForm.prefab`

- GameObjects：25；SHA-256：`e4ceeb9a684cdd30ac1d7d977ae561d58bcafc7cde6265dcb5f65a868e1460ab`
- 控件：`$bagGrid?` (L607)、`$BackBtn` (L2487)

### `Assets/Resources/ImperialStreetFrom.prefab`

- GameObjects：79；SHA-256：`f66445b6955ffad3793215991247f3dcf349de50b2114c71d3330fc088186bf8`
- 控件：`$Itemgrid?` (L2983)、`$BuyBtn` (L6262)、`$payBtn` (L6091)

### `Assets/OtherAssets/Gui/ForgeForm.prefab`

- GameObjects：146；SHA-256：`0026f7d16f15fb03b259be07044ecf00332804806a9d85d5c95c379d4bc0199a`
- 控件：`$EquipForgeForm?` (L6715)、`$CostMoney` (L10169)、`$CostItemGrid?` (L10515)、`$ForgeBtn` (L11496)、`$CancelBtn` (L11798)

### `Assets/Resources/RepairForm.prefab`

- GameObjects：228；SHA-256：`91343e77a611f08e5a47033fdb9a3d3d3619f61699a913e2ebc72e7e6492d581`
- 控件：`$RepairItemForm?` (L6715)、`$RepairBtn` (L9716)、`$CancelBtn` (L10018)

### `Assets/Resources/MountForgeForm.prefab`

- GameObjects：394；SHA-256：`0fcc7241d2361e578f7b9c05be62d8513bae61e5c2eb3e70e6ea8ce8e20ffc33`
- 控件：`$CurItemBtn` (L4809)、`$ConfirmBtn` (L5796)、`$costItemGrid?` (L5257)

### `Assets/Resources/MeltForm.prefab`

- GameObjects：69；SHA-256：`c3c66d1fd4ea1f4956f960e3381d2e23d90f1ba3ac0ad7dc71cbfb27a9797a28`
- 控件：`$OpenMelt` (L3410)、`$UpgradeBtn` (L3736)、`$ConfirmMelt` (L5161)

### `Assets/Resources/WorldMapWindow.prefab`

- GameObjects：192；SHA-256：`eb4dfa4281f51a3d608ec952194433dfb0b4fc144cbb249fb8f2bdddfff03e1d`
- 控件：`$CurMapName` (L118)、`$UserMapInput` (L233)、`$Texture` (L1888)、`$MapGrid` (L25832)、`$mapName` (L25928)

### `Assets/Resources/RoleMapForm.prefab`

- GameObjects：51；SHA-256：`b78dca90229ee1d2f4bc22dc4b8bb5d89a2421d1d3a8a0a1f402a2d4db07827f`
- 控件：`$mapTexture` (L1225)、`$teleportObj` (L1440)、`$playerPos` (L1756)、`$leftNpcGrid` (L2243)

### `Assets/Resources/MiniMapForm.prefab`

- GameObjects：31；SHA-256：`620c01bee057f911742cc36b988d2572ae5704a940935bc2b8b6421ec8034390`
- 控件：`$mapTexture` (L443)、`$playerPos` (L1053)、`$ShowRoleMap` (L1853)、`$WorldBtn` (L2097)

### `Assets/Resources/MapPoint.prefab`

- GameObjects：6；SHA-256：`301dbec6f79a45b0c0f07ebe3c0f4bbe9e9de7f2a2ea6059a2626358038cecc7`
- 控件：`name` (L38)、`icon` (L153)、`teamTag` (L492)

### `Assets/Resources/MapTeleportPoint.prefab`

- GameObjects：3；SHA-256：`0ad3c58243b963de4c0ed43d63c934346a3e7991101105a98abbdd043b0fadb4`
- 控件：`name` (L35)、`bg` (L150)

### `Assets/OtherAssets/Gui/TeleportTip.prefab`

- GameObjects：21；SHA-256：`0d4ff66ee8ea4bd0c2d3c0f9367ffc257cb9fba3554077ecb8fbaf90aa7e3572`
- 控件：`$teleportGrid` (L1083)、`$UserMapInput` (L2094)、`$endWalk` (L641)

### `Assets/Resources/CopyRewardForm.prefab`

- GameObjects：41；SHA-256：`7af9e0c51328a6ec25cab3e7c7f0c1594e8756127127b6cbcc2b734fc39bb388`
- 控件：`$cardGrid?` (L645)、`$CostcardGrid?` (L2669)、`$FreeopenBtn` (L1147)、`$MoneyBtn` (L3515)

### `Assets/Resources/TaskForm.prefab`

- GameObjects：29；SHA-256：`f8c9a6e42a5b8d8256962952b09b472b405f9c7c3179ec17bde6daccead744f1`
- 控件：`$taskName` (L1836)、`$taskInBtn` (L314)、`$FinishBtn` (L1260)、`$backBtn` (L616)

### `Assets/Resources/AvatarReviveForm.prefab`

- GameObjects：9；SHA-256：`30149653f7e6b0d6de473a5cbe32b2a91b64e936789a74c74fecd28b0aa07fd9`
- 控件：`$hint` (L398)、`$cost_Btn` (L513)、`$noCost_Btn` (L839)

### `Assets/Resources/RelifeForm.prefab`

- GameObjects：13；SHA-256：`c982deb66be6f1b868973c1d98e209daba65bb381d50196859c827aca7794e30`
- 控件：`$hint` (L398)、`$defaultObj` (L513)、`$relife_Btn` (L544)、`$costReviveObj` (L870)

### `Assets/Resources/MessageBox.prefab`

- GameObjects：13；SHA-256：`f6537714a5a8e58d50380f894f86dcae0255a05a7ee84335b72d320652882deb`
- 控件：`desTxt` (L298)、`node` (L917)、`closeBtn` (L1222)

### `Assets/Resources/MessageButton.prefab`

- GameObjects：3；SHA-256：`0f2672e00d058f781a56677f160e6f79e69074a420d04ce932c089158dd08580`
- 控件：`MessageButton` (L3)、`sureTxt` (L230)

### `Assets/Resources/WaitingBox.prefab`

- GameObjects：7；SHA-256：`98083e232d8f4ef067c54928699e8193777e66357a0dc8cbcdf7427ac4542496`
- 控件：`Tips` (L518)、`sfx` (L461)

### `Assets/Resources/WaitDoForm.prefab`

- GameObjects：9；SHA-256：`b2b4b8237e2dc3c93f30a43482df948f4b417cd3860bc09d837b84940d196793`
- 控件：`$msg` (L125)、`$CancelButton` (L240)

### `Assets/Resources/UnitIcon2D.prefab`

- GameObjects：74；SHA-256：`fedc82ed5df6e1828b1ba596d32d1dc4e900aaf25904b5263a78c755b5f6d3e8`
- 控件：`$name` (L331)、`$playerHp` (L919)、`$task` (L1232)、`$captainIcon` (L563)、`$title` (L2067)

### `Assets/Resources/UnitIcon2DManager.prefab`

- GameObjects：1；SHA-256：`bd771a9c0beb6c2d1f67e1c7eb24d4dad3cabb765569d96a870e360c5791b073`
- 控件：`UnitIcon2DManager` (L3)

### `Assets/Resources/BattleTipForm.prefab`

- GameObjects：4；SHA-256：`3f3f9baa5bfd390b4081edfed646d7f17083176fdd6db1e102064f012e02de36`
- 控件：`$template?` (L105)、`$showObj` (L136)、`$showText` (L167)

### `Assets/Resources/NpcBubblingManager.prefab`

- GameObjects：6；SHA-256：`78ab38c958b1300e957bdcb287e7d4fe5e27b88840e442d0e59a5a9cfed2b240`
- 控件：`$npcBubblingBox?` (L105)、`$tipslbl` (L352)

### `Assets/Resources/PlayerBubblingManager.prefab`

- GameObjects：7；SHA-256：`37572b6f414e7d73058af471cddff0b166a5f771785b4f72e3d6a5df91778c3b`
- 控件：`$playerBubblingBox?` (L105)、`$tipslbl` (L352)

### `Assets/Resources/Castbar.prefab`

- GameObjects：7；SHA-256：`875c2bbb4332019298aefa49dc553f8f34f67687835e0449605ca66e655d31c2`
- 控件：`$progressBar` (L194)、`$progressText` (L478)

### `Assets/Resources/PromptExpBox.prefab`

- GameObjects：4；SHA-256：`0492baa04d88227694762ba7d32ff8808a7f3a4e251a8c7073cb4a952ab0dadd`
- 控件：`Message` (L161)、`Label` (L192)

### `Assets/Resources/ScrollingNewsForm.prefab`

- GameObjects：10；SHA-256：`a3e73de49257c0e95438c3778f903f59855607a8b7c209b72da30e525cd01fde`
- 控件：`label` (L139)、`fullScreenSfx` (L714)

### `Assets/AssetUse/Effect/sfx_ty1003.prefab`

- GameObjects：4；SHA-256：`0edb9a52f12ba170a2797312162a3c2c7e51352cc3324df92dab0c2e02c18aec`
- 控件：`sfx_ty1003` (L3)、`Particle System` (L57)

## 7. 检验状态

本次实际完成：读取目标调用链；解析上表 40 个 prefab；核验 SHA-256、GameObject 数、选定原控件与行号；核验所列 atlas 名称缺口；核验 selection prefab 的 mesh/material/texture/shader GUID 链。只新增本文，没有实施新 UI。

未执行：新增导出、构建/import、交互 probe、截图/逐像素比对、原 Unity Editor 或原后端协议验证。后续每片应保留 native fail-closed 合同，并验证所有真实入口、pending/失败/重复操作、关闭重开与切图回收，再由集成方统一安排构建/引擎执行和阶段提交。技能并行恢复完成后需重新核查 OpenSkills 与 Notebook 页签，本文不作为未来状态断言。
