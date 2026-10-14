# 原移动客户端：帧预算、速度握手与证明（只读研究）

## 结论

在所给原 jian2Code 客户端源码中，未发现以服务器发放时间/token或 proof ACK 限制预测领先的逻辑。`GrapMoveOwnership4Frame` 是每 Unity 帧最多领取一次的本地去重；`Hero.GetMoveDeltaTime` 是本地单调时钟帧差上限 0.125 秒。它们限制每帧重复积分和长帧步长，不是相对服务器位置/已执行 tick 的领先预算。不能据此把已有 final 残差 1.7778 当成 bug 阈值，也不能证明缺失的服务端纠偏 producer 不存在。此研究未执行原 GS、SDK、Git，未改实现。

## 源码事实与准确调用链

源目录 `/tmp/jianxia-mobile-movement-contract-20261014/source`；来源清单指定 balbalbal-tech/jian2Code commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`。本次重新计算涉及文件 SHA256，见 SOURCE_HASHES.json。

1. MoveProver.cs:100–108：只判断 `m_lastFrameCount4Move != Time.frameCount`，成功即记录当前帧并 true，否则 false。没有队列余额、服务器时间、速度序号或网络输入参与。Hero.cs:586–589 直接调用它。UnitController.cs:76–83 在路径正在移动/转向时领取所有权，成功才调用 UpdateTurnAndMove。MovementComponent.cs:345–348 的手动移动路径领取失败直接 return，不做本次 `_UpdateMove` 和 AppendPathFrag。调用本身会消耗该帧领取资格，即使后续 CanSync/IsOutOfMove 不通过；无输入分支:379 也有领取调用。因此不是纯粹只在成功平移后记账。
2. Unit.cs:831–849：IsOutOfMove 或 !CanSyncPosition2Server 时返回 0，正常以 GetMoveDeltaTime 驱动 smooth-sync、UpdateTurn、UpdateMove。Hero.cs:591–599 的 CanSync 条件是非网络动画、非网络停步平滑、未附着对象，不是握手或服务器时间余额。Unit.cs:961–964 的 IsOutOfMove 是字段13位掩码117512160检查，不对该数字臆测各flag。所有权失败会跳过该移动分支，但不能称全client暂停：UnitController.cs:85–92 另有动画/停步平滑分支；MovementComponent.cs:333–342 的 CHAR_NAV 分支也先于该门控。
3. Unit.cs:895–898 返回 AppTime.deltaTime；Hero.cs:581–584 上限0.125f。AppTime.cs:19–35 每帧第一次访问更新 `nowMonotonic - m_lastFameTime`，同帧复用；surplusTime(:38) 是距最后这次帧取样的当前时间差。没有把超0.125的部分存入以后帧可用余额。AppGame.cs:442、504、508 也读取 AppTime.deltaTime，因此它不专属于移动。
4. Hero.GetMoveSpeed(:576–579) 返回 MoveProver.MoveSpeedReal。PathMoveComponent.cs:234–242 非移动、转向中或 speed<=0.01 时不平移；:252–311 按可用秒数×速度移动，每子段 costTime 是实际用掉的移动时间（不足整帧时 distance/speed），每子段回调；:316 面向目标更新可回调0时间。转向可先消耗时间，并非所有渲染dt都进54。
5. HeroController.cs:66 绑定 OnPartMove → AutoWay.OnAutoWayPartMove；:102解绑。AutoWay.cs:60–65 把位置、方向、costTime送 AppendPathFrag。手动移动另由 MovementComponent.cs:364–373 在移动后记录位置/方向及整段 moveDeltaTime。AppendPathFrag只存记录，不检查/扣除许可。

## 56 / 57：实际字段和顺序

- GameSessionHandler.cs:3427–3436，注册:4417：接收56，依次读 uint inst、uint key、float speed。调用 SyncMoveSpeed(inst,speed)，再 RefreshSpeed(speed)，再 SendMoveSpeedSyncResp(inst,key)。
- MoveProver.cs:44–49：先 flush 所有旧片段，再更新 SpeedSyncInst / MoveSpeedReal。因此旧片段仍携带旧速度/inst。
- MovementComponent.cs:387–399：若已有非零移动向量，保留方向并缩放到新速度。
- GameSession.cs:1868–1874：57只写 uint inst、uint key。客户端不对key运算，不把key存作本地预算，不等待57的ACK。字段名 key 的来源是此函数签名；密码学意义、服务端生成规则不能从consumer证明。原代码也没有“56只能一次”或“speed必须4”的检查。
- GameSession.cs:1791–1866：47/48/49/51/52/53都先flush proof，再写 SpeedSyncInst 及各自状态。inst是随状态发送的速度同步实例标识；服务端是否/如何拒绝不匹配，不由客户端消费端推出。

## 54：片段证明生成，不是收到的授权

- GameSession.OnConnected(:1960–1964) 调用 Enable(Instance,54,7)。MoveProver.Enable(:158–169) 配置opcode/session，创建定时线程及每帧flush协程。协程:183–189 每 yield null 后 FlushAllPathFrags；:65–71 仅有片段才发送，随后清空。
- MoveProver.cs:74–98 依次写：sum(costTime) float32、MoveSpeedReal float32、SpeedSyncInst uint32，然后每片段 position=(3×float32)、direction=(3×float32)、costTime float32。没有写片段count。payload尺寸由写法得到12+28*N字节；NetBuffer.cs:130、165、339–347 确认基础写法及Vector3 xyz。
- costTime累计只针对当前待flush片段集合，发送后集合清空；没有累计已授权时间减已移动时间的计算。还会在速度切换及多个状态请求前flush，故一帧内可能多个batch。
- “proof/反作弊报告”可描述该上报机制，但具体服务器验证、容忍度、纠偏决策未由此证明；不得把它当已完成的双端反作弊实现。

## 6 / 7：服务器时钟基准与周期上报

- GameSessionHandler.cs:366–371，注册:4391：6读取uint64，SetServerSysTime。MoveProver.cs:110–119 保存 serverMs - localMonotonicMs offset，并启动已创建线程。这里没有发给移动循环的预算/token。代码本身无重复Start保护，不推断服务端必定发送频次。
- MoveProver.cs:122–155：线程以本地单调时间距上次发送>=1000ms为准，未到则等待剩余时长；发7时读AppTime lastframeCount/deltaTimeView/surplusTime并重读frameCount确保取样未跨帧。字段为 min(deltaTimeView,0.125) float32、min(surplusTime,0.125) float32、localMonotonicMs+offset uint64（payload16字节）。这两个float是帧时间及帧后余时，上报时分别cap，不是“服务器批准的两笔余额”。SyncServerSysTime更新上次发送时间；线程停顿不会逐个补发所有缺失秒。
- Disable(:171–181) cancel线程并停止flush协程。Enable/Disable未显式清空SpeedSyncInst、MoveSpeedReal或lastFrameCount；不得擅自赋予额外重连重置语义。

## 与当前临时 repeated profile 的差别（实读候选overlay）

`repeated-profile-candidate/overlay/client/Networking/MobileBootstrap/MobileRepeatedPathState.cs:70–84` 只允许一次Install、speed==4，先排57，等转移到writer后才ready。这些限制是NEW policy；原源码允许再次56且立即更新速度，无对应ready标志。

`repeated-profile-candidate/overlay/server-business/Online/BusinessServer.MobileMetric.cs:21–27` 校验57的epoch/key并设SpeedReady，其余输入必须ready。这是临时server admission实现，不能仅凭原客户端原样回key就声称原GS有相同门控。

现有profile文档已明确无54 collector、无普通owner纠偏、客户端连续speed×min(dt,0.125)，服务端每accepted callback speed4/18。原客户端侧研究不能补出缺失mobile server sender、不能宣称原server是否observer-only，也不能证明人工render领先实验必然应最终重合。本报告不要求加新token协议；恢复54或服务端检验必须另有双端证据/明确NEW边界。
