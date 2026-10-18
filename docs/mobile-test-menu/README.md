# 新版移动测试：两个固定入口

平时使用根目录这一对文件即可：

- `Start-MobileTest-Server.bat`
- `Start-MobileTest-Client.bat`

先打开 Server，选定一项并等待 `listening 127.0.0.1:9001`。再打开 Client，选择同一项。菜单展示具体功能、真实 helper 的固定能力数量及各自存档位置。旧入口继续保留，不需手工拼参数。

## 当前菜单

快速定位：综合测试选 **12**；双人同步选 **14–16**；两图移动选 **19**；女装备/双女互看选 **20/21**；屠魔＋无怖动作演示选 **22**；专项测试见 **1–11、13、17–18**。控制台新增同样的短分组标题，仅改变展示，不重排原编号、不改变选择映射。首次无记录仍回车选 **8 / JiayeTiming**。


1. Field：基础野外、双药、移动和追击。固定15能力。
2. Weituo：Field 加韦陀。固定16能力。
3. IronSpear：Weituo 加铁枪领取。固定17能力。
4. Daxumi：IronSpear 加大须弥。固定18能力；不含竹木弓领取。NEW 规则是韦陀正常结束后，由服务器开启4秒一次大须弥窗口。原232限制脚本尚未还原。
5. WeaponSupply：IronSpear 加当前唯一已发布补给项竹木弓。固定18能力；不含大须弥，并非完整技能组合。

6. FuhuTiming：WeaponSupply 加明确的伏虎父能力与伏虎193阶段时序。固定20能力；包括韦陀、铁枪、竹木弓，不含大须弥或文殊。独立 save。

7. LuohanTiming：FuhuTiming 加罗汉原阶段时序。固定21能力；包括韦陀、铁枪、竹木弓、伏虎和罗汉阶段时序，不含大须弥、文殊或迦叶。独立 save。

8. JiayeTiming：LuohanTiming 显式追加迦叶父能力Second与JiayeTiming。固定23能力；包含罗汉/迦叶/伏虎原阶段、韦陀、铁枪和竹木弓，不含大须弥或文殊。独立save，首次无记录时推荐本项。

9. WeaponInstance：LuohanTiming 显式追加武器实例能力，固定22能力。新领铁枪与竹木弓保存原 seed/time 与重建攻击对；不包含迦叶，也不会给旧外观物品补值，当前战斗伤害仍不增加。独立 save，保留第8项首次推荐。

10. SourceLoop：精确复用第8项 JiayeTiming helper 的能力，仅服务端追加 `--mobile-source-loop true` 调度开关。独立新save，不含武器实例、大须弥、文殊或普通攻击；客户端无新cap。首次推荐仍第8项。源门控初值18，.NET时钟/CPU观察为NEW适配，技能伤害适配保持。详见 `docs/mobile-source-loop-preset/README.md`。

11. BasicAttack：独立1级男1011空手普攻测试，固定5项 ManualLevelUp/Starter261/Practice/Density/BasicAttack。前三项为现有通道父能力，无需完成任务261、升级或学习35。图8无赖先单击选中，再次点击当前同一目标提交一次请求。无自动连击、武器实战、SourceLoop；详见 `docs/mobile-basic-attack-preset/README.md`。

12. CombinedCombat：综合战斗测试，以第8项真实23cap追加Daxumi、WeaponInstance、BasicAttack，合计26。同一新档可测图8既有29目标、双药、罗汉/迦叶/伏虎阶段、韦陀/大须弥、枪弓补给实例及空手普攻；持武器需先卸下才Basic，技能仍需实际学习。不含EquipmentCombat、SourceLoop、文殊或复活。详见 `docs/mobile-combined-combat-preset/README.md`。

能力数量来自实际 helper。功能描述以其具体开关为准，不能按数字推断包含某技能。前五个旧预设均没有自动加入伏虎193时序；第6项是另外验证的独立 profile。第7项精确追加罗汉时序，第8项再显式增加迦叶及其时序，旧七项功能不变。详见 `docs/mobile-fuhu-timing-preset/README.md` 、`docs/mobile-luohan-timing-preset/README.md` 与 `docs/mobile-jiaye-timing-preset/README.md`。

## 存档与选择记录

每项仍使用既有独立 save：

