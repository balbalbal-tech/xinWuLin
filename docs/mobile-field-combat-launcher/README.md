# NEW 独立 FieldCombat 双击测试预设

用于测试已完成的29只野外游荡、28732/28733/28734受击追近和生命/法力药快捷入口。
它没有开启见人主动索敌，也不自动赠送技能、升级、回满资源或启用复活。

## 启动

1. 双击仓库根目录 `Start-MobileFieldCombat-Server.bat`。
2. 等服务器实际显示 `business-ui listening 127.0.0.1:9001`。
3. 双击 `Start-MobileFieldCombat-Client.bat`，首次选1执行现有构建/导入；
   第二个客户端才可选2复用已完成的构建。两人测试请使用不同账号。

两端都必须使用这组入口。原 `Start-Server.bat` / `Start-Client.bat` 属于另一
combat-test入口，不能用它们代替这组mobile预设。这里仍使用原有已验证的
equipment-crossmap网络profile，服务端同时启用它要求的bounded portal模式。

这是独立的NEW启动预设 `field-combat-test-20261017-v1`。固定存档目录为
`runtime/saves-mobile-field-combat-20261017-v1`，第一次启动由原Host正常创建
专用marker和新存档，后续重开同一目录。它不读取共享配置的SaveDirectory，
不搜索旧存档、不复制进度、不修改marker来绕过不匹配，也不迁移旧角色。

## 资源路径

优先只读复用 `runtime/business-launcher.local.json` 中已有的Maps、Godot、
NativeLibrary路径，其他功能开关、SaveDirectory和OriginalNpcRealm不继承。
无显式NativeLibrary时仍使用原默认
`runtime/native-win64-business-01/business_lua.dll`。Maps和Godot也保留现有自动查找。

需要不同路径时，可新建可选的 `runtime/mobile-field-combat.local.json`：

```json
{
  "Maps": "D:/your-source/maps_s.pak",
  "NativeLibrary": "D:/your-native/business_lua.dll",
  "Godot": "D:/your-godot/Godot_v4.6.3-stable_mono_win64_console.exe"
}
```

以上只是占位示例，替换成自己已有的真实文件；可只填写要覆盖的一项。此文件
仅接受这三个非空字符串路径，不能指定存档或添加能力。runtime目录已由现有
`.gitignore` 排除。不要提交机器私有路径。启动器不会写入或覆盖任何配置文件。

缺少路径、SDK、Python或原DLL不兼容时，窗口会显示具体错误并pause；不会安装
软件、修改执行策略或替换已有不同DLL。补齐自己已有的依赖后再双击即可。

## 进入实际玩法

新角色从泉州map25开始。靠近野叟，按现有界面接受/完成任务261，用真实所得
EXP升到2级，再显式学习GS35练功技能。练功药也需要通过野叟界面实际领取。
随后经现有传送流程到map8；在这里观察29只游荡、三只受击追近目标和药物快捷入口。
这些NPC并非在map25直接出现。追近必须先受到存活后的实际正伤害，范围和资源门
保持原实现。其他野外NPC不会因此被扩大为29只追击者。

## 固定能力与兼容边界

两端共享同一纯预设函数，固定以下15个能力为true，服务端另外传入所需原数据目录：

- ManualLevelUp、Starter261、CombatPractice
- CombatDensity、CombatField、CombatRetaliation
- CombatMedicine、CombatHpMedicine、MedicineShortcut、HpMedicineShortcut
- CombatWander、CombatDensityWander、CombatFieldWander
- CombatChase、CombatDensityChase

额外技能、复活、远端复活消息、原NPC模块、NPC兼容RPC和任务通知不会从旧JSON
悄悄混入此预设。要使用旧的自定义组合，请继续原入口；本预设拒绝附加能力覆盖。
旧BAT未改，旧入口的默认false和原有JSON配置规则保留。

## 核查范围

基于正式 `5bc7e7950efa2b8038e8c0f70f268329ede5e667`，只改启动脚本并新增成对BAT、
纯预设/路径函数、说明和小型PowerShell测试。没有改协议、服务端、客户端C#或存档。
测试通过提取实际启动脚本的参数、profile、配置和生成参数部分来执行，停止于
外部进程/SDK/native/存档操作之前；不会执行模拟游戏或把测试通过说成Windows
双击现场验收。本批实际PowerShell26项检查自然退出0：验证两端完全相同的15个true
能力、server-only原数据参数和bounded模式、独立save、旧JSON字节不变、资源路径
复用/覆盖、未知覆盖拒绝、第二客户端复用、旧入口仍默认off及BAT pause。没有启动
SDK、native或游戏进程，也没有做Windows桌面双击/视觉验收。

```powershell
pwsh -NoProfile -File tests/MobileFieldCombatLauncher/Test-Preset.ps1 -Root <仓库绝对路径>
```
