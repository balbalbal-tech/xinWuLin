# 双人两图多拐点移动入口（NEW，第19项）

1. 双击根目录 `Start-MobileTest-Server.bat`，选择 **19 / MultiCornerCrossMap**。等 `listening 127.0.0.1:9001`。
2. 双击 `Start-MobileTest-Client.bat`，同样选19，再选“1 首客户端构建”。使用一个新账号/角色，等待构建、导入成功并进入游戏。
3. 再打开同一 Client BAT，选19，然后选“2 第二客户端复用”，使用另一个账号/角色。缺首构建/导入产物会停止并提示；更新源码后先关闭两窗口再重建。
4. 两个客户端均使用已协商的新多拐点能力，无需额外“旧cap观察者”选项。用现地面鼠标点击移动，通过原泉州25↔泉州府西8门户跨图；角色仍须实际停止且FIFO为空才传送。没有自动传送或新点击协议。

固定 `EquipmentCrossMap` 通道、服务端 `BoundedPortalLifetime`，两端仅追加 `MobileMultiCornerPath`。最多两人，每端一位已知远端。无自动升级/学技能、战斗、药品或新武器补给；正常新角色原六件外观装备保持。旧菜单18项的开关、save、编号和首次JiayeTiming默认不变。

独立存档 `runtime/saves-mobile-multicorner-crossmap-menu-20261018-v1`。首次正常创建，后续同项继续此档；不选取、复制、重标或迁移旧档。只复用已有 `runtime/business-launcher.local.json` 与可选 `runtime/mobile-field-combat.local.json` 中 Maps、NativeLibrary、Godot 三项路径，忽略其中所有功能与SaveDirectory。原JSON不被改写。缺依赖沿原错误提示，BAT停留供阅读。

已闭能力来自前序两图14：完整原47 Points、逐段真实导航、一次路线连续推进及旧peer远端接收。原49停实际现位，末端预测与服务器差异仍可能存在；没有开启54、自动纠偏或扩容。本入口不把混合cap验收工具作为用户日常选择。

## 验证范围

本批仅有限PowerShell实际参数准备、原18项基线对照与真实菜单函数分派（无游戏launcher double）。不启动SDK、Host、native或游戏，不声称Windows双击或画面已验。首轮实际参数准备/原18项逐项对照 **89**、真实菜单/helper/分派 **146**、既有多拐点CLI资格/JSON检查 **27** 均自然退出0。运行期没有生产或fixture修改。64项广义脚本/BAT输入（包含基线与轻树）在执行前锁定，结束后逐SHA重核；不将其称编译器闭包。


日志SHA256：
- `preset-first.log`：`ae733f6457f46999361dcdbba6e0ba68e4db3f63295f0c3c565af437408631dc`，自然exit0。
- `menu-first.log`：`fb06081a6c1004daa9862beabfd45d7bfe1516fa9b14e99010c89bf880a1f750`，自然exit0。
- `legacy-path-first.log`：`7c724d7fb659625c12c0c24925d014421e72c09ceea592c01c56c91be668954d`，自然exit0。
