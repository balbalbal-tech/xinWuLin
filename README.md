## 默认测试入口（2026-10-30）

只需先运行 `server.bat`，再运行 `client.bat`；默认泉州、31图配置、战斗、手动升级，不需要下面的旧独立模式参数。当前默认使用 **schema12 新存档**。统一来源对白／击杀任务后端和原任务窗口已接入普通存档。当前配置1204、1205、1207、1208，仍逐项执行来源职业、等级、前置、目标与一次奖励约束；配置存在不等于所有任务已实测。1204→1205 完整 Main 链已在合法新建 Career2 的受控测试中分四段验证（295／259／70／247 项检查）：原任务窗口接取、对白末页确认、三只来源怪物实际击杀，以及明确提交；中途自然死亡后通过原复活窗口恢复，唯一奖励分别为70和200，累计270经验。四段沿用同一版本的存档克隆与 Client d6459d／Host 746115，未迁移旧版存档；不将检查项数当成不同功能数。默认仍为 Career1，尚无公开职业创建选择界面，不能因此宣称默认角色已可接1204或全部NPC任务可执行。职业、等级、前置和一次奖励检查不取消。

本轮默认目录为 `runtime/saves-new-world-ordinary-generic-talk-kill-schema12-v2`，与上一版对白任务目录分开；不迁移、不重标旧档。任务窗口可显式“重新核验”，只读取当前任务状态，不自动完成、发奖或解除结果未确认的操作锁。原任务追踪 HUD 现在展示最近一条经服务端 Inspect 核验的活动／待交付任务与“上次核验”进度。点击行只请求重新核验，仍需接近原 NPC，离远会禁用；普通走路不会清掉已显示任务，死亡、换图或换角色会退休旧显示。收到匹配的已完成／未接取状态后清行。尚无野外实时进度推送，也不把行点击冒称已恢复原版自动寻 NPC。普通模式已默认协商权威移动状态，仍只需两个 BAT，并应同步更新客户端与服务端。云端已通过原 Business 场景的默认协商、连续换目标与到达停止验证；配套候选另测原传送点跨图和自然死亡复活，尚未在 Windows 实测；减轻途中动画闪停和重复等待，不外推位置。网络没有新位置时仍可能短暂停住，首次收到移动状态的同帧也可能尚未切换动画，不宣称所有卡顿消失。旧客户端不请求该状态时仍走原流程；新客户端请求新字段不保证兼容旧服务端。

普通原生导航地图的怪物显示已默认逐段播放服务端准入的追击路径，减轻每包直接跳位置；不预测未知路段、不提速、不改变最新权威坐标或命中距离。默认原 Business 场景已验证一次攻击、追击与自然死亡复活；同源显式启用候选另验证显示滞后时再次点击怪物仍按权威位置接近再攻击。显示会落后于最新权威点，等包时仍可能停步；新全量生命／姿态状态仍会保守重建显示。已另修复单怪受击时重复清空其他怪物显示队列的问题，并完成真实双怪对照；仍不能宣称所有多怪场景均平滑。

下方可选旧模式说明保留用于开发回归，不是普通游玩的必需步骤。

## 可选：配置驱动的来源对白任务族（NEW，新人物）

普通 `server.bat` / `client.bat` 仍默认泉州25；原 `-GenericTalk1204` 独立入口保留。新 `-GenericTalkFamily` 只在地图1启用一个通用任务窗口，不与 FieldAI、玩家生命或旧1204模式混用，不新增 BAT。

来源配置在 `config/new-configured-world/talk-family-source-deployment.v1.json` 与 `talk-family-source-dialogue.v1.json`。当前包含1204、1207，分别绑定各自真实发布/核验NPC和条件页；职业、等级、源页末ACK及一次奖励均由服务端核验。相同对白文字不能代替另一个 QuestId 的确认；打开或关闭窗口不完成任务。

先将 `talk-family-fresh-career2.new.v1.json` **复制**为自己的 `runtime/talk-family-career2.enabled.json`，只在该副本把 `enabled` 改为 `true`；发布文件保持禁用。然后在项目根目录使用相同源配置与一个单独新人物目录：

```bat
server.bat -GenericTalkFamily -GenericCreation runtime/talk-family-career2.enabled.json -GenericDeployment config/new-configured-world/talk-family-source-deployment.v1.json -GenericDialogue config/new-configured-world/talk-family-source-dialogue.v1.json -SaveDirectory runtime/talk-family-career2-local
client.bat -GenericTalkFamily -GenericDeployment config/new-configured-world/talk-family-source-deployment.v1.json -GenericDialogue config/new-configured-world/talk-family-source-dialogue.v1.json -SaveDirectory runtime/talk-family-career2-local
```

