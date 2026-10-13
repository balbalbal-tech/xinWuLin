# 当前 xinWuLin 网络盘点与最小迁移切片

2026-10-13；只读源码核查。目标：先完成网络框架与关键交互对齐，战斗/技能新内容与 UI 排后。

> 2026-10-13 修订状态说明：以下35个源码文件的盘点保留其原研究时点，不是当前运行代码的新审计。此后 main@47cdb90044ac864003ab8d77469f176209bf3875 已发布独立连接保活。第7/8节所列 NEW 提案已停止，不得作为 GS 对齐实现依据；bootstrap 32文件与 delta 36文件候选均未发布并已冻结。当前同步机制须先闭合 GS 原始证据，未知环节不得沿用这些提案补齐。

## 结论

当前不是统一的事件流，也不是全部依靠轮询。正常 Business 客户端同时存在：

1. 2004→2005 的 500ms 世界全量查询；服务器又在 100ms 移动 tick 变化后主动发布 2005 全量。
2. 2700→2703 的 500ms 测试域查询；WorldSync 仅按物品、怪物两整域省略未变化数组。任一怪物血量变化仍重发整个怪物域。复活 tick 保存后没有世界主动通知。
3. 2011/2012→2013/2014 的正常目标点移动/位置快照。2600–2610 预测路径仍为 QA 私有入口，而且绑定泉州 100/10025，不能直接宣布上线或覆盖野外。
4. 独立技能 2705/2706/2707 已拆出，但测试世界缓存/请求启动仍依赖技能会话协商成功。这不是应当延续的通用网络分层。

历史 NEW 提案（已停止，不再作为后续实施指令）曾拟按四个可独立运行的提交推进：**独立保活/断线诊断 → 独立world owner与分阶段首屏订阅 → 对象/属性/复活推送及覆盖完整后停例行poll → 城/野外正式路径交互**。世界链目标为自身角色/地图基线→加载就绪→周围对象首屏→对象/属性变更，覆盖城100/10025与野外105/10008，复用既有权威、保存门禁及渲染。未覆盖增量、保存恢复与保活前保留旧查询；不得仅翻QA开关或提前关poll。

这是一份可提交的文档候选，不含运行时代码，也不代表新切片已实现或运行验收通过。

## 1. 范围与证据标记

- 当前源码根 D：`combat-incremental-dev-20261012/`。
- 下文 H：`D/server-business/Online/`；C：`D/client/Business/`；S：`D/shared/`。
- 35 个关键文件 SHA256/大小见同目录 `SOURCE_MANIFEST.json`。未启动 SDK、未写 dev、未运行服务器或客户端、未发布。冻结前并行NPC点击worker改变了BusinessMain.CombatTest.cs；本报告已复读其只读busy/取消pending read变化并更新行号和指纹，保留前一哈希作为审计来源。
- 父任务给定已发布 main `e5264125852acc09ad03a9ff770b369af0a130d5`；本报告记录本地 dev 实际读取字节，不额外声称逐文件与远端 commit 相同。
- 正常业务运行入口为 BusinessMain，和 `client/Main.cs` 的旧演示入口分开。`client/project.godot:6` 默认场景仍为 Main；验收必须使用正式发行启动器实际指向的 Business 场景，不能拿 QA scene 或默认演示 scene 替代。
- 当前所有下列新 opcode 均为重建协议。原 GS native、jian2Code Unity 与当前 NEW 的线格式不同，不能把语义相近的函数或数字当作同协议证明。

## 2. 公共传输、身份与调度

### 2.1 线格式与读写

- `S/FrameCodec.cs:9–27`：明文 TCP stream 内 `u16LE totalLength(含4B头) + u16LE opcode + payload`，最大 payload 65531。ReadExactly 拼满头/体，支持 TCP 拆包；长度<4拒绝，EOF 返回 null。无 LZ4、加密、RPC 二进制尾、帧内校验或协议握手。
- 普通 payload 是 camelCase UTF-8 JSON，`Versioned={version:1,requestId:string}`：`S/Protocol.cs:19–43`。路径同样 JSON，只是独立严格 codec，`S/PathMovementCodec.cs:7–36`。
- `client/Networking/GameConnection.cs:16–52`：8s 连接等待、NoDelay、connection generation 隔离读循环；接收队列上限512包；读错误与溢出折为断线通知。计数不是字节预算，最坏可排入约32MiB payload。`BusinessMain.cs:190–192` 主线程每帧排空队列，无本次读取中可见的逐帧时间/条数预算。
- `GameConnection.cs:55–66` 普通发包 semaphore 串行；无通用有界待发送队列、优先级或 FIFO 保证。路径专门在 `:68–95` 保证 FIFO 和旧连接不越界。服务端 `H/BusinessServer.cs:614,666–727` 是64帧/1MiB有界发送队列，一个出站 frame 调一次 WriteAsync；不能因此断言一个 frame 对应一个 TCP packet。

