# UI 数据来源纠正：停止依赖 worlddb 及其派生物

生效于 2026-10-03。最新约束是“不依赖 worlddb.bin”。这同时禁止通过其导出的 JSON、CSV、缓存索引或已记住的 ID 对应关系继续提供玩法/授权数据。服务器应从 GS 配置、脚本与逆向结果建立权威适配；客户端保留 Unity 原 UI 与美术。

本文件纠正之前文档中“原生/原任务/原技能”可能混淆的含义：

- 原 prefab、图集、字体、布局与交互框架：Unity 客户端资源移植
- 此前 1201、473 技能、初始物品、角色/NPC 数值与流程：client-ref 重建 fixture，不能称为 GS 玩法恢复或 GS 权威
- Unity-unmodified / NEW-over-Unity：此前只说明客户端导出基准及编辑覆盖，不证明来源是 GS
- 通过的渲染、输入、快照或 TCP 断言不能跨越这个来源边界；已有截图/日志保留作历史证据

## 当前冻结状态

worlddb 派生技能目录、图标业务映射、候选 SkillForm 状态投影及相关 fixtures 均已停止继续接线/导出/运行。没有删除、回滚或更改 shared 的 E 字段。候选 `OpenSourceSkills` 尚未接正式 `OpenSkills` 路由，最后完整候选 probe 也尚未通过。现有提交/未提交片段由主任务保存 checkpoint 后再协调替换。

## 直接和间接依赖清单

| 路径 / 消费点 | 依赖链与当前边界 |
| --- | --- |
| `tools/export_unity_item_icons.py` | 直接解码 worlddb 的 auto_create_role、item_prototype、auto_resource_texture，产生初始物品ID/图标ID/图片名关联；停止执行 |
| `server/data/unity_item_icons.json` → `tools/export_unity_item_ui_icons.py` → `client/assets/ui/source/runtime-item-icons.json` | 业务ID到原atlas sprite的关联由worlddb播种；不能以“已转JSON”绕过禁令。PNG/矩形本身来自Unity，但这些业务关联不能继续使用 |
| `client/UI/SourceIcons.cs` | `Get()` 无条件先调用 `LoadNativeIcons()` 读取 runtime-item-icons.json。即使调用方只要普通sprite名，也可能触发此缓存；后续必须隔离此读取路径，不能把当前整个类自动认定为纯美术 |
| `GameUi.Views.ItemIcon()`、`GameUi.SourcePanels.OpenSourceInventory/OpenSourceItem()` | 读取 NativeItemId / IconId / IconAtlas / IconSprite，再走上述索引。当前服务端这些字段也由客户端导出数据产生，是间接依赖；未来需GS适配协议提供有来源的资源键，缺对应关系就显示未知/禁用 |
| `tools/export_unity_skill_icons.py` | 直接读取 worlddb 的 auto_resource_texture，另读 worlddb 派生 unity_skills.json；473条技能的ID、名称、说明、flags、学习树/费用、初始定义均属于冻结数据链 |
| `client/assets/ui/source/runtime-skill-ui.json`、`client/UI/SourceSkillCatalog.cs` | 静态目录直接消费上述业务索引；不可作为“缓存”继续查ID、费用、图标或初始技能 |
| `client/UI/GameUi.SourceSkills.cs` 候选 | 依赖 SourceSkillCatalog，并用旧genre/fence/ID含义给原控件投影；整个候选状态绑定冻结。原3903节点prefab仍可独立渲染，但不得从旧目录补定义/授权 |
| `GameUi.SourceCharacters.cs` | UI资源本身独立；native角色1011、Career1/Body1、少林俗家语义与创建限制曾按客户端角色导出约定硬接，不能当作GS建角合同。用户输入姓名/账号本身不是worlddb数据 |
| HUD `GameUi.Source.cs` / `GameUi.UpdateWorld()` | 名称、Level、HP/MP、NativeExperience、MapId、CombatStatus等来自协议。UI没有直接解码worlddb，但当前后端源角色/地图/数值链仍是client-ref加NEW宿主；协议字段存在不等于GS来源已验证。用户角色名、传输连接状态也不能与数据库常量混为一谈 |
| `GameUi.SourceQuests.cs` | NPC名称/对白/任务ID、条件数字语义、经验奖励及CanAccept/CanClaim来自此前client-ref协议。1201/1202/1203和类型1/2/8含义不能继续从旧导出补齐。完整读完再回调、取消不回调、裁剪/滚动等UI框架可保留，未来只消费GS适配的内容和动作合同 |
| `GameUi.SourceConfiguration.cs` | 现有来源声明绑定针对worlddb导出CSV编译器的合同，只能描述历史client-ref运行。不得用Unity-unmodified字样宣称GS规则原版；未来需GS来源契约 |
| `MapName()`、MapList与旧notebook | fallback资源名可来自Unity场景目录，但可旅行地图、NPC/场景对应及权限是玩法数据；目前native链有客户端导出参与，未来只信GS合同，不能从旧列表补齐 |
| 旧UI probes、原1201真实TCP截图、E技能投影/fixtures | 保留为历史client-ref/NEW重建证据；不得改称GS验收。特别是带 SourceSkillCatalog、runtime-item-icons 或旧角色/任务语义的probe不得原样继续运行来绕过禁令 |

## 可独立保留的纯 Unity 部分

`tools/convert_source_ui.py` 和 `tools/verify_source_ui.py` 只读取原 Unity prefab / .meta / material / PNG / TTF，不依赖worlddb。其 GameObject fileID、Transform、mAtlas GUID、mSpriteName是资源身份，不是技能/物品业务ID授权。

以下资源与渲染基础可继续独立移植：

- 原 UGUI MainWindow/Login/Loading 与保留的 NGUI 各窗，包括 SkillForm3903、LegacyMainWindow1085、InputForm、NPC/任务框等
- `SourcePrefabView`、原字体字节加载/CJK适配、图集裁切与源padding、源深度hit-test、原reset参数的新滚动绑定
- 原控件位置、字号、颜色编码、点击/取消/关闭、完整长文呈现
- 原PNG/TTF字节与来源哈希；但图片正确不代表“某GS技能ID应使用这张图”的业务对应关系正确

直接用 `SourcePrefabView` 做无业务数据的独立资源测试是可行路径。不得为方便而复用会加载派生目录的整个 GameUi fixture。SkillForm里预制的树节点和sprite可以作为原资源保留，未有GS对应时只标未知，学习/执行保持禁用。

## 后续GS接入要求

未来协议应提供GS已核实的显示文本、状态、允许动作和有来源的资源键/映射。UI只消费该协议；没有对应关系不从worlddb、旧JSON/CSV、硬编码ID或记忆补齐。原资源控件可以承载明确标注的新适配回调，但不把“原按钮名看起来像”当作原业务证据，例如 AvatarReviveForm 的 `$noCost_Btn` 原文案实际为“拒绝”。

本次仅纠正文档并列依赖，没有运行游戏、导出数据、修改服务端/共享协议或删除历史文件。
