# 默认两 BAT 的只读背包接通

普通 `server.bat` / `client.bat` 已带 All31Combat、All31SourceMotion、ManualLevel；本次只将该普通入口的 InventoryRead 从默认关闭改成默认开启，不要求新增启动命令。两端仍由相同 QuestArguments 传递既有只读协议。明确指定 InventoryRead false 优先；Field AI 各模式及 GenericTalk/Kill 独立档案不因此切换默认。

不改默认泉州 map25、既有存档路径、token、角色创建、等级/经验或物品内容。不迁移或重置旧档，不授予物品/装备/使用能力。背包只有在真实同 owner/root 分页全部验证后才显示已确认内容；未同步不显示假空包。

已实现的原 HUD 与 Manual 等级/经验不需要额外开关；目标姓名/HP随真实选中及完整同生命健康快照显示。人物 HP 仍只有既有 PlayerHealth 协商才有权威来源，不能因为打开背包而伪造100血。MP、头像以及暂缓的技能配置/施放没有在本次接入。

## 验证边界

当前远端 PS 前像 Git blob：d733824e92da838b5231e9850365bd87eb1f2930。仅插入普通 Manual 默认条件，其他原字节未改；两 BAT 的实际参数与双端共用模式数组已核。环境没有 PowerShell/Windows，布尔条件穷举及源路由检查不是 PowerShell 执行。当前 Options 实际编译及12项参数回归通过（3.600秒，0警告/0错误）；输入13pins复核一致，子进程/双锁全部释放。此轮守卫实际保留616MiB磁盘，比原声明512MiB更严格。

此前真实普通 Main 22 + 持久根63及移动中只读50验证的是相同协议/行为，不应重标为本次 Windows 默认入口实测。C#产品/协议无改动，无需重复整个客户端构建。
