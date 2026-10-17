# 1级空手普通攻击独立预设

使用现有两个稳定入口 `Start-MobileTest-Server.bat` 和 `Start-MobileTest-Client.bat`，两端都选择第11项 **BasicAttack**。先等待服务端 `listening 127.0.0.1:9001`，再开客户端。默认首次推荐仍为 JiayeTiming；服务器上次选择记录不代表正在运行的实例。

独立新存档：`runtime/saves-mobile-basic-attack-unarmed-20261017-v1`。复用 Maps、NativeLibrary、Godot 三个路径，忽略共享JSON的旧save及能力开关，不迁移或合并旧存档。

## 精确能力

与已通过真实TCP65的L1链相同：EquipmentCrossMap通道，服务端BoundedPortalLifetime，以及配对5项 `MobileManualLevelUp`、`MobileStarter261`、`MobileCombatPractice`、`MobileCombatDensity`、`MobileCombatBasicAttack`。

ManualLevelUp/Starter261/Practice是现有协商通道的父能力，不意味着要完成261、升到2级或学习罗汉35。Density只开放现有图8三只无赖目标。没有Field29、移动追击、双药、额外技能、WeaponInstance、EquipmentCombat或SourceLoop开关；不是旧野外完整组合。

## 最短步骤

1. 注册/登录，在本独立存档创建男1011角色，1级即可。无需接交任务261、升级或拜师学35。
2. 保持真实装备武器槽为空。背包里的旧武器无需删除；如果已经装备，按I或F4打开背包卸下，等待服务器确认。
3. 从地图25走到原“泉州-泉州府西”传送点附近 `(30.77,79.62)`，沿现有抵达传送进入地图8。
4. 靠近无赖，例如 `(34.10,52.30)` 附近的28732，停稳。第一次点击只选中，第二次点击同一当前目标提交一次普通攻击。移动会取消未完成的一次攻击；收到服务器重新可用状态后才能再明确点击。
5. 伤害与资源看服务器实际回包。客户端不自动靠近、不循环连击；持武器、未知装备、已死亡或替换后的目标不能借用空手攻击。

服务端使用原GS root1/X100，客户端使用原mobile11001表现，这一跨版本映射及最少1067ms动作占用是NEW有限适配。GS源碰撞可早于mobile667ms的195；193启动动作、194播放原声、195不重复动作。原完整自动攻击循环没有恢复。

## 验证

本批实际PowerShell生产参数准备49检查、菜单/helper75检查均首次自然退出0，真实11项helper及严格选择记录/分派已覆盖；旧十项helper和两个稳定BAT逐字节保留。此前Basic35实际Host TCP65、客户端53、原空手序列39及Godot C#0警告0错误已通过；本预设批不重复SDK，也不声称Windows双击或画面验收。
