# 体验角色死亡与练习原地复活

这是明确 **NEW 的有限练习规则**：开启后，无赖的真实反击可以把角色HP扣到0；死亡页复用原 `RelifeForm` 的Default按钮，请求在原地恢复到 **50/100HP**。它不是原版“回城休息”，不恢复原版收费、道具或城镇传送复活。

## 1. 配套启动

按[成长启动指南](../mobile-growth-launch/README.md)准备原资源与本地工具，退出旧客户端和Host，从项目根目录先启动服务端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Server -EquipmentCrossMap -BoundedPortalLifetime -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatRetaliation -MobileCombatRevive
```

等待 `business-ui listening 127.0.0.1:9001`，再启动客户端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatRetaliation -MobileCombatRevive
```

客户端不用 `BoundedPortalLifetime`。也可把这些布尔键合并进两端各自已有的 `runtime/business-launcher.local.json`，保留自己的路径，省略对应的同名PowerShell开关：

```json
{
  "MobileManualLevelUp": true,
  "MobileStarter261": true,
  "MobileCombatPractice": true,
  "MobileCombatRetaliation": true,
  "MobileCombatRevive": true
}
```

三个战斗开关的依赖是 **Revive → Retaliation → Practice**；成长/任务和装备跨图前置仍要满足。默认均关闭，必须写布尔值而非字符串。底层新开关为 `--mobile-combat-revive true`，两端还要通过实际能力协商。它不要求第二招或29目标Field。只开Retaliation、不开Revive，仍保留最低1HP规则。

若希望连续接触多个真实目标，可在两端额外加 `-MobileCombatDensity -MobileCombatField`，或同时设置对应JSON布尔键；Field需要Density。更多启动约束见[参数说明](../mobile-player-revive/LAUNCH.md)。旧未标记存档不会自动迁移，不要手工改marker、HP或死亡记录。

## 2. 从实际战斗到死亡

1. 使用合格的成长练习角色。新角色在泉州点击真实野叟24849，完成261取得10经验；按 **I/F4** 打开角色页，点原升级按钮并等服务器等级2。再从野叟菜单确认学习“练习罗汉拳（NEW）”，等真实保存记录让底部 **BaseSkill1** 可用。已有合格角色可继续使用。
2. 经原泉州到泉州府西传送门进入地图8，左键点击实际活的无赖模型，靠近并停稳，点罗汉拳图标一次。每根施放的首个实际正伤害阶段，仅在该目标仍活着、仍是同一创建对象、同图且实际距离不超过3米等条件满足时，才可能安排反击。没有命中或目标已死时不要假定一定反击。
3. 看角色实际HP同步。换目标时重新点真实模型；尸体的手动重建或自动83/新82不会自动选中新目标。Gas不足时，经原传送门返回野叟，重新打开练习页并点 **“补充练习资源 Gas”**；只在服务器允许的真实接触状态下提交，然后再回地图8。
4. 不保证一轮Gas必死，也不按按钮次数推算剩余HP。源idle处理可能回血，移动会影响其计数；伤害、Gas及当前位置都以服务器实际状态为准。
5. 收到当前Hero真实死亡171，或重进角色时收到真实dead82后，原男侠death动作与复活页出现。死亡会清掉旧点击、接近、选择和技能表现；移动、施法、装备、升级及NPC任务/学习/补给等世界操作被锁住。原HP HUD显示实际0，网络处理继续。

## 3. 点原控件，等服务器复活

- 死亡页的原Default按钮显示 **“原地复活（练习）”**。点击后发送原159的Default类型2。按钮立即进入等待状态；本地提交不代表已复活。
- 只有当前请求的实际172与实际85正HP都收到，才回到Alive、关闭复活页并恢复世界输入。先后顺序都可处理；单独172不会替角色填血。
- 当前Host规则在**原位置**恢复50/100HP，**MP/AP保留原值**。页面没有开放收费、原地道具等其它原复活分支。角色回原站立/idle动作，没有杜撰一段“复活动画”。
- 复活不会自动继续死亡前的路线、选中或施放。技能状态会重新从服务器读取；等真实技能记录恢复可用后，重新选目标再操作。
- **Esc始终可返回角色列表**。离开或断线会退休旧页面和回调；未复活的角色再次进入仍是实际死亡状态。重登不是回血或清死亡按钮，仍需匹配的Revive能力；没有该能力的端不能接管此死亡存档。

“练习复活未执行：…”是服务器实际75错误。保留完整提示；没有完成消息时界面继续等待，不凭超时宣称成功，也不自动重发。可以Esc离开后按正确版本重新进入。未知状态不填假生命值。

## 验证范围

Host/TCP **62728** 自然退出0，Debug0警告/0错误，**147项检查**通过。本次从真实100HP出发，使用Field目标与一次真实野叟2436补给，经历13根实际701反击后到HP0/171；未预设低HP。**13根是本次结果，不是固定保证。** 另已验证冷重登dead82、真实159、持久50HP与MP/AP/位置/朝向保留、85后172、自动重新读取2431，以及复活后再次移动和187施放。死亡发生时角色静止；没有把非空移动队列中的死亡清理称为已实测。

启动脚本实际配置函数144项检查通过。Godot最终 **12696** 自然退出0，Debug0警告/0错误，813输入与资源后核一致。原资源闭包已核字节，**Windows启动、鼠标操作、页面布局与动画视觉仍由用户验收**。编译或网络检查不能代替画面验收。
