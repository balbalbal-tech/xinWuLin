# Windows 实验性连续点击移动：双击入口

这是 `new-mobile-repeated-v1` 的独立本地验收入口。属于 NEW 有限移动规则，不代表原版 GS 移动已复原，也不是普通玩法或战斗入口。必须和同批 repeated Host/client 接线一起更新。

## 两次双击

1. 在 `D:\xinWuLin` 双击 `Start-MobileRepeated-Server.bat`。先关闭自己正在运行的普通、战斗或 onepath 服务端，避免同用 9001 端口；脚本不会结束其他进程。
2. 等窗口真正出现 `business-ui listening 127.0.0.1:9001`，再双击 `Start-MobileRepeated-Client.bat`。不要在服务端编译途中同时启动客户端。
3. 登录页应显示“NEW 连续点击有限验证”；首次注册测试账号并创建男侠 1011。此入口使用新存档，旧账号和角色不会自动复制。
4. 在附近无遮挡地面左键点击；到达后再点另一处，走动中换一个近目标，按空格主动停止，再点一次。记录是否能继续移动、是否出现断线或错误提示。不要用快速连点作为正常操作：服务端有限 FIFO 过载会拒绝并断开。
5. 退出客户端后重新打开，选择同一测试角色，检查能重新进入并再次移动。结束时关闭客户端，在服务端按 Ctrl+C。批处理窗口会保留错误信息，便于截图。

注意：当前没有自动服务端纠偏，客户端预测显示可能与服务端位置漂移；视觉到达不证明权威位置到达。只支持有限、无遮挡直线段，单段最大 256；战斗、观察者、跨障碍路径不在此验收范围。反馈时请带登录页/HUD、两端最后的错误信息及触发顺序。

## 路径和存档

- 代码根目录始终取 BAT 所在目录，不依赖命令行当前目录。
- 复用现有 `runtime/business-launcher.local.json` 中的 `Maps`、`Godot`；只读，不改写其内容，忽略其中的普通/战斗 `SaveDirectory`。
- 未配置 Maps 时依次检查根目录、`runtime`、`runtime/native-win64-business-01` 下的 `maps_s.pak`。
- 未配置 Godot 时检查仓库同级目录、`D:\Godot_v4.6.3-stable_mono_win64`、仓库内同名目录；每处先查 `_console.exe`，再查 GUI `.exe`。必须是已安装的 Godot 4.6.3 .NET x64。
- native 固定使用 `runtime/native-win64-business-01/business_lua.dll`，沿用官方 native ABI probe。现有 x64 Python 和 .NET SDK 8 仍需可用；不安装任何新软件。
- 唯一实验存档是根目录下的 `runtime/saves-mobile-repeated-v1`。首次会明确提示，由 Host 创建目录和 marker；后续自动检查并打开同一实验存档，不反复要求输入命令或审批。
- 已存在但缺 marker、schema/profile/source hash 不匹配的目录会被拒绝；不迁移、不覆盖、不重新标记普通、战斗、static、idle 或 onepath 存档。遇到冲突保留原目录并反馈，不要手改 marker 绕过校验。
- 若路径缺失，错误会指出具体位置；复用原有 Maps/Godot 设置或把文件放在上述位置即可，无需重新上传原始资源。PowerShell 策略阻止运行时应审查策略，脚本不会自动放宽策略。

## 参数来源与验收边界

已固定核对仓库 `74a3d55d` 的 `Start-Server.bat`、`Start-Client.bat`、`scripts/Start-BusinessLocal.ps1`、`Run-MobileBootstrapServer.ps1`、`Run-BusinessClient.ps1`、`Windows-BusinessCommon.ps1`。没有修改这些既有入口。

服务端沿用真实资源参数：`server-business/ModernLua/data/npc-learning`、`client/assets/maps/10025_quanzhou/navigation.json.gz`、`docs/mobile-bootstrap-godot/godot-static-projection.json`，仅 launch profile 切换为 `new-mobile-repeated-v1`。projection 文件本身仍保持 static source 契约，不改写 profile/hash。

客户端精确增加 `--business-world-profile mobile-decompressed-bootstrap-v1 --mobile-repeated-v1`，不混用 `--mobile-one-path-v1`。两端端口都是 9001。

脚本候选已做源文件/参数/路径/写入边界静态核对。当前准备环境无 PowerShell 或 Windows，未执行 BAT、PowerShell parser、Windows native probe 或 Godot 交互验收；上面的双击步骤是待本机验证清单，不是已完成截图验收的声明。