- `runtime/saves-mobile-field-combat-20261017-v1`
- `runtime/saves-mobile-weituo-combat-20261017-v1`
- `runtime/saves-mobile-iron-spear-combat-20261017-v1`
- `runtime/saves-mobile-daxumi-combat-20261017-v1`
- `runtime/saves-mobile-weapon-supply-combat-20261017-v1`
- `runtime/saves-mobile-fuhu-timing-combat-20261017-v1`
- `runtime/saves-mobile-luohan-timing-combat-20261017-v1`
- `runtime/saves-mobile-jiaye-timing-combat-20261017-v1`
- `runtime/saves-mobile-weapon-instance-combat-20261017-v1`
- `runtime/saves-mobile-source-loop-jiaye-combat-20261017-v1`
- `runtime/saves-mobile-basic-attack-unarmed-20261017-v1`
- `runtime/saves-mobile-combined-combat-20261017-v1`

菜单不迁移、不合并存档。原 launcher/helper 仍负责固定参数、保存目录以及 Maps、NativeLibrary、Godot 三项资源路径配置；菜单只传 Target 和一个精确 preset switch。

服务端选择后，只向项目 `runtime/mobile-test-launcher-selection.json` 写入 `Version=1` 和精确已知枚举 `ServerPreset`。客户端不会改这个记录。双方下次菜单默认显示上次服务器明确选项，回车才采用；可输入编号选择其他项，Q 退出。记录只表示上次选择，无法证明服务器已启动或当前正在运行哪个实例。请务必让两端选同一项。

未知枚举、非 JSON 对象、错误字段/类型会明确停止，不把内容当作命令、路径或能力参数执行。不修改旧配置 JSON 或保存文件。

## 实测范围

基于正式 main `73189ed15bb664888acc322d670b3edda1be5b84`，其中 WeaponSupply 已由 `96422779` 发布。新增5文件，原 helper、launcher、BAT、JSON 和 save 都无代码改动。

PowerShell 实际生产函数及原 helper：50 项自然退出0，覆盖5预设两端同 save/同开关、15/16/17/18/18实数、41与竹木弓分开、严格枚举/JSON、原函数实际分派、服务端记录与客户端不覆盖、旧 JSON 不变。分派使用无游戏 launcher double，没有启动 SDK 或游戏；未声称 Windows BAT 双击或游戏画面已验。第一次检查仅误将 SwitchParameter 的 JSON `{IsPresent:true}` 当成裸 bool，修正测试判断后第二次通过，生产菜单字节未改。

后续伏虎独立预设批：菜单已扩为六项，更新后的实际生产函数/helper53检查自然退出0，另有实际启动参数准备31检查自然退出0。仍只使用这两个稳定 BAT；前五项功能/save未改。

后续罗汉独立预设批：菜单已扩为七项，实际生产函数/helper57检查与启动参数准备35检查均自然退出0，七项实际能力数为15/16/17/18/18/20/21。新项只继承第6项后追加罗汉时序，原六项save/开关不变，仍使用这两个稳定BAT。

后续迦叶独立预设批：菜单扩为八项，实际菜单/helper61检查与参数准备41检查均首次自然退出0。实际能力数15/16/17/18/18/20/21/23；第8项是第7项加Second与JiayeTiming两个明确开关，原七项save和能力不变。仍复用这两个稳定BAT。

后续武器实例独立批：第9项以原第7项加WeaponInstance形成22能力，保第8项JiayeTiming和首次推荐，原前八项save与helper字节不变。最终合并树实际菜单/helper65检查与实例参数准备38检查均自然退出0；既有严格枚举、数量、真实分派检查同步覆盖第9项。未启动游戏或验证Windows双击。

后续SourceLoop独立预设批：第10项直接复用已验证第8项helper，保持23个真实客户端能力，仅服务器追加source-loop调度flag。实际参数准备48检查与菜单/helper70检查均首次自然退出0；旧九项helper、两BAT和首次推荐保持，新save独立，未运行SDK或游戏。

后续BasicAttack独立预设批：第11项固定5个已验证L1链能力，原十项能力/save/helper及两个稳定BAT不变。实际参数准备49检查与菜单/helper75检查均首次自然退出0。无需完成261或学习35；本项只有图8三只有限练习目标，未开启野外29目标组合或自动连击。

综合测试独立批：第12项实际26cap，PowerShell参数准备96与菜单/helper80检查均首次自然退出0，旧11项helper、两BAT与默认Jiaye推荐保留。同一配置有限真实TCP首次73检查自然退出0，实际26协商、29对象、枪拒Basic→卸下ready、双向single-pending、38开窗→41消费通过；Basic本次源结果为miss，收到授权零伤176，未声称正伤。首编仅测试诊断nullable修复后第二编0警告0错误。验证不覆盖26cap全矩阵，未做GUI或Windows双击验收。


