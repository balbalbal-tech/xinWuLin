# 现代 Lua 玩家行为首片

采用官方 Lua 5.5.1 执行来源固定的派生 `OnDeath` 业务入口，实际改变自有 C# 玩家任务、背包及有序事件，并写入独立 JSON 存档。鱼怪入口仍是派生事件回放，尚无原任务部署绑定证明；李丰收学习、进阶、遗忘及有限传送已接入显式Godot业务界面。原通缉令VIP传送、有限NEW通缉战斗、NEW倒地恢复和显式已知状态下的原普通经验累积已有独立验收；另有NEW手动86→87成长已独立验收；全部职业／等级、完整地图移动、原版有效属性及显示对应仍待补齐，不表示完整项目已完成。

- [产品路线与原文证据](MODERN_LUA_MIGRATION_PLAN.md)
- [完整功能覆盖矩阵](FEATURE_COVERAGE.md)
- [普通账号创角、泉州入场与NEW服务端行走](NORMAL_PLAYER_ADVENTURE.md)
- [NEW手动86→87成长：原经验／潜能与明确自有刷新](PLAYER_GROWTH_VALIDATION.md)
- [NEW倒地恢复：可信安全点、原取消处罚与持久前缀](WANTED_RECOVERY_VALIDATION.md)
- [原通缉令VIP传送：物品、真实到达、运行与验收](WANTED_WARRANT_VALIDATION.md)
- [通缉首组自有战斗：验收、运行与原值替换](WANTED_COMBAT_VALIDATION.md)
- [可选原普通经验累积：显式事实导入、存量上限与升级边界](WANTED_EXPERIENCE_VALIDATION.md)
- [任务奖励首片验收报告](VALIDATION.md)
- [NPC学习闭环、会话边界与验收](NPC_LEARNING_VALIDATION.md)
- [NPC启用/出生/绑定来源链](NPC_LEARNING_PLAN.md)
- [NPC进阶、遗忘与退款闭环](NPC_ECONOMY_VALIDATION.md)
- [NPC三目的地传送与真实成员状态](NPC_TRANSFER_VALIDATION.md)
- [真实认证与角色归属的联机后端](ONLINE_BACKEND.md)
- [已实机验收的Godot业务界面](GODOT_BUSINESS_UI.md)
- [精确来源和派生规则](../../server-business/ModernLua/data/sources.json)

## 已证业务

只有任务149为1时：先设为2，再请求增加GDP `(2,0,304)` 数量1，然后依次发出 `Msg2Player`、`TaskTip` 的“抽取魔兽之精华”。消息保留原GBK字节。显式状态0/2不触发奖励，重复回放不会重复增加物品。

原鱼怪入口和常量文件的Git blob均逐字节核验。派生模块由固定ASCII声明、149局部常量及原文件 `function OnDeath()` 到EOF的原字节构成。原Include图没有加载；无空Include或假成功宿主。

## 构建与验收

验收平台：Linux x64、C99编译器、Python 3.12、.NET SDK 8。当前未验证Windows/macOS桥库构建。无需NuGet新包。Lua源码从官方地址下载，精确检查SHA256后在workspace构建；不安装系统级库。

```bash
curl --fail --location https://www.lua.org/ftp/lua-5.5.1.tar.gz -o /your/workspace/lua-5.5.1.tar.gz
python3 tools/modern_lua_business/verify.py \
  --archive /your/workspace/lua-5.5.1.tar.gz \
  --dotnet /path/to/dotnet \
  --maps /path/to/source-verified/maps_s.pak \
  --output /your/workspace/fresh-lua55-acceptance
```

输出目录必须新建。脚本串行构建并记录日志、来源哈希、C#测试、任务/学习/经济/传送各四个独立进程的真实存档回放及原生ASan/UBSan结果。LeakSanitizer未作为本环境验收项。

单独使用已构建工具：

