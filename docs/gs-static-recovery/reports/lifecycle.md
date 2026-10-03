# oldGS 启动、主循环与世界/实体架构：静态恢复

## 结论与边界

已直接恢复“进程主循环 → 网络/服务消息轮询 → 18 FPS 默认逻辑时钟 → 全部世界消息队列 → 全部世界更新 → 活跃 Region → 分类实体池”的主干调用结构。当前样本包含单一串行主循环和围绕消息/主循环的互斥锁；这不等于整个进程只有一个线程。网络收发、外部服务线程仍需分别分析。

样本：`SO2GameSvrD.unpacked.elf`，SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。版本字符串为 `r_.._2021-03-28_22:32:16`，只代表样本自身标识，不证明发布日期/来源真实性。全部结论来自 ELF 头、指令、ELF 重定位、字符串和 EH-frame 函数边界。未执行原始或解包 ELF，未使用加载器/模拟器，未安装工具，未修改当前游戏工程。

这不是完整源码、完整类定义或 Unity 客户端兼容性证明。下面的 C/C++ 风格名字若非导出符号均为说明性名称，不能把“日志里出现一个名字”升级成已恢复整个类语义。

证据分级：
- **A：直接指令/重定位证据**，调用目标、分支、字段偏移、字节数、常量或循环顺序可定位
- **B：直接命名证据 + A**，日志、RTTI/vtable 或已解析 GOT 将代码/对象与名称关联
- **C：结构推断**，供改造设计参考，原始字段名/完整行为尚未证明

## 1. 进程启动和关闭

### 1.1 精确主干

ELF `e_entry=0x44c2f0`。入口在 `0x44c30d` 将 `0x44c3d4` 放入 RDI，随后调用 `__libc_start_main@plt=0x44be28`。这是 main 的直接识别依据，而不是依赖缺失的 main 符号。（A）

main `0x44c3d4`：
1. 打印版本
2. 若 argc 恰好为 3，`atoi(argv[1])` 后连同 argv[2] 调用 `0x451fe1`；此轮未恢复该参数全部语义
3. 对地址 `0x1f5b900` 的服务器对象调用 `Init=0x45220e`
4. Init 返回 false：调用 `Cleanup=0x452fda`，main 返回 0
5. Init 成功：重复调用 `Breathe=0x45318a`，直到返回 0
6. 调用相同 Cleanup，main 返回 1

证据：`lifecycle-function-44c3d4.asm`，`0x44c42d–0x44c473`。注意本样本的成功/失败退出值不能按常见 Unix 习惯自行改写。

`__libc_start_main` 之前/期间的 C++ 静态构造链确实存在；此报告不宣称已经完整展开所有全局构造函数。

### 1.2 Init `0x45220e` 的已恢复主要顺序

以下步骤是成功路径上的实际顺序，函数包含多处早退与可选路径：

| 顺序 | 已证实操作 | 指令依据 |
|---|---|---|
| 1 | 将服务器 +0x7c 运行标志设为 1；初始化包/文件和日志支持 | `0x45222a` 起，字符串 `server_package.ini`, `Package`, `GameServer`, `logs` |
| 2 | 读取 `settings/gs_version.ini`，拒绝缺失或零版本 | `0x452308–0x4523b2` |
| 3 | 读取 `version.ini`、`servercfg.ini` | `0x4523e0`, `0x4524bb` |
| 4 | 读取 GameServer、Gateway、Database、Transfer、Chat、Tong、Net 等配置 | `0x45253c–0x452955` |
| 5 | 连接数检查、客户端连接管理初始化 | `0x45295e`, `0x452ab8 -> 0x485fd8` |
| 6 | 额外初始化 `0x10c8290`，然后 CoreInitialize wrapper `0x4b3d02` | `0x452c0d`, `0x452c12`；额外调用的完整用途留白 |
| 7 | 取得核心 shell（若 +0x80 为空）并保存到服务器 +0x80 | `0x452c5b -> 0x673c98`, `0x452c67`；factory 返回静态对象 `0x26aaac0` |
| 8 | 核心 shell 设置/接口注册调用 | `0x673d52`, `0x674f96` |
| 9 | 按 Database、RelayHost、RelayChat、RelayTong、Gateway 顺序初始化服务连接 | `0x452d2b`, `0x452d72`, `0x452db9`, `0x452def`, `0x452e25` |
| 10 | 启动计时器、帧字段置零、版本请求/后续握手 | `0x452e4b` 起；日志明确 `Goddess|Relay|Router version request` |
| 11 | 输出 start up OK 并返回成功 | `0x452f5f` 起 |

