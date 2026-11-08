# 普通Host接入原版NPC叶函数前的映射证据

固定main：`b40e2c87871573553ad2340f415fc12a3b67d7a2`。本项只提取普通生产Host已有的身份、时钟、生命周期边界，为原版NPC组件接入准备验收清单；不重复技能入口/槽位统计，不修改战斗规则，也不声称原版叶函数已接入。

## 1. 一个PrototypeId不是活体身份

普通session初始化把人口记录与MonsterRow逐字段匹配，包括EntityId、SpawnId、PrototypeId、ModelId、来源表/地图类型、来源行摘要、坐标与朝向等；已有存图走RestoreCommitted，新图才CreateFresh并以generation=1建立观察。源表ID是配置身份，不是原版pool index或当前活体句柄。

普通报复scope由ConnectionGeneration、MapId、MapEpoch、Combat InstanceId和玩家LifeSequence共同组成。目标还必须匹配EntityId、Generation、Revision；运行位置观察额外包含PoseRevision，提交前验证当前owner和几何。原生叶函数如果返回index/pointer，不能直接拿它当PrototypeId、EntityId或有效玩家目标。

**接入需补的证据**：从实际原生owner/目标到当前认证世界与目标生命的明确映射；lookup失败/对象复用/跨图/复活时如何使旧句柄失效。未建立映射时应保持未接入，而不是从同名NPC或配置行号猜测。

## 2. 同为毫秒也不是同一个时钟

- Host普通追击/报复：读取`Environment.TickCount64`，同一tick先TickOrdinaryChase再TryOrdinaryRetaliation。Chase下次到期使用这个单调时钟加200毫秒。
- WorldCombatCore持久战斗：`logicalTimeFloor + TimeProvider.GetElapsedTime(...).TotalMilliseconds`，初始floor为0；恢复时floor来自已提交receipt.ObservedAtMilliseconds，再发Resume。这个逻辑时钟不是进程TickCount64，也不是UTC。
- 当前追击策略用Speed=2与TickMilliseconds/1000相乘计算配置坐标步长，StopRange=1.2、Leash=12。源码只证明这个NEW坐标运算；不证明原GS整数距离、地图格坐标或frame可按同一比例解释。RespawnMilliseconds=30000亦为明确NEW规则。

**接入需补的证据**：每个原生frame/timestamp/distance字段各自的单位、数值域、回绕和生命周期来源；若转换到Host，需要明确转换owner、基点与恢复策略。不能把原整数阈值直接命名为“秒/米”，也不能把两套Host毫秒值相减。该缺口是适配要求，不是现有双时钟设计被判为bug。

## 3. 同地图/同实体ID可以是另一次生命或会话

Core恢复保留已提交snapshot，递增Revision并使用新MapEpoch，以原receipt时间发Resume；要求currentEpoch大于保存epoch。不能在重连时随意new一个零状态对象替代已提交实例，也不能把恢复旧InstanceId理解为旧session仍有权限。

复活需要合法到期、原Respawn标记，提交时Generation与Revision均递增。因此旧目标指针缓存即便EntityId未变也不能跨generation继续使用。普通scope变化清理报复/路线/警告等会话状态；Dispose清理这些状态并关闭core/journal。未确认提交会使core faulted，不应由原生回调再次发送同一伤害或以重建组件绕过未知结果。

**最小后续验证窗口**（本项未执行）：

1. 当前owner、当前目标生命的lookup与失效，及两个同PrototypeId不同EntityId的隔离。
2. 同EntityId复活后旧Generation拒绝；目标位置Revision改变后旧观察拒绝。
3. 同地图重入/重连后的新epoch、保留持久实例与重建会话计时，不让旧callback继续提交。
4. 跨地图或玩家复活导致scope变化、Dispose，以及提交未知后不重试。
5. 保持既有Host先追击后报复的顺序；若原版待移植路径需要不同顺序，单列原始证据与NEW玩法差异，不能凭组件测试自动替换整条调度。

## 现有验证与查重边界

`server-business/All31Combat/tests/Program.cs`已有“restore wrong map and old epoch”和“restore Resume ... no exposed authority”等fixture；这是现有测试源码的定位，不是本轮重新通过。它们不能替代真实Host/客户端窗口。未建立执行环境/保护守卫前，本报告不要求直接运行旧replay或Host构建。

沿用前一审计的已发布heads日期快照，对本项三个精确生产路径逐head查重：314个非隔离heads中254与main相同、60无路径。它不排除其他路径已有native组件、不同模式的集成或后续提交。未读取被隔离FEATURE分支，未复制其审计或候选。

运行 `python3 docs/ordinary-npc-adapter-boundaries-20261108/verify.py /path/to/repository`。37项静态检查包含8个文件摘要、关键源码条件、两项顺序条件和两项文本变异负例；后者只验证匹配器能识别变更，不是原生算法或运行测试。`result.json`为实际输出；本项没有读取新的外部资源、重新反汇编或执行原GS。