```bash
export LD_LIBRARY_PATH=/your/workspace/fresh-lua55-acceptance/native
dotnet tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll \
  init server-business/ModernLua/data /your/new/business-save 777 3 1 5
dotnet tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll \
  replay server-business/ModernLua/data /your/new/business-save 777 3
dotnet tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll \
  inspect server-business/ModernLua/data /your/new/business-save
```

`init`最后四参为玩家ID、代次、显式任务149状态、NEW测试背包槽数。它是受控业务回放创建，不是账户认证、角色登录或原任务接取。已有存档禁止重新seed；未知玩家、过时代次和缺失任务状态明确拒绝。含历史`state.json`的目录拒绝使用。

## 桥接与 NEW 策略

- 所有Lua错误、参数检查和压栈均在原生保护调用内；托管回调只交换普通值和长度明确的字节数组。托管异常被捕获为状态，回到C之后才产生Lua错误，不让longjmp穿越托管帧
- 运行时包括Lua核心+lauxlib，以及对话profile所需string/table源码。鱼怪profile仍只注册原五个宿主API；对话profile仅提取format和tinsert，并移除字符串元表对其他函数的访问。基础、IO、OS、package、debug、coroutine等库不开放。文本模块白名单、哈希、内存/指令限额及未知全局错误不是完整不可信代码沙箱的保证
- NEW C#上下文绑定玩家及代次；首片不支持脚本自行切换PlayerIndex、重入、yield或异步挂起。未知原击杀/组队归属未被猜补
- NEW包容量策略：满包返回0且不新增物品；源脚本忽略返回，已设置的任务2及两条消息继续保留。这只验证当前host策略和原控制流组合，不证明原满包规则
- NEW异常策略：托管异常终止当前Lua调用；已发生的任务/物品修改不回滚。运行返回后，无论成功/失败，都尝试持久化可观察前缀。该文件是NEW共享快照：玩家A保存失败留下的内存效果，也会随玩家B后续成功Save一起持久化，不是每玩家独立事务
- 保存采用独占持有、临时文件、Flush(true)、同目录替换。保存失败明确返回Saved=false，内存保留已发生效果；进程重开读取先前成功快照。未声称崩溃期间、目录fsync、断电或跨主机数据库事务保证

Lua版权与MIT全文见[许可](../../server-business/ModernLua/LUA-LICENSE.txt)。该许可不覆盖GS脚本；原项目资源沿用既有用户授权范围。历史默认demo、原存档格式和已发布基础功能均保留。两个平台暂停分支仍保持暂停。

## 泉州原素材渲染检查

[泉州独立原场景检查](QUANZHOU_VISUAL_AUDIT.md)已完成895原文件闭包和真实全景/NPC近景。它不连接服务器、不授权移动，也未证明GS坐标变换；客户端worlddb导出位置仅作展示候选。

## 有限站点场景接入

[站点展示桥](STATION_PRESENTATION.md)复用已认证Business入口，将本人获准的GS李丰收站点显示到原泉州素材；[验收](STATION_PRESENTATION_VALIDATION.md)分开记录引擎取消测试和实际鼠键业务。此NEW映射不改变GS位置，不引入全局坐标变换/自由移动；其它目的地明确退回真实状态界面。

## 普通战斗下一闭环的静态依据

[路线比较与计划](COMBAT_VERTICAL_SLICE_PLAN.md)和[已复核有限算术](COMBAT_ARITHMETIC_EVIDENCE.md)保存7份原来源、UseAR虚表链、攻击取值/命中/因素/概率边界及42个静态推导向量。此片不改任何运行入口；普通最终HP/死亡仍未闭合，不能称新增战斗功能。

## 普通HP结算与死亡动作的有限证据

[本轮来源与停止点](COMBAT_HP_BOUNDARIES.md)核对了Series7、普通防御/暴击/天命顺序、当前HP夹取和命令8到状态5的前缀，同时保留脚本撤销、被动、归属/掉落及目标资格Unknown。52有限字节范围与8原文件已做身份核验；没有新增运行战斗。下一先选择真实非城内目标、角色属性及源玩家模型/动画profile，再决定可验收业务范围；不臆造中心命中或无被动。

