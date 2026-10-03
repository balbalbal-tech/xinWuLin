# GS 领域对象、配置、任务、物品、持久化与脚本桥

## 证据约定

- A：原始数据结构、重定位、RTTI、逐条机器指令支持的事实
- B：字符串、导出符号、调用点共同支持的方法用途；方法名可能是分析命名，并非原始源代码标识符
- C：为重建服务器提出的结构建议；不是已经证明的原实现

地址全部属于 SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf` 的静态解包 ELF。没有运行该程序。每个 `domains-<入口>.asm` 保存完整 EH-frame 范围反汇编。

## 1. 对象与组合关系

### RTTI 直接证明的继承树（A）

```text
KCoreObject (typeinfo 0x1c20c70)
├─ KCharacter (0x1c20c50)
│  └─ KNpc (0x1c22590)
├─ KPlayer (0x1c20e00)
└─ KItem (0x1c22e60)
IAI → KAIBase (0x1c25e50)
```

KPlayer 并非 KNpc 的子类。`0x4e3452` 读取玩家 `+0x178` 的正整数索引，经 `g_GlobalVariable +0x12a9e8` NPC 池的 `0x4bb42e` 查找其角色对象；无有效索引或查找失败返回空指针。这是会话/玩家数据与世界角色组合的直接证据。

解析依据为 ELF 中 C++ ABI 类型信息以及 [Itanium C++ ABI 的 RTTI 布局](https://itanium-cxx-abi.github.io/cxx-abi/abi.html#rtti-layout)。630 个 RTTI 记录及继承边见 `rtti-catalog.json`；其中包含引擎与第三方库，不能称为630个游戏业务模块。663个导出虚表见 `vtable-catalog.json`。

### 已证实的局部字段（A，非完整类定义）

| 对象 | 偏移 | 含义/证据 |
|---|---:|---|
| g_GlobalVariable | +0x12a9e0 | 玩家池；GetTask、SaveNow、CoreGetDBBlob 均使用 |
| 同上 | +0x12a9e8 | NPC 池；玩家角色关联查找 |
| 同上 | +0x12a9f8 | 物品池；AddItem、任务改变通知使用 |
| KPlayer | +0x178 | 关联NPC索引；0x4e3462 / 0x4e3470 |
| KPlayer | +0x2fc | 客户端连接/链接索引；任务同步以其为发送目标，网络报告交叉证明 |
| KPlayer | +0x3a8 | 物品容器子对象；0x4eb3be、0x4eb6f5，任务通知0x7e6373 |
| KPlayer | +0x68f8 | 保存型任务数值子对象；0x4e76c9 / 0x4e7705 |
| KPlayer | +0x47120 | 构造后的数据库快照缓冲区；0x67ba5c |
| KPlayer | +0x5fa0 | 准备保存节点；0x4e70ae，链表成员状态由节点+8/+16判断 |
| KPlayer | +0x5fc4 | PrepareSave请求节点的状态；正常入链前写2，尚未恢复全部枚举 |
| KNpc | +0x1c0 | 整数战斗属性数组基址；旧战斗恢复报告提供具体槽位 |

不能把这些偏移直接套到 Unity/Godot 对象。它们是 GS 内部布局证据；新的服务端应保留语义而非二进制内存布局。

## 2. 配置与模板层

核心初始化 `0x4affe1` 引用 `settings/game_setting.ini`、`settings/npcs.txt` 并建立全局管理器。启动细节由 `lifecycle.md` 补充。`string-references.json` 提供7009个字面量引用候选，包括调用点、函数范围和字符串地址；候选引用本身不等于加载成功或配置已经生效。

### 物品模板（A/B）

`0x78a040..0x78a288` 依次传入30个物品表路径。29次调用公共解析器 `0x78a288`，`surface.txt` 独用 `0x78c11e`。包括 book、cloth、cap、weapon、shoe、horse、usable、other、stone、ring、fu、quest、jue、gu_matrix、gu_insect、pet_book、cixiu、pet、cape、foot、badge、gem、surface、skill_app、gang_tokens、ornament、armory、plate_item、activity_item、left_pearl。

公共解析器用 `0xf5a0d4` 得到表接口，通过虚表读取行列，每行清零0x114字节暂存记录；它不是直接让Lua动态构造所有物品。此阶段没有恢复全部列到字段的映射。

额外独立配置：

- `0x755610` 引用 item_attribute.txt / item_inhesion_attr.txt
- `0x757ca8` 引用 item_attr_match.txt
- `0x777596` 引用 abrade_rate.ini、fu_info.txt、stonelim.txt、item_setting.ini、lingshiattr.txt、itemvalue.txt、attrtransform.txt、itemattr_ext.txt、equipsocket.txt、equiplingqi.txt
- `0x7e6da4` 加载 player/taskid_status.txt
- `0x4ae998` 引用 task/missions.txt
- `0x7d4eb8 / 0x7d5160 / 0x7d5824 / 0x7d6664 / 0x7d6b2c` 属于链式任务表加载，日志分别标识 entrance/distribute/node/prize/contribute-prize
- `0x50723c` 引用 task/event_killnpc.txt，`0x8141aa` 引用 task/event_talknpc.txt

### 技能与战斗边界（A/B）

`0x6a6200` 通过脚本资源查找 `0x6f648c`，调用 Lua 的 GetSkillLevelData，然后把文本分别交普通参数解析器 `0x6a7146` 与魔法记录解析器 `0x6a7396`。魔法记录跨度0x48，概率A/B/C/D/X位于+0..+0x10，伤害A/B/C/D/E/F/M/X/Y/Z位于+0x14..+0x38，魔法ID+0x3c，已求值概率+0x40、数值+0x44。

技能脚本/模板、参数求值和世界伤害执行应分开。已恢复命中、暴击、普通单伤害类型防御、技能因子和随机数见上一阶段 `GS_COMBAT_RECOVERY.md`，这里不把局部公式包装为完整战斗结算链。

## 3. 任务数值和任务系统不是同一个对象

### GetTask / SetTask 脚本调用链（A）

```text
GetTask Lua 0xe3b51d
 → 根据可选第2参数/当前脚本上下文选择玩家
 → 玩家池0x4d4f3c
 → 玩家包装0x4e76b6
 → 玩家+0x68f8上的读取0x7e61e2

