# GetLearningSkill设置者：有限检索未闭合，不能拼接两个版本的学习链

固定原GS `5988037fa7f800370581c30c23d3b12a37655a9c` 与原客户端 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。结论是**设置者与完整因果链尚未定位**，不是不存在。此次只读源码，未执行原引擎、脚本或编译。完整检索域、字节身份、关键摘录见[evidence.json](evidence.json)。

## GS链条：教师许可与确认执行之间仍缺引擎桥

`faction_head.lua`包含技能树操作脚本，learn_skill在流派条件通过时提示左键图标并调用AllowLearnSkill。`技能树操作.lua`的learnskill(id)按传入id读取等级、费用并生成“确定/yeslearn”“放弃/no”；yeslearn没有参数，而是重新读取GetLearningSkill()，再检查canlearnskill(id)及扣费/学习分支。

已读取8个定向脚本：技能树操作、faction_head、skill_app、skill_process_callback_s、main、globalcallback、c2s_execute_func、武师技能学习。后者为空文件。该完整定向集合只有技能树操作中的GetLearningSkill读取，没有其定义、SetLearningSkill或把确认框传入id写入该原生状态的代码。不能把调用learnskill(id)等同“已证明引擎设置了GetLearningSkill”，也不能把AllowLearnSkill推成设置者。

跨库符号搜索无结果；另官方代码搜索明确返回incomplete_results=true，不能当全库无命中证明。全GS递归树读取未完成，未取得全库扫描覆盖。原服务器二进制存在于仓库目录，但本轮没有读取/反汇编它，也没有原C++设置者证据。

因此仍未知：谁设置/清除待学技能，状态按玩家/会话/对话如何隔离，开第二个确认是否替换它，旧确认回调如何绑定，地图/断线是否清理，以及yeslearn执行是否串行。不能据无参数回调断言存在错学漏洞，也不能据重新检查资格断言绝无旧意图问题。no为空只证明该脚本没有执行操作，不证明原生对话关闭自动清理了待学技能。

## 另一个客户端有明确ID链，但不是上述GS桥

本轮完整读取JinJiePage、SpellLearnInfo、GameSession。JinJiePage1227–1232行把当前选取的spellid传入StudySpell。679–713行的确认回调捕获方法参数id并调用Study(id)；600–615行的Study把studyId写入419，成功回调也捕获同一个studyId。这条源码链可以证明首次学习的ID在该确认/发送/成功回调间传递，不证明服务端把419映射到GS GetLearningSkill或yeslearn。

还存在一项应分开记录的绑定差异：普通升级UprgideSpell先写共享字段mCurId，确认回调调用无参数SpellLevelup；716–724行发送418时读取mCurId，异步成功回调再次读取mCurId。OneKey升级727–735行则捕获参数id。mCurId在该文件有多个赋值入口，故普通升级的两次读取不具有参数捕获那样的结构保证。

**这不是已证竞态或用户可触发漏洞。** 未完成MessageBox输入阻挡、重复确认调度、RPC等待层和窗口生命周期的可达性核验，不能声称用户换选后必定错升；此字段也不是GetLearningSkill设置者。两个原仓库的版本/协议没有闭合，禁止将419/418客户端路径拼成GS教师到yeslearn的完整实现。

## 对当前确认设计的最小指导

保留NEW当前做法：明确的offered skill、不可复用token、owner/view身份、期望版本与匹配回执；确认显示的技能和费用应绑定同一不可变意图，而非确认时重新读取全局选取。不能为了“复刻原版”移除这些约束，或让旧确认自动指向新选择。

下一取证目标应是原生GetLearningSkill绑定/读写者及learnskill调用者，再核对话回调调度与角色生命周期；当前结果不授权猜造设置者。客户端普通升级可另做最小可达性调查，但未闭合前不据此修改NEW学习协议、保存事务或加入回滚/自动重发。新字段、测试与功能均未实现。
