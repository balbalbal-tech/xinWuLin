# NEW 普通练功反击（阶段 1）

适用于显式 ordinary 模式，不是默认 Configured 模式或原 GS 怪物 AI 的恢复。需要既有普通武学/当前 V2 练功资格、真实 Sparring 入场记录及原角色/273/装备条件；不修改默认开关。

- 显式选择当前练功兔并读取资格。“开始”仅保存会话，必须另点“继续”才启用反击；暂停立即退运行租约，结束另在安全切点保存关闭。收起活动面板须确认暂停。
- 只在 GS100 反击，GS100/204 可核对、控制并安全关闭既有会话（204 不开始或恢复攻击）；目标死亡、换轮、移动/转场、断线会停止运行，不自动换目标或离线补伤。旧目标失效不妨碍安全关闭。
- 每角色最多 4 个历史会话、每轮最多 1 个、每会话最多 16 次反击。NEW 周期至少 2 秒，原始坐标距离规则范围 160；每次至多扣 5 HP，最低保留 1 HP，无经验、现金或其它奖励。原 32 次施放、Gas 和已接受技能规则不变。
- 未完成技能和普通保存中间态只延后一个到期机会，不累计欠账。保存结果未知进入全局停止；需服务端冷恢复后手动登录核对，不自动重发、继续或声称原操作未提交。Check 认证持久业务字段，回显的临时 token 只用于关联。
- 旧根没有新账本时省略该字段，不迁移或清历史；新账本存在后旧版本不识别，应同步更新客户端/服务端。不是任意外部 JSON 字节保持或双向版本兼容承诺。

发布前另修复活动会话 Read 超时：保留原会话的控制未知身份，退休捕获的原连接；不得把无回复视为暂停或将面板降为无会话后直接隐藏。新连接须显式读取核对，不自动 Resume。

## 验证边界

统一 Shared 类型编译及 Online 33 源叠加编译通过（2 条既有信息、0 警告/错误）；最终 Client 联合图也通过（12 条既有信息、0 警告/错误；工具终态 0、csc 0、1878 项输入哈希未变、进程组为空）。该图包含本包 10 个 Client 源及独立地图修正；地图源不在本包。先前 Client 成功未被当作后继修正字节的验证。Shared、Online、Client 产物均未执行。真实模型序列化/预留纯检查通过（深包装 Hit 3189 B、Close 1339 B，加容器及标量余量低于每命令 8192 B）；12 项真实 Sparring Envelope 值检查通过。旧 Structure a6ff 纯检查曾有 5 条 CS8602；最终 1954 仅补非返回条件注解，并在上述 Online 编译中无警告，未重写旧证据。这些不等于完整存档容量、旧根保存/IO 回归、端到端事务或游戏运行验收。

复用本批已有最小检查源码，附两个独立 .NET 8 项目，将 `SHARED_DLL` 设为匹配本批的已授权 Shared 程序集路径后，可从仓库根显式执行：

```sh
dotnet run --project tests/OrdinaryRetaliationByteChecks/OrdinaryRetaliationByteChecks.csproj -p:SharedAssemblyPath="$SHARED_DLL"
dotnet run --project tests/OrdinaryRetaliationProjectionChecks/OrdinaryRetaliationProjectionChecks.csproj -p:SharedAssemblyPath="$SHARED_DLL"
```

参数须指向已获准构建、包含本批协议的真实 `Jianxia2.Shared.dll`。项目不自动构建 Shared（其正式项目还有资源依赖），不获取新的资源；只链接本批生产 Models/Structure 或 Sparring Envelope。`PositionShape.cs` 是真实 AdventurePosition 的限定摘录；`AdventureObjectShape.cs` 只包含真实 JSON Object 字段验证方法。这两个外层不等于完整 Adventure/根验证器。没有加载或实例化 Host、Store、GameUi、资源目录或网络。上述项目文件仅静态准备，未 restore/build/run；本次实际通过的是 direct-csc 纯检查。字节检查当时使用旧 a6ff Structure，公开项目链接最终 1954（仅注解差异），不冒称该项目命令已执行。不复制日志或旧模型快照。未运行 Host、Store、客户端、原生场景或网络，尚未验证实际面板布局、双客户端、真实冷启动/重连和连续施放节奏。发布仍须以最终逐文件审查和主线回读为准。
