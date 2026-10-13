# 原客户端普通明文帧：既有 FrameCodec 来源映射与边界测试

## 验收范围

复用仓库 `shared/FrameCodec.cs`，不新增或修改生产 parser、Host、GameConnection、协议号或业务接线。测试项目为 `tests/OriginalPlainFrame/OriginalPlainFrame.csproj`，只显式链接七个完整生产源码文件来满足真实类型依赖，无 shim、无裁剪版 WireJson。它不构建整个 Shared 项目，也不验证被链接的业务类型或 JSON 配置/语义。

固定比对来源：

- 原客户端：`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`
- 当前复用源码的核验基线：`balbalbal-tech/xinWuLin@e4afd8c932a7e92b9a1e25adaac9ddef5b4ed44e`
- FrameCodec SHA256：`c2459a821d2026bdd2cea6f6b243c708e83a8126b91adb604d74a6a353562bdc`
- FrameCodec Git blob：`567283b7a2cc3633406d818c50edefcf22442b77`

来源等价域明确限定为 Windows/Linux x64 小端平台。本次实际运行环境是 Linux x64，未实跑 Windows；不能把原 native-endian 读写外推到 big-endian。

## 源码到普通帧契约的对应

| 原源码 | 已核验含义 | 本次测试 |
| --- | --- | --- |
| [NetPacket.cs:6–14,60–77](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NetPacket.cs#L6-L77) | `u16 totalLength`、`u16 opcode`；总长含4字节头，合法4–65535；body 0–65531 | F01–04、F11 |
| [NetBuffer.cs:155–158,230–233](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NetBuffer.cs#L155-L233) | ushort写入native memory、读取BitConverter；在限定小端域内对应显式LE | 独立golden字节与完整帧hash |
| [KConnection.cs:265–287](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/KConnection.cs#L265-L287) | 半头/半体不能出包，完整包仅消费该帧；后续字节保留 | F05–10 |
| [SendDoubleBuffer.cs:132–140](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SendDoubleBuffer.cs#L132-L140) | 发送源 `[rpos,wpos)`，不发送已读前缀，不推进源游标 | F16 |
| [SendDoubleBuffer.cs:142–164](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SendDoubleBuffer.cs#L142-L164) | 附加byte[] slice或NetBuffer unread直接拼入body，无第二普通头 | F17 |
| [SendDoubleBuffer.cs:166–176](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SendDoubleBuffer.cs#L166-L176) | 外层body为 `P || header(inner) || I`；总长 `8+|P|+|I|` | F18–19 |
| [Session.cs:160–199](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Session.cs#L160-L199) | opcode65535的应用重组位于普通帧之后 | F20仅透明搬运；不执行此重组状态机 |

`source-golden.json` 是独立 Python `struct.pack('<HH', ...)` 和明确字节常量生成的有限来源布局向量，不从被测FrameCodec生成预期。13个向量含普通空/二进制、最大帧、unread、附加、嵌套及嵌套最大值；大向量保留recipe和完整帧SHA256。不是抓包、原程序执行结果或第二个生产parser。带 `--original-source-dir` 的检查还核对6份完整原源码SHA256与27条精确源行；不带此参数只校验向量算术及测试调用范围。

## 独立测试矩阵

- F01：空body，opcode 0/1/0x1234/65535，Encode/ReadAsync/WriteAsync精确字节
- F02：单字节、aa bb cc、含0/ff/高位值的二进制body；不经应用JSON
- F03：body65531，总长65535，header `ff ff ff ff`，独立完整frame hash
- F04：body65532在Encode及WriteAsync拒绝；Stream写调用数与字节数均为0
- F05：头在1/2/3字节处分割，门控等待，完整前不能返回Packet
- F06：13字节短帧所有不完整前缀0..12，以及4/5/6/7/255/256/257/258/1023/1024/4095/4096/32767/32768/65533/65534位置；释放余字节后保持同一包
- F07：最大帧每次仅读1字节，65535次成功读取后正文完整
- F08：2/3/7/257/65536短读上限下，空/小/最大/65535编号混合帧序列一致
- F09：粘连帧连续读取；每次Consumed精确止于当帧末尾，不提前消费下一帧
- F10：完整第一帧后附下一帧头/体前缀；第一帧保留，第二次读取等待补齐
- F11：长度0/1/2/3抛InvalidDataException，消费4字节头后不吞随后字节
- F12：首字节前EOF返回null，包括一帧结束后的干净EOF
- F13：头1/2/3字节后EOF抛EndOfStreamException，不返回null或半Packet
- F14：完整头后短body所有短帧前缀均抛EndOfStreamException
- F15：等待读取时取消（消费0/1/2/3/4/5/12字节），保留取消token，测试消费者随后Dispose会话
- F16：源rpos非零，底层数组在writtenLength之后含未写尾哨兵；编码仅取unread，原字节、游标、长度不变
- F17：raw offset/count slice与buffer unread拼接，对比独立golden，源不变，无额外帧头
- F18：内层包成为外层body的一部分，不能被自动当作第二顶层包
- F19：`|P|+|I|=65527`允许、65528拒绝；拒绝时无Stream写入
- F20：opcode65535及body0/1/3/4/6/65531字节逐帧无损返回，包括不足以成为应用分片的body；无应用解析/聚合

F15只实测FrameCodec的取消异常及消费者手动Dispose的使用约束；没有编译或执行GameConnection关闭路径，也不证明FrameCodec自行关闭Stream。取消/异常前已读走的字节不回滚，调用者必须终止该读取会话，不承诺在同一Stream任意恢复。

F16–19只实测MemoryStream `[rpos,wpos)` 片段先构造完整payload，再调用现有Encode/ReadAsync的等价字节组合。没有编译或执行原NetBuffer/SendDoubleBuffer，没有声称其锁、队列或游标实现已移植。

## 有意保留的工程差异

1. 原 `NetPacket.Opcode` 为int，`WritePacketHeader`窄化为ushort，且[原项目第10行](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Assembly-CSharp.csproj#L10)关闭溢出检查；如-1取低16位为65535，65536变0。现代API直接要求ushort，不新增int重载、不复制越界输入行为。
2. 原native-endian与现代显式LE只有在已声明平台域内等价。测试项目对非小端、非x64及非Windows/Linux直接拒绝扩大结论。
3. 原普通提取函数没有EOF/finalize入口。现代边界EOF返回null、半头/半体EOF抛EndOfStreamException是明确工程策略，不能倒称原实现已有此保证。
4. 非法总长原抛ArgumentOutOfRangeException；现代抛InvalidDataException。原接收callback缺少对应受控异常关闭证据，不能复制缺口或声称受控断线原样一致。
5. 原byte[]坏slice可能在头和P已入队后失败；本测试先组合完整有效payload，再调用Encode校验长度。不添加旧负count/坏slice/半写污染兼容层，不复现无限队列。
6. Stream内部凑读会消费当前可用字节；原ring在完整帧前不消费。成功包序列契约等价，不把内部游标语义称为相同；不引入ring或增量parser。

## 构建与复算

在仓库根目录，使用已安装 .NET 8 SDK，无第三方NuGet依赖：

```sh
python3 tests/OriginalPlainFrame/verify_source_golden.py --check
# 可选完整原源码指纹校验（目录应是固定原commit的文件）
python3 tests/OriginalPlainFrame/verify_source_golden.py --check --original-source-dir /path/to/jian2Code

dotnet restore tests/OriginalPlainFrame/OriginalPlainFrame.csproj --configfile tests/OriginalPlainFrame/NuGet.Config -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet build tests/OriginalPlainFrame/OriginalPlainFrame.csproj --no-restore -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/OriginalPlainFrame/bin/Release/net8.0/OriginalPlainFrame.dll
```

本次Linux x64、SDK8.0.425实测：20组、588断言通过，Release构建0警告/0错误。共享SDK使用独占flock；最后一次执行于2026-10-13 15:33:49 UTC释放锁。精确依赖来源/散列见同目录 `ORIGINAL_PLAIN_FRAME_SOURCE_DEPENDENCIES.json`。

七源只因FrameCodec中的WireJson签名依赖而一同编译：FrameCodec、Protocol、AdventureProtocol、AdventureMovementProtocol、RuntimeConfigurationProtocol、NativeCombatProtocol、ProgressionProtocol。没有改变它们；不调用EncodeJson、WriteJsonAsync、Packet.Json或WireJson，Python校验测试源码调用点排除此范围。测试用System.Text.Json只读取fixture/输出结果，不是应用WireJson验收。

## 不能从本结果推出

没有运行原客户端、原GS、Host、真实socket、压缩库或游戏场景；没有LZ4、GS桥接、业务接线、65535应用重组、线上互通或大量实体断线因果结论。没有验证原环缓冲跨尾实现、原发送队列并发/短写或JSON协议。没有改动冻结NEW方案或依赖其候选内容。后续应用分片状态机仍须独立来源与边界验收。
