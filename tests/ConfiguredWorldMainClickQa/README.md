# 真实 Main 左键接近攻击 QA

此目录保存 2026-10-29 已实际执行的 Main 输入 probe、只读真实 Move 端点观察器、透明 TCP observer 与独立 wire audit。不是游戏启动器，也不是无需资源的一键回放包。普通玩家继续使用仓库仅有的 `server.bat` / `client.bat`。

## 纯组件测试（不启动游戏）

.NET 8 SDK：`dotnet run --project EndpointTests/Endpoint.csproj -c Release`。
16 项覆盖实际请求唯一性、完整换行、错 epoch/revision、重复请求、预算、端点误差和非有限坐标。只编译这里的真实 `ObservedGroundMove.cs`；不以这些纯检查代替游戏测试。

## Main fixture 集成契约

需要独立 fresh 普通 All31Manual 地图 1 服务端、匹配的客户端/Shared/协议程序集、Godot 4.6.3 Mono 与 .NET 8 SDK、完整合法地图/角色/UI/字体资源，以及与实际运行匹配的配置和 RPC 参数。不得拷贝任意新 DLL 却借用历史 PASS。

在专用临时工作目录构造 `app/` 和 `inputs/`：本目录五个根 C#/场景/项目文件放 app；`Jianxia2.Client.dll`、`Jianxia2.Shared.dll`、`MobileWorldProtocol.dll`、`MobileAttributeProtocol.dll` 放相邻 inputs。项目的 HintPath 相对这些 inputs；Godot SDK 的 NuGet 源需指向你实际安装的官方 GodotSharp nupkgs，仓库不携带某台机器绝对路径。

先构建 fixture，并在 **assets 尚不存在时** 进行 fixture-only editor import。之后才独立复制真实资源树到 `app/assets`，必须每文件与原资源 SHA 相等、inode 独立、无任何软链/硬链；严禁之后再运行 editor import。旧 Client631 还需要与源 `.import` remap 一致的 12 个 UI ctex/12 个 md5 私有缓存。缓存/原资源/DLL/token/旧存档均不在此小包内。新 raw-PNG 产品另有自己的验收，不能借此结果跳过。

服务端使用新保存目录与两个不同 loopback 端口。透明 observer：
`python proxy.py --host-port <server-port> --listen-port <proxy-port> --output <fresh-wire.jsonl>`。
将客户端真实选项指向代理端口（不是直接服务端），并设置 `CLICK_MAIN_OUTPUT` 为新的观测目录、`CLICK_MAIN_WIRE` 为该真实 observer JSONL 的绝对路径。通过 Godot `--headless --path <app> --audio-driver Dummy -- <实际客户端选项>` 启动。

最后 `python audit.py <wire.jsonl> <client-output/result.json>`，并且独立核对 client `status=PASS`、14 个标签与 `expected.json` 完全同序。仅 wire audit 通过不证明输入；仅 UI 标签通过不证明真实协议链。

此目录不提供生产 token、固定端口或可绕过原 All31/资源门禁的开关。集成 supervisor 必须负责双锁、所有子进程组清理、fresh 保存、访问令牌日志脱敏、输入与私有资源前后哈希、实际 DLL 绑定和预算。已执行批次的界限为 2 GiB 私有输出、3 GiB 开始空闲/1 GiB reserve、300 秒总时限、60 秒资源 stage、90 秒引擎，Host/engine 各 2 GiB RSS/总 4 GiB。缺少任一输入就报告未运行，不伪造快照或关闭校验。

## 不改变的玩法与验收

源 map1 / spawn13186 / entity100013186 / prototype1087，Wulai 是既有模型占位。只能通过 SubViewport 的真实鼠标/键盘 InputEvent；不反射调用 Move/Attack，不设置位置或 HP。地面预接近读取 **真实发出的** Move 终点，保持原 0.08m 到达及 200ms 稳定；2m 仅是 fixture 后备停线，不是服务器攻击距离。

实际 target 点击前仍必须 >1.5m；原 picker 必须返回同一实体，且原 Portal/Npc 更高优先级不得命中；点击后必须出现新的真实 Move，服务器接触 <=1.5m 才可 Attack，HP100→75 同 life，ESC 后无第二击。所有角色/地图/源坐标及产品门禁保持不变。