CoreInitialize wrapper `0x4b3d02` 先依次调用 `0x4ba3c7`、`0x9e67e6`，再进入 `0x4affe1`。后者直接写默认 FPS=18、读配置，初始化公会/角色配置、SubWorldSet 和实体池，随后初始化更多全局模块。这里不能把启动成功理解成所有外部服务器已通过业务握手。

Cleanup `0x452fda` 的顺序主干：停止客户端处理 `0x4862f2`；锁住服务器互斥量；服务器停止步骤 `0x4551da`；若 shell 存在则 `0x673d80` 并置空；CoreUninitialize wrapper `0x4b3d1a`；释放客户端和五个外部服务连接；遍历/销毁服务器 +0xb0 容器；解锁。各清理函数内部是否落库/刷盘不在此报告证明范围。

## 2. 双层循环与逻辑帧时钟

### 2.1 外层每次 Breathe

`KSwordOnLineSever::Breathe` 名称由 `0x45369c` 的日志字符串直接关联，函数起点 `0x45318a`。（A+B）

- 核心 shell (+0x80) 为空，或运行标志 (+0x7c) 为 0：返回 0 并日志 `main thread exit`
- 否则先调用 `MsgLoop 0x4536e0`，再调用 `MainLoop 0x453868`
- MainLoop 未产生新逻辑帧时调用 `usleep(1000)`，即睡眠请求 1 ms，不是 18 FPS 的硬编码 55 ms sleep
- 产生新帧后走维护/诊断路径，含 `usleep(0)`；每 180 个逻辑帧记录网络流量，每 256 帧检查测得逻辑 FPS
- 测得 FPS 与 18 比较，不等会记录 abnormal 日志；这是期望值检查，不是测得值恒定为 18 的证明

MsgLoop 与 MainLoop 分别锁/解锁同一个地址 `0x1f5b8c0`。`0x45b726` 直接调用 pthread_mutex_lock；`0x45b74e` 直接调用 pthread_mutex_unlock。不能由此推断无 IO 工作线程，也不能推出安全的任意跨线程实体访问。

MsgLoop 的服务轮询直接顺序：
`0x47f38e -> 0x48ed1e -> 0x46c2d6 -> 0x465bbc -> 0x4789cc -> 0x48645e`。
具体服务协议由网络报告负责。

### 2.2 Core shell 的帧门控

MainLoop `0x453868` 首先调用 `KCoreServerShell::Breathe=0x67b442`，传一个输出标志地址。若该标志非零则 MainLoop 解锁并返回 0，后面的帧级服务维护不运行。

`0x67b442`：
1. 从 `g_GlobalVariable+0x12a9b8` 计时器读取 elapsedMs（`0xf6299e`）
2. 调用 `_IsFrameNew=0x67b2e5`
3. 无新帧：输出标志=1，返回当前 frame
4. 有新帧：输出标志=0；全局 frame (+0x1c) 自增 1；计量 FPS；调用 `0x8d5ce0`；调用全部世界 MsgLoop；调用全部世界 MainLoop；执行数个扩展服务 Breathe；返回 frame

主要门控条件的指令等价式：

```text
(frame - frameBaseline) * 1000 <= targetFps * elapsedMs
```

