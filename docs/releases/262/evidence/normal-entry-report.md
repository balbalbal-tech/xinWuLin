# 262-current-r2 正常启动入口核验

结论：PASS。最终 33 项验收断言通过；没有修改 生产源码或生产程序集。

## 验证身份

- 候选：262-current-r2-entrypoint-physics，177 路径 manifest e1c22b6cf6867b06295d0597226a2ccf20299deda67c023e34306625a709897b。
- Host DLL：253f4d4e271117897f45cc3c4001fbf799316244e3732c46d356baff8e030294。
- Shared DLL：de121a20e69042bda68a44f8d7d1f393cd96da2a560f87ee2f76e3296c6425b8。
- Client DLL：a60199d6b50ed4a550c8a21f94c471973b0f875fc8730706dd540f069018c23b。
- 完整 DLL/PDB SHA 在 normal-entry-binaries.json。Godot 观察器核对实际加载 Client/Shared 的 MVID 与对应磁盘 DLL，一致后才测试。
- 使用项目现有 dotnet8 与官方 Godot 4.6.3 Mono（7d41c59c4），DOTNET_PROCESSOR_COUNT=2。

## 正常服务端入口

执行的是实际 `dotnet Jianxia2.BusinessHost.dll`，即 Program → BusinessEntry，不是测试内构造 BusinessServer。

- --help 正常退出 0，包含 --configured-equipment-combat-admission ABSOLUTE_JSON。
- 非法 JSON、未知 JSON 字段、相对路径、缺少参数值、重复 admission、不支持的 profile、离线 import 与 admission 混用，7 类均非零退出。
- 每个失败案例启动前后隔离目录文件哈希完全相同；通过内核 TCP/TCP6 监听表观察独立指定端口，没有监听，也未出现监听日志。
- 有效 admission 使用已停止的 current46/world56 A 测试世界克隆。账号和角色来自该测试既有真实 TCP 注册/正常创建流程。仅修改 admission.SaveDirectory 指向克隆；所有账号、角色、模板、来源和限制字段逐字段等值，没有放宽授权。
- 实际进程只监听 127.0.0.1，真实 Godot 认证成功；省略 admission 时普通认证仍成功，客户端要求配置战斗能力则被拒绝。
- 两个最终服务端进程均以 SIGINT 正常退出 0。

## 实际 Godot Business 场景

先在未改 project.godot 的隔离客户端执行真实 Business/Business.tscn，headless 正常退出 0、无 ERROR。

随后使用独立观察器程序集加载同一个生产 Business 场景，读取状态，触发现有 GameUi.Authenticate 事件。实际 Networking 实例完全由生产 BusinessMain.MobileAuthenticate → CreateMobileClient 创建；观察器不构造 BusinessServer 或 MobileBootstrapClient，也不改它们的状态。观察器仅为 Godot 注册所引用的未修改生产程序集脚本元数据，并在退出时释放场景。

14 类配置覆盖：

1. 默认关闭。
2. CLI true。
3. CLI false。
4. 场景导出属性 true。
5. CLI false 覆盖场景导出 true。
6. 非法 boolean。
7. 重复 flag。
8. 缺少 flag 值。
9. 不支持的 client profile。
10. 导出 true 不能绕过不支持的 profile。
11. 缺 equipment-crossmap 前置。
12. 缺 multicorner 前置。
13. 缺 repeated 前置。
14. 缺 ordinary-creature 前置。

前五项同时核对实际 Networking.EnableConfiguredWeaponCombat 与真实发出的 1001 登录能力。后九项核对可见 UI 拒绝原因、未创建 Networking/连接、PhysicsProcessing=false，且运行多个帧未出现 NRE/ERROR。

## 真实 Program ↔ Godot TCP

四个最终认证会话：

- 有 admission、客户端开启：成功，实际 BusinessMain 进入 Authenticated，configured combat 已接受，来源 offer 已保存。
- 有 admission、客户端默认关闭：成功，但不接受 configured combat，也不返回来源 offer。
- 无 admission、客户端默认关闭：普通认证成功。
- 无 admission、客户端开启：认证被拒，不能借客户端开关获得能力。

开启会话的请求/响应 configuredCombatSha256 相同：4d51377a233aa6cc3a1419e57801444aa2cb319e104c15dd47ee15ae7989415c。

服务端返回 catalog46、medicine3，以及一个 source V3 binding；来源 SHA 7f01e88b03063a572c133fda0a93f0491e9b51321d5f0454f7d019eadfd4ba82，与克隆 admission.AllowedSources 完全匹配。配置世界标记 MobileTumoWorld.Version=56；保存容器顶层 Version=1，两者不是同一版本字段。

## 运行前提与修正

- 原生 Lua 仍需项目既有 LD_LIBRARY_PATH=$NATIVE_LUA_DIR；未设置时程序会明确报缺 business_lua。最终运行已使用此既有运行前提，其库 SHA 记录在 normal-entry-result.json。
- 隔离部署补齐现有库内 UI、fonts、characters 文件，没有生成替代资源。normal-entry-resources.json 逐文件记录来源 SHA。
- 最终 Godot 日志无 ERROR、无 ORIGINAL_ROLE_PREVIEW_FAILED。
- 早期独立观察器的编译别名、外部程序集脚本注册、退出清理、一个前置错误码预期均已修正；这些是测试 harness 修正，不是生产代码变更。历史尝试未当作最终通过依据。

## 边界

本次证明正常 Program 与真实 Godot 业务场景的配置、连接和认证入口。它不是 GUI 鼠标点击验收，不是导出 EXE 验收，也没有重复宣称完成地图加载、角色选择、战斗或配置跨系统功能测试；后者由 跨模块组合测试负责。

证据包严格白名单：仅报告、源身份、执行退出码、脱敏启动日志、能力字段、独立测试代码和资源哈希。不含私人测试账号、密码、保存数据、admission 原文或登录 token。
