# NPC 配置、出生与脚本绑定

本页所列源路径统一固定在 GS 提交 `5988037fa7f800370581c30c23d3b12a37655a9c`。原 Git blob、原字节 SHA-256、大小、编码与链接见 [source-provenance.json](evidence/source-provenance.json)；带原行号的正文见 [source-excerpts.json](evidence/source-excerpts.json)。ELF SHA-256 为 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

## A. 地图文件出生链：代码已定位，具体泉州记录待包核验

| 环节 | 直接证据 | 结论边界 |
| --- | --- | --- |
| 世界选择 | `0x6e7430` 读 `\maps\map_list.ini`；随后拼 `\maps\worldset_%d.ini`；`0x6e79c7→0x6da5a6` | `maps/map_list.ini:9` 的100映射 `江南区\泉州`，`worldset_1.ini:2` 列 World_100=1；具体启动 ServerIndex 仍需有效配置 |
| 地图基础数据 | `0x6da5a6` 按 List[十进制mapId]取字符串，`0x6da6c5` 拼 `\maps\%s.wor` | 不是把 mapId 直接当文件名。`LoadMap` 是原日志名，未把旁边 STL 析构符号当函数名 |
| 区域 | `0x6dacdc→0x6cdf44`；后者使用 `\%sv_%03d`、`%s\%03d_Region_S.dat` | 要根据原区域矩形枚举实际路径；不能用搜索索引位置造区域 |
| 固定 NPC | `0x6ce20d→0x6ce4aa` 读12字节段头，逐条80字节记录，记录+78的uint16给脚本长度，最大127；`0x6ce626→0x4ca85e` | 记录有模板/显示名称/位置/脚本；字段完整布局尚未全部命名。长度约束是已见机器码，不是完整安全解析证明 |
| 随机出生 | `0x6dad33→0x6db5c2`，原日志 `LoadRandomNpc`；读取 `.ini` 的 `NpcSorts`、`NpcSort%d`/Name/Level/Number，再拼 `\maps\%sNpc_S.dat` | 与固定区域出生是不同数据路径，不能混成一种表 |
| 随机记录 |12字节头；每条72字节，+68 uint16位置数，+70 uint16脚本载荷长度，脚本后为位置数×8字节；`0x6dc3a7→0x4ca85e` | 罗浮山样本精确247B：山熊/山熊、16对原坐标、35B脚本载荷（34B GBK路径加1个NUL）。第一对原始int32值为(46848,92672)，未把未知字段或坐标单位猜成Unity值 |

`maps/江南区/罗浮山.ini:4–13` 原值为 NpcSorts=1、Name=山熊、Level=12,12、Number=321。`Npc_S.dat` 的一个种类记录与321只目标数量不矛盾：16对点不是321个独立实体。样本脚本路径 `\script\江南区\罗浮山\npc\山熊.lua` 在松散脚本树未找到；文件系统/包仍须核验。原加载器会在脚本验证失败时清空记录中的脚本路径，不允许把这个缺口补成新AI。

## B. 文件系统边界

`server_package.ini:1–9` 列 `\data` 下 serverlist/update_s/settings_s/maps_s/script_s 包。树里存在：

- `data/maps_s.pak`，27,162,910B，blob `ef81bca6a2989c585b2456036b11f3bec0ad2337`
- `data/settings_s.pak`，3,532,496B，blob `a88deccfd26eadf9faa1763faf4c8dfa9e959aa5`

`0xf55a87(path,0,0)` 在全局 `[0x1e9c9e0]` 非零时按后端2→1，否则按1→2尝试。后端2 `0xf59772→0xf5e850` 使用 `g_EnginePackList`；后端1 `0xf80fce` 规范化路径分隔符再读松散文件。这个全局值的最终启动设置尚未在本页定论。

松散地图树没有泉州不能排除包数据。独立包解析已经命中 `\maps\江南区\泉州.wor`；此处不复制其尚在工作的解压器，不宣称已读到全部泉州出生记录。

## C. 真实动态出生：行脚与捕头

1. `0x4aff4f` 初始化脚本系统并在 `0x4affda` 调用脚本数据中心初始化；源 `script_data_center.lua:16–22` 调用 `IsolateCenterImpl:_init`
2. `isolate_center_impl.lua:173–186` 加载 function_list；该表 `script/isolate/function_list.lua:19` 启用 `\script\isolate\functions\old_sys\main.lua`
3. 已启用的 old_sys 文件 `:21–23` 注册 `event_server_start → \script\global\autoexec.lua / handle_event`。不能把另外存在的 `script/global/main.lua` 当成已注册入口
4. ELF `0x4b0e27`引用 `event_server_start`，`0x4b0e42→0xd6d774` 分发；autoexec `:29–30` 调 main，`:44` 调 Addsh，`:45` 调 Addtj
5. Addsh `:493–494`：`CreateNpc("挑担的","行脚商人",100,1462,2922)`，把返回 NPC 索引传给 `SetNpcScript(...,"\script\中原一区\汴京\npc\行脚商人.lua")`
6. Addtj `:510–511`：`CreateNpc("官府衙役","捕头",100,1518,2988)`，绑定 `\script\中原二区\成都\npc\捕头.lua`

这证明配置/脚本中的可达调用关系，仍以脚本成功加载、前置初始化不抛错、目标地图存在、CreateNpc成功为运行前提；未执行原GS验证这些前提。`CreateNpc`、`SetNpcScript` 的原Lua注册入口分别是 `0xe3923a`、`0xe4af64`。

## D. 三个 NPC 与被撤权的历史参考逐项对照

| NPC | GS真实证据 | 历史Unity夹具（仅标识旧实现） | 不得推导 |
| --- | --- | --- | --- |
| 行脚 | 动态出生已证：GS100/(1462,2922)/挑担的；模板 `npcs.txt:463`、资源 `普通npc资源.txt:447`→076.mesh；精确脚本绑定见上 | 旧spawn24883/entry1455/model4130 | 不把076.mesh强套成4130，不把原GS二维坐标投成旧夹具位置 |
| 武器店老板 | `npc_search.ini:5–7`只给定位(1386,3002)；模板 `npcs.txt:220`中原武器店老板，资源`:205`→003.mesh；泉州脚本`:6–8`为Sale33 | 旧spawn24834/entry1438/model4115 | 尚未从区域/包记录证明这名NPC的实际模板/脚本绑定；同名和搜索位置不能补证 |
| 野叟 | `npc_search.ini:2–4`定位(1447,2800)；候选模板 `npcs.txt:248`谪臣，资源`:233`→011.mesh；泉州野叟main`:12–13`直接返回 | 旧spawn24849/entry1116/model4075 | 模板候选不是已证出生绑定，不能沿用旧教学、旧夹具任务或启动入口 |

历史列来自此前已经记录的夹具标识，**没有重新读取worlddb或任何派生数据来推导GS**。三者不存在已验证跨版本映射。`npcs.txt` 是模板表，不含本阶段所需的对话脚本绑定列；普通NPC资源是模型名联结，也不是出生表。

## E. 原名保留原则

`KSubWorldSet`、`KNpcTemplate`、`KPackList`、`KTrigger`、`KPlayer`、`KNpc` 有原符号/RTTI支持；`LoadMap`、`LoadRandomNpc`、`AddNpc`有原日志字面量支持。自写代码可在对应职责上保留这些已证名字。不能把本报告中为说明职责而用的“段头”“位置数”“动态出生链”伪称恢复了原成员名或完整类定义。