## EquipmentCombat (13)

NEW explicit five-base-10, zero-correction fresh-save test. Only GS35/177/178 use source magic Attack. New spear/bow physical Attack changes, but GS35 damage does not gain from physical-only pairs. The paired profile has20 exact capabilities; other lessons and BasicAttack are excluded. See `docs/mobile-equipment-combat/README.md`. Previous12 definitions and JiayeTiming default are unchanged. On the final merged tree, actual PowerShell preparation40 and menu/helper84 checks exited0. The separate EquipmentCombat controlled-clock TCP chain passed126 after one test-only HP-clock correction; Host/Networking and Godot C# builds passed0 warnings/errors. Windows double-click and rendered visuals were not exercised.


## 第14项：双人罗汉技能同步（本地已验：实际参数60与菜单97）

RemoteCombat使用独立新存档与六个明确父能力。需要两个不同账号/角色；现有两人、每端一位已知远端容量保持。首客户端选构建，成功进入游戏后第二客户端选复用；缺少构建/导入产物则停止并提示先开首客户端。施法者的一键人物准备在此只到261→2级→35；观察者可保持1级不准备。本项未开启药品与枪弓补给，补给入口不会显示。旧13项和首次JiayeTiming默认不变。详细步骤与实测边界见 ../mobile-remote-combat-preset/README.md。


## 第15项：双人迦叶同步（第14项的36扩展，独立存档）

需要同时测试35与36的双人同步时选择15；只测原35继续选择14。第15施法者必须实际学35再学36，观察者无需学习；首/第二客户端沿同一构建/复用选择和缺失产物检查。仍为两个不同账号/角色、每端一位已知远端，没有扩容量。旧编号、旧14六能力和首次JiayeTiming默认保留。参数结果与后端验证边界见 ../mobile-remote-jiaye-preset/README.md。

第15项本地实际轻检查：新参数71、菜单/helper106自然0；兼容性复核后新71、旧14参数60、菜单106再次自然0。前序Remote36有限双客户端TCP84、consumer59及C#编译0/0独立记录；本入口未增加TCP或GUI矩阵。


## 第16项：双人三技能同步（35/36/46，当前推荐）

要测试当前三技能双人同步请选择16：含35/36/46，不含其他技能同步。它是第15项的46扩展，保留原14/15及首次JiayeTiming默认。施法者实际学三技，观察者无需学；仍两个不同账号/角色，每端仅一位远端。首客户端成功构建后第二复用，缺产物明确停止。独立新存档，无药品/枪弓补给；伏虎仍需MP至少8。能力、准备与验证边界见 ../mobile-remote-fuhu-preset/README.md。

第16项本地轻检查：新预设82、旧第15项71、菜单114首轮自然0。此批没有追加SDK/TCP/GUI。


## 第17项：罗汉自身施法结束包验证（单客户端专项）

选择17 / LuohanStop，只验证施法者自身GS35的原197结束包。服务端与一个客户端选同一项即可，无需第二客户端。完成261、用所得经验升2级、实际学习35后，到图8现有三目标施放罗汉拳；本项固定6能力，无Remote或其他技能能力。原0/166/300ms表现与NEW400/900ms伤害时序保持。独立新存档 `runtime/saves-mobile-luohan-stop-20261017-v1`；旧16项helper、存档、两BAT与第14–16项构建/复用逻辑保持不变。详情见 `../mobile-luohan-stop-preset/README.md`。

本入口批只做PowerShell实际生产函数与参数准备检查；未启动SDK、Host、native或游戏，也未做Windows BAT双击/GUI验收。Host真实TCP与客户端consumer/Godot结果属于各自独立验证，不作为本入口批的新验收结果。

实际轻PowerShell结果：新预设参数准备及旧16项精确基线对照230项、菜单/helper/实际分派131项，均自然退出0。首次pwsh进程在加载脚本前因默认缓存目录只读而退出134；保留原日志后，仅将HOME/XDG缓存配置到可写的独立目录，脚本首次实际执行即通过，未作生产或测试源码修复。


## 第18项：三技能自身结束包验证（35/36/46）

第17项的36/46扩展。服务端和一个客户端选择18 / PracticeStop，明确准备261→2级→实际学习35/36/46后，到图8现有三目标施法；伏虎仍需MP≥8。仅自身197，不包含远端同步或其他技能。12项精确父依赖、独立新存档及验证边界见 ../mobile-practice-stop-preset/README.md。原17保持35专项、首次JiayeTiming默认不变。

