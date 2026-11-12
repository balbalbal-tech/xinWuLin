# NPC1267 独立任务视图：完整类编译记录

本批仅新增 [NewDefault1267View](../../client/UI/NewDefault1267View.cs) 作为未接入 Main 的视图基础类，不开放任务1267启动参数、NPC入口或新的服务端权限。没有改动默认14路线、已发布 Manual、装备或技能接线。

## 源码行为与原版差异

视图从已发布任务 State 读取显示内容、可用操作和待确认状态。原对白经已有 PlainSourceText 去除 NGUI 色码，NpcName / PlayerName 占位符仍明确保留，尚未恢复原客户端的运行时姓名替换。

页面明确提示：NEW四页共用10秒授权窗口，逐页确认不续期；到期需重新点击NPC核验。第4页确认与接取/提交是不同步骤。这个时限、逐页服务器ACK和末尾独立确认是重建规则，不是原版交互原样恢复。本批不改变协议、源文本、能力期限或奖励规则，也不增加自动操作。

这些是源码设计说明，不能据此宣称实际按钮、失焦关闭或排版已经运行验收。

## 本次实际验证

一次 .NET SDK 8.0.428 csc 以 library 模式编译13份完整源：新View、真实已发布State、九份完整UI/资源工具依赖，以及两份编译支持源。引用官方 GodotSharp 4.6.3、当前 Shared 和163份框架引用。没有成员stub、源码抽取或删减，保持 Nullable、checked、全部警告视为错误。csc退出0，警告和错误均0。

独立重解析新 PE/PDB 的13份文档及嵌入源，与完整输入逐字一致。静态API/IL确认真实 Godot.Control 基类、Configure/Refresh/_Notification 的具体方法体及参数；Refresh引用真实 PlainSourceText 与 State 的 IsOpen、Display、AvailableAction、CanAct，Configure订阅两次真实BaseButton.Pressed，_Notification引用关闭委托。这些是指令与引用检查，不是事件或分支执行证明。

产物：NpcDefault1267ViewClosure。DLL SHA256 `6a5283d885ac81f80e3aaf616bd7fa1e34d25bab1eed4170e694295da9e27c0f`；PDB SHA256 `ecf8f3c45616fb2e25d98bf2995013c41d3926ede5720217828f3e42aeda6d9c`；MVID `7c6388f7-3b27-4c71-9191-8d8ee880d3b6`。

## 尚未证明

没有加载或执行新库，没有实例化真实Node、运行Godot生成器/场景/布局/输入事件，也没有运行Host、Store、网络或完整Main/Client。四页是否可在实际10秒内顺畅读完仍未验收。

Main创建视图、admitted22菜单标识、回复刷新及其跨功能互斥仍是独立候选，不在本次提交。旧桥接的62项组件断言不证明这些新接线。后续须分别验证真实菜单点击、关闭/重开、位置或epoch变化、迟回复及未确认写入边界，才能称玩家入口闭合。