### 2.2 入站、重放、出站授权

- Host read loop `H/BusinessServer.cs:247–278`：每次读整帧5分钟超时；所有包共用1s固定窗口60请求上限，第61次直接 Close，无限流响应或原因帧。
- Host 16连接上限 `:235–239`，超额 socket 直接关闭。所有 Handle 及100ms生命周期均持 `_gate`，不会跨线程同时写权威状态，但大 JSON/全量构造也在该锁内。
- `:281–320`：严格 JSON 不允许未知字段、大小写重复字段，最大深度16；version1、1–64字符requestId；全 payload SHA256；同 requestId 不同 opcode/内容返回冲突。请求缓存128项/2MiB，显式 FIFO 淘汰 `:641–650`。不能把这个有界内存缓存当持久 exactly-once；重要事务另有 OperationId/CreationId。
- `:300–339` 先复核 ticket/账号/选角 owner，再业务处理；`Select :499–516` 设置 selection epoch，新登录/切角/被替换会撤销旧选中者。
- `:596–608,666–727` 出站捕获精确 ticket 和 selection stamp，并在实际 socket write 开始前再次检查；撤销/过期/旧选角包不能靠排队复活。该类名称虽带 Quest283，实际已约束全部 actor-bearing frame；迁移应保留，不另造旁路。
- 推送须临时清空 `peer.Capture`，避免无关请求的重放缓存包含旧推送；已有 `PublishAdventureWorlds :132–133`、技能推送 `H/BusinessServer.CombatTestSkillSync.cs:76–79` 可复用这一规则。

### 2.3 客户端门禁

- `C/BusinessMain.cs:16–21,53–62,125–151`：每请求记录 connection/authentication/character；全局 pending 上限32；退休连接清队列与 pending。不同域另有 map、movement、load epoch 门禁。
- 普通 auth/list 用直接 JSON 解码；movement/world 等经严格 envelope。`C/AdventureEnvelope.cs:8–15,19–38,99–126` 连字段集合也要求精确匹配。加字段不是无成本兼容更新，不能向旧严格端盲加 capability 字段。

## 3. 当前关键包目录

共同 envelope 为 `version/requestId`，响应一般回同 requestId，主动推送 requestId 空。下面 schema 列全部关键身份与业务字段；嵌套类型以明确源码范围为最终定义。

