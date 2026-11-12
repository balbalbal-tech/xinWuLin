# 装备战斗模式的野叟教学菜单修正

本次只修改 `client/Business/BusinessMain.MobileStarter261.cs` 的菜单回调构建与回调复核。既有装备战斗模式的教学动作只接受 GS35；此前某些已协商的能力组合仍可显示 36/46/39/38/41 教学按钮，点击后必被动作门拒绝。现在这些模式不再提供对应回调，普通模式仍按原能力门提供。GS35 教学、查看属性与其它菜单项保留。

没有修改 `CanUse`、协商、Host/Store 授权、学习 writer、已学账本或协议，也没有新增 GS42 的学习或施放权限。该菜单属于 NEW 有限练习入口，不是原玄苦技能树恢复。

## 实测范围

- 从固定生产/候选源提取 6 段真实代码，包括 `RenderMobileStarter261`、`ShowMobileStarter261` 与 owner-current 检查；Godot 控件、会话事实和动作提交使用明确替身。
- 新编完整 Shared、MobileWorldProtocol、摘录 Checks、独立 verifier 四程序集，5 个编译/身份阶段成功。共 316 个 PDB 源文档与私有 PE 源码资源，另 11 个公开资源；PDB EmbeddedSource 为 0。
- 另一次两阶段窗口运行独立身份验证与 Checks，得到 57 个唯一断言：27 个菜单对照、9 个未就绪/无能力门、21 个旧回调与 owner/装备门反例。终态 `PASS equipment_menu 57`，无重跑。
- 运行证据目录累计 339,968 字节；观测阈值不是内核磁盘配额。

## 证据身份

- 生产源 SHA256：`b016873bf978cbfb92ee5d21e01ff421258cc3afebf7e2ef44998dd92207b86a`。
- 编译结果 SHA256：`817ffbafc0ef2f160998d76d89a808917c1aefdba7d317e7c6eb071c1fedeec0`。
- 运行结果 SHA256：`72095b27983030f400cee08de360f002e1267586cbd92e91642e3fc108c8447e`。
- 断言日志 SHA256：`f66203f8bc6a14e5009006c01cee27c1a9505f489cf17a4e1816162243d6931e`。

## 未覆盖

未运行完整 Client、Godot、Host/Store、真实网络或普通 MSBuild 构建。替身中的教学调用仅记录选择，不提交学习；构造器/认证与合法组合仍以生产源码审查为依据。全能力压力组合与可变装备标志只用于防御性测试，不能证明实际启动模式或运行时切换。关闭页面采用本地退休替身，不是 Close 发包证明。身份验证与 Checks 分进程。测试包装不在本次两文件发布中；本批不包含另行准备的 39 可用性/74 检查切片。
