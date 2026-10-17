# 独立武器补给双击测试入口（NEW）

先双击 `Start-MobileWeaponSupplyCombat-Server.bat`，看到监听成功后再双击
`Start-MobileWeaponSupplyCombat-Client.bat`。首次客户端选1进行构建/导入；
同版本第二客户端可选2复用完成的构建。出错窗口会保留并显示缺失路径。

固定18项成对能力是原IronSpear17加有界武器目录。Daxumi18保持独立入口，
本入口不自动开启GS41。旧Field15、Weituo16、IronSpear17、Daxumi18的BAT、
配置和存档都不改。专用新存档：
`runtime/saves-mobile-weapon-supply-combat-20261017-v1`。
不复制、不迁移、不重命名旧存档；不能追加参数覆盖固定预设。

地图、NativeLibrary和Godot路径复用已有配置。可在
`runtime/mobile-field-combat.local.json`只提供Maps、NativeLibrary、Godot
三个路径；若不存在就读取已有的`runtime/business-launcher.local.json`。
预设忽略旧JSON功能开关及SaveDirectory，不写回任何JSON。仓库不包含本机
私有路径。未设置资源路径时按窗口提示补齐，之后继续双击即可。

进入map25，找野叟，选择“领取武器（铁枪/竹木弓，NEW外观）”。每次交谈
领取一件，每件每角色仅一次；关闭再交谈可领另一件。服务器保存成功后物品
进入原背包，直接用原背包装备/卸下。支持原刀剑杖、铁枪、竹木弓之间换装；
药品格6/7保留。竹木弓采用原左手挂点和男角色站/走/跑动作。

此目录仅提供测试外观，不增加攻击属性，不加入弓箭弹道、远程伤害或新射程。
领取武器本身只需原level1；练韦陀、领两药仍按原先实际261、level2和学习
流程，不自动升级、学习、补资源或复活。

NEW身份限制：仅此目录profile要求全存档角色ID小于0x01000000。超界直接
拒绝启动/创建，不截断、不重新编号、不写坏旧账。这是重建的安全边界，
不是原游戏限制。已发目录ordinal1固定为竹木弓，以后不得重排或复用。

当前验证：纯目录117、真实TCP122、实际PowerShell参数检查36均通过；
Host/Networking与Godot C#编译均0警告0错误，生产/测试源码未修。实链包含
实际领取、换装、远端417、冷载与一次受控存档故障恢复。没有Windows双击
或画面验收结论。官方已含弓模型；云端当前只恢复其glTF，
bin/texture未恢复，不以占位资源替代。