Actual finite PowerShell first results: new preparation and old17 exact argument/save/channel equivalence 101; menu/helper/dispatch136. Both natural exit0; no production/fixture repairs. Inputs include the original Python/.NET preflight changes, whose bytes remain identical. No SDK, Host, native or rendered GUI run in this entry batch.


## 第19项：双人两图多拐点移动

服务端与两个客户端均选择19 / MultiCornerCrossMap，使用两个不同账号/角色；两个客户端默认都启用新路径，不需要旧cap观察者参数。首客户端选择构建，成功进入游戏后第二客户端选择复用；仍使用根目录原两BAT及原构建锁。此项是最多两人、泉州25与泉州府西8的移动专项，另建 `runtime/saves-mobile-multicorner-crossmap-menu-20261018-v1`；不会迁移旧档。无需完成261或学习技能，原六件外观装备仍随正常新角色生成，无战斗、药品或新武器领取能力。旧18项与首次JiayeTiming推荐保持。

实际地面点击复用现导航规划，完整路线发送一次原47；原门户保持真实idle/空FIFO准入，原49与末端位置差异不变。详见 `../mobile-multicorner-preset/README.md`。本入口只做有限PowerShell参数/菜单检查；Windows双击、完整画面与网络实链不在本入口批新增验证范围。

第19项首轮实际PowerShell参数/旧18项对照89、菜单/helper/分派146、既有路径资格/JSON27均自然退出0；生产和fixture无运行修改。没有新增SDK、Host、TCP或GUI执行。


## 第20项：单人女角色三武器（琴/笛/灵枝）

双击原 `Start-MobileTest-Server.bat`，选择20；服务端监听后双击原 `Start-MobileTest-Client.bat`，也选20。创建真实女性角色后，在泉州25接近野叟2米内，通过三项菜单分别领取玉韵琴、短笛和白羽各一次，再在背包中装卸查看原模型与站走跑。此项已包含女基础展示/移动，因此不再增加一个重复的女基础菜单项。

入口只传既有 `-FemaleEquipmentMap25`，复用已验证的独立 `new-mobile-female-equipment-map25-v1` profile 与 `runtime/saves-mobile-female-equipment-map25-v1`。新档标记和旧档拒绝规则不变，不迁移、不合并男档或女基础档。已直接使用该开关创建的相同女装备档可正常重开；不是为菜单另造新存档协议。显示的两个能力是实际协商的 FemaleProfile/FemaleEquipment 元数据，不是再组合两条启动开关。

这是单人、泉州25、一次补给与外观移动专项。没有攻击技能、跨图或多人入口，也不能使用“第二客户端复用”。原19项、首次JiayeTiming默认、两个BAT及Repeated底层启动器保持原样。新项只是让既有已验功能可从两个双击菜单进入。只进行轻PowerShell的真实菜单/helper/分派检查，分派使用无游戏launcher double；本入口批不重复TCP/SDK，也不宣称Windows双击或完整画面已验。

第20项首次实际轻PowerShell检查159项自然退出0；原19项定义剥离新增行后逐字一致，旧Repeated启动器和两个BAT哈希不变，新项仅分派Target加FemaleEquipmentMap25。服务端选择记录与客户端不覆盖、二客户端复用拒绝、旧JSON不变均沿实际菜单函数检查。所有生产/fixture输入零运行修订，未启动SDK、Host、native或游戏。底层女装备功能的独立TCP72、consumer67和原模型节点55属于前序功能批，不计为本菜单新执行。


## 第21项：双人女角色换装互看（琴/笛/灵枝）

双击原 `Start-MobileTest-Server.bat` 选择21，服务端监听后双击原 `Start-MobileTest-Client.bat`，选择21并选1构建首客户端。构建/导入完成并进入游戏后，再开同一客户端BAT，选择21并选2复用。用两个不同账号，各创建真实女性角色；最多两人、每端一位远端。两个客户端必须连接同一服务端并选择同项。

在泉州25各自接近野叟2米内，领取玉韵琴、短笛和白羽各一次，再从背包装卸；另一端可看到当前角色原模型/挂点和站走跑外观变化。本项只有女角色移动、补给、装卸互看，没有攻击/技能或跨图。无需261、升级或学习技能。

