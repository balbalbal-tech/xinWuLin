# 262 物品机制审计与下一闭环方案

状态：仅审计/设计，尚未增加生产玩法。基于已验证 261 的独立云端副本；261 不修改，262 不提交。此文不是“480 种物品已实现”。

## 实际重新验证

完整 GS usable.txt：commit 5988037fa7f800370581c30c23d3b12a37655a9c，settings/item/usable.txt，blob 55597aab9f4d748a925bdc056cccb6c22c6d3dcb，SHA256 3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7，115583 字节，GBK，480×30。完整格保留在机器报告，而非截字段建立另一权威表。

实际链接当前 C# Load/Require 的小项目重新构建通过，1939 自测通过。完整机制报告的 6 组来源/伪造/缺行负测通过。3 项仅可解析；实际 Root 闭合准入只有 42/45。422 未授权，477 行未支持，不自动发物。

## 精确候选与不能跨过的缺口

观音莲：物理行 474，GS (1,0,422)，不是 (1,0,66)。66 是列8/12百分比。表头及全部原格见 medicine-mechanisms.json。与续命丹行120相比：名称、Particular、stack 999 vs99、percent66 vs60、图标、说明、地面资源、等级3 vs7、交易1/丢弃0 vs空、冷却18 vs3240等不同。共同 primary/third 为 imme_life_percent_add、无第二/第四效果、无持续/脚本、替换1、PK -1、effectID199。相同符号/ID是数据事实，不是原效果实现证明。

另外七个即时百分比候选并不能安全替代422：43/46替换列为空；32/48/49是多效果，134/138还需要脚本。不能擅自把空替换当1、把多效果丢弃，或跳过脚本。

原表“等级”并未写“使用所需角色等级”。现实现仅存 SourceGrade，库存 RequiredLevel0 是显式 NEW，不能从3/7猜成长门槛。SourceCooldown 原整数保留，不换算秒/帧；其实际生效条件、override及PK分支尚缺原函数体。SourceEffect199仅为数字 metadata，当前 Registry 不按199执行原GS效果函数。

公式原始证明仍缺：当前云端 baseline server/GS、Online及已恢复相关说明中，仅找到历史注释 HP713F58/713D2C、MP714216，没有对应反编译函数体。这里不声明已搜索整个远端GS全部历史，更不运行旧GS binary。现公式是复用既有乘、signed除100、截缺口实现。表字节身份已证与公式原行为未独立重证是两层证据。

## 当前实际消费者链

- MobileImmediateMedicineCatalog.Require：完整行存在性/tuple唯一、两项相同effect、空额外effect/持续/脚本、替换1/PK-1；数值进入definition。
- MobileMedicineDefinitionRegistry：完整原表/每行SHA归档，Active明确仅42/45；不是全表授权器。
- BusinessStore.MobileRootMedicine：NEW封闭非PK、105/110、fixed4..7、once100每类、99+1；原grade不冒充角色级门，冷却未恢复为原时间。
- StageUseV2：可信活动descriptor、权限/真实库存/资源/版本/时钟，纯Apply后原子扣1、发布receipt。
- BusinessServer.MobileRootMedicine：permit绑定，原88后再次验证配置epoch，再准备Registry恢复，持久事务与实际runtime一致发布。
- NewMobileRuntimeRegistry/FiniteMetricHealthRecovery、FiniteMetricManaRecovery：验证实际held owner、revision、before/after和attr9b，再写HP/MP属性。它们消费已算结果，不是原GS药品分派器。
- Shared/client：v1精确旧摘要和+63/+66；v2descriptor归档与actual85，旧客户端受控拒绝；261纯认证预检/commit保持。
- 冷读：完整源/行归档与receipt数学复核。261 基线中2项通过真实TCP/冷读；262 的新候选能力见下节。

数量消耗1、一次供给100、实例namespace4..7是NEW规则，不来自原表maxStack。交易/丢弃未实现，不能因某行flag允许便自动开放。

## 设计决策与 NEW 实施边界（已获本批实施批准）

不推荐直接扩现v2 tuple枚举。观音莲目前只适合作为显式 NEW 可选适配候选，而不能称原GS完整还原。若要求原GS条件/冷却/等级全等，当前应保持拒绝，先补原函数证据；不能移除限制来推进数量。

