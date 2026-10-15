# Windows：独立 Map8 连续移动启动

先更新到包含 Map8 服务端/客户端支持的版本，并准备既有 Windows x64/.NET 8/Python/Godot 4.6.3 .NET/native bridge 依赖。沿用 `docs/windows-ordinary-repeated/README.md` 的环境与工具路径配置。

- 双击 `Start-MobileOrdinaryRepeated-Map8-Server.bat`，等待 9001 监听，再用原 `Start-MobileOrdinaryRepeated-Client.bat`。先停止自己开的其它9001服务。
- 脚本等价调用 `scripts/Start-MobileRepeatedLocal.ps1 -Target Server -OrdinaryCreature -MobileMap 8`。Map选择只允许25/8，默认25；Map8只允许这个显式server入口。客户端没有地图flag，由真实44选择地图。
- 必须已有 `client/assets/maps/10008_quanzhoufuxi/navigation.json.gz` 和配套10008场景资源，以及支持GS105的既有 `maps_s.pak`。脚本不下载缺失资源；缺依赖或native probe失败则停止。
- 独立存档为 `runtime/saves-mobile-ordinary-creature-repeated-map8-v1`。首启注册新账号/角色；同目录只能重开同marker。marker profile必须为 `new-mobile-ordinary-creature-repeated-v1/fresh-mobile8-scene8-resource10008-gs105-v1`，schema/sourceSHA沿用原合同。旧25档不会迁移，勿改marker绕过检查。
- 服务端实际增加 `--mobile-map 8 --mobile-navigation <10008导航绝对路径>`，原projection与adventure-navigation仍用于独立目录/外观合同，不以它们冒充Map8导航。

这是 NEW fresh mobile8 / scene8 / resource10008 / GS105 business bridge：Hero连续移动，无普通NPC。不是运行中跨图传送，也不新增战斗。原25启动入口与保存目录保持不变。

本次仅Linux PowerShell AST/参数分支检查；未在Windows启动游戏。native DLL检查、不同DLL拒覆盖、构建失败退出和进程内PATH恢复均复用原启动器。若系统策略阻止脚本，按本机正常授权处理。
