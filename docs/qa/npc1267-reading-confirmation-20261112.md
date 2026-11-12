# 任务 1267：120 秒阅读与 10 秒确认的组件实现及验证

## 本批范围

本批只修改 `NewDefault1267HostSession`、`NewDefault1267ContactWorld`、`NewDefault1267ClientState` 和 `NewDefault1267View` 四个现有源文件。不修改 Shared 编码、协议编号、Main、Launch、默认 schema14 路线或项目文件，不打开客户端任务入口。新 View 必须与新 State 配套，两个服务端文件也必须配套。

这是 NEW 临时交互规则，不是原版交互原样恢复。原客户端本地翻完对白后发接取请求；NEW 仍逐页向服务端确认，取得短期能力后再显式确认接取。确定性一次 650 经验也是现有 NEW 规则，不代表原版概率。

## 新的时间合同

- 客户端从发出 `BeginAccept` 前开始计算绝对 120 秒阅读窗口。首屏网络等待及四次 ACK 都占用它，中间翻页、关闭或重开不续期。每个在途请求仍最多 10 秒。
- 服务端 Contact 与 HostSession 使用同一组已验证的起止时间。只有在阅读窗口内成功验证最后一页，才一次性换成最长 10 秒的独立确认窗口；过期 ACK 不能续期。
- 客户端必须在 120 秒前收到有效的最终 Capability。第 119.9 秒发出最后 ACK、到第 120 秒或之后才收到 Capability，仍关闭且不能 Execute。收到有效能力后，确认截止取该 ACK 在途截止与服务器剩余时间推算值中更早者。
- `BeginSubmit` 仍只有 10 秒。零、负、超出协议范围的剩余值不能授权；时钟倒退到对应起点之前也关窗。
- Shared 的 `Capability.RemainingMilliseconds` 仍只表示 `1..10000` 的短期确认余量，Page 不携带阅读倒计时。没有把 120000 塞进旧字段。View 显示的是本地剩余上界，不是服务端权威倒计时；第 4 页确认之后仍需单独确认接取。
- 关闭和失焦不等于服务端取消、撤回已发请求或回滚 Genesis。Pending、写入结果 Unknown、旧回包、owner、连接代际、地图 epoch、位置与 root 校验仍保留，不自动重试或自动领取。

同版本组件按上述合同工作。混版只验证保守失败：旧客户端仍可能在旧 10 秒截止关闭，新客户端遇旧服务器也可能提前被拒绝。这不是完整网络互操作或无缝升级证明。

## 实际验证

### 37 源组件桥接与真实 Store

本次新字节编成 `Npc1267ReadingConfirmationChecks`，核验了全部 37 个 PDB 文档及嵌入源、10 个依赖库、共 11 个实际加载的业务程序集。编译仅有 5 条逐文件、逐字段匹配的既有 fixture 警告，没有其他警告或错误。

实际运行通过 **118 + 28 = 146 个分组检查**，不是 146 条完整玩家旅程。其中 69 项是实际客户端 State 方法搭配合成回包的边界检查，10 项是实际 Contact 与真实 Store 的受控时钟检查，4 项是 Host 解码后的外来身份拒绝检查，35 项是桥接检查，另有 28 项创建、升级前置及冷读检查。

桥接使用真实来源 catalog、四页正文、编码/解码、HostSession/ContactWorld 和 Store 实现，但登录、名册、场景位置、传输与 Main 周边仍是明确的 fixture 适配。HostSession 的宿主保存入口在此以 `StoreSaveAdapter` 传递真实 Store、lease 与 selector，不是完整宿主启动。Main/Manual 只有选定的原始成员摘录，不是完整 Main 编译。

career1 的真实持久流程为：新角色从零经验开始，通过任务 1201 取得 70 经验，再分别花费 10、20 经验升至 3 级，随后任务 1267 产生 Genesis、Accept、Visit、Submit 四次业务事务，最后唯一增加 650 经验。结果是 **累计 720、已花 30、可用 690，等级 3**，没有直接灌入经验。

实际记录共 63 行、21 个关联回包、19 次保守计账的写入尝试、15 个持久提交。重放等零写尝试仍计入写入尝试数。四次 1267 事务落在全局 root revision 9、10、12、14，不能把它们说成相邻全局提交。重放拒绝且零持久写入；同根冷读核对了业务文件完整内容与 lease 元数据，不证明旧 owner/lease handle 可恢复继续操作。

