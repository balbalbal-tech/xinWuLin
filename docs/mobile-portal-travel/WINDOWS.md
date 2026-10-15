# Windows：手动验证跨图 25 ↔ 8

适用于已同时合入服务端 portal 与客户端 crossmap 的版本。仓库示例为 `D:\xinWuLin`，Godot 为 4.6.3 .NET x64。下面直接调用现有程序；也可用于核对启动参数；固定 Map8 启动器并不等于跨图入口。

前提：本机已有 .NET SDK、x64 Python、已验证的 `business_lua.dll` 及其配套依赖、实际 `maps_s.pak`；仓库已有 10025/10008 的模型与 `navigation.json.gz`。不下载资产、不迁移旧档。服务端和客户端各开一个 PowerShell 窗口。端口 9001 必须空闲。

## 双击跨图入口

资源与工具已配置后，先双击 `Start-MobileCrossMap-Server.bat`，等 `business-ui listening 127.0.0.1:9001`，再双击 `Start-MobileCrossMap-Client.bat`。脚本复用现有 native ABI 探测、Godot 4.6.3 .NET 路径与资产导入，首次创建独立 `runtime/saves-mobile-crossmap-v1`；不要预建目录或移动旧档进去。以后仍用这一对入口和同一目录，角色按存档地图恢复。初始地图25不代表每次强制回25。

下文长命令是可选的手动方式，示例另用 `saves-mobile-crossmap-playtest-v1`；两个目录是不同进度，不会互相迁移。不要同时启动两台占用9001的服务器。此批仅做 PowerShell 语法与参数分支检查，未在 Windows 实机启动。

## 先选对网络入口

拉取代码不会自动切换启动配置。两端必须选择同一项；以下入口不能混搭，也不能把旧存档 marker 改名来升级。

- **普通 `Start-Server.bat` / `Start-Client.bat`**：仍走原 Business/legacy 入口。服务端脚本保留原 combat-test 存档选择；不会启用下面的 mobile ordinary、NPC 移动或跨图功能。这里只说明旧入口，不要求进行战斗测试。
- **`Start-MobileRepeated-Server.bat` / `Start-MobileRepeated-Client.bat`**：`new-mobile-repeated-v1`，Hero 有限重复移动；不是 canonical ordinary NPC 入口。独立存档 `runtime/saves-mobile-repeated-v1`。
- **`Start-MobileOrdinaryRepeated-Server.bat` / `Start-MobileOrdinaryRepeated-Client.bat`**：`new-mobile-ordinary-creature-repeated-v1`，固定地图25，Hero 重复移动与 canonical NPC；不会自动跨图，也不启动 NPC walk-demo。独立存档 `runtime/saves-mobile-ordinary-creature-repeated-v1`。现有脚本已配好客户端参数。
- **walk-demo**：使用下面手动命令，但服务端 profile 改为 `new-mobile-ordinary-creature-walk-demo-v1`，`$Save` 改为全新的 `runtime/saves-mobile-npc-walk-demo-v1` 绝对路径，保留 `--mobile-map 25` 并删除整项 `--mobile-navigation`（此时 `--mobile-map 25` 是命令最后一行，也要删掉该行末的续行反引号）。客户端将 `--mobile-crossmap-v1` 替换为 `--mobile-npc-walk-demo-v1`，其余三个 profile 参数保留。这是固定地图25的有限 NPC 移动演示；不能与跨图参数同时启用。
- **crossmap**：直接使用下文完整命令，profile 为 `new-mobile-ordinary-creature-repeated-crossmap-v1`。启用真实25↔8往返、按保存地图恢复角色，以及各地图已配置的 canonical NPC。首次使用独立新档；以后用同一目录续玩。固定25/8或 ordinary-repeated 的档不会被自动迁入。

所有 mobile 客户端都需 `--business-world-profile mobile-decompressed-bootstrap-v1`；Repeated 另需 `--mobile-repeated-v1`，ordinary-repeated 再加 `--mobile-ordinary-creature-v1`，walk-demo/crossmap 最后分别加上各自参数。参数属于 Godot 命令的 `--` 之后，服务端 profile 名不能当客户端参数。客户端由44选择地图，不加自行猜测的地图 flag。

`Start-MobileOrdinaryRepeated-Map8-Server.bat` 是固定地图8新档入口，配对普通 ordinary-repeated 客户端，不启用跨图。传送门可视标记只是提示；是否跨图取决于双方 crossmap 配置与服务端实际接受的移动。所有 mobile 路线沿用下述 native/资源前提；测试只启动一对进程，避免9001端口冲突。

## 1. 启动独立新档与配对客户端

服务端窗口：修改/输入真实资源路径。`$Save` 首次必须不存在；重启时保留同一路径。不要预建空目录，不要改写 marker。