两 BAT 已固定 All31/ManualLevel/来源动作开关，不重复添加。`GenericCreation` 仅服务端使用，客户端不能自报职业或角色ID。若测试Career3，改用 `talk-family-fresh-career3.new.v1.json` 的已启用副本，并为两端选择另一个新目录；不要修改已有角色。这里的职业位掩码和fresh选择是明确NEW规则，非原GS职业恢复；当前Career2满足1204、Career3满足1207，不能借配置选择绕过其它任务条件。

窗口分别显示**任务族累计获得经验**与**同一存档根的当前可用经验**，手动升级消费后两者可不同，不存在第二套经验账本。完整自身来源条件页需主动末页确认，再明确提交；所有权限/保存恢复/重复奖励仍由服务端同一根处理。当前 family 仅配置地图1、不开放跨图，这不代表其他已接入地图缺少资源。新任务窗口仅执行已配置且由服务端核验通过的任务；既有1201/1202/1203继续使用各自独立核验入口，其他未知或未实现的来源菜单不因此获得执行权限。

本入口已通过完整Client/Host编译，以及最终组合服务端下两个新人物职业的真实Main/UI验证（每职业104项、另16项外层检查）；详见[本轮验证报告](docs/qa/NEW_SOURCE_TALK_FAMILY_TWO_CAREERS_20261028.md)。Windows BAT/PowerShell未在云端实际执行。不会自动重置、删除或迁移任何存档。

## 源任务1204：可选的新人物测试

普通两 BAT 默认仍从泉州（地图25）进入。若明确测试 NEW Career2 / schema8 的源任务1204，依次运行 `server.bat -GenericTalk1204`、`client.bat -GenericTalk1204`，不重复添加 BAT 已固定的 All31/ManualLevel 开关。此入口使用独立新人物目录，不重置或迁移旧角色；真实玄慈→玄晦、完整条件对白末页确认后，明确提交仅奖励70经验一次。职业字段采用 NEW 位掩码约定，不冒称原 GS 语义。

新目录、源配置、操作步骤及验证边界见 [source1204 新人物测试说明](docs/qa/generic1204-fresh-entry.md)。Windows BAT/PowerShell 实际运行未在云端验证。

## 当前 Windows 启动：只用 server / client（2026-10-30）

项目根目录只保留 `server.bat` 和 `client.bat` 两个启动入口：先双击 `server.bat`，等待监听成功，再双击 `client.bat`。不再选择菜单；默认就是原菜单 **28** 的当前测试模式：31 图配置＋战斗＋源动作＋手动升级。仍需 Windows x64、.NET 8 SDK 和 Godot 4.6.3 **.NET 版**；首次启动会构建。

- 两端直接调用原 `scripts/Start-ConfiguredWorld.ps1`，固定传入 `-All31Combat -All31SourceMotion -ManualLevel`；没有切到其他开发候选。
- 默认端口仍为 **9007**，保存目录改为 `runtime/saves-new-world-ordinary-generic-talk-kill-schema12-v2`，令牌文件仍是 `all31manuallevel.access-token`。本版默认使用 **schema12 新人物**，不导入、迁移、重置或删除 schema11/更早旧档；显式指定的 SaveDirectory 不会被覆盖。首次角色默认从泉州（地图 25）开始。
- 普通怪受有效攻击后按 **NEW 临时规则**独立追击和反击；每200毫秒公平处理有界位姿批次，每步最多0.4米，来源出生点范围12米。遇障可尝试有界合法绕行；无合法路径则停止，不穿墙、不自动回血。玩家死亡、重连和跨图会退役旧追击，重连不会恢复双方血量。这不是原GS AI/碰撞半径的完整还原。见[绕障范围与对照](docs/qa/ordinary-bounded-detour-20261030.md)。
- 当前31个配置地图已有真实客户端进入、移动和NEW传送使切图检查，原传送点25→8及2→3另有实际输入验证；168/170是实验point-road且源人口为空。演员可见节点不等于GPU逐像素审查，最小云端资源闭包仍使用部分无赖占位；Windows BAT/GPU画面、全部原模型和全部NPC任务并未因此验收。
- 不要同时启动占用 9007 的旧模式。底层 PowerShell、内部构建/测试助手和历史资料保留；历史文档里已删除的 `Start-*.bat` 仅是旧入口说明，不再是当前启动指引。

可从命令提示符传递原脚本支持的参数（服务端和客户端自定义端口必须一致；只在已有成功构建时使用 `-NoBuild`）：

```bat
server.bat -NoBuild -Port 9007
client.bat -NoBuild -Port 9007 -Godot "C:\Game Tools\Godot_v4.6.3-stable_mono_win64.exe"
```

