# 李丰收：原三目标传送与自有世界成员状态

2026-10-05。串行完整verify通过：57场景/2079断言；任务、学习、经济、传送各4个独立进程（合计16）；原生10000保护运行、500生命周期、4000对话/2000经济/3000传送ABI调用通过ASan/UBSan。LeakSanitizer因环境追踪限制未运行。精确源哈希和计数见[npc-transfer-acceptance.json](npc-transfer-acceptance.json)。独立只读review覆盖核心跨实体状态机、资源寿命/锁、原生ABI和持久化预算，无阻断；review不是另外一次执行测试。沿用已验证的原模块字节和官方Lua5.5.1保护桥；没有替换默认demo或原客户端入口。

## 实际玩家状态闭环

已学桑耕的来源主菜单→“送我去桑耕地图”→三个村的原文说明→“我要去”或取消。确认只接受服务端发出的不透明一次性选项，精确映射到以下三元组：

| 来源目的地 | Map | X | Y |
|---|---:|---:|---:|
| 青水村 | 713 | 1477 | 2948 |
| 盈民村 | 718 | 1708 | 3405 |
| 岚岳村 | 723 | 1700 | 3448 |

此处是原脚本整数坐标，不猜单位、乘32、Unity换算、障碍或距离。采集配置的originY 2949/3406/3449是不同的分区原点，未替换原落点。

原 `GotoWorld` 按顺序调用 CleanInteractive、LeaveTeam、SetFightState(0)、NewWorld。当前自有host真实执行：清除当前NPC选项/交互身份；从完整持有的队伍中移除该非队长；设置角色和平状态；从原世界成员集合移除并加入目标世界，更新并保存Map/X/Y。角色的现金、1941、配方和技能不参与该无费用支线。

清交互之后，正在借用的Lua VM仍运行至源函数返回，才销毁会话。任一宿主异常在原生保护调用内结束，不跨托管帧longjmp。运行结束后尝试保存已经发生的有序效果，不伪造全事务回滚。四个宿主的完整原失败语义尚未证明，当前错误前缀/NEW准入政策均独立标识。

## 真实资源、状态与未知

- 精确SHA256锁定实际27,162,910字节 `maps_s.pak`；复用此前已接受的KAPK只读解压模块，提取并持有100/713/718/723四世界的WOR及861份现存Region_S原字节。未执行原GS、未处理暂停NPC列分支
- 同一PAK内map_list原路径与worldset_1的四个启用键均检查。机器来源表[npc-transfer-sources.json](npc-transfer-sources.json)列出原blob、各资源哈希、现存/缺失边缘计数。原map_list有混合编码注释，检查ASCII键对应的原字节，不将转码后的整份文本作为权威
- 资源存在不证明落点碰撞、地图可通行、原GS启动成功、全NPC出生或完整采集玩法。原语义未证的NewWorld拒绝映射是NEW有限资源政策
- `ActorTravelState`显式持有FightState、PartyId和交互域；旧存档缺失仍为Unknown。没有将缺失状态解释成和平/未组队。`Parties`与每个角色反向引用及代次一致校验。队伍数据来自明确的自有server状态/测试seed，不声称是原上线初值
- 只支持明确无队伍，或完整持有的非队长且离后仍至少两人。队长转移、小队解散等效果前拒绝，继续保留为待证目标。其他交易/制造等未知交互域也拒绝
- 世界成员是服务内实际集合；成功保存后的重开由各角色Map重新构建。构造时未知世界拒绝。资源owner失效会如实报告；若已开始源链后资源失效，只保留此前真实清交互/离队/和平效果，不假称换世界成功

## 服务端授权及NEW元数据边界

玩家与NPC身份、代次、当前地图、会话版本、位置、期限及队伍版本再次检查。原来源绑定在100图；到目标后不能继续操作原NPC。未发现可据以规定距离半径的原依据，因此此处可信server调用方必须已经确认合法交互；不对任意同图客户端请求开放。

`SetPositionFromServer`是明确的可信服务器位置更新接口，可移动并同步真实成员索引/失效旧菜单。它不代表客户端移动协议、路径/碰撞或地图无条件通行许可。客户端认证尚未接入。

原三个`#GotoWorld(...)`字符串只作白名单键；类型化native入口传三个int64实参。不会eval用户字符串、开放任意函数名、暴露原生指针或补空宿主函数。旧库白名单、文本加载、内存/指令限额和异常诊断防护沿用前片。

原角色2MiB序列化预算、128×24KiB事件窗口、每次8事件预留和归档协议保留；传送固定最多4事件、角色最多3次revision修改，在效果前预留。另加NEW队伍256KiB总数据上限与64字节入口余量，每组最多64名且全部身份可验证。不提供未知组队创建/队长转移功能。

保存保持独占、临时文件、Flush(true)+rename，无目录fsync保证。只验证正常进程重开的一致性，不声称断电durability。失败保存不撤销内存状态，后续另一角色成功保存共享快照也会一并提交此前效果。

## 执行入口

完整验收需同时传官方Lua源码包、指定dotnet与来源锁定的maps_s.pak，详见[README](README.md)。不安装系统库；Linux x64已验，其他平台未验。

```bash
export LD_LIBRARY_PATH=/your/acceptance/native
CLI=tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll
DATA=server-business/ModernLua/data/npc-learning
# player generation level skillLevel skillMaximum fightState explicitParty explicitInteractionDomain
dotnet "$CLI" npc-init-transfer "$DATA" /your/new-transfer-save /path/maps_s.pak 901 3 90 79 79 1 no-party owned-npc-only
dotnet "$CLI" npc-session-transfer "$DATA" /your/new-transfer-save /path/maps_s.pak 901 3
dotnet "$CLI" npc-inspect-transfer "$DATA" /your/new-transfer-save /path/maps_s.pak
```

JSON-lines session使用既有open/choose/snapshot/quit操作；choose必须使用刚签发的Session/Revision/Token。跨进程旧token不可用。该CLI是可信操作员测试入口，不是网络玩家接口；旧CLI仍可读取旧格式而不会补造旅行状态。

## 验收清单

原43场景全回归；四世界实际资源/包篡改/截断/尾字节；三目标坐标与成功重载；非队长真实离队及其他成员不变；Unknown、其他交互域、队长、小队和未绑定资源效果前拒绝；取消、跨玩家、NPC代次、位置/地图变化、会话过期、队伍revision变化；4个宿主错误点的精确前缀和重载；资源失效、保存失败及另一角色共享快照；类型化native参数与非法tuple；元数据溢出/损坏图拒绝；50次往返、400条事件跨归档存续。真实独立进程与原生ASan/UBSan结果以最终机器报告为准。

边界没有解除：原客户端未接入；完整地图/采集/碰撞玩法、队长/小队及未知宿主失败语义待证；旧STDERR/mixed-rehash和NPC column16保持暂停。
