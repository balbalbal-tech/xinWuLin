# 独立只读复核结果

结论：PASS；未发现selector、cache宽度/顺序、容量或正常失败不变性实质错误。复核者独立 fresh objdump 17段并与已存asm全文对比一致；只读verifier通过17范围/12,526字节/277表项/59有效case/201见证/77调用点。

59 case为7/8/8/9/18/9，12个双pair、47个单pair。重点复核0x531ff6/0x0f的signext32→cache64、双pair先高pair/count再cache的顺序、0x532b2e/0x47和0x532e00/0x1c/0x60的精确type次序、0x5330c8 helper<=10/caller<10、0x5331aa无index检查且cache在table read之前、0x5330b2恒成功stub，均与原指令一致。

提出的一项措辞问题已修正：count5拒绝规则明确限于append helpers，排除0x5330b2恒成功stub。修正后重新生成证据hash并只读核验通过，未改变任何恢复算法。

限制：这是静态语义和字节证据审查，不是执行GS、二进制仿真或网络互通测试。负count、异常broadcast index、并发/外部改写与内存故障不在正常失败不变性保证内。
