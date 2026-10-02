# 剑侠 2 协议与服务端还原审计

- 基线：私有仓库 `balbalbal-tech/jianxia2`，提交 `10997606fbcb870f23762487239e6a5fa9f7db72`
- 审计日期：2026-10-02 UTC
- 方法：固定提交的 GitHub 只读源码、文档、目录清单。未连接原游戏服务器，未执行仓库二进制，未验证现网行为
- 范围：当前 Unity 裁剪移植版的客户端协议、进程内 FakeServer、与原服务端兼容性的证据缺口
- 本文件是源码审计与实现边界，不是完整服务端实现或完整原版协议规格

## 审计后续：已按用户确认转为新版实现

用户在 2026-10-02 确认无需照搬原版缺失逻辑，允许设计新的服务端规则。后续实现因此不再等待原版数据库/脚本补件。本文下方“需补件/原版互通”的要求仅适用于未来声称原版兼容的情形，不是当前新版开发的阻塞条件。

已落地于迁移 target 的 `shared/` 与 `server/`：.NET8 真 TCP 回环服务，原始 LE 帧头与二进制 primitive codec，明确版本1的1000+ JSON扩展，PBKDF2本地账号、会话票据、角色归属、服务器世界状态/移动/战斗/库存/任务/聊天和原子JSON存档。扩展编号与具体字段见 `target/shared/PROTOCOL.md`/`Protocol.cs`，新数值见 `target/server/data/game_rules.json`，实现边界见 `target/server/README.md`。已知旧opcode不被悄悄赋予新字段：Hello/Ping保留二进制格式；其余原版玩法使用显式新协议，未实现的旧操作明确拒绝。

随后还检查了另一个参考仓库 `balbalbal-tech/gs` 固定提交 `5988037fa7f800370581c30c23d3b12a37655a9c`，其中有Lua与settings/pak材料。见同目录 `reference-server.md`。这些材料与jianxia2本提交的ID/版本/协议一致性仍未证明，因而没有把它们伪装为已恢复的原版数值。jianxia2自身未包含worlddb等运行数据的盘点仍成立。

独立TCP测试已覆盖codec/半包、账号会话/归属、多人广播、移动/碰撞、战斗资源/冷却/伤害/死亡、物品幂等/掉落/任务和新GameServer实例的重启持久化；具体最终场景与断言数以 `target/docs/QA_NETWORK.md` 为准，避免本审计复制过时测试计数。

## 新版后续交付范围（第二阶段）

新版服务端继续扩展为29个真实独立地图zone、按地图隔离的怪物/NPC/掉落/聊天与导航、持久化Travel；25种新定义物品、3装备槽、商店买卖、材料锻造、技能rank、29图委托；持久化私有组队波次副本与一次性成员领奖；好友/队伍/私聊/双确认交易，以及保留全部档案的角色封存/恢复。公共快照限制AOI并隐藏他人背包/金币/任务/技能。原来的单地图fixture仍用于729条兼容断言。后续的完整测试数、计时与源码hash以target/docs/QA_NETWORK.md为准。本段是新设计实现状态，不改变下文对原Unity源码缺失/裁剪之处的审计判断。

## 1. 结论与迁移边界