| 包 / 方向 | schema 与服务端入口 | 客户端入口 / 调度 / 门禁 / 错误 |
|---|---|---|
|1000 Register、1001 Login C→S；1002 AuthResult S→C|请求username/password；结果runtimeMode/success/error/token/username/characters。`S/Protocol.cs:49–51`；`H/BusinessServer.cs:468–483`。账号密码校验、每连接10次/分钟、ticket随机32B/两小时、总ticket256、保存成功后才成功|`C/BusinessMain.cs:69–78,214–221`，只匹配当前auth pending；runtimeMode必须gs-business-lua55-online-v1。8s Connect超时。密码仅本机127.0.0.1当前开发连接。不是原登录协议|
|1003 Resume C→S；1002 S→C|token；复核ticket哈希/有效期，重新Unselect再绑定。`H/BusinessServer.cs:485–488`|当前自动使用仅明确传送恢复 `C/BusinessMain.FactionTravel.cs:259–295`；普通掉线通常回登录，不是普遍自动续连|
|1004 Logout、1014 Leave；1009 Result|空请求；Unselect撤销角色发布，Logout另撤票；Result含requestOpcode/success/error/message。`H/BusinessServer.cs:327,337`|`C/BusinessMain.cs:160–186`，清角色/域缓存与旧待请求，登出增加auth generation|
|1011 CharacterList→1013；1012 Select→1009+1901+2005|List空；Select characterId；所有权校验、同角色旧连接被session_replaced。`H/BusinessServer.cs:334–336,499–516`|`C/BusinessMain.cs:80–88,223–229`及HandleAction；选角pending独立，不能未匹配就换角色。2005初次无请求推送当前不会建立客户端首屏，见下文|
|2000 CatalogReq→2001；2002 Create→2003|Catalog含policy/version/hash、slots/count、appearance/gender choices；Create含持久CreationId/name/appearance/gender/policy/version；结果accepted/saved/code/characterId/wasReplay/characters。`S/AdventureProtocol.cs:5–31`；`H/BusinessServer.Adventure.cs:21–45`|`C/AdventureCreationController.cs`与`AdventureEnvelope.cs:40–78`。原1010在Business端明确拒绝trusted_character_import_required，不能误以为1010是正常建角|
|1900 StateRequest→1901 BusinessActorState；1901也主动|CharacterId/generation/name/provenance、GS map/x/y、actor revision、economy/skills/travel及AdventurePlayerSummary。`S/BusinessProtocol.cs:22–31`；`H/BusinessServer.cs:548–553`|`C/BusinessMain.cs` State处理→`AdventureWorldController.cs:12–24`。自身角色摘要驱动请求2010，再开始进图链。命令后State可主动推，不能用它替代完整世界对象生命周期|
|2010 movement state、2011 Move、2012 Stop C→S；2013 Reply、2014 Changed S→C|命令characterId/generation/session/sequence/policy/version；Move加targetX/Z。state含positionRevision/session/lastSequence/map pair/navigation hash/Q16坐标/position/destination/moving/saved/speed/code。`S/AdventureMovementProtocol.cs:5–50`；`H/BusinessServer.Adventure.cs:56–99,136–153`|`C/AdventureMovementController.cs:36–128`，当前正常入口。单pending，Stop可排队，回复绑定当前adventureEpoch/owner/session且revision/sequence不回退；2014空requestId只认已建立session。Host10moves/s业务拒绝；不信客户端当前位置/耗时。暂无这里可见通用pending超时退役|
|2004 WorldRequest C→S；2005 World S→C响应及推送|self identity、world sequence、map/profile/navigation、saved、Self、Movement、全Players、全Npcs。`S/AdventureProtocol.cs:33–55`；`H/BusinessServer.Adventure.cs:100–134`|`C/AdventureWorldController.cs:31–80`。500ms发2004；同一时间仅一个pending。identity+movement session+profile+sequence/player revision门禁。无requestId推送只有已有_adventureWorld后才接受；首次必须请求相关快照。坏包/晚包丢弃不消耗pending；本controller未见统一响应deadline|
|2440 State、2441 Open、2442 Commit、2443 Ready→2444 Reply；2445 Changed客户端可收|State可带待确认OperationId；Commit含OperationId/action/generation/actor&player CAS/movementSession/menu token；Ready含generation/mapLoadToken/mapEpoch/movementSession/map pair/profile revision/hash/navigation hash；State含phase/loading/ready/reconnect/receipt。`S/FactionTravelProtocol.cs:22–113`；`H/BusinessServer.FactionTravel.cs:22–121`|`C/BusinessMain.FactionTravel.cs:166–223,241–279`。原资源加载ReadyFor后才2443；Reply匹配pending+epoch。城↔少林Commit强制旧物理连接terminal→Resume/重选/回执核对；测试城↔野外经2702且同连接重绑。2445已解码但本次全域搜索未见Host生成调用，不应宣称其生产推送闭合|
|2700 State、2701 Open、2702 Command→2703 Reply|State skillPage + optional WorldSync；Command OperationId/action/generation/actor/player/test CAS/movement session/menu token，另item/target/skill/combatEpoch。返回accepted/saved/replay/code、SkillsDetached、State、WorldSync。State仍含属性、物品、菜单、战斗事件尾、怪物等。`S/CombatTestProtocol.cs:17–116`、`S/CombatTestCombatProtocol.cs:41–74`；`H/BusinessServer.CombatTest.cs:51–110`|`C/BusinessMain.CombatTest.cs:85–111,144–265`。正常500ms读，legacy skill分页才50ms。单pending；并行NPC修复已使只读poll不取消按钮，并允许显式菜单命令退役未完成read，网络仍为同一pending槽；捕获connection/auth/character/generation/movement session/map/mapEpoch/viewEpoch；坏hash一次全快照恢复，失败/超时停会话；命令5s无确认要求重登核存档。2704 Changed只有常量，没有此链收发|
|2700/2703内嵌WorldSync v1|request knownCombatEpoch/inventoryHash/monsterHash；reply两域各mode(snapshot/unchanged)/hash/count。按完整rows哈希；full envelope仍必须<=65531。`S/CombatTestWorldSyncProtocol.cs:6–54`；`H/BusinessServer.CombatTestWorldSync.cs:28–87`|`C/BusinessMain.CombatTestWorldSync.cs:20–37`及`BusinessMain.CombatTest.cs:170–217`；先重建candidate再全量校验后原子commit。scope含账号/票据/selection/角色（来自SkillSync）再加movement/map/combat/rule/source/deploy；不是delta，不是服务器subscription|
|2705 Query→2706；2707 Changed|knownSession/revision/hash/catalogHash；回复角色generation/skillSession/revision/baseRevision/content/base hash/count/mode/Data。Data为compact动态技能记录，JSON中base64。`S/CombatTestSkillSyncProtocol.cs`；`H/BusinessServer.CombatTestSkillSync.cs:7–79`|`C/BusinessMain.CombatTestSkillSync.cs:17–111`。首次一次请求、命令后更新；独立角色级缓存跨图保留，5s超时、有限重取。仅为既有能力盘点，本轮不新增技能|
|1400 Ping→1401 Pong|EmptyRequest→ActionResult，无server clock/RTT字段。`H/BusinessServer.cs:326`，恢复/传送terminal也有pong|BusinessMain及其partials中未检出周期ping或pong处理；`client/Main.cs:123`每5s ping属于另一scene。当前Business在世界里靠读查询形成流量，不能停poll后误以为已有独立保活。QA路径heartbeat不是全连接保活|
|2600–2610 QA路径|Negotiate/Negotiated/Intent/Accepted/Correction/Stop/Stopped/Rejected/Reset/Heartbeat/Ack。Binding角色/gen/session/worldEpoch/map pair/coordinate/nav语义；intent仅目标；accepted origin+points；cursor服务端序号/时刻/revision/Q16/segment/speed epoch/saved。`S/PathMovementProtocol.cs:5–122`|`H/BusinessServer.AdventurePath.cs:15–82`与`C/BusinessMain.PathMovement.cs`；私有PathMovementEnabledForQa、仅100/10025。`S/PathMovementCodec.cs:55–56`硬限定地图。1s心跳/5slease/48KiB/256点。不能把存在模块当普通运行已经按路径预测|

