# Business 独立连接保活，NEW 第一切片

## 范围

正常 `BusinessMain._Ready/_Process` 默认启动独立连接控制 owner。复用既有 `1400 Ping → 1401 ActionResult`，没有新增 opcode、改 JSON、服务器权限、限流、保存屏障、传送回执或世界轮询。连接控制只能发送 `EmptyRequest` Ping，不把业务写放进旁路。未使用 QA feature flag 启用保活。

原件参考：固定 jian2Code `28a9d045635b830e32b03ef55364de13c1c4f6d8` 的 3/4 周期 ping 在距上次 ping 发送超过 1 秒且没有 pending 时发送，reply 读取 i64 服务器时间。详见同目录 `jian2code-client-contracts-20261013/REPORT.md` 和 `critical-packets.json`。native GS 0x20 的 5→9B 是另一版协议。本切片保留当前重建 1400/1401 JSON，仅恢复独立连接保活职责，不声称原 wire 等价、服务器时钟同步、运动证明 7/54 或移动重建完成。

固定原件：[SendPing](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L322-L327)、[TestLatencyTime](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1457-L1497)、[HandlePong](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L351-L357)。

## NEW 策略

- 连接建立后 1 秒开始，距该 ping 首次发送请求至少 1 秒、且上一个已确认时，才创建下一个 owner。与业务查询/推送流量无关。
- 只有一个逻辑 in-flight，5 秒仍无有效确认只重发一次相同 requestId/相同 EmptyRequest；首次请求起累计 10 秒仍未确认，退役连接并显示明确原因。重试不会把总期限往后延。
- 计时使用进程单调毫秒。期限从发送请求入队开始，包含队列等待与主线程调度；它是应用层响应时间，不是纯网络传输时间。UI 主线程恢复时先处理已排队的回复，再检查 deadline，避免把已到达但暂未消费的合法确认误判丢失。主线程阻塞期间不承诺精确墙钟时刻执行断线。
- 正常 Pong 记录应用层 RTT；重试后的 ack 不新增歧义 RTT 样本。不会用任意业务包更新 ping 确认时间，不自动续登录；既有唯一有界传送 Resume/receipt 恢复仍由原代码负责。
- 不改变旧业务请求本身各自的 deadline、重放、32 pending 上限，也不声称已解决所有旧业务 pending 超时。

## 生命周期与权限

| 状态 | 连接控制行为 |
|---|---|
| 未连接、正在连接、场景退出 | 不发；原 8 秒连接建立限制仍在；退役时清 pending |
| 已连接但未认证、认证响应/选角列表 | 保活，不分配业务 pending，不设置 UI busy |
| 城 100、野外 105、地图 loading/ready/资源失败 | 同一连接 owner 持续运行，不依赖地图/技能/轮询；游戏写仍由原 Ready、saved、travel 与业务门禁批准 |
| Leave | 物理连接/auth 代次没变时保活继续；角色状态由原 Leave 回应处理 |
| Logout 已发但 socket 尚连 | 旧 auth owner 立即退役；新 auth 代次可保活，logout 回应完成后退役连接 |
| transfer commit/terminal | Ping/Pong 可以继续，但绝不解锁 gameplay；原 commit receipt→新连接 Resume→重选→核回执流程不变 |
| 重连/取消/退出 | 旧 physical connection 队列与旧 owner 失效；同号晚 ack 不能解除新 owner |

1401 在地图 geometry 抑制与其他业务 dispatch 之前交给专用 owner。因此野外普通 `Send` 的 `FactionTravelAllowsOpcode(1400)==false` 不会饿死保活，该门禁本身没有放宽。专用 owner 不在 `_pending` 中。

reply 必须是当前 connection/auth 代次、相同 requestId、requestOpcode=1400、严格六字段 v1 ActionResult。重复/未知字段、错误类型、无关 ID、错误代次、成功的 1009 都不能完成 ping。服务器在 Ping switch 前发现票据失效可回 1009；若旧 actor-bearing 帧尚排队，write-start 授权可能先因撤票直接关闭物理连接，客户端记录 peer_closed/receive_io_error，不能强求必有 1009。测试分别确定性覆盖两个分支。只有与本 owner 精确匹配的失败 1009 会立即退出。terminal/recovery 下合法成功 Pong 仅代表连接响应，不表示世界存档恢复或地图可写。

## 安全诊断

传输保留最后成功写/完整读的单调时间、最大入站包队列长度与固定关闭原因；普通发送在等待 send semaphore 后及异常处检查原 connection generation，防止旧发送续入新 socket 或旧错误退役新连接。路径发送只补同类时间/原因记录，原 FIFO 不变。Dispose 先退休/取消连接，不并发 Dispose 正在取消的私有 SemaphoreSlim；它从未读取 AvailableWaitHandle、没有创建 OS handle，由旧发送任务结束后 GC 回收。真实竞态测试曾复现立即 Dispose 会使 WaitAsync 留在 WaitingForActivation，最终测试专门防回归。

连接控制失败输出一条有界 metadata：connection/auth generation、固定 reason、最后收发与 Pong 距今毫秒、应用 RTT、ping attempt 数、当前/峰值入站队列长度。没有日志密码、token、账号/角色名、requestId、payload、源资源指纹或隐私运行 hash lock。socket 关闭提示不再保证未经核实的“角色已保存”，而是要求重新确认保存结果。

本片没有改服务端关闭原因协议：远端静默 EOF 仍只能识别为 peer_closed，不能凭客户端断言服务器究竟因 60/sec、写队列、5 分钟 idle 或其他原因关闭。下一片仍需单独补服务端有界失败诊断。

## 验证

最终结果、具体断言与命令见相邻 `connection-keepalive-results-20261013.json`。纯 owner 与真实 Host TCP、正常 Business 原生 headless 三种证据分开记。Host terminal/recovery 分支使用受控状态注入以覆盖既有 guard；这不是一次真实传送交易或完整传送回执回归。原生测试通过透传代理仅丢弃 1401，服务器仍是真实 BusinessServer，客户端仍是正常 BusinessMain，没有自造成功 Pong。

未验收 GPU 人工视觉、原客户端/原 GS wire 互通、超过 5 分钟真实空闲、完整现有业务全量回归。世界 polls 保留；这片不宣称空世界已无业务轮询。
