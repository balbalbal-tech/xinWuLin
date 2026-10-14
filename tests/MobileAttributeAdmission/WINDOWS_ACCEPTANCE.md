# Windows：独立 owner-HP85 fixture 自动验收

这是显式测试入口，不修改普通 BAT、不复用普通存档，也不是战斗功能或原 Player 调度。它启动真实 Host 和 Godot QA 场景，经真实 Checker.RunOnce、自身收件人路由、socket85 和原有 HP 标签/进度条，验证 `100/100 → 75/100`。只有客户端 decoder flag 不会产生 HP 变化；这个脚本同时启动 server-only fixture 控制端。控制文件不是 C2S 属性命令。

## 前提

- 本仓库已包含这次 owner-HP85 candidate；仅拿旧版本脚本不能补齐源码。
- Windows x64、.NET8 SDK、Godot4.6.3 mono/.NET 版及项目所需原资源已存在。脚本会构建 Debug harness/client，并运行 Godot资源导入；构建/导入错误原样保留，不自动安装依赖。
- 指定真实 `maps_s.pak` 文件。
- 指定现有 Windows native 目录，里面有项目所需 `business_lua.dll` 和依赖。Linux `.so` 不能替代。脚本不从不明来源获取 DLL，也不编译/安装 native 包。
- PowerShell5.1或更新版本。遵守机器现有脚本执行策略；脚本不更改系统安全设置。

## 启动

在 PowerShell 中设置以下实际路径后执行。GodotExe 必须是 exe 文件，不是安装目录；示例名称须以本机实际文件为准。

```powershell
$repo = 'D:\xinWuLin'
$godot = 'D:\Godot_v4.6.3-stable_mono_win64\Godot_v4.6.3-stable_mono_win64_console.exe'
$maps = 'D:\实际资源目录\maps_s.pak'             # 改成现有文件
$native = 'D:\实际Windows原生库目录'             # 改成含 business_lua.dll 的目录
$run = Join-Path $env:TEMP ('owner-hp85-' + [Guid]::NewGuid().ToString('N'))
& "$repo\tests\MobileAttributeAdmission\run-godot.ps1" `
  -RepoRoot $repo -GodotExe $godot -MapPackage $maps `
  -NativeLibraryDirectory $native -FreshRun $run -DotNetExe 'dotnet'
$LASTEXITCODE
```

也可用 `-FreshRun 'D:\独立测试输出\hp85-新编号'` 显式选择临时保存位置。FreshRun 必须为绝对路径且完全不存在；已存在就拒绝，绝不清空或重新使用。实际临时存档固定为 `FreshRun\host\save`。不要传普通游戏存档目录。整个 run 目录在成功/失败后均保留。

`-DotNetExe` 可传 dotnet.exe 的绝对路径。构建/资源导入默认各900秒；场景验收默认600秒，可通过 `-BuildTimeoutSeconds` 和 `-AcceptanceTimeoutSeconds` 调整。它是 headless 自动验收，不启动普通游戏入口或人工点击流程。

## 精确流程与输出

1. 构建 `tests/MobileAttributeAdmission` 和 `client/Jianxia2.Client.csproj`，Debug，单构建节点，关闭共享编译进程。
2. Godot headless editor导入该项目已有资源。
3. 启动 harness：`Jianxia2.BusinessHost.Tests.dll <RepoRoot> <MapPackage> <FreshRun/host> --serve`。Host自行创建独立存档，监听动态端口，写 `host/ready.json`，schema为 `owner-hp-fixture-qa-v1`。
4. Godot打开 `res://QA/OwnerHpWireAcceptance.tscn`，只在此QA入口使用 `--mobile-owner-hp-fixture-v1`。场景实际注册临时账号、创建/选择角色、完成45/42/82和原模型加载。
5. 场景在本次专有控制目录原子写 `command-1.json`，字段仅为实际owner `characterId`。服务器从本地控制契约触发一次固定HP75的已声明fixture；客户端不能通过网络命令选择HP值。
6. 核实 `client/report.json` 的PASS、100/100→75/100、bar fill0.75、Hero/actor引用保持、没有额外create/load，以及leave后属性scope清理。核实 `host/result-1.json` 的slot2/count0/cache75。
7. 写 `host/stop` 并等待自己启动的Host正常退出。失败/超时返回非零。finally只处理本次捕获的Process句柄，不按进程名杀任务，不停止别的Godot/Host，不删除日志/存档。

日志：FreshRun下 `build-harness.*.log`、`build-client.*.log`、`godot-import.*.log`、`host.*.log`、`godot-acceptance.*.log`。失败附 `launcher-error.txt`。先看对应stderr和report，不把只有进程启动或生成ready当验收通过。

## 验证范围

Windows脚本由Linux环境编写；实际Windows启动尚未执行。已使用微软官方PowerShell7.6.7 Linux发行包（SHA256核对）完成AST解析0错误、5组纯参数引用检查、3组危险字符拒绝检查；实测Linux平台守卫返回1且不创建run目录、不启动子进程。这些检查只证明语法/所测逻辑，不等于Windows native DLL加载、路径行为、资源导入或Godot验收。

场景即便PASS，也只证明显式fixture的真实网络及engine/widget链，不证明战斗、玩家持久HP、原Player机会或原调度。headless报告明确 `visualPixelInspection=false`，不是截图/像素外观验收。mobile85没有wire epoch；同GUID重建后的任意旧裸包不可由解码器识别。生产侧靠同gate、捕获owner/selection和有序enqueue防止旧发送。
