# 泉州接引人 → 少林 → 返回出发地：服务端候选

2026-10-09。服务端冻结输入基于 main `791a4d0b157c6e5ad0e5f8bf45a0f2f88e1b36d7`。本片只有服务端与共享协议。v4 旅行833、Atomic564、Host188全过；29ae旧客户端原DLL实际Main对默认关闭Host兼容17项通过。新少林实际scene/Ready/画面仍待客户端组合；任务283仍未注册。

## 已完成范围

- 单一权威位置仍为 `StoredAdventurePlayer.Position` Q16。有限目录只接受泉州 GS100/client10025 与少林 GS204/client10007，移动服务复用现调度/预算；100走完全相同的原步进内核，204使用已发布少林native nav。
- 真实门派接引人 `sect-guide`：原client spawn22611/entry1138，Unity(77.80000305175781,53.099998474121094)。服务端验证真实owner、完整停止/已保存、1m及导航连线，再发短时菜单。客户端不提交目的地坐标。
- 去程保留原GS脚本 `NewWorld(204,1501,3328)`、FightState1。原 `moneygo()` 当前有效代码直接return1；500银两检查只在注释，不扣费。坐标映射沿用已发布的明确NEW profile，不声称原GS/Unity坐标转换已恢复。
- 少林只开放权威移动和本片返程。净圆使用原client spawn15286/entry1242的可视/接触点；返程明确为NEW“返回本次出发地”，恢复服务器记录的精确出发Q16与原FightState。原净圆送GS200四个汴京点的脚本保持来源事实。
- 玄慈原client spawn15280/entry1252能看到并走到接触范围，InteractionImplemented=false。本片不提前开放283、少林奖励、学技、练功或仓库。

## 持久化与权限

`StoredFactionTravel` 可空。旧100存档缺此字段继续原校验，出生/任务/growth/35与36学习前像完全保留。新的append-only记录每个行程两次操作；操作ID32小写hex、请求内容、前后位置/profile/语义hash/fight、修订与前序digest全部验证。相同ID的异内容拒绝；查询旧操作始终返回**当前地图**与独立历史结果，不把旧去程当新命令执行。

在既有Host gate内，通过完整状态前像和canonical引用fence重复核验身份、菜单、实时接触、所有其它保存源、位置与世界membership。预分配目的地集合容量，写盘前/替换后双fence；完成持久替换后只发布预先准备的player/actor字段和两张世界的membership。每条旅行操作只加一次player/actor revision。未知替换结果保持现全Host cold-required，不让旧内存覆盖新盘。

最多64条操作即32次完整往返。去程保留16KiB全局/角色段返程容量及1次player/actor修订；最后一次返程可完成，下一去程在泉州被拒绝。已有严格验证的单人教学队伍原样保留；真正Actor.Travel.PartyId仍不支持。pending cast/制作/成长定时事务和残余fetter须自然完成后才能出发，不通过旅行抹掉历史或结算。

GS36历史验证只新增“既有prefix不变、后追加的合法旅行”窄分支，未删除旧的时间/修订/prefix校验。旅行后学习/施法历史坐标仍是100域。少林只读技能快照不泄露泉州目标/事件，返回后原技能状态恢复。

## Ready、旧连接与恢复

共享协议为NEW2440–2445。启用时每次选择（含初次泉州）都从loading开始，实际客户端加载后，以本次owner/generation、64位MapLoadToken、movement session、MapEpoch、两图profile/nav描述发送Ready。MapEpoch是`initial`或当前LastReceiptSha256的64位digest；不会因无关HP修订换token。Ready不移动角色、不改存档、不奖惩。

关闭时StateRequest仍返回完整100 disabled描述，可保持旧客户端行为。已有Away行程即使关闭新去程，仍允许加载和返程；加载失败/未Ready时可以使用本次选择的严格token显式返回出发地，不假称接触净圆。dirty时不展示可用返程/Menu，实际执行再验保存状态。缺少合法204资源或历史证据时冷载直接拒绝，不fallback100保存覆盖。

成功提交后仅旧peer进入终端门，位于cache之前。发送授权锁与终端锁存共同保护“最终检查+开始WriteAsync”，网络await在锁外；未开始发送的旧队列丢弃，已开始发送的字节不承诺撤回。客户端应从提交开始屏蔽旧表现，收到ACK后新建物理连接，使用既有内存AuthResume票据重新选择；ACK丢失时查询原OperationId，不以新ID盲目重发。新选择/断线清理已提交旅行peer只清运行时句柄，不走旧图的保存/游戏回调。正常切图不会锁死全Host，真unpublished故障仍需冷重启。