- frame: `g_GlobalVariable+0x1c`
- frameBaseline: `+0x20`
- targetFps: `+0x12ef08`，`0x4b000c` 初始化为 18
- elapsedMs 函数使用 gettimeofday：`1000*(now.tv_sec-start.tv_sec) + now.tv_usec/1000`
- 该样本没有在这个读取函数里减去 start.tv_usec；直接复刻时不能悄悄假设标准 Stopwatch 语义
- gate 为 false 时，还有一个基于两次 clock() 差值超过 999999 ticks 的强制推进分支；不应将其误称为正常固定时间步逻辑
- 每次成功 Breathe 只推进 1 个逻辑帧；主循环再次迭代可以追赶落后帧，但此处没有 accumulator 的 while-many-steps 结构
- `0x67df64` 将 frameBaseline 设置为当前 frame 并重启计时器；`0x67b61a` 附近在帧差超过 64799 时触发检查/重置路径

这是“默认目标速率 18 FPS”的静态证据，而不是运行时性能承诺。若新服务器采用单调时钟，应把它记为有意改良，不能称其与原二进制计时完全一致。

## 3. 世界、Region 与实体所有权

### 3.1 已知全局对象（ELF 重定位/符号）

| 对象 | 地址 | 导出对象字节数 | 证据 |
|---|---:|---:|---|
| g_GlobalVariable | 0x1f67ea0 | 0x1a3010 | GOT 0x1e8e4c8 |
| g_SubWorldSet | 0x210e300 | 0x2d80 | GOT 0x1e8df68 |
| g_GlobalValue | 0x2e595a0 | 以符号为准 | GOT 0x1e8b250 |
| g_ObjSet | 0x29d9d60 | 0x30 | GOT 0x1e8c320 |
| g_MissleSet | 0x26ebb60 | 0x80 | GOT 0x1e8e000 |
| g_MissleManager | 0x26cb300 | 0x48 | GOT 0x1e89600 |
| g_SkillManager | 0x274d3e0 | 0x1378 | GOT 0x1e8d920 |

符号保留拼写 `Missle`。上述对象不能仅凭名字认定完整线程安全/序列化职责。

### 3.2 池和局部引用分离

`g_GlobalVariable` 已证实的字段：

| 偏移 | 解释 | 依据 |
|---:|---|---|
| +0x12a9e0 | Player 池指针 | `0x6e8565` 计数后打印 `TotalPlayerCount in player list`；`0x6cede9` 按 ID 取玩家 |
| +0x12a9e8 | NPC 池指针 | `0x6e8593` 计数后打印 `TotalNpcCount in npc list`；区域 NPC 查找 |
| +0x12a9f8 | Item 池指针 | `0x6e85c1` 计数后打印 `TotalItemCount in item list` |
| +0x12a9f0 | 第二个池，精确实体类别未确认 | 启动同类 0x28-byte pool manager，容量参数 1800/300 |
| +0x1307a8 | 第六类实体的池，名称未确认 | Region +0xf8 列表经 `0x4d53e0` 取对象，再 `0xdef9fc` 更新 |

池 manager 创建大小为 0x28。Player 池 Init 参数为 (1800,300)，NPC 池为 (globalValue[+0x8], capacity/10)，Item 池为 (globalValue[+0xc], capacity/20)。这些是样本配置/分块参数，不能当成新工程必须使用的硬上限。

NPC lookup `0x4bb42e`：若 id<0 或 id>=pool[+0x8]，返回 null；否则返回 pool[0][id]。这是“ID 到对象指针表”，不是一个可以用固定 NPC struct stride 直接乘出的连续 NPC 数组。

### 3.3 世界容器

`KSubWorldSet::MsgLoop=0x6e8744` 对 0..g_GlobalValue[0)-1 顺序遍历，world 地址为 `set[0] + index*0xc70`，逐个调用 `0x6dced2` 排空队列。（A+B）

`KSubWorldSet::MainLoop=0x6e7f4e` 在若干全局/玩家维护后：
- 清零 `nActiveRegionCount`
- 顺序遍历同一组 world，调用 `0x6d9762`
- 若返回 false，从一个世界 ID 容器移除其 ID，再调用 `0x6dd7ac` 和 `0x6d8bac`；后者包含释放 world 数据的操作
- 继续扩展点、全局维护、周期性世界玩家计数日志、任务等服务

因此所有世界队列都先处理，然后才进入本轮任何 world 更新。不是“一个世界队列+更新，再下一个世界”的交错顺序。

