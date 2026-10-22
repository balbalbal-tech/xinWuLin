# 第262批候选复核

1. 使用完整第261批仓库为底，应用精确候选路径清单；不以本地局部源码树替换整个远端树。未修改资源与目录必须保留原 Git 对象身份。
2. 根据项目既有说明构建 Host/Client。已记录的验收二进制身份见 evidence/production-build.json；源码 ZIP 不含 DLL/PDB。
3. 按 tests/Configuration262/Cross/README.md 运行六场隔离组合测试，按 tests/Configuration262/NormalEntry/README.md 运行真实启动入口。发布准备过程没有重新编译生产，也没有把脚本可移植性整理当作新测试通过。
4. 复核 evidence/cross-summary.json 的1323断言、normal-entry-result.json 的33断言、各真实执行命令、退出码、源码绑定与失败索引。历史177路径源快照之后仅增加 .gitattributes 字节稳定规则，生产源字节不变。
5. 对交付内容执行实际私有值扫描：从隔离测试账号文件读取待排除值，在全部候选文件中逐字节检查；仅记录数量与结果，不公开值或原文件路径。另检查绝对工作路径、凭据赋值、admission/save实体、二进制与缓存排除。

记录的历史日志中的执行路径已替换为 $SOURCE_ROOT、$CROSS_WORK、$ENTRY_WORK、$DOTNET_ROOT、$NATIVE_LUA_DIR 等标签。原始与整理后文件哈希对应见 evidence/provenance.json。源码/PDB校验和及DLL哈希没有替换。重复的六套相同源码绑定报告去重为三套，index.json逐项保留原文件SHA256。真实运行数据不随源码交付。

发布须另行批准精确文件集合；任何 main 变化都必须停止重核，禁止覆盖。备份采用第261批 commit/tree 与精确修改前字节。Git发布应保留全部未变更树项，不强推。