票据继续使用既有2小时内存生命周期；未扩展权限/保存密码。Host重启或票据过期需要正常登录。

## 启动与消费者

新增默认关闭选项：

```
--enable-shaolin-travel
--shaolin-navigation <server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz>
```

保存里出现过旅行历史后，即使关闭去程仍须提供正确少林navigation和GS204源世界依赖。首次开放必须同时部署新版客户端、闭合场景/模型/贴图依赖及实际双向GUI验证。只把此server提交加入main不会自动打开旅行。

少林使用legacy服务器权威移动；本片没有放宽100专用PathMovementCodec，204拒绝path业务。100的default-off/QA path能力保持原约束。

## 实际验证与界限

本输入完整构建均0 warning/0 error；最终旅行套件 **702**、既有Atomic283 **564**、既有全Host恢复门 **188** 全PASS。

旅行702包括：

- 实际TCP-earned282 L1/L9/L10，各完整guide→204→玄慈→净圆→原点→冷重登；通过真实普通创建API生成女角色并走同一路线。
- 真实NPC学35、36及实际36施法；pending时拒旅行，实际调度完成cast/fetter后往返；任务、growth、物品、技能/学习前像、HP/EXP等保持。
- 真第二账号/角色不能选择旅行者或查询其receipt；两张图的实际选中角色互不可见。
- 10类Ready混搭、远距、过期菜单、伪token、修订/session/generation错误、同ID异内容、返家后旧去程重放、冷档map/profile/digest/actor位置篡改。
- 实际32轮64条旅行操作，最后返程成功、下一去程留在泉州拒绝，没有裁剪历史。
- 去/返各before replace、after replace、前/后value-equal clone，共8类故障；盘前/盘后边界明确，后替换故障实际冷Host恢复。
- 在乐观发送检查后、WriteAsync开始前确定暂停旧状态帧，再完成旅行；旧帧丢弃，ACK和其它peer保活正常，旧cache被终端门挡住。

真实移动请求均走TCP Move，步进用生产AdventureMovementService.Tick、真实native nav/保存和同Host门下的单调测试钟。没有坐标setter、制造growthreceipts、补死兔或注入已学技能。测试clock加速不能被描述成持续实时GUI游玩。

第一轮原始失败保留：初版把既有单人教学Team也当真实队伍拒绝，导致真实earned282抵达guide后party_not_supported；修为保留已验证单人Team、仅拒真实PartyId，并从头完整重跑。早期173/696仅历史阶段，不拼接为最终702。

本server片没有执行旧GS/Lua4二进制，没有注册283，没有GUI渲染测试。client的server01组合结果须单独注明输入，不能当server02组合PASS。对完整生产开放仍需最终客户端02组合、实际少林Ready/渲染/资源导出验证和独立复核。

## 来源

- GS玩法：`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`，泉州门派接引人→faction_head.lua，GS204/(1501,3328)/FightState1与moneygo当前有效分支。
- 客户端逻辑：`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`；原资源与worlddb：`balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`。
- 已发布 `docs/ShaolinTravelProfile/README.md` 及其逐字节来源索引：13锚点及NEW误差、nav二进制SHA、原Unity可视点、GS204持有467/缺315 region限制。worlddb可视点只用于已绑定NPC的表现/接触，不单独授予GS旅行权限。
- 用户截图附近静态传送对象282/entry1166/teleport119对应泉州府北路线；原GS目的地108/(1396,3202)，与本少林接引人无关。本片没有用门派guide替代地图出口。


## v3 独立复审修复及证据范围

旧 fixed02 / 43 文件冻结不变。v3 对该生产只改三文件：BusinessServer.cs、BusinessServer.FactionTravel.cs、FactionTravelModels.cs。

- 204 出站能力门只绑定已验证 Adventure 玩家且处于本旅行 Away 日志的选择；旧 trusted / Wanted 角色的地图号本身不授予或触发旅行能力。补全 CharacterListResult 与 AuthResult 配对。
- 当最后 receipt 与当前 player 或 actor 修订相等，完整 Q16 必须等于 receipt.AfterPosition；actor 修订相等还要求 FightState 相等。相邻 receipt 的预期修订相等时约束 BeforePosition / BeforeFightState 连续。正常移动增加修订，仍走真实移动往返回归，不把不同修订强制固定在旅行落点。此处是冷档结构关系验证，不是对任意完整存档伪造的防御承诺。
- Apply 返回后再次核对实时 owner/选择/连接；身份在持久化前失效时只发不含角色状态的 not_selected。持久化后 fence 失效仍优先进入 Host cold-required，不能用普通拒绝解释为未提交。