1. **当前可据源码重建的是“裁剪客户端 + 本地协议夹具”**。FakeServer 默认开启，`FakeConnection.Start` 直接回调 `OnConnected`；`TryWrite` 把发送缓冲区交给进程内单例，回复直接进入 `PushRecvPacket`。没有监听端口、独立进程、数据库或多用户隔离。配置中的 `127.0.0.1:9001` 是此路径的参数，不是已经存在的监听服务。依据：[FakeConnection.cs:16](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeConnection.cs#L16)、[FakeServerConfig.cs:3](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServerConfig.cs#L3)、[Session.cs:74](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/Session.cs#L74)
2. **当前仓库的 TCP 路径没有真正的 LZ4 压缩**。`KConnection` 保留了流式压缩/解压调用，但 `lz4.cs` 返回假指针并执行 `Buffer.BlockCopy`，Flush 输出零字节。当前移植版的 socket 字节因此仍是未压缩帧；文档描述的原生流式 LZ4 不可当作本提交已实现能力。若要求兼容原服务端，必须另取原 codec 的源码/格式或合法已录制样本。依据：[KConnection.cs:290](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/KConnection.cs#L290)、[lz4.cs:5](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/lz4.cs#L5)
3. **登录、角色、战斗和换装都是有限夹具**。真实 HTTP 身份验证已被移除；登录接受任意输入，角色固定返回两个，选角自动选第一项，战斗固定自伤 10 并把 HP 设置为 90，武器从客户端表循环取值。不能把“能进入地图/播放攻击”当作服务端还原完成。依据：[LoginServer.cs:22](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Port/LoginServer.cs#L22)、[GameSessionHandler.cs:513](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L513)、[FakeServer.cs:413](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L413)
4. **708 是 opcode 分派槽数，不是已实现服务端数量**。`GAME_OPCODE` 按顺序定义 0–707，708 为 `CSMSG_COUNT`。客户端注册 336 个普通 handler、6 个 RPC handler；静态筛查其中 247 个只有注释和成功返回，剩余 95 个仅表示存在可执行语句，并不证明完整功能。FakeServer 只有 12 个入站 switch case，其中 189 仅忽略；11 个会生成夹具回复。依据：[GameSessionHandler.cs:17](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L17)、[GameSessionHandler.cs:4391](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4391)、[FakeServer.cs:33](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L33)
5. **当前 82/CreateObject 载荷是有意裁剪的变体**。Unit 创建数据未读 buffs/cooldowns，Player 未读 InteractiveData，Hero 未读 quests/unlock functions/buffs/cooldowns/modifiers/replacement-spells。夹具相应不写这些段。与未裁剪原客户端/原服务端直接互通没有证据。依据：[Unit.cs:202](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/Unit.cs#L202)、[Player.cs:64](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/Player.cs#L64)、[Hero.cs:774](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/Hero.cs#L774)
6. [服务端还原开发流程.md](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Docs/%E6%9C%8D%E5%8A%A1%E7%AB%AF%E8%BF%98%E5%8E%9F%E5%BC%80%E5%8F%91%E6%B5%81%E7%A8%8B.md) 引用原开发机上的 GS0 目录、`SO2GameSvrD`、`script/*.lua`、`settings/*.txt` 和 pak 文件；这些是**文档声称拥有的外部材料**。随后完成的本地固定提交浅克隆包含 146,183 tracked files，`git ls-files -z` 全量盘点确认 **0 个 .lua，0 个 .bin/.bytes/.pak/.db/.sqlite 文件**，且没有所述 GS0 服务端目录/二进制/配置。worlddb.bin、script.bin、text.bin、settings_s.pak、maps_s.pak 均未随仓库提供。文档“二进制只是 socket/调度/校验壳，因此不必还原”的判断不是本次已证实事实

## 2. 帧、基础类型与 RPC

### 2.1 当前 socket transport

`KConnection`：DNS → IPv4/IPv6 TCP stream socket → NoDelay=true → 异步接收/发送 → （目前是 pass-through 的 lz4 wrapper）→ 普通帧拆包 → Session 队列 →主线程 `Update` 分派。没有此路径的 TLS、加密、MAC、opcode 混淆或 protobuf 证据。UDP 相关 enum 名称不能证明 UDP 实现。[KConnection.cs:130](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/KConnection.cs#L130)、[KConnection.cs:265](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/KConnection.cs#L265)

普通帧：
```text
u16 total_size   // 包含 4 字节帧头，合法范围 4..65535
u16 opcode
byte payload[total_size - 4]  // 最大 65531
```

整数在当前目标/夹具中按 little-endian 使用。NetBuffer 数值写入实际用原生内存拷贝，读取用 BitConverter，未做 endian 转换；FakeServer 帧头/数值读取显式 little-endian。跨平台新实现应明确选择 LE，不能继承宿主 endian 假设。float32/float64 为相应 IEEE 位模式；bool 1 byte，读入非零即真；char 也是 1 byte。[NetPacket.cs:70](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/NetPacket.cs#L70)、[NetBuffer.cs:160](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/NetBuffer.cs#L160)、[FakeServer.cs:20](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L20)

其他类型：
- `NetBuffer.Write(string/byte[])`：u16 字节数 + UTF-8/原字节；零长度读为 null。当前 writer 对 >65535 长度仅窄化前缀却仍追加全部字节，迁移实现需要边界拒绝
- **BinaryHelper 的 string/byte[] 使用不同前缀**：无符号 7-bit continuation varint + UTF-8/字节；序列/字典长度也用此 varint。不要把一个全局 string 编解码器用于所有载荷
- Vector2/3/4：按 x,y[,z,w] 顺序的 float32；协议层保留值，引擎朝向显示转换应单独处理
- ObjGUID：u64，低 32 bit=UID，接着 16 bit=TID，最高 16 bit=SID；Hero TID=13
- InstGUID：u64，低 32 bit=UID，接着 16 bit=MAPID，最高 16 bit=TID；`MakeInstGuid(1,1)` 默认 UID=0xFFFFFFFF
依据：[NetBuffer.cs:180](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/NetBuffer.cs#L180)、[BinaryHelper.cs:83](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Core/BinaryHelper.cs#L83)、[Utils.cs:237](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Core/Utils.cs#L237)、[ObjGUID.cs:3](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Object/ObjGUID.cs#L3)、[InstGUID.cs:3](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Object/InstGUID.cs#L3)

### 2.2 大包接收

外层仍是普通帧，opcode=65535；每个 fragment payload 的前 4 字节是同一 u32 fragment ID。首片 ID 后的拼接内容从 `u32 large_total_size, u16 real_opcode` 开始。其余片去掉各自 ID 后追加。外层 payload 长度 <65531 表示最后一片；拼好后验证 large_total_size = 剩余 payload 长度 +6。

这是当前**接收**实现；SendDoubleBuffer 普通写包仍拒绝 total_size>65535，没有实现对应发送端分片。不能写成“双向分片已齐全”。严格满片边界如何以额外尾片终止，需要自己的边界测试/合法样本确认。现实现无重组总量、片数、寿命限制，不应原样作为不可信网络输入解析器。[Session.cs:182](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/Session.cs#L182)、[SendDoubleBuffer.cs:132](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/SendDoubleBuffer.cs#L132)

### 2.3 RPC 不是每包都有的头

- RPC 请求尾部：`u64 sn`，8 bytes；普通请求没有这段
- RPC 回复 opcode 41，尾部：`u64 sn, i32 err, bool eof`，13 bytes
- `RPCUtils` 从尾部读取并 Shrink，业务读头仍保持原位置
- `AsyncRPCInvokeAndCheck` 的业务回复另有开头 i32 result；这是业务字段，与尾部 err 不同
- 客户端对服务端 RPC 请求回复用 opcode 40；XRPC 回复用 39
- 接收方向的 RPC handler 槽为 211、398、458、470、537、699，先移除 8-byte 请求尾部再调用
- 默认超时 5 秒；断线应把 pending RPC 标为 err=2。但当前 GameSession 的断线 override 完全注释，未调用基类，实际清理行为不能信任
- `OnRPCReply` 收到一次就从 pending 表删除，未按 eof 保留；尽管字段存在，不能宣称已支持流式多段回复

依据：[RPCUtils.cs:5](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/RPCUtils.cs#L5)、[RPCSession.cs:33](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/RPCSession.cs#L33)、[RPCSession.cs:64](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/RPCSession.cs#L64)、[GameSession.cs:672](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L672)、[GameSession.cs:1958](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L1958)、[WaitRPCPacketResp.cs:11](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/WaitRPCPacketResp.cs#L11)

## 3. 实际启动、登录、会话顺序

1. LoginServer.StartLogin/StartCreateAccount 保存输入，设置 AccountId=10001、空 session/token，再 FakeServerBoot.Connect
2. Session.ConnectServer 根据 IsActive 选 FakeConnection 或 KConnection。GameSession.OnConnected 设置 Running，Enable MoveProver(54,7)，SendHello
3. C1 Hello(i32 version=1) → S2 Hello(i32 result)。非零关闭；零触发 DB 加载 gate
4. tblMapInfo 为空时等待 DBMgr.AsyncLoadDB 的 callback；有表直接发 C22。回调/发包都写死 gsID=0、acct=10001
5. C22 当前顺序：五个 NetBuffer string（deviceModel、operatingSystem、graphicsDeviceName、graphicsDeviceVersion、platform），u32 channel=0、i32 lang=0、u32 gsID、u32 acct、u16-length byte[]=空、u16-length string=空、bool=false
6. S23 顺序：u32 gsID、i32 result、NetBuffer string message、NetBuffer byte[] reconnectToken。当前 handler 丢弃 gsID/token；result=0 无条件 C31；错误仅 log
7. C31 无 payload → S32 连续 InstPlayerPreviewInfo records，**没有记录数**，直到 payload 耗尽。当前 handler 自动 C33 登录第一条，无交互选择
8. C33 u32 playerId → S34 i32 result=0 → S42(ObjGUID,InstGUID,Vector3 pos,Vector3 dir) → S44(ObjGUID,InstGUID,Vector4 pos-and-heading)
9. 地图完成后 C45 无 payload → S82 裁剪版 Hero 创建数据 → S56(u32 inst,u32 key,f32 speed)
10. 此后按客户端调用可能触发技能查询/坐骑/装备等夹具；无可靠 logout、断线重连、恢复账户/角色状态链

依据：[LoginServer.cs:22](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Port/LoginServer.cs#L22)、[GameSession.cs:314](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L314)、[GameSession.cs:328](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L328)、[GameSessionHandler.cs:338](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L338)、[GameSessionHandler.cs:466](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L466)、[FakeServer.cs:150](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L150)

安全与生产边界：
- 当前 LoginServer 将明文 password 放入 PlayerPrefs；不要让用户输入真实密码，不要迁移此存储行为
- 任意账户/角色 ID 均未鉴权。FakeServer 单个 static s_lastLoginPlayerId 和武器 index 供全局共享，不具备多 session 权限/状态边界
- Disconnect override 未设置 Disabled，未停止 MoveProver，未清理 RPC；原来的重连和心跳启动代码只存在于注释
- Hello 版本在 FakeServer 未验证；22 的账户/票据字段也未读取。成功响应不是认证成功的证据

## 4. FakeServer 完整入站能力表

| C opcode | 当前请求载荷 | 夹具回复 | 实际覆盖/限制 |
|---:|---|---|---|
| 1 | i32 version=1 | 2: i32 0 | 不解析、不验证版本 |
| 3 | 空 | 4: i64 0 | 固定时间 0，无真实时钟 |
| 22 | 见 §3 | 23: u32 0,i32 0,string “ok”,bytes 空 | 不鉴权、不创建 session |
| 31 | 空 | 32: 两个固定 preview records | 不读取数据库 |
| 33 | u32 playerId | 34 +42 +44 | 任意 ID 接受，全局覆盖 hero ID |
| 45 | 空 | 82 +56 | 固定地图 1、原点、Hero proto 900/cfg1011 |
| 187 | i32 spellId,u32 spellSN,ObjGUID target,Vec3 effectPos,u32 speedSyncInst,Vec3 pos,Vec3 dir | 188 +193 +195(0.3s)+197(1.2s)+174+176+85+198 | 只解析前 8 bytes；不校验目标、范围、资源、冷却；固定 self-hit |
| 189 | u64 spellInstGuid | 无 | 仅日志 “ignored” |
| 421 | u64 sn 的 RPC 尾部 | 41 +185 | 只返回一个普攻、30槽中仅槽0 |
| 112 | bool show +u64 sn | 41(i32 result=0 +meta)+84+56 | 首个合法客户端坐骑表项；无拥有权或消耗校验 |
| 98 | u32 slot,u32 tgtSlot | 102 +417 | 忽略指定槽，循环客户端表内武器，写死武器槽10 |
| 100 | u32 slot,u32 tgtSlot | 103 +417 | 忽略指定槽，清空武器槽10 |

**除此之外全部走 unhandled 警告。** 特别是 C27/29/35、C7/47–54/57、聊天、任务、组队、公会、交易、商店并未在 FakeServer 实现。文档的“27/28、29/30 已实现”和“15 opcode 组”不能覆盖源码现状。表以 [FakeServer.cs:33](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L33) 为准，发送端以 [GameSession.cs:347](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L347)、[GameSession.cs:557](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L557)、[GameSession.cs:1749](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L1749) 为准

## 5. 必须精确复现的载荷细节

### 5.1 CharacterList/32

每条 InstPlayerPreviewInfo：
```text
u32 ipcInstID
varstr ipcNickName
u32 appearance.charTypeId, u32 appearance.cfgId
u8 ipcCareer, u8 ipcGender
i64 ipcExp
u32 ipcLevel, u32 ipcVipLevel
i64 ipcCreateTime, i64 ipcLastOnlineTime
varstr ipcEffectItems
u32 preview.lastMapId
```
其中 varstr 是 BinaryHelper 7-bit 字节数前缀，不是 NetBuffer 的 u16 前缀；两个嵌套对象直接串联，无对象标记或长度。两条测试名称各有四个汉字，因此 UTF-8 长度前缀是单字节 0x0c，而不是 0x0c 0x00。[InstPlayerPreviewInfo.cs:58](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Data/InstPlayerPreviewInfo.cs#L58)、[IpcAppearance.cs:13](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Data/IpcAppearance.cs#L13)、[IpcPreviewValue.cs:10](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Data/IpcPreviewValue.cs#L10)、[XBinaryHelper.cs:94](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Data/XBinaryHelper.cs#L94)

### 5.2 Hero CreateObject/82 的当前裁剪布局

```text
ObjGUID guid
i32 values32[38]
i64 values64[80]
InstGUID instance
Vec3 position, Vec3 direction
u32 modelId, u32 spawnAgeMs, i32 remainingLifetimeMs
ObjGUID master; if nonzero: str16 masterName
ObjGUID attached; if nonzero: str16 attachedNode
u32 charPrototypeId
bool isDead, bool isInCombat
bool isMoving; if true: PathMoveComponent movement branch
bool isTurning; if true: PathMoveComponent turn branch
str16 slogan, str16 name, u32 cfgId
u32 guildId, str16 guildName, i8 guildTitle, str16 guildNickname
bool hasPlayerPath; if true: player nav path branch
u16 equipCount; repeated: u32 slot + inst_item_prop
u32 equippedTitleId, bool titleUsesNickname
if titleUsesNickname: str16 titleNickname
u32 capacities[5]
7 × (u16 itemCount; repeated: u32 slot + inst_item_prop)
bool isStealthLogin
```
动态 movement/path 分支并未被夹具覆盖，不能用该“false 分支最小包”作为所有对象的完整规格。38/80 只适用于 Player/Hero；其他对象有不同属性计数。当前夹具写值：S32[4]=1，F32[9]=2，S64[3/4]=100、S64[5/6]=50，proto=900、cfg=1011，其余很多为0。它们是让现有表/模型读通的选择，不是原版角色初始化规则。方向 +Z 非零；默认全零四元数问题属于现客户端实现约束。

依据：[ObjectProperty.cs:34](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Object/ObjectProperty.cs#L34)、[Locatable.cs:60](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/Locatable.cs#L60)、[Unit.cs:202](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/Unit.cs#L202)、[PathMoveComponent.cs:86](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/PathMoveComponent.cs#L86)、[Player.cs:64](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/Player.cs#L64)、[Hero.cs:774](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/Hero.cs#L774)、[ItemStorage.cs:156](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/ItemStorage.cs#L156)、[FakeServer.cs:178](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L178)

### 5.3 增量属性、装备和技能

- 84：ObjGUID + ceil(values32Count/8) 原始 bitmask bytes + 按置位索引递增排列的 i32 值；Hero mask=5 bytes。MountID=S32[32] → mask byte4 bit0
- 85：ObjGUID + ceil(values64Count/8) mask +对应 i64；Hero mask=10 bytes。HP=S64[3] → byte0 bit3。mask 无独立长度前缀
- 102：i32 slotType,u32 slot,inst_item_prop；103：i32 slotType,u32 slot；417：ObjGUID,u16 count,重复 u32 slot+inst_item_prop
- inst_item_prop 首部是七个 u32：itemSN,itemGuid,itemTypeID,itemCount,itemOwner,itemCreater,itemStatus。**仅当 itemStatus=0 才到此为止**。非零按状态位读取到期时间、次数、字符串属性、装备强化、耐久、随机词条、宝石、秘籍、坐骑装备等条件段；不能把真实背包固定化成28 bytes
- 421 的 41 业务体：u16 count，重复 u32 spellId,u32 level,u32 proficiency,u32 extLevel，最后追加 RPC meta
- 185：固定30组 (u32 spellId,u32 level)，没有 count
- 188：u32 spellSN,u64 spellInstanceGuid,i32 result
- 193/195：ObjGUID caster,Vec3 pos,Vec3 dir,u64 spellInstance,u32 spellId,u32 level,ObjGUID target,Vec3 targetPos,u32 spellSN,i32 value5,u32 value6,i32 value7,f32 value8。尾部含义应循 SpellExhibitionMgr 参数继续核实，不能凭混淆变量名发明语义
- 197：前9项同上，然后 i32 value5,bool canceled,i32 interruptReason
- 198：ObjGUID,u32 cooldownType,u32 spellId，随后 u64 RecoveryTime,u32 StorageMax,i64 elapsedValue,f32 MoreCount,i32 CDTime,i32 CDPctTime,f32 ExtraMax,f32 ExtraRecover；接收端将 elapsedValue 换算为本地开始时间，不能直接当 Unix 时间
- 174/176 fixture 固定攻击者=受害者=hero；176 finalHP=90，85 再同步90。无怪物、掉落、仇恨、死亡/复活或属性公式权威计算

依据：[BitMask.cs:18](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/BitMask.cs#L18)、[ObjectProperty.cs:168](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Object/ObjectProperty.cs#L168)、[inst_item_prop.cs:177](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/inst_item_prop.cs#L177)、[GameSessionHandler.cs:3845](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3845)、[SpellCooldownInfo.cs:22](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Combat/SpellCooldownInfo.cs#L22)、[FakeServer.cs:279](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L279)、[FakeServer.cs:589](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/FakeServer/FakeServer.cs#L589)

## 6. 移动与时间同步现状

- `MoveProver.Enable(Instance,54,7)` 存在；路径片段54业务体为 f32 totalCostTime,f32 moveSpeed,u32 speedSyncInst，后接若干 (Vec3 pos,Vec3 dir,f32 costTime)，直至 payload 结束，无 count
- 7 时间回传体为 f32 deltaTimeView,f32 surplusTime,u64 serverSysTimeMs；但启动该线程需要 `SetServerSysTime`，S6 handler 当前为空，因此不能假设此链已运行
- C47/48/49、C51/52/53 的主要发送体已注释；对应接收 handler 47–53 也为 no-op
- 56 为 u32 inst,u32 key,f32 speed；有实际移动速度更新，但客户端省略57回执，FakeServer也未处理57
- FakeServer未处理移动54，未验证坐标/碰撞/速度/时间，也未向其他玩家广播；当前可移动画面不是多人网络移动
- S4 的 i64 值由 AppTime.RealServerTime setter 当成毫秒；getter返回秒。S5 startServerTime 按秒做天数计算，tz按秒偏移解释。夹具S4为0且不主动发S5；真实时钟单位要以代码路径/测试验证，不能把全部 long 时间统一为秒

依据：[MoveProver.cs:74](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/MoveProver.cs#L74)、[MoveProver.cs:110](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/MoveProver.cs#L110)、[GameSession.cs:1780](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L1780)、[GameSessionHandler.cs:385](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L385)、[GameSessionHandler.cs:3426](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3426)、[AppTime.cs:47](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Core/AppTime.cs#L47)

## 7. 真实独立服务端需要新增/恢复的边界

以下是由缺失能力导出的工作清单，**不是声称已有服务端代码**：

| 边界 | 仓库能提供的证据 | 仍需要确定/实现的内容 |
|---|---|---|
| 传输 | 当前 raw TCP framing、fragment接收、RPC尾部 | 流解析、限额、超时、半包/黏包、关闭清理；若连原服则先恢复真实 codec |
| 身份与会话 | C22/S23 字段顺序、原HTTP路径的注释 | 实际身份源、token校验、有效期、重放/多端策略、角色所有权；本地开发不接受真实密码 |
| 角色与持久化 | preview及裁剪create读写器 | account/character/item/schema、创建删除规则、存档事务、重连快照；当前固定角色不是持久化 |
| 地图/实例/AOI | 42/44/45/82/83、GUID布局 | 实例路由、spawn/despawn、玩家可见集、切图恢复；完整世界数据和服务端地图规则 |
| 移动 | 54/56及注释中的47–53 | 权威位置、速度和碰撞验证、广播、时钟同步；客户端NavMesh不是服务端权威 |
| 战斗 | Cast/Strike/Hurt/Cooldown载荷读法 | 技能合法性、目标范围、资源、冷却、状态机、伤害/命中公式、死亡/复活与同步顺序 |
| 背包/装备 | itemStatus条件解码、102/103/417 | item实例ID、拥有权、槽位校验、原子换装、属性计算、防复制；客户端DB不等于库存 |
| 脚本/数值 | 表类与文档提到的GS0路径 | 可用的真实script/settings/data、版本对应、Lua ABI/宿主API、任务调度与原生逻辑范围 |
| 社交/经济 | enum与大量已注释handler | 实际玩法、事务、安全和管理接口；不能按enum存在就报告已还原 |

尤其不能直接把 FakeServer 单例移入一个 socket listener 就宣称生产服务端：其状态依赖 Unity `Hero.Instance/DBMgr.Instance/X0.StartCoroutine`，并且多项响应通过客户端当前显示对象计算，与独立服务端的状态归属相反

## 8. 迁移前应回答的具体问题

1. 验收目标是**复现此提交的离线演示**，还是**兼容未裁剪原客户端/原服务端**？前者可保持当前夹具布局；后者必须补齐原协议和删除段
2. 文档引用的 GS0 服务端目录、Lua/settings/pak、合法日志、原 codec 源码/已录制数据，用户是否拥有并能提供？版本是否与此客户端对应？无需先运行未知 ELF
3. 首个联机里程碑需要单人持久化，还是至少双客户端同地图？若是后者，session隔离/AOI/移动权威不能延期到“全玩法完成后”
4. 新服务端采用全新本地账号/测试身份还是已有账号体系？不要将旧 LoginServer 的明文密码保存或“任意账号接受”沿用为认证
5. 数据/协议以当前 Git SHA 为真值，还是另有可授权访问的未裁剪 ExportedProject 与原世界数据包？发生差异时应固定哪个版本

当前可继续的无歧义步骤：为本提交建立明确标注的离线夹具，逐字节验证上述帧/RPC/preview/裁剪spawn，梳理数据依赖；所有“真实原服兼容/完整权威还原”声明保持未验证

## 9. 建议验收与安全测试（本审计未运行）

- 最小 golden frames：C1=`08 00 01 00 01 00 00 00`；S2成功=`08 00 02 00 00 00 00 00`；C31=`04 00 1f 00`；C33角色10001=`08 00 21 00 11 27 00 00`
- 将字符列表两个真实fixture逐字段 decode，再 encode，确认 varstr 与 str16 的不同、无 count、所有 bytes 被消费；不要只检查“读不抛异常”
- Socket parser 测试每个字节边界切片、连续多帧、空payload、非法size、未知opcode、65535大包尾片/交错片；设最大重组量与超时
- RPC 测试正常/超时/迟到/重复sn/未知sn/错误meta/不足13 bytes/断线，明确是否支持eof=false；不要继承当前pending表提前删除行为
- 82 fixture验证38/80字段、可选段分支、全部payload被消费；非Hero的属性计数单独测试
- 存储测试覆盖非零itemStatus每个已使用分支，不只测试28-byte空属性物品
- 两个独立session验证账号与角色归属、武器/HP不串号；当前static状态预期不能通过
- 移动/战斗负面测试：越速、过期序列、非有限float、无效GUID/slot/spell、资源不足、冷却中重复请求。服务器结果需由自己的状态推导
- 仅回环地址测试；禁用原配置自动外联。日志不得包含密码/token。未知原生二进制只做静态检查，不启动
- 运行结果区分“源码推导”“单元测试”“真实socket集成”“双客户端联机”“原版对包”，不得用一个标签代替全部

已发现需要修复/规避的具体实现陷阱：FakeConnection一次只取一个SendDoubleBuffer块，FakeServer解析器遇到跨块半帧直接break且未保存剩余；KConnection没有明确对0-byte TCP EOF调用Close；GameSession断线override空；RPC忽略eof；NetBuffer长度窄化和fragment无限增长。它们是移植设计输入，不是本次已修复或已触发的运行缺陷

## 10. 源码与文档冲突

| 文档叙述 | 固定提交的源码事实 | 采用标准 |
|---|---|---|
| 原生LZ4网络层 | lz4.cs为复制stub | 当前port按raw帧；原版codec未知 |
| 登录token、session、retry分支 | C22写空值，S23丢弃token，retry注释 | 认证/重连未还原 |
| 创建/删除角色已实现 | FakeServer无27/29，客户端28/30空handler | 不报告已完成 |
| 覆盖708 opcode/15组 | 708槽，12个case，189无回复 | 完整能力以switch表为准 |
| 82包对原版全量数据 | 多个中间段明确不读不写 | 当前裁剪wire variant |
| GS0玩法都在Lua，native仅壳 | 未获取/执行/反编译GS0材料 | 此判断未验证，不能保证完整还原 |

文档基线：[M1_启动与网络握手.md](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Docs/M1_%E5%90%AF%E5%8A%A8%E4%B8%8E%E7%BD%91%E7%BB%9C%E6%8F%A1%E6%89%8B.md)、[服务端还原开发流程.md](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Docs/%E6%9C%8D%E5%8A%A1%E7%AB%AF%E8%BF%98%E5%8E%9F%E5%BC%80%E5%8F%91%E6%B5%81%E7%A8%8B.md)。代码链接均固定到本次提交，避免 main 更新导致审计漂移

## 11. 完整克隆确认的外部材料缺口

固定SHA本地浅克隆在2026-10-02审计中确认：
- 146,183 tracked files，769 个 .cs 文件；无 .lua 或 .bin/.bytes/.pak/.db/.sqlite 后缀文件
- 没有 worlddb.bin、script.bin、text.bin、settings_s.pak、maps_s.pak、SO2GameSvrD、servercfg.ini 或 GS0 script/settings/data 目录
- [.gitignore:61](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/.gitignore#L61) 明确将 persistent/ 运行时下载数据排除在 Git 之外
- [Docs/MIGRATION_README.md:29](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Docs/MIGRATION_README.md#L29) 指向外部 `E:\\JianWang2\\db\\` 数据目录
- [DBMgr.cs:482](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Data/DBMgr.cs#L482) 直接 File.ReadAllBytes 读取 [ResPathBase.cs:28](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Resource/ResPathBase.cs#L28) 对应的 persistentDataPath/worlddb.bin。没有该文件时，此源码的 DB gate 不能按原设计完成；表类型声明/贴图模型资产不能替代表行
- 仓库也无独立 server .sln/.csproj，没有 Docs 提议的 EditMode/PlayMode 测试目录。存在 Verify/SpellTestHarness.cs，但它不等于网络兼容性测试
- 客户端架构文档也明确写“当前无 .lua 脚本”；Lua API与插件存在不能证明玩法脚本已随仓库提供

最小补件请求：
1. 与提交对应的客户端 worlddb.bin。若可一并提供 script.bin、text.bin、hotfix.txt 及版本说明，能避免后续解释不一致
2. 若目标确实是原服务端还原，需拥有使用权限的 GS0 script/、settings/、data/、servercfg.ini 结构与版本说明；配置中密码/密钥必须由用户剔除或通过安全渠道处理，不进入审计日志
3. 若要求原版互通，需未裁剪协议源（原 ExportedProject）与原 LZ4 codec 实现/合法离线抓包。先做静态规格对照；无需执行原未知二进制

## 12. 面向实现的保守兼容计划

### 12.1 先明确两个协议层次

**legacy-port 基线**是本提交可证实的字节布局，而不是原版游戏所有功能。实现一个明确命名、固定SHA的 codec profile，例如 `jianxia2-port-1099760`。这是迁移项目本地配置/测试标签，**不能擅自塞进原版Hello字段或抢占现有opcode**。

- 按§2–§5为已知legacy包写独立codec，客户端与服务端共用相同golden fixtures
- 旧opcode及字段顺序保持不变。已删除段只有在新profile中显式恢复，不允许悄悄改变82的布局
- 发往未知/未验证legacy opcode的请求只记录不含秘密的诊断并明确失败；不要回复一个猜造的“成功包”
- codec与权威业务分开；传输可先做loopback raw TCP，服务器状态属于自己的session/world/storage，不读取Godot当前显示对象
- 若后续需要原服profile，额外适配真实LZ4与全量对象schema；不得把pass-through模式称为LZ4兼容

**全新功能协议**用于源码没有定义完整双向布局的行为：例如真实注册/认证、缺失的聊天sender schema、开发调试控制。应使用**独立、显式版本的端点/transport**，或双方明确协商的新协议连接；可以采用公开写在迁移代码中的“协议名 + version + message type” envelope。具体格式是新设计，需要记录为新协议并测试，不能冒充旧S73或随便找0–707未使用槽，也不能把65535用于扩展（它已是分片标记）。

该分层允许先交付可测试的Godot联机骨架，同时清楚保留“哪些是恢复、哪些是新实现、哪些尚缺材料”的界线。

### 12.2 源码已存在的可调用请求与实现优先级

| 范围 | 当前活跃调用/包布局 | 当前服务端/回包证据 | 实现决策 |
|---|---|---|---|
| 握手 | SendHello 1: i32版本1；SendPing 3:空 | 2 i32 result；4 i64时间 | 先实现严格状态机、失败关闭与真实开发时钟 |
| MMORPG login | SendMmorpgLogin 22，见§3 | 23字段可证；业务认证为空 | 仅本地dev identity，不能声称恢复HTTP认证；真实认证走明确的新版本接口 |
| 角色列表/进图 | 31空、33 u32ID、45空 | 32/34/42/44/82/56完整fixture读写证据 | 第一可测闭环；先要求正确账户所属角色，持久化独立实现 |
| 创建/删除角色 | 27 str16 name,u32 cfgId；29 u32ID；35空logout | 28只有注释，30/36 no-op；FakeServer没有响应 | 可记录请求codec，完整业务结果schema不得靠猜；若新客户端必须使用，作为明确新协议操作，或取得原未裁剪证据后恢复 |
| 移动详细同步 | MoveProver54: f32总时长,f32速度,u32实例号,N×(Vec3pos,Vec3dir,f32dt) | 56有定义；47–53接收体被注释；FakeServer不处理54 | 先实现自身权威校验与新版本snapshot接口；不要把新snapshot冒充已完成的旧47–53 |
| 技能 | 187完整请求顺序；189 u64实例ID；421 RPC | 188、193/195/197、174/176/85/198、41/185有读写证据 | 先复现显式fixture做表现测试；真实伤害/目标/冷却另实现并标记规则来源 |
| 装备/坐骑 | 98/100 u32源槽,u32目标槽；112 bool+RPC sn | 102/103/417、41/84/56 | codec可复用，替换循环武器夹具为库存合法性/原子换装；需真实表数据 |
| 聊天历史列表 | SendGetChatList 387:仅RPC sn | 回调由调用者解释，无FakeServer回复 | 不代表能发送聊天，不声明历史schema已恢复 |
| 聊天发送 | SendChatMsg72整体已注释；仅PackChatMsg活跃 | 73整体no-op，ChatDef.ChatSender类不存在 | 新聊天要显式版本接口；不要将“i8频道,GUID,str16”猜成完整S73 |

说明：源码活跃函数不一定可靠。多个 `SendAlliance*` 方法都硬编码 `NetPacket.New(12)`，而enum12为SMSG_KICK，没有区分操作的可见字段。这是移植残留/协议未恢复的直接风险，不应因为函数可调用就把它纳入支持清单。[GameSession.cs:963附近](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L963)

### 12.3 背包请求codec明细与边界

以下发送方法在当前源码活跃，但FakeServer除98/100/112以外均不处理。可以实现/测试序列化；业务状态变化仍是新服务端工作：

| opcode | 方法 | payload（不含4-byte帧头） |
|---:|---|---|
| 88 | SendUseItem | u32 type,u32 slot,u32 num；udata非空时才附str16，无显式存在标志 |
| 90 | SendDestoryItem（源码拼写） | u32 slot,u32 num |
| 92 | SendArrangeItems | i32 slotType,u32 start,u32 end |
| 94 | SendSwapItem | i32 sourceType,u32 sourceSlot,i32 targetType,u32 targetSlot,ObjGUID npc |
| 96 | SendSplitItem | i32 slotType,u32 slot,u32 num |
| 98/100 | SendEquipItem/SendUnequipItem | u32 slot,u32 targetSlot（默认0xFFFFFFFF） |
| 110 | SendDiscardItem | **u8** slotType,u32 slot（不同于92/94/96的i32） |
| 112 | SendShowMount/SendEquipMount | bool show/u64 RPC sn |
| 381 | SendPickupItem | ObjGUID drop,i32 -1,u64 RPC sn |

依据：[GameSession.cs:1679–1778](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSession.cs#L1679)。

89/91/93/95/97/99/101 handler只触发UI事件，不读取结果字段，因此不能从这里推断通用“i32 result”回复。真正物品变动通过102–109/113/417等具体载荷；已知的102/103/417详见§5。处理每种请求前先证明所需错误/成功回包结构，否则返回迁移新协议的明确错误，不猜造旧回包字段。

### 12.4 推荐实施顺序与退出条件

1. **P0 Codec合同**：raw帧、str16/varstr、GUID、RPC、profile标签、完整输入长度检查；golden bytes和半包黏包测试通过。无外部服务器访问
2. **P1 独立回环进程**：每连接状态机 → hello → dev登录 →角色列表 →选角 →地图加载 →spawn；单进程多session隔离；标注“开发夹具/裁剪协议”。两客户端不串号
3. **P2 数据接入**：取得worlddb并用现有表类规则读取/转换，校验hash/表数/关键ID；未取得时只允许醒目标注的fixture数据，不声称完整原地图/职业/技能/掉落
4. **P3 权威最小玩法**：独立世界状态、位置验证、目标/冷却/HP、库存所有权、原子换装和持久化。每项规则标明真实表/脚本来源或“新设计”；双客户端同步测试通过
5. **P4 未定义功能扩展**：聊天、真实账号、完整角色管理等放进明确版本接口；兼容旧profile不受破坏。若原schema后来取得，新增适配层并对包验证
6. **P5 原版互通（若被要求）**：取得原codec和未裁剪schema，离线样本对照，补齐缺段，再做用户明确授权的隔离原服务端测试。未知ELF不在本审计执行范围

没有原服材料时，P0–P4可以产出新的可玩重构，但验收名称应是“迁移重构服务端”，不可写“原服完整还原”。

## 附录 A：客户端已注册接收 opcode 索引

下表由固定提交 `GameSessionHandler.InitPacketHandlerTable` 提取。**no-op** = 注释移除后仅返回成功；**body** = 存在其他执行语句，可能只是读取/转发/部分实现。RPC列表示服务端主动请求会先解析8-byte请求meta。未列出的0–707槽没有此表注册；完整命名表见 [GAME_OPCODE.cs:1](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GAME_OPCODE.cs#L1)。本索引不代表FakeServer覆盖

| opcode | enum 名称 | handler | 当前方法体 | 路由 |
|---:|---|---|---|---|
| 2 | SMSG_HELLO | [HandleHello](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L338) | body | 普通 |
| 4 | SMSG_PONG | [HandlePong](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L368) | body | 普通 |
| 5 | SMSG_SYNC_TIME | [HandleSyncTime](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L376) | body | 普通 |
| 6 | SMSG_SYNC_MOVE_TIME | [HandleSyncMoveTime](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L385) | no-op | 普通 |
| 8 | SMSG_SET_CHANNEL_TYPE | [HandleSetChannelType](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L392) | no-op | 普通 |
| 9 | SMSG_SET_LANG_TYPE | [HandleSetLangType](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L414) | no-op | 普通 |
| 10 | SMSG_TRANS_ERROR | [HandleTransError](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L423) | no-op | 普通 |
| 11 | SMSG_ERROR | [HandleError](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L432) | body | 普通 |
| 12 | SMSG_KICK | [HandleKick](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L439) | no-op | 普通 |
| 18 | SMSG_SWITCH_DB_TABLE | [HandleSwitchDbTable](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L446) | no-op | 普通 |
| 19 | SMSG_SET_DBFILE_MODE | [HandleSetDbfileMode](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L452) | no-op | 普通 |
| 23 | SMSG_MMORPG_LOGIN_RESP | [HandleMmorpgLoginResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L466) | body | 普通 |
| 28 | SMSG_CHARACTER_CREATE_RESP | [HandleCharacterCreateResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L484) | no-op | 普通 |
| 30 | SMSG_CHARACTER_DELETE_RESP | [HandleCharacterDeleteResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L508) | no-op | 普通 |
| 32 | SMSG_CHARACTER_LIST_RESP | [HandleCharacterListResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L513) | body | 普通 |
| 34 | SMSG_CHARACTER_LOGIN_RESP | [HandleCharacterLoginResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L534) | body | 普通 |
| 36 | SMSG_CHARACTER_LOGOUT_RESP | [HandleCharacterLogoutResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L548) | no-op | 普通 |
| 37 | SMSG_CHARACTER_QUEUE | [HandleCharacterQueue](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L554) | no-op | 普通 |
| 41 | SMSG_RPC_INVOKE_RESP | [HandleRpcInvokeResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L459) | body | 普通 |
| 42 | SMSG_PLAYER_ENTER_MAP | [HandlePlayerEnterMap](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L569) | body | 普通 |
| 43 | SMSG_PLAYER_LEAVE_MAP | [HandlePlayerLeaveMap](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L588) | no-op | 普通 |
| 44 | SMSG_PLAYER_LOAD_MAP | [HandlePlayerLoadMap](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L601) | body | 普通 |
| 47 | CMSG_MOVE_PATH_START | [HandleMovePathStart](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3309) | no-op | 普通 |
| 48 | CMSG_MOVE_PATH_SYNC | [HandleMovePathSync](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3330) | no-op | 普通 |
| 49 | CMSG_MOVE_PATH_STOP | [HandleMovePathStop](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3347) | no-op | 普通 |
| 50 | CMSG_MOVE_FLY | [HandleMoveFly](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3367) | no-op | 普通 |
| 51 | CMSG_MOVE_TURN | [HandleMoveTurn](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3380) | no-op | 普通 |
| 52 | CMSG_MOVE_SYNC | [HandleMoveSync](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3395) | no-op | 普通 |
| 53 | CMSG_MOVE_STOP | [HandleMoveStop](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3410) | no-op | 普通 |
| 56 | SMSG_MOVE_SPEED_SYNC | [HandleMoveSpeedSync](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3426) | body | 普通 |
| 58 | SMSG_MINIMAP_NEW | [HandleMinimapNew](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2124) | body | 普通 |
| 59 | SMSG_MINIMAP_ADD | [HandleMinimapAdd](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2130) | body | 普通 |
| 60 | SMSG_MINIMAP_MOVE | [HandleMinimapMove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2136) | body | 普通 |
| 61 | SMSG_MINIMAP_REMOVE | [HandleMinimapRemove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2142) | body | 普通 |
| 62 | SMSG_MINIMAP_REPLACE | [HandleMinimapReplace](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2148) | body | 普通 |
| 63 | SMSG_OBJECT_FACE | [HandleObjectFace](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L621) | body | 普通 |
| 64 | SMSG_OBJECT_RELOCATE | [HandleObjectRelocate](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L633) | body | 普通 |
| 65 | SMSG_LOBJ_CHANGE_MODEL | [HandleLobjChangeModel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L647) | body | 普通 |
| 66 | SMSG_UNIT_CHANGE_PROTOTYPE | [HandleUnitChangePrototype](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L672) | no-op | 普通 |
| 67 | SMSG_SOBJ_CHANGE_PROTOTYPE | [HandleSobjChangePrototype](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L697) | no-op | 普通 |
| 68 | SMSG_CHANGE_SLOGAN | [HandleChangeSlogan](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L710) | no-op | 普通 |
| 69 | SMSG_RENAME | [HandleRename](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L723) | no-op | 普通 |
| 71 | SMSG_PLAYER_RENAME_RESP | [HandlePlayerRenameResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L736) | no-op | 普通 |
| 73 | SMSG_CHAT_MESSAGE | [HandleChatMessage](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L742) | no-op | 普通 |
| 74 | SMSG_SYSTEM_MESSAGE | [HandleSystemMessage](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L772) | no-op | 普通 |
| 75 | SMSG_DESIGN_MESSAGE | [HandleDesignMessage](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L822) | no-op | 普通 |
| 76 | SMSG_GM_MESSAGE | [HandleGmMessage](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L871) | no-op | 普通 |
| 77 | SMSG_CHAT_MESSAGE_REP | [HandleChatMessageRep](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L907) | no-op | 普通 |
| 78 | SMSG_WRITE_LOG | [HandleWriteLog](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L935) | body | 普通 |
| 80 | SMSG_MAIL | [HandleMail](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L942) | no-op | 普通 |
| 81 | SMSG_NEW_PLAYER | [HandleNewPlayer](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L948) | no-op | 普通 |
| 82 | SMSG_CREATE_OBJECT | [HandleCreateObject](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L954) | body | 普通 |
| 83 | SMSG_REMOVE_OBJECT | [HandleRemoveObject](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L963) | body | 普通 |
| 84 | SMSG_VALUE32_UPDATE | [HandleValue32Update](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L970) | body | 普通 |
| 85 | SMSG_VALUE64_UPDATE | [HandleValue64Update](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L985) | body | 普通 |
| 86 | SMSG_ONE_VALUE32_UPDATE | [HandleOneValue32Update](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L993) | body | 普通 |
| 87 | SMSG_ONE_VALUE64_UPDATE | [HandleOneValue64Update](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1001) | body | 普通 |
| 89 | SMSG_USE_ITEM_RESP | [HandleUseItemResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3041) | body | 普通 |
| 91 | SMSG_DESTROY_ITEM_RESP | [HandleDestroyItemResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3047) | body | 普通 |
| 93 | SMSG_ARRANGE_ITEMS_RESP | [HandleArrangeItemsResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3053) | body | 普通 |
| 95 | SMSG_SWAP_ITEM_RESP | [HandleSwapItemResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3059) | body | 普通 |
| 97 | SMSG_SPLIT_ITEM_RESP | [HandleSplitItemResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3065) | body | 普通 |
| 99 | SMSG_EQUIP_ITEM_RESP | [HandleEquipItemResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3071) | body | 普通 |
| 101 | SMSG_UNEQUIP_ITEM_RESP | [HandleUnequipItemResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3077) | body | 普通 |
| 102 | SMSG_CREATE_ITEM | [HandleCreateItem](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3084) | body | 普通 |
| 103 | SMSG_REMOVE_ITEM | [HandleRemoveItem](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3091) | body | 普通 |
| 104 | SMSG_UPDATE_ITEM | [HandleUpdateItem](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3098) | body | 普通 |
| 105 | SMSG_REPLACE_ITEM | [HandleReplaceItem](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3105) | body | 普通 |
| 106 | SMSG_SWAP_ITEM | [HandleSwapItem](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3111) | body | 普通 |
| 107 | SMSG_ARRANGE_ITEMS | [HandleArrangeItems](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3121) | body | 普通 |
| 108 | SMSG_ADD_ITEM_COUNT | [HandleAddItemCount](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3131) | body | 普通 |
| 109 | SMSG_SUB_ITEM_COUNT | [HandleSubItemCount](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3141) | body | 普通 |
| 113 | SMSG_UPDATE_ITEM_STRARGS | [HandleUpdateItemStrargs](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3151) | body | 普通 |
| 114 | SMSG_GET_ITEM_POPMSG | [HandleGetItemPopmsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3157) | no-op | 普通 |
| 115 | SMSG_GET_CURRENCY_POPMSG | [HandleGetCurrencyPopmsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3173) | no-op | 普通 |
| 116 | SMSG_GET_EXP_POPMSG | [HandleGetExpPopmsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3237) | no-op | 普通 |
| 117 | SMSG_GET_BATTLE_SCORE_POPMSG | [HandleGetBattleScorePopmsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3253) | no-op | 普通 |
| 118 | SMSG_REMOVE_ITEM_POPMSG | [HandleRemoveItemPopmsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3260) | no-op | 普通 |
| 119 | SMSG_COST_CURRENCY_POPMSG | [HandleCostCurrencyPopmsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3268) | no-op | 普通 |
| 120 | SMSG_ADD_OBSTACLES | [HandleAddObstacles](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1009) | no-op | 普通 |
| 121 | SMSG_REMOVE_OBSTACLE | [HandleRemoveObstacle](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1026) | no-op | 普通 |
| 127 | SMSG_CREATE_QUEST | [HandleCreateQuest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3596) | no-op | 普通 |
| 128 | SMSG_REMOVE_QUEST | [HandleRemoveQuest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3602) | no-op | 普通 |
| 129 | SMSG_UPDATE_QUEST | [HandleUpdateQuest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3608) | no-op | 普通 |
| 130 | SMSG_SUBMIT_QUEST | [HandleSubmitQuest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3614) | no-op | 普通 |
| 131 | SMSG_QUEST_FINISH | [HandleQuestFinish](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3620) | no-op | 普通 |
| 132 | SMSG_QUEST_FAILED | [HandleQuestFailed](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3626) | no-op | 普通 |
| 133 | SMSG_QUEST_HIDE | [HandleQuestHide](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3632) | no-op | 普通 |
| 134 | SMSG_UPDATE_QUEST_ARGS | [HandleUpdateQuestArgs](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3639) | no-op | 普通 |
| 135 | SMSG_UPDATE_QUEST_STRARGS | [HandleUpdateQuestStrargs](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3645) | no-op | 普通 |
| 136 | SMSG_UPDATE_QUEST_PROTOTYPE | [HandleUpdateQuestPrototype](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3657) | no-op | 普通 |
| 137 | SMSG_UPDATE_QUEST_WATCH_STATUS | [HandleUpdateQuestWatchStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3663) | no-op | 普通 |
| 138 | SMSG_UPDATE_QUEST_EXPIRE_TIME | [HandleUpdateQuestExpireTime](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3651) | no-op | 普通 |
| 139 | SMSG_CHANGE_QUEST_PROTOTYPE | [HandleChangeQuestPrototype](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3669) | no-op | 普通 |
| 154 | SMSG_TELEPORT_OPEN_DIALOGUE | [HandleTeleportOpenDialogue](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3675) | no-op | 普通 |
| 166 | SMSG_SYNC_MASTER | [HandleSyncMaster](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1033) | no-op | 普通 |
| 167 | SMSG_SYNC_ATTACH | [HandleSyncAttach](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1049) | no-op | 普通 |
| 169 | SMSG_CHANGE_TARGET | [HandleChangeTarget](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1068) | no-op | 普通 |
| 170 | SMSG_COMBAT_STATUS | [HandleCombatStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1073) | body | 普通 |
| 171 | SMSG_UNIT_DEAD | [HandleUnitDead](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1087) | body | 普通 |
| 172 | SMSG_UNIT_REVIVE | [HandleUnitRevive](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1158) | body | 普通 |
| 173 | SMSG_UNIT_AFFECT | [HandleUnitAffect](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1180) | body | 普通 |
| 174 | SMSG_UNIT_STRIKE | [HandleUnitStrike](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1200) | body | 普通 |
| 175 | SMSG_UNIT_FLUSH_STRIKE | [HandleUnitFlushStrike](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1277) | body | 普通 |
| 176 | SMSG_UNIT_HURT | [HandleUnitHurt](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1285) | body | 普通 |
| 177 | SMSG_UNIT_LOSE_HP | [HandleUnitLoseHp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1327) | body | 普通 |
| 178 | SMSG_UNIT_TREAT_HP | [HandleUnitTreatHp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1350) | body | 普通 |
| 179 | SMSG_UNIT_RESIST_STATE | [HandleUnitResistState](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1376) | body | 普通 |
| 180 | SMSG_PLAYER_REFRESH_PVP_STATUS | [HandlePlayerRefreshPvpStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1419) | body | 普通 |
| 182 | SMSG_QUERY_ALL_LEARNED_SPELLS_RESP | [HandleQueryAllLearnedSpellsResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3773) | no-op | 普通 |
| 183 | SMSG_SWITCH_ON_LONG_STANDING_SPELL | [HandleSwitchOnLongStandingSpell](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3778) | no-op | 普通 |
| 184 | SMSG_SWITCH_OFF_LONG_STANDING_SPELL | [HandleSwitchOffLongStandingSpell](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3785) | no-op | 普通 |
| 185 | SMSG_SYNC_ALL_SPELL_SLOTS | [HandleSyncAllSpellSlots](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3810) | body | 普通 |
| 186 | SMSG_SYNC_ALL_EXTRA_SPELL_INFOS | [HandleSyncAllExtraSpellInfos](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3817) | body | 普通 |
| 188 | SMSG_SPELL_CAST_RESP | [HandleSpellCastResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3792) | body | 普通 |
| 190 | SMSG_SPELL_INTERRUPT_RESP | [HandleSpellInterruptResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3835) | no-op | 普通 |
| 192 | SMSG_SPELL_SKIP_CHANNEL_RESP | [HandleSpellSkipChannelResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3840) | no-op | 普通 |
| 193 | SMSG_SPELL_SYNC_CHANT | [HandleSpellSyncChant](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3845) | body | 普通 |
| 194 | SMSG_SPELL_SYNC_CHANNEL | [HandleSpellSyncChannel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3867) | body | 普通 |
| 195 | SMSG_SPELL_SYNC_CAST | [HandleSpellSyncCast](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3889) | body | 普通 |
| 196 | SMSG_SPELL_SYNC_CLEANUP | [HandleSpellSyncCleanup](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3911) | body | 普通 |
| 197 | SMSG_SPELL_SYNC_STOP | [HandleSpellSyncStop](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3933) | body | 普通 |
| 198 | SMSG_SPELL_COOLDOWN | [HandleSpellCooldown](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3954) | body | 普通 |
| 199 | SMSG_SPELL_REMOVE_COOLDOWN | [HandleSpellRemoveCooldown](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3968) | body | 普通 |
| 200 | SMSG_SPELL_REPLACE | [HandleSpellReplace](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3980) | body | 普通 |
| 201 | SMSG_SPELL_REMOVE_REPLACE | [HandleSpellRemoveReplace](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3991) | no-op | 普通 |
| 202 | SMSG_SPELL_MODIFIER | [HandleSpellModifier](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3996) | body | 普通 |
| 203 | SMSG_SPELL_SYNC_BUFF_INFO | [HandleSpellSyncBuffInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4010) | body | 普通 |
| 204 | SMSG_SPELL_SYNC_BUFF_TIME | [HandleSpellSyncBuffTime](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4033) | body | 普通 |
| 205 | SMSG_SPELL_SYNC_BUFF_EXTRA | [HandleSpellSyncBuffExtra](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4047) | body | 普通 |
| 206 | SMSG_SPELL_START_ANIM_MOVE | [HandleSpellStartAnimMove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4076) | body | 普通 |
| 207 | SMSG_SPELL_STOP_ANIM_MOVE | [HandleSpellStopAnimMove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4088) | body | 普通 |
| 208 | SMSG_SPELL_MISSILE_START | [HandleSpellMissileStart](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4103) | body | 普通 |
| 209 | SMSG_SPELL_MISSILE_STOP | [HandleSpellMissileStop](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4201) | body | 普通 |
| 210 | SMSG_SPELL_MISSILE_DISAPPEAR | [HandleSpellMissileDisappear](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4217) | body | 普通 |
| 211 | SMSG_SPELL_QINGGONG_QUERY | [HandleSpellQinggongQuery](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4251) | no-op | RPC |
| 213 | SMSG_LOC_TELEPORT | [HandleLocTeleport](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1426) | body | 普通 |
| 215 | SMSG_UNIT_START_MOVE | [HandleUnitStartMove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1433) | no-op | 普通 |
| 216 | SMSG_UNIT_SYNC_MOVE | [HandleUnitSyncMove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1449) | no-op | 普通 |
| 217 | SMSG_UNIT_STOP_MOVE | [HandleUnitStopMove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1465) | no-op | 普通 |
| 218 | SMSG_UNIT_CHANGE_MOVE | [HandleUnitChangeMove](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1480) | no-op | 普通 |
| 219 | SMSG_UNIT_START_TURN | [HandleUnitStartTurn](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1492) | no-op | 普通 |
| 220 | SMSG_UNIT_SYNC_TURN | [HandleUnitSyncTurn](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1508) | no-op | 普通 |
| 221 | SMSG_UNIT_STOP_TURN | [HandleUnitStopTurn](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1523) | no-op | 普通 |
| 222 | SMSG_SAY | [HandleSay](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1538) | no-op | 普通 |
| 223 | SMSG_TALK | [HandleTalk](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1550) | no-op | 普通 |
| 224 | SMSG_ASK | [HandleAsk](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1565) | no-op | 普通 |
| 225 | SMSG_INPUT | [HandleInput](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1577) | no-op | 普通 |
| 226 | SMSG_CONFIRM | [HandleConfirm](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1584) | no-op | 普通 |
| 227 | SMSG_SHOW_PANEL | [HandleShowPanel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1597) | no-op | 普通 |
| 228 | SMSG_ADD_BUTTON | [HandleAddButton](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1609) | no-op | 普通 |
| 229 | SMSG_SET_NPC_PANEL_MSG | [HandleSetNpcPanelMsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1617) | no-op | 普通 |
| 230 | SMSG_SET_NPC_PANEL_NAME | [HandleSetNpcPanelName](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1624) | no-op | 普通 |
| 231 | SMSG_SAY_EX | [HandleSayEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1631) | no-op | 普通 |
| 232 | SMSG_TALK_EX | [HandleTalkEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1643) | no-op | 普通 |
| 233 | SMSG_ASK_EX | [HandleAskEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1658) | no-op | 普通 |
| 234 | SMSG_INPUT_EX | [HandleInputEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1670) | no-op | 普通 |
| 235 | SMSG_CONFIRM_EX | [HandleConfirmEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1677) | no-op | 普通 |
| 236 | SMSG_SHOW_PANEL_EX | [HandleShowPanelEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1690) | no-op | 普通 |
| 237 | SMSG_ADD_BUTTON_EX | [HandleAddButtonEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1702) | no-op | 普通 |
| 238 | SMSG_SET_NPC_PANEL_MSG_EX | [HandleSetNpcPanelMsgEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1710) | no-op | 普通 |
| 239 | SMSG_SET_NPC_PANEL_NAME_EX | [HandleSetNpcPanelNameEx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1717) | no-op | 普通 |
| 242 | SMSG_PANEL_CLEAR | [HandlePanelClear](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1724) | no-op | 普通 |
| 243 | SMSG_PANEL_ALIVE | [HandlePanelAlive](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1730) | no-op | 普通 |
| 244 | SMSG_PANEL_MAIN | [HandlePanelMain](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1736) | no-op | 普通 |
| 245 | SMSG_PANEL_SHOW | [HandlePanelShow](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1748) | no-op | 普通 |
| 246 | SMSG_OPEN_FORM | [HandleOpenForm](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1758) | no-op | 普通 |
| 247 | SMSG_CLOSE_FORM | [HandleCloseForm](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1767) | no-op | 普通 |
| 248 | SMSG_SET_INPUT_VALUES | [HandleSetInputValues](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1772) | no-op | 普通 |
| 249 | SMSG_SET_REPLY_REQ | [HandleSetReplyReq](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1800) | no-op | 普通 |
| 251 | SMSG_RUN_ACCEPT_QUEST_PANEL | [HandleRunAcceptQuestPanel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1806) | no-op | 普通 |
| 252 | SMSG_RUN_SUBMIT_QUEST_PANEL | [HandleRunSubmitQuestPanel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1836) | no-op | 普通 |
| 257 | SMSG_TEAM_INVITE | [HandleTeamInvite](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1852) | no-op | 普通 |
| 259 | SMSG_TEAM_INVITE_RESP | [HandleTeamInviteResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1858) | no-op | 普通 |
| 261 | SMSG_TEAM_APPLY | [HandleTeamApply](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1864) | no-op | 普通 |
| 263 | SMSG_TEAM_APPLY_RESP | [HandleTeamApplyResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1870) | no-op | 普通 |
| 269 | SMSG_TEAM_INVITEFOLLOW | [HandleTeamInvitefollow](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1882) | no-op | 普通 |
| 271 | SMSG_TEAM_INVITEFOLLOW_RESP | [HandleTeamInvitefollowResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1876) | no-op | 普通 |
| 272 | SMSG_TEAM_INFO | [HandleTeamInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1888) | no-op | 普通 |
| 273 | SMSG_TEAM_SYNC_INFO | [HandleTeamSyncInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1894) | no-op | 普通 |
| 274 | SMSG_TEAM_MEMBER_ADD | [HandleTeamMemberAdd](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1900) | no-op | 普通 |
| 275 | SMSG_TEAM_MEMBER_QUIT | [HandleTeamMemberQuit](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1906) | no-op | 普通 |
| 276 | SMSG_TEAM_MEMBER_ONLINE | [HandleTeamMemberOnline](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1912) | no-op | 普通 |
| 277 | SMSG_TEAM_MEMBER_OFFLINE | [HandleTeamMemberOffline](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1918) | no-op | 普通 |
| 278 | SMSG_TEAM_LEADER_CHANGE | [HandleTeamLeaderChange](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1924) | no-op | 普通 |
| 279 | SMSG_TEAM_DISBAND | [HandleTeamDisband](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1930) | no-op | 普通 |
| 283 | SMSG_TEAM_NOTIFY_MAP_MAKER | [HandleTeamNotifyMapMaker](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1936) | no-op | 普通 |
| 291 | SMSG_GUILD_CREATE_RESP | [HandleGuildCreateResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L29) | body | 普通 |
| 293 | SMSG_GUILD_RENAME_RESP | [HandleGuildRenameResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L36) | no-op | 普通 |
| 295 | SMSG_GUILD_INVITE | [HandleGuildInvite](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L41) | no-op | 普通 |
| 297 | SMSG_GUILD_INVITE_RESP | [HandleGuildInviteResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L58) | no-op | 普通 |
| 299 | SMSG_GUILD_APPLY | [HandleGuildApply](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L68) | body | 普通 |
| 301 | SMSG_GUILD_APPLY_RESP | [HandleGuildApplyResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L77) | no-op | 普通 |
| 303 | SMSG_GUILD_LEAVE_RESP | [HandleGuildLeaveResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L93) | no-op | 普通 |
| 305 | SMSG_GUILD_KICK_RESP | [HandleGuildKickResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L101) | no-op | 普通 |
| 307 | SMSG_GUILD_RISE_RESP | [HandleGuildRiseResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L111) | no-op | 普通 |
| 309 | SMSG_GUILD_TRANSFER_RESP | [HandleGuildTransferResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L128) | no-op | 普通 |
| 311 | SMSG_GUILD_DISBAND_RESP | [HandleGuildDisbandResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L138) | no-op | 普通 |
| 313 | SMSG_GUILD_CHANGE_NOTICE_RESP | [HandleGuildChangeNoticeResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L143) | no-op | 普通 |
| 315 | SMSG_GUILD_CHANGE_SLOGAN_RESP | [HandleGuildChangeSloganResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L149) | no-op | 普通 |
| 317 | SMSG_GUILD_CHANGE_AUTO_JOIN_RESP | [HandleGuildChangeAutoJoinResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L155) | no-op | 普通 |
| 319 | SMSG_GUILD_APPLY_CANCEL_RESP | [HandleGuildApplyCancelResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L160) | no-op | 普通 |
| 323 | SMSG_GUILD_GET_INFO_RESP | [HandleGuildGetInfoResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L170) | no-op | 普通 |
| 325 | SMSG_GUILD_GET_MEMBER_RESP | [HandleGuildGetMemberResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L176) | no-op | 普通 |
| 327 | SMSG_GUILD_GET_ONE_MEMBER_RESP | [HandleGuildGetOneMemberResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L182) | no-op | 普通 |
| 330 | SMSG_GUILD_CHANGE_AYTHORITY_RESP | [HandleGuildChangeAythorityResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L222) | no-op | 普通 |
| 332 | SMSG_GUILD_CHANGE_NICKNAME_RESP | [HandleGuildChangeNicknameResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L187) | no-op | 普通 |
| 333 | SMSG_GUILD_MEMBER_CHANGED | [HandleGuildMemberChanged](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L216) | no-op | 普通 |
| 334 | SMSG_GUILD_AUTO_JOIN | [HandleGuildAutoJoin](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L228) | no-op | 普通 |
| 335 | SMSG_GUILD_SYNC_PLAYER_INFO | [HandleGuildSyncPlayerInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L233) | no-op | 普通 |
| 337 | SMSG_RANK_GET_PLAYER_LIST_RESP | [HandleRankGetPlayerListResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1942) | body | 普通 |
| 339 | SMSG_RANK_GET_GUILD_LIST_RESP | [HandleRankGetGuildListResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L273) | body | 普通 |
| 343 | SMSG_OPERATING_GET_GROUP_RESP | [HandleOperatingGetGroupResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3441) | no-op | 普通 |
| 345 | SMSG_OPERATING_GET_LIST_RESP | [HandleOperatingGetListResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3446) | no-op | 普通 |
| 347 | SMSG_OPERATING_GET_DETAIL_RESP | [HandleOperatingGetDetailResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3460) | no-op | 普通 |
| 349 | SMSG_OPERATING_GET_SHORT_HOT_RESP | [HandleOperatingGetShortHotResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3471) | no-op | 普通 |
| 351 | SMSG_OPERATING_QUERY_SHORT_HOT_RESP | [HandleOperatingQueryShortHotResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3483) | no-op | 普通 |
| 353 | SMSG_OPERATING_QUERY_DETAIL_RESP | [HandleOperatingQueryDetailResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3494) | no-op | 普通 |
| 355 | SMSG_OPERATING_BUY_RESP | [HandleOperatingBuyResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3532) | body | 普通 |
| 356 | SMSG_OPERATING_BUY_RESP_CONTINUE | [HandleOperatingBuyRespContinue](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3539) | no-op | 普通 |
| 358 | SMSG_OPERATING_GET_REWARD_RESP | [HandleOperatingGetRewardResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3562) | body | 普通 |
| 359 | SMSG_OPERATING_GET_REWARD_RESP_CONTINUE | [HandleOperatingGetRewardRespContinue](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3569) | no-op | 普通 |
| 360 | SMSG_OPERATING_DETAIL_DIRTY | [HandleOperatingDetailDirty](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3584) | body | 普通 |
| 361 | SMSG_OPERATING_LIST_DIRTY | [HandleOperatingListDirty](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3590) | body | 普通 |
| 364 | SMSG_PLAY_UI_SFX | [HandlePlayUiSfx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3687) | body | 普通 |
| 365 | SMSG_PLAY_DIALOGUE | [HandlePlayDialogue](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3694) | no-op | 普通 |
| 366 | SMSG_PLAY_PROMPT | [HandlePlayPrompt](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3702) | no-op | 普通 |
| 367 | SMSG_PLAY_BUBBLE | [HandlePlayBubble](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3710) | no-op | 普通 |
| 368 | SMSG_PLAY_TIPS | [HandlePlayTips](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3728) | no-op | 普通 |
| 369 | SMSG_PLAY_SFX | [HandlePlaySfx](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3760) | no-op | 普通 |
| 370 | SMSG_UPDATE_NAV_PHYSICS_FLAGS | [HandleUpdateNavPhysicsFlags](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1951) | no-op | 普通 |
| 371 | SMSG_UPDATE_FIGHT_STAGE | [HandleUpdateFightStage](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1958) | no-op | 普通 |
| 372 | SMSG_SYNC_PANEL_ATTRIBUTES | [HandleSyncPanelAttributes](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1965) | no-op | 普通 |
| 373 | SMSG_RANK_LOOTER | [HandleRankLooter](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1977) | body | 普通 |
| 374 | SMSG_TEAM_RANK_LOOTER | [HandleTeamRankLooter](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1983) | body | 普通 |
| 375 | SMSG_LEAVE_RANK_LOOTER | [HandleLeaveRankLooter](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1989) | body | 普通 |
| 379 | SMSG_LOOT_ITEM | [HandleLootItem](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1996) | no-op | 普通 |
| 380 | SMSG_LOOT_PRIZES | [HandleLootPrizes](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2009) | no-op | 普通 |
| 383 | SMSG_MELTING_SUCCESS | [HandleMeltingSuccess](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3284) | no-op | 普通 |
| 398 | SMSG_SOCIAL_APPLY_FRIEND | [HandleSocialApplyFriend](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2060) | no-op | RPC |
| 399 | SMSG_SOCIAL_APPLY_FRIEND_RESP | [HandleSocialApplyFriendResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2085) | no-op | 普通 |
| 402 | SMSG_SOCIAL_NOTIFY_ONLINE | [HandleSocialNotifyOnline](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2094) | no-op | 普通 |
| 403 | SMSG_SOCIAL_NOTIFY_OFFLINE | [HandleSocialNotifyOffline](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2105) | no-op | 普通 |
| 405 | SMSG_VIP_STORAGE_SYNC_STATUS | [HandleVipStorageSyncStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2014) | no-op | 普通 |
| 417 | SMSG_ITEM_RELOADEQUIP | [HandleItemReloadequip](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3294) | body | 普通 |
| 430 | SMSG_RESET_POTENTIAL | [HandleResetPotential](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L1972) | no-op | 普通 |
| 434 | SMSG_SYNC_CLIENT_DATA | [HandleSyncClientData](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2020) | no-op | 普通 |
| 435 | SMSG_ENTER_GAME_WORLD | [HandleEnterGameWorld](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2043) | body | 普通 |
| 436 | SMSG_ENTER_GAME | [HandleEnterGame](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2049) | no-op | 普通 |
| 439 | SMSG_PUSH_UNLOCK_FUNCTIONS | [HandlePushUnlockFunctions](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2054) | no-op | 普通 |
| 456 | SMSG_SEND_NOTICE | [HandleSendNotice](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2116) | no-op | 普通 |
| 458 | SMSG_TRANSACTION_REQUEST | [HandleTransactionRequest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2154) | no-op | RPC |
| 459 | SMSG_TRANSACTION_REQUEST_RESP | [HandleTransactionRequestResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2179) | no-op | 普通 |
| 461 | SMSG_TRANSACTION_SYNC | [HandleTransactionSync](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2192) | no-op | 普通 |
| 463 | SMSG_TRANSACTION_LOCK | [HandleTransactionLock](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2217) | no-op | 普通 |
| 465 | SMSG_TRANSACTION_CONFIRM | [HandleTransactionConfirm](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2223) | no-op | 普通 |
| 467 | SMSG_TRANSACTION_CANCEL | [HandleTransactionCancel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2229) | no-op | 普通 |
| 468 | SMSG_TRANSACTION_CLOSE | [HandleTransactionClose](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2236) | no-op | 普通 |
| 470 | SMSG_DUEL_REQUEST | [HandleDuelRequest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2250) | no-op | RPC |
| 471 | SMSG_DUEL_REQUEST_RESP | [HandleDuelRequestResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2272) | no-op | 普通 |
| 473 | SMSG_DUEL_CANCEL | [HandleDuelCancel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2242) | no-op | 普通 |
| 474 | SMSG_DUEL_PREPARE | [HandleDuelPrepare](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2290) | no-op | 普通 |
| 475 | SMSG_DUEL_START | [HandleDuelStart](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2313) | body | 普通 |
| 476 | SMSG_DUEL_RESULT | [HandleDuelResult](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2321) | body | 普通 |
| 477 | SMSG_CHAIN_AROUND_DAMAGE_ADD_ENEMY | [HandleChainAroundDamageAddEnemy](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4059) | body | 普通 |
| 478 | SMSG_CHAIN_AROUND_DAMAGE_REMOVE_ENEMY | [HandleChainAroundDamageRemoveEnemy](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4071) | no-op | 普通 |
| 482 | SMSG_TEAM_MEMBER_PICK_LOOT_POPMSG | [HandleTeamMemberPickLootPopmsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2407) | no-op | 普通 |
| 489 | SMSG_NOTIFY_EXTRACONFIG | [HandleNotifyExtraconfig](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2412) | no-op | 普通 |
| 490 | SMSG_CLOSE_DIALOG | [HandleCloseDialog](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2417) | no-op | 普通 |
| 506 | SMSG_UPDATE_CAPACITY | [HandleUpdateCapacity](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2422) | no-op | 普通 |
| 508 | SMSG_GET_OTHER_PANEL_INFO_RESP | [HandleGetOtherPanelInfoResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2447) | no-op | 普通 |
| 535 | SMSG_STALL_PUSH_LEAVE_MSG | [HandleStallPushLeaveMsg](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L23) | no-op | 普通 |
| 537 | SMSG_INTERACTIVE_ACTION_REQ | [HandleInteractiveActionReq](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2464) | no-op | RPC |
| 538 | SMSG_INTERACTIVE_ACTION_PLAY | [HandleInteractiveActionPlay](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2484) | no-op | 普通 |
| 540 | SMSG_INTERACTIVE_ACTION_CANCEL | [HandleInteractiveActionCancel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2521) | no-op | 普通 |
| 548 | SMSG_SHANGHUI_FINISH_QUEST | [HandleShanghuiFinishQuest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2534) | no-op | 普通 |
| 551 | SMSG_GUILD_STUDY_SKILL_RESP | [HandleGuildStudySkillResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L282) | no-op | 普通 |
| 553 | SMSG_GUILD_SKILL_UP_RESP | [HandleGuildSkillUpResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L313) | no-op | 普通 |
| 556 | SMSG_GUILD_WAR_APPLY_RESP | [HandleGuildWarApplyResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L322) | no-op | 普通 |
| 558 | SMSG_GUILD_WAR_REFUSE_RESP | [HandleGuildWarRefuseResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L330) | no-op | 普通 |
| 560 | SMSG_GUILD_WAR_AGREE_RESP | [HandleGuildWarAgreeResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L288) | no-op | 普通 |
| 562 | SMSG_ZI_GUNAG_GE_APPLY | [HandleZiGunagGeApply](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L294) | no-op | 普通 |
| 564 | SMSG_ZI_GUNAG_GE_STAGE_START_PLAY | [HandleZiGunagGeStageStartPlay](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L303) | no-op | 普通 |
| 565 | SMSG_ZI_GUNAG_GE_STAGE_PHASE_PROGRESS_STATUS | [HandleZiGunagGeStagePhaseProgressStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2637) | no-op | 普通 |
| 568 | SMSG_START_PLAY_STAGE_PHASE | [HandleStartPlayStagePhase](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2546) | body | 普通 |
| 569 | SMSG_REFRESH_PLAY_STAGE_PHASE_PROGRESS_STATUS | [HandleRefreshPlayStagePhaseProgressStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2554) | no-op | 普通 |
| 570 | SMSG_FINISH_PLAY_STAGE | [HandleFinishPlayStage](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2564) | no-op | 普通 |
| 572 | SMSG_HUA_SHAN_ZHI_DIAN_SPELL_LEVEL_UP_RESP | [HandleHuaShanZhiDianSpellLevelUpResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2571) | no-op | 普通 |
| 573 | SMSG_HUA_SHAN_ZHI_DIAN_INFO | [HandleHuaShanZhiDianInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2578) | no-op | 普通 |
| 574 | SMSG_HUA_SHAN_ZHI_DIAN_REFRESH_RANK | [HandleHuaShanZhiDianRefreshRank](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2599) | no-op | 普通 |
| 578 | SMSG_TITLE_RELOAD_EQUIP_TITLE | [HandleTitleReloadEquipTitle](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2615) | no-op | 普通 |
| 586 | SMSG_SHAN_HE_REFRESH_INFO | [HandleShanHeRefreshInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2648) | no-op | 普通 |
| 587 | SMSG_SHAN_HE_SHEJI_TU_REFRESH | [HandleShanHeShejiTuRefresh](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2665) | no-op | 普通 |
| 592 | SMSG_SET_EVIL_LAMP_GUID | [HandleSetEvilLampGuid](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2672) | no-op | 普通 |
| 598 | SMSG_GET_BATTLE_SOUL_INFO | [HandleGetBattleSoulInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2679) | no-op | 普通 |
| 599 | SMSG_BATTLE_SOUL_ADD | [HandleBattleSoulAdd](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2688) | no-op | 普通 |
| 602 | SMSG_BIYUEFEIXINGQIANG_SPRINT | [HandleBiyuefeixingqiangSprint](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4311) | no-op | 普通 |
| 607 | SMSG_LIFE_SKILL_COST_POINT_CHANGED | [HandleLifeSkillCostPointChanged](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2697) | no-op | 普通 |
| 608 | SMSG_LIFE_SKILL_MANUFACTURE_UPGRADE | [HandleLifeSkillManufactureUpgrade](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2708) | no-op | 普通 |
| 611 | SMSG_QIUHAOMINGCHA | [HandleQiuhaomingcha](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4318) | no-op | 普通 |
| 617 | SMSG_REFRESH_XUE_SHAN_LV | [HandleRefreshXueShanLv](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2737) | no-op | 普通 |
| 618 | SMSG_SHI_MEN_STAGE_TIME | [HandleShiMenStageTime](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2743) | no-op | 普通 |
| 619 | SMSG_SHI_MEN_STAGE_CLEAR | [HandleShiMenStageClear](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2751) | no-op | 普通 |
| 621 | SMSG_SHOW_SPELL_LEARN | [HandleShowSpellLearn](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2757) | no-op | 普通 |
| 623 | SMSG_LIANG_SHAN_BOSS_INFO | [HandleLiangShanBossInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2763) | no-op | 普通 |
| 627 | SMSG_UPDATE_DUNGEON_INFO | [HandleUpdateDungeonInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2776) | no-op | 普通 |
| 628 | SMSG_REFRESH_RESOURCE_CAR_INFO | [HandleRefreshResourceCarInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2786) | no-op | 普通 |
| 629 | SMSG_ADD_RESOURCE_CAR_INFO | [HandleAddResourceCarInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2792) | no-op | 普通 |
| 630 | SMSG_REMOVE_RESOURCE_CAR_INFO | [HandleRemoveResourceCarInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2798) | no-op | 普通 |
| 631 | SMSG_DUNGEON_DRAW_SHOW | [HandleDungeonDrawShow](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2804) | no-op | 普通 |
| 633 | SMSG_DUNGEON_DRAW_UPDATE | [HandleDungeonDrawUpdate](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2814) | no-op | 普通 |
| 634 | SMSG_XLXF_BATTLE_INFO | [HandleXlxfBattleInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2825) | no-op | 普通 |
| 635 | SMSG_XLXF_BATTLE_PROGRESS | [HandleXlxfBattleProgress](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2835) | no-op | 普通 |
| 636 | SMSG_XLXF_BATTLE_MYSTATE | [HandleXlxfBattleMystate](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2846) | no-op | 普通 |
| 637 | SMSG_XLXF_BATTLE_STOP | [HandleXlxfBattleStop](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2860) | no-op | 普通 |
| 638 | SMSG_XLXF_BATTLE_SETTLE | [HandleXlxfBattleSettle](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2867) | no-op | 普通 |
| 678 | SMSG_PREPARE_OFFLINE_STALL | [HandlePrepareOfflineStall](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2875) | no-op | 普通 |
| 679 | SMSG_START_OFFLINE_STALL | [HandleStartOfflineStall](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2885) | no-op | 普通 |
| 680 | SMSG_OFFLINE_REWARD | [HandleOfflineReward](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2910) | no-op | 普通 |
| 682 | SMSG_REFRESH_TEAM_MEMBER_STATUS | [HandleRefreshTeamMemberStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2923) | no-op | 普通 |
| 684 | SMSG_TIANMENZHEN_INFO | [HandleTianmenzhenInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2929) | no-op | 普通 |
| 685 | SMSG_TIANMENZHEN_PROGRESS | [HandleTianmenzhenProgress](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2934) | no-op | 普通 |
| 686 | SMSG_TIANMENZHEN_MYSTATE | [HandleTianmenzhenMystate](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2949) | no-op | 普通 |
| 687 | SMSG_TIANMENZHEN_STOP | [HandleTianmenzhenStop](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2954) | no-op | 普通 |
| 688 | SMSG_REFRESH_ZHENYAN_STATUS | [HandleRefreshZhenyanStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2959) | no-op | 普通 |
| 689 | SMSG_STOP_ZHENYAN_STATUS | [HandleStopZhenyanStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2968) | no-op | 普通 |
| 690 | SMSG_GONGCHENGZHAN_INFO | [HandleGongchengzhanInfo](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2974) | no-op | 普通 |
| 691 | SMSG_GONGCHENGZHAN_PROGRESS | [HandleGongchengzhanProgress](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2982) | no-op | 普通 |
| 692 | SMSG_GONGCHENGZHAN_MYSTATE | [HandleGongchengzhanMystate](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2987) | no-op | 普通 |
| 693 | SMSG_GONGCHENGZHAN_STOP | [HandleGongchengzhanStop](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2992) | no-op | 普通 |
| 694 | SMSG_REFRESH_GCZFLAG_STATUS | [HandleRefreshGczflagStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2997) | no-op | 普通 |
| 695 | SMSG_STOP_GCZFLAG_STATUS | [HandleStopGczflagStatus](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3007) | no-op | 普通 |
| 696 | SMSG_SPELL_MISSILE_SUBSKILL | [HandleSpellMissileSubskill](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L4374) | no-op | 普通 |
| 697 | SMSG_LI_DAO_SCORE_UPDATE | [HandleLiDaoScoreUpdate](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3013) | no-op | 普通 |
| 699 | SMSG_ARREST_REQUEST | [HandleArrestRequest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2337) | no-op | RPC |
| 700 | SMSG_ARREST_REQUEST_RESP | [HandleArrestRequestResp](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2356) | body | 普通 |
| 702 | SMSG_ARREST_CANCEL | [HandleArrestCancel](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2329) | no-op | 普通 |
| 703 | SMSG_ARREST_PREPARE | [HandleArrestPrepare](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2368) | no-op | 普通 |
| 704 | SMSG_ARREST_START | [HandleArrestStart](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2391) | body | 普通 |
| 705 | SMSG_ARREST_RESULT | [HandleArrestResult](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L2399) | body | 普通 |
| 706 | SMSG_PAY_SUCCESS | [HandlePaySuccess](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3020) | no-op | 普通 |
| 707 | SMSG_SET_CASTBAR_NAME | [HandleSetCastbarName](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Network/GameSessionHandler.cs#L3034) | no-op | 普通 |