脚本以 BAT 所在项目目录为工作目录；含空格的路径须加双引号。双击启动失败时会保留窗口供阅读。脚本/非交互调用前设置 `set XINWULIN_NO_PAUSE=1`，失败就不暂停并原样返回非零退出码；从其他 BAT 调用时使用 `call server.bat ...` / `call client.bat ...`。不要重复传入已固定的模式参数；这是启动入口精简，不新增玩法、存档格式或 Windows 实机验收结论。

### PowerShell 启动安全范围

这两个 BAT 使用 `-ExecutionPolicy Bypass` 启动 PowerShell：本次会话及继承该设置的子会话不再受执行策略的拦截/警告（包括签名要求），并非只对某一个脚本放行，因此仅运行已审阅、可信的项目副本。不更改 `CurrentUser` / `LocalMachine` 的持久策略或注册表；组策略仍优先，受管设备若继续报策略错误，应交由管理员处理，不继续降低策略。存档和游戏参数不变。这是经用户明确许可的进程级启动调整，不代表 Windows 启动已经通过实测。参见 [微软执行策略说明](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_execution_policies?view=powershell-5.1)。


### 可选 NEW 原型策略 v2（默认关闭，与旧 FieldAi v1 互斥）

旧 `-FieldAi -FieldAiConfiguration ...` 仍是原来的 **40 个无赖 v1 实验**，不会自动升级。新入口仍用现有 `server.bat` / `client.bat`，不新增 BAT；只有明确 `-FieldAiV2` 才选择新模式，不能同时传 `-FieldAi` 或旧 `-FieldAiConfiguration`。

先把 `config/new-configured-world/field-prototype-policy.new.v2.json` 复制到 `runtime/field-prototype.enabled.v2.json`，在自己的副本里只将 `enabled` 改为布尔 `true`，不要改发布的默认关闭文件。两端从项目根目录分别启动：

```powershell
.\server.bat -FieldAiV2 -FieldAiPolicy "runtime/field-prototype.enabled.v2.json"
.\client.bat -FieldAiV2 -FieldAiPolicy "runtime/field-prototype.enabled.v2.json"
```

- 当前示例策略仅地图 **3**：40 个源原型 1183 + 47 个源原型 1184；完整 164 个源怪物/生命记录保持，不将展示分片当作新的权威实体。仅这些策略选中的怪物参加 NEW 追击/提示，不能称为原 GS 技能或 AI 恢复。
- 原型 **1184 保留源 model4050 身份，但明确使用无赖占位展示**；并未恢复原 `monster_10011` 模型/动作。v2 展示按完整分片接收，缺片不移动实体；这不等于全图视觉或网络稳定性已经验收。
- 两端使用同一份策略语义；客户端本地路径不是授权凭据，服务端自行读取并验证自己的策略。规则变更会改变策略/运行域身份；换新独立目录测试，不重用旧普通/v1 或另一策略的存档，不自动导入、重置、迁移。
- 默认目录为 `runtime/saves-new-world-map3-prototype-field-v2-schema5`。若另外明确启用玩家受伤，则改用 `runtime/saves-new-world-map3-prototype-field-v2-player-health-schema5`；这只是分隔测试目录，不宣称玩家 HP 已持久化或保存格式升级。服务端保存标记使用其自行计算的运行域身份，不用客户端提供的策略字符串代替。
- **v2 不会自动开启玩家受伤或 NPC 状态。** 若要会话 HP100 / 接触伤害10，仍先另存并启用 `player-health.new.v1.json`，再在上面两条命令各追加 `-PlayerHealth -PlayerHealthConfiguration "runtime/player-health.enabled.json"`；若需要只读 NPC 状态，可各追加 `-NpcStatus`。玩家 HP 仍是下节说明的 NEW 临时规则。
- 两端的端口、自定义保存目录和所选模式须一致。首次拉取本批变更不要加 `-NoBuild`。配置在存档开写之前由服务端完整校验；默认入口、仅 NPC、旧 v1 的行为不变。

BAT / PowerShell 本段仅做静态参数检查，**未在 Windows 执行，不宣称真实窗口操作、GPU 像素或原版全图玩法已验证**。

### 可选 NEW 玩家受伤实验（默认关闭）

**不加下列开关时，原来的 31 图入口、仅 `-FieldAi` 的无受伤实验、仅 `-NpcStatus` 的只读状态都不变。** 不增加 BAT；仍使用根目录 `server.bat` / `client.bat`。

要单独测试玩家受伤，先把这两份发布配置复制到自己另存的文件，分别只把 `enabled` 改为布尔 `true`（不要修改原文件）：

- `config/new-configured-world/monster-contact-cue.new.v1.json` → `runtime/field-contact.enabled.json`
- `config/new-configured-world/player-health.new.v1.json` → `runtime/player-health.enabled.json`