```powershell
Set-Location D:\xinWuLin
$Maps = Read-Host '实际 maps_s.pak 的绝对路径'
$Native = Read-Host '已验证 business_lua.dll 的绝对路径'
$Save = 'D:\xinWuLin\runtime\saves-mobile-crossmap-playtest-v1'
foreach ($p in @($Maps,$Native,'client/assets/maps/10025_quanzhou/navigation.json.gz','client/assets/maps/10008_quanzhoufuxi/navigation.json.gz')) {
    if (!(Test-Path -LiteralPath $p -PathType Leaf)) { throw "缺少资源：$p" }
}
python tools/modern_lua_business/probe_native.py --library $Native
if ($LASTEXITCODE -ne 0) { throw 'native ABI 检查失败' }
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Debug -m:1 --nologo
if ($LASTEXITCODE -ne 0) { throw '服务端编译失败' }
$Bin = 'server-business/Online/bin/Debug/net8.0'
$Adjacent = Join-Path $Bin 'business_lua.dll'
if (Test-Path -LiteralPath $Adjacent) {
    if ((Get-FileHash $Adjacent).Hash -ne (Get-FileHash $Native).Hash) { throw '输出目录有不同 native DLL；请人工核对，不覆盖' }
} else { Copy-Item -LiteralPath $Native -Destination $Adjacent -ErrorAction Stop }
$OldPath = $env:PATH
try {
    $env:PATH = (Split-Path $Native -Parent) + ';' + $OldPath
    dotnet "$Bin/Jianxia2.BusinessHost.dll" `
      --business-data 'server-business/ModernLua/data/npc-learning' `
      --maps $Maps --data-dir $Save --port 9001 `
      --adventure-navigation 'client/assets/maps/10025_quanzhou/navigation.json.gz' `
      --mobile-bootstrap-profile 'new-mobile-ordinary-creature-repeated-crossmap-v1' `
      --mobile-bootstrap-projection 'docs/mobile-bootstrap-godot/godot-static-projection.json' `
      --mobile-map 25 `
      --mobile-navigation 'client/assets/maps/10008_quanzhoufuxi/navigation.json.gz'
    if ($LASTEXITCODE -ne 0) { throw "服务端退出：$LASTEXITCODE" }
} finally { $env:PATH = $OldPath }
```

看到 `business-ui listening 127.0.0.1:9001` 后，在客户端窗口运行：

```powershell
Set-Location D:\xinWuLin
$Godot = 'D:\Godot_v4.6.3-stable_mono_win64\Godot_v4.6.3-stable_mono_win64_console.exe'
if (!(Test-Path -LiteralPath $Godot -PathType Leaf)) { throw '请将 Godot 路径改为本机实际 .NET 可执行文件' }
& $Godot --version
if ($LASTEXITCODE -ne 0) { throw 'Godot 无法启动' }
dotnet build client/Jianxia2.Client.csproj -c Debug -m:1 --nologo
if ($LASTEXITCODE -ne 0) { throw '客户端编译失败' }
& $Godot --headless --path client --editor --import --quit
if ($LASTEXITCODE -ne 0) { throw 'Godot 资产导入失败' }
& $Godot --path client res://Business/Business.tscn -- `
  --business-port 9001 --business-world-profile mobile-decompressed-bootstrap-v1 `
  --mobile-repeated-v1 --mobile-ordinary-creature-v1 --mobile-crossmap-v1
if ($LASTEXITCODE -ne 0) { throw "客户端退出：$LASTEXITCODE" }
```

注册此新档账号并创建角色。四个客户端 profile 参数必须一起使用；客户端不另加地图参数，地图由服务端44决定。独立存档 marker 的 profile 后缀是 `/portal25-8-radius2-v1`，固定25、固定8、旧 ordinary/repeated 档均不可直接使用。

## 2. 实际步行触发往返

用当前移动操作走到地图25入口 `(X≈30.77, Z≈79.62)` 附近2单位内；必须发生服务端实际接受的位置推进。目标为地图8 `(67.41, 7.60)`。地图8返回入口为 `(71.30, 4.71)`，目标地图25 `(32.96, 75.02)`。坐标是世界 X/Z，不是屏幕像素；本说明不承诺已有可见门模型或可点击传送按钮。

观察加载切换、角色恢复移动；地图8不应带入泉州普通NPC，返回25才重新发现它。自动半径2触发属于明确 NEW 临时玩法，不声称原 Script16 已实现。协议路径为43→44→45→42/82/56，客户端不自行改图或上传目标位置覆盖存档。

## 3. 在地图8退出并重开同角色

再次走到8，等角色已进入并可移动。先正常退出客户端，再在服务端窗口 Ctrl+C 停服。用步骤1的相同 `$Save` 和 `--mobile-map 25` 重启，登录原账号选原角色：应回到保存的地图8及保存位置。初始 map25 仅决定新建角色起点，不重置已保存角色。不要同时开两个服务端访问同一个存档目录。

## 出错时保留信息

- `mobile_bootstrap_save_profile_mismatch` / `mobile_portal_no_save_migration`：档案模式不符。首次测试另选不存在的目录；不要改 marker 或删除旧进度。
- `mobile_portal_both_navigation_required` / `mobile_portal_profile_navigation_required`：核对上述两个导航路径及资源版本，不拿一个地图文件代替另一个。
- `mobile_crossmap_profile_conflict` / 认证模式不匹配：核对双端是否都已更新，以及客户端四个参数是否齐全。
- `portal_transition:*` / `ordinary_unpublished_snapshot_shutdown`：保留服务端日志与该档，停止当前进程后从同档冷启动；不要让旧内存覆盖档案或手工改地图字段。
- `mobile_world_phase_timeout`：保留错误、当前地图及服务端日志，核对双端版本/资源；不要持续重发移动或绕过加载阶段。

本说明参数已对照当前解析器；已有 Linux Debug 编译和47项真实 TCP 检查。Windows 人工运行及完整视觉验收仍由本地验证，不把 TCP 通过当作画面通过。
