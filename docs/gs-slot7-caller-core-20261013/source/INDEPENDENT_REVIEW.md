# Slot7 契约与 oracle 独立复核

复核日期：2026-10-13 UTC。结论：**PASS，限正常稳定串行状态域的独立逻辑实现就绪；完整关系系统及 GS↔client 接线仍未闭合。** 未发现当前契约、研究模型与已核源分支之间的阻断性语义错误。

## 方法与范围

- 直接读取 `../gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`，SHA256 为 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 用 fresh `objdump -d -Mintel --insn-width=8` 重新解码全部31个捕获范围，逐条比较地址、字节、助记符、操作数及跳转目标，31/31与现有证据一致。另人工逐分支审阅 caller、lookup/find/pool、evaluator/map/erase、pair-key 和 hash，未仅依赖已有断言脚本。
- 运行两套只读 verify，并用不落盘的字面期望断言补验边界。所有 Python 运行设置 `PYTHONDONTWRITEBYTECODE=1`。没有执行或仿真原 ELF，没有SDK、production、Host、NEW32/36、上传或Git操作。本复核唯一新建文件为本报告。

## 关键分支核对

1. **Caller `0x53159a`：** owner-null、signed32 link-negative、sender-null依次短路。cache资格是完整signed32非负。左查找未命中后仍执行右查找，两者非空才调用evaluator；任一缺失或求值raw32零统一转1。非零负位模式本轮原样写cache和发送，下一轮因负cache跳过。
2. **Lookup `0x96324c`：** manager+0x28树按 `strcmp>0` 降序比较完整NUL前缀字节，真实键身份不是wire hash。mapped index为signed32；pool helper `0x9693c0` 的 `js` 和 `jle` 依次拒绝负index及index>=signed limit，合法项读8B record指针。模型的精确字节名称映射在有效唯一键/稳定树逻辑域内成立。
3. **Evaluator `0x96a358`：** null返回0；指针相等提前返回4，跳过组合键、override和清理。缺override返回左record+0x78。`0x96a71e jge` 证明key按signed32选max/min，之后只有32位左移16和加法，没有16位mask。补充字面断言 `(0x10000,0x10001)→0x20000`、`(0xffffffff,2)→0x1ffff`、`(0x80000000,0x7fffffff)→0x7fff0000` 全通过。
4. **Expiry与erase：** `0x96a41c/423` 的expiry=0分支不读clock；非零分支 `cmp rdx,rax` 后 `jle` 明确是signed64，expiry==clock已到期。`0x96a477` erase先于 `0x96a483` 左fallback读取；erase链确实rebalance/free/decrement-node-count。caller稍后才比较cache，所以到期删除即使没有packet仍保留。补验六组signed64边界及同指针保留到期override全通过。
5. **Hash `0xf566e9`：** `movsx`把输入字节解释为signed8，乘一基位置后32位环绕；`setae`使用unsigned比较0x8000000b决定单次减法，随后32位乘-17，最终xor0x12345678。扫描第一NUL，空名返回0x12345678。这里的signed字节与strcmp的字节比较语义不能混淆。
6. **13B与发送：** `0x5316f4`先写cache；栈包在 `0x5316fa/712/72d/742` 分别写1B opcode 0x88、4B LE左hash、4B LE右hash、4B LE重读cache。之后按sender→owner→link重读。`0x531772 call rax`正常返回后直接进入iterator递增；没有检查返回值、回滚、重试或五包限额。补验返回0后继续第二entry且下一epoch不重发通过；最终语料还含连续7包返回0场景。

## 最终核验结果

- `verify_static.py`：PASS，31范围、3,833源字节、1,197指令、59见证、100调用点、9个旧来源文件。
- `oracle/verify_oracle.py`：PASS，**219场景、401 epochs、1,280 hash向量、121 pair-key向量、1,620参考检查**。
- expected压缩SHA256：`b77aa0b50d1414913be1223d2b13b31d2718d2238d432cf9eb3244e8ee6df834`。
- expected展开SHA256：`9c5d6f93e0a7d248a1e05899d87c1e695e17901b5b9635a871ced6c4ebb9f93b`。
- 独立补验：三组pair位模式、同指针绕过匹配到期override、三种null evaluator输入、六组signed64 expiry/clock边界、多entry sender返回0与后续epoch均PASS。
- 核对最终新增三场景：同identity保留过期override；sender连续7次正常返回0仍7包；字节名01f0与0301虽hash同为0x92345584仍映射为两个不同record。

## 审查发现及处理

- 曾发现verifier用zip遍历而未检查场景数量，未来可能静默遗漏尾部。已立即反馈；作者已加入scenarios/expected/manifest三方计数、向量计数及各自ID唯一性断言。本次重读并重跑最终版本确认修复。
- 曾发现同指针场景未带冲突override，无法直接回归“同指针绕过到期删除”；最终加入匹配到期override场景并通过。evaluator直接null分支也已补验。
- 补验初次计数硬编码216时恰逢作者扩到219，旧计数断言失败；以最终219版重跑全部通过。该失败不是源语义或模型错误。

## 不能扩大之结论

这是静态衍生逻辑oracle与独立源分支审查，不是原GS动态差分。仍不证明record字段全部生产者、pool/名称/订阅生命周期、override写入者、clock单位与维护、真实sender安装/网络送达、名称编码或GS↔client身份转换。无效指针、损坏结构、并发重入及异常退出在正常域外。现有证据足够启动隔离核心实作与测试，不能宣布完整关系系统、Host集成或客户端端到端恢复完成。