120000/10000 毫秒的精确边界使用受控单调时钟验证；另实际等待超过旧 10 秒后成功继续阅读，测得距 Begin 至少 **10252 毫秒**，距上次 ACK 不超过 **2248 毫秒**。这不等于真实等待 120 秒、精确 9999 毫秒调度实验，或人类已能在实际排版中读完四页。

读取末 ACK、Expire/Tick 两种顺序、迟到能力、确认 9999/10000 边界、两阶段时钟倒退、关闭/重开、异步发送失败、旧 scope、乱序、重放与 Unknown 围栏均在对应的组件检查范围内。总终态实际分配 675840 字节；业务根 421888 字节、其余 253952 字节，退出及清退完成。先前一次前置检查 HOLD 未启动业务子进程，其记录保留，未计作业务通过。

### 完整 View 的独立编译

新 View 与 State、真实 UI 辅助源、真实 GodotSharp 4.6.3 API 组成另一个完整 13 源 library，零警告编译通过；逐字核验全部 PDB 文档与嵌入源，并检查 `Configure`、`Refresh`、`_Notification` 及两个只读时间属性的实际 API/IL。没有用缺成员 stub 代替 View 的 UI 依赖。

这是 compile-only。没有运行 Godot Node、场景或源生成器，没有验证按钮实际布局、文本溢出、焦点操作或玩家点击。倒计时显示文字的变化不构成阅读可用性验收。

## 实际身份与追溯

本批核对的生产基线是 `ec338f05c3e0c82c36f37817a56e1593e52d1a6e`。四个新源 SHA-256：

| 源文件 | SHA-256 |
| --- | --- |
| `client/UI/NewDefault1267View.cs` | `25ea086c78897f458ad57830c6047a0825ab6db9eb46c6e08265bc4e670aa737` |
| `client/Business/New_Default1267ClientState.cs` | `16acef8db6f1e87dacc522b92e29109dfd4eb784b66ebb3c019f4059f3263a59` |
| `server-business/Online/ReviewedGuide1267/NewDefault1267HostSession.cs` | `34902507ccf45cc8ae7a3425f8f09d38976273c5ff719c07c4f0b033085db6a6` |
| `server-business/Online/ReviewedGuide1267/NewDefault1267ContactWorld.cs` | `4c934a8830f681d63361973cc2258272a1c5eed581523161c584ea85ffdbd88e` |

组件 PE SHA-256：`8bb437abd67d6ce2b84be52050e04ab14278b807c2a893507f7f64009cda6920`，MVID `d2d9ffea-a58b-4825-9269-390cc260fd65`。

View PE SHA-256：`3ca0856244edce2355c7ca87d3f799a8531fffedbfc2b9d1a97d2153401fbbfe`，MVID `8b497db7-50a8-4563-a901-4f629b081c2a`。两项使用 .NET SDK 8.0.428；实际 Store 运行使用 .NET 8.0.34。

本次最终存档 root SHA-256：`2527150bb308a48208e46969b51278c56f84749bf21c7d33491ac65892659df3`。

两次升级收据 SHA-256：`d4100c31880f8891893e256845cf5fd9e5ec9598bf0b6453ceb223cf7b83bb0b`、`75478293748945ebc055cf195c63d929126c3da34c3df5d4259d91fe87499540`。唯一 650 经验收据 ID：`2371b3d888ddd71b65a92257fb3642cadc0da5d960b19ec8bf392b85a0e12d2a`。

## 尚未完成

本批不是完整 Host/Client/Main 的编译或运行证明，不启动 Host 服务、TCP、游戏或真实导航。其余 Main 入口接线未随本批发布；默认 schema14 路线未被切换成 schema22。没有声称三个职业全链完成、所有分支动态覆盖或 cold owner 续接。HostSession 新增可选 clock 参数保持旧调用的源码兼容，不承诺已编译二进制 ABI 兼容。

此前旧 10 秒组件证明仍是历史截点，不能替代本次新字节证明。这里留存受限实验结果，不提供一条可在仓库直接复现整套 37 源隔离环境的 `dotnet run` 命令，也不将尚未发布的 Main 摘录当成正式玩家入口。
