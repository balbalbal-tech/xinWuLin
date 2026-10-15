# Windows：普通 NPC + 连续移动

这是显式实验入口，复用现有连续移动与 canonical Creature profile。旧 Start-Server/Client 和 Start-MobileRepeated 启动方式保持原默认。

1. 仓库放在如 `D:\xinWuLin`，准备 Windows x64、.NET 8 SDK、x64 Python、Godot 4.6.3 .NET，以及项目已有地图/模型资源。
2. 使用现有 `runtime/native-win64-business-01/business_lua.dll` 及依赖。启动器先运行现有 native ABI/version probe，失败就停止；构建后仅在 Host 输出旁没有 DLL 时复制，已有不同 DLL 会拒绝覆盖。不会安装软件或修改系统 PATH。
3. 地图可放仓库根、`runtime` 或 native 目录的 `maps_s.pak`。现有 `runtime/business-launcher.local.json` 的 Maps/Godot 路径可复用，其 SaveDirectory 不会被采用或修改。Godot 默认查找仓库相邻目录、`D:\Godot_v4.6.3-stable_mono_win64` 或仓库内同名目录。
4. 双击 `Start-MobileOrdinaryRepeated-Server.bat`，等待监听 127.0.0.1:9001，再双击 `Start-MobileOrdinaryRepeated-Client.bat`。端口与旧启动器相同，请先停止自己启动的旧服务。Ctrl+C 停止服务器。
5. 首次使用需注册新账号、创建角色。独立存档位于 `runtime/saves-mobile-ordinary-creature-repeated-v1`；Host 创建/检查 exact `new-mobile-ordinary-creature-repeated-v1` marker。已有同 profile 可以重开；旧普通、静态 NPC、Repeated 或无 marker 目录均不自动迁移。不要复制或改 marker 绕过检查。

也可从 PowerShell 调用 `scripts/Start-MobileRepeatedLocal.ps1 -Target Server -OrdinaryCreature`，客户端将 Server 换成 Client。脚本运行被策略阻止时应按本机正常授权处理；BAT 不绕过执行策略。

客户端实际使用 `--business-world-profile mobile-decompressed-bootstrap-v1 --mobile-repeated-v1 --mobile-ordinary-creature-v1`，服务端使用上面的 exact combined profile。NPC 为现有 1116/4075 显示，Hero 可连续移动。NPC 状态仅存于服务器进程，重启重置；此入口不增加战斗、NPC 血条、属性刷新或 QA health 控制接口。

本次仅做 Linux PowerShell 语法和参数分支检查，未在 Windows 启动游戏。启动时仍会实际构建 Host/Client 并导入 Godot 资源，失败保留非零退出码。
