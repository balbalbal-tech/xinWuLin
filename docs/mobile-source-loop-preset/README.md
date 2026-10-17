# SourceLoop 独立菜单预设

使用现有 `Start-MobileTest-Server.bat` 与 `Start-MobileTest-Client.bat`，两端明确选第10项 `SourceLoop`。首次推荐仍为第8项 JiayeTiming，旧九项save和helper不改。菜单的服务器上次选择记录仍不代表正在运行实例。

新 helper 直接调用当前 `Get-MobileJiayeTimingCombatPreset`，继承其真实23个开关，不人工拼能力清单。仅服务端参数追加 `--mobile-source-loop true`，客户端无新cap，也不接收该服务器专用flag。

新save为 `runtime/saves-mobile-source-loop-jiaye-combat-20261017-v1`；不迁移旧档。只复用 Maps、NativeLibrary、Godot 三资源路径。包含罗汉/迦叶/伏虎原阶段表现、韦陀、铁枪与竹木弓供给；不含 WeaponInstance、大须弥、文殊或 BasicAttack。

SourceLoop 是独立服务器调度方式，初始原rate18、NEW .NET wall/process CPU观测，沿已验证bounded source gate/accepted core tail。技能伤害与导弹代码不因此入口改变，不能称完整nativeGS时钟等价。新profile待服务器SourceLoop批正式发表后才发布。

实际首次 PowerShell 参数/配置/准备检查48项、菜单与helper检查70项，均自然退出0。证据包括两端相同真实23cap、新save、仅服务器附加source-loop、客户端无新cap、旧Jiaye/其余旧项与默认推荐保留、严格选择记录和三资源路径。进程分派使用no-game double；未启动SDK或游戏，不声称Windows双击或游戏画面验收。
