# 开发回归：复活结果未知时原按钮重连

玩家仍仅使用默认 server.bat/client.bat，无新增测试启动模式。这是开发者原UI回归源码：原11项加必要3项=14，实际原按钮PushInput、真实Pending=true/Unconfirmed=true、旧transport/window回调拒绝、只回调重连并退休窗口，不再发Revive或本地回血。受控display/callback，不把它说成实际Main网络超时重连。

.NET8/Godot4.6.3 Mono；app通过相邻inputs引用同一次完整Client/Shared/MobileWorldProtocol/MobileAttributeProtocol四DLL。复制当前原HUD/Relife资源和实际字体到app/assets，仅在空fixture阶段editor导入，源资产复制后不可再import；不需ctex。运行包装须私有HOME、双锁、256MiB/180s、1GiB起始/512MiB储备、每PID2GiB/全组3GiB，结束清所有自有进程组。ORDINARY_LIFE_UI_OUTPUT为私有输出目录，ORDINARY_LIFE_UI_CLIENT_MVID/SHARED_MVID是预先从所验PE取得的ModuleId，不从当前加载程序集自学。项目/源码与实际执行逐字相同；不附私有绝对路径包装、DLL/存档/token/log。
