# 学习重开、NPC换对象与地图退休：三个不同的恢复边界

固定 `xinWuLin@686444d947ae7a9864a64b6328fc9718ea262658`。本项继续学习关页比较，保留前篇冻结内容不动。新取3份官方完整源，复核前篇原GS helper与当前lesson/client；[逐行证据](evidence.json)保留字节身份。只有静态源码推导，没有新增运行结果或生产修改。

## 原版能证实什么

原 `gs@5988037fa7f800370581c30c23d3b12a37655a9c` 的技能树操作70–137行明确：每次生成确认框会重新读取技能等级/费用；yeslearn重新取GetLearningSkill并检查条件；no为空。该文件没有提供对象创建身份、选取变化、换地图后重新绑定技能意图的实现。因而不能把当前view token或map scope称为原协议复刻，也不能断言原版允许跨NPC继续学习。原引擎对话调度与学习目标设置/清理者仍缺证。

## 一、同会话重开：保留正在进行的请求

前篇已证：Close学习页清Main选择和view，而不清client pending。请求未完成就重开，State可能被共享pending门拒绝；后来的Learn回执不会补回Main的OpenAfterState标志。完成后再次明确重开才走新State→新lesson→Open。

补证 `BusinessMain.MobileCombat.cs` 50–54行：平时自动只读查询仅在CombatPractice.State为Unknown时触发。Loading或Error不属于这条查询条件。因此不能声称主循环会自动修复上述早重开失败。保留原拒绝和显式重开，不要为改善显示清pending或重复Learn。

## 二、NPC对象变化：不是更换数值GUID就能沿用旧确认

`BusinessMain.MobileNpcInput.cs` 11–17、49–52行把选择保存为owner/scope/entry/creation，正常NPC输入要求没有ModalOpen。学习页打开期间，“再点另一个NPC”不能按普通NPC输入路径直接换课；该门不是对所有程序化入口的概括。

学习页的owner检查还要求当前scope、scope.Current(entry)、creation引用、death引用、存活、停稳/移动写入完成、距离≤2。旧view回调再核本轮token与selection。由此分开三种场景：

- 正常点击另一个NPC：先处理模态页，而非静默改成新教师。
- NPC同GUID重建或死亡身份变化：不能以GUID相同复用旧entry/creation/death；Process关闭旧页，旧学习回调也失效。
- 关页后重新选同一个仍有效NPC：是新view/selection，仍受前一请求pending门约束；不是前一请求被取消。

这里没有发现需要放宽现有身份门的代码缺口。当前NEW教学仍固定legacy野叟24849，不能用模拟另一个教师对象证明原玄苦恢复。地图或NPC退休不等于既发学习写入没有发生；实际提交结果仍须正式回执或新状态读取确认。

## 三、地图退休：明确清请求关联，再以新状态恢复技能事实

`MobileBootstrapClient.cs` 1085–1100行：合法43离图先调用RetireCombatPractice，再进入AwaitingLoad。694–702行：每次已验证44都调用RetireMapScope，包括相同实例/位置，随后建立新的world owner并进入Loading。1228–1242行显示该退休还清scope、movement和地图呈现、增加ScopeEpoch。

`MobileBootstrapClient.CombatPractice.cs` 的RetireCombatPractice会移除当前combat pending的通用关联/截止项，清lesson和技能相关暂态，把状态设为Unknown。不要把这称为“向服务端撤销Learn”；这是本地关联退休，不是持久化回滚。

`BusinessMain.MobileCombat.cs` 17–20、26–54行要求当前InMap owner、连接和HeroReady；不可用时ResetMobileCombat关闭学习页，owner/hero变化也重置。新入场满足这些条件后，Unknown触发只读State；该路径没有自动Open或Learn。旧Learn回执不能仅凭原请求ID复活新的教学页；正式接收还须通过当前能力和关联门。本文没有运行跨序网络，不声称所有乱序包都静默忽略。

因此地图切换后的恢复目标应是“新地图读回权威已学事实”，不是“把旧教师确认窗重新打开”。重新接触教师才能开始新的教学确认。普通关页的pending保留与地图退休的pending清理是刻意不同的生命周期，不应统一成一个CloseAndReset实现。

## 下一步代码与验收建议

优先实现明确状态说明或可观测状态，而非新学习权限：

1. 区分“同会话学习请求待回”“本次查询未发出”“地图已退休，等待新状态”。只在正式client能证明待回opcode为Learn时显示第一项，不能靠Loading猜测。
2. 页面不自动重开；已有Learn不自动重发。新地图Unknown状态查询成功只恢复已学事实，不恢复旧token或接触资格。
3. 为下一轮测试分别准备：pending早重开；关闭后换NPC；同GUID对象重建；合法43→44及同实例44；新入场State恢复。检查旧按钮失效、旧pending移除与新请求ID独立、没有自动Open/Learn、没有本地虚构授技。均为待执行场景。
4. 若未来增加“等待完成后刷新”按钮，只做显式只读查询，复核当前owner与未退休页面。需要独立实现与测试，不能由本文件直接推定可安全自动化。

保持原版对话引擎缺证、完整Main/Host/存档/真实UI尚未联测等边界。57菜单断言与NPC1267的阅读期限不覆盖本项；不改变旧失败或合并其他协议的计时规则。
