# 双角色装备外观跨图预览（Windows）

这是独立 NEW 测试入口，使用已接通的双角色、六件外观物品和泉州25↔泉州府西8门户。旧固定25入口继续保留；不迁移其存档，不开放战斗或装备属性。

1. 正常关闭所有旧测试客户端和服务器，pull 配对的核心、点击/图标修复与本启动包。9001不能有旧服务器占用。
2. 双击 `Start-MobileEquipmentCrossMap-Server.bat`。等待 `business-ui listening 127.0.0.1:9001`。需要已有 Windows x64 的 .NET8、Godot4.6.3.NET、Python、匹配的 `business_lua.dll`、`maps_s.pak`，以及10025/10008两张地图的真实资源与导航；沿用 `runtime/business-launcher.local.json` 的 Maps/Godot 路径。
3. 双击 `Start-MobileEquipmentCrossMap-Client.bat`，选1，等编译和资源导入成功，再用测试账号A创建角色A。第二次双击同一BAT选2复用产物，用另一个账号B创建角色B。不可同账号/同角色互顶；更新代码前先关两端再重编。
4. A按 I/F4 打开原背包，点击物品格装备武器/蓝鲸皮甲，等待“同步中”结束。鼠标提示区分“装备：名称”和“卸下：名称”；五把武器使用已核原图标；蓝鲸皮甲当前缺少图谱资源，回退实际名称文本。物品按钮已修复鼠标命中。查看本人及同图B的外观。
5. 关闭背包后，点击地面走近“泉州-泉州府西”门户进入8。到达后用 I/F4 重新打开背包，检查同一物品与装备保留；旧地图的背包和操作状态不能沿用。地图8的“泉州府西-泉州”门户返回25。门户使用既有半径2规则，不是新造传送按钮。
6. 先让B留在25，确认A离开后不残留；B再通过门户到8，查看A的当前装备。A在8换武器或卸下甲，检查双方同图外观，再返回25检查保留。正常重登也应恢复该角色实际保存的地图与物品。

全新独立目录：`runtime/saves-mobile-two-player-equipment-crossmap-v1`。marker文件 `mobile-bootstrap-save.json`，schema=`mobile-bootstrap-separate-save-v1`，profile=`new-mobile-two-player-equipment-crossmap-v1/portal25-8-radius2-v1`，sourceSha256=`84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e`。Host首次创建并校验；脚本不生成或修改marker，不把旧preview存档转换成新profile。

服务端 exact profile：`new-mobile-two-player-equipment-crossmap-v1`。默认创建于25，现存角色恢复其保存地图；同时传入25的 `--adventure-navigation` 和8的 `--mobile-navigation`。客户端只组合 `--business-world-profile mobile-decompressed-bootstrap-v1 --mobile-ordinary-creature-v1 --mobile-repeated-v1 --mobile-equipment-crossmap-v1`，不叠旧 preview、two-player 或 crossmap 旗标。

构建锁继续共享 `runtime/mobile-two-player-crossmap-client-build.lock`。首端独占构建，运行时和第二端持只读句柄；关闭所有客户端才能重新构建。锁文件存在不能证明先前编译成功，选2仍要求选1已经成功完成。

验证范围：PowerShell7.6.7 AST、实际参数选择/冲突分支、导航参数、共用锁和旧入口选择静态检查。未在 Windows 启动服务器或客户端，也未做实机视觉验收。以上步骤供用户本地确认。
