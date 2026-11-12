# 1267：原对白、探索动作与 NEW 阅读预算和奖励边界

固定当前 `xinWuLin@3c9dc685d58a7180b37df7090786d58156acaffc`，原客户端 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。当前包含已发布eb71e02e阅读规则。本项为源码/原行对照，不是原服务端脚本运行或完整玩家验收。[evidence.json](evidence.json)保存9份完整源身份及摘录，另附两份正式上游轮询摘录。原1267任务行来自项目内已归档的sourceJson；不把归档数据称为取得了原服务端执行器。

## 对白和确认不是同一种协议

原QuestLog743–764行的普通任务路径，调用DialogueForm.StartDialogue并把SendAcceptQuest作为完成回调；原DialogueForm58–93行在读到末尾时调用回调。普通StartDialogue的isReplyReq默认false，提前点关闭不会走它的reply-required专用回调分支。这里只覆盖所核普通路径，不推广到所有对话类型。

当前HostSession94–108行则是BeginAccept→四次逐页Acknowledge→Capability→单独ExecuteAccept。页序、原文本身份、当前root和接触必须都成立；末页ACK仍不是接取。显式最后确认是NEW交互选择，不是恢复了原客户端末页行为。BeginAccept还可能Attach空Genesis，因此“未确认接取”不等于“从未写任何存档”。

## 120秒和10秒是临时交互预算，不是原任务期限

原1267行的questTimeMax为0，只是原表字段；没有原执行器解释，不能推出无限阅读或120秒规则。当前ContactWorld明确ReadingMilliseconds=120000、ConfirmationMilliseconds=10000：四页共享绝对阅读期限，中间ACK不续期，最后合法ACK才开启确认窗口。BeginSubmit直接取得10秒确认窗口，不走四页阅读。

客户端从BeginAccept发出时计阅读上界；每个flight仍为10秒。最终Capability须在客户端原120秒截止前收到；确认截止取末ACK flight截止与收到remaining推导值的较早者。故120秒不是每页120秒，10秒也不是保证用户总能拥有完整10秒可见确认时间。网络耗时会缩短本地上界，服务器另行检查真实时限。

同root revision/hash与Near条件仍必须有效：阅读时间延长不冻结世界、不锁住其他业务写入，也不保留跨root变更的旧token。超时、换root、离开接触不能通过重新点旧页续权。界面的剩余数只能称本地上界，不是服务器承诺。

## 原客户端自动探索请求与当前服务端到访证明不同

原QuestLog1024–1032行通过Hero.GetInGuideArea判断Guide目标区域，用于显示条件动作；911–923行在PlayExplorer动作分支向SendPlayExplorer传ObjGUID_NULL（Guide分支），不是直接在客户端发650奖励或把本地任务改Completed。既有FEATURE-GAPS的FG-GUIDE-004已进一步取得[HeroController.Start](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HeroController.cs#L69)→[QuestStorage.CheckQuestTooltipButton](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/QuestStorage.cs#L606-L624)每秒轮询→RunExecuteQuest调用边：AutoQuest.IsAuto()为false且条件符合时可自动发送，不要求用户额外点击。本项与当前的差异不是手动/自动，而是原客户端轮询发363与NEW服务端按已提交位置生成到访证明。这里没有取得原服务端如何验证该请求，也不能由NULL推断不验位置。

当前HostSession119–131行的TryCommittedVisit不等该原探索动作：在attached/rosterReady、同生命身份与当前已提交位置匹配、任务Active等前提下调用服务端Prepare/Confirm到访。CombinedGuide1267VisitValidation核原Guide8目标、位置、权威观察与root事务链，生成Ready/progress1和到访收据，并要求精确的零奖励后状态。

这属于NEW服务端自动到访桥。它实现的是来源目标的有限任务推进，不是原PlayExplorer客户端动作/报文/服务端消费闭环。仅走进区域、Ready状态和领到奖励必须分开记录；到访不直接发经验。

## 650取自原行，确定性唯一结算取自NEW模型

归档原行1267记Exp650、chance=0、isExtra=false，目标Guide8一次，minLv3，无前置任务。当前ReviewedGuide1267Admission明确要求Experience==650；QuestEngine确认交付时要求Ready且不存在此任务奖励收据，再创建NEW-generic-quest-reward哈希收据并置Completed。

本项证明当前是确定性、同任务唯一650结算，不能把chance=0解释成已证原服必给或不给，也不能把NEW收据模型说成原版经济。原chance、取消费用10、背包/票据容量标志等执行语义仍缺原服务端闭包。本项不建议为了“对齐原表”随机化650，或按未证取消费用扣钱。

## 应明确保留的差异清单

- NEW绝对120秒阅读、最多10秒确认与每flight10秒；非原任务计时恢复。
- NEW四页逐页ACK加独立确认；非原普通末页完成回调直接接取路径。
- NEW服务端已提交位置自动到访、Ready零奖励；非原PlayExplorer动作闭环。
- NEW确定性唯一650收据；原chance与经济执行语义未证。
- 首次BeginAccept可写空Genesis；关闭/超时不保证撤销既发请求或服务端持久化。

这些边界应与已发布的有限组件结果并存，而不是把临时规则从文档中删掉。下一代码若改善首屏等待/确认文案，应显示“阅读尚未接取”“等待服务器”“确认窗口为本地上界”；不能新增自动ACK、Execute重试或旧token续期。原对话、原探索、当前Host组件、真实视图、完整Main旅程分别验收。本轮无SDK、Host、Godot、存档、Git写入或新增测试通过数。
