# 手游移动契约与 GS 机制适配边界

固定客户端：`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。日期：2026-10-14。

本批只做读取和契约/纯字节验证，不改 runtime/SDK，不执行旧 GS，不发布 Git/Library，不复用冻结 NEW32/36。用户新选择为：包结构以手游为准，服务端同步时机和机制以旧 PC GS 为准；明确标识的新适配不再以历史同版桥接证明为前提。

## 先读结论

1. 最小真实玩家 + 观察者移动链建议先采用 **47/48/49 导航路径族，观察者接收，显式用户停止**。Hero 先本地走路；服务端从自己的位置、目标和 GS tick/命令规则模拟，不把客户端当前位置覆盖为服务端权威位置。
2. **52/53 是另一套手动移动族**，不能拿 47/48/49 的结构代替。52 内外两个 `enterState` 都存在。52/53 的 S2C 消费者使用 `RemotePlayerComponent`，而该组件只为非 Hero 创建；不能照搬 GS 的含本人广播直接发给 Hero。
3. 47/48/49 虽可访问 Hero 的路径组件，也不是专门的本人 ACK：47 替换本地路径，48 写入路径索引，49 停止路径。首片统一 observer-only 是明确适配，不声称它是手游原服接收集合。
4. **64 是已证的重定位消费者**：GUID + 位置 + 方向；它不是已证的客户端超差检测、阈值或每 tick 回拉协议。仅对应 GS 已证显式重定位事件，不凭空创造误差阈值。
5. 路径包没有速度：Hero 依赖 **56→57 的速度同步**；观察者沿 `Unit.GetMoveSpeed()` 读取 **32 位属性槽 9 的 float 位型**。两侧必须按同一明确坐标比例配置，否则包正确也不动/不同速。
6. GS 的自然停点在正常范围内距目标平方 `<256`，没有强制精确吸附或已证专用到达包；手游可到达精确 waypoint 或 keepDist。首片不能承诺自然到达收敛。后续可显式把 GS moving→stand 状态变化映射成手游 stop 事件，保留 GS 最终坐标，标记为新适配通知。

## 1. 身份、帧与基本类型

- `NetPacket.cs:60–78` 普通应用帧：`u16 totalLength`、`u16 opcode`、正文；totalLength 包括 4B 头，范围 4..65535。本文所有正文偏移从 payload 的 0 开始。JSON 文件已列每个字段偏移、类型与长度公式。
- `KConnection.cs:59–69,265–341` 普通帧经双向原生 LZ4 流处理器传输；不能把下表当裸 TCP 即可互通的证明。原生 LZ4 流格式仍沿独立传输契约。以下无 RPC 尾；它们走普通发送而非 AsyncRPCInvoke。
- `NetBuffer.cs:125–177,200–252,339–347`：f32 为 4B、u32/i32 为 4B、u64 为 8B；bool 写单字节 0/1，读任意非零为 true；vec3 依次 f32 x,y,z。源码以 native memory copy / BitConverter 实现数值，未提供 host-independent endian conversion。适配器选择 little-endian 是明确目标 ABI 配置，不能说 C# 源码自身独立于宿主保证端序。
- `ObjGUID.cs:3–16` 为 8B 显式布局：UID 位 0..31、TID 位 32..47、SID 位 48..63；`NetBuffer.cs:282–286,321–324` 按单个 u64 收发。完整 GUID 是字典身份，不能降为 GS 的 32 bit / 4B NPC ID，也不能仅取 UID。
- 适配应持有 GS entity key→完整 mobile GUID 的表。
- `ObjectDef.cs:3–19`：TYPE_CREATURE=10、TYPE_PLAYER=11、TYPE_HERO=13 是类型 enum；但 `AppGame.cs:992–1020` 真实 Hero 创建走 **TID=11 的 player 分支且完整 GUID == Hero.Guid**，不是往 wire 填 TID=13。观察者看到同一个玩家用相同完整 GUID。
- `ObjGUID.GetGuid4Gs()` 会显式将 SID 清零，但普通移动 S2C 消费者未调用它。不能全局自动把收到的 SID 去掉。
- C2S 47–54 没有对象 GUID、地图 ID、sequence、path-generation 或客户端时间戳（54 有时长）。连接到玩家绑定、地图状态和越权防护由新服务端负责；这是适配规则，不能在包内增加未声明字段。
- S2C 大多先读 GUID，查到适当对象/控制器才继续读正文。忽略未知对象不是对象创建。首片必须在移动前让观察者持有真实 Player 类型对象，不能用 Creature 假装玩家。

原始源码可定位：
- [GUID](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ObjGUID.cs#L3-L16)
- [类型与 Hero 分派](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AppGame.cs#L975-L1031)
- [帧](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NetPacket.cs#L60-L78)

## 2. 玩家导航路径族：47 / 48 / 49

缩写：E=u32 speedSyncInst；G=u64 ObjGUID；P=vec3 当前 net position；D=vec3 当前 net direction；T=vec3 target；K=f32 keepDist；I=u32 当前全局路径索引；N=u32 剩余 waypoint 数。

| opcode / 方向 | 正文严格顺序 | 正文大小 | 普通帧大小 |
|---|---|---:|---:|
| 47 C2S | E,P,D,T,K,I,N, N×vec3 | 52+12N | 56+12N |
| 47 S2C | G,E,P,D,T,K,I,N, N×vec3 | 60+12N | 64+12N |
| 48 C2S | E,P,D,I | 32 | 36 |
| 48 S2C | G,E,P,D,I | 40 | 44 |
| 49 C2S | E,P,D,bool keepServerMoving | 29 | 33 |
| 49 S2C | G,E,P,D | 36 | 40 |

证据：[GameSession.cs:1791–1828](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1791-L1828)、[接收:3310–3366](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3310-L3366)、[路径体:123–178](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PathMoveComponent.cs#L123-L178)。

### 实际条件与消费者

- 所有 C2S 47/48/49 在发送前 `FlushAllPathFrags()`，因此 54 可先于移动事件排入队列；服务器不能把紧邻的 54 当无关垃圾。
- 47 的 N 是 `max(list.Count-currentIndex,0)`，发送从 currentIndex 到末尾的点，**不再发送之前的点**。接收时 `startPathCount=currentPathIndex`；数组下标为 `currentPathIndex-startPathCount`。不能把非零 I 当列表局部偏移再次跳过点。
- 47 S2C 先把对象 net transform 对齐到它的当前真实显示位置，然后加载路径，并调用 `StartMove4Net(P,D)` 启动平滑同步；不是直接将对象固定在传入 P。
- 47/48传入的D在当前 `SmoothMoveComponent.SyncMove4Net` 函数体并未使用；路径转向由waypoint方向处理。49的D在非sentinel时生效。
- 48 S2C 不替换完整路径，只覆盖索引并在已有路径上平滑。`SmoothMoveComponent.cs:167–188` 直接下标访问，发送 N=0 的 start 或越界 sync 并不安全。适配输出必须保证非空路径及索引范围，不依赖客户端自己校验。
- 适配器若生成与客户端不同的server路径，必须维护server/observer自己的全局索引；不能拷贝C2S48的I去索引另一条列表。
- 47/48/49 接收的 E 都丢弃。E 是速度同步 epoch，不是每次移动的 sequence 或消息 ACK ID。
- 49 S2C `StopMove4Net` 清 moving/turning，再按服务端位置平滑停下；见 `PathMoveComponent.cs:392–412`、`SmoothMoveComponent.cs:56–100`。平滑速度至少满足距离/0.3秒，这个 0.3秒是客户端展示停步规则，不是服务端 tick 或纠错阈值。
- 49 C2S false 是明确停止/结束；true 用于特定 off-mesh 暂停且让 server 继续，`AutoWay.cs:96–107,155–159`。两者不能一概翻成 GS command1。首片只开放 false 的显式停止，true 留作 unsupported/instrumented 适配项。
- 49 S2C **消费者未读** keepServerMoving。不能反向补进固定必需 schema；也不能仅靠客户端排除旧服可能存在的未消费尾字节。

### 本地移动与发送节奏

- `AutoWay.cs:40–47` 本地 NavMesh.CalculatePath 成功，先设置本地路径状态，再发送 47；没有等待 47 ACK。
- `UnitController.cs:72–105` 每帧推进 path/smooth，最终更新真实显示位置；`PathMoveComponent.cs:238–338` 用 `speed*availTime` 走 waypoint，并可精确设置到点或按 keepDist 停止。
- `Hero.GetMoveSpeed()` 取 MoveProver 的同步速度；`Hero.GetMoveDeltaTime()` 把每帧可用时间上限设为 0.125秒；每帧移动所有权只领一次。`Hero.cs:576–598`。
- `HeroController.cs:72–80` 调 `AutoWay.SyncMove4AutoWay()`；后者移动中累积 RealDeltaTime，**严格 >0.1秒** 后发 48 并清零；不是 GS 的固定 10Hz，也不是保留超额时间的定频定时器。`AutoWay.cs:187–198`。
- `HeroController.cs:56–68,291–297` 给 Hero 路径完成绑定回调，完成/中止会发 49(false)；54 proof片段在 OnPartMove 收集，`AutoWay.cs:60–65`。

因此证明的是“客户端本地先模拟/报告路径，观察者在收到路径后本地平滑模拟”。没有证明手游原服如何验证位置、是否全盘接受路径、如何判作弊或重放纠错。

## 3. 手动移动族：50 / 51 / 52 / 53

NetworkTransform 固定前缀 **58B**：

| 相对偏移 | 字段 |
|---:|---|
| 0 | vec3 positionS |
| 12 | vec3 position |
| 24 | vec3 rotation（Euler；AngleY 是 rotation.y） |
| 36 | f32 speed |
| 40 | f32 speedY |
| 44 | i32 state |
| 48 | i32 subState |
| 52 | bool8 enterStateInner |
| 53 | bool8 isSwimming |
| 54 | i32 pathCount=N |
| 58 | N×vec3 path |

NetworkPosition 固定 **28B**：vec3 positionS, vec3 position, f32 angleY。

| opcode / 方向 | 正文 | 正文大小 |
|---|---|---:|
| 50 C2S / S2C | [G only S2C], i32 flyState, i32 flySubState | 8 / 16 |
| 51 C2S / S2C | [G only S2C], E, f32 angleY | 8 / 16 |
| 52 C2S / S2C | [G only S2C], E, NetworkTransform, bool8 enterStateOuter | 63+12N / 71+12N |
| 53 C2S / S2C | [G only S2C], E, NetworkPosition, bool8 enterStateOuter | 33 / 41 |

每帧长度再加4。证据：[NetworkTransform.cs:126–190](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NetworkTransform.cs#L126-L190)、[NetworkPosition.cs:11–42](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NetworkPosition.cs#L11-L42)、[GameSession.cs:1830–1866](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1830-L1866)、[handlers:3368–3425](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3368-L3425)。

### 容易错的语义

- positionS 由 `Hero.Controller.PositionReal` 填；position 由 `MovementComponent.m_MoveData.xyz` 填。不能凭 S 后缀称它为已经确认的 server position。
- 当前 C2S52 `FromTransform` producer 不填写 state/subState/isSwimming/path，故这条调用实际默认 0/0/false/0；innerEnterState 默认 true，outer 布尔由调用参数决定。decoder 的变量 schema 仍必须完整保留。
- S2C52 实际使用 position、rotation.y、speed/speedY 和 outer enterState 做 remote extrapolation；并非全部结构字段都参与。S2C53 读 positionS，但调用 NetEndMove 时只传 position、angleY、outerEnterState。
- `NetworkTransform.FromNetPacket` 的 pathCount 是 **i32**，玩家 nav path 的 N 是 **u32**。负 pathCount 会使原循环不执行；兼容实现仍应安全拒绝负数并标识为防御性差异，不拿漏洞当规则。
- `MovementComponent.cs:331–374` 先在本地按输入速度×delta 移动并追加 54；`590–684` 的发送门控是有变化/已经移动、非某些 teleport状态、立即标志，或方向变化且距上次 >0.2秒，或约1秒 fallback；停步只发一次。它不是每 0.2秒无条件状态广播。
- `RemotePlayerComponent.cs:347–382`：非零速度时位置差 >3 Unity单位可直接设当前位置，然后朝 `position + predictTime*speed*forward` 预测点模拟；零速度立即 SetPosition 并可站立。**这个 3 是观察者显示修正阈值，不是服务器验证阈值，更不是 GS `<16` 到达范围。**
- 构造函数把 predictTime 设3，但 Awake 覆盖为8；更新函数在特定报文间隔下±0.02并限0.2..8.5。不可只看常量名编成固定3秒/100毫秒网络缓冲。`RemotePlayerComponent.cs:41–46,293–317,390–405`。
- `PlayerController.cs:1101–1119` 仅非 Hero 创建 RemotePlayerComponent；52/53 handler 无 null保护，因此不能安全地直接把同包回显给 Hero。50亦用 RemotePlayer。首片不开放手动移动代替路径移动。

## 4. 辅助速度、时钟和证明流

| opcode | 方向与正文 | 大小/触发 |
|---|---|---|
| 54 | C2S：f32 totalCostTime秒, f32 realMoveSpeed, u32 E, 重复(vec3 pos,vec3 dir,f32 costTime秒) | 12+28N B；**没有 count**，直到正文尾；仅非空时 flush |
| 56 | S2C：u32 E,u32 ackKey,f32 realMoveSpeed | 12B；先flush旧proof，更新速度，回57 |
| 57 | C2S：u32 E,u32 ackKey | 8B；对56的明确 ACK |
| 6 | S2C：u64 serverSystemTime毫秒 | 8B；建立本机单调毫秒偏移并启动专门线程 |
| 7 | C2S：f32 min(deltaTimeView,0.125),f32 min(surplusTime,0.125),u64校正服务器毫秒 | 16B；约1000毫秒，非世界快照 |

证据：[MoveProver.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/MoveProver.cs#L44-L189)、[56消费](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3427-L3436)。

56 无对象 GUID，是本连接 Hero 速度。观察者路径速度另由 Unit float属性9提供。`Hero.cs:576–579` 与 `Unit.cs:880–883` 是两条不同读取链。首次真实导航前两者均须准备。

6 的 SetServerSysTime 直接 `Thread.Start`；它不是可任意重复的校时刷新包。连接时 Enable(54,7) 创建线程且启动每帧proof flush；6 才启动clock报告线程。不能每 tick 发6。

54/7 的手游服务端验证函数不在本仓；新服务端如何安全处理数值、速度epoch、最大帧耗时和路径证明必须列明新适配规则，不能称已恢复原版反作弊。

## 5. 服务端 Unit 路径与动作停止

这些包与玩家47族不同；只因都叫“移动”不能混装。

| opcode | 严格正文顺序 | 正文大小 |
|---|---|---:|
| 215 | G,P,D,vec3 facePosition,T,K,I,N,N×vec3 | 68+12N |
| 216 | G,P,D,I | 36 |
| 217 | G,P,D | 32 |
| 218 | G,i32 changeType；type0再f32 keepDist，type1再vec3 facePosition | 16 / 24 |
| 219 | G,P,D,vec3 targetDirection | 44 |
| 220 / 221 | G,P,D | 32 |

`PathMoveComponent.IsFacePos()` 以 facePosition.y `<2.1474836E9f` 判断是否生效。玩家路径直接把它设 float.MaxValue；不能把缺失的玩家 facePosition 硬补进47。218未知类型本helper不读额外值，不代表规范允许任意尾。

证据：[handler:1436–1539](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L1436-L1539)、[server路径体](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PathMoveComponent.cs#L87-L121)、[change](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/PathMoveComponent.cs#L540-L551)。

动作停止不是统一清空所有组件：49/217只停 PathMove，53停 RemotePlayer；64重定位亦未证会清空手动移动/RemotePlayer推演。死亡、技能动画停止是其它 handler，不在普通地面路径首片范围内。

## 6. 重定位、坐标与单位

- 63 S2C：G,vec3 direction（20B），调用 FaceRealTransform；若为 Hero 则停自动导航。
- 64 S2C：G,vec3 position,vec3 direction（32B），调用 RelocateRealTransform 和 RelocateNetTransform；若为 Hero 停自动导航。
- `LocatableController.PositionReal` setter **强制 y=0**，而 `Locatable.RelocateNetTransform` 原样保存 pos.y。因此“整个协议所有Y都无用”也不正确。导航/碰撞在 Unity XZ 地面、Y高度模型中工作；首片 ground-only可固定Y=0，需标记适配范围。
- `NetworkTransform.AngleY` 作为 `Quaternion.AngleAxis(...,Vector3.up)`，NetworkPosition angleY取Euler y；故角度为 degrees，正向默认 Unity forward(+Z)。vec3 direction 是方向向量，不是 yaw 数字。
- 路径以距离/速度及速度×秒运算，故移动速度单位为 Unity坐标单位/秒；未证 Unity单位=米，未证 PC坐标单位换算。
- GS 已证整数位置单位=1024 fixedpoint、格=32整数单位；默认18逻辑tick/秒，speed是每次动作回调名义native步长，单段最多31。

### 必须明确的新坐标适配选择

建议写成配置而非隐含常数：

`mobile=(originX + scale*gsX, groundY, originZ + scale*gsY)`，scale>0。

逆变换、取整/溢出/负坐标处理必须固定；首次测试用同一张已知平地、明确原点和比例，不从路径长度或 opcode 猜比例。若采用该无反射轴映射，GS方向0/16/32/48分别映射Unity +Z/-X/-Z/+X；yaw可由方向查表 `atan2(dx,dz)` 求得，四主轴为0/270/180/90度。对斜向使用GS实际整数查表向量，而非宣称均匀角的浮点值完全相同。

名义速度 `mobileSpeed = scale * nativeStep * configuredTickRate` 仅适用于正常稳定配置和对应动作分支，不能保证碰撞后真实速度或异常时钟速度。不要把18作为广播Hz。

目前 **比例、原点、terrain高度/障碍/导航映射、manual velocity到GS命令的映射** 都未从跨端来源证明。允许作为明确NEW选择实现，但不得写成“原版证实”。

## 7. GS→手游语义映射与保留未知

GS已读取证据：`../jianxia-restored-20261014/network-repo/docs/gs-network/GS_WORLD_SYNC_PHASE2.md`、`gs-network-movement-authority-20261013/REPORT.md`。GS样本 `5988037fa7f800370581c30c23d3b12a37655a9c`，ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

| GS 事实 | mobile 绑定建议 | 状态 |
|---|---|---|
| 当前连接绑定玩家；命令输入目标X/Y | C2S47的target→连接所属实体目标；P/D/proof为报告 | 显式适配；不直接写位置 |
| 队列5条；tick消耗命令、建立移动、正常成功后广播；广播先于该次位移 | 建立成功事件→观察者47；source P取服务端当时位置 | GS时机已证；新编码与路径生成是适配 |
| command2积压筛选；18/24跳过该筛选 | 首片选command2式普通目标语义，保留队列行为 | 不能套进所有移动族 |
| 继续移动每tick不重发command包 | 不每tick补发47，也不把C2S48直接回声广播 | 已证边界 |
| 周期最小状态调度独立 | 48仅承载明确选定的权威path-progress同步事件 | 具体phase/移动同步字段关联仍需设计，不能自行叫18Hz |
| GS含本人AOI发送分支 | 语义接收者保持原判定；mobile codec将47/48/49、52/53路由observer-only | 明确consumer适配差异 |
| 排队command1可设idle并正常成功广播 | C2S49(false)→排队stop意图；已执行stop→观察者49，P为权威停点 | 显式适配；keepServerMoving=true不套用 |
| command13本地停止不置广播标志 | 不凭command13强造广播stop | 事实保留 |
| 显式重定位已证 | 64编码已证重定位坐标/方向；不可擅自推定未知方向 | 新编码、GS显式事件来源 |
| 自然到达/阻挡失败设idle，无本地专用stop包证明 | 初片不宣称自然到达一致；另可从真实moving→stand产生49/217 | 可选NEW通知差异 |

GS旧opcode0x23/0x26和mobile decimal47没有数值关系；禁止直接按数字复用布局。GS命令 arg3高16位速度、低16位地图逻辑不是mobile speed epoch。

没有闭合也不应伪造：手游原服54/7校验、epoch过期策略、拒绝回包、pathSeq/重发机制、GS专用self误差回拉阈值、所有技能/游泳/坐骑/offmesh规则、完整跨图与同连接旧包隔离策略。可以为NEW制定最小安全策略，但单独记录。

## 8. 最小验收垂直片（本批不实施）

### 前置

1. 两个真实玩家会话A/B已按真实玩家创建/进入世界；A是移动者，B是观察者。A对B显示使用TYPE_PLAYER(TID11)的完整同一GUID，不用Creature替身。
2. 指定一张平地测试区域，固定坐标轴、比例、原点；权威服务端位置初始化独立于之后上报。
3. A收到56并回57；B的A对象float属性9同步同一名义速度；双方正帧/LZ4/身份已有独立可用实现。6/7只按连接初始化，不作世界tick。
4. 首片使用导航path模式、keepDist=0、无技能/飞行/附件/offmesh、单条可通行直线路径。允许解析54但完整手游反作弊不列入通过条件；具体处理必须保留日志与安全输入校验。

### 事件链

1. A触发本地导航，产生54(有片段时)和47，继续本地预测；不等待网络确认。
2. 服务端安全解码，绑定A自己的实体；验证字段有限/长度/路径数上限、地图可用和目标范围。把target转换为普通GS目标命令。报告P不覆盖权威位置；客户端waypoint不能绕过服务器障碍规则。
3. 按GS正常队列/tick执行：动作建立后、该tick位移前，在AOI语义接收集合中取B，生成合法47。服务端必须提供可遍历的合法path；简单直线路径是测试区域内的新适配，不声称已恢复手游服务端导航。
4. 之后tick推进权威位置；A发48与54不意味着服务端应每包回显。B按收到的path与属性9模拟。首片无周期移动48权威调度证明时可以不制造定时48；若需要它，记录选定GS状态同步事件的适配契约和索引合法性。
5. 用户明确停止A自动导航，A发送49(false)。服务端将其作为stop意图，在GS命令真正执行且广播事件成立后给B49，使用服务端最终位置/方向。不能把A包内坐标当停止落点。
6. A本地已停止，B平滑到服务端停点，服务端保持idle。检查B与权威停点一致；A与权威坐标差异须真实记录，不用64伪装未知自动纠偏。因此这是“真实输入→服务端权威动作→观察者同步”的最小闭环，**不是已完成owner reconciliation**。
7. 独立测试一条由已证GS显式重定位触发的64，确认位置与方向、Hero自动导航停止及其可能追加49的回调；不要把手动输入继续推进误判为64没到达。

### 必测反例与边界

- 同一opcode C2S/S2C不得共享错schema；49多/少bool与52双bool分别验证。
- 47剩余列表和非零I；48索引在当前列表范围内；到点后禁止越界48；start N=0必须拒绝/不发给原消费者。
- 完整GUID、错TID/错SID、未知对象；运动前真实Player创建；重新进图旧路径不得污染新实体。
- A不收到52/53 owner echo；47/48/49首片亦不回显A；B正确消费。
- A上报P大跳变但target正常：服务端不直接跳；不伪称已恢复反作弊阈值。
- 明确stop前后顺序、队列满/积压command2、目标过近、服务端阻挡失败；失败/未建立动作不能冒充成功47 ACK。
- 56更新先flush旧proof，再更新E+speed，57回同E/key；观察者属性9同步，不能只改Hero速度。
- 原transport定长/溢长/分片另验；普通帧长度小于4、大于65535或数组剩余字节不足安全拒绝。

### 自然到达后续适配（另列）

可以从GS真实状态 moving→stand 产生一次 mobile stop event，编码49/217，保留GS终点，不将其吸附到手游目标。记录触发原因(到达/阻挡/命令)和通知是否发给owner。若发Hero49，它会启用SmoothStop并暂时使CanSyncPosition2Server=false；这确为可用消费者路径，但不能偷换成原版ACK/纠偏。需要独立解决本地继续输入与陈旧停步竞争，再扩大验收。

## 9. 交付与验证结果边界

- `MOVEMENT_WIRE_CONTRACT.json`：28个方向/变体，完整已观察字段顺序、偏移、长度、条件与固定ref行号。
- `SOURCE_MANIFEST.json`、`source/`：29个原始CRLF源文件，Git blob SHA1逐个等于固定tree，另有SHA256；没有从旧NEW回填协议。
- `verify_contract.py`、`VERIFICATION.json`：源文件身份、证据行范围、字段顺序锚点、28项schema、结构尺寸、LE目标字节goldens和基本失败输入断言。
- 纯Python验证不执行Unity/GS，不证明socket、游戏资产、客户端实例或重建服务端已互通。这里交付的是可实施的静态契约及明确适配边界。
