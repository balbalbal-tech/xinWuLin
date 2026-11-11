# Client22纯状态组件，2026-11-11

## 范围

本批在已发布的Host/Shared显式22协议基础上，准备4个不依赖Godot的客户端组件源：

- client/Business/NewTrainingEquipmentClientState.cs
- client/Business/NewTrainingEquipmentAppearanceState.cs
- client/Business/Inventory/NewTrainingInventoryRootReadout.cs
- client/Business/New_Default1267ClientState.cs（新增）

它们归属client/Jianxia2.Client.csproj的默认Compile范围，程序集归属为Jianxia2.Client。没有修改项目、Main、启动选项或Godot控件，也不打开22玩家路线。

独立价值是提供可复用的22协议状态处理：装备请求关联、权威回执验证、同根库存只读投影，以及1267四页确认和写入结果未知保护。当前正式Main仍按既有14路线调用；这些组件不是一个已完成的玩家功能。

## 实际验证的范围

4份生产源逐字节匹配已实际编译/运行的Shared22StateChecks程序集及其PDB文档。它是纯组件测试程序集，不是完整Jianxia2.Client，也不是Godot构建成功证明。

历史tier2运行包含792计数检查以及独立Equipment22身份检查，整套还测试其他组件，不能把总数都算到本批4源。与本批直接相关的检查包括：

- 显式22读、Claim/Equip/Unequip请求和真实Shared codec往返，确认前不修改本地持有数。
- 相同transport下改变agreement、跨14/22/23身份、同revision不同根、错误owner/epoch/revision等拒绝边界。
- 库存与装备必须来自同一角色、连接、map/epoch、world revision、store revision及根哈希；显示不赋予写入能力。
- 关窗保留写请求风险，及时确认只结算而不重开窗口；30秒后的迟到装备回执不解除OutcomeUnknown，不提供外观确认凭据或自动重试。
- 1267 reducer另匹配已运行的194组件检查产物，覆盖来源四页顺序、显式接取/提交、10秒截止、旧请求关联、owner/epoch/root拒绝、关窗与迟到回包等。

这些检查使用合成权威回复和真实协议/状态组件，没有运行Host、Store、socket、游戏或实际库存/外观渲染。没有把纯状态测试称作玩家死亡复活闭环。

## 默认14与明确22

已有Equipment context构造器参数不变，新增agreement默认null；已有state构造器和其他公开方法保持原调用方式。库存Join只新增一个默认null的可选参数。静态检查既有Client源找到的两处旧Join调用均是7参数直接调用，仍能按源代码默认14语义使用；未承诺替换已编译客户端DLL的二进制兼容。

22必须由后续接线提供已经认证的agreement。错误协议或owner不能通过显示状态换取权限，协议23不会被放入22。新1267 reducer也必须由认证Join显式Admit，不能从HUD、历史Read或任意本地字段伪造认证。

## 尚未接入与保留的修复

新22启动选项、lobby Join、真实网络回复接纳、NPC窗口、权威Manual HUD刷新及跨面板交互仍依赖后续Main/Godot批次，完整Client编译曾OOM停止，尚未验收。

本批不修改Manual状态或ViewModel。旧22候选ViewModel会恢复已修正的14 TrainingSchema拼写问题，已排除。保留14修复后的新22 ViewModel与回归测试需要另行编译运行，旧tier2成功不能证明这份新字节。

默认14死亡回复接纳修复是另一批工作。这里的纯状态组件不能保证真实Main在死亡或关窗后把对应回包交给它们。真正未知写入仍不得自动清锁或重发；1267冷重连/死亡/换图后的任务恢复也未由本批完成。
