# 任务前置条件：来源配置消费（258 候选）

基线为正式 257 提交 93f6c97c5b3b3c3f573acc43bfad0276130c8d6c，tree 8fab6f90fc02d595d6a058a1f010175cb45fcd4f。仅云端实施，未提交或推送。

## 原始来源

继续使用 StarterStoryCatalog 已核验的 first-slice-source-contract.json、manifest 和原文件 Git blob/SHA。源提交 5988037fa7f800370581c30c23d3b12a37655a9c；不改变源契约或增加运行期加载外部配置接口。

- gtask_main 的 Ex_Condition / Finish_Condition 分别控制接取和完成，& 表示全部成立。
- gtask_head.lua 1197：Lv 比较重生次数×100＋等级。本切片未建模重生，仅允许空重生参数。
- 1210：Tv mode 1 是相等；本切片只允许已建模任务变量3359和mode1。
- 1237：ExTask 在当前任务上下文检查 taskId−1 的完成位。
- 1283：CheckPlayerRoute mode1 要求未入门派。
- 1477：Equip 按槽位检查 genre/detail/particular。本切片仍只支持原装备槽2、0/0/10015，并保留比原描述符更严格的现有物品来源、身份与属性校验。

原始 Lua 五个函数保持字节解码后正文不改，以 mock native APIs 做11项语义对照。这不是原GS执行，也不是全Lua任务系统恢复。

## 当前入口

服务 AcceptCode/FinishCode 消费编译后的只读条件列表。当前 MobileStarter261Host 通过 _starterStory 调用同一服务，不另复制一套硬编码前置规则。Mobile仍只准入261、奖励10EXP；262和263仅已有共享服务测试路径，不据此宣称Mobile已开放。

保留NPC接触、选角/owner、修订号、完成/重复接取、空任务槽、背包空间、存档校验、whole commit与发布次序。条件成功不授予独立事务权限。无成长、协议或任务准入扩展。

## 有界配置语法

10个字符串单元；参数是索引2..7，8..9为非执行注释。条件ID为正Int32，定义最多256行；引用为唯一正整数ID的&串，最多32项/512字符。接取非空；完成空串为真。接取仅支持Lv/Tv/CheckPlayerRoute/ExTask；完成仅支持现有Equip。未知类型、未支持参数、重复或缺失引用、错误JSON类型均拒绝。

Lv参数允许1..100的最低等级；Tv3359相等阈值0..Int32.MaxValue。这是读取已支持事实的条件，不增加等级或任务状态能力。隔离fixture通过最低等级2拒绝当前等级1，证明不是按条件ID复制固定结果；生产仍保留原阈值1。

## 验证边界

新条件测试、原257动作44项、旧StarterStory108项回归独立运行。Mobile真实连接测试另列状态，不将共享服务通过当作Mobile全链路通过。无用户存档或凭据进入备份。

### 本轮实际结果

- 条件新测46、257动作44、原剧情108全部通过，build/run exit0。
- 原始函数隔离Lua语义11项通过。
- Mobile真实TCP入口30项通过：真实注册创建、原移动到野叟，隔离配置最低等级2拒绝且全部任务变量/EXP保持，恢复原条件完成261且仍10EXP，客户端拒绝重复提交，同配置实际Host冷启动确认完成位/计数/奖励持久保存。
- Mobile测试与上述Host均0警告0错误。Mobile运行使用Library恢复的原maps_s.pak（SHA256 97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585），正式西图导航及projection，不构造原包。
- Mobile允许独立bookkeeping修订号随心跳递增，负测只断言任务/EXP无副作用，不把正常修订变化误报成任务写入。

所需测试参数：StarterStoryConditions、StarterStoryConfiguration、StarterStory分别接收 repository-root / report-json；MobileStarterConditions接收 source-root / maps_s.pak / fresh-output / growth-root / experience-root / starter-root。Lua对照脚本接收 source-root / native-library / report-json。仅Mobile fresh-output包含测试随机账户存档，严禁纳入源码保全或发布。
