# 原 Unity 客户端技能同步核查（2026-10-13）

## 结论

jian2Code 原客户端采用“独立的精简角色技能查询 + 客户端静态技能表 + 学习/升级成功后的单条更新”。已核有效链没有分页参数，没有逐页请求，也不会在每个技能响应中夹带怪物列表。审计当时 NEW 的78页混合 CombatTestState 索取不是此原客户端机制。

但不能说原版只登录查询一次、切图从不重查。原版每次收到自己的角色创建/重同步对象包都会再次发一次技能全量查询；打开进阶技能页也会查询。保留跨图技能缓存并用 revision 避免重复查询是可行的 NEW 优化，不等于原版逐字复刻。

## 证据来源和边界

- 原客户端仓库：[balbalbal-tech/jian2Code](https://github.com/balbalbal-tech/jian2Code/tree/28a9d045635b830e32b03ef55364de13c1c4f6d8)，固定 ref `28a9d045635b830e32b03ef55364de13c1c4f6d8`。
- 原审计通过 GitHub 只读获取源码，CRLF 归一化为 LF，行号不变；本次最小发布不复制原审计的 source/ 目录。下文文件与行号均相对于上述固定提交的仓库根目录，可在该提交逐一复核。原审计没有修改生产代码，没有启动 SDK。
- 根路径文件，不是 Assets/Scripts 下的路径。例：[GameSession.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L598-L606)。本地恢复资料中部分 Data 文件使用 Assets 路径保存，不能据此推断仓库路径。
- 此 Unity 客户端与独立审计的旧 native GS 二进制的 opcode 空间/协议版本不同。下述421/41/82只属于 jian2Code；不能把它们称作已经核实的旧 GS 线上协议。旧 GS 的发送时机以 [GS 静态审计](../gs/REPORT.md)为准；NPC/AOI边界见 [NPC报告](../gs/npc-sync-findings.md)。
- 未运行原客户端，未抓原 GS 包；说明的是这版源码确定的可执行调用链，不保证所有生产发行版一致。

## 1. 登录、选角、进图与技能查询的闭合调用链

1. `GameSession.SendLoginCharacter` 发33、写 playerID（GameSession.cs:385–391）；34映射到 HandleCharacterLoginResp（GameSessionHandler.cs:4403）。成功时 `GameState.NewInstance()`（526–539）。
2. 42进入地图 → `HandlePlayerEnterMap`（563–579）：`MapState.NewInstance()`，设置Hero Guid，`Hero.OnNewInstance()`。该函数只清移动、buff、modifier与施法停止状态（Hero.cs:705–715），没有技能字典清除或421查询。
3. 44加载地图 → `HandlePlayerLoadMap`（595–612），独立于技能查询。客户端地图加载完成上报45，`GameSession.SendLoadMapFinish`（399–403）。这里只能确认协议职责，服务器对这几个消息的精确发送顺序仍须GS验证。
4. 82 `SMSG_CREATE_OBJECT` → `HandleCreateObject`（GameSessionHandler.cs:964–968；注册4439）读取 ObjGUID，再 `AppGame.SpawnGameObject`。
5. 对自己的Hero，已有对象走 `HeroController.LoadFormPacket`（AppGame.cs:975–985）；新建自身玩家对象走 `Real_CreateGameObject<HeroController>`（1018–1019），该函数也调用 LoadFormPacket（1425–1431）。所以不是仅“第一次进入”的回调。
6. `HeroController.LoadFormPacket`（107–115）：设置HeroController → Hero.Reset → ReadFromCreatePacket → `Hero.OnLoadPacketFinished()`。
7. `Hero.OnLoadPacketFinished`（216–229）中421查询在223行，是无条件语句；仅邮件请求在 IsFirstEnterPlayer 分支内。由此可确定每次自己对象包重载都会查询。
8. `GameSession.SendGetAllSpellInfo`（598–606）创建421、`AsyncRPCInvoke`，响应交给 `SpellState.LoadAllSpellLearnInfos`，最后发UI SpellInfoRefresh。

## 2. 421全量 schema、RPC回包和“分页”结论

- 421为 `CMSG_SPELL_QUERY_STATUS`（GAME_OPCODE.cs:424；enum从0顺序编号），请求业务payload为空，不写 page、offset、地图ID或怪物数据。
- RPC附加 ulong请求序号（RPCSession.cs:33–42），请求由角色所在连接隐式确定归属。
- 回应通道41 `SMSG_RPC_INVOKE_RESP` → `HandleRpcInvokeResp`（GameSessionHandler.cs:440–444，注册4406）读RPC meta → `RPCSession.OnRPCReply`（65–73）按sn找到等待者、取包并移除请求。
- `GameSession.RunRPCAndDropNetPacket`（670–678）成功后调用一次回调；虽然签名携带 eof，本链没有发送下一页的代码，回调也没有页拼装。
- 全量payload由 `SpellState.LoadAllSpellLearnInfos`（22–43）明确读取：先清字典，ushort count，然后循环 count 次读取4个uint，顺序为 spellID、spellLevel、proficiency、extLevel。每条16字节，加2字节计数，不含框架包头/RPC meta。
- 若仅用于量级比较，把1245条全都当成该动态结构也只需19922字节业务payload；并非原角色实际一定学了1245招，也不是说 NEW JSON/传输层可无条件容纳同样数据。
- 旧命名181/182 `QUERY_ALL_LEARNED_SPELLS` 在此版仍存在，但182接收函数（3770–3773）为空。不要凭enum名称误认182为已证实技能加载链。

## 3. 学习、升级、刷新时机

- 进阶页 OnOpen → InitForm → 发421（JinJiePage.cs:283–303）。它是一次精简全量，不是每个UI页发一个网络分页请求。
- 学习：419写 studyId（JinJiePage.cs:600–606），`AsyncRPCInvokeAndCheck`确认RPC成功且业务int结果为0（GameSession.cs:687–699），随后 `LearnOneSpellLearnInfo` 只插入这一条，level=1（SpellState.cs:45–55）。
- 升级：418写技能ID（JinJiePage.cs:716–735），成功只 `LevelupOneSpellLearnInfo`，对该条 level++（SpellState.cs:57–63）。没有在这些成功路径重取全书。
- 技能石装/卸/全卸分别423/424/425，成功后再次421（JinJiePage.cs:1461–1503）。所以应允许事件触发的精简校准查询。
- 装备技能槽185独立推送，`HandleSyncAllSpellSlots` → `LoadAllSpellEquipInfos`（GameSessionHandler.cs:3807–3810；SpellState.cs:65–85）：固定30槽，每槽uint ID；非零槽再读取uint等级。
- 附加技能186独立消息，循环读取uint ID/level/flags，直到包结束（GameSessionHandler.cs:3813–3827）。

## 4. 静态目录、角色技能与世界对象分工

- `SpellMgr.LoadSpellRelation`（25–79）从DBMgr的SpellInfo、SpellLevelInfo、SpellLevelEffectInfo等表建静态原型和效果关系。
- 接收角色技能时只用ID查本地 `SpellMgr.GetSpellPrototype` 与 `DBMgr.tblSpellStudy.GetEntry`（SpellState.cs:32–40）。技能名、说明、学习条件、效果资产不在这个响应中逐条传输。
- UI基本页按职业读取静态学习表搭建候选列表（JiBenPage.cs:46–67），再用 allSpellLearnInfos决定是否已学和当前等级（133–171）。因此“所有可显示/可学技能目录”与“角色已学状态”是两份数据。
- 对象创建82、删除83、属性32/64位更新84/85、单属性更新86/87都有各自处理函数（GameSessionHandler.cs:964–1008；注册4439–4444）；怪物按GUID类型走CreatureController（AppGame.cs:1015–1017），不从421取得。
- Hero对象创建包确实带背包、任务、解锁、buff、冷却、modifier、替换技能（Hero.cs:745–755）。因此严谨说法是“角色已学技能书与怪物同步分开”，而不是“所有与技能有关的数据永远不在对象包”。

## 5. 缓存生命周期的准确措辞

- SpellState.Instance挂在GameState组件（SpellState.cs:14）；MapState重建不触发其重建。GameState与MapState应分开管理。
- 但现有反编译源码的SpellState有静态 m_instance缓存且不覆盖Reset；ComponentFactory.Reset会移除返回false的组件，ComponentBase.Reset默认false（ComponentFactory.cs:21–35；ComponentBase.cs:3–6）。不能仅凭GameState.NewInstance推导完整的静态单例清理保证。
- 实际收到421全量会Clear并替换已学字典。NEW必须显式保留并测试账户/角色/auth generation隔离，不能复制潜在单例残留或去掉ownership校验。

## 6. 与审计当时 NEW 的差异及最小可靠改造建议

审计当时的 NEW 差异来自同期重建版本问题核查，属于背景记录，并非本原版客户端源码独立证明：StateRequest2700每页回复2703，16条技能与80怪、物品、属性、菜单等混在同一CombatTestState；1245条产生78页；每帧拉缺页导致0.718秒61请求碰到Host60/sec硬断开；普通500ms poll重复page0；MovementSession参与技能页identity而切图失效。

建议按优先级实施：
1. 保留50ms限速为临时保护，但不能当完成机制恢复，也不调高60/sec掩盖问题。
2. 从CombatTestState/世界poll拆出独立SkillBook查询/响应。静态目录随客户端资源/版本加载，网络只发角色动态记录；先用一份有长度上界的精简快照代替78次拉页。若仍需分块，服务端一请求推分块或严格受控专用分页，不能重带80怪；这属于NEW协议设计，非原Unity完全同线协议。
3. 自身角色首次/重载同步后可发一次精简SkillBook快照，打开技能页或复杂装备变动可请求校准。不要在每帧或世界轮询里索取整本。
4. 学习/升级成功响应只改相关动态技能记录，增加 revision；保留必要校准快照。服务端仍权威校验学习条件/费用/等级，静态展示表不能变成授予权限来源。
5. 技能缓存标识绑定角色ID+登录/认证generation+技能revision（必要时静态catalog版本），地图world/movement generation只约束地图包。收到旧角色/旧请求/旧revision响应必须丢弃。跨地图不变技能免重新传输是优化，报告明确与原版重建自己对象后会再查一次的差异。
6. 验收：空技能、新角色、1245目录但仅少量已学、最大技能快照、普通切图/重复往返、死亡复活、重连、切角、查询期间学技能、旧响应晚到、丢失/重复分块、技能UI重新打开；证明无78页风暴、网络负载与怪物数不乘积放大、服务端拒绝未学技能、无跨角色缓存污染。

本核查未改生产实现，也未声称已通过上述运行验收。报告描述2026-10-13审计时点，不能替代后续NEW改造的当前状态或验收记录；发布转换见 [说明](../README.md)。

## 定向补证：包上界与怪物血量

- 本次已读原Unity `SpellState.LoadAllSpellLearnInfos` 没有1200条限制，只有ushort计数（表示范围0–65535，不能据此承诺传输可装下65535条）。`NetPacket.cs:6–14,70–74` 声明普通包MAX_NET_PACKET_SIZE=65535、MAX_BUFFER_SIZE=65531及large packet机制；不能把池化8192尺寸误认为包长上限。本链没有NEW的16条/页限制，也未发现1200字节限制。其他网络层/服务器约束未做完整审计。
- 1245条紧凑状态理论payload确为2+1245×16=19922字节；请求RPC额外SN以及回应RPC meta/header不计在内。成功421回调没有额外读取业务error字段，直接读取ushort count；RPC错误码在通用RPC层。NEW适配必须用自己的frame上界测序列化后的实际长度，不能硬搬此值或421 opcode。
- 怪物82对象包的创建读取链为 `ObjectProperty.ReadFromCreatePacket`（156–166：完整32/64位属性数组）→ `Locatable.ReadFromCreatePacket`（60–84：场景实例、位置/方向、模型、生成/存活时长、主从/挂载）→ `Unit.ReadFromCreatePacket`（199–213：原型ID、本地名称、死亡/战斗标识、移动路径、buff与冷却）→ `Creature.ReadFromCreatePacket`（27–35：spawnId、可选名称）。不含角色已学全书。
- 血量字段明确是 `Unit.HP => GetS64Value(3u)`、`MaxHP => GetS64Value(4u)`（Unit.cs:49–51）。动态血量可通过85 `HandleValue64Update`（GameSessionHandler.cs:991–995）→ bitmask选择的int64属性更新（ObjectProperty.cs:178–185），或87 `HandleOneValue64Update`（GameSessionHandler.cs:1005–1008）→ ushort属性索引+int64值（ObjectProperty.cs:194–198）。这是客户端支持路径；原服务器究竟针对某次伤害发85还是87，需要服务端/抓包证据，不能凭客户端唯一化。
- 最小设计边界：NEW新独立SkillBook snapshot/delta只承担角色技能状态，世界对象/血量照世界同步链维护。不要直接套用原421/41/82数值，先核NEW opcode注册避免冲突。跨图保留缓存仍保留角色、登录generation、revision所有权/乱序校验。
