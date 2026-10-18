# 双人罗汉同步独立入口（本地候选）

稳定 Start-MobileTest-Server.bat 与 Start-MobileTest-Client.bat 增第14项 RemoteCombat。旧13项、独立存档与首次默认 JiayeTiming 保留；不新增 BAT。

- 开一个服务端，选择14；两客户端也选14。用两个不同账号和角色，现有容量仍为两人、每端一位已知远端。
- 首客户端选1，等待实际构建、资源导入成功并进入游戏；第二次打开相同客户端 BAT 后选2复用。若 DLL、导入目录或构建锁文件不存在，明确停止并提示先启动首客户端；空导入目录也拒绝。既有共享读锁仍检查运行中构建。产物存在不代表与最新源码一致，更新源码后先关闭两客户端再选1重建。
- 施法者用男1011，按原261任务完成、获得等级2并明确学35；施法者也可点击野叟的一键人物准备，本六能力只计划261→真实2级→35。观察者可以保持1级且未学35，不必点击准备。当前六能力没有HP/MP药和枪弓补给，补给入口按能力隐藏，后台空计划也拒发。通过地图25门户到同一地图8实例，需已知道当前施法者与目标，再测试罗汉35同步。
- 固定六能力：ManualLevelUp、Starter261、Practice、Density、LuohanTiming、RemoteCombatPreview。两端使用EquipmentCrossMap通路；BoundedPortalLifetime仅服务端。无其他高级技能、复活、武器实例或SourceLoop。
- 独立存档 runtime/saves-mobile-remote-luohan-preview-20261017-v1。只复用既有 Maps/NativeLibrary/Godot 三资源路径；忽略共享功能JSON和旧SaveDirectory，不迁移旧存档。

## 验证边界

本批只实际执行生产 PowerShell AST/参数准备与菜单无游戏分派检查。首次实际 preset60 与 menu97 均自然 exit0。候选生产/检查代码零修，13个旧 helper 与两稳定BAT逐字节保留。检查使用临时产物存在性文件和无游戏 launcher double，未启动真实Godot。不启动 SDK 或GUI。
Remote29先前首Host/Networking0/0、真实双client TCP73、client44/Godot0/0，是已学习施法者与未学35观察者的异构能力实测。本新菜单给两客户端同六能力，未另跑同六能力TCP或Windows双窗口，不把旧73冒称新入口实际运行。Density保留原TCP三目标条件。

外部发表仍暂停，本地恢复包不能替代正式已发布版本。
