# 日志联系人：显式靠近并交谈

普通已接未完成任务的远处联系人动作复用现有 NPC Approach：选择可通行的交谈邻点，经既有移动、保存到达与接触许可核对后，只打开 NPC 菜单，不自动接取或交付。近处交谈、木桩/狩猎专用入口及未接任务原移动方式保留；任务 283、294、295 不走新增支路。关闭日志前后复核任务选择、角色、连接、世界/移动引用、渲染导航代次；后续移动、关闭或换角色沿现控制器取消边界。不保证路径可达，不宣称原版 AutoPath 全恢复。

最终三源码 `f58e4c50`、`dbdba2e8`、`0f24bb32` 已独立交叉源审，完整 SHA256 列于下方。2026-11-16 08:40:53 UTC 开始的联合已枚举真实 C#/官方 Godot API 类型图 `ad3cc454` 在 81.639 秒完成：csc 0，0 错误、1 条既有 CS0169 警告、12 条 CS9258 信息。1,925 项输入独立重算一致，精确覆盖三源。

该图基于固定 `796a1c72` 加七份候选源码，不是 exact-main 构建。无源生成器、无外围类型替身，不证明 Godot 生成胶合、正式 MSBuild、资产目录源码完整覆盖或原生/联机验收。产物未执行；实际寻路、取消、到达接触及菜单往返仍待集中验收，旧超时不计为通过。

- `client/Business/BusinessMain.TaskJournal.cs`: `f58e4c50dac871b332dff93c47991ce068f7d96a7208f77497a530bf449c2062`
- `client/UI/GameUi.TaskJournal.cs`: `dbdba2e83e9ff835dc56c978d7e5a4a70505bf623e7d4f4b8af14e8be376b2ff`
- `client/Business/TaskJournalModel.cs`: `0f24bb321f9f7073eb37e6fad125cd95535dcfe7c2edfe81f3da956109b8fddb`
