# 普通六任务：来源取消字段与放弃功能的区别

main基线：b40e2c87871573553ad2340f415fc12a3b67d7a2。本项只追踪1204–1209的来源字段→解析模型→动作→UI，不实现放弃、扣费、重接或退款。

## 当前字段链

ordinary-guide1206-1209-source-deployment.v2.json中六个sourceJson的原字符串SHA-256均与sourceSha256匹配。六者都是questCancelCost=10、questCancelCostID=0、isCantCancel=false，repeatType/repeatMax均为0。

这些是仓库保留来源配置，不是本轮独立验证的原版取消算法。10的计价单位、ID0的解释、实际调用者及条件覆盖仍未知，不能猜成金币/经验或必然扣10。isCantCancel=false不能单独证明当前场景可无条件放弃。

Deployment只把取消字段列入45字段形状清单；QuestDefinition没有CancelCost/CancelCostID，未将其投影成费用或放弃命令。repeatType/repeatMax非零则明确拒绝，不是无限可重复。这是元数据保留但该模型未接入取消语义，不是原始数据丢失，也不是已允许玩家免费放弃的漏洞。

## 三类取消

- 真正放弃已接受任务，需要权威状态转移、费用、前置/奖励/重接规则与持久回执。当前ActionKind只有Accept/Talk/Submit，Phase只有Active/Ready/Completed；重复Accept已有任务会被拒绝，没有Abandoned状态或放弃交易。
- CancelGeneric/CancelContact只撤销临时能力、Guide proof和pending contact，不删除已接任务、不扣取消费、不撤销奖励。
- 视图Dismiss或取消确认是操作寿命。其他optional提交视图在pending时可能退休连接，也不代表已落盘奖励回滚。

当前普通journal原giveUpBtn明确重绑定为“刷新记录”，tooltip声明“NEW只读刷新；不是原放弃任务，不接取/提交/发奖”。这不是新UI缺陷，不应重复补提示或把该按钮接成未经验证的放弃功能。

## 已有工作与分支查重

已读docs/TaskJournal/README.md：另一GS任务日志早已声明不虚构放弃成本，Abandon/recommend控件隐藏。本项新增的是当前普通六任务非零来源字段与runtime断点，不将旧限制冒充新发现。

本轮ls-remote得到322个heads，排除两条隔离FEATURE分支；其余320个Git对象均可读。整个server-business/GenericQuestCore/core按tree去重：60个head无该目录，260个head归为7种tree。逐种检查成本/abandon关键词及QuestDefinition，命中仅为Deployment字段形状清单，没有该模型的取消成本或放弃实现。

普通journal view的7种已发布blob也都明确使用只读刷新。结论限定这些路径和命名：其他任务系统、命名不同的字段、未发布工作及稍后提交不在范围内，不能说全项目没有任何取消实现。完整head SHA、core tree、代表提交及命中行号在本目录，隔离分支内容未读取。

## 给任务路的后续依据

1. 先找原版真正放弃入口与服务端处理，确认cost ID0/cost10的含义及条件覆盖，不按名字猜费用。
2. 确定已接/已完成任务的可放弃性、依赖任务与奖励处理、重接和提交未知规则；作为新状态转移，不复用CancelContact。
3. 如进入同root，任务变化与费用应单次CAS提交、绑定实例/owner并记录回执；保持刷新、接触取消和窗口关闭无任务副作用。
4. 规则明确前维持“当前未提供放弃任务”，不清零字段、免费代替或直接删除QuestState来制造可重接。

这些是后续清单，不是本轮已实现玩法。

## 验证

运行 python3 docs/ordinary-quest-abandonment-gap-20261108/verify.py /path/to/repository。39项静态检查包含7文件摘要、六行sourceJson身份、字段/模型/操作/UI条件及7种core/7种view的分支证据；result.json重复一致。未运行Host/Client/Godot/原GS/Lua，未重跑旧报告测试。复用现有树，仅新增小文本，未新建大树或删除成果。