SetTask Lua 0xe3b60b
 → id=参数1，value=参数2，accessCode=可选参数3(默认0)
 → player=可选参数4/当前脚本上下文
 → 0x4e76e0，强制needSync=1
 → 0x7e6212
```

`0x7e61e2` 允许索引0..65535，返回 `int32[索引]`，越界返回0。`0x7e6212` 在写入前检查相同边界，再从配置获取访问码 `0x7ed06c`，不匹配直接失败且不写入。

成功路径顺序：

1. 保存旧值，写入新int32值（0x7e633f）
2. 若有玩家对象，遍历物品容器36个槽位（0..0x23），对实际物品调用 `0xd85c6a`，事件值 `0x20001`，携带任务ID/新旧值；该事件最终所有响应尚未恢复
3. needSync且新旧值不同才触发对应变化日志/事件路径 `0xd6d774`
4. 玩家存在、连接索引非负、needSync时发送9字节包：byte0=0x50，int32LE任务ID位于+1，int32LE新值位于+5。这个发送分支没有新旧值比较，所以同值写入仍可同步

`0x7e6da4` 解析配置字段 TaskId / RecycleVersion / AccessCode / ClientModify / ClearFlag；每任务配置记录8字节。AccessCode写记录+0，RecycleVersion写记录+4低27位。ClearFlag低4位写bits27..30，是否非零写bit31。ClientModify被读取，但在此函数里其临时值随后被ClearFlag覆盖，未见独立存储，不能仅凭列名宣称本版本实际按它校验客户端写权限。

另外还有 KChainTaskSet、KMission、全局/地图任务临时值及定时器，这些不是65536整数槽本身。链任务脚本入口包括 SelectRandomTask/SelectFixTask/FinishTaskStep/QueryTaskFinish，任务配置的循环回收函数 `0x7e692e` 有版本比对与普通/强制回收分支。完整条件/奖励和回收时序仍未完全转写。

## 4. 物品流程（A/B）

脚本 AddItem 在独立 `g_ItemScriptFuncs` 中，入口 `0x999968`。它整理参数后调用玩家入口 `0x4ead6e`，该函数会：

- 取得关联角色（0x4eae7b→0x4e3452）
- 访问玩家+0x3a8物品容器、全局物品池+0x12a9f8
- 调用物品生成/容器操作、失败落地等分支
- 根据结果调用 globalcallback.lua 的 AddItemCallBack（调用点0x4eb8e7、0x4eb949、0x4eb9e8），某些路径发客户端物品消息

`KItemList::Add` 的日志把 `0x76278e` 命名为容器加入例程。它使用池索引和位置参数，含属性、事件、同步调用；绝非简单客户端列表追加。`0x76997c` 从容器某房间/位置索引解析物品索引，容器内部有20字节记录；尚未完整证明每个房间枚举意义。

因此可落地边界是 ItemTemplateRepository → ItemInstanceFactory → PlayerInventory/Equipment → authoritative mutation/event/sync。价格、货币、堆叠/绑定、背包满时回退等规则必须继续逐分支确认，不能用当前原生Unity表列名填补GS缺失语义。

## 5. 保存是准备、快照、发送三个阶段

### 请求（A/B）

SaveNow脚本 `0xe5d566` 查当前玩家并调用 `0x4e709e`。日志给它标识 PrepareSave。它检查玩家+0x5fa0节点是否在链表中；未在链上时设置+0x5fc4=2，再把节点挂到+0x5f70的链表。已在链上走失败日志及另一个列表操作。没有在这个Lua入口直接写磁盘或调用数据库。

### 构造快照（A/B）

`0x67b9ec` 验证玩家索引1..1799，从池取玩家，经 `0x4ddfec` 调 `0x51f644` 更新快照，成功返回玩家+0x47120。

`0x51f644` 日志名 UpdateDBPlayerInfo；清零0x4a字节头部，按顺序调用11个分段序列化函数，使用每次返回的下一偏移。入口顺序：

`0x5230e0, 0x524382, 0x5258d4, 0x525a16, 0x523faa, 0x525b0c, 0x525c1a, 0x525d0e, 0x525f12, 0x52470c, 0x524800`

写总长度至快照+0，16位值8至+8，对从+8开始的len−8数据计算校验，再写+4。每个分段具体布局尚未全部恢复；值8仅证明该字段写8，报告不把它无条件命名为整个游戏版本号。

### 传到外部持久化服务（A/B）

Server SavePlayerData `0x454210` 先通过 `0x67b9ec` 获取快照，分配缓冲并组装：

- +0 byte=0x0b
- +1 int32=快照长度
- +5 int32=玩家索引
- +9 byte=bUnLock（日志名称支持）
- +10开始复制快照

它分配的是快照长度+0x0b字节；本函数只显示+10处复制，因此不能自行删去或解释最后额外字节。发送调用点0x454320把缓冲交给地址0x1f66120上的连接方法0x48edfe；日志明确“send save request to goddess”。这证明存档请求边界，不证明远端已经提交成功。

消费者也已定位：成功的主循环tick在0x453907调用0x45414a，先检查一条保存列表，再消费另外的队列。其计数上限允许6次保存，但下一次取出/移除队首发生在预算检查之前，所以第7项可能出队却未在本次调用保存。其他保存/重排队路径存在，不能仅凭这里断言实际数据丢失。新的实现应先检查预算再出队；`reference_contracts.py` 明确把这个改进标为新实现约束，而非伪称忠实转写旧循环。

加载入口 `0x51ed2c`（LoadDBPlayerInfo日志）按步骤调用 `0x51f870` 基础角色、其他分段加载器和物品加载，并有失败步骤日志。网络登录在数据库加载完成后继续，详细会话状态见 network.md。

## 6. 脚本桥是模块化注册表

注册函数 `0x9918a8` 按固定次序向 `0xf680ee` 提交六张表（A）：

| 表 | 基址 | 槽数 |
|---|---:|---:|
| GameScriptFuns | 0x1e98900 | 996 |
| g_ItemScriptFuncs | 0x1e96da0 | 140 |
| g_TaskScriptFuncs | 0x1e976e0 | 27 |
| g_NpcScriptFuncs | 0x1e97920 | 19 |
| g_sSkillAppScriptFuns | 0x1e980c0 | 7 |
| g_sFightTeamScriptFuns | 0x1e98140 | 19 |

每槽16字节为名称指针+函数指针。共1208槽，1207个非零函数指针。GameScriptFuns有一个名称为 `ForceItemColdDownTime, LuaForceItemColdDownTime` 的空函数槽，因此“1208个有效API”是错误说法。注册循环本身并不跳过空函数。表入口不等于每个函数的参数/效果已恢复。

`0xf680ee` 逐槽把函数指针与名称交给Lua注册原语，`0xe7f3e8` 明确返回0x3e4=996。`script-table-catalog.json` 已提供全部名称、入口和是否已知代码入口。

脚本资源查找 `0x6f648c`：非空路径→路径哈希0xf5680b→按哈希查找0xf68302→未命中才调用0xf68186加载路径→虚调用检查→保存最近脚本ID。它支持缓存/查找层与具体Lua状态分离，但尚未证明热重载原子性或多线程锁行为。

## 7. 可实施的结构契约（C）

1. 配置仓库负责有版本的数据/脚本参数加载；运行实体不直接改CSV源表
2. 玩家聚合关联Actor ID，包含任务数值/背包/保存请求；Actor负责位置、AI、技能和战斗属性
3. 网络会话和消息适配层只解码、验证、把命令交给领域模块
4. 领域变更触发事件与同步输出；客户端不能直接决定物品/任务/伤害结算
5. 保存队列构建完整快照，再调用持久化适配器，区分“请求已发”和“提交已确认”
6. 脚本宿主按Item/Task/Npc/Skill等分组；通过上下文解析玩家/实体，不把所有脚本直接耦合网络对象

保留当前Godot协议与CSV单一权威。GS旧等级/属性/包号、任务槽和保存格式不能未经适配直接覆盖Unity原生数据。当前Unity的天阴死卫1087为1级，GS同名为80级/HP500000，仍然构成实质版本差异。

## 未完成项

完整物品生成与属性叠加、全部任务条件/奖励/回收、快照11分段字段、远端Goddess提交协议、所有脚本参数签名、完整战斗状态顺序尚未恢复。此报告与索引是可继续推进的证据目录和局部语义，不是原始源码或完整兼容服务器。
