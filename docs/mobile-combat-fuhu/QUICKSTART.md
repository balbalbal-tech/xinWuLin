# 体验伏虎气功练习

新增的是明确NEW的有限练习教学：GS46一级对应原玩家显示11046，实际扣8MP，不扣罗汉拳/迦叶腿使用的练习资源Gas。原动画可用；**命中粒子的Sprite形状引用尚未恢复，因此本批不显示该粒子特效**。

## 配套启动

先退出旧Host与客户端，按现有本地启动配置准备原资源和工具。从项目根目录启动服务端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Server -EquipmentCrossMap -BoundedPortalLifetime -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatFuhu
```

等待服务端监听，再在另一个窗口启动客户端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatFuhu
```

也可把 `"MobileCombatFuhu": true` 合并进各端已有的 `runtime/business-launcher.local.json`，保留真实路径和其它依赖布尔键。必须是布尔值；显式PowerShell开关覆盖JSON。底层透传 `--mobile-combat-fuhu true`，只有服务端实际接受后才能使用。普通BusinessLocal启动只保存配置，不启用此模式。[参数与检查记录](LAUNCH.md)列出准确依赖。

## 准备角色与学习

1. 沿[成长启动指南](../mobile-growth-launch/README.md)使用合格的成长角色。完成野叟261，按I/F4点原升级按钮并等服务器等级2，再实际学习罗汉拳。旧未标记角色不会自动迁移，不要手工改存档。
2. 服务端和客户端都须开启并实际协商新的CombatFuhu能力。它默认关闭，只依赖Practice及既有成长/任务/装备跨图前置；不要求第二招、Density、Field、反击或复活。
3. 在泉州靠近并停稳，左键点击真实野叟24849。从原NPC菜单选“练习伏虎气功（NEW）”，等待真实State/Open教学确认，再点“确认学习伏虎气功”。点击和发送成功都不表示已学会，须等服务器保存的46一级记录。
4. 已确认学习后，原技能栏BaseSkill3显示真正的“伏虎气功”图标。未知或未学时不显示；MP未同步或不足8时不可提交。罗汉拳、迦叶腿的Gas补给不会给伏虎气功补MP。

## 实际施放

经原传送门进入地图8，左键点击活着的真实无赖，停稳后点伏虎气功图标一次。距离和资源不足等情况以服务器真实提示为准，不凭按钮或动画自行推算命中。

- 动作仅由实际195消息驱动，使用原`skill_sl_2001_m1`的123条骨骼曲线。
- 实际正伤害176触发已核原`bwqC.ogg`的一次播放。这个单项音频选择是明确NEW适配，未恢复原AudioController的随机catalog选择。没有实际导弹消息路径，不播放`fhqgA`、不造飞行粒子。
- 目标HP、死亡仍由实际85/171更新。角色MP由实际85更新，UI不会在点击后预扣或补充。
- 未恢复的原命中粒子不会被其它技能特效、默认光球或图案替换。可检查日志诊断`original_hit_unresolved_sprite_shape19_null_reference`。
- 移动会退出本次动作保持；退图、离开角色、断线或目标83/新creation会退休旧表现。重新出现的目标要重新选择，旧点击不能攻击替换对象。

收到真实75错误时保留完整提示。若显示仍在等待服务器确认，等待实际终态；可Esc离开角色后重新进入，不凭超时重复制造成功。死亡/复活能力若另外开启，仍遵循[死亡指南](../mobile-player-death/QUICKSTART.md)的真实生命状态门。

## 核验边界

Godot **45404** 自然退出0、Debug0警告/0错误，820输入与18资源后核一致，54项静态检查及精确profile复导通过。实际启动脚本192项配置函数检查通过。

Host/TCP **90576** 自然退出0、Debug0警告/0错误，67项实际检查通过：未开Second能力时，35→46独立学习保存；实际85将MP从100更新到92，Gas不变；原root零概率分支仍消耗3次字节RNG抽样；本练习明确NEW的633ms时钟下产生单次实际impact；冷登录保留46学习账本与MP。本次实际伤害144并自然击杀目标，只是这次NEW练习profile的运行结果，不代表原版强度或所有RNG结果。

Windows鼠标操作、技能栏布局、原动作和音频由用户视觉/听觉验收；编译与网络检查不能代替画面验收。
