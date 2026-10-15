# 双角色装备外观预览（Windows）

这是固定泉州 map25 的独立 NEW 玩法。每个在该存档中新建的角色持有六件已保存的外观测试物品：戒刀、锡杖、无我道人之四象法剑、伏魔金刚之战意刀、传经法师之禅静杖和蓝鲸皮甲。装备/卸装由服务器确认并保存；本人和另一账号观察者复用已有真实模型。它不启用战斗、锻造或装备属性。当前有限男体型支持蓝鲸甲，移动使用 Run；装备 Walk 的未支持组合会明确诊断并暂用无武器基础外观。

1. 先正常关闭旧测试客户端和服务器，再 pull 本批代码。确认9001没有被旧测试服占用。
2. 使用已有 Windows x64 依赖：.NET8、Godot4.6.3.NET、x64 Python、maps_s.pak、已匹配的 business_lua.dll 和其依赖。沿用 runtime/business-launcher.local.json 的 Maps/Godot 路径；原生 DLL 位于 runtime/native-win64-business-01。脚本会真实 probe、将 DLL 放到 Host 输出同目录并临时补依赖 PATH，不修改系统安全策略。
3. 双击 Start-MobileEquipmentPreview-Server.bat，等 business-ui listening 127.0.0.1:9001。
4. 双击 Start-MobileEquipmentPreview-Client.bat，选1，等编译和资源导入成功后进入第一个客户端。用测试账号A创建新角色A。
5. 再双击同一客户端入口，选2复用刚完成的构建。用另一个测试账号B创建角色B，保持两端都在线。不要使用同账号/同角色，以免原会话被顶替。已有客户端持有只读锁时不能重编；更新源码后先关闭全部客户端，再选1。
6. A端按 I 或 F4 打开原背包面板，页面显示“装备预览”。点击物品图标或名称所在的背包格，鼠标提示“装备：名称”；等待“同步中”结束。在本人和B端分别查看同一角色是否换上该武器。依次试五把武器，确认上一把被替换，没有叠挂或遗留。
7. 点击蓝鲸皮甲背包格装备，查看本人和B端男角色上衣变化。点击已装备武器/甲的格子（提示“卸下：名称”），检查无武器状态和基础上衣恢复，角色本身仍在原位置，移动与朝向仍正常。
8. 留一把武器和蓝鲸皮甲装备，正常退出再登录同一测试角色，查看物品位置与外观是否保留。也可正常关闭客户端、用 Ctrl+C 停止此服务器，再从同一入口重启检查。不要删除或更改该独立存档。

以上是供本地操作的验收步骤，不是已完成的实机视觉测试。五把武器使用已核原图标；蓝鲸皮甲的图谱资源当前缺失，显示实际名称文本作为回退。物品按钮已设置 MouseFilter.Stop，装备和卸下均可进入相应回调；背包中的角色预览未实现。

服务器 exact profile 为 new-mobile-two-player-equipment-preview-v1。客户端使用 --business-world-profile mobile-decompressed-bootstrap-v1、--mobile-ordinary-creature-v1、--mobile-repeated-v1、--mobile-equipment-preview-v1；不会叠旧 two-player/crossmap 参数。

独立目录 runtime/saves-mobile-two-player-equipment-preview-v1；mobile-bootstrap-save.json 必须匹配同名 profile，schema=mobile-bootstrap-separate-save-v1、sourceSha256=84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e。Host 首次真实创建，脚本不伪造、重写或迁移 marker。旧存档不补发六件物品，不要改 marker 绕过校验。与其它测试服务器同占9001，请先停止其它服务器。

构建锁复用现跨图客户端的 runtime/mobile-two-player-crossmap-client-build.lock，因为两种入口共享同一客户端输出。选2仍要求先前选1实际成功；不能把锁文件存在当作更新后的源码已经构建。

验证仅为 PowerShell7.6.7 AST、参数分支、冲突拒绝、客户端参数和锁释放检查。没有 Windows 实机启动或视觉验收记录。