## 4. 已闭合的生命周期与真实缺口

### 4.1 当前登录、首屏、地图切换

正常调用链：TCP connect→1000/1001→1002→2000/2001建角选项→2002/2003（如新建）→1012→1009 +1901→客户端2010→2013→2004及2440→2005/2444→原资源加载→2443→2444 ready。某些主动包可在查询前到达，但当前客户端明确丢弃尚无基线的空requestId 2005，不能删首次请求后指望选择阶段push初始化。

测试地图切换：2702 travel-out/return成功保存→`H/BusinessServer.CombatTestIntegration.cs:66–75` ForgetPath/Unbind/Bind+BindTravelSelection；回复2703目标地图→`C/BusinessMain.CombatTest.cs:194–199`退旧world/movement（保留角色技能缓存）→请求1900，再走movement/world/travel/Ready。

少林切图是另一种有限事务：2442成功后旧peer terminal，2444带reconnect，客户端30s内最多一轮ticket resume+重选+查询持久receipt，`H/BusinessServer.FactionTravel.cs:89–119`、`C/BusinessMain.FactionTravel.cs:259–295`。不得为统一世界流顺便删除此已保护的跨事务隔离。

现Ready是服务端业务写权限屏障，但不是严格的首对象发送屏障：Select已经PublishAdventureWorlds；2004/2700读在loading仍允许，客户端呈现层可缓存匹配视图。要把新stream规定为“Ready后snapshot”，这是明确的NEW适配契约，需双方新测试，不能标成已恢复原版顺序。

并行原件补证已闭合到以下边界：

- native GS标准角色路径：`PlayerMessageProcess 0x486894`按connection+0x60状态跳表（0x135b098）分发；state0收到C2S0x21、97字节，走0x4880e0；角色数据库内部0..11阶段0x4889ec成功后在0x488b27写state2、0x488b38 flush，再由0x488bee发1字节S2C0x21 SyncEnd。state2只认C2S0x22/1字节（0x4880b4），收到后0x486c81写state3，0x486c98更新保活，0x486cd3调用0x6745d6进入登录/世界链，之后0x486f26发S2C0x78/1字节，后者业务语义未命名；state3入口0x486a9a才普通业务分发。特殊GUID/已有角色分支不完全一样，不能扩展为所有登录路径完全相同。证据由`gs-network-contract-20261013/asm/`及对应分阶段报告提供。
- jian2Code：44在不同instance时启动scene load，同instance直接调用LoadComplete相关函数；`LoadComplete.cs:13–42`仅在SceneModelFile非空时发空45。`Session.cs:32–69`接收分发只看IsRunning，没有等待45的82门禁；`AppGame.cs:440–449`先GameSession.Update再事件处理。因此此客户端不能证明82一定晚于45。7/54启动同样不受map-ready控制。证据：`original-network-client-contracts-20261013/REPORT.md`、`transport-and-lifecycle.json`和固定ref原件。

- native GS新增stage0证据：S2C0x22地图信息与S2C0x23自身角色273B在SyncEnd及C2S0x22 Ready之前发送；因此自身角色/目标地图基线必须与Ready后的周围世界订阅分开。精确链为stage0 `0x51ed2c`中的`0x51eeaa→0x6492ec`发地图0x22、`0x51eecb→0x648bae`发自身0x23；后者`0x649206`发送273B给player+0x2fc连接。具名AddLifePoint支持+31 maxHP/+35 currentHP，+3 NPC ID、有效subworld下+53/+57 XY、+172 name；+1/+2/+11未写与异常分支保持未知。最终证据位于`docs/gs-self-state-20261013/SELF_STATE_CONTRACT.json`，不自行补齐273B未证字段。