若允许NEW封闭测试适配：独立配置授权清单仅一条 (1,0,422)，显式 enabled=false 默认，来源SHA/完整行SHA、界面映射、最大一次供应1、允许来源/操作与封闭域全部版本化。不以“可解析”推导授权。66%的效果沿既有公式，等级/PK/cooldown等每项NEW差异必须明确，未经确定不填猜测单位。库存使用原stack999作为定义上限但一次只给1，不把999当供应额度，不开放买卖/丢弃。

版本必须新建v3解释器，而不是修改v1/v2规则：首次实际合法新grant才迁移owner3，旧1/2账和摘要作为不可变boundary保留；之后统一v3序列记录新旧药的操作，不能在冻结旧账后偷偷追加旧格式。新receipt绑定完整定义/授权策略/原行/实际before-after/实例/修订/时钟。旧Host必须拒绝owner3，旧client在认证预检阶段拒绝，无账号或ticket副作用。v3 archive缺失/混用descriptor/删boundary均fail-closed。

实例分配不能占用8/9或盲用10：261装备已使用动态实例。应复用同一inventory next-instance并以ledger归属辨识，各域并集校验且跨药/装备操作id唯一。旧4..7保持原解释，耗尽也保留历史身份。Wire identity须先审计装备/药全namespace，不能靠新instance直接移位造成碰撞。新grant/use必须进跨技能/装备时钟与资源账一致性校验。

初始设计时的拟定文件名（实际交付以 CHANGE_MANIFEST.json 和三个小 hooks 清单为准）：
- 新增 shared/MobileConfiguredMedicineProtocol.cs，Online/ConfiguredMedicineCatalog.cs，Online/BusinessStore.MobileConfiguredMedicine.cs，Online/BusinessServer.MobileConfiguredMedicine.cs，client/Networking/MobileBootstrap/MobileBootstrapClient.ConfiguredMedicine.cs，以及单独NEW授权配置。
- 药品专属 MobileRootMedicineProtocol/V2、Store.MobileRootMedicine/V2、Registry 与client.RootMedicine只增显式v3分派，不改变旧解释器数学/摘要。
- 共享 Protocol.cs 只新增药品v3能力；BusinessServer.cs/MobileBootstrapClient.cs 仅纯预检+统一commit小hooks。
- MobileRootWeaponExtension库存并集/NextInstance、Integration时钟、Metric/资源历史校验与显示wire小hooks需root统一，不能覆写装备或技能更新。

必需真实测试：原422完整行→可信配置→授权grant1→实际HP1恢复到70(105*66/100=69)→原88/Registry/客户端85/receipt→不同OS进程冷读；仅配置66→67的NEW完整行探针，应得到71，源/授权归档同时绑定；未配置/脚本/持续/错误tuple/源SHA/无授权/旧client/冷却政策未定一律拒绝；最后一件耗尽、双击幂等、原子失败不扣量、缺归档、旧v1/v2混账、装备动态实例不碰撞、技能mana流水一致均覆盖。这是设计时的验收目标；实际执行状态见下节，不能据此把未测目标算作通过。


## 262 候选实际实现与验证边界

