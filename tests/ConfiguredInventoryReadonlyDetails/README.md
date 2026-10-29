# 原背包只读物品详情开发回归

玩家继续默认 server.bat/client.bat，不加启动模式。实际测试以受控且通过 Complete 的库存快照进入原背包，真实行按钮打开原 ItemTips，原背景返回，真实 Main 输入方法执行两次 ESC（先返回背包，再关闭）。测试仅替代 Main 启动/进程 tick，不发网络；不把受控非空库存说成服务端授予。

.NET8/Godot4.6.3 Mono，app引用相邻inputs四个同次完整Client/Shared/MobileWorldProtocol/MobileAttributeProtocol DLL。复制原背包和LegacyItemTips资源、所用源PNG及字体（含CAFETA107及simhei）至app/assets；空fixture editor import在先，复制源资产在后，不需ctex。预先从PE冻结 INVENTORY_DETAILS_CLIENT_MVID/SHARED_MVID，INVENTORY_DETAILS_OUTPUT为私有输出目录，不从正在加载程序集自学预期。私有HOME/双锁，256MiB180s、1GiB起始512MiB储备、2GiB每PID3GiB全组，终态清所有自有组。项目及15检查源码与实际执行逐字相同，不提交DLL、存档、token、日志或私有绝对路径runner。
