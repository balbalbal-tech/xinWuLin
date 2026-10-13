# 独立候选复核：PASS

这是原独立 source/oracle 冻结后的追加审查。原 `MANIFEST.json` 和其28项文件完全未改；本目录不属于先前 source oracle 生成输入。没有修改候选生产文件、重算另一套 expected 或运行 SDK/候选程序。复核直接读取最终真实执行产物、原冻结 expected、源码、编译收据和 PE。

## 已确认

1. 直接与本作者原始 `source.expected.jsonl.gz` 比较最终 `source.actual.jsonl.gz`，133行完全相同；1514次 raw read、35次 direct、13次 whole AOI。没有采信 comparator 的 PASS 代替独立比较。
2. 审查 actual recorder：只接收 raw bytes/read-tape input；拒绝 expected 属性；逐实际 memory callback 和实际 sender/AOI callback 才记录事件，每次从当前唯一 `byte[] Checker` 读取完整448B；没有从 expected 拼接 source read、cache结果、packet 或 callback。error/fault与变化patch均是明确测试输入，不属于稳定原语义。
3. 生产外层两次直接span owner load、signed link与poolcount、negative index前GOT/pool读取、index0、同NPC身份、globalFunction GOT+2950、rawID-before-pair、encode-before-self、三flag/两wholeOwner、first178零门、sender先捕获、secondowner无空/负link门，逐项对照原asm。
4. builder调用实际 `Recovered_S2C34Encoder`，slot9调用实际 `Recovered_Slot9AttributeCaller`，tick8/9调用实际既有 `Recovered_CheckerDrain`。只有原empty8是空body；没有假造其它slot。packet raw32 ID、重复pairs、原序保持，wholeAOI保留command/NPC/100身份与可变buffer。adapter没有checker写、count clear或shadow cache/copyback。
5. 审查全部16条最终 offline Roslyn 编译命令，逐件核实所有source/reference/output/responsefile hash；163个framework ref及SDK/compiler冻结身份相同。checked、nullable、warnings-as-errors、deterministic等实际开关吻合，未发现analyzer/预处理条件绕过或另一份生产源。
6. 独立只读PE/CLI解析器读取真正 TypeDef/TypeRef/AssemblyRef、23个MethodDef和IL call token。`IRecovered_CheckerRawMemory`只定义于 `GsFoundation.InplaceAttributeCallers`；routing中的同名TypeRef真正解析至该AssemblyRef，无source-link复制interface。对实际method body逐个与另一个已存在独立PE parser的原始IL hash交叉核对。
7. PE中构包和路由调用顺序的直接锚点：builder IL `0x067 Read32(rawID)` → `0x0af/0x0d3 ReadUInt16LittleEndian` → `0x0f4 Recovered_EncodePending`；AOI边界在`0x117`；self flag在`0x124`、first resolver在`0x133`、sender两Read64在`0x163/0x17d`、second resolver在`0x18b`、link Read32在`0x1a5`、direct边界在`0x1bf`。完整原始IL身份与解析call清单见 `ROUTING_PE_METADATA.json`。
8. 18个语义mutant确实编译成功，分别由命名sourcecase差分或精确tape顺序拒绝杀死，不把编译失败算kill。缺失、破损、空、重复四种fixture全部fail-closed。生产源未改，最终DLL恢复hash与最初baseline相同；随后再次完成全部suite，最新最终compile/identity/actual相互一致。
9. 既有6项suite记录均为PASS：AttributePackets 1,179,894断言；Indexed 76,559,389；CacheReset 17,588,317；Drain697例；Slot0 1093冻例/1115调用/57587读；Slot9 3329例。新增guard/桥17项通过。该项是最终构建者已实际运行产物的只读审查，没有宣称审查者又跑了一遍SDK。

## 精确最终身份

- Production source：`b5d8ac5ed6e31c61e9dead60d0c21a8189b8c0c7f89b69a0548dc023fb732535`
- Routing DLL：`a790bf3b3369a39967d3a33872628bd40207adf192024fac29048066485bbba1`
- Routing MVID：`97240830-b4e3-4bc7-9b92-e6885b201291`
- Final compile receipt：`b20169157eabc542e5622c1191636737e9d4bb1de6cc2a68757397b9ed5428e4`
- Original expected gzip：`4942f20d683bb460d9ec21fd29572105a37a84c887d622c9098f83315d609a91`
- Final actual gzip：`05295c113df63cd0d091dfde675463f428a168f0ed88ca5504e7d1a993ea578c`
- Frozen source manifest：`3bcb7a469f8bffbc7100ed7b90aa54816a10da9cbf10b27bad1d0e45b7eb69a6`

## 范围和结论

**隔离routing adapter候选没有发现阻断问题。** 本轮已证raw source adapter、真实encoder/slot9、空8与9有限drain组合及受控同步发送边界。标准csproj/MSBuild构建未验证，实际路线为固定net8引用的offline Roslyn；全部十槽与持久relation binding的最终组合尚待后续真正执行。wholeAOI和最终sender仍是外部边界，没有恢复实际收件人、网络、modifier binding或客户端翻译。

复验：`PYTHONDONTWRITEBYTECODE=1 python gs-checker-routing-readiness-20261013/review/verify_candidate.py`。
