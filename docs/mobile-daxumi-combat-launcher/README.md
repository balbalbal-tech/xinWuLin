# NEW 大须弥掌双击测试预设

固定预设 `daxumi-combat-test-20261017-v1` 在现有 IronSpear17 上仅加
CombatDaxumi，共18个能力；服务器与客户端使用同一组。旧 Field15、Weituo16、
IronSpear17 入口及各自存档保持原样。

## 双击启动与学习

1. 停止其他占用9001端口的测试服务器。双击根目录
   `Start-MobileDaxumiCombat-Server.bat`，等待实际显示
   `business-ui listening 127.0.0.1:9001`。
2. 双击 `Start-MobileDaxumiCombat-Client.bat`。首次选1构建/导入，只有在首次
   完成后，第二客户端才选2复用构建；双人测试使用不同账号。
3. 在新存档创建角色，接近野叟，实际接受并完成任务261，用所得EXP升到2级。
   依次显式学习罗汉拳GS35、韦陀拳GS38、大须弥掌GS41，等待服务器保存确认。
   本预设只开放对应能力，不自动学习、升级、领取物品、补充资源或复活。
4. 经现有传送到map8，选中当前活目标、靠近并停稳，施放韦陀拳。NEW临时规则为：
   **韦陀拳经服务器正常结算后，开放4秒、一次大须弥掌窗口**。选择一个仍活着、
   在范围内的目标，在权威窗口内点击大须弥掌；韦陀击杀了原目标时需另选活目标。
   窗口开启、消耗与关闭由服务器控制，客户端动画或本地计时不能自行开启窗口。
5. 两招分别消耗真实服务器Gas2，实际冷却仍生效。Gas不足时可返回野叟的罗汉拳
   练习页，按服务器允许的补给选项显式操作。铁枪仍是野叟的独立外观领取选项，
   领取或装备铁枪不增加战斗属性。

必须成对使用上述两个Daxumi入口，不能混用旧Field/Weituo/IronSpear入口或普通
`Start-Server.bat` / `Start-Client.bat`。本批没有开启文殊、迦叶、伏虎、复活或
原NPC模块；也没有将游荡怪改为主动索敌。

## 独立存档与三个已有路径

固定新目录：`runtime/saves-mobile-daxumi-combat-20261017-v1`。首次由现有Host
正常创建marker和存档，后续继续这个目录。既有存档不会被选择、复制、迁移或
重新标记。仍使用既有equipment-crossmap网络profile；新名称标记的是独立启动
预设，不是新增未经Host支持的wire profile。

只读复用 `runtime/business-launcher.local.json` 的Maps、NativeLibrary、Godot；
可选 `runtime/mobile-field-combat.local.json` 的同名路径覆盖。专用文件只允许这
三个非空字符串，不接受存档或能力开关。共享JSON的SaveDirectory、功能开关及
NPC设置不继承，也不修改JSON。路径格式见[已有说明](../mobile-field-combat-launcher/README.md)。

缺路径、原DLL不兼容或构建失败会显示实际错误并保留BAT窗口。脚本不安装软件、
不改执行策略，也不替换已有不同DLL。

## 规则与呈现边界

原mobile限制232参数为 `11072,4,11075,3`，实现未恢复。上述4秒一次规则是明确
NEW临时玩法，不宣称已解释或恢复原232。当前动作和音仍为已验证的NEW receipt-only
模式：实际195确认启动，实际授权176驱动命中；原193/194及Go形状尚未恢复。
完整范围见[大须弥客户端契约](../mobile-daxumi-client/CLIENT.md)。

## 本批核查

只改一个公共PowerShell分支，新增纯预设函数、成对BAT、本文与小测试，共6文件。
2026-10-17 实际PowerShell参数、配置与命令准备检查34项自然退出0：两端精确18能力、
独立save、三个路径复用、配置字节不变、拒绝混合预设或单端关41、第二客户端复用，
以及旧15/16/17能力与存档回归。测试在SDK、native、游戏进程及存档创建前停止。
首轮测试因故意污染的共享功能fixture先触发另一能力的依赖检查而失败，随后仅将
独立依赖用例切为纯路径fixture；生产脚本未因该测试失败改动。保留两次日志。
没有Windows双击现场、画面或音频验收，本批不重新运行C#或Host TCP。

运行：`pwsh -NoProfile -File tests/MobileDaxumiCombatLauncher/Test-Preset.ps1 -Root <仓库>`。
