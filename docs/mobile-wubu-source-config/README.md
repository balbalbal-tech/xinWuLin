# 无怖2360/2364原配置只读入口

本批仅读取原GS两段L1等级配置，复用现TumoSourceConfig的私有有界Lua5.5桥。新增 `ReadWubu` 精确白名单2360/2364；原 `Read` 仍只准2359/2363/2362。旧记录类型名沿用以避免复制第二套读取框架，返回记录的SkillId始终真实。没有Host、玩家、地图或伤害执行入口。

## 原源与边界

- GS2360根：cost_mana_point=1，子概率30/系数20，damage_life_monster A..E320。
- GS2364子：成本表空，返回null保持未提供；damage_life_monster A..E400只作为原字符串，未执行子技能。
- 原mobile11027等级Lua对应A..E2227/2783，与GS版本不同；本模块不混入这些值。
- GS原表skill_cast_interval=72与mobile spellCDTime=10000属于不同来源/字段。本模块不转换单位、不产生冷却或阶段。
- 原两Lua原bytes不改，仅Include解析指向已固定原skillfunctions.lua。Lua5.5执行是明确NEW配置读取适配；不宣称恢复旧Lua对象/cache或原游戏执行器。
- 六原类别逐条读取并观察原-1结束；每类别最多3次、每条<=319B、2MiB私有VM/100000指令上限。没有伤害、状态、RNG、spawn或FX回调。
- 保服务端规则文件的精确来源校验；这不是可替换客户端外观图的摘要闸。

当前mobile可用技能不因本模块增加。后续无怖动作演示须等Tumo联合先收口，再复用有界技能选择与真戒刀MP1；本批不会生成命中特效或声称造成伤害。

## 本次有限验证

`tests/MobileWubuSourceConfig` 链接真实生产reader与既有LuaVm，8个聚合检查覆盖两原配置、两域/L1隔离、原规则/Include身份、已有Tumo三输出、VM隔离与只读输出。没有新native构建。2026-10-18 在独立 tiny 根 `integration/mobile-wubu-source-config-inputs` 实际 MSBuild 求值锁定 3 个 Compile、6 个原 Lua 和 1 个项目文件，共 10 个输入；无 ProjectReference。首编自然 exit 0，0 警告/0 错误，耗时 2.43 秒；同一产物执行 8 个聚合检查，全部自然 exit 0。

实际读回 GS2360 的 MP1 与原320字符串、GS2364 的原400字符串及空成本 null，同时复核旧 Tumo 三脚本输出。生产源码、fixture、两原脚本均零修；7 候选叶、10 实际输入及既有 native 在运行后逐 SHA 再核不变。该结果只覆盖隔离配置读取，不是施法、伤害、子技能或命中特效执行，也没有 Host/TCP/Godot/GUI 验收。

证据见本批 `FINAL_VALIDATION_RECEIPT.json`，以及 `validation/{evaluation-first.json,PRE_BUILD_INPUTS.json,build-first.log,run-first.log,POST_RUN_INPUTS.json}` 和各自然 `.exit`。SDK 窗口结束后已立即归还；结果文档由整合者唯一应用。
