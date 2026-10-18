# 第17项：罗汉自身施法结束包验证

此独立入口用于施法者自身GS35的197结束包，单客户端专项足够。它不新增后端或客户端行为；原0/166/300ms表现与NEW400/900ms伤害时序保持。197只结束已接受的对应35根；实际176负责伤害，后续2435负责状态与就绪。Host终态发布197仍为NEW有限适配，并非原生GS中断调度完整还原。

## 启动

1. 打开既有 `Start-MobileTest-Server.bat`，选择17 / LuohanStop，等待 `listening 127.0.0.1:9001`。
2. 打开既有 `Start-MobileTest-Client.bat`，选择同一项。本项没有第二客户端构建/复用菜单。
3. 使用独立新角色完成261，用所得经验升2级，实际学习35；前往图8，在现有三只练习目标上施放罗汉拳。学习与施法仍遵循服务端状态，不自动授权技能。

## 固定边界

`MobileLuohanStopCombatPreset.ps1` 的两端固定六cap：

- MobileManualLevelUp
- MobileStarter261
- MobileCombatPractice
- MobileCombatDensity
- MobileCombatLuohanTiming
- MobileCombatLuohanStop

两端 `EquipmentCrossMap=true`，仅服务端 `BoundedPortalLifetime=true`。独立新save为 `runtime/saves-mobile-luohan-stop-20261017-v1`。无Remote、其他技能、药品/枪弓补给、SourceLoop或普攻能力。两端不能混合其他预设或覆写固定能力；共享JSON仅复用Maps、NativeLibrary、Godot三项路径，忽略其中的能力与SaveDirectory。

原16项helper、能力、存档与两BAT保持；首次默认仍JiayeTiming。第14–16项仍使用既有首客户端构建、第二客户端复用及产物检查。菜单只追加17并显示短分组导览，不重排编号。

## 验证边界

本批仅运行轻PowerShell，抽取实际生产函数/参数准备；分派使用无游戏launcher double。覆盖新六cap两端true、独立save、固定能力拒覆盖、原16预设精确输出/存档及helper字节、默认/编号/实际分派、旧14–16构建复用与两BAT字节。

未启动SDK、Host、native或游戏，未创建游戏存档，未做Windows BAT双击或GUI验收。197真实TCP与客户端consumer/Godot属于独立验证；相关边界见 `../mobile-luohan-stop/HOST.md` 和 `../mobile-luohan-stop/CLIENT.md`。

实际轻PowerShell结果：新预设参数准备及旧16项精确基线对照230项、菜单/helper/实际分派131项，均自然退出0。首次pwsh进程在加载脚本前因默认缓存目录只读而退出134；保留原日志后，仅将HOME/XDG缓存配置到可写的独立目录，脚本首次实际执行即通过，未作生产或测试源码修复。
