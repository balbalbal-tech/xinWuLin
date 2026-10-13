# jian2Code 重要网络包审计，第一阶段

固定客户端：`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。此阶段只优先连接、保活、登录/选角、进图/切图、对象、移动与属性。UI和未实现业务只保留目录，不阻塞实装。

## 可立即用于实装的结论

1. **传输不能只搬四字节头。** `KConnection.cs:59–76,265–342` 创建双向原生lz4流处理器，先解压，再按 `u16 totalLength + u16 opcode + payload` 拆帧；发送先排普通帧，再流压缩。`NetPacket.cs:51–75` 约束普通帧总长4–65535。原生lz4流格式/库版本没有在本仓库闭合，不能宣称普通LZ4 block/frame库可直接替代。
2. **不同样本分开。** 此结论只适用上述Unity客户端。旧GS反编译样本的握手、codec NOP或外层封装必须按其样本独立记录。当前NEW若采用裸TCP+JSON，最多做行为语义适配；本报告不证明三者二进制直接互通。
3. **RPC元数据在尾部。** `SendDoubleBuffer.cs:154–164` 先写业务，再附加RPC数据。请求尾为u64 sn；回复尾为u64 sn+i32 err+bool8 eof（8/13字节）。`RPCUtils.cs:5–34` 从尾读出并收缩正文。`RPCSession.cs:65–73` 第一条同sn回复就移除等待者；eof字段存在不等于已实现多页响应。
4. **对象和属性是独立推送。** 82创建或重同步、83删除、84/85位图批量32/64位属性、86/87单属性。GUID都是8字节，创建体按GUID类型与是否Hero分支。Creature的属性数组为25×i32+24×i64；Player/Hero为38×i32+80×i64。位图字节数为ceil(对应属性数/8)，按升序置位槽位读值，没有额外值数。HP=64位索引3，MaxHP=4。原服务器某次伤害究竟选85还是87仍未知。86/87的原读取 helper 没有广播属性变化事件，不能误写成与84/85相同副作用。
5. **移动同opcode有不同方向schema。** 47–53虽然enum叫CMSG，客户端也注册接收。S2C一般多一个ObjGUID；49 C2S带isKeepServerMoving，S2C handler不读这个末字段。52的NetworkTransform结构内部含enterState，结构之后还写/读一次outer enterState。47玩家路径与215单位路径不同，后者多facePosition。
6. **两条不同保活/校时链。** 3/4是Unity协程ping，距上次发送>1秒且没有pending才再发；4读取i64服务器时间并解锁pending。6读取u64服务器毫秒后启动专用线程，约每1000ms发7：f32 capped view delta、f32 capped surplus、u64校正服务器毫秒。54是路径证明，每帧flush非空片段，正文为f32总耗时、f32速度、u32 speed epoch、重复(vec3位置,vec3方向,f32耗时)。不能以普通ping替代7/54，也不能将三者混成世界全量poll。
7. **字符串有两种编码。** 普通NetBuffer的string/byte[]为u16字节长；32角色列表经BinaryHelper读取，字符串使用7-bit长度。AccountToken正常登录是string16，重连token是bytes16；线上同样是u16长度后字节，但语义不同。AccountSession是string16。

## 加载与状态机边界

- `GameSession.cs:1960–1992`：socket连接后就Enable MoveProver(54,7)，事件中启动RPC Tick、ping、等待DB完成的登录协程，并发1 Hello。登录22不由2 Hello成功直接触发，而是等待DataManager.IsLoadDBFinished。
- 22→23成功后发31列表或33上次角色。27→28成功自动发33；33→34成功重建GameState。
- 42 (`GameSessionHandler.cs:563–580`) 重建MapState，设置IsInWorld与Hero GUID、清移动/buff状态。
- 44 (`595–613`) 不同instance启动场景加载；同instance直接执行BeforeLoadScene/LoadComplete.SceneLoadFinished，然后才调用GameState.OnLoadMap。后者保存instance、Hero GUID和落点。
- `LoadComplete.cs:13–42` 场景完成且SceneModelFile非空才发送45。空45是完成确认，不能凭客户端把它解释成已经发送对象首屏。
- **不能从这版客户端证明服务器82一定晚于45。** `Session.Update:32–69` 只检查IsRunning，不检查map-ready；`AppGame.Update:440–449` 继续消费包。82有已有对象重读和Hero重载分支。42/44/45/82总序必须由同版本服务器或抓包补证，不与旧GS生命周期拼接成伪闭环。
- 7线程由6启动，54 flush由连接Enable启动，均未见map-ready门；移动片段本身随实际运动产生。
- 断开先禁用MoveProver、interrupt RPC；主线程事件停止协程、IsInWorld=false、Session.Reset。明确Shutdown清重连token/角色；非Shutdown保留已取得token以尝试重连（ReconnectManager.cs:25–67）。不把这种客户端策略推定为服务器token有效期。

## 已交付与完整性

- `opcode-catalog.json`：709个enum符号（0–707域，708为COUNT），342个实际注册接收handler，其中336普通、6服务器发起RPC；27个空handler。
- `handler-index.json`：全部注册handler的函数、读操作原文、调用副作用与行号。读操作是词法顺序，不是已展平的线格式；条件/循环须回原函数。
- `constructor-index.json`：61个已索引源文件中的204个构包点、173个字面opcode和3个动态构包点；这是明确源码子集，**不是全仓C2S覆盖率**。不因目录存在就认定业务实际使用。
- `critical-packets.json`：62个方向/变体记录，字段顺序与型别、触发条件、交互关系、接收副作用、源码链接；复杂82体明确标为partial，未知装备/任务分支不伪造。
- `transport-and-lifecycle.json`：传输帧、RPC尾、分片、客户端状态转换及尚未证明的顺序。
- `verify_contracts.py`：JSON完整性、注册统计、方向差异、核心尺寸算式、固定ref引用及manifest哈希复核；不是原客户端/服务器运行验收。

本阶段不修改dev、不启动SDK、不运行客户端、不抓包、不发布。应用层可先在NEW实现明确区分身份/地图generation的load-ready→对象首屏→增量属性链；必须注明这是新实现状态机约束，避免冒称原Unity服务器已证实的发送顺序。
