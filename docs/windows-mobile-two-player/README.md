# 固定地图25：两个本地客户端

1. 先运行 `Start-MobileTwoPlayer-Server.bat`，等端口9001就绪。沿用现有 Maps/Godot 配置、native ABI 检查与资源，不启动第二台服务器。
2. 运行 `Start-MobileTwoPlayer-Client.bat`，选 **1** 完成编译/导入并出现登录界面；再运行同一 BAT，选 **2** 复用这次构建打开第二个窗口。更新代码后先关两窗，再重新选1；选2只检查已有DLL，不保证它与新源码一致。
3. 两窗分别注册/登录**两个不同账号**并创建各自角色。各自选角进入后可看见对方；第三个玩家拒绝。同账号另一角色不能占第二席，同角色再次选角是接管旧会话，不是双人。退出任一窗后另一窗应继续运行。

独立新档固定为 `runtime/saves-mobile-two-player-v1`，marker profile 为 `new-mobile-two-player-repeated-v1`。不要预建目录、修改marker、复制或迁移旧 ordinary/crossmap档；重启仍用同目录。固定25，不与 CrossMap、WalkDemo 或 fixed8 合用，旧入口默认不变。

脚本对客户端组合 `--business-world-profile mobile-decompressed-bootstrap-v1 --mobile-repeated-v1 --mobile-ordinary-creature-v1 --mobile-two-player-v1`。服务端使用对应 `--mobile-bootstrap-profile new-mobile-two-player-repeated-v1`。本 mobile UI 登录路径每窗创建自己的连接并发送手输账号，没有磁盘共享自动登录token恢复；不要在两窗输入同一个账号。

Windows x64、Godot 4.6.3 .NET、.NET SDK、x64 Python、已验证native及地图资产前提与原启动器一致。这批仅通过Linux PowerShell AST/参数分支检查，未在Windows实机运行。
