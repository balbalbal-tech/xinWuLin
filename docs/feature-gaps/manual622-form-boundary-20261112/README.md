# 原622表单与 NEW 升级账本：显示语义和关闭边界

固定对照：原 jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8；当前 xinWuLin@3b2f6b636b1c777647e20998bdfbad60791ee07f。仅定向官方源码和静态 blob 校验，没有原引擎、Godot、Host 或新运行结果。逐文件官方链接/行证据见 evidence.json。

## 原客户端能证明什么

ManuallevelupForm.cs 41–46 从当前 Hero.Level 查询 tblPalyLevelinfo，原两个字段显示 Hero.Exp 和 entry.Exp；16–38响应 HERO_LVUP_SHOW、Refresh_EXP以及两个64位属性变化，仅在对象存在且 activeSelf 时刷新。该表单不定义 Hero.Exp 的服务端经济语义，也未证明所有事件发送者与622结果的因果关系。

49–53按钮方法直接发送 NetPacket.New(622)，没有在本方法写业务载荷，没有确认弹框、RPC成功委托、本地扣经验/加级或待回禁按钮。55–58关闭只调用 SafeClose。这不证明原用户能无限连点、不证明服务端无幂等/限流，也不证明原升级免费、按表扣费或取消退款；实际预制体与全局输入门不在本结论范围。

## 当前是显式 NEW 规则，不是原622经济规则还原

- 原布局和按钮被复用，但 $Manuallevelupcur 明确填 Available，$ManuallevelupNeed 填 NextCost；新增提示说明原“当前经验”在此代表可用余额，另显示 Earned/Spent/Available账本（NewManualLevelView 16–25）。同名槽位不代表相同原版经济语义。
- 表单只有通过核验后的Prompt才具备一次性能力。按钮调用 TryConfirm，先退休capability并设 Pending，再调用sink；重复确认及失效能力被阻断（ViewModel 44–59）。这不是原表单之外又增加一个确认弹框，而是 NEW Open核验→明确按钮Confirm 的两阶段操作。
- 服务端 Open生成10秒能力；Confirm取出并清除pending，校验同owner/root/world，再调用真实store并验证升级一级、累计获得不变、spent增加费用及新收据（ManualLevelSessionOnline 29–36）。LevelTransactions 24–35消费引用身份授权、核时限/余额并追加一条收据；Spent由收据费用累计（11–14）。这些是NEW服务器账本政策，不是原GS推断。
- 客户端只对关联Confirm检查earned不变、spent/available差额、等级+1及新root/receipt；只有fresh且仍可见才提供本次UI收据（ClientState 97–115）。ViewModel.Show每次先清空 ReceiptText，只有显式currentReceipt才能显示“本次服务器已持久化”（30–41）。历史余额、Read或Prompt不能冒充本次升级成功。

## 关页不等于撤销已经发出的升级

View.Close退休UI能力、清页并触发Closed；Control订阅Closed→Cancel（View 33；Client 20、39）。ClientState.Cancel清visualWanted和prompt，但没有删除已发送Confirm请求（56–57）。迟回Confirm仍需完整验证；不可见时只交付State，不提供Snapshot/本次UI收据（97–115），Control.Receive不会因此重开表单。服务端Cancel只退休尚存授权；不回滚已提交收据（Session 29、44；LevelTransactions 28）。30秒Confirm超时被视为未知、保留未决并锁定，不能以关页或超时宣称没扣费（ClientState 117–133）。

## 本轮唯一建议测试：已花费后的原槽位与收据消失

准备合法同owner状态：Earned100、Spent10、Available90、Level2、NextCost20。测试实际 SourcePrefabView 的 $Manuallevelupcur 必须是90，$ManuallevelupNeed 是20，新增账本同时显示100/10/90。不能只检查meta或最初 Earned=Available=100 的画面，否则无法检测把“当前经验”误绑为累计获得。

随后以合法无currentReceipt的只读/重新核验呈现同一余额，确认不存在“本次服务器已持久化”文本，且无能力时不可发Confirm。这里的100/10/90是测试输入，不是原角色数据或新运行结果。若从真实提交后的表单测试开始，先确认当前收据显示，再关闭、读取/重新核验，检查本次成功文案被清除；不要求历史持久收据被删除。

装备worker已确认现冻结夹具准备覆盖提交后100/10/90账本、metadata和receipt，但尚未覆盖提交后原槽位90/20及独立无receipt负对照。这是下一独立fixture扩展建议，不修改正在运行的冻结候选，不把准备断言算作玩家通过。

## 去重与限制

当前正式 FEATURE-GAPS 索引（blob 219f39e8df9b94b3beff7f5bba6ed88392480385）及定向相关目录已检查。既有 guide1267-real-level-entry-20261111 已解释NEW逐级10/20、同根账本和非原GS政策，本次不重写；default-equipment-authority-review-20261110及equipment-feedback-return索引讲装备权威/反馈，不提供622表单槽位和收据清除的本次负对照。此处只补表单显示与异步关闭差异，不泛化整个经验系统、不改变NEW规则。
