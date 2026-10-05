# 自有服务器：现代 Lua 业务迁移计划

状态：首片派生入口范围已确认，2026-10-05。官方 Lua 5.5.1 源码已取得并校验，首片实现与初测完成；最终验收和发布结果见[验证报告](VALIDATION.md)。

## 当前产品目标

采用官方当前 Lua 5.5.1 和自有 C# 服务器，利用原 GS 的脚本、配置与已确认逻辑，保证玩家可见功能、数值及行为一致。用户所说约90%相似不作为省略其余功能的授权：原有功能必须进入覆盖清单，未完成者明确记录。类名、函数名、对象布局、旧 Lua 版本和旧 VM 内部实现不再是交付目标。

已发布的配置读取、地图/资源、连接和存储成果保留。旧 Lua 内部逐函数还原停止；TValue复制/重排组只有只读调查，没有新增源码、构建、测试或发布。最后实际完成的历史提交是 `ee41cd524a1e4449cf80744398188333ba23505b`。

原 GS 不运行。NPC column16 与 `_STDERR`/mixed64→128 两个暂停分支仍暂停；现代运行时不能被用来补做或证明这两段旧代码。`worlddb.bin` 不作为 GS 规则权威。旧 `f9935c` 是历史旧 VM 的边界，不是新官方运行时启动的前置条件，也没有因此被宣布完成。

## 输入与审计结果

