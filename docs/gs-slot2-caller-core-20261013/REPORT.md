# 原GS slot2 caller 0x52ff94 隔离核心

## 范围

完整实现八项 caller；复用已经发布的 `Recovered_ScalarPairAttributeHelpers.Recovered_Append532334`，未复制 helper 的 selector 分派、容量逻辑、cache 或 pair 写入逻辑。原GS没有执行或指令仿真。没有 Host、NEW32/36、网络发送、scheduler、slot推进、reset、drain、NPC/owner真实对象身份接线，也没有 Git 或 Library 上传。

生产入口是 `Recovered_Slot2AttributeCaller.Recovered_Run`，返回 `void`。原函数最后 helper 的 test/sete 后无条件进入出口，残留寄存器不构成稳定布尔返回契约。

## 已恢复的顺序与语义

- NPC为null时先返回，不读取source或checker，不验证/修改托管storage。
- 外层读取NPC flags +0x138并掩码0x200。为玩家时执行完整owner resolver，其中独立第二次读取flags；不能合并两次读取。
- 第二次(rawFlags & 0x200)非零后依次读取owner index32、GOT中global address、global+0x12a9e0的pool pointer，再做index负数判断。非负index才读signed pool count；index<count才读array base和64位entry。index0合法，null entry合法。解析结果未使用，仍保留整个条件读取链。
- 八项属性固定为 `01,0e,10,11,1f,1e,21,20`。每项先读取相应DWORD cache，再调用属性getter做完整32位比较。
- 判异后再次调用同一getter，将第二个raw32值直接交给原helper；即使第二值回到旧cache，也不重新比较或取消追加。
- cache依次为原checker +c4/c8/cc/d0/d4/d8/dc/e0，selector依次11/15/18/19/25/27/29/2b。所有cache保留完整DWORD，包括只发低16位wire的18/19。
- 不提前按容量过滤，不快照所有字段。前七项helper返回0时立即结束，保留先前成功前缀；第八项忽略helper返回值后结束。count5时相等字段仍读取，第一次差异仍二读后才由helper拒绝。
- 本模块没有持久化游标。再次调用从第一项开始；外部count-only drain只属于测试输入环境，不由生产caller代做。

## NEW托管边界

生产storage端口与原ScalarPair helper完全相容：Span<byte>为精确0xa4字节的 `[+0xa8,+0x14c)` cache窗口；Span<Pair>为精确五个type16/value16槽；ref int count仅表示native signed BYTE的正常0..5范围。形状、count范围，以及cache/pairs/count三对重叠的NEW防护，在非null NPC时先于source读取/修改执行。原版坏指针、负count和别名行为不据此宣称已恢复。

两个公开接口是NEW托管读端口：NPC的flag/index/getter，及owner memory的global/pool/count/array/entry。它们映射原生内存load及getter读，原GS并没有这些托管callbacks。64位地址只是由接线方提供的opaque identity，本模块不解引用，不验证真实Host指针，也不推断其业务身份。细粒度端口为了可审计的读顺序，不表示预绑定稳定pool或较粗resolver端口的其它隔离模块因此不正确。

owner-memory端口只有第二次(rawFlags & 0x200)非零且已读取index时才必须存在；缺失会抛NEW ArgumentNullException，包括负index，因为原版先读pool pointer。正常运行要求稳定对象身份、初始化的可读存储与串行非重入访问。测试的getter内cache mutation单独标注为时序反证，不能外推为并发安全。

无测试observer回调；生产代码只调用所需读端口和原helper。实际测试trace只记录这些真实端口调用与当时实际storage。没有制造cache-read、compare、helper、append、exit等“actual内部标签”。

## 独立证据与测试

`source/` 保留研究方在读取本候选production之前冻结的完整源证据、输入、Python独立oracle、fixture和freeze manifest。完整原始冻结材料保持原文件bytes。正式fixture仅在 `source/oracle/source_scenarios.json` 和 `linked_scenarios.json` 各保存一份，测试项目用内容链接读取，未在tests目录复制同一份expected。

- 223条独立source scenarios：所有0..5容量、八项各自差异、32位极值/高位变化、二读回旧cache、完整八项顺序、严格双pair spare边界、prefix失败、两次flag变化、signed pool边界、null NPC和cache先读反证。
- 16条双调用linked scenarios：首轮使用真实storage，外部仅令count=0，再使用同一实际cache和全部五个physical pairs运行二轮。八个full-DWORD-cache复访与八个capacity retry均与独立期望逐次核对。
- 19项NEW storage/null/alias边界独立测试，不纳入“原版异常域一致”统计。
- 14个编译成功的语义变体均被actual测试拒绝；两份fixture各自缺失/为空的4项防空跑检查均拒绝；恢复production原文件后3709项caller断言再次PASS。
- 原helper与AttributePackets回归使用原文件原测试，身份摘要见 `REUSE_IDENTITY.json`；测试时只复制到候选verification-tree，不修改原发布代码。

完整fixture拥有原checker的448字节模板。由于生产API只暴露cache/pairs/count，实际trace从真实可变storage回填这三个区域，其余不暴露字节保持该case输入原样；这不冒称候选具有完整native checker对象。

独立最终审查见 `review/REPORT.md`：未见阻塞，重新对照冻结oracle核实2381个实际port事件和全部最终状态，并确认source、consumer、依赖和恢复后身份。

源静态核验、构建/离线资产、运行和负向变体结果见 `results/`。每条actual read的状态摘要可对照canonical fixture复核；完整实际轨迹由测试运行输出生成，摘要同时记录其完整SHA256和字节数。results/reproduction保存本次实际使用的workspace-oriented命令脚本；它们是执行证据，移至其它workspace需调整候选与现有SDK路径。所有SDK命令使用已安装8.0.425、独占flock及进程检查、空package sources、零package离线BCL，未下载或安装。

## 复核方式

将overlay应用于含已发布ScalarPairAttributeHelpers与AttributePackets模块的树，使用net8 SDK构建/运行 `tests/GsSlot2AttributeCaller/GsSlot2AttributeCaller.csproj`。需要离线时使用 `<packageSources><clear /></packageSources>`；不需要外部package。

源字节复算：`python3 source/verify_static.py --elf <原始已解包ELF路径>`。脚本核对完整SHA256、6个完整函数范围、2358字节、26处直接call、完整helper跳转表和两个GOT重定位。它只检查静态字节及所列控制流锚点，完整语义解释由独立人工源码审核支持，不声称自动证明全部语义。

独立oracle复核按 `source/oracle/FORMAT.md` 与冻结manifest进行；勿在正式材料原地重建覆盖证据。Host和真实网络联通仍是后续独立工作。
