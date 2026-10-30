# NEW 普通map3/1183自动目标leash归位（实现与限定范围验证完成）

此规则不是原GS AI恢复，只在已启用的普通NEW map3/1183/4058近距策略下作用原source实例。使用已有native路线、速度2/200ms每步≤0.4m、同根ordinary pose消息；不改客户端协议、源分布、伤害、HP、技能、奖励或存档schema/factory identity。

## 状态与优先级

仅本session真实自动获取、从未被该玩家正伤接管的条目，且它是整个反击表最后唯一条目，玩家真实距源home>12m时开始归位。Retire的其它原因（nav失败、死亡、新gen、owner/life变化）不生成返家。手动多怪反击不限制、不重置首延/冷却。

ReturnEligible是额外瞬态资格；自动怪遭实际Committed正伤时置false，不修改其原NextAt/NextChaseAt/Route。返家中任何玩家实际正伤优先取消return，原manual逻辑照常；若打别的怪，原返家怪排一次同owner/gen/alive的Moving=false，复用下个原pose批，计入16条预算。该怪已有manual接管则不覆盖其新motion；无其它活动也能flush单次stop。拒绝/零伤不接管；旧scope绝不向新generation写stop。

返家期间暂停自动获取。到家后从实际终态now重新抑制2秒，再允许既有home6m+live6m+LOS/500ms获取；失败也只一次退役/抑制，不每tick重建。6m获取与12m脱离提供空间滞回，静止在12m外玩家不会自激追返；玩家后来重入是新周期。

## 几何/到达预算

sourcehome不改不snap，home到达容差0.0001m；除纯route终态外，再核actual native resolved坐标到源home≤此容差，防止两层误差相加。路线64 corners/48m、30秒绝对deadline，不续、不补tick；逐拐点不跨墙，也不借原chase1.2m停距冒称到家。最大预算多拐点可能超30秒，fail closed停在最后合法pose，不承诺全部路线必达。路径不可达不会造假home或瞬移。

## 生命周期与持久边界

intent/资格/route/pendingStop只在session；玩家死亡、life/connection/mapepoch/instance、目标generation变化强退，不继承旧计时。持久pose并不能证明原来是自动还是手动，不据此恢复返家。既有Store在Genesis/Resume清空pose partition并回sourcepose，保持原行为；这不是NEW归位成果，不宣称新断线返家。玩家死时客户端原本暂停pose呈现，本slice不承诺死后可见持续返家。

## 当前验证和复现

纯helper10 smoke PASS，独立真实helper+原acquire gate39检查另包；小纯csproj相对引用源，可直接在本结构编译。实际Host小fixture引用本地fullbuild闭包绝对路径（需重定位Reference），三个计划分支other/same/scope均创建可信API独立fresh角色、真实TCP/native地图，不是Main/Creator。其目的是返家A中正伤B的终端stop、同A手动接管不返家、实际换图/重连旧intent退役；自然玩家死亡在唯一自动条目退役后没有敌方伤害源，不能伪造HP来强行称实际覆盖，死亡/gen守卫以纯测试/源审查及既有权威死亡证据分层说明。

唯一Main QA另走合法生产Bootstrap旧02 byteclone、Client74f5原入口，实际零Attack靠近/受击/逃离/归位/idle。不执行原GS/Lua/APK，无Git写入。完整Host173.96s/0W0E；实际other3 9/13.29s、same2 7/17.55s、direct reconnect1 7/12.54s PASS。唯一生产Main152/28.725s零Attack归位通过，Store/UI另包。纯测与不同层审计不冒称更多真实游戏分支。


## 最终实际范围与失败保留

- other3：返家A634中真实击中B100046250，B Damage root28，A同scope terminal stop root29，之后B原反击，A不继续Moving；9 PASS。
- same2：仍在自动交战表时A真实正伤，将ReturnEligible置false，之后leash按旧规则停而不返；7 PASS。未量测所有毫秒级cooldown，但源码未赋值原NextAt/NextChaseAt；不称已退休返家entry还保留旧cooldown，后者重新手动入表本就用原first-delay。
- reconnect1：确实A偏离home返家中直接断线，再同角色重连；原Resume sourcepose复位、无旧intent继续，7 PASS。这证明退休，不把原Resume重置称新归位成功。
- Main：同合法生产02源保存、74f5客户端/358f完整Host，零玩家Attack，634先自动追击/原25伤害→真实ground逃home>12→20步同epoch真实返家，到原home停止；HP100/gen1、玩家75、XP0，末2.213秒无追加，原run/facing/idle与运动输入另有独审。

严格保留失败：other1错误测试DLL文件名未执行，无root；other2真实返家+击B后观察器分页清表索引异常；same1即时对变化pose发Attack被正确runtime_pose拒绝，无接管成功；scope1远处Travel被原portal_contact_required拒绝，未转epoch；return-same1在发送Attack前几何拦截前置不成立，未手动接管。前两个观察器源码分别保存在QA_POSE_PAGE_FAILURE.cs.txt/QA_RUNTIME_POSE_REJECTION.cs.txt，最终观察器整页原子发布且核header连续/总量/owner/mapepoch/instance，不降低任何产品CAS。

**NOT_COVERED：返家途中合法Travel、返家途中击中同一目标、返家途中玩家死亡。** 纯scope/代际守卫及既有生命周期证据不能冒称这三项真实运行。父任务决定按本小批明确范围收尾，不再追加截获尝试；没有return-same2运行。

新Host SHA256 358fc414f370c52812683786204f96cc94133ddc7b5060dfca9a1b110d1d5689；生产源码4以ca3f48047fbf6cac2aa0656cd8c480e8ac780585为基线，已发布Client窄4不变，未带旧独立HP方案。

真实返家期间新generation替换或native阻路也没有新增实际Host/Main分支，相关范围仅纯测试/源码守卫，不冒称实测覆盖。