在项目根目录的 PowerShell 中，先运行服务端，监听成功后在另一窗口运行客户端；两端必须同时明确开启相同模式：

```powershell
.\server.bat -FieldAi -FieldAiConfiguration "runtime/field-contact.enabled.json" -PlayerHealth -PlayerHealthConfiguration "runtime/player-health.enabled.json"
.\client.bat -FieldAi -FieldAiConfiguration "runtime/field-contact.enabled.json" -PlayerHealth -PlayerHealthConfiguration "runtime/player-health.enabled.json"
```

- 该实验限地图 **3**，禁止跨图。只有 `-PlayerHealth` 才额外启用玩家 **会话生命 100 / 每次有效当前接触伤害 10**；这是 NEW 临时玩法，不是原 GS 数值、攻击前摇或动画命中时刻恢复，也不从怪物展示提示自行推导伤害。
- 死亡后不能移动、攻击或执行任务；点击明确的复活按钮后，仍须等服务器新地图/实体/生命状态及本地末页确认写入完成才恢复操作。失败或未确认不会当作已经复活，不自动重试复活。
- 返回地图 3 的配置入口；重连满血、不扣经验/物品也是 **NEW 规则**。玩家 HP 不写入角色存档；怪物 HP/生命周期及原任务存档机制不改。未声称原版出生点或全图可玩。
- 默认改用独立目录 `runtime/saves-new-world-map3-player-health-schema5-v1`；两端自定义 `-Port`、`-SaveDirectory` 时必须相同。首次请使用新目录，不指向普通默认存档；脚本不会导入、删除或迁移旧档。后续同模式存档可继续使用。
- `-NpcStatus` 仍是另一个可选开关，不会被自动打开；如需只读任务状态，两端各追加它。状态文字不授予接取/提交权限。
- 两份配置必须显式存在、启用且通过服务端完整结构/策略检查；服务端在打开或创建存档前校验。客户端只发送模式协商，配置路径不作为服务器授权凭据。不要用 `-NoBuild` 跳过更新后的首次构建。

云端只验证了对应 C# 组件/受控引擎或网络边界；本段 BAT/PowerShell 参数仅做静态检查，**没有宣称 Windows 启动或实际窗口点击已验收**。

---

# NEXT任务日志候选（独立于已验发布）

原任务窗口已接入普通角色的服务端任务记录；支持当前泉州任务人物导航，不自动接取或交付。来源、NEW差异与测试边界见 [任务日志](docs/TaskJournal/README.md)。

# NEXT普通仓库候选（独立于279–282已验发布）

本目录在已冻结279–282源码上加入NEW24格真实物品仓库；[来源、安全测试及图形验收状态](docs/OrdinaryStorage/README.md)。原7003仍待证，旧805未改动。

# 新武林 · GS 静态重建与 Godot 客户端

## 普通角色生活制作增量（2026-10-08）

原F5生活页的窝头制作、权威精力/真实背包、防重与中断退款见 [来源、NEW差异和验收入口](docs/OrdinaryCrafting/README.md)。本增量提供任务282的制作前置，不代表单独完成282任务链或全部原版技能。

## 当前方向（2026-10-05）

当前目标是利用原 GS 配置、脚本和已确认逻辑，构建自有 C# 服务器，使玩家可见功能、数值和行为保持一致。全部功能进入覆盖清单，不把约90%相似理解成可以省略功能；不再要求旧类名、函数名、内存布局或旧 Lua 版本一致。采用官方 Lua 5.5.1 迁移业务脚本，未知规则明确待证，原 GS 程序仍不运行。

- [现代 Lua 业务链：任务、背包、NPC学习与独立持久化](docs/server-behavior/README.md)
- [迁移计划与原文证据](docs/server-behavior/MODERN_LUA_MIGRATION_PLAN.md)
- [玩家可见功能覆盖矩阵](docs/server-behavior/FEATURE_COVERAGE.md)

独立业务链已包括派生鱼怪OnDeath入口和来源绑定的李丰收学习桑耕对话；未声称该原任务已部署启用、完整NPC战斗或游戏客户端已接通。历史逐函数重建资料与已发布功能保留；既有两个平台暂停分支不因路线调整而解除。

- [基础模块计划与边界](docs/gs-reconstruction/README.md)
- [完整服务端启动尚缺哪些真实依赖](docs/gs-reconstruction/STARTUP_READINESS.md)
- [已实现的 GS 基础代码、查询入口与逐项测试](docs/gs-foundation/README.md)
- [已保存的 GS 静态分析报告、转写与测试](docs/gs-static-recovery/README.md)
- [worlddb 依赖审计与来源纠正](docs/native-runtime/WORLDDB_DEPENDENCY_AUDIT.md)
- [暂停工作的无执行副作用恢复资料](docs/recovery-history/2026-10-03-suspended-client-reference/README.md)

