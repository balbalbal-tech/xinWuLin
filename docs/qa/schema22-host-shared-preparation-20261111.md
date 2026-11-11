# schema22 Host / Shared 源码准备，2026-11-11

## 范围与交付边界

本批准备5个Host源和3个Shared源：显式schema22身份协商、1267任务会话、同一角色根上的装备与手动升级协议，以及死亡请求的关联拒绝路由。默认路线仍是schema14，未改默认启动脚本，未启用schema23，没有加入客户端Main/UI。

这是一批服务端与协议源码准备，不是已完成的玩家任务功能、可部署Host或完整客户端验收。

## 精确生产文件

Host源归属server-business/Online/Jianxia2.BusinessHost.csproj，程序集Jianxia2.BusinessHost：

- ManualLevelSessionOnline.cs
- New_ConfiguredWorldEntry.cs
- New_ConfiguredWorldHost.cs
- ReviewedGuide1267/NewDefault1267HostSession.cs（新增）
- TrainingEquipment/NewTrainingEquipmentSession.cs

Shared源归属shared/Jianxia2.Shared.csproj，程序集Jianxia2.Shared：

- New_ConfiguredWorldContract.cs
- New_Default1267RootScope.cs（新增）
- New_TrainingEquipmentProtocol.cs

上述8源均由现有默认Compile规则收录，不改变项目、程序集名称或引用。Host主源包括死亡关联拒绝补丁，101,836字节，SHA256为aa3305679b4131f72db82a7eb1ba0e891710f4e0e53585490a7e3c3a5f5e27fa。

## 实际验证

- 8个生产源的字节与真实Shared/Host编译产物的PDB文档逐一一致，PE/PDB身份链接一致；Shared和Host各自编译器exit0。
- 原两个监督窗口仍记录失败，分别因证据区域磁盘停止和旧ref-EXE校验模型不匹配。后续独立静态检查接受原Host产物，未重写失败记录。静态检查包括原Host890个源文档、61个嵌入资源及85个实际项目引用。没有运行Host。
- 同一Shared3源匹配已实际运行的tier2产物：792计数检查加Equipment22身份检查。该套只覆盖Shared及纯Client状态组件，不包括完整Main/UI或Host行为。
- schema14 Equipment协议99组wire向量（22正例、77负例）在旧版与候选版完全一致，覆盖63065/63066请求/回复及真实FrameCodec。旧decoder读取候选字节的694检查通过。此结果不等于所有World、Manual或客户端socket流程已通过。
- 1267纯组件194检查通过，其中RootScope与本批源字节相同；不作为Host、游戏或存档集成证据。
- World JoinRequest/JoinResult/State只新增3个nullable且空值不序列化的属性；移除这3项后与基线完全一致。默认14死亡门的16组布尔组合保持等价。以上两项是静态检查。

以上是对本批精确源字节及其原冻结编译上下文的证明。当前main96fff828已另含两份Store23拾取回执源，原Host编译输入没有包含它们，因此不能声称“当前main＋本批”已完成整体Host构建。

## 兼容与NEW规则

- 不带新选项仍使用原14工厂和原角色目录。22要求显式mode/deployment、独立新目录、真实选角授权，以及schema/profile/manifest/binding精确匹配。旧客户端不会被自动升级到22。
- 现有Equipment默认方法仍严格14；22需显式已接纳agreement。即使Store存在schema23，也不使22协议接纳23。
- 仅已协商schema22的会话在死亡时把1267、Equipment、Manual请求交给各自带RequestId的拒绝处理；默认14的死亡回复行为未在本批修正。源码显示拒绝前不写任务/装备/升级，Manual死亡预处理不提交位置；真实致死竞态和写计数尚未实测。
- 22是NEW测试规则：fresh-only、无旧存档迁移；任务已确认经验与训练装备使用同一权威存档根，手动逐级升级，不据本地任务回复推算HUD余额。不是原版完整任务/养成还原。
- 1267已有历史在冷重连、接受后死亡或换图后仍可能保持ReadOnly；运行中owner重新绑定未完成，普通复活不等于任务可以继续。

## 尚未验收

完整Client/Main/UI编译仍未通过，已有多次OOM停止。新22启动、任务窗口、权威账本HUD刷新，以及Equipment/Manual死后关联回复接纳仍依赖后续Client批次。Host源码单独提交不代表玩家Pending/Unknown或复活闭环已修好。

未执行真实选角Join、Roster ACK、四页任务接取、到达、提交奖励、HUD刷新或死亡复活旅程。真正超时的未知写入仍不得自动清锁或重发。45项Host Content仍缺，完整默认SDK/MSBuild构建与可部署输出也未验收。新客户端和真实Host验收前，不应把22当成可试玩路线。