world 的证实布局片段：
- +0x08: 传给 region 更新的 world index 参数
- +0x0c / +0x10: 任一为 -1 时跳过本 world 更新，返回 true
- +0x18: region 数组指针
- +0x28: region 数量
- +0x38: 内部 world 消息队列
- +0x68: 不通过 region 的补充 NPC ID 列表，仍调用 NPC update
- +0xabc / +0xac0: 空世界过期检查使用的时间字段/间隔（确切原字段名未恢复）

world tick `0x6d9762`：先 `0x6d8f02`，然后遍历 region；只有 `region+0x1f80 != 0` 时调用 `0x6ce6a4` 并增加 nActiveRegionCount；然后处理 world 补充 NPC 列表和其他 world 状态。过期且世界玩家数为零时返回 false；若仍有玩家则刷新时间。

Region 数组的指令步幅是 **0x1f88**，world 步幅是 **0xc70**。这些二进制布局只服务于证据定位，新的托管服务器不应照搬其 padding 或裸内存布局。

### 3.4 每个活跃 Region 的实际分类更新顺序

函数 `0x6ce6a4`（结构上对应 region tick，名字本身未导出）：

| 顺序 | Region 列表偏移 | 查找/更新 | 可信解释 |
|---|---:|---|---|
| 1 | +0x08 | NPC pool -> `0x5aa094`，过期分支做清理/删除 | 主要 NPC 列表（A；完整 NPC 类别名称 C） |
| 2 | +0x38 | 同一 NPC pool -> `0x5aa094`，有节流 | 第二 NPC 类别，原名称未确认 |
| 3 | +0x68 | g_ObjSet -> stride 0xf4 -> `0x7aae08` | 场景对象列表 |
| 4 | +0x98 | g_MissleSet -> stride 0x120 -> `0xe236ae` | 投射物列表 |
| 5 | +0xc8 | Player pool -> `0x4dc0c2(player, wallclockSeconds)` | 玩家列表 |
| 6 | +0xf8 | pool +0x1307a8 -> `0xdef9fc` | 未命名实体类别 |

链表节点 +0x18 保存实体 index。大多数循环在执行实体逻辑之前缓存 next 指针，因此允许当前节点在 update 过程中离开列表；world 的补充 NPC 列表采取不同简化循环，不能笼统断言所有列表遍历都同样安全。

第二 NPC 列表每轮最多执行 100 个到期 update（局部计数 <=99 时允许一次）；更新后将 NPC+0x1340 设为 18，随后当轮减 1。另有轮转选择同步/其他维护。主要 NPC 列表和对象列表也有轮转维护计数；不能把所有 NPC 都降频到 1 Hz，也不能仅凭此认定它是“远处 NPC 列表”。

Region 活跃字段 +0x1f80 在 1..18 时会倒计时；降到 0 会排入部分投射物删除消息。完整 AOI 激活增减/邻区规则未在这一轮恢复，因此“活跃区域”成立，“以多少米/多少格激活”尚无证据。

## 4. 内部 world 命令队列：延迟删除和身份校验

`KWorldMsgNode` 由真实 vtable 重定位命名（constructor `0x6d85c8` 读取 `_ZTV13KWorldMsgNode`）。节点申请 0x28 bytes：

```text
+0x00..0x17: 基类/链表结构
+0x18: uint32 command
+0x1c: int32 arg1
+0x20: int32 arg2
+0x24: int32 arg3
```

- 入队 `0x6d85f4` 将四个 int32 字段写入新节点后调用 `0x4d4810`
- 出队 `0x6ef994` 取首节点，复制 command+args，unlink，调用虚析构，再返回 true；空队列返回 false
- world MsgLoop `0x6dced2` 循环出队并调用 `0x6dcf58`，直到为空

已证实分发 ID（内部命令，不是客户端网络 opcode）：

| ID | 行为 |
|---:|---|
| 1001 (0x3e9) | NPC pool 按 arg1 获取；用 `0x4b9eca` 取得当前身份，与 arg2 比较；相等才 `0x4ca324(index,true)` 删除；不同日志 `NpcIndex remove twice` |
| 2001 (0x7d1) | Object 按 arg1 查找；有效时 `g_ObjSet -> 0x7b3520(index,true)` |
| 2002 (0x7d2) | 调用 world 的 `0x6dd280(arg1,arg2,arg3)`，涉及 object/region 链表重定位；完整参数命名未证明 |
| 4001 (0xfa1) | `g_MissleSet -> 0x695770(arg1)` |