两者共同支持区分“连接/角色同步/世界准备/普通业务”的职责，但不能拼成一条跨版本原始线上时序。NEW新增的原子snapshot/stream-sequence屏障仍需标记为适配设计。

### 4.2 对象生命期和可见集合

- 2005按同地图全体已认证selected玩家拼Players；没有邻区/AOI增删集合。`H/BusinessServer.Adventure.cs:105–121`。
- 任意movement tick有变化，`PublishAdventureWorlds()`会向所有eligible角色重建其各自地图全量，而非只通知相关观察者，`:125–153`。没有误把A地图内容发B地图，但存在跨地图无关重建与重复发送。
- 客户端以快照缺失删除远端玩家/NPC，以generation/model差异替换；`C/AdventureView.cs:156–193`。没有独立create/despawn包、对象查缺请求或生命周期日志。
- 测试怪物按玩家隔离的CombatTestWorld记录产生，并非已经实现公共共享GS地图NPC集；`H/BusinessServer.CombatTestIntegration.cs:24–49`按id Snapshot，`CombatTestRespawn.cs:14–20`按owner调度。
- 测试怪物全量含entityId/generation/revision、template/source/model、position/level/HP/maxHP/lifecycle，但没有heading、route、movement/速度，`S/CombatTestCombatProtocol.cs:41–55`。`C/AdventureView.CombatTest.cs:125–128`每次原地snap且明确不设置无来源heading；不能以“有monster.Position”声称怪物运动同步恢复。
- 怪物增减数/模型变化会重建整个combat root；field中同数量换generation可独立替换并退役旧反馈，`AdventureView.CombatTest.cs:92–117,166–209`。迁移首步应保持generation gate，不把死→活同ID误作同一对象。

### 4.3 移动与HP

- 正常服务器收目标意图，规划路径并仅在100ms Tick推进，最多200ms elapsed credit，保存后通知；`H/Adventure/AdventureMovementService.cs:145–169,181–267`。2013/2014只发当前位置+destination，不发完整路点。
- 正常客户端并未沿未收到的终点预测：`client/World/BufferedActorMotion.cs:6–8,34–66`只回放已经收到的位置点，启动缓冲100ms，队列超过500ms/32点就重置，位移>10或长帧>.5s snap；重复同位置不会重新计时。`ActorView.cs:37–38,76–88,226–249`两套motion互斥。这与原客户端按path和speed在客户端推进不同，且不能概括成单纯Lerp平滑。
- 自身HP出现在1901.Adventure、2005.Self、2703.State；远端HP在2005.Players；怪物HP在2703.Combat.Monsters。已实现伤害命令响应立即能更新自身视图，不能说所有HP都等500ms；但定时复活没有主动2703/2704，旁观视图也没有独立属性delta。
- `H/BusinessServer.CombatTestRespawn.cs:9–21`最多两个owner/tick，TickRespawns后无Send；因此服务器状态可先改变，客户端等待下一query。`AdventureView.CombatTest.cs:53,128`用playerRevision/monsterRevision避免HP旧包覆盖；远端HP用world.Sequence而非positionRevision，`AdventureView.cs:176–177`。
- 单怪HP改变会变MonsterHash，`S/CombatTestWorldSyncProtocol.cs:45–50`；服务器将整个80怪数组设snapshot，`H/BusinessServer.CombatTestWorldSync.cs:41–50`。缓存节省的是稳定全数组，不是属性级网络更新。

## 5. 原证据对照与不能声称的部分

