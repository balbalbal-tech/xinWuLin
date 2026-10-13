# Windows 双击启动

更新仓库后，在仓库根目录（例如 `D:\xinWuLin`）使用：

1. 双击 `Start-Server.bat`。等到服务端真正输出 `business-ui listening 127.0.0.1:9001`。
2. 再双击 `Start-Client.bat`。服务端窗口保持打开。
3. 结束时先退出客户端，再在服务端窗口按 Ctrl+C 正常停止。窗口最后会等待按键，错误不会一闪而过。

这两个入口会调用原有 `Run-BusinessServer.ps1` / `Run-BusinessClient.ps1`，仍按原流程增量构建、检查资源和导入 Godot。第一次运行或更新后可能需要等待；不要在构建尚未结束时重复双击同一个入口。

## 已固定的本次本机配置

- 仓库位置按 BAT 自身位置定位，路径带空格也可用，无需先打开终端或切目录。
- 服务端：端口 `9001`；启用 `EnableCombatTest`；按下面的选择规则使用独立战斗测试存档。不会把 `runtime\playtest-save-01` 默认当作战斗档。
- Native DLL：`runtime\native-win64-business-01\business_lua.dll`。
- `maps_s.pak` 依次尝试仓库根、`runtime`、上述 native 目录。
- Godot：优先在仓库同级的 `Godot_v4.6.3-stable_mono_win64` 目录寻找，再尝试 `D:\Godot_v4.6.3-stable_mono_win64` 及仓库内同名目录。优先 console.exe，也支持普通 exe；官方脚本仍核验版本必须为 4.6.3 .NET / mono。

若地图包或 Godot 不在这些位置，只在首次找不到时输入完整文件路径（不是目录，可带引号）。路径保存在已经被 Git 忽略的 `runtime\business-launcher.local.json`，以后直接双击。该文件只保存 `Maps` / `Godot` / `SaveDirectory` 路径，不存账号或密码；不要提交或分享个人配置。已保存路径失效会明确报错，修改相应路径或移除该本地配置后重新选择即可。

## 首次选择战斗测试存档

已有本机 `SaveDirectory` 配置时，只恢复该目录；目录搬移、丢失或 marker 不符会报错，不会悄悄切换或新建。可恢复原目录，或只删除本机 JSON 中的 `SaveDirectory` 设置后重新选择；不要编辑存档自身的 marker/world。

没有存档配置时，检查 `runtime` 的直接子目录：只有官方 v2 marker 且模式为 `combat-test` 的目录才列为候选（存档内容兼容性仍由官方服务端验证）。

- 找到一份：自动选择并记住，以后 `Resume` 同一份。
- 找到多份：列出完整路径，输入编号选择一次；不会猜最新的一份。
- 没有或不想选列表里的：输入 `E`，再输入另一份已有战斗测试存档目录（也支持仓库外/深层目录）。
- 没有战斗档且想开始新的测试：明确输入 `N`，才会由官方启动脚本新建独立的 `runtime\combat-test-save-01`。该目标必须不存在，已有任何文件或目录都不覆盖。创建成功后记住；后续恢复同一份，不会每次新建。启动检查在建档前失败时不会记住不存在的目录。
- 回车或 `Q` 取消，不启动、不建档。

普通/legacy 档不能直接用于 combat-test。普通档、角色和 marker 都保持原样；新测试档需新建本地测试账号/角色，不复制普通角色进度。希望保留普通角色进入测试需要另行支持的迁移方案，本入口不进行迁移。

## 缺依赖或启动失败

需要 Windows x64、x64 .NET 8 SDK、服务端所需 x64 Python（`python` 在 PATH 上）、Godot 4.6.3 .NET x64，以及原有地图资源和 Windows native DLL。入口不自动安装软件。BAT 使用 Windows 自带 PowerShell，不修改或绕过执行策略。若系统阻止 PowerShell 脚本执行，窗口会保留错误；请由用户按本机安全要求处理后再运行。

缺旧档、缺 marker、普通档与 combat-test 模式不符、损坏/不兼容存档都应停止。请保留错误信息并核对原档；不要修改 marker 或 world 文件。除了首次明确选择 `N` 后按官方流程建立独立新测试档，入口不会新建存档、重标记、删除数据、自动切换配置存档或终止占用端口的进程。9001 被占用时，检查之前的服务端是否仍在运行。

## 验证范围

新增的是启动薄封装，业务、技能、存档格式及原有三个 PowerShell 脚本均未修改。Linux PowerShell 下的语法及模拟行为测试不等于真实 Windows 双击或完整游戏启动验收；Windows cmd.exe / PowerShell 5.1、DLL加载、窗口与实际游戏仍需在本机确认。
