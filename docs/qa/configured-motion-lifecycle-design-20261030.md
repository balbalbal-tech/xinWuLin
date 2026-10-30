# NEW 独立权威移动生命周期：组件候选

尚未接入 Host/Main，未分配 opcode，未修改现有 WorldContract/Join DTO，也未默认协商启用。不能称Main或Windows走路已修复。默认旧模式继续原行为。

## 合同与归属

唯一共享 DTO：`shared/New_ConfiguredMotionLifecycleProtocol.cs`。

- Owner = ConnectionGeneration + MapId + MapEpoch。
- WorldRevision 必须精确匹配客户端最近接收的原位置revision。它不是逐移动tick序列；原Host同revision内会多次改变位置。
- MotionSequence 每条生命周期信息严格递增。CommandSequence 每条新路线递增，同command只能Active→终态，终态后不可复活。
- Phase = Active / Arrived / Blocked / Cancelled / Died，原因不可互换。
- X/Z 是原服务器double坐标（已解析/提交current位置，不是点击目标或未解析corner）。终态只与已经收到的权威位置配对，不移动角色。渲染float、native高度或目标点击位置不能代替这些原double。
- 建议服务器同connection跨entry保持两个序号全局递增；客户端保留owner内高水位，并先拒绝旧connection/mapepoch包。服务器保持独立lifeSequence授权；死亡后新生命周期须真实revive带epoch/life更新。

服务端state-machine归服务器负责人，Host/Main集成需根协调；本候选没有第二条服务端路径、rootCAS、战斗或任务authority。

## 新客户端状态

`NewAuthoritativeMotionState`拒绝错误owner/revision、非有限坐标、未知phase、旧序号、相同序号不同内容、旧command、无Active先行的终态、closed command复活。精确duplicate幂等且不续租。

Active允许短暂没有新点时保持run，但租约上限500ms；超时不能无限原地跑。保持动画不意味着预测位置。终态若先于对应位置到达，则AwaitingPosition；同revision的合法中间位置仍可继续收到，直到原double终态位置精确匹配。匹配之后，同revision不同位置被拒绝，不允许保留旧Terminal却偷偷移动。新revision需新的明确生命周期信息。若协议将来允许新command沿用同revision，必须先Accept新的Active再Observe新位置；不能用terminal旧标记接收新路径点。现Host接受新Move本来会revision++。

死亡/显式retire永久退役该state。同Actor不允许同owner再次Configure重置序号，拒绝发生在清buffer/更改旧state之前。新owner安装清除旧presentation backlog，但保留当前渲染位置，不跳到Latest或终态坐标。后续Main必须把state作用域绑定连接/epoch，不能在普通UI重挂载时重新建同scope状态以清高水位；跨Actor重挂载须保留scope状态或等待真正新owner，不能把组件构造器当重置接口。

## 最小组件hook

新增`ActorView.AuthoritativeMotion.cs`承载opt-in接口；现Actor仅三个点：Push输入网络Active、每帧推进状态、选择locomotion。BufferedActorMotion新增SetAuthoritativeActive与BeginAuthoritativeCommand，均不改位置。旧Push/Step/速度/实际已收点队列实现不变，没有新增吸附或外推。

未来Main在明确协商后：

1. 新owner安装`ConfigureAuthoritativeMotion(owner,revision,rawX,rawZ,speed)`，不得与predicted-motion双写；此候选只验证普通原男主，不适用于168/170实验road presentation。
2. 每个通过既有位置校验的包调用`UpdateAuthoritativeState(revision,rawX,rawZ,renderPoint,inferredMoving,dead,snap)`。rawX/Z绝不能传renderPoint.X/Z；renderPoint保留现有native Y与投影。
3. 通过协商通道与来源检查的motion消息调用`AcceptAuthoritativeMotion`，拒绝状态不得吞掉所有异常当成功。
4. 断线、死亡、跨图/owner废弃调用Retire。原技能/hurt/death动画锁继续优先，不用motion覆盖源动作。

新command才开始一轮启动buffer；同一Active路线的同点维护State不会推断stop，也不会额外重新等待100ms。真正终态在已收队列耗尽后、最终位移帧的下一显示帧idle，原40ms hero run→idle混合不改。

## 服务端接线约束（未实施）

- Move实际接受：原revision++与route enqueue后，先原State，再Active；不能把第一ACK当到达。
- 路线正常耗尽：先既有save.Commit成功，再Arrived；没有位移的合法到达也需明确终态。
- TryResolve失败：Blocked，非Arrived。
- NPC读取/path.Clear：Cancelled仅说明motion authority停止，不等价持久root已提交位置，不能降低现有CAS/contact/quest条件。
- 死亡：保留LifeMessage顺序，Died只使presentation停止，不给予客户端写HP或复活权。
- 只有明确双端协商并echo的模式才发新DTO；旧client严格解码未知字段/opcode，不能裸发或默认为支持。不要修改默认旧Join文件混入新字段。

## 已验证结果与限制

42组真实原male1011组件对照（legacy/opt-in × 30/60/144Hz ×7排程），并行比较同一有序接收时间。新模式消除了Active期间短gap的run/idle闪切；250ms gap+同点refresh与不加refresh的到达时间相同，额外约100ms重新buffer等待被去除。

网络本身缺包时，位置仍停在最后已收到的权威点，opt-in只保持run而不是外推；所以不能说网络物理停顿消失。每帧不越过已收点、不倒退、速度≤6m/s（float容差），nativeY保留。所有最终点仍下一显示帧idle。独立真实Actor hurt不被run覆盖，死亡取消run，晚到旧owner包拒绝。

所有测试为可控消息排程/真实原模型组件，不是实际Main/TCP/Windows观察，也不声称原GS逻辑。旧观察7QA保持冻结，新的结果和原始失败日志另存。最初探针用float nativeY逐bit相等导致假失败，已用1e-5容差修正但保留位置上限/速度检查；不是调整生产坐标。
