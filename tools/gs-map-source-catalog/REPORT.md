# 原 GS 每图怪物配置、覆盖分母与加载链审计

固定来源：[`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`](https://github.com/balbalbal-tech/gs/tree/5988037fa7f800370581c30c23d3b12a37655a9c)。仅配置来源研究、离线解析与有限静态反汇编；未执行原 GS、未激活世界或改变游戏行为。

## 结论先行

1. 原 GS 确实有每地图服务端刷怪配置。入口是 `maps/map_list.ini` + `servercfg.ini` + `maps/worldset_1.ini`，地图的 `.ini` 控制动态分类/Name/Number，`Npc_S.dat` 给模板key、显示名、脚本引用与候选锚点；每region的 `_Region_S.dat` 另存固定 NPC。三者不能互相替代，Lua/事件另有创建路径，不在静态存量统计内。
2. 原目录有 **693** 个唯一地图 ID；按本仓库 ServerCount=1、ServerIndex=1，原worldset解析选中 **318** 个地图候选。不是317，也不是全部693都在线有效。318中有318份WOR、317份INI、103份动态DAT；缺失/差异详见清单，不宣称实际启动成功。
3. 泉州府西 GS105 是 **5类**，初始创建尝试数85/100/1/85/80，合计351；DAT候选锚点29/44/4/31/30，合计138。不能把24个同模板无赖、138个点或351次尝试说成实际在线怪数。
4. 原模板标识是GBK原名的uint32哈希查找键，不是npcs.txt行号，不是mobile prototype/model ID。五类有唯一原key行和原native hash证据。
5. 原重生延迟读npcs.txt第10列，单位为逻辑帧；四类540帧、小黑兔3600帧。默认18FPS下名义30/200秒，但从进入等待态起计时且严格 `currentFrame > deadline`，不能称精确“死亡后30秒整”或固定30秒批刷。
6. 可立即交付的是已验证的**只读原配置catalog和验证工具**。当前ConfiguredOrdinaryPopulation还不是原GS通用地图加载器，容量、模板展示、坐标/地形、调度、脚本未全部闭合，不能截断/猜填后宣布原地图恢复。

## 1. 每个地图有什么怪，具体记录在哪里

### 路径与入口

原 `maps/map_list.ini` 的 `[List]` 数字key给GS地图ID→地图stem。比如第9行100=`江南区\泉州`；第29行105=`江南区\泉州府西`。

- 动态控制：`\maps\{stem}.ini` 中 `[Main] NpcSorts`，以及 `[NpcSort0..N] Name, Level, Number`。
- 动态候选：`\maps\{stem}Npc_S.dat`。12字节文件头；每类72字节头、scriptLength字节脚本、pointCount×8字节有符号int32 XY。
- 固定记录：`\maps\{stem}\v_{regionY:03}\{regionX:03}_Region_S.dat` 中固定NPC section。文件由地图WOR rect枚举；有文件/无文件必须保留差异。
- 模板：`settings/npcs.txt` 首列为显式原名key，完整54列，而不是worlddb客户端裁剪表。
- 源脚本：DAT中明确给出的script路径。缺脚本不能用同名或旧重建脚本代替；脚本可能额外增删怪，本清单不是所有事件运行结果。

完整可导出清单：`effective-map-catalog.json` 为693地图的源入口、来源、覆盖、诊断；`configured-dynamic-spawns.csv` / `.json.gz` 按**原INI Name→DAT显示名**导出每个实际配置分类，不是盲按数组序号join；`all-dynamic-spawn-records.json.gz` 保留原DAT记录与每点偏移；`region-catalog.json.gz` 保留固定NPC与未解决覆盖。

### 泉州府西 GS105

包路径 `data/maps_s.pak`，Git blob `ef81bca6a2989c585b2456036b11f3bec0ad2337`；27,162,910B；SHA256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`；56,068条KAPK索引。当前本地包逐字节Git blob匹配固定commit。

|包内路径|原字节|SHA256|包offset / fileId|
|---|---:|---|---|
|`\maps\江南区\泉州府西.ini`|477|5197be6a82b57ba11551c2e0ef4e6bb2a72ec806ce7ff00a6297c973c01dcb4f|20485227 / d7e41e9c|
|`\maps\江南区\泉州府西Npc_S.dat`|1709|b0ac086554b0730bc5025d8f5a0090e3010bb5f18960b7e1bed401538e48e4bf|20485616 / c1ab38ef|
|`\maps\江南区\泉州府西.wor`|119|94fdc9b047f3f1c6b66c84a59009f487727d76c128ca3c93b1b58878c35f7681|20485512 / d78c6711|

这些成员没有loose覆盖，前序现存包也没有同hash。原INI第5行NpcSorts=5。

|DAT模板key / 显示名|INI Number(行)|候选锚点|INI Level(行)|原模板等级/HP/重生帧|npcs原物理行|native hash|
|---|---:|---:|---|---|---:|---|
|小白兔 / 野兔|85 (13)|29|1,5 (11)|2 / 50 / 540|329|0xa8d8c1b9|
|小灰兔 / 灰兔|100 (18)|44|8,10 (17)|5 / 104 / 540|330|0xa92c738e|
|小黑兔 / 月亮兔|1 (23)|4|8,10 (22)|10 / 2415 / 3600|331|0xa925bb6b|
|无赖 / 无赖|85 (28)|31|20,20 (27)|9 / 144 / 540|48|0xed830866|
|小野猪 / 野猪|80 (34)|30|20,20 (33)|14 / 385 / 540|335|0xa94e3fec|

INI Name行分别9/16/21/26/32；DAT记录起始offset12/363/834/985/1350。每个point和原行SHA都在 `priority-maps.json`。**模板等级来自npcs第40列；INI Level虽读取，已追初始创建链未使用它，不能将其区间描述为实际随机等级。** HP是原列值，不代表脚本修改后的最终值。

DAT引用五条 `\script\江南区\泉州府西\npc\泉州府西{小白兔/小灰兔/小黑兔/无赖/小野猪}.lua`。固定commit完整script树均无这些文件，data树也无script_s.pak。WOR rect=85,87,101,101，255条region候选路径，171存在、84无文件；固定NPC10条，均为 `藏红花`/`草药`。其坐标和记录来源单列，不算入五类普通怪。

### 泉州 GS100

`\maps\江南区\泉州.ini` 141B，SHA256 `244685b2f2f18735a6fa4fbf214204aa43aee2407bd2ac7ff3f4899a0db8fb0f`，第5行NpcSorts=0；包内没有 `泉州Npc_S.dat`。这只证明此动态路径没有分类，不排除固定NPC与事件生成。

WOR113B，SHA256 `565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3`，rect=76,85,105,102。540条region候选路径，301存在、239无文件；固定NPC38条，source byte/offset/key/name/XY/script及原模板行均在 `priority-fixed-npcs.json`。例如：野叟的显式模板key为谪臣，武器店老板及男装店老板为中原武器店老板，女装店老板为中原绸缎庄老板。不能拿显示名、record序号或原表行号推移动端ID。

两优先地图的region无未解决loose覆盖；文件不存在不自动推为加载失败。

## 2. 全仓覆盖分母与未闭合部分

|口径|map_list全目录|本server1 worldset选中|
|---|---:|---:|
|地图候选|693|318|
|有效源WOR已定位|654|318|
|有效源INI已定位|653|317|
|动态DAT已定位|158|103|
|INI声明正NpcSorts的地图|175|104|
|DAT解码类别记录|461|309|
|DAT候选锚点|32933|23584|
|INI声明类别总数|547|330|
|Name精确join到DAT类别|459|307|
|未join到已解DAT类别|88|23|
|INI序号≠命中DAT序号|20|12|
|已解固定NPC记录，下界|3814|2050|
|未读取差异/loose-only region数量|8692|1023|

这是配置覆盖清点，不是在线活跃NPC数量。名字join未命中不补造模板；INI/DAT顺序不一致需审慎，因为原初始点分配按DAT index访问对应INI Number。全仓有40地图NpcSorts与DAT记录数不同，server1中15个，不能忽略。至少一个动态DAT仅2字节（map5079）不能按此格式解码，清单保留错误。

region清点保留92,565条不同候选路径，对92,564个唯一hash查包；包中47,008个hash存在。有一对不同路径哈希碰撞（千寻塔一层与主战场），两路径的包/loose文件均缺失，不改变各图计数；已按路径分别保留，见region-path-hash-collisions.json。不同地图复用stem时统计可能按map重复，而唯一region目录不重复。对原loose区域文件若与包相同Git blob可闭合；若不同或loose-only且尚未取字节，明确留`effectiveResolved=false`，固定NPC总数只作下界。没有把包内容冒充被loose覆盖后的有效内容。

数字317→318的校正：worldset_1.ini第174行 `World_885=1;;;…`，原KIni slot0x78→0xf58aae→0xf61f48读十进制前缀1；0x6e7805消费结果。以“整段必须纯数字”筛选会错漏885。精确字节与有限反汇编在 `evidence/worldset-selection-proof.json` 及三份worldset/integer汇编。原servercfg第2、3行ServerCount=1、ServerIndex=1。

未匹配分类中，Number>0的声明全目录76个、server1中13个，其余为零数量或空分类，不应全部描述成“缺怪”。所有已解动态/固定记录共引用399个原模板key，396个在完整npcs表中具有唯一原key及唯一native hash；剑狂、宋江、蚩火坛主各有两个同key行，重复覆盖语义留待追证。没有引用key完全缺失。详见source-npc-template-joins.json.gz，包含原字节hex、原行SHA、全部54列及明确null移动ID。

本审计没有遍历并解释9864条script树项的全部事件逻辑，也没运行原GS。因此“全部可运行地图/所有事件生成怪”的分母仍UNKNOWN；本次给的是可复核完整目录与明确缺口。

## 3. 原加载优先级与native consumer

### 源文件选择

- 原0x452263调用0xf558fc设优先开关为0。0xf55a87先选择loose分支，0xf80fce→0xf810b1 fopen；失败再包分支0xf59772→0xf5e850。
- `server_package.ini` 配置serverlist、update_s、settings_s、maps_s、script_s。0xf5e8e8按INI键0..31加载成功者；包文件缺失时继续下一键。0xf5e7de按成功数组索引0起首次命中。
- 完整固定data树没有update_s/script_s。已核serverlist3索引与settings_s1517索引不含本次任何地图WOR/INI/DAT或region候选hash。因此maps_s成员选择在现有仓库范围可确定。
- 60份实际loose地图入口覆盖文件均用fetch_file base64恢复并逐个Git blob核验。不能只扫loose maps目录便断言地图无怪。

### 地图与动态怪

0x6e7469附近读map_list，0x6e75e8读ServerCount，0x6e7646读ServerIndex列表，0x6e76ec构造worldset_%d.ini，0x6e7805解析分配，0x6e79c7调用地图加载0x6da5a6。

0x6db5c2读地图INI与DAT →0x6dc0ac按INI Name/DAT displayName strcmp，最后命中 →每类循环Number次 →0x6dca70选锚点/方向偏移 →0x4ca85e哈希DAT模板key并分配初始化 →0x5ad3f6按模板写NPC属性。

模板链：0x4c7815→0x5f6eec装载settings/npcs.txt；首列名在0x5f70cd经0x4b306a算uint32 key，0x5f70db另存行序号；0x5f816a按key取模板。old/new名称替换表两路径同Git blob99cb3bf35cc0aa4940f6c5656689205aef2df708，因此此版本不存在old→new名称内容差异。

动态点位会优先未占用锚点或用PRNG(pointCount)回退，再PRNG(64)选方向并逐步偏移，最终坐标不必等于DAT锚点；不是全地图均匀随机。完整地形枚举语义和运行时概率分布UNKNOWN。复活复用同一NPC并重新选点，不是定时全图灌入Number个新实例。

单位证据：原col10→template+0x54→NPC+0x18c0；0x5ba2c7设置deadline=globalFrame+delay；state6回调0x5bf1e6检查严格大于deadline；0x67b4bf..d3每逻辑步frame+1；0x4b000c默认FPS18，可由0x4b137a改速。

完整地址、原机器码SHA、字段流、未知项：`native-loader-audit/AUDIT.md` 与 `audit.json`。原packed blob dc8bf07d56e203fba4999f2c08d2f87ad8c903cc；原SHA256882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884。已用自编标准库LZMA按已有配方在内存独立重解五块，逐字节等于derived SHA256ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。没有执行任何原二进制或恢复包代码。第一小片冻结时标注“独立重解pending”，后续本报告与static-byte-verification.json已闭合此项。

### 固定region记录与原坐标

0x6ce20d从Region_S目录第三项（zero-based section2）调用0x6ce4aa；12字节section头首int32是记录数，每条80字节固定头，offset78给scriptLength；0x6ce626调用同一0x4ca85e，anchorIndex=-1。固定记录也是创建尝试，不保证在线数量。

0x4cb2a5→0x6d9ade确证regionX=truncTowardZero(x/512)、regionY=truncTowardZero(y/1024)，负数不是floor。局部32单位网格及10位余量也在原consumer可见，但跨到当前mobile的投影仍未闭合。独立重解48条记录，字段/offset/recordSHA/section边界/所属region全部PASS：GS100的36个非空region含38条，GS105的9个含10条。raw72/74/76在wrapper不消费，业务含义UNKNOWN；未命名成等级/方向/阵营。详见native-loader-audit/region-audit.md和region-audit.json。

## 4. 能否通用读取/转换到当前ConfiguredOrdinaryPopulation

可以通用**读取与校验**，本次已实现离线目录、精确来源和Name join；不等于可以立即通用**激活**。

必须保留原数据：GS map ID、原GBK stem/key/name、源blob、分类控制、DAT候选、固定region记录、原npcs字段、脚本引用、明确缺口。hash是GS模板lookup key，不自动变成客户端prototype/model ID。

当前适配边界来自现有重建代码：Preflight固定map8/GS105及NEW入口/间距；MobileBootstrap固定registry、统一health/lifecycle与普通槽33；MobileCombatAutomaticRebuild直接ForMap(8)。当前无赖HP144/540帧与原表该行相符；不代表其他四类可共用144/540，也不代表24或NEW布局有原来源。

mobile8/resource10008/GS105、mobile25/resource10025/GS100：在当前 `shared/New_MobileMapDefinition.cs` 的West/Default声明可复核；GS本仓库只证明100/105名称stem，不提供mobile/resource号。本轮未独立重验原mobile表，所以跨端桥仍标为当前适配声明，而不是从GS查出的字段。更不能借worlddb作为GS刷怪权威。

## 5. 第一最小交付、后续激活与阻塞

优先两图目录已在 [首片提交 847d7949](https://github.com/balbalbal-tech/xinWuLin/commit/847d794990001ee0845a037d0448ddfd2702d702) 保存，80 文件，不含 PAK 或 ELF。`FIRST_SLICE_FILES.json` 给出精确字节清单；本次增量保持这些已保存文件及后续 33 个 native-loader-audit 文件逐字不变。优先两图涵盖 50 个保全包成员、795 个 region 目录项、五类 138 个锚点/351 次初始尝试、38+10 条固定记录与 npcs 原行 SHA。

验证：`python verify_priority.py --maps-pak <原maps_s.pak>`，只使用Python标准库解包数据，不加载原GS。原包SHA必须匹配，拒绝换版本/损坏包。

建议接入最小单位先为 **GS105完整源catalog导入但不激活**：不截断五类、不裁掉候选、不把脚本缺失静默通过；将当前NEW24怪布局和原配置来源明确分开。后续按机制逐地图激活。

本来源目录不提供下列运行能力的证明，不能据此替代其它组件的独立验收：
1. 五类GS模板hash→实际移动端展示/资源的精确桥尚未闭合；当前1183/4058不能当全类模板。
2. GS世界像素/region/地形检查→当前移动坐标策略不是同一空间，不能把当前NEW锚点变换称原位置。
3. 原 351 次创建尝试必须经过显式容量/空间机制检查；普通固定容量不能被静默当成全图容量，更不能截成 24 后宣称完整原地图。
4. 原选点占用计数、PRNG共享状态、方向偏移、失败行为、死亡等待后重选点与真实调度未全部接入。
5. 五条动态脚本缺失及全局Lua事件不完整，须明示“不支持/未知”，不可伪造作用。
6. 全仓loose差异region、Name未匹配/索引不一致/损坏DAT仍需逐批闭合，不能用优先地图成功推广为全693可运行。

## 证据与字节规则

`source-manifest.json` / `loose-manifest.json`保留commit/path/blob/SHA/byte size；原工具响应在evidence。少数GBK/Latin1内容虽请求base64仍被连接器转成UTF-8，使用严格逆编码且**仅在Git blob等于固定tree时接受**，原fetch回应同时保存；未用fetch_blob的UTF8显示结果冒充原bytes。可读JSON显示仅用于展示，hash始终针对原字节。

机器清单主要是配置事实及静态推导。凡在线实例数、最终坐标、最终属性、墙钟复活间隔、脚本事件效果、跨端资源映射无法原证的地方，均不猜填。

## 复跑与产物状态

首片 80 文件及 native-loader-audit 的 33 文件保持已保存字节不变。最终便携源码已在独立复制目录真实执行四个目录脚本及 verify_priority.py，五次 exit 0。三份 CSV 逐字节相等；九份 JSON/压缩 JSON 逐值、逐数组顺序相等。完整 region 目录外层数组顺序不同，但 92,565 个唯一 path 及每条完整记录（含内部 NPC/点顺序）严格相等，不称外层逐序相等，也不重排冻结目录。精确脚本 SHA、输出 SHA 和逐项比较见 evidence/full-reproduction-verification.json；stdout/stderr 的路径标签化副本见 evidence/full-reproduction-run.txt。

完整复跑先复制本目录到独立输出目录（不要覆盖冻结目录），设置 GS_MAPS_PAK、GS_SETTINGS_PAK、GS_SERVERLIST_PAK 为已核原包，GS_SPAWN_AUDIT_DIR 为输出目录，再依次运行 effective_catalog.py、finish_catalog.py、join_dynamic_catalog.py、join_npc_templates.py。它们只使用 Python 标准库读数据，不运行原 GS。目录不携带 maps_s.pak、settings_s.pak、serverlist.pak 或 ELF，也不内嵌 serverlist.pak 的 base64。serverlist 的 pin 见 evidence/serverlist.fetch.json：Git blob c51b3b7c8752449ccce96001720ff4adf8198770、4673 字节、SHA256 a71eee3d221b7213da36b4755352789d3c7f0fe960b0cd790299e64faa8f760d；settings Git blob 为 a88deccfd26eadf9faa1763faf4c8dfa9e959aa5；maps 原包 pin 由 verify_priority.py 校验。所有输入固定到本文 GS commit，不是开箱自包含的原 GS 运行包。verify_manifest.py 只验证归档的冻结字节；重跑后的 gzip 时间元数据可能变化，结果等价应按 JSON 内容比较。

旧map-catalog.json / spawn-records.json仅是早期包内扫描，未解loose覆盖，不能作最终有效目录，本次完整交付排除这两份旧产物。原first-slice为历史冻结快照，完整报告及补证是后续增量，不改变冻结ZIP/hash。