| 已核原机制 | 当前NEW差异 / 迁移边界 |
|---|---|
|jian2Code对象82创建、83删除、84/85属性32/64 mask、86/87单属性，`original-client-sync-audit-20261013/REPORT.md`引GameSessionHandler:964–1008；Unit.HP为S64属性3/MaxHP4|当前快照集合替换；NEW int HP不能标成原S64同wire。第一切片可恢复对象/属性职责分离；精确字节适配另立协议版本|
|原native GS最小NPC0x25/17B、0x6d/9B，详细0x24为300+name长度；广播当前Region+8邻区；未知NPC可走Notify补全；新证独立删除0x29/9B|当前全地图列表，没有AOI min/full lookup。详见既有npc报告与新`docs/gs-network/GS_WORLD_SYNC_PHASE1.md`。0x4ca324证明0x29在NPC释放前发往旧AOI；仅opcode+NPC ID已写实，+5..8未知。先引入NEW实体可见集合接口，未证membership触发/完整尾字段前不拼裸二进制|
|GS PlayerSyncCheck10槽循环、每调用一个槽；0槽附近广播，其余本人；0x34包含9+4N字节的类型/值对，N1–5；另18对全量81B|来自并行trace_gs_world_sync直接补证：0x52f1e4/52f74e/64c262/52f964。变化检测+分批发布可转译为NEW dirty-property批次，不复制定时毫秒值；原实际call频率未证。最终证据以该worker文件为准|
|jian2Code LZ4流压缩/解压后才u16长度+u16 opcode；请求RPC尾8B、回应尾13B|来自并行map_client_packet_contracts恢复KConnection/SendDoubleBuffer/RPCUtils。当前只是外层长度形似，没有压缩或RPC尾。不能只给FrameCodec插LZ4就宣称原兼容；应单独binary adapter测试|
|原native接受链普通S2C u32长度、C2S u32长度+1B Identify；初始握手另用u16长度44B|新证`docs/gs-network-transport-20261013/REPORT.md`：与当前u16+u16 opcode不同，Identify仍运行而该ELF payload codec核心为NOP；不照搬未写握手填充字节，不冒称零售版。|
|原Unity47–53双向：S2C带GUID，且49读法与C2S不完全一样|当前2011只有destination、2602也为intent，新包具有独立认证/epoch/authorityCursor。方向必须分别建schema，不能因enum前缀CMSG跳过S2C处理|
|原Unity3/4 ping-pong时钟、6触发1000ms运动prove7、54批量path片段；native GS另为不同族|当前1400/1401只有ActionResult且Business未调度，不能叫原prove或时钟同步。保活、时间校准、运动证明是三个职责，不能被业务state poll代替|
|原Unity42 EnterMap、44 LoadMap、45 LoadFinish，82自身对象重载还会发技能421；nativeGS同步结束S2C0x21、C2S0x22准备确认后state3|native标准ready gate已证；Unity无82在45后的接收门禁，无法确定同版服务器对象发送先后。不能把两套opcode接成同版本；详见4.1补证|

尚未核清：原nativeGS完整despawn payload、真实AOI membership更新触发、原nativeGS与jian2Code精确版本桥、原tick实际频率、线协议原客户端联机/抓包。均不应填猜测。

## 6. 按影响排序的差异

1. **P0：没有一个独立、可恢复、正式启动接线的世界流。** 初屏/角色/移动/travel/测试状态各自等待，且world缓存借技能会话身份。首屏不能仅靠当前主动2005建立。若直接关poll，怪物复活、保活及某些保存恢复通知会缺失。
2. **P0：流量保护只能静默断开，无法区分原因。** 60/sec共用读限、64帧/1MiB写限、512包读限、5分钟idle、解析错误全部容易表现“连接断开”。保留上限，但补错误分类/指标、可安全发送时的bounded reason、优先级和有界合并，不能只提高60。
3. **P1：整图/整域快照仍是常态，缺对象create/remove/attribute delta。** 空闲至少2004和2700两路合计约4读/秒；移动时100ms主动全world又叠加poll。输入与静态/菜单数据没有职责分离。
4. **P1：正常移动是收到点后回放，预测路径仅QA且地图硬编码。** 需要后续以同一正式world lifecycle传路点、校正、停止及重置，泛化GS100与105地图描述符；不直接切开关。
5. **P1：推送/命令/恢复缺统一调度与相关性规则。** 业务pending策略各异，world与普通movement没有此controller可见的超时统一退役；全world坏包可永久留pending，后续主动更新也不清对应坏请求。新层须明确失败/重试语义，不能无限poll补洞。
6. **P2：与原wire不兼容。** 当前文本JSON并非原GS/u16对象/RPC/LZ4同格式。应维持当前可用重建transport，先语义职责完整，再用独立、有golden bytes的adapter实现原二进制；不同时替换游戏循环与压缩。

## 7. 历史 NEW 最小可编码切片（已停止）

### 四个可独立运行、逐次保存的提交

