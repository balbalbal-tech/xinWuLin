# 原版资源查询：客户端格式不等于当前服务端能力

固定比较 `jian2Code@28a9d045` 与 `xinWuLin@fd565cb5`。六份源码的原字节身份见 [source-pins.json](source-pins.json)。这里只记录独立源码对照，不改生产代码，也不改正在等待处理的 FEATURE-GAPS 总索引。

## 已确认的格式与当前路由

- 原 `Querytype.cs` 分开定义 CostPoint=2、SkillInfo=4、Manufacture=8、Collection=16。原 `LifeSkillDataGroup.QueryLifeSkillCostPointInfo`（178–192行）发送603及mask2，依次读取四个UInt32增加计数和一个UInt64恢复时间字段。它不是当前精力/气力余额，也不能由“值未载入”推成零。
- 当前 `MobileLifeSkillCostPointCodec.cs`（12–36行）已经能编码603/mask2及解码24字节正文；这只能证明格式实现。该文件没有建立服务器可接受该请求的事实。
- 当前 `BusinessServer.MobileBootstrap.cs:561` 将到达该分支的603交给 `HandleMobileLifeSkillInfo`。后者在 `BusinessServer.MobileLifeSkills.cs:18` 调用只接受mask4的 `DecodeLifeSkillInfoRequest`；`MobileLifeSkillProtocol.cs:18` 拒绝其它mask。异常在服务器handler第42行被处理为 `ProtocolInvalid` 关闭连接。
- 因而，在该固定版本与路由下发送mask2不是普通“暂时没有数据”的安全探测。尚未进行实际网络复现；上述结论来自明确的调用、校验和异常处理链。更早的模式门可能先拒绝请求，不能把所有配置都说成必经同一行。

## 不应混为一谈的现状

mask4的服务端适配也不是完整生活技能同步：它核对真实持久actor及owner/revision，只允许确实为空的技能集合；非空映射会明确失败，不能用成功空列表替代。这个受限实现不能作为mask2资源计数生产者。

原607通知与603恢复时间的区别仍见[既有原版通知对照](../original-life-skill-resource-notifications-20261113/README.md)：607的第五个UInt32被丢弃，不等于603的UInt64。原客户端字段、客户端codec与受控测试都不提供当前服务器的权威计数、重置或恢复时序来源。

## 后续接通的必要条件

应先明确同一角色/连接下的服务器能力与真实数据来源，再开放用户查询；未知端点不能靠实际发送不兼容mask探测。默认关闭保护可防止误发，但不等于资源系统实现。后续需分别证明路由接受、完整数据语义、owner与序号隔离、失败处理，再安排用户真实联机验收。不得用MP、第三资源、技能等级或静态配置代替五个原字段。

本次只校验源码字节、行范围与调用关系，未运行原GS、原生界面、网络、Auth/Create/Store或存档链；不把待提交或独立工作者的保护修复计作本报告已发布功能。