1001 的身份校验说明 index 重用时必须防止陈旧删除请求命中新实体。新服务器采用 generation/unique-id handle 是合理的等价设计方向（C）；该字段的原始生成算法尚未恢复。

## 5. 补充：逻辑帧末端的存档队列消费

server MainLoop 在核心 Breathe / world update 返回并确认有新帧后，`0x453907` 调用 `0x45414a`。该消费者要求 Goddess 连接存在，先用 `0x67bab8` 从 `g_GlobalVariable+0x130a38` 链表取一个 ID，再循环用 `0x67bb04` 从 `+0x1a2f28` 队列取 ID；保存调用是 `0x454210`。其余 `0x4548a4 / 0x454428 / 0x454666` 也有同一保存函数调用；序列化/协议细节见持久化报告。

静态发现一个不能照搬的队列预算顺序：`0x4541dd` 先 fetch/pop，再在 `0x4541eb` 检查局部计数 <=5。该循环最多交给保存函数六个 ID，但队列足够长时，第七个 ID 也已被取出而不会在这次循环中保存。删除行为由 `0x67bb04 -> 0x684166 -> 0x6843ae -> std::_List_node_base::unhook` 直接证明。这是可达静态控制流风险，尚未证明真实线上数据丢失，因为其他重试/重入队/存档路径未穷尽。新代码应先检查预算再 dequeue，并覆盖 0、1、6、7、8+ 个请求的测试。

## 6. 对当前服务器改造的直接建议（设计建议，不等于二进制还原）

1. 明确拆开 transport ingress、session/protocol dispatcher、core simulation clock、world registry、world command queues、region activation、central entity pools
2. 默认逻辑速率配置为 18 Hz；保持渲染帧、网络消息轮询和逻辑帧各自独立。用可注入时钟和整数帧计数测试，避免把固定 55 ms 当作精确 18 Hz
3. 定义一轮的稳定顺序：外部消息接入/验证 → 所有世界内部命令队列 → 世界/Region/实体更新 → 会话/服务维护与发送。不要跨分区偷偷并行后仍宣称与旧顺序一致
4. 世界/Region 持有实体 handle，实体注册表持有实体状态；把玩家、NPC、投射物、场景对象的生命周期显式化
5. 删除/迁移用可验证的 handle 和 deferred commands，测试 ID 回收、重复删除、遍历中迁移/删除、断线后晚到消息
6. 首轮只复现已证明的主干与数据边界，未命名池/特殊实体、AOI 范围、战斗输入字段和原网协议先留适配层
7. 以上是结构方向。当前 Unity 服务器是否已有等价层、客户端消息协议是否兼容，必须以当前代码/测试另行核验；本报告不批准运行 oldGS

## 7. 本轮未证明/下一步可验证事项

- 所有全局静态构造/析构、网络工作线程全景和锁顺序
- world/region 完整结构体、激活邻区规则、坐标/碰撞的全部布局
- 第二 NPC 列表和未命名实体池的准确类型
- object move(2002) 的完整参数含义与跨 world 行为
- 池容量增长失败、回收代际计数生成规则
- shell 全部回调接口、业务退出落库流程、数据服务事务边界
- 任一运行时延迟、吞吐、稳定性或现有客户端兼容结论

## 8. 复核材料

同目录 `../evidence/lifecycle-function-<address>.asm` 是按 EH-frame 起点提取的独立反汇编，使用 numeric address 避免 objdump 把无符号函数错误地归给最近导出符号。标注只采用明确立即数/解析后的 RIP 目标；GOT 名称来自 `readelf -rW`。

`../tools/lifecycle_extract.py` 可在不执行目标的前提下重新提取。`../evidence/lifecycle-facts.json` 提供机器可读主干、字段和 caveat。证据中的 function 文件结束点采用下一个 EH 起点，可能包含对齐填充，不代表精确源码函数体结束。
