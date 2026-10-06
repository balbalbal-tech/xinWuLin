# 通缉任务：有限接取、取消与超时

**当前可选世界模式，2026-10-06 13:28 UTC：** 在本生命周期上显式配置 `--wanted-combat-config`、`--wanted-death-data` 并导入可信玩家战斗状态后，已接通真实出生、原目标对话、服务器HP／死亡、原死亡脚本、同伴及捕头交还；真实TCP与修复后Godot渲染／重登验收见[通缉战斗验收和运行说明](WANTED_COMBAT_VALIDATION.md)。本文下方保留37f268a历史记录，其中“CreateNpc未实现／未出生／无战斗”只针对该历史版本和当前未启用combat配置的生命周期单独模式，不能用于否定后续可选world能力。原版属性、模型、完整地图移动与原死亡归属等未知项仍保留。

状态：2026-10-06，有限生命周期已通过下述实际测试与独立复核，并已追加到私有仓库main：[功能提交37f268a](https://github.com/balbalbal-tech/xinWuLin/commit/37f268ac49e4dd0c3c10445efafa1b2d356b170a)。此前来源、对话、交付及后续静态证据提交见[交付历史验收](WANTED_TURNIN_VALIDATION.md)。本文记录该已发布功能；文档更新本身没有重新构建或运行测试。

本片从显式可信的空闲玩家状态开始，由普通捕头原菜单实际执行接取，再完成取消或超时。它使用同一认证账号/本人角色、钱包、任务、背包和存档。官方Lua5.5.1通过保护桥执行已锁定的业务源；原GS可执行文件和原Lua VM没有运行。原默认demo与已存在的业务、训练、旧通缉对话/交付入口保持独立且保留。

## 已能完成的有限流程

1. 认证本人角色打开捕头菜单。源地图、开关、等级、时间、每日次数和冷却条件在各自原调用位置检查；网络请求只能使用服务器发出的不透明菜单/选项身份，不能指定函数、角色、地图、任务值或随机结果
2. 从明确的任务1100=0状态选择接取。原脚本实际进行姓、名、模板、位置四次抽样；普通表保留100姓行、100名行、36模板、329位置和44触发映射，不预选结果、不去重、不改变原顺序
3. 接取不扣费用；按原调用新增真实GDP(2,0,338)通缉令，建立服务器持有的计时器500和区域注册600。满包时AddItem普通失败返回仍按原脚本继续，不能把“任务已接受”显示成“通缉令一定入包”
4. 源取消确认与超时分别执行原效果顺序，包括任务、通缉令与声望变更。非负声望扣除min(声望,2)，负声望保持；二者的删除条件与资源清理顺序不能混同
5. 刷新、返回业务钱包、退出重连及关闭后重开存档均读取同一真实终态。旧请求、旧菜单和更换请求ID不能重放已接受操作、重复处罚或重复抽样

来源范围、表适配、显示整数兼容和仅关闭菜单的Task_Exit别名见[源边界说明](../../server-business/Online/WantedQuest/LifecycleSources/README.md)与[清单](../../server-business/Online/WantedQuest/LifecycleSources/manifest.json)。这些有限NEW适配均有标记；没有宣称原生表解析或旧Lua运行时等价。核心行为与限制另见[服务测试说明](../../tests/WantedLifecycle/README.md)。

## 生命周期单独模式：真实资源与CreateNpc停止边界

计时器500具有实际持有者、单调分配句柄、注册身份、运行状态及UTC起止时间。这里明确采用NEW的1800墙钟秒，包括离线时间；服务器后台轮询，并在重新启动后补处理已到期资源。到期身份先持久标为已触发，再执行TimeOut；进程中断不能授权重复处罚。原配置中的1800计数、timer400/TimeOut绑定是来源事实，原生计时单位、离线策略和回调顺序仍Unknown，不能把计数直接当成已证原GS秒数。

区域600持有选中的来源地图和已核实回调注册。只有服务器记录的实际权威地图变化能产生到达收据；当前已在目标地图、失败的移动或客户端声明都不能触发。收据持久保存真实转移、角色/档案代次、版本和注册身份，覆盖存盘或容量失败、到达后离开再重载。已到期超时优先，区域最多触发一次。此内部可信移动接缝不是客户端自由移动协议或全地图可达性证明。

在37f268a历史版本或当前未启用combat配置的生命周期单独模式中，真实到达调度进入源CreateKiller后，在未支持的CreateNpc处明确报错停止。不会返回假NPC索引，也不会假执行其后的task1105/寿命设置。已存在的计时器和安全取消路径仍可用。该历史片没有实际NPC出生、正式怪物战斗、死亡归属、经验、掉落或同伴生成；当前可选NEW世界模式已通过真实实体及死亡源验收，其边界和配置见本文顶部链接。

## 生命周期单独模式的启用与可信初始化

使用现有显式业务后端；参数由[BusinessEntry](../../server-business/Online/BusinessEntry.cs)定义。运行前需要已验证的保护桥、NPC业务数据、maps_s.pak，以及完整的WantedQuest数据根；LifecycleSources必须与TurnInSources、ItemSources等所需目录一同保留。所有来源身份校验通过才可用。

启动参数示例（替换绝对路径，使用已验证的构建产物）：

```sh
LD_LIBRARY_PATH=/absolute/path/to/verified-native \
  dotnet /absolute/path/to/Jianxia2.BusinessHost.dll \
  --business-data server-business/ModernLua/data/npc-learning \
  --maps /absolute/path/to/verified/maps_s.pak \
  --data-dir /absolute/path/to/owned-save \
  --wanted-lifecycle-data server-business/Online/WantedQuest \
  --port 9001
```

服务器仅监听loopback，原默认demo不因这些可选参数自动启用生命周期。已启用的旧通缉功能仍按其原参数使用；同一角色的WantedLifecycles档案与旧Wanted/WantedTurnIns档案互斥，不能叠加或覆盖。

初始化步骤：

1. 停止该存档的服务器，准备已归属账号的角色和可追溯的可信玩家状态。存档独占锁禁止第二实例同时导入
2. 用同一数据目录执行一次 `--import-wanted-lifecycle /absolute/path/to/trusted-player-state.json`，同时提供 `--wanted-lifecycle-data server-business/Online/WantedQuest` 和 `--maps /absolute/path/to/verified/maps_s.pak`；它是玩家状态导入，不是任务实例、目标、计时器、区域或随机结果导入
3. 导入必须明确提供任务0及1100–1115共17个值、访问码、36个非正任务监听槽、日历偏移与观察、性别、声望、验证变量观察及完整有限背包；现金来自已有角色钱包。空闲状态0可从原菜单接取；状态1、已分配任务对象和目标/触发资源导入均拒绝
4. 已明确观察的完成状态2可使用同一档案内的原交付入口；这仅验收既有完成状态交付，不证明新接取后已通过真实战斗完成。交付仍受[原交付规则与Unknown前提](WANTED_TURNIN.md)限制
5. 启动后登录、选中本人角色、打开捕头菜单并按实际服务状态操作。需要取消时先走源确认菜单；需要核验超时时保留资源等待服务器调度，客户端不能推进时钟或改任务

导入结构可参考[受控宿主样例](../../tests/WantedLifecycleHost/FixtureData.cs)与[存储类型](../../server-business/Online/WantedQuest/StoredWantedLifecycle.cs)。样例中的等级、任务、背包、known-nil及时间都是显式测试前提，不能复制成生产玩家初值。缺少玩家观察、原场景捕头身份/交互距离或目标实体绑定时继续标Unknown，不补默认值或宣称场景交互成功。

## 保存、失败与恢复

每次被接受的源调用先持久保存操作身份及版本，再对每个随机抽样/宿主变化保存待执行记录和实际结果。保存失败或源错误保留真实已执行前缀；不全回滚、不重跑Lua、不重新抽样、不补发奖励。回复分别反映脚本结果与保存结果；保存重试只写已有状态。服务器负责菜单/档案/角色代次与版本约束，客户端不掌握重放授权。

少数尚未成为活动任务的失败有精确、按入口区分的已执行前缀证明，可允许通过现有认证会话发出的新菜单选择恢复；旧请求仍已消耗。失败取消、超时、交付及其他已被隔离的终态操作不适用此恢复路径，重启或重新导入也不能绕过。

[共享快照预算](../../server-business/Online/SNAPSHOT_CAPACITY.md)在效果前检查完整8MiB序列化、各区增长及以后终态所需空间。每个仍可动作的任务保留64KiB全快照、64角色字节和32KiB生命周期元数据；新接取同时预留未来槽，超时和已确认取消可使用自己的槽，仍须保留其他角色的槽。新菜单可能因临时空间不足拒绝，而已接取任务的自动超时仍保有位置。没有活跃资源的完成状态2没有自动回调保留，新的交付可在效果前因容量拒绝。旧拥挤存档不倒推为已具备此前未执行的预留。

到达收据先于回调被保存；保存/准入失败不能丢掉已发生的转移或制造新的转移。资源和操作触发标记用于阻止重复副作用。恢复时先读取执行/保存状态与保留收据，处理已有保存错误；不能删除收据或反复重开请求来强行继续。

这些都是自有服务器的持久化策略。现有文件刷新/替换没有父目录fsync，不承诺断电保证；后台故障处置与存档重开验收不等于生产公网或任意崩溃条件通过。

## 37f268a历史阶段已记录的验收

[最终汇总](../../tests/WantedLifecycleHost/results/verification.json)记录于2026-10-06 08:34 UTC：9套全部通过，共3085断言。宿主与客户端最终重建均0警告、0错误；证据锁定169个源文件与32个二进制摘要，相关套件使用相同生产宿主/原生桥摘要。

| 验收层 | 结果 | 可核对证据 |
|---|---|---|
| 生命周期核心 | 368断言 | [核心报告](../../tests/WantedLifecycle/results/report.json) |
| 真实认证TCP与后台调度 | 21场景 / 464断言 | [宿主报告](../../tests/WantedLifecycleHost/results/tcp-final/report.json) |
| Godot脚本消息边界 | 212断言 | [边界报告](../../tests/WantedLifecycleHost/results/client-envelope.json) |
| 真实服务器→Godot生产控制器 | 取消47 + 超时43 = 90断言 | [取消](../../tests/WantedLifecycleHost/results/live-release/cancel/controller.json)、[超时](../../tests/WantedLifecycleHost/results/live-release/expiry/controller.json)、[运行汇总](../../tests/WantedLifecycleHost/results/live-release/runner.json) |
| 旧有限交付服务 | 352断言 | [最终汇总中的WantedTurnIn](../../tests/WantedLifecycleHost/results/verification.json) |
| 旧业务/NPC/经济/传送/训练 | 20场景 / 683断言 | [业务回归](../../tests/WantedLifecycleHost/results/regressions-passed/BusinessHost.json) |
| 旧通缉对话服务 | 443断言 | [对话回归](../../tests/WantedLifecycleHost/results/regressions-passed/WantedDialogue.json) |
| 旧通缉TCP | 12场景 / 323断言 | [通缉TCP回归](../../tests/WantedLifecycleHost/results/regressions-passed/WantedHost.json) |
| 旧交付TCP | 12场景 / 150断言 | [交付TCP回归](../../tests/WantedLifecycleHost/results/regressions-passed/WantedTurnInHost.json) |

源层另有[12组/2699断言](../../tests/WantedLifecycleSource/results/source-report.json)，覆盖11原文件身份、329位置、四次抽样、完整32调用接取顺序及各失败前缀；另行记录的交付源与桥回归为469及493断言。这些源层数不重复计入上述9套/3085。源夹具证明源顺序，真实调度、背包和保存由宿主套件证明。复现步骤见[源测试说明](../../tests/WantedLifecycleSource/README.md)和[宿主/真实Godot说明](../../tests/WantedLifecycleHost/README.md)。

真实Godot取消/超时验收通过生产BusinessMain与GameConnection连接独立真实服务器，并检查终态磁盘重开、回到原钱包与重连。时间推进仅在宿主测试进程中，不是网络权限。212断言的独立消息边界夹具与真实TCP证据明确区分。已导出的控制器报告不包含测试凭据或不透明菜单令牌，临时私有夹具目录已清理。

37f268a历史片是无绘制控制器验收，没有实际UI、原素材、字体、模型、截图、鼠键或渲染目标验收；不能把既有训练动画或泉州展示算作该历史片成果。后续[NEW世界模式](WANTED_COMBAT_VALIDATION.md)另有真实目标／HP／死亡及实际Godot渲染证据，使用明确NEW属性和显示映射。完整原伤害／死亡归属／掉落、原模型对应、完整地图玩法与未知生产绑定仍待实现或证明；原GS、暂停的NPC column16与Lua4运行时分支没有恢复。
