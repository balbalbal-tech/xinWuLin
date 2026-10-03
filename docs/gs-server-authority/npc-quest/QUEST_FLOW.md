# GS 任务：可达条件链、奖励与持久化

同一 GS pin、源码hash和原行号规则见 [README](README.md)。这是静态审计，不执行任何原脚本。结论区分“函数内部控制流可达”“启动已注册”“对应宿主原语已定位”和“外部持久化已提交”。

## 1. 不可接活的优先候选

- **泉州野叟**：`script/江南区/泉州/npc/野叟.lua:12–13` 的 `main` 首句 `do return end`。后续 task1969/slot3342 对话分支不从此main到达
- **旧教学**：`task/teach/teach_main.lua`虽保存 `task_000_00`、`task_001_02` 等函数，但泉州野叟/武器店没有将其接入；若干回调字符串与定义名也不同，不能仅凭存在函数认作有效任务链
- **行脚收集**：行脚真实启动绑定已证。其 `main → checkCollectNpc → createCollectTalk` 是可选分支；`task/collection/task_head.lua:312–316`先说无事可做再无条件返回，后面的 `_AccCollectCall`菜单未发出。玩家槽586/587、交物、随机奖励虽然留存，但不能当成该入口已开放
- **旧Lua世界任务面板**：`gtask_head.lua:902–931` 的普通任务分支把旧 `set_task/AcceptTask` 注释，实际写slot2956并给客户端发TaskFace；`:954–957`交付同样只打开面板。完整处理需要继续追原网络和任务宿主，不能直接调用遗留 data[4]/data[5]
- `script/isolate/function_list.lua` 中 gtask模块与gtask_event注册被注释；gtask main 的创建NPC/对话事件注册也注释。未用它们“补上”前述缺口

## 2. 可继续恢复的条件闭环：捕头通缉

捕头由原启动脚本直接创建并明确绑定，见 [NPC_FLOW](NPC_FLOW.md)。下列链不依赖Unity任务号或客户端显示库。

| 步骤 | 原始来源和执行语句 | 条件/边界 |
| --- | --- | --- |
| 菜单入口 | 成都/捕头.lua:9–81 | 排除GS地图5100；检查IsSSstemOpen；等级≥70；状态来自GetTask(1100) |
| 开关 | system_switch_config.lua:70、90–100、163–165 | 配置26=1，IsSSstemOpen调用IsSubSystemOpen；实际开关值由初始化设定，不能跳过宿主读取 |
| 时间 | killer_head.lua:485–502 | 实际01:01–23:59；注释/说明文字的10:00不作为规则 |
| 接取 | 捕头.lua:112–190 | 每日计数<20，实际冷却表达式1秒；旧注释5分钟已过时；选姓名、模板、位置并写slot1101–1104/1109–1112，slot1100=1 |
| 任务定义 | killer_head.lua:119–200、206–230 | 模板等级区间封顶70；位置从killer_pos中Level≤区间挑选。地图、坐标、模板都来自GS表 |
| 计时 | 捕头.lua:167–168；trigger/time.txt:21 | CreateTrigger(1,400,500)，400的TotalCount=1800，回调killer_head.TimeOut；500是玩家自定义句柄，不是表ID |
| 进地图生成 | 捕头.lua:175–179；pos_trigger_id.txt；trigger/rect.txt:66–87 | CreateTrigger(2,表triggerId,600)；例如Map204→Trigger1600→CreateKiller。600为自定义句柄 |
| 创建目标 | killer_head.lua:234–266 | CreateNpc(表模板,任务姓名,表地图/世界坐标,...); 生存时间1800−经过秒数；绑定killer_talk.lua，移除custom600，存slot1105目标索引 |
| 对话归属 | killer_talk.lua:19–45 | 目标索引必须等于slot1105且状态1；random(1,100)>90直接状态2，或换挂killer_fight并ChangeNpcToFight |
| 击杀归属/进度 | killer_fight.lua:10–35 | OnDeath核对state1且死亡NPC索引等于slot1105，才写1100=2、ModifyExp(当前等级²×12)、移除custom500；不能客户端报击杀数 |
| 交付 | 捕头.lua:195–214 | 只在state2时KillerAward，然后清1100、增加日计数1108、累积积分1115、删通缉令2/0/338 |
| 槽持久化 | SetTask桥、任务快照、Goddess发送链，见下 | 数据进原任务数值结构；不是脚本直接写磁盘，也不是已证明外部提交成功 |

可复核最小数据例子：killer_mode.txt:27是 Level70/KillerID1036/模板“杀手70”；killer_pos.txt:3是 PosID1001/Map204/(1453,3468)；pos_trigger_id.txt:3把204连到1600；trigger/rect.txt:66把1600连到CreateKiller。**这只是表内可选项，不能将随机选择固定成它而冒称原执行**。

