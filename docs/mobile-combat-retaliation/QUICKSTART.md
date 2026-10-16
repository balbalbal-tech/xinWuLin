# 体验无赖的非致死反击

本页对应本批配套客户端、Host与启动脚本。继续使用真实成长角色、原技能请求和实际HP同步；新增的是明确 **NEW 的练习反击规则**，尚未恢复完整原版怪物AI。

## 1. 两端开启

先按[成长启动指南](../mobile-growth-launch/README.md)准备完整原资源和工具。关闭旧进程，从项目根目录先启动服务端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Server -EquipmentCrossMap -BoundedPortalLifetime -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatRetaliation
```

出现 `business-ui listening 127.0.0.1:9001` 后，再开客户端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -MobileManualLevelUp -MobileStarter261 -MobileCombatPractice -MobileCombatRetaliation
```

客户端不加 `BoundedPortalLifetime`。也可在各端已有的 `runtime/business-launcher.local.json` 中合并以下键，再省略同名PowerShell开关；保留自己的工具与地图路径：

```json
{
  "MobileManualLevelUp": true,
  "MobileStarter261": true,
  "MobileCombatPractice": true,
  "MobileCombatRetaliation": true
}
```

必须是真正布尔值，不能写字符串 `"true"`。反击默认关闭，依赖Practice；不要求第二招、三目标Density或29目标Field。两端要请求并通过同一能力协商。底层对应 `--mobile-combat-retaliation true`；普通业务/CombatTest入口不会启用它。保存目录和原资源要求沿用装备跨图成长入口，不迁移旧未标记角色，也不要改存档marker。

## 2. 实际操作

1. 首次体验时，在已开启成长的服务端新建男侠1011。泉州点击真实野叟24849，接受并完成261“拜见野叟”，取得10经验；按 **I或F4** 打开角色页，点原升级按钮，等待实际等级2。已有合格成长角色可继续使用。
2. 再与野叟交谈，选 **“练习罗汉拳（NEW）”**，确认学习，等服务器显示已学习并保存。只有真实学习记录才显示底部原 **BaseSkill1** 图标。详见[基础操作](../mobile-combat-practice/QUICKSTART.md)的任务、升级与学习步骤。
3. 走近泉州“泉州-泉州府西”传送标记，进入地图8。找到活的无赖28732，约X/Z **34.100/52.300**，左键点击其真实模型并松开，再靠近、停稳。若另开Density/Field，也可使用其实际出现的合格无赖。
4. 点击罗汉拳图标一次，等待真实施放与伤害。**每次施放的第一个实际正伤害阶段**，若该无赖仍存活，会安排至下一次接受的服务端帧处理一次反击。处理时仍须同图、同一创建对象、当前角色有效且实际距离不超过3米。未命中、目标已死、离开或走远都可能没有反击，不要靠连点判断结果。
5. 反击结算后，状态文字显示实际伤害。收到实际176才回放原无赖attack，正伤害才播放男侠hurt；**怪物attack是NEW的命中后完成提示，不是原701起手确认**。该包没有方向，客户端保留已收到的朝向；没有伪造195、命中特效或声音。角色左上HP由实际85更新，不能根据按钮、动画或文字自行推算。

新版已保留野叟罗汉拳页的 **“补充练习资源 Gas”**：只有服务器允许且有真实接触凭据时可确认。这只补Gas，不是回血按钮。尸体可按现有入口手动请求重建，也有原接受帧推进后的自动重建；旧对象退休后须重新选择。旧基础操作页中首批“无补给/无自动重生”的历史限制不适用于本配套版本。

## 3. 规则与异常

- 使用原701/L2的 `damage_life` 系数100及已恢复算术。**NEW输入**固定攻击8、命中100、目标闪避/防御/穿透0，以及中性五行、会心、天命参数；保留真实随机结算，并非每次固定扣8。
- NEW非致死限制为 `min(原始伤害, 当前HP−1)`，最低保留1HP。它不代表已恢复玩家死亡、复活或完整AI索敌/追击。反击账独立保存，不重置技能Gas或技能随机序列。
- **现有原Source idle资源处理可能随后回血**，并经过保存和实际85显示。因此当前HP不必永远等于最后一条反击的剩余HP。重登不是补血按钮；不要把正常idle恢复误判为伤害未保存，也不承诺固定墙钟回血间隔。
- `MobileCombatRetaliation requires MobileCombatPractice=true.`：按上述依赖配套开启。能力不一致时重启正确版本的两端，不要修改存档绕过。
- **“练习反击未执行：…”** 是服务器实际75错误；保留完整提示用于排查。未知/未同步HP不显示假0。收到伤害但原动画资源失败时，界面会给出原表现诊断，HP仍以85为准。
- 换图、换角色、断线、怪物死亡/83退休或新82替换都会使旧对象凭据失效；旧命中不会等新模型加载后重播。

## 已核与待验

Host/TCP **6981** 自然退出0，Debug0警告/0错误，**62项检查**通过：实际701反击、176对当前Hero、85和持久HP镜像、冷加载及旧peer隔离。Godot **2661** 自然退出0，Debug0警告/0错误，806输入保持一致；启动脚本120项配置检查通过。

请在自己的Windows资源环境检查两种原动作、HP变化、状态提示、换图/退出清理和重连后的实际值。**用户侧画面、鼠标、动画时序及Windows启动尚未实测**；上述编译和网络结果不替代视觉验收。