- 完整480×30原行审计仍为3项通用parser可读取、477项缺机制。这是解析能力，不是授权清单，更不是全部物品系统已实现。审计JSON保留全部原格，后续新增能力不得删掉不理解的原字段。
- 默认配置 disabled，唯一 NEW 授权条目1/0/422。完整原表和行SHA固定，独立policy文件SHA作为授权版本，descriptor包括机制签名、原来源/行、百分比、固定实际105/110上限。所有执行器按effect分派，无422专用执行分支。显式拒绝与旧42/45定义目录同身份的额外动态授权，避免两套同键descriptor歧义；旧实例4..7继续由自己的定义处理。
- 新供给为每角色终身1次、1件，非PK、无override，原SourceGrade只作为metadata；原冷却18的单位/生效域没有原函数证据，本 NEW 策略不实现原冷却，靠终身额度封闭。不声称原版等价。源stack999、等级3、effectID199、交易/丢弃原格只是来源记录，不能推导发放999、角色门槛、原药效分派或新增买卖权限。
- 名称“观音莲”与原图字段来自完整原行：小图 \image\item\usable\drug1a1.spr，大图 \image\item\usable\drug1a0.spr。本批UI暂复用现有HP药图标，显示明确标注 NEW 资源适配，不称已取回观音莲原素材。
- cap3 可以显式处于 legacy 阶段，owner0/1/2、epoch0、无新grant；首次成功grant原子进入owner3、configured阶段、epoch=grant修订，并冻结旧JSON摘要。配置关停、耗尽、重连或冷启不会降级或补发。之后旧4..7和新药统一写v3，旧1/2列表与摘要不变。
- 新药动态身份由inventory.NextInstanceId与现有装备分配器联合证明，按ledger归属而不是ID>=10推断类型。保留旧1..3、4..7、8/9，动态历史并集从10连续，已耗尽药仍保留占号。装备ledger自己的最后grant+1不因药穿插被重写。Wire采用显式0x6d000000|character有限域，输入字符ID/数量/slot/owner/creator/类型/序列全部验证。
- 客户端先验证原102 wire，直到可信state/grant后才绑定动态实例；v3才允许最多5药位，但无grant、假身份、装备占位仍拒绝。V1/V2忽略为空的新字段不会改变原字节；同一opcode按显式协商版本解释，旧cap2账户有owner3会在账号/ticket变更前拒绝。
- 原百分比数学仍复用既有multiply/divide/clamp实现；本轮只证明新配置传播及实际运行一致性，没有取得原GS机器码函数体，不将历史源码注释冒充独立原版数学证明。

### 当前已完成的候选验证

- Shared与完整Host接线编译0W0E；真实Networking源码测试编译0W0E。
- 完整原行67%传播与错误脚本、持续、多效果、比例不符、非法GBK、policy/hash/路径/额度负测及独立原行raw-byte SHA核对共26检查通过；原输入不变。严格GBK decode→encode整字节不一致则拒绝NEW源，确保descriptor行摘要对应原字节。扫描23,940个有效GBK双字节未找到非规范别名，未声称有别名专属负测覆盖。
- 真TCP66%流程86检查通过：StageUse→native Registry85→真实客户端→receipt→实际Host及独立进程冷读；旧v2 use未88时并发grant被拒且live/disk不变，grant先提交后的延迟旧view use被拒；cap2五栈、cap3无grant/假第五栈/装备槽冲突拒绝；持有新药和耗尽后disabled两次冷登录选人完整装备视图均通过。
- 实际装备10→药11→耗尽→装备12通过，同一库存并集保留8/9，药11不被重用。新grant精确重放不补发，改hash重放、旧owner伪造、原行摘要/百分比伪造、孤立Next、重复use均拒绝。
- 67%完整原行配置TCP重复87检查通过，旧v2真实TCP71检查、旧v1定义229检查和8组历史ledger通过。实际未修改261 Host DLL接受原v1且拒绝owner3；新旧request/receipt/owner/whole四项V1序列化SHA逐字一致。完整Godot Client0W0E。失败日志保留（首轮第五药位旧上限4、测试Guid字段名、旧负测把新支持版本3误当非法、独立旧reader初次缺原资源/本地Lua路径），修复或补齐测试环境后全新执行，未沿用旧PASS。
- 成功grant后的迟到原88因无有效permit被拒，真实TCP验证未扣物、未恢复HP/MP、live/disk不变，再读native Registry仍不变。Busy时同requestId保留拒绝缓存，不自动重试；旧use完成后用户刷新并以新requestId重新操作可成功。


### 可重复命令与隐私约束

命令相对云端工作目录，DOTNET_ROOT=config257-cloud/tools/dotnet8，HOME/DOTNET_CLI_HOME/XDG_*为本lane可写隔离目录，LD_LIBRARY_PATH=config257-cloud/tools/native-lua55。所有测试输入为既有授权合成fixture；不使用真实玩家存档，不打包fixture、账号盐/密码、票据或token。

