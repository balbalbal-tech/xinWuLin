# 用第二个玩家观察死亡与复活

本批扩展的是同地图、已实际进入彼此可见对象集合的玩家表现。由玩家A与无赖交手，玩家B观察；没有新增玩家互相攻击。

## 启动一个Host、两个客户端

沿[死亡与复活指南](../mobile-player-death/QUICKSTART.md)准备工具、原资源及合格成长角色。新增能力默认关闭，依赖链为 **RemoteLife → Revive → Retaliation → Practice**，原成长/任务/装备跨图前置保留；不要求Field或第二招。

从项目根目录先启动Host：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Server -EquipmentCrossMap -BoundedPortalLifetime -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatRetaliation -MobileCombatRevive -MobileCombatRemoteLife
```

等待服务端监听后，在另一个PowerShell窗口启动客户端A：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatRetaliation -MobileCombatRevive -MobileCombatRemoteLife
```

等A完成构建、导入并打开游戏，再在第三个PowerShell窗口启动B，复用相同构建：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -SkipClientBuild -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatRetaliation -MobileCombatRevive -MobileCombatRemoteLife
```

使用**两个不同的本地开发账号及角色**，不要同时登录同一个角色。更新源码后先关闭两个客户端，再重新构建；不要让第二个窗口与运行中的客户端争用构建目录。

也可在各端已有 `runtime/business-launcher.local.json` 的成长/练习配置中增加 `"MobileCombatRemoteLife": true`，保留所有已有路径和依赖。必须是真正布尔值。底层透传 `--mobile-combat-remote-life true`，登录/重连仍需服务器实际接受；普通BusinessLocal启动只保存该配置，不自动进入此模式。详见[启动参数](LAUNCH.md)。

## 实际观察

1. A已完成261、升到2级并实际学会罗汉拳。A、B进入同一地图8，靠近直到B确实看到A的原男侠模型。B可以只作观察者，无需在本次测试施放技能。
2. B左键点击A的真实模型，可看原选中玩家信息页。姓名、等级及已知HP来自实际对象状态。**远端HP是原比例值，不据此推算未知的绝对HP**；B左上自身HP不是A的HP。
3. A按死亡指南与活的无赖交手，必要时经原传送门返回野叟补Gas，再继续。死亡取决于实际反击与恢复，不保证一轮Gas或固定次数必死。多个目标需另外配套开启Density/Field。
4. A真正死亡时，B收到比例85及当前已知玩家171，原A模型播放death。旧选择页会因死亡或HP0清除，这是预期行为；不会把A的死亡变成B自己的死亡页。
5. A点击原Default控件 **“原地复活（练习）”**，等待自身真实85和172完成。B通过自己的实际85/172看到A恢复生命比例与原站立/idle；没有凭A按钮点击直接填血，没有新造复活动画。
6. B重新点击恢复后的A查看状态。死亡会退休旧选择凭据；复活不自动重新选中。A也不会自动继续死亡前的路线或攻击。

开启并协商成功的B在171/172前后保留同一个当前远端对象controller，更新其死亡状态；这不改变服务端玩家根、角色或存档身份。离图、退出、断线或实际83仍会退休旧对象。

## 检查未开启能力的兼容观察端

关闭B后，用同一条B命令将最后一个开关改成 **`-MobileCombatRemoteLife:$false`**；这会覆盖已保存的true，其他Revive依赖保持。此观察端不会接收不支持的远端171/172：Host发送83，之后由真实当前82重新建立显示，可能看到模型短暂重新加载。它是客户端显示对象刷新，服务端玩家根不被替换。旧选中对象必须失效，重新显示后再点模型；不自动沿用旧creation。

若启动报 `MobileCombatRemoteLife requires MobileCombatRevive=true.`，按依赖链配齐。出现真实网络/资源错误时保留完整提示，不改存档marker或补造HP。当前范围仅同图实际已知对象，不声称全服广播、完整原版AOI或玩家间战斗。

## 核验边界

Godot **61940** 自然退出0，Debug0警告/0错误，815输入与原资源后核一致。启动脚本实际配置函数168项检查通过。Host/TCP **56819** 自然退出0、Debug0警告/0错误，新能力观察端154项与兼容观察端151项合计 **305项** 检查通过：新能力观察端保持同一creation，实际接收比例85后171/172；兼容观察端实际经83→死亡82及83→存活82刷新，未收到远端life包。两类观察者自己的HP均保持100，连接持续有效。**Windows双窗口启动、鼠标选择、death/idle动作与页面视觉尚未实测**，仍需用户在原资源环境验收。
