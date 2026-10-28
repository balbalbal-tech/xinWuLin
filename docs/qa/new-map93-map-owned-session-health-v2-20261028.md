# NEW map93 会话生命 v2：2026-10-28 验收

## 功能与规则

在现有 map93 V4 模式上，额外显式协商 `NEW-map-owned-session-hp100-contact10-v2` 并提供 enabled 健康配置，才启用玩家生命。默认关闭；仅启用 V4 的玩家仍不会受伤。仍是55个来源实体、四种原型、32+23两片，跨图关闭，原始出生点/源身份不改。

**100生命/每次接触10伤害是获准的临时NEW规则，不是原版角色数值、怪物伤害公式或AI时序。** 怪物展示仍诚实标记Wulai替代。服务端当前owner/位置/代际/导航范围及一次性许可判定接触，客户端不能提交伤害值。

生命为会话态：重连满血，不扣经验/物品。死亡停止路径与战斗/有副作用操作；必须显式复活到本图服务端安全入口。新State、完整实体ACK、怪物健康及匹配的当前死亡证明均满足后才解除客户端行动限制。无自动复活、自动重发或假成功。

不增加存档schema/profile，不做旧档迁移、crossOpen或历史金样兼容测试；测试新建人物/新目录，已有数据不删除。当前新存档自身怪物伤害持久化/重开、owner/CAS与防重边界仍验证。

## 实际构建

|产物|实际构建范围|SHA-256|
|---|---|---|
|Host|760源，生产checked=true|`6a5bbffb6f05802a3fc888354ba2d814eabc00c4079e88cdc303e0b8029cbc09`|
|Client|1213源+新生成器输出，含地图93 UI锁修复|`cc5e4944414baea51cbaa17d0ec03633adf2f176f017e4568158b45ef7e44646`|
|Shared|200源，生产checked=false|`bb1338e7e305fe42ca8727d5da6037435517ed9349513470a8aaf2afa535cac8`|

## 分层实测，不混计数

|层次|通过范围|限制|
|---|---|---|
|服务端小组件|5场景/121检查；实际Core/store、新存档重开、严格准入/许可/生命代次|受控时钟及内部ACK，不冒充TCP|
|协议/客户端组件|275检查；完整字段/重复/未知/null、held-state与ACK边界|不是整Client场景|
|root实际TCP|15唯一外层检查；两Host均exit0，85.951秒，私有allocated峰值4,153,344 bytes|无Godot/Main.Ready|
|同一HP Host/save的实际Client|30检查事件/28唯一；生产GameConnection、真实末ACK写入、完整55健康与两片组包|不是完整Main/地形/GPU测试|
|实际Godot控制Main/UI|100检查事件/83唯一，6.424秒；exit0/postflight0，预期3条故障注入警告精确匹配|合成HP/proof和monster完成边界、controlled Stream；未运行Main.Ready/Connect，不是peerACK或真实55场景|
|现有PS入口|35静态检查|未运行Windows/PowerShell|

### 真实网络闭环

- 缺失/错误健康协商、错误token在owner绑定/根写入前拒绝。完整55实体ACK后才有初始life1/100。
- raw真实接触周期中位约1.508秒。致死时玩家已实际移动0.644米，离终点3.356米；死亡立即停路径，之后Move不再改变位置。没有假时钟、HP注入或源点搬迁。
- 死亡后攻击和Manual.Open拒绝；Manual.Read、源NPC状态只读不产生能力或奖励。错误nonce/epoch/instance/connection/life证明不能进入或回血。
- 复活排队的合法旧只读请求可有限丢弃；旧写意图在末ACK前使入场失败关闭，不执行动作或发送假复活证明。当前/未来scope不作为旧包吞掉。
- 实际Client接手怪物HP50，一次服务端`Damage25`后为25；再收到十次真实接触，死亡、单次显式复活，完整新入场后life2/100。NPC只读状态在存活/死亡/复活后均验证。本轮首击直接Committed，没有使用条件cooldown重试。
- Client新增journal尾部准确为`Resume / Damage / Resume`。每次aggregate的顺序replay IDs与实际map mutation一致；根commit/state/map字节哈希链、全部55完整source identity均复核。经验、物品及任务语义未被接触/复活改变，无durable player-HP字段或sidecar。
- 2409外部输入与冻结准备输入未变；网络独审另重核实际118程序集/565引用、完整源身份和复活证明前5页roster/2页怪物健康。

### UI 控制层的明确边界

实际HPView的Pressed signal走真实复活handler；proof先到、末ACK写入pending/IO失败/断连/同transport重绑均不假解锁。它使用生产Main方法和GameConnection的本地socket-write观测接口，但底层是controlled Stream；怪物健康完成条件是显式控制注入。不能将100/83称为Main.Ready、真实55实体入场、玩家hurt/death画面或Windows端到端验收。其他cue-only map93整场景验证也不替代本HP模式的完整场景测试。

## 证据与保留失败

- 网络：`map-owned-player-health-tcp-preparation-r1-20261028/run-once/result.json`；实际Client同目录`actual-client-network.json`。
- 独审：`map-owned-player-health-network-independent-review-r1-20261028/receipt.json`。
- Main：`map-owned-player-health-main-root-r3-20261028/evidence/ui-result.json`及`monitor-result.json`；后审`map-owned-player-health-main-postreview-r1-20261028/receipt.json`。
- 初次Main stage-r2因复制后64MiB余量不足停止，未编译/未engine；失败记录保留，root-r3全新输出成功。两个作者后审脚本字段名/casing误读也保留，不当作产品失败或删去断言。

服务端native导航区域内线段检查**不等同原版墙体遮挡/collision**；存档没有外部head锚，不宣称防离线删除尾提交回滚。默认BAT、未选HP的V4以及用户旧目录均不自动切换或重置。