`worlddb.bin` 及其导出 JSON/CSV/缓存关系不再作为服务器权威。此前 `unity-source` 的 NPC、1201/1202 任务与技能是历史客户端数据重建 fixture，尚未对齐 GS；原 Unity UI/美术可独立保留。旧功能与原始输入未删除，但其测试不能当成当前 GS 兼容证明，旧运行命令不是新静态主线的验收入口。

## 当前可运行的 GS 配置入口

`server/GS/` 是当前逐项恢复的独立 .NET 基础模块；`tools/GsConfigInspect/` 是可运行的原配置查询入口。它可读取显式提供的原 PAK/INI、泉州 region、NPC 定义及脚本启动表，显示来源、哈希与未恢复边界。修改显式 loose 配置会改变实际查询结果。

`tools/GsNpcPoolInspect/` 另提供[实际池生命周期入口](docs/gs-foundation/npc-pool-cli/README.md)：显式读取 2000 槽部署配置，构造首块 199 个真实对象，或验证全部 1990 个可用槽及释放。模板首字段、Momentum General 和 Lua 栈/字符串/关键字等独立模块的完成范围见基础阶段索引。

另有[实际回环连接入口探针](docs/gs-foundation/raw-ingress/README.md)，能打开自己的临时回环监听器并验证真实流、连接池和原始帧的生命周期；不会验证或解码应用消息。

这些入口尚不启动登录、世界实体或 Lua 脚本，`ServerReady` 始终为 false。原文件绑定、运行命令和完整回归见 [配置入口](docs/gs-foundation/bootstrap/README.md)、[NPC 查询](docs/gs-foundation/npc-inspection/README.md) 、[脚本配置查询](docs/gs-foundation/script-inspection/README.md) 和 [原坐标点查询](docs/gs-foundation/point-inspection/README.md)。包、原 GS 可执行文件及凭据不在这些新模块的提交中。

## 历史 Godot 联机基线

以下截图、玩法说明与测试数字描述此前 Godot 开发基线及其边界，不是新 GS 基础模块的当前完成度。新模块只按各阶段报告中的独立测试验收。

从用户提供的 Unity 客户端迁移原始场景、人物、骨骼动作与界面素材，并配套独立 C# 服务端。缺失的服务端玩法采用新设计的规则；不是原始商业服务器的兼容替身。

> 可玩的联机开发版本：29 张地图、3 种战斗流派、角色成长、经济、副本与多人社交。已在云端 Linux 实测，仍不是面向公网运营的商业成品。

## 实机画面

![泉州原生场景](docs/screenshots/quanzhou-world.png)

![原生战斗与成长](docs/screenshots/world-combat.png)

![行囊与装备](docs/screenshots/inventory.png)

## 历史基线已验证

- 29 图原生渲染巡检：585 条检查，全部地图实际截图并逐张目视复核
- 真客户端界面/输入与真实 TCP：209 条检查，含重启存档、经济、副本、社交交易和封存恢复
- 独立服务端：29 个快速场景、2,409 条断言；另有真实计时超时场景
- 75 个原环境音源：694 条独立检查，原音频解码、距离音量、静音和资源释放
- 干净 Git 检出、全新 Godot 导入及正式启动脚本：198 条游戏/重启存档检查通过，跟踪文件保持干净

这些是本地开发验收，不是公网运营、万人容量、原服务器协议全兼容或移动端认证。可复现测试与已保存证据见 `docs/`、`tests/` 与 `client/QA/`。

## 历史基线工程

- `client/`：Godot 4.6.3 .NET 客户端，原始 2.5D 场景 + 骨骼角色
- `server/`：独立 .NET 8 TCP 服务端，权威地图、战斗、库存与存档
- `shared/`：双方共用的有界帧编解码与明确版本化协议
- `tools/`：原 Unity 资源的可重现转换工具
- `tests/ProtocolServerTests/`：独立真实 TCP 回归
- `client/QA/`：可选引擎内界面/输入与真实服务端集成测试
- `docs/`：玩法规则、协议、资源缺口及验收证据

## 历史基线启动

`server/Program.cs` 及下面的启动脚本运行的是历史演示（legacy demo）fixture。其 `ready:` 日志只表示该演示入口已启动，不表示当前 GS 静态重建达到 Ready；完整 GS 尚未就绪。帮助与运行日志均明确标注 legacy demo，原有参数、默认值和启动行为保持不变。