- dotnet build worktree/server-business/Online/Jianxia2.BusinessHost.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false
- dotnet build worktree/client/Jianxia2.Client.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:NuGetAudit=false --source <已验证官方Godot4.6.3 Tools/nupkgs>；NUGET_PACKAGES指向既有官方缓存。仅单槽运行。
- dotnet build worktree/tests/ConfiguredMedicineV3Pure/ConfiguredMedicineV3Pure.csproj -m:1 --disable-build-servers -p:BuildProjectReferences=false -p:UseSharedCompilation=false；执行该项目DLL，无参数。源变只写隔离输出资源。
- dotnet build worktree/tests/ConfiguredMedicineV3Tcp/ConfiguredMedicineV3Tcp.csproj -m:1 --disable-build-servers -p:BuildProjectReferences=false -p:UseSharedCompilation=false；执行DLL参数为worktree绝对路径、原maps_s.pak、授权合成fixture目录、全新private-output、可选百分比67。66和67必须不同fresh-output，测试资源index在finally恢复。
- RootMedicineV2Tcp同样BuildProjectReferences=false，执行参数同上但无percent，NEW61/62探针保留。
- RootMedicineDefinitionIntegration同样小构建，执行参数仅合成fixture/business-world.json。必须设置官方重建Lua库目录。
- RootMedicineLegacyReader以LegacyHostOutput指向未修改261 integration Host bin/Debug/net8.0构建，原输出12个资源目录复制到独立reader输出；只读原v1和private-v3保存。它的实际原Host程序集并非重新编译伪造。当前RootMedicineV2Tcp --v1-wire对同一原v1执行，四条WIRE输出与old261 reader逐行diff。

本lane仅交付源、审计数据、显式小hooks、无凭据日志/manifest。配置默认关闭；本批未Git提交、未推送、未接触Windows或运行原GS。

最终交叉复核修正：allocator hook重放发现候选有一条重复previousInstance赋值，已去重并对精确hook组合源重新编译；原失败diff保留供审阅。严格GBK guard只作用新v3可信catalog，旧1/2解释和摘要未变。

最终guard及精确hooks源重新验证：Host 31.63秒0W0E；26 source checks、66% TCP86、67% TCP87、V2 TCP71、V1定义229/历史8组均从最终DLL新跑。启动测试曾误用项目名DLL（实际AssemblyName为Jianxia2.BusinessHost.Tests），该命令未运行测试且exit1日志保留，修正执行路径后以fresh-output重跑。

独立review发现当前客户端冷包的药品槽碰撞：动态药先于普通药时原逻辑可接受，服务端持久校验原已拒绝，未证明刷物漏洞。已加Shared全药slot唯一、冷包双顺序拒绝、Sync精确双表示归并且不以Distinct掩盖重复。此修正后的新编译/TCP验证单独记录。用户最新要求开发阶段不考虑旧档兼容，因此不再扩展旧档迁移或新增旧版本回归；此前证据只作为已完成历史记录保留。

### 当前槽位缺陷修正最终验收

- Shared/Host 2:07.69、完整Godot Client 1:38.18均0W0E；26源码检查、66%当前TCP89、67%当前TCP90通过。新增State全药槽唯一与动态药在前/在后两个冷包拒绝测试，正常持有/耗尽冷登录仍通过。
- ConfiguredMedicineV3ClientDll仅直接引用最终实际Host/Shared/Godot Client DLL，不链接替代客户端源。独立反射复现两种碰撞包顺序均拒绝，正常两顺序均接受；实际加载DLL哈希=最终候选、PE/PDB身份一致、Shared及Client修正源码checksum一致。
- DLL探针执行：dotnet build tests/ConfiguredMedicineV3ClientDll/ConfiguredMedicineV3ClientDll.csproj（只程序集引用，无ProjectReference），再执行其Jianxia2.BusinessHost.Tests.dll，参数为worktree绝对路径与Accounts已清空的纯合成测试state。资源复制来自当前Host编译输出，绝不包装测试存档。测试构造当前库存后验证槽正确性，不做历史保存兼容验收。
- 修后测试曾新增using导致Packet类型歧义，已加明确alias，仅测试源修正；失败编译日志保留。最终交付35文件+3精确hook清单。旧兼容专属日志保留为已完成历史证据，未因本次槽修复继续投入旧兼容工作。
