# 场景人物列表：正常移动后的已确认位置同步

普通移动 Tick 发布 Movement/Growth/World，并不必然发布角色 State；因此缓存角色的位置修订可能落后于已接受的 World/Movement，原精确相等门会使场景人物入口继续隐藏。

本次仅允许缓存角色的位置修订落后，仍拒绝其领先；Saved World.Self 与 Movement 的修订、位置、会话和地图必须精确对应。同角色/代、正生命值、Ready、忙碌及原 Approach 准入保持。点击仍现场复核人物与位置后复用既有前往并交谈流程；不新增查询或移动权限。

验证：两次独立限定源码审通过。联合 Client 类型编译于 2026-11-15 19:36:34.519309 UTC 开始，耗时 66.651306 秒，csc 退出 0，1891 输入 pins 稳定，remaining=[]，stderr 为空；仅 12 条既有 CS9258 info，无 warning/error。图 INPUTS SHA256：f211ba475bc32ec199c293bf1d7ed532d38d88def394b7afab79bfb831bf54e9。输出 DLL SHA256：2aab509e4fa5d76ac0ac567896f2d8b2c8d993c626104a0d8a5d912dfb9a7f12，未执行。联合图还含独立早期调息候选，本包不包含那些源码。

未进行 Godot 原生操作、真实走停/交谈、网络或用户文件 IO 验收；这是源码可证的正常 Tick 链缺口，不声称已原生复现，也不声称所有移动路径都不会发布 State。
