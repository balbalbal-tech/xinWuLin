# GS checker cadence：独立静态证据包

2026-10-13。这是既有 cadence/readiness 成果的小型文档封包，不是新的生产实现或新的逆向方向。未运行 GS、未 CPU 仿真、未使用 SDK、未改 production/Host/NEW32/36，未执行 Git 或 Library 操作。

## 保留的关键结论

- 原时钟目标默认 18，但可由 0x4b137a 调整；gate 使用 32 位环绕算术后的 signed32 判断。每次接受只推进一帧，没有内部 while 追赶。
- 单次正常、非重入 Player visit 内 checker 最多一次；动态 Region 迁移可能让同一玩家在同一 core frame 再获一次访问，也可能错过访问。没有借用 NPC stamp 做 player 去重。
- player+0x8731c 到门时只有 1→0 才写 link=-1 并跳过；>1 减一后继续，<=0 保持并继续。
- Ready 提供原链 membership；checker 自己仍复查负 link/NPC 空。合格推进十次才是一轮，不是固定 100ms 定时器。slot7 expiry 的独立时钟单位仍未闭合。
- SOURCE_CASE_MATRIX.json 的 26 项全部 NOT_RUN。任何静态审计 PASS 均不表示这些场景已在生产、原 GS 或 CPU 仿真中运行。

## 内容与来源

REPORT.md 和 CONTRACT.json 是完整语义边界；asm/ 只含 cadence 调用链、资格、时钟、初始化/Ready/迁移所需的 42 份小窗口或小函数。EVIDENCE_INDEX.json 给原路径、原文件 SHA 和机器字节范围；INSTRUCTION_REFERENCES.json 给关键门与迁移路径的准确指令字节引用。反汇编仅合并行续字节、去除旧 symbol 注释与历史文件头，未改机器字节。

DEPENDENCIES.json、SOURCE_CHAIN_HASHES.json、HISTORICAL_MANIFEST.json 和 STATIC_VERIFICATION.json 保留历史索引/结果，历史路径只作来源标签。SOURCE_HASH_RECHECK.json 记录本次重新读取、核字节和全 ELF 扫描的结果。comparison/ 的三个小源段仅用于说明旧 managed 重建与原 GS 的边界差异，不可构建，也不是本轮代码改动；对应精确 Git commit 未核。

原 GS 身份：balbalbal-tech/gs，commit 5988037fa7f800370581c30c23d3b12a37655a9c，SO2GameSvrD blob dc8bf07d56e203fba4999f2c08d2f87ad8c903cc。独立核验过的解包 ELF SHA256 为 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。仓库/packed blob 归属引自既有 source-identity 文档，本轮没有远端 Git 查询或重新解包，详见 PROVENANCE.json。

本包不携带原 ELF、压缩原二进制、architecture.sqlite、整 objdump 或大索引。重建仓库 checkout 不会凭空提供历史 workspace 或这个 ELF。

## 重现

从任意当前目录执行（将前缀换成实际包路径）：

    python3 docs/gs-checker-cadence-20261013/verify.py

仅需 Python 3 标准库。默认只读验证完整文件白名单/SHA、包内机器字节摘要、Player 930 条指令的正常返回局部 CFG、已列出的直接 call 编码及完整链、26 项 NOT_RUN。没有 ELF 时会明确输出未重跑全 ELF 扫描，不能凭一个 callsite 或片段证明没有其他入口。

若另已合法取得匹配的解包 ELF，可执行：

    python3 docs/gs-checker-cadence-20261013/verify.py --elf /absolute/path/SO2GameSvrD.unpacked.elf --scan

先核整体 SHA，再核 DEPENDENCIES 中全部 64 份历史 asm 对应的机器字节范围（26,090 bytes，含重叠），流式重做 3,888,026 条 objdump 指令的直接入口/内部入口、PT_LOAD 绝对 LE32/LE64 地址及 RELA 匹配扫描。函数边界使用 GLOBAL_CALL_REFERENCES.json 冻结的小表，不依赖历史大 SQLite，不声称重新恢复函数边界。需要 GNU objdump；本次用 Binutils 2.44、Python 3.12.14。不会执行输入二进制，也不会落盘整 objdump。

拥有原历史证据目录时，可加：

    --source-root /absolute/path/original-evidence-workspace

这会核 76 项历史文件 hash、15 项原 manifest 文件、原 manifest 本身、9 项 source-chain 范围及三份 managed 源段。该模式的历史文件是额外输入；普通 repo checkout 不应被宣称具备它们。所有工具只向 stdout/stderr 输出，不修改包、历史来源或 production。要存日志，请重定向至包目录之外，避免改变包内白名单。

FILE_MANIFEST.json 列所有其他包内文件，因自引用而不包含自身 SHA；外层交付 MANIFEST.json 列完整 overlay（含 FILE_MANIFEST.json）。这些 hash 是完整性校验，不是来源签名。全动态间接调用、运行时频率/送达保证、全部回调/动态链生产者以及真实联机验证仍不在本包证明范围内。