新测试对固定02生产运行，三个确定红例：loading/ready 的六类基础会话应答全部缺失；default-off 显式旧 trusted/Wanted204 的 Events/Training/WantedLifecycle/CharacterList 应答全部缺失；六种实际刚去/返档的等修订 Q16、fight、相邻 receipt 矛盾均被旧静态及实际冷构造器接受。最终红日志是 red2-*；初次 red-* 的 timeout 取消读取会关闭测试 socket，已保留并修正测试观察方式，不以该继发异常作为全部六应答的证明。

v3 旅行完整套件新增 live owner / menu 到期在 replace 两边、持久化前后磁盘边界、冷后世界归属、健康去返及 logout / leave / ticket 失效；同一角色世界会员计数始终恰为一且地图正确。字节/修订上限测试使用明确合成的合法容量安排，先通过完整 schema 并实际冷载，然后用真实 whole transition 持久化：2 MiB Adventure section 和 8 MiB 全局容量不足拒绝去程，已去程保留预算时返程成功；只剩一次 actor 或 player 修订拒绝去程，恰剩两次能去返到最大值。这些 filler 账号、事件与极限修订不是普通玩家 earned 链。

旧发布 29ae 客户端原 DLL SHA256 为 247394935975763666df6b2ef304dd85811f6c60efa4fcde1f2df04fa3b09441。复制至独立目录且不重编译，实际 Godot Main 连接 v3 default-off Host，完成注册/普通建角/真实泉州加载/权威行走/lease 普通恢复/继续行走/停止/登出，共 17 项。DLL 前后字节相同。该运行是 headless 实际消费者兼容，不能声称验证了新的少林可视画面。旧 trusted204 使用显式合法 stopped import 和 Wanted lifecycle profile，走真实 TCP；它独立于 earned Adventure 旅行链。

新增原始日志与报告见 verification/v3。客户端 fixed03 最终正常少林 scene / Ready / 往返验收与独立复核仍是发布条件。旅行开关默认 false，283 仍未注册。正常切图只终结旧物理 peer，不触发 Host fatal；已经启动发送的网络字节不承诺撤回。


## v4 提交成功后身份失效的退役顺序

独立复审发现 v3 的 post-Apply owner 早退可能发生在成功 publication 之后，从而跳过旧物理 peer terminal 与 idle whole context 退役。同 Host 锁不会冻结票据墙上时间，也不会阻止连接取消。

v4 只改 BusinessServer.FactionTravel.cs：Accepted 且非 Replay 后先无条件置旧 peer terminal、清除 idle whole、movement/path 与 NPC 瞬时句柄，再检查实时 owner。已失效 owner 使用安全 detach，只能收到不含角色状态的 not_selected；这不是“未提交”的证明，必须重新登录查询原操作/冷载地图。仍有效 owner 才重建短暂 movement binding 并构造 committed ACK。已经 durable 的结果不会因后撤权而撤销；Host unpublished 故障仍保留原统一冷恢复门。

确定反例不新增 production hook：测试 TimeProvider 仅当 canonical 最后 OperationId 已是当前提交且 WholeTransitionUnpublished=false 后一次性推进到票据过期。因此每次事务最终 Fence 仍通过，实际状态/世界归属已经成功发布。真实学习35/36、对真实已有死兔的合法拒绝建立既有 idle whole runtime context，不补兔或注入技能。旧State帧暂停在乐观检查后、最终发送授权前。相同测试对 v3 观察到旧State仍发送且 idle whole context 未退役；v4 去、返两向均抑制旧帧、退役上下文，普通重新登录可查询原操作已提交，清理和选择没有覆盖磁盘。已有开始传输的字节不承诺撤回。

v4 完整旅行833及既有Atomic564/Host188重新从头通过，原始日志在 verification/v4。旧v3/02冻结及全部反例保留。第一轮v4编译曾因switch内同名局部变量失败，改名ownerDenied后全量build/test通过，该原始失败也保留。客户端固定04最终组合与独立复核仍未由此代替。
