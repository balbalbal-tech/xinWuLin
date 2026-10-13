# 完整slot5隔离实现交接

- 源caller已闭合，18项全做，不得跳过owner第4项或常量stub。
- 严格使用CONTRACT.json和原bytes复核；17项source先读且单读，owner项cache先读、判异二读。
- NPC/owner没有null guard。NEW如果加保护须与源正常域契约和诊断分开。
- owner NEW读取端口只是原owner内存load的托管表示，不是nativecallback，不证明Host身份或GS↔Unity翻译已接。
- selector44 DWORD cache +单low16 pair；selector47 DWORD cache +46high/47low双pair，count3拒绝。
- 保留16项signed16窄cache的非规范raw32重复行为。
- full reset18项，partial reset0项。
- 以ORACLE_DESIGN.md/ORACLE_SCENARIOS.json建立独立oracle，验证全bytes与读/写trace；当前仅静态PASS，未运行production测试。
- 冻结NEW32/36保持不动；本目录不授权production接线、SDK操作、Git/Library上传。

复核：python3 gs-slot5-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream
