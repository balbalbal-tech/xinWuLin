# 统一分支 Windows 构建与启动草案

状态：统一集成分支仍在准备，本说明不是已验证安装包，也不代表 Windows 已编译或运行通过。以下命令只是交付后使用的 PowerShell 模板，本轮没有在用户电脑执行任何命令，没有启动游戏。计划分支为 checkpoint/unified-config-development-20261023，目前尚未发布；统一提交号由集成完成后填写，不使用任一单路 checkpoint 代替完整交付。

## 1. 保留现有资源与启动输入

- 使用已存在的新武林源码目录，以及现有 Godot .NET 版执行文件。旧 Unity 仓库只提供已有美术资源，不作为服务器配置权威。
- 保留已有 GS 仓库/提取目录。地图配置来源是 balbalbal-tech/gs 的已钉住源数据，不是 worlddb.bin；不要运行旧 GS 可执行文件。source-world JSON 的 looseFiles 中每条绝对路径和摘要，仍须指向现有、已核实的原 GS 文件。仓库地址本身不能代替提取好的输入文件。
- 沿用 maps_s.pak、Godot 地图/角色资源目录、两套导航输入、projection JSON、visual catalog 和 visual evidence。不要用客户端 navigation.json.gz 随意替换 Host 已钉住的 mobile-navigation；每个参数沿用当前对应文件。
- 沿用当前独立 source-display 存档目录及其身份标记。不要把 legacy demo、普通任务或其他 profile 的存档目录混用。不要通过删标记、改哈希或改坐标绕过失败。
- 现有路径在本工作区无法替用户确认，因此所有 <…> 必须由现启动配置中的实际值替换，不提供虚构盘符或凭据。

## 2. 构建统一源码

需要已有 .NET 8 SDK 与匹配工程的 Godot .NET 工具链。普通非 .NET Godot 不适用。先由集成确认所有分支改动已合在同一源码树；不要整文件覆盖冲掉其他路。

```powershell
Set-Location '<统一源码根目录>'
dotnet build .\server-business\Online\Jianxia2.BusinessHost.csproj -c Debug
dotnet build .\client\Jianxia2.Client.csproj -c Debug
# 可选纯移动组件测试，不是实机验收：
dotnet run --project .\tests\SourceOwnerMotion\SourceOwnerMotion.Tests.csproj
```

任何构建失败都先停止启动流程。技能/装备的 EmbeddedResource JSON 会编入程序集：只替换 JSON 而不重编译，不会更新已编译程序。Host 装备三项嵌入、技能目录嵌入和客户端技能配置嵌入必须保留在各自 csproj；具体累计资源数以最终合并结果为准。地图 runtime binding/population 是显式外部配置引用，不等于技能嵌入资源热加载。

不要使用根 README 中的 scripts/Run-Server.ps1、run-server.sh 或 server/Program.cs 作为此次入口；README 已把它们标为历史 legacy demo。

## 3. 地图配置：原路径或可选新 population 引用

不加 populationCatalog 时，当前 Host 继续原 GS 配置路径；不是缺了此项就不能启动，也不是引入它就自动激活 693 张地图。

已有有效 schema-2 source-world 启动 JSON 时，可用地图工具生成另一个新文件，保留原文件：

```powershell
python .\tools\source-population-config\prepare_launch.py `
  --original '<尚未含 populationCatalog 的 schema-2 启动JSON>' `
  --catalog '<绝对路径\source-populations-v1.manifest.json>' `
  --output '<新的启动JSON路径，文件必须不存在>'
```

manifest 及其所有 map/template JSON 分片必须一起保留。工具核对字节数、哈希和 runtimeMapBinding 配置摘要，不启动游戏。旧 schema 配置必须先沿用 tools/source-map-runtime-bindings/prepare_launch.py 的既有迁移配方，不能只手写 launchSchemaVersion=2。

已发布目录默认没有增加怪物数量。若明确采用 NEW 数量策略，使用 compile.py 的 --runtime-policies 重新生成目录；不要直接修改分片后绕过 manifest。更改计划可能改变 expectedPlanSha256、public contract 和存档身份；须完成配套配置/合同身份准备，不能把旧摘要删掉，也不能假设沿用旧存档必定合法。移动开关本身不需要改变这些身份。

## 4. 当前 Host 真实入口

入口是 server-business/Online/Program.cs → BusinessEntry.RunAsync。以下是参数模板，值从当前 source-display 启动配置沿用；已有启动包装器可保持不变，只替换统一构建产物与需要的新 source-world JSON 路径。

```powershell
$HostArgs = @(
  '--mobile-bootstrap-profile', 'NEW-GS105-source-display-v1',
  '--mobile-bootstrap-projection', '<原 projection JSON绝对路径>',
  '--mobile-source-world-config', '<所选 source-world JSON绝对路径>',
  '--business-data', '<现有业务源目录>',
  '--maps', '<原 maps_s.pak绝对路径>',
  '--data-dir', '<独立 source-display 存档绝对目录>',
  '--adventure-navigation', '<原 adventure-navigation路径>',
  '--mobile-navigation', '<原 mobile-navigation绝对路径>',
  '--mobile-map', '<沿用25或8>',
  '--port', '<沿用端口>'
)
dotnet run --no-build --project .\server-business\Online\Jianxia2.BusinessHost.csproj -c Debug -- @HostArgs
```

可选 --mobile-source-world-contract-out 必须指向新的绝对输出路径，不能覆盖当前合同来强行掩盖客户端不匹配。所需的配置、导航、原 GS 输入缺失或摘要错误时应先修正部署输入，不能切换 legacy demo 冒充新入口。

## 5. Godot 客户端参数

沿用现有 Godot .NET 可执行文件、client 工程与 Business 场景入口、连接地址和资源设置。现存场景为 client/Business/Business.tscn；不要凭本草案另造一个未核实启动脚本。传给游戏的 source 参数是：

```text
--business-world-profile mobile-decompressed-bootstrap-v1
--mobile-bootstrap-profile NEW-GS105-source-display-v1
--mobile-source-world-contract <匹配Host的public contract绝对路径>
--mobile-source-visual-catalog <原visual catalog绝对路径>
--mobile-source-visual-evidence <原visual evidence绝对路径>
```

连接参数继续使用现启动配置，不在本草案中猜名称、地址或账号密码。不要额外添加 --mobile-repeated-v1、战斗 demo 或其他旧 --mobile-* 参数；source 入口自动设置 repeated movement，严格解析器会拒绝混合 profile。

## 6. 移动新适配：默认关闭与显式启用

默认不设置 SOURCE_OWNER_MOTION_V1，使用原 47/49 移动路径。启用必须先更新双方程序，然后在 Host 和实际 Godot 客户端各自启动进程的环境里设置：

```powershell
$env:SOURCE_OWNER_MOTION_V1 = '1'
# 仅客户端可选；默认2米，合法范围0.25–4，使用小数点：
$env:SOURCE_OWNER_MOTION_SEGMENT_METRES = '2'
```

两个启动终端都需设置第一项；只在构建终端设置不会影响已运行的编辑器或另一终端。若通过 Godot 编辑器启动，编辑器必须从正确环境重新启动或由现有包装器传递变量。不需要修改系统级永久环境变量。

新行为是在服务端确认当前短段完成后执行最后一次点击，显式停止才发 tagged stop。它不承诺已通过“不回弹、不掉线”实机验收。Host 仍执行碰撞和导航校验，不信任客户端坐标。

故障时正常关闭双方，将两个启动环境中的 SOURCE_OWNER_MOTION_V1 设为 '0' 或移除，再用相同新程序、source profile、合同和存档重启。无需删除存档、改存档或变更地图身份。关闭移动适配不等于回退其他新配置，也不是旧二进制降级保证。

## 交付前仍需由集成闭合

填写统一提交号；保留 BusinessServer.cs 的技能构造加载和移动接线；保留地图与移动对 MobileBootstrap.cs 的双方修改，以及项目中的全部资源引用。本截止版本不含后续 Tumo reader 迁移，相关测试依赖修复属于后续独立批次；对已发布 Root/ConfiguredCost 的 54 个相关项目静态抽查未发现直接链接缺依赖，不代表全部项目构建通过。当前没有运行构建、测试或游戏，用户尚不需要开始验收。