| 提交 | 实际上线接线与完成标准 | 保留/不提前做 |
|---|---|---|
| 1. 正常Business独立保活和断线诊断 | 在Business正常连接入口增加专属connection-control owner，使用既有1400/1401，一个inflight；分别记录已发/已ack/最后收包时刻、超时与物理断开原因；绑定connection/auth generation；角色列表、loading、城、野外、切图均生效。Host记录idle/read malformed/rate/queue/writer/socket等关闭原因，客户端显示已验证原因或明确unknown，不能承诺已保存。真实socket测试无业务poll的空闲连接跨旧5分钟时限，丢Pong/断网进入可诊断状态。 | 不修改wire字段、不改60/sec、不做world delta、不停任何现有查询、不改玩法。不能从普通Send直接发Ping：`BusinessMain.cs:94`会经`FactionTravelAllowsOpcode`，后者`:26–31`把野外105普通Ping挡掉；连接控制应明确独立于地图业务权限和32个业务pending，不旁路游戏写校验。 |
| 2. 独立world owner和分阶段首屏订阅 | 在正常城/野外生命周期建立自身/地图pre-ready基线与独立world scope；mapReady确认同scope后一次周围snapshot，客户端缓存原子发布并退役旧scope。显式新模式版本匹配；固定配套端可先做有限subscription能力，不用泛化所有业务registry。选角、加载取消、重复切图、顶号、旧queued帧拒绝都走真实正常入口。 | 保留2004/2700例行query作为现有能力来源与恢复，现阶段还不能宣称负载改造完成。新snapshot替代/去重的边界明确，不能同时让两套owner各自覆盖view；保留既有技能行为但world owner不依赖技能数据成功加载。 |
| 3. 对象/属性/复活push，覆盖完成才停poll | 接入Select/Unselect、同图移动、已保存HP/资源、已保存respawn、map rebind的dirty集合并有界批量发布create/update/remove；维护真实actor/player/test revision水位，复用view adapter；完整基线后常态变化不带全80怪/静态表。snapshot-gap和保存失败恢复闭合、真实Host/client对照证明所需状态完整后，新stream模式才停2004/2700例行query；仅启动/显式恢复按需查询。 | 在未实现producer或未覆盖地图继续明确旧模式，不以关query掩盖遗漏。一个小角色/对象delta并不授权本地增revision；库存/菜单/技能不混进实体delta。保持Command即时响应、持久化门禁和legacy模式。 |
| 4. 泛化并正式接入路径交互 | 将已验证地图profile与route binding替换2600模块泉州硬编码；按城/野外完成路径开始/转向/停止/到达/校正/reset与旁观者路线消费，正式入口启用；单一ActorView只有一路motion owner。回归带延迟/丢确认/停止乱序/切图取消及保存失败，保留服务端权威。 | 不是打开PathMovementEnabledForQa；不同时更换LZ4/native wire，不扩展战斗/技能/UI。 |

第一提交应先完成并提交保存，再开始第二提交；后续每次提交都保持正常启动可运行。以下A列的是提交2–3的完整设计边界，不是要求把全部能力压进一个提交。

### A. 世界流首片：自身/地图基线、加载就绪、周围对象首屏与变化

边界：不修改玩法，不做UI，不新增技能，不改当前TCP压缩，不把QA预测转正。目标是用正常发行启动器完成城/野外都可工作的独立世界同步闭环。

1. 建独立WorldSubscription/WorldOwner，绑定真实account/ticket/selection stamp/character generation/map pair/mapEpoch/movementSession；不以技能数据加载成功当世界网络启动前提。继续复用Peer的write-start授权和保存/恢复屏障。
2. 为新帧定义明确方向与范围：bootstrap snapshot、bounded entity mutation batch(create/update/remove)、stream reset、按当前stream cursor恢复请求。NEW字段可含streamId、sequence/baseSequence、snapshotId/count/完成边界；先在全opcode目录确认空位再分配，不能直接把原82/84写进现NEW表。create必须携完整新对象初态；update不得为未知ID直接造对象；remove带generation；重复包幂等。
3. 显式分三阶段：角色选中后先发送自身角色与目标地图描述基线（用于确定加载资源、位置及绑定），客户端完成加载并发Ready，之后再建立周围对象快照及changes流。不要把自身初始化与周围实体都推到Ready后。首次选角和每次切图预先分配新world scope，Ready只能确认同scope；快照提交前缓存同scope后续changes或暂停发布，给明确顺序保证。客户端原子建立周围首屏后才开本scope增量应用。加载中可保留匹配基线，不得向未发布旧scene写对象。“周围实体仅在Ready后发布”仍是此NEW适配的确定顺序，须等待同版本GS世界后半链进一步对照，不称原Unity已证。
4. 服务器在已有事件点标dirty并在一次有界tick聚合：Select/Unselect、同图Move Tick、HP变化已保存、测试respawn已保存、地图transfer/rebind。事件push只在保存成功后发布；失败保留dirty等待真实saved恢复，不把“事件发生”提前当可发布。
5. 客户端维护轻量实体cache，验证owner/stream/map/generation/revision后向现有AdventureView/HP显示适配；新增对象删除与属性事件由适配层复用原呈现，不用UI请求作为同步开关。仅在提交3证明全部所需变化与恢复producer都覆盖后，initial快照后的稳定区间才禁发2004/2700例行query；菜单Open/Command仍按需调用。库存、技能与实体流职责分离，禁止静态说明/全技能/菜单附着在属性delta。新流必须同时携带真实权威的actor/player/test revision与自身资源变化并接入现有水位校验：`BusinessMain.CombatTest.cs:276–301`要求测试状态覆盖已观测movement/actor/world；若只更新怪物cache而不更新这些水位，正常移动后旧2703状态会使后续命令一直被挡。不能为解锁而绕过CAS或本地伪增revision。
6. bootstrap失败、丢失/不连续base、未知entity update、hash失败时只发一次有owner的重取；重取失败明确暂停该world并说明恢复需求，不能静默降级循环请求。TCP顺序不能替代业务epoch/重新订阅后的晚包隔离。
7. 加最小独立保活与失败原因：正常Business入口一个inflight ping/ack、超时状态、收发时间/队列水位/close reason可诊断。具体周期是NEW策略，不伪装已知GS频率。网络拥塞不通过每frame业务查询探活；停止poll后仍能维持连接并识别half-open。
8. 新旧版本显式协商或版本匹配，只在服务器已声明支持后选新stream。旧包解析保持原样；用户显式legacy保留原流。不能往旧严格JSON端盲加新字段；没有能力不无限探测。正式默认路径应进入新stream，QA可模拟丢包但不是唯一入口。