入口复用已验证的 `-FemaleEquipmentTwoPlayerMap25` 分支和 `new-mobile-two-female-equipment-map25-v1`，存档为 `runtime/saves-mobile-two-female-equipment-map25-v1`。它是独立fresh-only双女档，不迁移或合并第20项单女档；直接通过同一双女开关创建的档可重开。只复用现有三项资源路径。两个协商字段仍是 FemaleProfile/FemaleEquipment，没有新增能力。旧20项、首次JiayeTiming默认、原两个BAT及底层Repeated分支保持。

本菜单批只做有限PowerShell实际函数/helper/分派检查，分派目标为不启动游戏的测试替身。前序功能已分别实际TCP50、consumer34、Godot编译和原Body2/Qin adapter节点11通过；本入口不重复网络链或SDK，不宣称Windows双击/完整画面验收。

第21项首轮实际PowerShell菜单/helper/分派检查169项自然退出0。旧20项定义剥离新行后逐字一致，Repeated启动器与两个BAT哈希不变；新项仅传Target与FemaleEquipmentTwoPlayerMap25，第二客户端另加原SkipClientBuild。缺首构建停止、服务器禁止复用、旧单女继续禁止复用、选择记录/旧JSON保持均通过。此批没有运行SDK、Host、TCP或游戏。


## 第22项：屠魔＋无怖刀法动作与耗蓝演示v2（NEW单人）

本入口与共享刀法v2同一可启动发布边界交付。实际联合树菜单轻量检查已通过；只有对应整批已推送的版本才能使用。

使用同一对根目录BAT，服务端选 **22 / BladeActionDemo**，等待listening后客户端也选22。只开一个客户端，没有第二端复用选项。原首次无记录回车仍为8 / JiayeTiming；1–21编号、默认及存档不变。

- 新建本演示男角色，**先按I装备本档真实戒刀**。戒刀最初在背包；旧外观戒刀没有演示资格。
- 沿现有门户进入泉州府西8，选中服务器当前已知的真实无赖28732。空目标、自身或旧图目标不能触发。
- **K明确选择屠魔刀法1038或无怖刀法11027**，关闭K后点击原快捷1或按1提交所选动作。初始没有默认选项；改选只改变下一次提交，不更换服务器已接受的在途动作。
- 两项都只显示原动作与声音，按服务器配置实际耗蓝（已恢复值1），**不造成伤害**。不执行无怖子技能、不学习正常六技、不必做261/升级，不自动装备、补蓝、重试或攻击。
- 屠魔是原GS2359/mobile1038/icon30039；无怖是GS2360/mobile11027/icon10024；不是斩魔11036。

菜单只分派 `Target` 与 **-BladeActionDemo**。固定新档 `runtime/saves-mobile-blade-action-demo-20261018-v2`，marker `new-mobile-blade-action-demo-25-8-v2`。旧屠魔v1档保持原样，须对应原版本读取，本版不迁移、不重标、不复制也不自动重发旧档道具。旧菜单选择记录精确为TumoDemo时只提示重新选择22并视为未选，不覆盖该记录、不静默选新模式；明确选新服务端22后才按现有菜单机制记本次选择。两端继续复用已配Maps、NativeLibrary、Godot路径。

保留106的成功构建记录与共享锁规则。双人14–16/19/21的第二端规则不因本单人入口改变。菜单helper两个可选能力为MultiCornerPath与BladeActionDemo，其既有呈现、重复移动、native时钟、普通生物及EquipmentCrossMap父形状由启动器固定。门户idle/空FIFO与原47路线规则不改。

历史105的v1入口实际菜单180/0及原日志保留为当时结果，不能充当本v2验收。本次完整v2联合树首次实际PowerShell菜单/helper/分派183项自然退出0，原1–21定义剥离第22项后逐字一致；Repeated精确对照已受测v2后像，两BAT仍原字节。旧TumoDemo选择记录只提示并视为未选且不写回，显式22准确分派新flag，新档/单人/无伤害说明均检查通过。分派使用无游戏launcher替身，没有新增SDK、TCP或Windows画面测试。

本次输入锁为40项保守脚本/BAT/四文件基线清单，执行前后SHA全同，不把它称作最小动态执行闭包。日志 `integration/validation/mobile-blade-action-preset-first.log` 与 `.exit`、`mobile-blade-action-preset/FINAL_VALIDATION_RECEIPT.json` 保留。此菜单证据与live的Host/TCP68、consumer71、actor32、UI23及Godot0/0各自分层，最终由整合者与live合成同一107可用提交；本菜单测试不重复运行这些链。
