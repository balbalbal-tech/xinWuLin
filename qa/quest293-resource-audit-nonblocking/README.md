# 293 资源来源审计不再成为固定字节准入门禁

先前 `Quest293SourceCatalog` 的有界读取已允许换行等非语义变化，但 293 新运行链在启动和事务入口调用 `RequireFixedSource`，再次要求每份文件等于历史 SHA，违背资源/config 不做固定长度或 hash 运行门禁的要求。

本批三个生产文件只把这条门改为 `RequireLoadedSource`：确认所需六文件已读取，实际摘要继续用于审计，不再比较历史摘要来拒绝资源。两处真实调用一起改名。读取/解析、2 MiB 预算、所需任务行语义保持；协议、权限、角色出生配对、历史版本身份、回执指纹、存档/CAS 完整性均未变。

## 新验证的准确范围

2026-11-14 22:40:00 UTC 的局部编译与纯检查实际通过，181 输入未变。检查使用完整真实 Catalog 和 ResourceAssetBytes，以及从改前/改后 Validation 源精确提取的门方法，不构造成功的外部假桩。原字节旧/新都接受；改换行或添加无关 Lua 注释后，旧门拒绝、新门接受，历史 SourceDigest 稳定且 ActualFileDigests 如实改变。所需任务行错误、缺文件和超预算仍拒绝。详情见 `VERIFICATION.json`。

`Checks.cs` 保存这次实际运行的检查源码和前后门方法；仅为并置比较将方法名改为 Old/New。它需与当前仓库的 `server-business/Online/Quest293Planning/Quest293SourceCatalog.cs`、`server-business/Online/ResourceAssetBytes.cs` 同编为隔离 net8.0 检查程序，两个参数分别是原始六文件根目录和临时复制目录。它只读写临时资源并运行纯检查，不启动服务、Store、Lua 或游戏。

本批尚未完成完整 Online 类型图编译、真实服务器、用户存档或原生验收。所需表行仍按既有行位置校验，不宣称支持任意行重排；这不影响本批取消固定字节门禁的目的。后续共享整合编译单独记录，不以局部通过替代。