需要 .NET 8 SDK 和 Godot 4.6.3 **.NET 版**。普通 Godot 编辑器不能运行此 C# 工程。首次扫描/导入数万个原始资源可能需要十几分钟，取决于磁盘与 CPU；之后启动会快得多。

Linux（实际验收平台）：

```bash
export GODOT_BIN=/path/to/Godot_v4.6.3-stable_mono_linux.x86_64
./scripts/run-local.sh
```

也可分开运行：

```bash
./scripts/run-server.sh
./scripts/run-client.sh
```

Windows 的准备脚本：

```powershell
./scripts/Run-Server.ps1
./scripts/Run-Client.ps1 -Godot 'C:\Godot\Godot_v4.6.3-stable_mono_win64.exe'
```

这些脚本不包含测试账号或密码。首次在客户端创建自己的本地测试账号，不要复用真实密码。正式用户存档在 `runtime/saves`，运行日志在 `runtime/logs`；均被 Git 忽略。

当前交付可打开运行的工程源码与资源，实际验收环境是云端 Linux。Windows 脚本和其他平台不能等同于已运行验证；不附已验证的 Windows/手机安装包。

## 历史基线已实现玩法

- 账号注册/登录、四个活动角色名额、四种角色外观、可恢复的角色封存
- 29 图传送、原场景动画、服务端寻路、骑乘、营地安全和死亡复活
- 3 种流派与 3 个基础技能、等级/技能成长、掉落拾取、每图狩猎任务
- 武器/护甲/饰品、NPC 买卖、材料与银两强化、背包与存档
- 单人或小队的三波首领副本、断线/重启继续、每人奖励防重复
- 世界/私聊/小队频道、好友、最多四人小队、双方确认的物品/银两交易

公会、拍卖、摆摊等在源客户端也只有未完成的发送器/数据/界面片段，未包装成可用功能；详见 `docs/SOURCE_FEATURE_BASELINE.md`。

## 操作

- WASD / 方向键：移动；点击地面：自动寻路
- 点击敌人或 Tab：选择目标；1 / 2 / 3：技能
- 4：自动普攻；R：骑乘 / 下马；E：拾取；F：与最近 NPC 交谈
- I：行囊；M：地图传送；J：任务；K：武学；O：侠友 / 小队 / 交易
- Enter：聊天；Esc：关闭当前面板；鼠标滚轮：缩放
- F12：把当前实际游戏画面保存到 Godot 用户目录的 `evidence/`

## 内容与边界

已转换 29 张依赖完整的地图及其活跃场景动画、道路三角形和中文目录。原始仓库另有 14 张地图缺失资源，不能计为完整可用地图。角色管线输出 1,530 个 glTF 资源，包括完整人物、怪物、NPC、坐骑、衣件与武器；这不等于 1,530 个完整独立角色。

导航使用原道路三角形，尚未解码 Unity 原生 NavMesh 的完整障碍数据；某些装饰物的通行或遮挡可能与原版不同。泉州府北另保留 1 个原数据无纹理格子的明确警告，不用生成图案掩盖。

具体缺口、来源与验证见：

- `docs/FEATURE_MATRIX.md`
- `docs/MAP_CONVERSION.md`
- `client/assets/characters/README.md`
- `client/assets/maps/failed-maps.json`
- `client/assets/characters/manifest.json`
- `docs/QA_NETWORK.md`、`docs/QA_CLIENT.md`

默认服务端只监听回环地址，仅用于自己的开发测试。公网部署、真实付费账户、生产负载与 TLS 运维尚不在本次云端验证结论内。任何对外监听都应由运营者显式配置并先补齐安全部署措施。

## 来源

Unity 基线固定于 `balbalbal-tech/jianxia2` 提交 `10997606fbcb870f23762487239e6a5fa9f7db72`，原仓库保持不变。`balbalbal-tech/gs` 仅做静态资料参考，未运行其 Linux 可执行文件。此仓库不额外授予原始美术、字体、音频或第三方代码的开放许可；保留来源信息，供用户在其授权范围内使用。

## 2026-10-08 ordinary novice hunting candidate

This candidate extends the frozen cumulative baseline with ordinary story279–282, a finite ten-rabbit/five-tail NEW encounter, actual death→pickup→consumption receipts, original百晓生 contact resources and dialogue, and receipt-backed窝头 crafting integration. It preserves actual earned ordinary progression. Source283/faction travel, GS204 and302 remain disabled pending the original scene work. See `docs/NoviceHunting/POLICY.md` for source facts, explicit compatibility differences and the current validation record.

Enable this slice alongside the existing261–278 options using `--novice-hunting-data server-business/Online/NoviceHunting/Resources`, `--ordinary-crafting-data server-business/Online/OrdinaryCrafting/Resources`, the existing ordinary-growth source options and the matching ordinary-growth native bridge. No player inventory, EXP or level is initialized for demonstration. The full earned endpoint is10/358EXP/28potential/900copper after actual manual upgrades, never an imported profile.

## 显式 NEW map3 全164身份实验（Field V3，默认关闭）

此项与 `-FieldAi`（v1）和 `-FieldAiV2` 互斥，不改变普通 `server.bat` / `client.bat` 默认入口，不新增 BAT。完整164来源/健康/姿态中，156采用明确 NEW 追击/反击规则，8个门派练功木桩静止、没有攻击绑定，仍可被玩家攻击。来源1186保留不重生标志。不是原版AI、技能等级、伤害公式或全31图玩法恢复。

仅40个原型1183使用已验证原无赖模型；其余124个保留原名称、原型及模型身份，但显示明确无赖占位，**不是原模型恢复**。六片32/32/32/32/32/4齐全后才发布姿态，半帧不移动角色。

复制 `config/new-configured-world/field-prototype-policy.new.v3.json` 到独立文件，只在副本将 `enabled` 改为 `true`；发布文件保持false。两端使用同一副本和相同语义配置：

```powershell
.\server.bat -FieldAiV3 -FieldAiPolicy .\runtime\field-v3.enabled.json
.\client.bat -FieldAiV3 -FieldAiPolicy .\runtime\field-v3.enabled.json
```

默认使用独立 `runtime/saves-new-world-map3-full-roster-v3-schema5`；若再显式加 `-PlayerHealth -PlayerHealthConfiguration <enabled副本>`，默认目录另为 `runtime/saves-new-world-map3-full-roster-v3-player-health-schema5`。`-NpcStatus`也仍须独立选择。HP100/接触伤害10是会话 NEW 规则，死亡须完整入场ACK及有效复活证明后恢复输入，不是原版平衡；重连满血、不扣经验物品的边界不变。

实际存档标识绑定 v3 domain 身份；旧v1/v2/普通存档或变更策略不迁移、不重置、不混用目录。`-SaveDirectory`自选时也必须使用对应策略的新目录。客户端/服务端严格解析仍是权威，PowerShell仅做便捷预检。

已完成真实程序集组件与本地TCP受控验收：六片/完整164、木桩受击仍静止无攻击、动态怪死亡/真实30秒重生、HP死亡及明确复活、v1/v2/普通旧模式隔离。头less Actor57项与TCP41+24+30项各有独立范围；不代表Windows运行、GPU画面、原版AI、全地图地形或每个原型完整生命周期全部验收。启动脚本仅静态验证，尚无Windows执行声明。

## 显式 NEW 配置野外地图组（Field V4，默认关闭）

仍用现有 `-FieldAiV4 -FieldAiPolicy`，与其他 Field 选项及 Generic1204 显式互斥；不新增模式版本或 BAT。配置改为 `maps[{mapId,rules}]`：必须保留地图93，可选择加入9/39。完整原来源数量分别为55、181、254；9与39各含4个静止且无攻击的来源木桩。客户端分别等待完整2/6/8片，不按接收数量猜完整名单。保留原身份；已验证模型绑定或明确占位均不代表恢复原GS AI/技能伤害。

复制 `config/new-configured-world/field-prototype-policy.new.v4.json` 到独立副本，只在副本设置 `enabled=true`，双端使用同一语义配置；发布文件默认false。普通两BAT仍出生泉州25，此显式测试默认出生93，可用 `-StartMap 9` 或39选择已配置成员：

```powershell
.\server.bat -FieldAiV4 -FieldAiPolicy .\runtime\field-v4.enabled.json
.\client.bat -FieldAiV4 -FieldAiPolicy .\runtime\field-v4.enabled.json
```

无玩家受伤的cue-only模式，可通过本图真实传送NPC或明确NEW「四海传送使」，步行到1.8米内并等待服务器确认后在已配置成员之间移动。不是世界地图远程传送，不开放未配置地图；原GS传送规则尚未恢复。另加下节玩家生命选项后，双端必须明确协商健康转图能力；仅在已配置地图间完成真实导游接触、目标完整入场确认与健康转图证明后换图，生命值不会因Travel回满。同图门户仍不开放。NPC状态仍为独立选项。

cue-only默认新目录为 `runtime/saves-new-world-map-bundle-v4-schema5`。测试请新建人物，必要时两端传相同 `-SaveDirectory` 新路径；不会删除、导入、迁移或重置已有存档。当前版本自己的保存恢复、同root XP及owner/重放约束仍生效。保留历史V4协议/profile命名不代表旧配置兼容；不再接受旧单 `mapId` 文档。