## 战斗来源选择与待决范围

[来源选择报告](COMBAT_SOURCE_SELECTION.md)已定位地图108原脚本生成的四根新手木桩、技能ID1及现有玩家四类动画资源。地图名称/木桩名称不证明攻击资格或死亡语义；双方有效属性、实际受击域、生命周期和目标显示绑定仍缺证。用户随后选择了明确NEW训练回放，见[已实现的训练链](TRAINING_REPLAY.md)。原等价目标的属性、合法受击和完整死亡链缺口仍保留。

## 已验证的NEW训练回放

[训练实现与固定测试属性](TRAINING_REPLAY.md)已连接真实账号/本人选角、服务器HP和命中抽样、存盘恢复及原玩家动画。[最终脚本验收](TRAINING_VALIDATION.md)分开记录20组/683后端断言、39模型/20边界断言、旧业务/站点回归与真实服务器→Godot的85断言。HP0仅结束训练，不触发原击杀、任务或掉落；按钮和布局按用户选择不作为本片人工验收。原默认入口、原资源和原业务状态保留。

## 可选NEW通缉世界战斗

[该战斗阶段验收](WANTED_COMBAT_VALIDATION.md)接通原脚本接取、可信宿主到达、真实目标、服务端HP／一次性死亡、原死亡脚本、真实同伴、捕头交还及重登／新宿主读盘。真实TCP通过5场景／97断言；修复后同版Godot实际渲染击败148、headless投降33／过期29、六套客户端回归574断言通过，视频通过Library单独交付。

这是显式Business场景和loopback宿主上的有限能力，默认入口不变，玩家状态仅可信停服导入。首组属性／归属、1500HP验收角色及目标player1011映射均为NEW；旧经验模式只允许低于已知升级门槛，灵石为任务计数，known-nil是明确夹具观察。原NPC模型、GS坐标映射、自由地图移动和原UI仍待证，不能据此宣称原版一致或完整项目完成。

## 可选原普通经验累积

[普通经验验收与运行说明](WANTED_EXPERIENCE_VALIDATION.md)接入固定原100行GBK升级表和有限普通actor EXP规则。经可信停服导入明确selector0、predicate5/6和全局cap后，角色可启用 `source-ordinary-exp-v1`：经验可达到或超过下一等级门槛，存量夹取到2,000,000,000，实际等级保持不变。未导入的角色保留旧模式，不暗迁移或猜测缺失事实。

实际TCP12场景／501、客户端638、历史五种真实Godot模式623、最终exact86真渲染127及两类经验持久化故障直接重启均有分立证据；最终兼容五套1,986断言通过。原 `ModifyExp` 与 `LevelUp` 是独立操作：该经验片不负责手动升级、潜能发放、属性刷新或完整OnLevelUp回调；后续有限 NEW 86→87 成长见 [PLAYER_GROWTH_VALIDATION.md](PLAYER_GROWTH_VALIDATION.md)，完整原生等价仍未核实。99级的第100行仅为经验存量上限，不能据此开放100级或显示虚假升级按钮。

## 可选原通缉令 VIP 传送

[旅行验收与实际运维入口](WANTED_WARRANT_VALIDATION.md)接通真实GDP(2,0,338)→原VIP菜单→原NewWorld坐标+3/+3及Fight1→持久到达→既有目标／HP战斗／源奖励／捕头交还／独立进程重开。task1300／1301仅由可信停服观察提供，未知不默认VIP；UTC Unix signed-int32秒及现场准入均明确NEW。源与ABI79 checks／7289、原生ASan／UBSan6943、客户端901、真实TCP17场景／271、真实Godot四模式180和最终权威79断言有分立证据。

同图与六个保存故障点保留真实前缀和防重放，不伪造到达或补执行源尾段。原战斗95／经验494、业务683／生命周期464兼容及默认服务器构建通过。Godot旅行验收为headless生产控制器，原UI仍缺十项资源；自由行走、碰撞／寻路、GS坐标映射和原NPC模型仍未验收，既有NEW战斗配置不变成原属性事实。
