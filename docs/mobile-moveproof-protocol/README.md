# 原移动证明相关载荷与 C→S 48

本批只新增 `MobileWalkSyncRequest` 和 `Encode/DecodeWalkSyncRequest`。48 请求是原 `GameSession.SendHeroMovePathSync` 的固定32字节：`uint SpeedSyncInst, Vector3 position, Vector3 direction, uint movePathIndex`。没有 GUID 前缀，不能复用 S→C Player48 通知。纯载荷保留原 uint 全域；有限值及完整读取是本版安全门，路径索引是否可接受属于未来服务端契约。

复用已有54、6/7、56/57 codec，不安装 Host handler、客户端 sender 或时钟，不改变47/49、权威位置、默认能力和多拐点能力。

## 已核原源

固定 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`，精确 Git blob/SHA 在 SOURCE_PINS.json。

- `MoveProver.cs`：54 头为 float 总耗时、float 移速、uint 速度实例；后续每段 Vector3 位置、Vector3 方向、float 耗时，没有 count 字段。非空时发送，每 render frame 及显式 flush 都可产生。原 List 初始容量16不是原上限。
- `GameSession.cs:1791–1828`：47/48/49 之前先 flush54。48最后字段来自当前 `GetMovePathCount()`；不是路径总点数，也不是位置ACK。
- `GameSessionHandler.cs:3427–3434`：56先 flush旧速度/实例的54，再安装速度，然后57原样回应实例与key。57没有位置。
- `GameSession.cs:1964` 将 MoveProver 的两opcode绑定54/7；`GameSessionHandler.cs:366–370` 将6的 ulong毫秒锚交 MoveProver。7约每1000单调毫秒发两个分别上限0.125秒的float与对齐后的ulong系统毫秒。它独立于3/4延迟及AppTime的Unix时间，不能替代Host accepted-frame。

54的现有 NEW256段上限、非负/有限值检查只是有界读取；codec 不检查总耗时是否等于逐段和，也不证明移动合法。54没有角色GUID、地图、路由SN或包时间戳。原server如何把6/7/48/54变成校验、预算或位置同步仍未知。

## 有限验证入口

`dotnet build tests/MobileMoveProofProtocol/MobileMoveProofProtocol.csproj -m:1 /p:UseSharedCompilation=false`

`dotnet run --no-build --project tests/MobileMoveProofProtocol/MobileMoveProofProtocol.csproj`

仅依赖 MobileWorldProtocol；六组独立预计算小端字节向量、固定长度/截断/尾部/错opcode、48方向有限值、54完整段与既有256上限、零耗时段、6无符号时间、56/57字段。没有 Host、Networking、原资源或TCP依赖。总耗时不一致仍被纯parser读取的检查特意保留，避免把“解析成功”误称原GS验算。

实际验证（2026-10-18）：协议两项目首编0警告/0错误，4.70秒；上述46项纯协议检查首次自然exit0。32个实际编译输入在SDK前锁定，运行后全数同SHA；生产和fixture无运行期修改。没有TCP、Godot或原server证明验算测试。

## live边界

当前正常活域 Host 对54/7/48没有consumer，会按未知协议关闭；client也未处理6。现live proof collector保持关闭，FlushProof标记基于“无待发proof”满足。不能为了发送54就开启该开关。live需要另立明确的协商、session/selection/速度实例、时钟、队列及失败处理契约；未闭权威语义前不得用54或49直接写server位置。本批不恢复最终预测/实际停点校正。
