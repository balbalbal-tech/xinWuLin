# GS TCP 传输与保活静态契约（第一阶段）

日期：2026-10-13。仅静态读 ELF、反汇编与字节校验；未运行旧 GS、未联网原客户端、未改客户端/服务端源码或 SDK。机器可读结果见 `TRANSPORT_CONTRACT.json`。

## 来源边界

- 仓库 `balbalbal-tech/gs`，提交 `5988037fa7f800370581c30c23d3b12a37655a9c`。
- 分析对象 `SO2GameSvrD.unpacked.elf`，SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 本文结论限于这一份文件。文件中存在加解码函数核心位置的 NOP，不能宣称等同未修改零售版，也不能与另一套 Unity RPC 协议混用。

## 已证结论

### 1. 长度头和玩家端点配置

`0x485fd8 → 0x4ab2f8 → 0x4ab78a → 0x4ab4e6 → 0x4aa182/0x4aa2ca` 是已捕获的玩家监听/接受链：接收缓存 8192 字节、请求 socket 发送缓存 1048576 字节、payload codec 模式 0、Identify 模式 2（只验证客户端入站）。Async 构造器 `0x4aa2a0` 将长度字段宽度设为 4。

通用 stream 支持 2 或 4 字节小端总长度，长度包含长度字段和可选 Identify 字节。发送写入证据为 `0x4aa8c5` 的 DWORD store / `0x4aa92d` 的 WORD store，接收为 `0x4aaceb` / `0x4aad1e`。上述初始玩家配置的普通 S2C 头为 4 字节，C2S 为 5 字节。接收严格要求 `headerBytes < totalLength <= receiveCapacity`，故初始玩家 C2S payload 最大 8187。

虚方法 +0x68 能改变长度字段宽度；当前捕获接受/登记链未见改变，其他未穷尽调用或运行期变化列为 unknown。不能把“通用支持 ushort”写成“所有普通玩家帧已证 ushort”。

### 2. 拆包、粘包和错误返回

`0x4aab84` 保持缓存指针 +0x68、readOffset +0x70、writeOffset +0x74、capacity +0x60。不足完整头或帧时继续 recv；EAGAIN 返回 -2，保留碎片。尾部到容量时 memmove 尚未消费后缀。每次只产出一个 payload，readOffset 越过该帧，后续粘连帧留待下次读取。

返回 1 表示一帧可用；-2 表示 would-block；-3 表示 Identify 错误；-1 覆盖 EOF、非法长度、分配/解码失败和不可重试传输错误。EINTR 重试证据在 `0x4a7043`，EAGAIN 在 `0x4a7059`。

### 3. 该文件的 payload 加解码是空操作，Identify 仍有效

模式 0 通过 `0x4a73f6` 跳表选中 `KSG_EncodeBuf@0x4ad166` 和 `KSG_DecodeBuf@0x4ad130`。但 `0x4ad195` 和 `0x4ad15f` 都是 `90 90 90 90 90`。两个函数不改 payload/key，并返回输入长度，非空 payload 因而通过调用者的成功判断。NOP 的来源或目的未证。

Identify 生成/验证 `0x4ad30c/0x4ad3a6` 则仍有实质逻辑：

- `x = (key * 53 + 5) & 255`
- `identify = (x ^ (-3*x - 99)) & 255`
- 匹配后 `key = (key * 0x0098920d + 0x08088405) & 0xffffffff`

它是滚动单字节识别码，不是密码学 MAC。已捕获所选玩家链未出现压缩步骤；不能由此排除其他应用协议压缩。

### 4. 初始握手与普通帧不同

`0x4a75cb` 模式 0 建 42 字节握手体，`0x4a77fe` 前置 2 字节小端总长 44 后发送，发生于 Async 配置之前。握手体 +0 为 0x20、+1 为 0；+8 和 +17 存储混淆后的接收/发送 seed。混淆公式见 JSON，注意交换最外侧两个字节，不能误记成完整 bswap。

该 builder 未写其余体字节，未验证分配器填充值，故不得把其余字节写成固定 0。握手 0x20 与应用心跳 0x20 必须按阶段区分。

### 5. 应用心跳

`0x486aae..0x486ad2` 将 opcode 0x20 送入 `0x487eb6`。请求精确为 5 应用字节；有效角色 index 1..1799 时更新 `0x49bd7a`，保存 time(NULL) 与引擎帧数，回复 9 应用字节：`20 | 原请求+1的4字节 | 00000000`。这 4 字节的业务含义未证，不自动称为时间戳。长度正确但无有效角色的分支不发回复；长度错误会标记并断开。

`0x453f28` 在 PlayerPlaying 状态 3、有效角色时判断 `currentFrame-lastPingFrame > 2160`。它按 `currentFrame % maxConnections` 轮查连接，不能误称每个连接每帧检查。连接 +0x50 计数 <=0 时超时断开；另一分支记录 missing-disconnection 并重置计数。当前证据未建立帧数到秒的换算。

### 6. 聚合、flush 和断开

- 应用发送 `0x485df4 → 0x49b88e → 0x4a6906` 先聚合，容量不足主动 flush。
- `0x4a6c74` 按 tail-start 发 stream +0x28，仅返回 1 后重置；`0x49b95e` 支持单连接与全连接。
- 主循环 `0x453e10..0x453e2b` 在奇数 frame 调全连接 flush(-1)，同时还有显式登录完成等 flush。
- `0x4aa6cc` 处理短写，EINTR 重试，EAGAIN 受重试计数控制。它没有独立持久化未发送后缀队列；初始重试数为 0。若部分发送后失败，聚合未清空，直接重发整个聚合可能重复前缀。重建实现必须自行正确处理背压与剩余字节，不能照抄此风险。
- 接收 -3 时 `0x48645e` 先发送 6 应用字节 `32 20 00 00 00 00`、显式 flush，再 `0x4863e4` 断开。-1 直接断开，-2 结束本轮 drain。
- `0x4863e4 → 0x49c00e` 分离连接、记录状态、清空聚合/计数，再释放 stream。保存角色/跨服清理的完整业务语义不属于此次传输契约。
- close helper `0x4a7086` 先设置 `SO_LINGER={1,0}`，再 close，且不检查 setsockopt 返回。这是请求 abortive close；即使上层先 flush，仍不能保证错误告警到达对端。

## 验证和落地限制

`python3 verify_evidence.py /path/to/SO2GameSvrD.unpacked.elf` 校验来源 SHA、代码区间 SHA、关键指令与表字节；不会执行输入文件。`EVIDENCE_MANIFEST.json` 与 `evidence/` 提供可复核地址。

本包是证据文档，不直接替换网络实现。未证项目包括：真实原客户端互通、所有备选 codec、任何后续帧宽修改、客户端心跳发送频率、时钟单位换算，以及完整握手填充字节。
