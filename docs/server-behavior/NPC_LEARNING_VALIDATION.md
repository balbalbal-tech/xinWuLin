# 泉州李丰收：真实NPC学习对话闭环

本历史报告及npc-learning-acceptance.json对应提交`31f264e867a546870e862d0320da021f60e7d2fa`。后续新增进阶/遗忘及新预算策略见[NPC经济验收](NPC_ECONOMY_VALIDATION.md)。

2026-10-05。官方Lua5.5.1执行来源固定的学习业务脚本，服务端持有NPC身份、玩家技能、会话选项及独立存档。这里完成的是学习/取消/条件拒绝/信息对话，不是整个生活技能系统、原GS启动或旧客户端登录。

## 来源与玩家效果

[6份来源及派生清单](../../server-business/ModernLua/data/npc-learning/sources.json)包含完整原字节Base64，Git blob均核验；[启用和出生绑定链](NPC_LEARNING_PLAN.md)说明old_sys→autoexec→AddNpcQz→CreateNpc/SetNpcScript。

NPC是李丰收，模板名村中少年，GS脚本空间map100/x1607/y2970；绑定的是`中原二区/成都/npc/收耕学习.lua`，不能仅凭路径城市名擅改绑定。技能表名“收耕”，原NPC文本名“桑耕”，两者原样保留。派生7815字节模块SHA256：`c3dc3bc5985602ad5e2a5924b2671293de3b2af9aaff8e4d6e4a6ea93c0a8af0`。

- NPC打开菜单→学习选项→条件检查→确认或取消→真实技能状态→原Talk/Msg2Player文本→存盘/重载
- 等级19拒绝，20允许进入确认；已持有5种其他采集技能仍可确认，6种拒绝；已学桑耕不再出现学习选项
- 确认成功持有技能(genre0/id3/level1/max79/flag0)，按原顺序产生技能效果、Talk、Msg2Player；取消不改变技能
- Gather开关关闭、空NPC名、原main中的map5100早退均验收。正式服务方法另有NEW同地图NPC准入；没有假造原交互距离阈值
- 原主菜单的进阶/遗忘/传送保留并明示不可用；信息和退出分支使用原文
- LearnLifeSkill原失败返回待证。诊断注入证明nil为假、整数0仍为真；没有把0偷偷翻译成false，也没有把注入返回而未改变状态计为真实学习成功

## NEW会话与持久化策略

调用方必须是可信服务器代码或本操作员CLI；ActorToken不是登录凭据，本片不提供网络认证。会话/选项在server私有状态中绑定玩家、代次、NPC、修订，客户端只能回送已发放的不透明选项；不能上传Lua函数名或代码。有效选择在产生业务效果前消费旧选项。新对话替换旧会话，重启不恢复旧选项，2分钟过期，最多64活动会话；这些均是NEW准入规则。

NPC与玩家位置分开保存；GetWorldPos读取实际Actor Map/X/Y。CLI初始化把测试玩家放在来源NPC点，属于NEW操作员初始化，不声称原角色出生点。没有用Unity坐标替换GS坐标。

共享快照保留源控制流的部分效果，保存失败不回滚已学状态，但准确报告Saved=false；后续成功保存会同时保存此前未落盘的内存前缀。未实现选项不触发隐式保存，Saved按当前dirty状态返回，不假报成功。

事件历史采用NEW有界归档：当前窗口最多128条；Lua效果前预留4条，已审入口最多产生3条。窗口不足先把最旧64条写入内容哈希寻址不可变文件，再原子替换提交新链头的快照，成功后才移出内存。归档/快照失败则在Lua执行及选项消费前拒绝；未引用的孤立归档不被当作权威，重启允许核验复用或形成正确的新链。历史分页读取每次最多一个有界块并验证哈希；游标绑定期望末序号，逐块检查连续及终点。启动至少检查链头与快照截点衔接，不无限扫描全部历史；游标只在所属服务生命周期有效。没有删掉旧消息来伪装长期可运行。

归档占用磁盘会随历史增长；磁盘满会明确拒绝/报告保存失败，当前不自动清理孤立文件。Flush(true)+同目录替换未包含父目录fsync，不承诺断电持久性或跨主机数据库事务。

## 验收结果

验收清单见[npc-learning-acceptance.json](npc-learning-acceptance.json)。核心授权状态机已完成独立review与修复复核，发布前运行完整复现。

- C# Release零warning/error，C桥`-Wall -Wextra -Werror`
- 31组、1639条断言：保留鱼怪首片15组回归，加入NPC条件、一次性选项、跨玩家/代次/NPC/修订、重启、过期、会话容量、错误与dirty状态
- 压力600次菜单后仍可学习并保存，605条历史逐序号可读；归档成功而快照失败后的重启幂等、未存历史重启后分叉、不采纳孤立旧历史、窗口上限和64会话回收均通过
- 4个NPC独立进程：初始化、实际JSON-lines会话学习、重启检查、再次会话拒绝旧选项；技能和原消息持久化一致。另保留4进程鱼怪回放
- ASan/UBSan原生测试除原10000次保护调用/500生命周期外，新增4000次dialog ABI入口调用，覆盖字节帧、嵌入NUL/高字节、多整数、nil/0及错误返回。LeakSanitizer仍因环境限制未验收

## 运行

先按[构建说明](README.md#构建与验收)运行完整`verify.py`。它同时跑两条业务链、跨进程及新旧原生ABI测试。

```bash
export LD_LIBRARY_PATH=/your/workspace/acceptance/native
dotnet tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll \
  npc-init server-business/ModernLua/data/npc-learning /your/new/npc-save 701 8 20
dotnet tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll \
  npc-session server-business/ModernLua/data/npc-learning /your/new/npc-save 701 8
```

会话接受有界JSON行：`{"op":"open"}`返回实际菜单、session/revision与选项token；发送`{"op":"choose","session":"所获session","revision":所获数字,"option":"所选token"}`。`snapshot`读当前状态，`quit`结束。工具不接受任意Lua入口名；完整示例和断言在`verify_npc_processes.py`。这是操作员业务接口，不是原客户端协议。

既有默认demo、原server/shared生产源码、原存档与全部未下载远端资源保留。NPC column16和旧STDERR/mixed-rehash暂停仍不解除。
