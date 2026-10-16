# 体验文殊出云腿练习

本模式是明确NEW的有限练习适配：学习GS39一级，使用原玩家显示11073、原动作和原命中资源。消耗服务器记录的练习资源Gas2；一次施放可以产生多条实际命中，但客户端不会按固定次数制造伤害或特效。

## 启动与学习

退出旧Host与客户端后，从项目根目录按已有本地资源配置启动服务端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Server -EquipmentCrossMap -BoundedPortalLifetime -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatWenshu
```

待服务端监听，再另开窗口启动客户端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatWenshu
```

也可向各端已有 `runtime/business-launcher.local.json` 合并严格布尔键 `"MobileCombatWenshu": true`，保留真实路径和原依赖键。显式PowerShell开关优先，底层传入 `--mobile-combat-wenshu true`。两端均需实际协商接受。此能力默认关闭，只依Practice及既有前置；不要求Second、Fuhu或Field。[启动参数说明](LAUNCH.md)列出准确配置行为。

1. 沿[成长指南](../mobile-growth-launch/README.md)，完成野叟261、真实升级到2级，并已实际学习罗汉拳35一级。旧未标记角色不自动迁移，不手改存档或默认赋予技能。
2. 在泉州靠近并停稳，左键点击真实野叟24849，选“练习文殊出云腿（NEW）”。等待实际State/Open教学确认后，点“确认学习文殊出云腿”。
3. 必须等服务器返回已保存的39一级记录。原技能栏BaseSkill4随后显示真正的文殊出云腿图标；点击或发送成功不等于学会。
4. Gas不足时回野叟的罗汉拳练习页，使用服务器允许的“补充练习资源 Gas”。该测试补给不补MP、不改变等级。

## 实际施放与可观察结果

经原传送门进入地图8，左键选中活着的真实无赖，停稳并靠近后，点文殊出云腿图标一次。多人或多目标配置可以另行启用；Wenshu自身不会增加目标数量。区域资格和命中对象由服务器实际状态决定，不能把周围所有怪或当前点击对象当作必定命中。

- 原`skill_sl_3007_m1`的123条曲线只由实际195启动一次。后续命中不重新启动整段动作。
- 每条经服务器授权并匹配实际176的正伤害，分别在该真实目标上创建原Hit实例并播放已核原`wscyt.ogg`。同一次施放的多个Hit可以并存，当前重新选择的目标不能重定向旧命中。
- HP和死亡仍由实际85/171更新；Gas由实际服务器状态更新。UI不会在点击后先扣资源或先减目标HP。
- 原表Ready、Go、Missile、MissileHit为空，因此不添加替代飞行粒子。Hit使用已有Godot有限粒子适配；单个原音频选择也是明确NEW适配，未声称恢复原AudioController随机catalog策略或完整Unity粒子行为。
- 移动、另一招和死亡退出旧动作保持；退图、离开角色、断线及目标83/新creation使旧引用退休。重新生成的目标要重新选择。

保留真实75错误提示。若状态显示仍在等待服务器确认，应等实际终态；需要退出时可离开角色再进入，不能把超时当成功。额外开启死亡/复活能力时，仍须遵守[死亡指南](../mobile-player-death/QUICKSTART.md)中的生命状态限制。

## 核验状态

原资源17文件Git/SHA核验通过；123轨、41路径、2网格和5层的原profile可独立复导为完全相同字节。实际启动脚本217项配置检查自然退出0。Godot **26903** 自然退出0、Debug0警告/0错误，822个C#/project输入与24项记录资源后核一致；62项静态源码/资源检查通过。

Host/TCP **49709** 自然退出0、Debug0警告/0错误，89项实际检查通过：实际碰撞选择与RNG账本、一次原195、逐ordinal授权176和真实defender绑定、离开后旧creation退休，以及冷登录保留39学习账本与MP。本次观察到11条source事件、3次实际impact并自然死亡；这些是本次运行结果，不是每次施放的固定命中数或原版强度保证。

Windows鼠标操作、技能栏布局、动作、命中叠加与声音仍由用户视觉/听觉验收；编译和网络检查不代替画面验收。
