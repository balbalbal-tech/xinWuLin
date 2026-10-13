# GS 属性 helper 与 checker reset 静态闭合

## 结论

本轮仅补齐原GS静态契约，不实现/修改运行代码。双pair/scalar helper的全部分派、正常容量与失败cache分支已闭合；constructor、完整reset、tick清pending以及此前未覆盖的Notify局部reset均找到真实调用点。未知业务enum/值域不补名，不把静态边界称为网络互通或全游戏生命周期等价。

原ELF：`SO2GameSvrD.unpacked.elf`，SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`；只读、未执行、不随文档分发。所有地址为ELF VA。

## 后续按原码实现必须保留的六点

1. 六个switch helper共277表项、59有效case，含12个双pair与47个单pair。双pair不只在0x531ff6/0x532334：0x532b2e selector47、0x532e00 selector1c/60也写两对。正常count0..5中单pair接受0..4，双pair仅接受0..2，严格判断为`5-count>2`。
2. 双pair成功逻辑顺序是高pair→count+1→cache→低pair→count+1；失败在任何对象写入前返回0。0x532e00/1c输出顺序是type1d、1c。不能套统一type升序或cache先写。
3. 0x531ff6/0f为32位value符号扩展至cache64、仅输出type0e/0f；它与0x53326c/0f的64位输入三pair不同。现有slot1实际走三pair，旧双pair0f未找到当前caller传入见证。
4. constructor/完整reset不是整对象清零：活动属性cache均有初值，其中+146 WORD=2；pending只清count而不擦20 B槽，关系容器逻辑clear保留分配；十slot方法表只在constructor构建。tick的owner=null不安全，负link/无NPC早退不推进slot且不清pending。
5. 新闭合的C2S Notify subtype0e→0x52fab2是部分cache归零：仅31个不同cache位置；slot、pending、owner、QWORD+a8、slot9及多数后续cache保留，且该分支不立即发送。不应解释成全量重同步。
6. slot9 helper0x5330c8实际接受index0..10，但caller只传0..9；index10会覆盖broadcast[0]。broadcast helper0x5331aa无index检查，正常caller限定0..17。常量返回1的stub0x5330b2根本不追加。NEW异常输入保护若收紧这些边界必须单独记录，不能冒称原行为。

本报告的逐分支契约取代旧属性调度报告中对“slot3..6均为标量”和“helper先更新cache再追加pair”的概括；整体调度链、self/AOI与0x34编码仍沿用原证据。

## 文件导航

- [helper完整分支与正常域](helpers/REPORT.md)
- [helper机器可读契约](helpers/CONTRACT.json)，[源字节/表证据](helpers/EVIDENCE.json)，[直接调用点](helpers/DIRECT_CALLS.json)
- [helper独立复核结果](helpers/INDEPENDENT_REVIEW.md)
- [constructor、完整/局部reset及slot/pending](init/REPORT.md)
- [reset契约](init/INIT_CONTRACT.json)，[逐字段初始化存储](init/INIT_STORES.json)
- [原属性调度证据](../gs-network-property-dispatch-20261013/REPORT.md)

## 闭合边界

已闭合：本ELF内所列函数的全部本体、switch/default、正常helper失败不变性、直接调用与静态精确地址候选扫描、构造与完整/局部reset的写入集合。

未证明：全进程运行时算址的间接入口/别名写、损坏count/slot/index的安全性、业务数值范围与未知enum、所有脚本/账号/区域生命周期、并发内存可见性、发包成功/接收或ACK重试。helper不做getter去重、网络发送或回滚。本轮未触碰已完成的0x34编码与0x53326c纯核，更未接入Host/Godot或生产dev。

## 从仓库根复算

`python3 docs/gs-network-attribute-helper-closure-20261013/verify_static.py --elf /path/to/SO2GameSvrD.unpacked.elf`

验证器仅静态读取ELF与此目录证据；不执行/仿真GS，不需要SDK、账号、服务或原索引数据库。`MANIFEST.json`统一记录发布文件集、字节数和SHA256；原始大ELF与数据库均不包含在文档中。
