# Catalog45：原GS来源、执行能力与兼容参数矩阵

基线：已验证261候选（167文件，待发布），正式main仍260。来源唯一指向GS@5988037，不用worlddb补服务器字段。

原settings/skill/skills.txt原始470245字节，Git blob965d2b04a914b5aa486dfa7ddb920beb4487b56d匹配。26项均按原表LvlSetScript定位到同commit脚本树；20项本地Lua原字节匹配，6项仅具表/树blob证据。17项MP在既有受限Lua读取器中运行验证，3项不是本MP读取器可证明的成本机制，6项尚缺本地原Lua。

|GS|技能|当前消耗|原Lua L1 MP读取|运行来源域|原Lua文件|
|---|---|---|---|---|---|
|2359|屠魔刀法|mp 1|1|seven-blade-v2-generated|script/skill/少林俗家/屠魔刀法.lua|
|2360|无怖刀法|mp 1|1|seven-blade-v2-generated|script/skill/少林俗家/无怖刀法.lua|
|24|斩魔刀法|mp 2|2|seven-blade-v2-generated|script/skill/少林俗家/斩魔刀法.lua|
|27|燃木刀法|mp 5|5|seven-blade-v2-generated|script/skill/少林俗家/燃木刀法.lua|
|25|封魔刀法|mp 3|3|seven-blade-v2-generated|script/skill/少林俗家/封魔棍法.lua|
|28|无常刀法|mp 6|6|seven-blade-v2-generated|script/skill/少林俗家/无常棍法.lua|
|31|达摩武经|mp 14|14|seven-blade-v2-generated|script/skill/少林俗家/达摩武经.lua|
|35|罗汉拳|gas 1|原字节缺口|legacy-gas-specialized-policy|script/skill/少林武僧/罗汉拳.lua|
|36|迦叶腿|gas 1|原字节缺口|legacy-gas-specialized-policy|script/skill/少林武僧/迦叶腿.lua|
|38|韦陀拳|gas 2|原字节缺口|legacy-gas-specialized-policy|script/skill/少林武僧/韦陀拳.lua|
|39|文殊出云腿|gas 2|原字节缺口|legacy-gas-specialized-policy|script/skill/少林武僧/文殊出云腿.lua|
|41|大须弥掌|gas 2|原字节缺口|legacy-gas-specialized-policy|script/skill/少林武僧/大须弥掌.lua|
|46|伏虎气功|mp 8|原字节缺口|legacy-mp-fixed-definition|script/skill/少林禅僧/伏虎气功.lua|
|42|无影脚|gas 3|本MP提取器无结果，不等于原版不支持|legacy-gas-specialized-policy|script/skill/少林武僧/无影脚.lua|
|51|因陀罗雷印破|mp 65|65|legacy-mp-fixed-definition|script/skill/少林禅僧/因陀罗雷印破.lua|
|2458|阳炎刀|mp 1|1|legacy-mp-fixed-definition|script/skill/明教圣战/阳炎刀.lua|
|116|驱蛇棍法|mp 3|3|legacy-mp-fixed-definition|script/skill/丐帮污衣/驱蛇棍法.lua|
|722|杨家破风枪|mp 3|3|legacy-mp-fixed-definition|script/skill/杨门枪骑/杨家破风枪.lua|
|2374|梅花|mp 1|1|legacy-mp-fixed-definition|script/skill/少林武僧/梅花.lua|
|1056|烈炀斩|aggregated_qi 1|本MP提取器无结果，不等于原版不支持|aggregated-qi-specialized-policy|script/skill/明教圣战/烈炀斩.lua|
|2336|穷途棍法|mp 1|1|legacy-mp-fixed-definition|script/skill/丐帮污衣/穷途棍法.lua|
|2376|金刚怒目|aggregated_qi 2|本MP提取器无结果，不等于原版不支持|aggregated-qi-specialized-policy|script/skill/少林武僧/金刚怒目.lua|
|2337|棍扫六合|mp 1|1|legacy-mp-fixed-definition|script/skill/丐帮污衣/棍扫六合.lua|
|107|霸王拳|mp 4|4|legacy-mp-fixed-definition|script/skill/丐帮净衣/霸王拳.lua|
|2367|明镜非台|mp 10|10|legacy-mp-fixed-definition|script/skill/少林禅僧/明镜非台.lua|
|110|六合拳法|mp 5|5|legacy-mp-fixed-definition|script/skill/丐帮净衣/六合拳法.lua|

## 仍属人工/兼容层的内容

- 只有原七刀的现行v2成本已由原Lua生成并直接供Host/扣费；当前其余成本即使已核对原Lua，也仍是冻结legacy或专门聚气规则，不能称已配置化。
- 26项显示ID、客户端100x武器类别、NEW毫秒时机、冷却策略/目标限制、协议/receipt/digest身份仍由现有定义/Spec/代码构造。原表WeaponLimit/BurstTime/MissleWaitTime/skill_cast_interval等原值逐项保存在JSON证据中，不把原单位假定为毫秒。
- 罗汉/迦叶/韦陀/文殊/大须弥/伏虎包含按skill/level分支重建的伤害/状态/子技能表，典型文件ActiveSkills/LuohanSource.cs、PlayableSkillRegistry.cs、WeituoSource.cs、WenshuSource.cs、DaxumiSource.cs、FuhuSource.cs。有pin常数不等于本轮已具备原Lua字节。
- BusinessStore.MobileBladeRootCombat.cs与BusinessServer.MobileTumoDemo.cs仍有明确SourceSkillId执行/快照分派；这些多为不同伤害、gas、子段机制，不应以通用MP配置擅自替换。
- 霸王/六合现有普通MP执行可复用，但shared/MobileBawangRootContract.cs、MobileLiuheRootContract.cs中的完整ID检查同时控制快照捕获、冷读、客户端/观察者校验。新增成本ID必须通过可信域注册表映射到原执行族，否则会重演见证丢失。

## 原始字节缺口

35/36/38/39/41/46的原表路径与blob已定位，但当前完整基线没有对应Lua本地字节。通过已连接GitHub工具读取伏虎blob da4b945f8b1d3cbef087310e492ed12add2dcbd7实际返回UnicodeDecodeError（GBK非UTF8），不是访问权限拒绝，也不是原仓库不存在。本轮普通两拳原字节齐全，不受影响。

## 不支持范围的准确含义

42/1056/2376的原Lua已逐字匹配，但普通MP专用读取器没有cost_mana_point结果；需分别核对gas/聚气成本类别与现有恢复策略，不标记为原版不支持。原表中的107子技能236、110子技能239及弹道/时机完整恢复不在本轮，仅沿用已经支持的primary兼容执行。
