# 双客户端同图互见与25/8跨图启动

需先取得配对的 `new-mobile-two-player-crossmap-v1` 核心。此入口仅两名不同账号、有限角色外观和地图25/8；不开放战斗。

1. 双击 `Start-MobileTwoPlayerCrossMap-Server.bat`。默认从25创建角色，加载真实10025和10008两份导航。等待 `business-ui listening 127.0.0.1:9001`。
2. 双击 `Start-MobileTwoPlayerCrossMap-Client.bat`，选1，完成构建/导入后登录第一个测试账号。
3. 再双击同一客户端BAT，选2复用已完成产物，登录另一个账号。任一客户端运行期间选1会因OS文件锁拒绝重编；先关闭两个客户端再更新并重编。

该入口独立使用 `runtime/saves-mobile-two-player-crossmap-task-v1`。新角色任务初始化版本为1。旧角色缺版本会明确报 `adventure_task_initialization_unsupported_new_save_required`；请使用新的测试存档目录和新角色，本脚本不会迁移、删除或重标旧档。

如需初始地图8，可在PowerShell调用 `scripts/Start-MobileRepeatedLocal.ps1 -Target Server -TwoPlayerCrossMap -MobileMap 8`；重开现存档仍恢复其实际保存地图。客户端不传地图参数。

服务端profile为 `new-mobile-two-player-crossmap-v1`；marker附加 `/portal25-8-radius2-v1`。客户端使用 `--mobile-ordinary-creature-v1 --mobile-repeated-v1 --mobile-two-player-crossmap-v1`，不能混用旧 `--mobile-two-player-v1` 或 `--mobile-crossmap-v1`。

资源与工具沿现有 `runtime/business-launcher.local.json` 的Maps/Godot位置；需Godot4.6.3 .NET、Windows原生DLL及两张地图资源。构建锁文件可以保留：占用由实际进程句柄判断，正常退出和启动失败均释放句柄，不用删除锁文件。

验证范围：PowerShell语法和参数分支检查；没有在Windows实跑，不声称完整双窗画面验收。旧BAT不变。
