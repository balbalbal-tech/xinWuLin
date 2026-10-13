# GS 0x34与单一三pair helper：最小纯核候选

2026-10-13。本报告记录独立模块验证状态；Git发布状态以提交记录为准。仅独立代码与测试，未接入BusinessHost、Godot、现有启动入口或正式协议，未修改现有解决方案。原GS未执行。

## 1. 来源、复用检查与范围

依据 `docs/gs-network-property-dispatch-20261013/{REPORT.md,CONTRACT.json,EVIDENCE.json,evidence/}`，以及同日差距审计§3的最小清单。
GS来源固定为 `gs@5988037fa7f800370581c30c23d3b12a37655a9c`；ELF SHA256：
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

先只读扫描现有 `server/GS` 的227个C#文件，未找到0x53326c、0x52f964、0x64c262或本方向0x34已写字节编码器。现有 `Network/Recovered_ApplicationFrameValidator.cs`是C2S入站长度校验器，使用另一方向的目录及u16长度域，不能拿来限制本S2C u32长度字段。现有ActorCommands五槽FIFO保持原样，也不作为本次属性pending存储复用：两者结构及副作用不同。仅沿用GS foundation的目录、命名、独立net8项目和生成文件放到runtime下的风格。没有引用被冻结的同步候选。

|GS源函数/表|连续源范围与SHA256|本片支持|未移植|
|---|---|---|---|
|0x53326c|[53326c,53344a)，478 B；037b7d077445fe053e3cc17352d6528d622e137197f747ef3f42acaa268c9050|全部正常managed状态域分支，raw selector、cache、pair、count、返回值|损坏原生内部状态、指针别名、并发访问|
|0x64c262|[64c262,64c3ff)，413 B；1b26c75a8f91e078e544d2bbd0bbaa720dcf985f051575ca9edbc85c8eda0bbd|普通caller N1..5完整已写应用消息字节|self/AOI选择、NPC/owner解析、发送、函数残留返回寄存器|
|0x52f964|[52f964,52fab1)，333 B；9021098fcc09888295f862f93d63fc294b84824d8563bcf96c633638c901eb0b|固定18个旧cache WORD的81 B已写消息|目标link/owner资格、getter、发送、网络成功|
|0x52f74e|[52f74e,52f963)，533 B；5fcda887cbdb86737b7fc5ab854b8972d9690d1a20c944e510d28b240364b8e8|只作为普通N1..5来源证据|整个checker/drain/slot推进均未移植|
|table0x1e95560|72 B；fcb04718a1c68f623ffce9d3f809e585022963b3699487e5fd3d40e3d007ee1f|18项索引序及截取低WORD|slot0的getter/比较系统|

`SOURCE_MAP.json`包含完整asm文件hash、source-byte hash、上游contract/evidence hash和表映射。GOT0x1e8d988通过R_X86_64_GLOB_DAT指向`_ZN16KPlayerSyncCheck13ms_eSyncTypesE`，symbol value0x1e95560、size72；不能把文件中尚未重定位的零QWORD当运行地址。

## 2. 完整helper的分支与原写顺序

`Recovered_ThreePairAttributeHelper.Recovered_Append`的正常域为：显式count0..5、恰好5个managed physical slots、完整raw64、完整int32 selector，cache/count/pairs互不别名且调用串行。正常分支返回int原值0或1。

1. `0x533286/288`：count>4直接返回0。
2. `0x533297/29a`：selector完整DWORD不等于15直接返回0。
3. `0x5332b9/2bc`：5-count<=3直接返回0，故恰剩3格也拒绝。仅初始count0/1可成功。
4. `0x5332ca`：先将完整raw64存cache；依次写type0x0a及bits32..47、count+1，type0x0e及bits16..31、count+1，type0x0f及bits0..15、count+1。成功在0x533435返回1。

全部正常失败分支位于首个checker写入之前，cache/count/所有5个physical slots全保持。成功时已存在pair及最后未用slot不清零。这里保留的是cache→pair→count的逻辑顺序，C# record-struct赋值不保证JIT逐WORD机器store粒度或并发可见顺序；只支持上述串行无别名域。没有追加helper内部去重；原调用者比较未移入本片。高16位也进入完整cache，但不输出为第四pair。