高等级位置还可能匹配 `CreateTopKiller`，而本次获取的 killer_head 未见同名定义；那些分支尚未闭合。不要因为存在部分标准分支就声称所有通缉任务等级/地点已恢复。

## 3. 实际奖励，不照抄注释

`killer_head.lua:397–410`：检查空间负重(1,100)，Money加20000，声望加10，再调用 `tAllAward[17]:giveClause()`。本函数计算等级²×80但发Exp语句被注释，**不发这部分经验**。另有死亡时等级²×12的经验，如上；不战而胜路径没有这项死亡经验。

`server_allaward.lua:155–162,187–189`的有效随机物品和权重：

| 物品配置元组 | 权重 |
| --- | ---: |
| 陨铁 `{2,2,8,1,1}` | 4400 |
| 陨铁碎片 `{2,2,7,1,1}` | 4000 |
| 九转回魂丹 `{1,0,32,1,1}` | 1000 |
| 陨铁精石 `{2,1,1009,1}` | 100 |
| 杀手令 `{2,1,195,1}` | 500 |

`clause2.lua:159–175`实际累加子项权重，从1..总和随机并逐项扣减，命中后给一项。这里总和10000，不能把某个注释条目重新算进去。物品元组是旧GS的Genre/Detail/Particular等参数，不是Unity itemTypeID。

`PlayerFunLib:GetTaskDaily/AddTaskDaily`用任务值保存 `YYMMDD*256 + 当日计数`，日期变化时重置；底层 GetActivityTask/SetActivityTask 分别调用 GetTask/SetTask。1108的值不能直接当“累计次数”。

## 4. 原宿主与保存链的证据等级

- Lua注册表可定位 CreateNpc=`0xe3923a`、SetNpcScript=`0xe4af64`、CreateTrigger=`0xe33bf1`、ChangeNpcToFight=`0xe3889b`、ModifyExp=`0xe576ff`、ModifyReputation=`0xe6aa34`、GetTask=`0xe3b51d`、SetTask=`0xe3b60b`
- CreateTrigger的 `0xe33d3a→0x8017dc`落在玩家+0x51c8的触发器集合。`0x8141aa`分别加载trigger/time和rect，调用点/路径已核字节
- NPC死亡脚本路径位于对象+0x1058，`0x5b82ab`传`OnDeath`，`0x5b82bf→0x4b15e4`分发。整个战斗死亡/玩家上下文建立仍需单独逆向；不把局部调用误称完整战斗验收
- SetTask按当前或指定玩家进入 `KPlayer+0x68f8`，`0x7e6212`检查索引0..65535及AccessCode后写数值并同步。`taskid_status.txt:1103–1118`中1100–1115的AccessCode=0；ClientModify列本版本是否独立有效不能靠列名断言
- `0x525a16`扫描0..65535，只把非零槽保存为 `(int32 id,int32 value)` 对；`0x525aa7`读原任务值，`:ab7`按8字节前进；反向加载在`0x522793→0x7e6c44`
- 已有同 hash 静态证据的完整外围：PrepareSave=`0x4e709e`入队 → UpdateDBPlayerInfo=`0x51f644`包含本段 → `0x67b9ec`取快照 → SavePlayerData=`0x454210`组包 → `0x454320→0x48edfe`发送Goddess保存请求。这里证明请求边界，**未证明远端提交、崩溃一致性或exactly-once**，详见同仓库[旧外围审计](../../gs-static-recovery/reports/domains.md)

## 5. 不能静默“修复”的原代码风险

1. `KillerAward`空间不足返回0；`Task_Finish`不检查返回值，仍清任务并加完成次数。照搬会出现已交付而没拿到该奖励的风险
2. Task_Finish先奖励再清状态，没有同一持久事务或请求去重证据。我们历史重建fixture的原子经验奖励不能反向声称原GS也这么做
3. Task_Confirm回调本身没有完整重做入口main中的等级/开关/时段检查；原网络对话会话约束需继续验证，不能把客户端任意回调当可信授权
4. 注释20级、5分钟、10点和实际70级、1秒、01:01相矛盾；随机复仇内部分支写`<=100`，旧注释80%也不成立
5. CreateNpc/物品发放失败处理、传递Include装载、PAK/松散覆盖优先级、外部保存确认仍是实现前缺项

## 6. 最小自写模块建议（新实现设计，不冒充恢复源码）

先实现只读的GS表/包和模板目录、原始任务槽仓库及触发器定义导入，不运行整套旧Lua。之后可独立建一个有来源标记的通缉状态机：Idle→Assigned→TargetCreated→ObjectiveDone→Claimed，使用原任务槽含义和原配置；任何补充的失败回滚、事务和重放保护明确标为NEW安全约束。网络/脚本上下文尚未恢复时只做解析测试，不对外开放玩法。
