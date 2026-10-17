# NEW 韦陀拳双击测试预设

两端使用独立的新预设 `weituo-combat-test-20261017-v1`：现有FieldCombat的15个
能力加韦陀拳，共16个。旧FieldCombat入口仍是原15个能力，旧BAT和存档不变。
本预设只开启学习/施放能力，不自动赠送技能、等级、药品或恢复资源。

## 双击启动

1. 先停止其他占用9001端口的测试服务器。
2. 双击根目录 `Start-MobileWeituoCombat-Server.bat`，等实际显示
   `business-ui listening 127.0.0.1:9001`。
3. 双击 `Start-MobileWeituoCombat-Client.bat`，首次选1完成现有构建/导入。
   第二个客户端才选2复用已完成构建；两人测试使用不同账号。
4. 在本预设的新存档创建账号/角色。靠近野叟，实际接受并完成任务261，用所得
   EXP升到2级，先学习罗汉拳GS35，再选择“练习韦陀拳（NEW）”并确认学习。
5. 服务器确认保存38后显示韦陀按钮。经现有传送到map8，选中真实目标、靠近、
   停稳后点击。每次消耗服务器Gas2；按钮冷却、动作和命中均以实际回包为准。
   Gas不足时可返回野叟的罗汉拳练习页，按服务器允许的补给选项显式操作。

两端必须使用同一组WeituoCombat入口，不能混用旧FieldCombat客户端或
`Start-Server.bat`/`Start-Client.bat`。后者属于不同的combat-test入口。

## 独立存档与已有资源

固定目录为 `runtime/saves-mobile-weituo-combat-20261017-v1`，首次由现有Host
正常创建新marker和存档，后续继续同一目录。既有FieldCombat、equipment-crossmap
和普通存档不会被选择、复制、迁移、删除或重新标记。网络仍使用已验证的
equipment-crossmap wire profile及服务端bounded portal；新增的是明确命名的
启动预设，不是未经Host支持的新协议。

路径直接只读复用：
- `runtime/business-launcher.local.json` 中的Maps、NativeLibrary、Godot
- 可选 `runtime/mobile-field-combat.local.json` 中同名路径覆盖

这两个文件只提供已有资源/工具路径，不继承SaveDirectory、功能开关或原NPC配置。
无需再建另一份韦陀路径文件。专用路径文件仍只允许三个非空字符串，不能放入
存档或能力开关；详细路径格式见[已有说明](../mobile-field-combat-launcher/README.md)。
缺资源、原DLL不兼容或构建失败会显示具体错误并暂停窗口，不安装软件、不改执行
策略、不替换已有不同DLL，也不修改任何配置文件。

## 明确范围

继承Field15：ManualLevelUp、Starter261、CombatPractice、CombatDensity、CombatField、
CombatRetaliation、CombatMedicine、CombatHpMedicine、MedicineShortcut、
HpMedicineShortcut、CombatWander、CombatDensityWander、CombatFieldWander、
CombatChase、CombatDensityChase；仅增加CombatWeituo。

没有开启文殊、迦叶、伏虎、铁枪、复活、原NPC模块或其他实验能力。地图8保留29只
有限游荡及其中三只受击追近，仍不是原版见人主动索敌。原38→182、11072动作和
真实回包范围见[韦陀客户端说明](../mobile-bootstrap-godot/mobile-weituo-client.md)。

## 核查范围

仅一个公共启动脚本的独立分支、新纯预设函数、两BAT、本文和小PowerShell测试。
不改C#、协议或Host。本批测试运行实际参数/profile/路径读取及命令参数准备代码，
在SDK、native、进程启动和存档创建前停止；不会把它称为Windows双击现场或画面验收。
2026-10-17实际PowerShell新预设29项、旧FieldCombat回归26项均自然退出0：验证两端
精确16能力、独立save、资源路径复用、旧JSON字节不变、旧15能力不变、拒绝混合
预设或单端关闭韦陀、第二客户端构建复用和BAT错误暂停。没有启动SDK或游戏。

运行：`pwsh -NoProfile -File tests/MobileWeituoCombatLauncher/Test-Preset.ps1 -Root <仓库>`。
