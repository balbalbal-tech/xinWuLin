# slot4 研究交接

状态：完整九项源契约可供隔离实现。未改production，未占SDK，未上传，未运行/仿真原GS。Host与NEW32/36未接。

先读 REPORT.md；机器契约在 CONTRACT.json；冻结原字节与全部反汇编在 EVIDENCE.json / asm；独立审阅在 INDEPENDENT_REVIEW.md。

最不能照搬的四处：

- NPC无null guard，owner解析有副作用式读取轨迹但owner结果从不使用
- 九个signed WORD cache，非符号规范raw32稳定重发
- 第6项9e→9d，32位SHL8+ADD，无mask/OR；判异后整组重读
- partial reset只清前8项，保留最后+104，不能照抄“该slot所有cache都清零”

helper5329b2已闭合，可直接复用相应scalar helper分支；count0..4单pair成功，count5失败。caller不提前查容量，失败前已完成第二组getter。

ORACLE_DESIGN.md / oracle/SOURCE_SCENARIOS.json：215项设计输入，尚不是可执行的完整caller oracle。ARITHMETIC_GOLDENS.json的12个算术结果已独立数学复算；不可将其PASS宣传为production调用链验证。候选实现落地时需建独立trace oracle并断言完整checker前后字节。

复算：

python3 gs-slot4-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream

python3 gs-slot4-readiness-20261013/verify_arithmetic.py