## 3. 编码器范围

- `Recovered_EncodePending(uint, ReadOnlySpan<Pair>)`：明确NPC原始ID与原type/value WORD。只接N1..5，以原整数表达式`((N-1)<<2)+13`分配13/17/21/25/29 B；写u8 opcode、u32LE长度减1、u32LE ID、N个u16LE type/value。无业务字段推断、无额外头尾字段。
- `Recovered_EncodeCachedSubset18(uint, ReadOnlySpan<ushort>)`：固定18项，顺序`1e,1f,2c,20,21,22,23,50,3c,54,55,45,52,64,66,67,80,81`。lengthMinus1=80，总长81。已有cache可旧/可初始零；没有现场getter参数。
- 两个编码器都返回新建byte数组，只构建源已经写满的应用消息，不构建transport frame，不声称原函数有bool发送结果；不清pending、更新cache或推进slot。

N1..5约束来自0x52f74e普通drain，并非整个0x34 opcode或0x64c262的全局N上限；18项单独接口防止混淆。编码中的NPC原始ID不映射当前Host的string/long身份。

## 4. 显式工程约束与不支持项

NEW工程约束：C#值类型/span及新建数组接口；ref int表示已验证signed-byte正常count；helper事先拒绝负/大于5 count和非5槽storage，编码器拒绝不在支持域的N。异常发生在任何状态写入前。CLR分配/受管内存、安全拒绝与串行无别名调用约束都不是原版行为；不模拟负count导致的越界写，也不把损坏状态异常称原返回值。资源耗尽/运行时终止不在此纯核等价域内。

未实现十slot生产系统、其它双pair/scalar helper、getter、checker构造/reset、sender/self/AOI、普通FIFO、原客户端消费、GS↔现Host/Godot映射；未加入seq/generation/ACK、新opcode、JSON、capability、超时、重试。没有调用、恢复或依赖被冻结的bootstrap/delta方案。

## 5. 验证结果及不能推出的结论

- 独立先读asm及原ELF而未看C#的复核，确认四完整函数连续字节和表/GOT；随后按字段表达式独立列出黄金bytes。详见 `GOLDENS.md`。
- 本片 `verify_evidence.py` 只读复核四函数1757指令字节、72 B固定表、GOT relocation及23个写点/分支见证。它不运行C#，也不证明移植等价。
- 上游静态脚本本轮复算：66份asm、55097源字节、19个原分支见证通过；其中派生Python模型仍只是模型，不是原GS实测。
- 独占唯一SDK8.0.425，仅构建此library及纯C#控制台测试；0警告/0错误，14组、1179894断言通过。普通N1..5 literal、N0/6..19拒绝、ID raw bits、count0..5、所有非15的16位selector×六count以及额外高位selector、完整失败状态、split边界、仅高16变化、直接equal-cache调用、再次容量拒绝、helper消息literal、full18旧/零cache及工程安全域均覆盖。
- 源码+自写测试不能自证等价。此处结论来自已验证原指令/控制流/字段写入与移植逐项比对，golden用于独立回归；不是二进制执行差分、客户端互通、抓包、生产接线或全系统恢复结论。

## 6. 独立复算

从仓库根，使用已有匹配ELF，原GS绝不执行：

`python3 docs/gs-attribute-packet-core-20261013/verify_evidence.py --elf <已有原ELF路径>`

只用已有.NET8 SDK，无包依赖，给NuGet配置清空packageSources后：

`dotnet restore tests/GsAttributePackets/GsAttributePackets.csproj --configfile <离线配置> -p:NuGetAudit=false`

`dotnet build tests/GsAttributePackets/GsAttributePackets.csproj --no-restore -c Release -m:1 -p:UseSharedCompilation=false`

`dotnet runtime/gs-foundation/attribute-packets/bin/tests/Release/net8.0/GsAttributePackets.dll`

共享SDK应先按当前环境锁约定独占。本次实际命令与日志保存在候选的logs，交由复核；不以复算说明替代实际结果。无需改现有解决方案，也未添加正式运行入口引用。
