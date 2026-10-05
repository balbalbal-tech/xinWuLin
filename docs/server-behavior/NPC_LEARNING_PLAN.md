# 第二条业务闭环：泉州李丰收学习桑耕

2026-10-05，范围已确认，实现及验收见[NPC验证报告](NPC_LEARNING_VALIDATION.md)。复用已验收官方Lua5.5.1及C保护桥，不恢复旧VM内部。

## 来源启用和绑定链

源仓库固定 `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`。以下5个原文件均已按Git blob重新校验原GBK字节。

1. `script/isolate/function_list.lua`，`8063c166c9cc29c7b1d22303fa834d90ea6df49c`：old_sys条目为未注释的 `{1,...}`
2. `script/isolate/functions/old_sys/main.lua`，`42ea386696bfe070c64bd3a5b3be68941803f20a`：注册 `event_server_start` 到global/autoexec.lua的handle_event
3. `script/global/autoexec.lua`，`26e3f989b54f5ad4ca2ca7d38303f9180d98a5a7`：handle_event→main→未注释AddNpcQz；其中CreateNpc("村中少年","李丰收",100,1607,2970)，随后SetNpcScript绑定下述脚本
4. `script/中原二区/成都/npc/收耕学习.lua`，`9d1d8115ab55358d39b7bd02e52681e77f9e9248`：实际学习菜单及处理函数
5. `script/system_switch_config.lua`，`860467f047e1d1417d237bb230b218ddc4008504`：Gather索引22，配置值1，IsGatherSystemOpen转到IsSubSystemOpen(22)

补充：`settings/skill/skills_gather.txt`，`de50c940d1eadd015edcc704caea5094406458f7`，原字节已校验，ID3对应“收耕”。脚本给玩家显示的名字是“桑耕”，不擅自统一两者。

坐标是原CreateNpc调用的GS脚本地图空间：map100、x1607、y2970。不等同Unity地图ID或世界Vec3，不自行乘除32、8或16。以上证明源配置/调用链，不证明原GS实际启动或NPC全部生成成功。

## 本片实际闭环

服务端持有来源绑定的NPC身份 → 打开真实对话菜单 → 学习选项 → 等级/已学/数量条件 → 确认或取消 → C#技能状态及原消息 → 独立存盘/重载。

- 主入口在map5100直接返回；NPC名空时返回；Gather开关关闭时显示失业提示
- 等级小于20、已经学习或同类技能数至少6时拒绝进入确认
- 确认调用 `LearnLifeSkill(0,3,1,79,0)`，然后按原真值判断决定消息。取消不改变技能
- 采用server拥有的一次性会话和选项，不接受客户端传入Lua函数名、代码或任意NPC对象。选项绑定玩家、代次、NPC、会话版本；重启不恢复旧选项权限。这些是NEW宿主准入策略，不冒称原网络协议
- 已学玩家的进阶、遗忘、传送菜单保留为明确未实现项，不执行空成功、不删除覆盖需求。信息/离开分支可使用原文
- `LearnLifeSkill`原完整失败返回仍待证；桥接区分nil、整数、字节串，整数0在Lua里为真。未知失败采用明确NEW错误/拒绝，不假设0=false

## 可审计迁移规则

按固定原字节生成模块与来源清单。仅把system_switch_config的Include替换为已证Gather查询适配；原业务函数控制流和GBK文本保留。getn、tinsert、format仅开放本片所需、已验证的兼容范围；未开放的宿主明确失败。不会启动autoexec全体系统或创建原模板对象，也不触碰暂停的NPC column16与STDERR/rehash。

## 验收

19/20级、5/6种技能、已学/未学、开关开/关、确认/取消、主入口map5100、重复/过期/跨玩家选项、代次与NPC错配、先前会话被新会话替换、重启后旧选项失效、技能与消息保存重载。保护桥的异常/资源限额和首片鱼怪回归继续通过。核心对话授权状态机需独立review后发布。

## 此次排除的错误拼接

鱼怪任务变量149不能等同gtask任务ID149（收集血鸦羽）。gtask254夫君遗愿使用物品2/95/827及变量3217，不是鱼怪2/0/304链。gtask274引用Action7001/7002，但当前完整且已校验的gtask_prize.txt无这两行；不自行补定义。泉州野叟main无条件return；gtask isolate注册为注释状态。上述现象进入覆盖缺口，不擅自启用。