最小首片仍可暂用“完整首屏+按对象完整row upsert/remove+自身属性delta”，不必一口气恢复GS每bit压缩/AOI全细节；要明确这只恢复职责和生命周期，不是最终原wire。稳定静止时无query、单对象变更不夹80怪/静态NPC整表，是首片验收底线。不要把“改成服务器每500ms主动全量”当完成。

### B. 后续按路径正常交互

- 抽出2600模块当前hard-coded coordinate/map约束到已验证地图profile，城/野外分别完成quantization/navigation semantics。
- 首路点流覆盖当前路线：开始、转向、停止、到达、校正、强制位移/换图取消、速度变化；normal client和旁观者都按路线推进，而非只有自己QA预测。
- 本地预测不得改权威position；仍保留saved gate、输入序号/route generation/server sequence和停止栅栏。配套替换重复2005位置广播，不允许snapshot与预测同时驱动同一个ActorView。

### C. 原wire adapter

按原packet family逐项做golden byte encode/decode、方向校验与流压缩边界；原nativeGS和Unity拆成不同adapter。只有闭合双方opcode/schema/触发证据后再接，缺字段保持unsupported，不能拿NEW成功连接作为旧wire验收。

## 8. 历史 NEW 首片验证矩阵（已停止）

| 场景 | 必须证明的结果 |
|---|---|
|正常发行入口，新账号建角与已有角色登录；城100、野外105|两端是新stream真实TCP闭环，非QA字段注入；pre-ready先自身/地图描述，post-ready一次周围bootstrap完整首屏；地图Ready前不能执行游戏写|
|空世界/单人/双人，同图与异图登录、离开、断线|create一次、remove一次；别图变化不使本图整表重发；对象不残留|
|80怪初屏、单怪HP变、更换generation、死亡/10秒respawn|初屏分块/长度有上界；单变化仅该对象或最小batch；respawn主动到达无需2700；旧generation HP/视觉回调无效|
|双端观察同角色运动/属性变化|目前范围内合法可见对象都能收到；自有隔离测试怪物不能误广播成共享怪物；只有保存成功状态可发布|
|静止至少跨过旧5分钟idle期限|稳定状态没有500ms2004/2700；独立保活仍工作，no-progress与half-open可诊断；不得以每次property snapshot刷新保活证明|
|城→野外→城，重复快速往返，加载取消/资源失败|world scope换代、旧late包丢弃，技能缓存按角色保留但不支配世界订阅；同一对象ID跨图/epoch不串|
|少林原2442 terminal/resume链回归|不削弱已保存commit/receipt/旧连接隔离；本首片即使不新增204功能也不破坏旧行为|
|推送发生在snapshot构建/完成之间；缺基线、重复/乱序模拟|快照与cursor原子提交；重复无重复对象；gap只一次恢复；绝不将不完整snapshot显示成完整世界|
|断线、logout、同角色另一连接顶号、token过期/撤销|enqueue与实际write间旧authority帧被丢弃；新连接不能消费旧队列；绝不泄露跨角色数据|
|保存失败/恢复、durable但未publish故障|dirty保留；未保存/未publish数据不出站；恢复时一次最新基线/增量，冻结与恢复可诊断|
|超60入站/慢读端/64帧或1MiB出站/512接收队列；UI主线程暂停|有界内存、清楚close原因；可靠命令不被静默coalesce；可合并状态保留最后值/序号，地图reset与remove顺序不丢|
|畸形JSON/未知字段/错误方向/超长payload/旧协议客户端|拒绝可预测，不污染cache/owner、不消耗错误pending、不无界retry，不调高限额遮蔽问题|
|资源与字节回归|每opcode/count/bytes/queue depth/close reason记录；80怪单属性变化payload不随全目录或80倍重复；满帧边界严格<=65531；首片无UI/玩法变化|

验收记录需分别给出静态通过、编译通过、纯codec通过、Host真实TCP通过、正常客户端真实启动通过和人工视觉未测，不混用“全部通过”。本报告仅完成静态盘点。