- GS固定源：[`5988037fa7f800370581c30c23d3b12a37655a9c`](https://github.com/balbalbal-tech/gs/tree/5988037fa7f800370581c30c23d3b12a37655a9c)
- `script`树有8,562个文件，其中8,512个以`.lua`结尾，合计52,718,086字节；9,864是包含目录的树节点数。`settings`树有1,588个文件。这是存在量，不是已启用功能数，也不是迁移完成度
- 原脚本含 `Include`、旧全局库名 `getn/format/floor/mod/tinsert`、`dostring`、隐式`arg`、`call`、动态脚本消息与 `PlayerIndex/SubWorld` 上下文切换。必须按使用到的业务逐项兼容，不能只改语法后宣称等价
- 原始来源有GBK及其他历史文本表现。连接器的UTF-8显示甚至标为base64的返回可能已经转码，不能直接当作原文件。只有重建字节与Git blob哈希精确一致的输入，才标记为原字节已校验；丢失字符不猜补
- 示例 [`newbie_gift.lua`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/newbie_gift.lua) 的 `GetAward` 开头直接返回；松散 `settings/script_init.txt` 的两个Init行都为0。不能把目录内全部旧功能一律启用

## 首条切片：已证死亡回调的任务与物品效果

### 原文依据

1. [`鱼怪头目.lua`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E6%B1%9F%E5%8D%97%E5%8C%BA/%E4%B8%9C%E6%B5%B7%E6%B5%B7%E6%BB%A8%E4%B8%80/npc/%E9%B1%BC%E6%80%AA%E5%A4%B4%E7%9B%AE.lua)：blob `15e7f97191248ea7add939050c7739855bbcfced`，445字节，已通过可逆编码精确匹配。`OnDeath` 仅在 `GetTask(TASK_YZ_FOUR)==1` 时依次执行：
   - `SetTask(TASK_YZ_FOUR,2)`
   - `AddItem(2,0,304,1)`
   - `Msg2Player("抽取魔兽之精华")`
   - `TaskTip("抽取魔兽之精华")`
2. [`task_var_id.lua`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/task/world/task_var_id.lua)：blob `729ddcfd5f13ebefa1f62be12350af2f614efc30`，1,181字节，原字节已匹配；`TASK_YZ_FOUR=149`
3. [`awardtemplet.lua`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/lib/awardtemplet.lua) 的模板定义及调用以 `gdp={g,d,p,nCount}` 对应 `AddItem(g,d,p,count)`；[`newplayerhelp.lua`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/newplayerhelp.lua) 也将第四参数2与“两份”奖励对应。此证据不证明所有可选参数或所有失败行为
4. [`settings/item/quest.txt`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/item/quest.txt) 的第287行文本视图：GDP `(2,0,304)` 为琅玡玉佩，重量1、叠加上限1。该整文件的原字节尚未在本审计中重建校验，不能把文本转码副本冒充原文件
5. [`callnpc_lib.lua`](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/lib/callnpc_lib.lua)：blob `effa9db0546b689afa509559f4fc2140a37ff247`，1,775字节，原字节已匹配。`doFunByPlayer` 保存、改写、调用后恢复 `PlayerIndex`；`doFunInWorld` 同理处理 `SubWorld`。业务host必须管理这些上下文，不能将所有调用固定到同一玩家

### 不越过的证据边界

尚未确认鱼怪回调在当前部署的实际地图/NPC绑定、击杀/组队归属及当前是否启用。相关邬远晴NPC脚本的`main`还是空的。脚本存在不等于一条可玩的原任务已经闭合。

`GetTask` 的完整缺省/越界规则及 `AddItem` 的满包、负重不足、部分成功、异常返回和持久化时机仍待证。不能用一律返回成功、自动补值或统一全回滚掩盖它们。源脚本先改任务值再加物品的顺序必须保留；源脚本没有检查该次 `AddItem` 返回值。

原完整Include图还存在一项输入阻塞：`task/world/task_head.lua`（blob `c383e15719633039fe945186556ba2f4b4eb0ed1`）的连接器文本含8个替换字符，当前无法重建与blob匹配的原字节。其余已核验依赖包括 `task_trigger_list.lua`（`653ceda4…`，3,144字节）和 `lib/string.lua`（`a01558ab…`，7,713字节）。

**已确认首片边界：**明确派生仅包含这个已证 `OnDeath` 入口与149常量的业务模块，记录来源、字节哈希和提取规则，不声称加载了原完整Include图，也不提供空的成功Include。完整对话/任务库仍在覆盖清单中待迁移。如果首片必须载入原完整脚本及Include图，则先取得缺失依赖的原字节。

### 实际交付链

经来源校验的业务入口 → 官方Lua5.5.1执行 → 真实C#任务状态与背包 → 有序玩家可见事件 → 独立存档持久化与重新加载。

输入使用明确的服务器业务事件及玩家身份/代次。首片是业务事件回放入口，不直接声称真实NPC出生、伤害计算、死亡归属、任务接取/交付全流程已完成。后续真实世界事件接入必须另通过绑定和归属验收。

## 最小 C# ↔ Lua 接入设计

1. 仅使用[官方Lua5.5.1源码](https://www.lua.org/download.html)，SHA256 `1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce`；在workspace版本目录构建，不安装未知来源二进制、不改系统安全设置、不建立新账号
2. 小C桥接负责运行时创建、文本加载、指定入口调用、参数验证、结果取回和销毁；C#通过PInvoke调用桥接，持有带代次/失效检查的运行时句柄
3. 所有可能产生Lua错误的加载、调用和结果压栈都留在native保护边界。反向托管host回调只接收/返回普通参数与状态记录，捕获托管异常，不调用Lua API、不执行`lua_error`。需要Lua报错时，在托管回调已经返回后由C层处理，不能让longjmp穿越托管帧
4. 串行调度单次脚本调用；首片不允许回调重入或异步悬挂。测试销毁、重复销毁、调用期间关闭和代次错误，不把失效包装对象当成仍存活的资源
5. C#提供玩家隔离的任务字典及真实背包条目；GDP与Unity的ID空间分开。`PlayerIndex` 来自执行环境/已验证事件上下文，并校验玩家存在。不能自动制造已认证玩家
6. `Msg2Player`、`TaskTip`记录有序事件与原消息字节，显示编码单独有来源地处理；保留Lua字节字符串语义，避免盲目把GBK全部转UTF-8后改变长度和切片行为
7. 只开放所需基础库和白名单业务API；禁止任意OS执行、原生扩展加载、任意文件访问。缺少host能力明确失败，不提供假成功stub。加载仅接受文本源及来源清单
8. 使用单独的runtime模式/存档目录和新入口，不替换默认demo，不删除已发布功能。成功后的持久化和报错时的部分效果都要可观测；未知原失败语义保持未验收

官方Lua的[MIT许可](https://www.lua.org/license.html)要求保留版权与许可文字；构建/分发时保留原notice。该许可不覆盖GS业务脚本本身的权利。

## 验收门槛

- 原文件或明确派生模块的来源与哈希可复核；原完整Include图与入口级业务移植不可混称
- 显式任务状态0/1/2：只有1进入已证分支；成功时149变2，物品新增1，消息顺序与原文相同；重复回调不再新增该奖励
- 两玩家隔离，改变上下文后不会读写另一玩家；非法/失效玩家不产生假成功
- 真实背包、实际事件、实际存盘文件及进程重新加载后状态一致，不只验证mock调用次数
- script parse/runtime错误、host异常、内存限额、失效句柄、重复销毁、存储失败有明确结果；不声称未知原失败路径等价
- `GetTask/SetTask/AddItem` 参数/返回、任务缺省、包容量/负重和原绑定未证项逐一列出。成功路径通过不自动覆盖这些项
- 既有demo与相关GS组件回归仍通过；新入口未证明完整游戏客户端兼容、真实全世界NPC数或全技能伤害公式

本片以已确认的派生入口边界完成独立业务链；完整功能覆盖和原部署绑定仍是后续工作。每个功能完成和验证后分阶段追加发布。
