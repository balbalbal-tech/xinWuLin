# 普通NPC：人物状态只读快捷入口

唯一产品改动为 `New_ConfiguredWorldMain.NpcTestEntries.cs` 的10行增量（SHA256 `92ee78a4666809e24b8ead6535fab49a006082ad0902085dae0ab9a6767bb5a7`）：在当前普通map25精确野叟来源只读页增加“NEW · 查看人物状态（只读）”，调用原有角色HUD展示入口。Host、Main bf4、协议、源Choices/ExecutionEnabled、存档schema均不改。

沿用当前NPC/menu引用与view generation、transport/receive/local/server/world owner、admitted角色、map/epoch/position、接触、生命及过期门禁；额外要求当前snapshot.Valid且与捕获角色相同。先重新验证，再关闭NPC只读页，最后原OpenCharacter二次验证。旧snapshot不被捕获用于开窗。缺失/异owner/future或跨epoch账本拒绝；允许的同owner移动滞后账本仍明确标注**服务端上次确认 · 只读**，不是新增实时查询或升级权限。

## 实际证据

- 原read/source模型纯测试23项与单块静态wiring检查通过；它们不代替engine测试。
- 完整Client 102.65秒、0警告/错误；最终产品源与运行stage逐字一致。
- 实际headless Main 121项、50.353秒，Host正常退出。实际原角色选择器、NPC接触、真实指针与滚动裁剪位置检查、实际可见节点文字均参与验证；人物label显示等级2、earned70/spent10/available60、HP100/100及“上次确认”。
- 从人物Open前至Close后的完整区间，透明relay确认client→Host帧为0。整段episode另含既有Manual Read2/Open1/Cancel1/Confirm0与InventoryRead1，不能把全段误称零请求。
- 13个RootMark中前11个只读边界均相同seq157/aggregate。Store独审确认E5源前缀逐字保留，必要入场Resume156/157，后续仅真实Move158/159与既有guide Travel160；等级2/70/10/60、HP100、原奖励/升级回执保持。

实际旧控件证据为源NPC菜单约31.004秒到期后的移除/禁用、原Close、新地面输入和map25→3换图后均不重开人物窗；**没有伪造调用已脱树delegate**。这里的NPC30秒生命周期不是Manual升级能力10秒。

这些是headless真实Main节点、文本、输入和持久化边界验证，不是GPU像素或视觉布局验收；renderer仍HOLD。未增加XP、等级、HP、装备、药品或技能授予，不接旧MobileRoot权限。相邻6文件仅安全证据，原文件不改；不包含真实角色名/ID、capability值、账号token、原始存档或引擎日志。
