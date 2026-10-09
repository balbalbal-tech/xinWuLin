# Windows 本机 Business 试玩启动候选

状态：这是独立的源码启动补丁，不是经过 Windows 实机验证的发布版。它不附带 DLL，不会下载/安装编译器。已有本地助手在编译 DLL 或修改启动脚本时，请先比较差异，再选择采用；不要覆盖其成果。

## 先决条件

1. 先应用原始运行资源的字节保留修复，并通过其源码/资源 SHA-256 检查。不要对受保护 Lua/TXT/JSON 等资源做全局换行或编码转换；本补丁没有修改 `.gitattributes` 和这些资源。
2. Windows x64、x64 PowerShell、.NET SDK 8 x64、Godot **4.6.3 .NET (mono) x64**、Python **3.12+ x64**。SDK 8 包含对应 .NET 8 运行时，可与现有 .NET 10 并存，无需卸载 .NET 10，通常也不必再单独安装运行时 8。用 `dotnet --list-sdks` 和 `dotnet --list-runtimes` 核对 8.x SDK 与 `Microsoft.NETCore.App 8.0.x`；脚本检查已安装 SDK 8 不等于实际选用了 SDK 8，另在仓库目录运行 `dotnet --version` 查看当前选择，不要盲目覆盖已有 global.json。Godot 4.6.3 .NET 可解压到独立目录，与已有 4.7.2 并存；保留整个解压目录，普通版或其他版本不能替代启动脚本要求的版本。
3. 已有可用的 MSVC x64 C++ 工具及 Windows SDK，打开相应的 **x64 Native Tools Command Prompt**。Visual Studio 2022 是文档参考工具链，不是代码强制的版本：构建器只检查 `VSCMD_ARG_TGT_ARCH=x64`、PATH 能找到 `cl.exe`，且 `CL` / `_CL_` 没有覆盖项；不调用 vswhere，也不检查 Visual Studio 或 MSVC 版本号。较新工具链（如已有 VS18.8/MSVC19.51）满足这些条件即可进入构建，无需仅因文档标签再安装 VS2022；是否能成功构建并通过探针仍需实际核验，不宣称已验证。
4. 自行准备官方原始源码包 [lua-5.5.1.tar.gz](https://www.lua.org/ftp/lua-5.5.1.tar.gz)。构建器只接受该归档，检查官方 SHA-256：`1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce`。不接受未校验解压目录或第三方 DLL。
5. 准备你的真实 `maps_s.pak` **文件**路径，不是其所在目录。该文件不在本源码仓库内；下面不猜测它在哪个盘。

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

等待 **Host 实际输出** `business-ui listening 127.0.0.1:9001`；脚本预先打印的 `Wait for ...` 提示不代表已经监听成功。保持这个窗口打开。存档目录必须是新的独立目录；后续继续同一试玩存档时添加 `-Resume`。脚本不会导入历史玩家，不会生成测试奖励或 QA 种子。首次运行可能因 NuGet 还原依赖需要联网；失败后不会启动旧二进制。

服务项目是 `server-business/Online/Jianxia2.BusinessHost.csproj`。启动参数对应当前普通玩家试玩配置：新建角色/泉州导航、新手主线、城市任务、训练、武师、普通成长、狩猎、制作和仓库。开启的是明确标记的重建临时规则，不是声称与原版 GS 完全等价。

如果 Host 输出目录已有不同的 `business_lua.dll`，脚本会停止，不自动覆盖。先确认是否为本地助手的成果，再由你决定保留哪一个。端口占用也会停止，不杀死其他服务、不修改防火墙、不开放远程访问。

## 3. PowerShell 窗口二：启动当前客户端

```powershell
Set-Location D:\xinWuLin
.\scripts\Run-BusinessClient.ps1 -Godot "C:\实际目录\Godot_v4.6.3-stable_mono_win64_console.exe" -Port 9001
```

它显式打开 `res://Business/Business.tscn`，把 `--business-port 9001` 传给客户端。项目默认 Main 场景及旧 `Run-Server.ps1` / `Run-Client.ps1` 仍保持原有语义，不要拿旧脚本代替这里的新入口。

在登录界面注册一个全新的本机账号，创建角色后进入泉州。退出客户端后，在服务窗口用 Ctrl+C 正常停止；重新运行使用同一 SaveDirectory 并添加 `-Resume`。不要把 QA 存档、原版 GS 存档、别的开发分支存档混入该目录。客户端、服务端、桥接源码及资源应来自同一提交，并保留当前脚本的完整普通试玩参数，不混入 QA 种子。

升级或回退前，先退出客户端、用 Ctrl+C 完全停服并等待进程退出，再将 **整个 SaveDirectory** 复制到另一个新备份目录，记录源码提交、DLL 哈希和启动参数。不要只备份单个角色文件，也不要让两个服务共用同一存档。`-Resume` 的标记检查不保证跨版本兼容；已学新技能的新存档不要交给旧严格版本。回退应使用旧版本配套的升级前完整备份，没有兼容备份时使用新试玩目录，保留现有存档，不用清空存档或覆盖本地改动来排错。

若组织策略禁止 PowerShell 脚本运行，请按本机管理规则处理，不要为了试玩关闭系统安全限制。

## 需要 Windows 实机继续核验

- MSVC 构建成功、`probe.json` 全部通过。
- 当前托管 Host 和 Godot .NET 客户端均构建/导入成功。
- 服务资源哈希检查和 loopback 监听成功。
- 新账号注册、角色创建、进入泉州、一次正常任务交互。
- 客户端退出、服务正常停止、`-Resume` 后能恢复同一角色。

## 本源码候选的历史验证范围

- 已完成的 Linux x64 原生回归：business 桥保护调用、生命周期、对话、经济与转移 ABI；wanted 35,748 项检查；growth 7,014 项断言；warrant 6,943 项断言。使用 ASan/UBSan；LeakSanitizer 未运行。
- Linux 库加载探针解析了当前托管代码的全部 30 个 cdecl 导出，检查 `Lua 5.5.1` 和四个 API 版本。该探针只做加载、符号解析和纯版本查询，未执行 Windows DLL 或游戏回调。
- 静态检查确认三个 C 文件仅增加平台导出宏；原资源、`.gitattributes`、旧启动脚本和默认场景未改。Python mock 回归覆盖编译成功/失败时非 UTF-8 日志字节保留及失败中止；mock 不会生成 DLL。
- **NOT RUN：Windows/MSVC 编译、Windows DLL 加载、PowerShell 解析与脚本运行、Windows .NET Host 构建/启动、Windows Godot 导入/渲染/登录/创建角色/恢复存档。该轮候选验证没有生成或验证 Windows DLL；后续用户报告见下节。**
- `.NET SDK 8`、`win-x64`、VS 目标环境变量和 Godot 版本字符串检查只做入口筛查，不能证明实际编译器版本、所选 SDK 或 Godot 可执行文件的架构兼容性；这些仍须在实际 Windows 工具链上核验。

上述证据摘要随本指南发布，不依赖额外的验证 JSON 文件。Linux 和 mock 通过均不能替代 Windows 实机验收。源码检查入口为 `python tools/windows_playtest/check_static.py <未应用本补丁的基线目录>`，它也不运行 PowerShell、MSVC 或 Godot。

参考：[Lua 官方下载与校验值](https://www.lua.org/ftp/)、[Lua 5.5 官方构建说明](https://www.lua.org/manual/5.5/readme.html)、[MSVC C11 编译选项](https://learn.microsoft.com/en-us/cpp/build/reference/std-specify-language-standard-version?view=msvc-170)。

## 后续用户报告：Windows 原生桥里程碑（2026-10-09）

用户提供了在较新 Visual Studio x64 MSVC 环境中成功构建桥接 DLL 的输出；探针报告 Lua 5.5.1、30 个托管引用导出解析成功，以及四个 API 版本均为 1。报告的 `business_lua.dll` SHA-256 为 `3d856fc427ced22f8ab8d168a1cfa08eb79d9a0993583d5a74b32e3660a65211`。

这是 **用户报告的构建、加载、符号解析和纯版本查询通过**，未由云端独立复现；`gameplayTested=false`。它不证明游戏回调、Windows .NET Host、PowerShell 服务启动或 Godot 导入/登录/玩法/恢复存档通过，后续服务启动遇到下节所述资源哈希故障，尚不能据此判定服务或客户端验收通过。上节保留原候选验证的历史 NOT RUN 范围，不应将其读成此后从未生成 Windows DLL。

## 已定位的 uplevel.txt 换行故障与单文件恢复

2026-10-09 用户报告 `server-business/Online/WantedCombat/ExperienceSources/settings/uplevel.txt` 为 1484 字节，SHA-256 `9192b5caf83337289eaa926e74922ca286cc83eee4c1c6dc4b5e613aaa3e03c0`。云端按已核对原始文件做纯字节 LF→CRLF 变换，得到完全相同的长度和哈希；原始 LF 文件为 1383 字节，SHA-256 `48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511`。这是该文件字节问题的定位，不是 Windows 服务或玩法通过。

仓库 `.gitattributes` 已有该精确路径的 `-text` 规则。它告诉 Git 在检入/检出时不做换行转换，不会追溯改写已存在的工作树文件，也不约束编辑器或解压程序。仅凭这个故障不能确定转换发生在哪一步，更不能断言用户的 Git 配置。可在仓库目录只读运行 `git check-attr text -- server-business/Online/WantedCombat/ExperienceSources/settings/uplevel.txt`；预期 `text: unset`，不符时先检查实际属性来源，不改全局配置。[Git 官方属性说明](https://git-scm.com/docs/gitattributes)

先退出客户端、确认服务已停止。在仓库根目录的 PowerShell 中执行以下单文件恢复；它只接受上述已确认故障哈希，变换后必须精确匹配原始哈希，先在 `runtime` 唯一目录备份并核对，再替换目标。其他字节差异一律停止；原件已正确时不写入。不使用文本解码/重编码，不弱化服务校验，不全仓转换，不删除存档。

```powershell
@'
from pathlib import Path
import hashlib, os, tempfile
p = Path("server-business/Online/WantedCombat/ExperienceSources/settings/uplevel.txt")
good = "48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511"
bad = "9192b5caf83337289eaa926e74922ca286cc83eee4c1c6dc4b5e613aaa3e03c0"
sha = lambda b: hashlib.sha256(b).hexdigest()
raw = p.read_bytes()
if len(raw) == 1383 and sha(raw) == good:
    print("Already exact original bytes; no changes.")
    raise SystemExit(0)
if len(raw) != 1484 or sha(raw) != bad:
    raise SystemExit("Unexpected input hash/length; stopped without writing.")
fixed = raw.replace(b"\r\n", b"\n")
if len(fixed) != 1383 or sha(fixed) != good:
    raise SystemExit("Restored bytes do not match original; stopped without writing.")
Path("runtime").mkdir(exist_ok=True)
backup = Path(tempfile.mkdtemp(prefix="uplevel-recovery-", dir="runtime"))
with (backup / "uplevel.before.bin").open("xb") as f:
    f.write(raw)
if (backup / "uplevel.before.bin").read_bytes() != raw:
    raise SystemExit("Backup verification failed; original untouched.")
staged = backup / "uplevel.restored.tmp"
with staged.open("xb") as f:
    f.write(fixed)
if sha(staged.read_bytes()) != good or p.read_bytes() != raw:
    raise SystemExit("Staged bytes or current file changed; stopped before replacement.")
os.replace(staged, p)
if sha(p.read_bytes()) != good:
    raise SystemExit("Post-write verification failed; preserve backup and investigate.")
print("Restored exact original bytes. Backup:", backup)
print("SHA256:", good)
'@ | python
```

这次失败前启动脚本已经创建了 `playtest-save-01` 及 marker；确认恢复后的哈希正确，再用原来的完整服务命令追加 `-Resume` 重试，不清空该目录，也不重新创建或伪造 marker。其他新目录首次启动仍不加 `-Resume`。继续等待 Host 实际监听输出后再开客户端；若出现其他资源哈希错误，保留错误并逐项核对，不批量转换。

上述恢复逻辑仅在 Linux 的独立小型字节夹具中检查过：已知 CRLF、原件幂等、未知内容拒绝、同长度篡改拒绝及备份保真。没有替用户在 Windows 执行恢复。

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