PowerShell只是便捷预检，实际双端严格来源解析、bundle/member身份和服务端门禁才是权威。脚本未在Windows执行；组件或本地网络验收不等同GPU画面、全部NPC可达或各原型全生命周期验收，具体范围见本次QA。

## NEW 配置地图玩家生命（map-owned V2，显式选择）

先新建测试人物/使用新目录。复制 `config/new-configured-world/player-health.new.v2.json` 为独立文件，仅将副本 `enabled` 改为 `true`；仍需启用的Field V4策略副本。根BAT已固定三个基础开关，不要重复传。

```powershell
.\server.bat -FieldAiV4 -FieldAiPolicy .\runtime\field-v4.enabled.json -PlayerHealth -PlayerHealthConfiguration .\runtime\player-health.v2.enabled.json
.\client.bat -FieldAiV4 -FieldAiPolicy .\runtime\field-v4.enabled.json -PlayerHealth -PlayerHealthConfiguration .\runtime\player-health.v2.enabled.json
```

两端明确协商 `NEW-map-owned-session-hp100-contact10-v2`，只按服务器实际当前地图owner的许可接触事件扣血；V4同一连接转图另须双端 `PlayerHealthTransferEnabled=true`。100HP与按原型接触伤害是NEW临时规则，不是原版技能数值；模式名称中的 `contact10` 仅保留其初始/默认命名，不是第二个伤害设置。

健康配置中的 `prototypeDamageRules` 必须精确覆盖当前Field bundle中所有可主动攻击的原型/来源模型组合；发布9/39/93三图示例共有15组，完整默认表已在配置中列出。静态无攻击木桩不应配置接触伤害；若主动删去成员地图，伤害表也须与所选实际来源集合一致，服务端在打开/创建存档前严格校验。每行 `damage` 是1–100整数，发布默认值全部10。旧的全局 `contactDamage` 字段已删除：不要与新表同时填写，也不会被静默忽略。只由服务器读取此伤害表，客户端不传伤害数值。致死实际扣减为配置值与剩余生命的较小者，不扣到负数。

**伤害时序仍由服务器健康配置唯一选择。** 发布的 `player-health.new.v2.json` 保持默认 `damageTiming: "NEW-instant-current-contact-not-original-windup"`，没有自动开启延后命中。仅 V4 的 enabled 副本可显式改为 `"NEW-source-policy-windup-current-contact-impact"`：起手发一次展示 cue、不扣血；等待对应原型 Field 策略的 `attack.windupMilliseconds`，期间怪物暂时保持当前位置；到期重新检查当前 owner/生命/范围与导航线段，玩家离开当前接触范围可以躲开。到期超过250ms的未处理事件直接丢弃，不补多次攻击；这是NEW临时规则，不是原GS时点。原型伤害表、range/CD仍各只有原来的权威来源，冷却从起手计（落空也计），recovery仍是展示时序。相同配置在真实Join、Travel及显式Revive的新controller重新绑定；旧图/旧生命intent退休，转图不回血。map3旧模式不接受该时序选项。启动日志按实际选择显示即时或windup，客户端只展示服务器实际HP状态，不从cue推导扣血。无需新增模式/profile、BAT或开关，仍传原 `-PlayerHealthConfiguration <enabled副本>`。

接触范围与冷却仍只有一个来源：Field V4 策略中对应原型的 `attack.contactRange` 和 `attack.cooldownMilliseconds`，不在健康配置重复设置。仍需当前owner/末页ACK、同生命/姿态、距离与导航区域内线段检查；这不等于恢复原墙体碰撞/遮挡或GS伤害公式。当前生命每次实际接触必须相邻revision且前后HP与实际扣减相符，不能靠表现cue或Snapshot伪造受伤/回血。

死亡停止行动/排队动作，只有明确复活且本图实际新入场、完整实体健康及末页ACK写入成功与服务器复活证明相符后才恢复输入；失败/超时不会假复活或自动重发。

健康配置还必须声明 `travel: "NEW-preserve-health-owned-map-transfer"`。真实导游换图保留当前HP、life与健康revision，目标新scope只由一次性服务器转交及匹配proof授权；Snapshot不转图、不回血。只有明确死亡复活可以恢复100HP；旅途失败保持失败关闭，不偷偷复活。默认出生93，可在两端命令加入 `-StartMap 9` 或39选择已配置成员。

默认独立测试目录 `runtime/saves-new-world-map-bundle-player-health-schema5-v2`，没有新存档profile或旧档迁移/兼容承诺；不要删除旧目录，测试时新建人物即可。HP是会话态，明确重连满血、不扣XP/物品是NEW规则；新存档自身保存/恢复与当前会话owner/防重安全仍必须验证。当前实现与实际验收状态以本次QA为准，脚本静态检查不等于Windows执行。

