# Windows 本机 Business 试玩启动候选

状态：这是独立的源码启动补丁，不是经过 Windows 实机验证的发布版。它不附带 DLL，不会下载/安装编译器。已有本地助手在编译 DLL 或修改启动脚本时，请先比较差异，再选择采用；不要覆盖其成果。

## 先决条件

1. 先应用原始运行资源的字节保留修复，并通过其源码/资源 SHA-256 检查。不要对受保护 Lua/TXT/JSON 等资源做全局换行或编码转换；本补丁没有修改 `.gitattributes` 和这些资源。
2. Windows x64、x64 PowerShell、.NET SDK 8、Godot **4.6.3 .NET (mono) x64**、Python **3.12+ x64**。
3. 已安装 Visual Studio 2022 C++ 工具及 Windows SDK。打开 **x64 Native Tools Command Prompt for VS 2022**。本脚本支持这个 MSVC 构建路径；不宣称其他工具链已验证。
4. 自行准备官方原始源码包 [lua-5.5.1.tar.gz](https://www.lua.org/ftp/lua-5.5.1.tar.gz)。构建器只接受该归档，检查官方 SHA-256：`1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce`。不接受未校验解压目录或第三方 DLL。
5. 准备你的真实 `maps_s.pak` 路径。该文件不在本源码仓库内；下面不猜测它在哪个盘。

这是重建后的新本机服务，不启动原版 GS、原版 Lua 4 VM 或旧 NPC16。账号仅用于本机试玩，请勿复用真实账号密码。

## 1. 在 x64 Native Tools 命令行构建新 DLL

以下假定仓库在 `D:\xinWuLin`，若实际不同请替换。归档路径必须替换为真实路径，输出目录必须尚不存在：

```bat
cd /d D:\xinWuLin
python tools\modern_lua_business\build_native_windows.py --archive "C:\实际目录\lua-5.5.1.tar.gz" --output "D:\xinWuLin\runtime\native-win64-business-01"
```

成功时会得到 `business_lua.dll`、`build.json`、`probe.json`、`compiler.log` 及 Lua 许可证/说明。Lua 核心以私有代码编进这一个 DLL；没有另一个 `lua55.dll` 依赖。三个新桥接 C 文件只改平台导出宏，不改变函数、Lua ABI 或业务规则。

`compiler.log` 按原始字节保存 MSVC 的标准输出和错误输出，包括非 UTF-8 的本地化诊断；查看时应使用对应的 Windows 代码页。编译失败也会保留日志并停止，不继续探测 DLL。

构建后自动检查 x64 PE、当前托管代码全部 P/Invoke 导出、`Lua 5.5.1` 和四个桥接 API 版本。该检查不是完整 Lua 回调、Windows TCP 或图形试玩验收。失败时查看日志，修正后使用新的输出目录；不要用失败产物继续。

## 2. PowerShell 窗口一：启动当前服务

```powershell
Set-Location D:\xinWuLin
.\scripts\Run-BusinessServer.ps1 -Maps "C:\实际目录\maps_s.pak" -NativeLibrary "D:\xinWuLin\runtime\native-win64-business-01\business_lua.dll" -SaveDirectory "D:\xinWuLin\runtime\playtest-save-01" -Port 9001
```

等待输出 `business-ui listening 127.0.0.1:9001`。保持这个窗口打开。存档目录必须是新的独立目录；后续继续同一试玩存档时添加 `-Resume`。脚本不会导入历史玩家，不会生成测试奖励或 QA 种子。首次运行可能因 NuGet 还原依赖需要联网；失败后不会启动旧二进制。

服务项目是 `server-business/Online/Jianxia2.BusinessHost.csproj`。启动参数对应当前普通玩家试玩配置：新建角色/泉州导航、新手主线、城市任务、训练、武师、普通成长、狩猎、制作和仓库。开启的是明确标记的重建临时规则，不是声称与原版 GS 完全等价。

如果 Host 输出目录已有不同的 `business_lua.dll`，脚本会停止，不自动覆盖。先确认是否为本地助手的成果，再由你决定保留哪一个。端口占用也会停止，不杀死其他服务、不修改防火墙、不开放远程访问。

## 3. PowerShell 窗口二：启动当前客户端

```powershell
Set-Location D:\xinWuLin
.\scripts\Run-BusinessClient.ps1 -Godot "C:\实际目录\Godot_v4.6.3-stable_mono_win64_console.exe" -Port 9001
```

它显式打开 `res://Business/Business.tscn`，把 `--business-port 9001` 传给客户端。项目默认 Main 场景及旧 `Run-Server.ps1` / `Run-Client.ps1` 仍保持原有语义，不要拿旧脚本代替这里的新入口。

在登录界面注册一个全新的本机账号，创建角色后进入泉州。退出客户端后，在服务窗口用 Ctrl+C 正常停止；重新运行使用同一 SaveDirectory 并添加 `-Resume`。不要把 QA 存档、原版 GS 存档、别的开发分支存档混入该目录。

若组织策略禁止 PowerShell 脚本运行，请按本机管理规则处理，不要为了试玩关闭系统安全限制。

## 需要 Windows 实机继续核验

- MSVC 构建成功、`probe.json` 全部通过。
- 当前托管 Host 和 Godot .NET 客户端均构建/导入成功。
- 服务资源哈希检查和 loopback 监听成功。
- 新账号注册、角色创建、进入泉州、一次正常任务交互。
- 客户端退出、服务正常停止、`-Resume` 后能恢复同一角色。

## 本源码候选的验证范围

- 已完成的 Linux x64 原生回归：business 桥保护调用、生命周期、对话、经济与转移 ABI；wanted 35,748 项检查；growth 7,014 项断言；warrant 6,943 项断言。使用 ASan/UBSan；LeakSanitizer 未运行。
- Linux 库加载探针解析了当前托管代码的全部 30 个 cdecl 导出，检查 `Lua 5.5.1` 和四个 API 版本。该探针只做加载、符号解析和纯版本查询，未执行 Windows DLL 或游戏回调。
- 静态检查确认三个 C 文件仅增加平台导出宏；原资源、`.gitattributes`、旧启动脚本和默认场景未改。Python mock 回归覆盖编译成功/失败时非 UTF-8 日志字节保留及失败中止；mock 不会生成 DLL。
- **NOT RUN：Windows/MSVC 编译、Windows DLL 加载、PowerShell 解析与脚本运行、Windows .NET Host 构建/启动、Windows Godot 导入/渲染/登录/创建角色/恢复存档。没有已生成或已验证的 Windows DLL。**
- `.NET SDK 8`、`win-x64`、VS 目标环境变量和 Godot 版本字符串检查只做入口筛查，不能证明实际编译器版本、所选 SDK 或 Godot 可执行文件的架构兼容性；这些仍须在实际 Windows 工具链上核验。

上述证据摘要随本指南发布，不依赖额外的验证 JSON 文件。Linux 和 mock 通过均不能替代 Windows 实机验收。源码检查入口为 `python tools/windows_playtest/check_static.py <未应用本补丁的基线目录>`，它也不运行 PowerShell、MSVC 或 Godot。

参考：[Lua 官方下载与校验值](https://www.lua.org/ftp/)、[Lua 5.5 官方构建说明](https://www.lua.org/manual/5.5/readme.html)、[MSVC C11 编译选项](https://learn.microsoft.com/en-us/cpp/build/reference/std-specify-language-standard-version?view=msvc-170)。

## 与本地助手修改合并（不要整目录覆盖）

本补丁只有三个已有文件变更：`server-business/ModernLua/native/business_lua.c`、`wanted_lua.c`、`growth_lua.c`。每个文件的精确旧行均为：

```c
#define EXPORT __attribute__((visibility("default")))
```

替换为：

```c
#if defined(_WIN32)
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif
```

如果本地已经有等效导出支持，保留本地实现即可；如果前像不相同，先人工比较，不能强行套补丁。不得改动周围回调签名、整数/浮点类型、VM 或业务函数。新增构建器和脚本如果同名已存在，也先对比，不覆盖。发布端检查的基线不能证明用户本地仓库尚无改动。

补丁仅含 10 个文件：以上三个 C 文件，以及 `scripts/Run-BusinessClient.ps1`、`scripts/Run-BusinessServer.ps1`、`scripts/Windows-BusinessCommon.ps1`、`tools/modern_lua_business/build_native_windows.py`、`tools/modern_lua_business/probe_native.py`、`tools/windows_playtest/check_static.py` 和本指南。没有 DLL、存档或云端运行日志。
