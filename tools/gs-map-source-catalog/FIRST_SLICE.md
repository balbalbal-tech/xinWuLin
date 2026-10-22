# 原 GS 100/105 刷怪来源目录，第一小片

这是纯只读数据目录与原字节验证工具，不激活新刷怪、不改玩法、不运行原 GS。
固定仓库：`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`。

## 已核结果

- 泉州 GS100：`maps/map_list.ini` 第9行，stem `江南区\泉州`；`\maps\江南区\泉州.ini` 第5行 `NpcSorts=0`，包内无 `泉州Npc_S.dat`。region 固定 NPC 38 条，显式 key/name 坐标和 script 均已导出。野叟 key 是 `谪臣`；武器店老板和男装店老板 key 都是 `中原武器店老板`，女装店老板是 `中原绸缎庄老板`。不从显示名推数字 ID。
- 泉州府西 GS105：`maps/map_list.ini` 第29行，stem `江南区\泉州府西`；`\maps\江南区\泉州府西.ini` 和 `\maps\江南区\泉州府西Npc_S.dat`。
- 五类模板 key/显示名/Number：小白兔/野兔/85；小灰兔/灰兔/100；小黑兔/月亮兔/1；无赖/无赖/85；小野猪/野猪/80。DAT 候选锚点数分别29、44、4、31、30，共138。Number原consumer是初始创建尝试数，共351，不是351个确定存活实例，也不是每锚点一只。
- GS105 region 另有10条 `藏红花`/`草药`，不混入五类普通怪。
- GS100 `.wor` rect=76,85,105,102，共540候选region文件路径，301存在、239无文件；GS105 rect=85,87,101,101，共255路径，171存在、84无文件。不存在文件不自动等同地图不能加载。两优先地图没有未解决的 loose region 覆盖。
- 完整 npcs 原表为699994B、4952数据行、54列，Git blob `5e5d855977571fe3d577b615a24ab88ab1d15c57`；机器清单列出原行字节SHA和完整列，而非拿行号当templateID。
- 五类原表HP为50、104、2415、144、385，原表重生帧540、540、3600、540、540。INI Level 与模板等级不是同一来源，不能把INI20,20直接当无赖最终等级。精确运行时字段流另见native审计，不在本片猜填。

## 原加载优先级证据

`evidence/native-loose-first-init.asm`：原启动函数0x45220e在0x45225e传0、0x452263调用0xf558fc，设置全局0x1e9c9e0=0。
`native-vfs-open.asm`：0xf55a87据此选[1,2]；分支1调用0xf80fce，最终0xf810b1 `fopen`读loose；分支2调用0xf59772，经0xf5e850读包。
`native-pack-list-load.asm`：按server_package.ini数字键0..31加入成功打开的包，缺失包继续；`native-pack-index-order.asm`：0xf5e7de从索引0往后首次命中。
原配置顺序serverlist.pak、update_s.pak、settings_s.pak、maps_s.pak、script_s.pak。固定仓库data树没有update_s/script_s；serverlist/settings索引与地图INI/WOR/DAT及本次全部region路径哈希均无交集。

## 文件与复核

- `source-manifest.json`：原仓库路径、commit、原blob/SHA256、原字节策略。
- `priority-maps.json`：两地图INI/DAT/WOR包成员来源、原行、五类原模板完整列、138个候选点及DAT偏移。
- `priority-dynamic-spawns.csv`：五类的紧凑可读表。
- `priority-fixed-npcs.json`：48条固定NPC、原region来源和对应npcs原key行。
- `priority-region-directory.json.gz`：795个region候选路径的存在/不存在/包成员哈希目录。
- `raw/`：必要原INI/DAT/WOR和含固定NPC的region文件；`npcs.original.txt.gz`解压后为原699994字节。
- `verify_priority.py` + `extract.py` + `catalog.py`：标准库离线解包/校验，不执行GS。

复跑：`python verify_priority.py --maps-pak /path/to/original/maps_s.pak`。先核整个原包Git blob，再核50个保全成员和795条region目录，138锚点、351初始尝试、48固定NPC以及原表行字节。原包不重复打入此小片，需提供原27162910B包，manifest给出精确SHA256。输入包由上述参数显式提供；本目录不保存或推断开发机器路径。便携工具只调整输入要求，不改变解包和验真逻辑。

## 边界与接入阻塞

- 这是正式原配置来源目录，不是原服运行成功声明。未运行原GS。
- 源模板key可精确join；native使用模板名hash查表，hash不等同客户端显示ID。当前模板数字ID字段留UNKNOWN。
- 五条动态脚本引用在固定commit完整script树找不到；无script_s.pak。不能承诺这些事件有效。
- mobile8/resource10008→GS105、mobile25/resource10025→GS100是当前适配桥声明，非本GS目录自身定义。不要将worlddb裁剪表当GS刷怪权威。
- 当前ConfiguredOrdinaryPopulation硬编码map8和NEW入口/间距，普通槽33，小于原GS105的351次创建尝试；不能截断24后称为恢复原地图。还需模板/资源展示映射、原region坐标转换、容量、选点与重生调度。先完整只读catalog导入，再按已验证机制逐地图激活。
