# 259: 完整 GS NPC 原表消费，不以 worlddb 代替服务端

## 本轮实际落地

权威输入为 `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c/settings/npcs.txt`，原 blob `5e5d855977571fe3d577b615a24ab88ab1d15c57`，699994 字节，SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`。该原字节已经部署于 CombatTestMap/Resources；本轮不另造手抄权威表，也不改原资源。

新增 GsNpcTemplateCatalog 读取完整 4952 条物理数据行、每行 54 格。其中前 7 条为空模板保留行，不能把 4952 宣称为 4952 个可激活 NPC；重复名称分组共 27 个（含空名分组），全部保留。53 个具名原字段及末尾空列均保留。完整表头原字节 SHA 固定，不能悄悄换列。每行保留只读原格、原行 SHA、物理行号。空值和原字符串不进行猜测性数字转换或缺省填充。

真实消费位置 CombatTestMapCatalog.Parse 已从临时数组改为该完整目录。Npc_S.dat 中明确存储的 template 字符串引用，以严格 Ordinal 唯一匹配取得原行；仅消费遇到多匹配时拒绝，不能因无关合法重名阻止整表读取。这里是已有出生配置的显式键引用，不是按显示名称猜 Unity 身份。每个实际五类怪定义还保留 FullGsSource，只读完整 54 格可供后续明确实现的机制使用。

现有五类怪的 HP、防御、技能编号等数值解析，原始出生点记录，NEW 实际部署点/密度/速度、身份与生命周期约束均不变。行序重排不得改变消费选择或有效属性；物理行仅作证据，不作 ID。

重要边界：CombatTestMap 与 ordinary 普通模式隔离。本轮不是普通模式五模板已切换完整 GS 属性，不能将之前 worlddb 95 字段对照作为服务端权威或这项任务的完成标准。完整目录可以供后续普通模式接入，但原 GS 模板→原生数字身份→Unity 显示身份尚缺可靠映射，不以同名、行号或相似等级补猜。

## 当前仍未实现的原列

SOURCE_AND_FIELD_COVERAGE.json 列出全部 54 格及当前消费状态。原表有服务端生命、动作帧、重生帧、命中、会心、闪避、内外功攻防、视野、AI 类型和处理间隔、4 组技能编号/等级/几率、掉落文件和数量、经验、攻击速度、回血策略、BossAISetting、BodyRadius、五行攻防、经脉免疫、行为树脚本等。

本轮只保留，不激活原先未实现的列。尤其 AI 间隔、技能权重、额外技能、掉落、脚本路径不能因读到原格就执行。当前原表有些格为空或组合字符串，语义缺口继续 UNKNOWN。列 48 是 BodyRadius，不是脚本；行为树在列 53。

## AI 和 Lua 实际来源链

已逐 Git blob 确认 settings/npc/npc_settings.ini，517 字节，blob aab0292605e0127286e49d405168e8de25d3f791。现有 server/GS/WalkStep/NewOriginalNpcAiSettings.cs 从该原资源读取 MoveRule 的 ChaseTime=15、GiveUpChaseTime=10、EscapeTime=3、BeFightTimes=6，能力仅供其既有受限 native-pair factory；本轮不将其扩大到普通怪 AI。

script/lib/npccmdhead.lua，3111 字节，blob 8e52b7f8cbf90c7f348c28902fd674fee638251e：g_NpcAI:setAI 调用 AddUnitStates(npc,7,aiType)，setWayPoint 通过 ClearAiParam/PushAiParam 传入坐标乘32。这里 npc 是运行实体句柄，不能据此推出原模板行号或 Unity prototypeId。仅静态阅读原 Lua，不运行它。

## 地图与出生来源的真实缺口

maps/map_list.ini 的原 GS blob b612c51096205c04cbd99cb9f3e9b87c0335b0cb（44072字节）明确列出地图105→江南区/泉州府西。settings/map_list.ini 是另一份小地图标注配置，4690字节，blob fef0257847470ba1cb6e20aabe7a321e2b6c1f30，不能混同。

现有 quanzhou-west.ini.raw 和 Npc_S.dat 仍是固定 SHA 的已有输入。前者声明五类及原等级/数量，后者保存显式 template/name、脚本路径和138原始点。现存 NEW 实际点并非照搬这些原点。

本次读取固定 GS maps tree `1a55c01c09cf39966bd863d89cfa95caf68df003`，9705项，truncated=false；用完整 Git blob 查找（不依赖中文路径编码）未发现已有出生INI blob bd5029067ed38ff1dcf5f859864d4f36a650af07 或 Npc_S blob ae856341616ae202d897aa2a9706a75446f161f4。它们的“来自这个指定提交”来源仍 UNKNOWN，不用当前类的统一 SourceCommit 常量伪证明。本次不替换地图或位置，不将缺文件夸大成 GS 仓库不是同款游戏。

出生文件引用的五个“泉州府西小白兔/小灰兔/小黑兔/无赖/小野猪.lua”路径不在该提交的完整 script tree（9864项）中；可读取的同区域其他NPC脚本不能冒名替代。这是原脚本闭合缺口，不凭已有文件名编造完整执行链。

## 验证与复现

测试链接真实 Host 项目，调用实际 CombatTestMapCatalog.Parse，而非另写模拟读取器。检查每行全部原格及 SHA、完整行数/列数/合法重名、五类真实消费、原表重排保持有效定义、所消费模板重复拒绝、未知键/非法GBK/破坏列数拒绝、未实现行为树格变化仅保留而不影响现有有效定义，以及只读集合不可写。

```
dotnet build tests/GsNpcFullCatalog/GsNpcFullCatalog.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet tests/GsNpcFullCatalog/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll server-business/Online/CombatTestMap/Resources
```

这证明完整 GS 表在既有测试地图的实际服务端消费环，不宣称原版全部 AI、全部任务、普通模式映射或客户端 GUI 已完成。
