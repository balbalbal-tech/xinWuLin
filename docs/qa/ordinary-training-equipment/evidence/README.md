# NEW 训练装备首片：实际闭环证据

最终 35 源在 d75b524 基线上：新 schema13 独立目录，不迁移旧 schema12。

- 正常 Creator/Selector 与实际 Main 输入 A–D：55/84/73/62 项通过。真实领取一次 1009、水火棍同件装备、重连后卸下、再重连确认 owned=1 且槽空。完整 Store 0–12、42 个只读边界独审通过；Claim6、Equip7、Unequip10，HP100/XP0 不变。
- TCP02 为旧 Host00e6 的独立新角色，178 项、4 次合法装备事务及 2 次移动中 Prepare 真实位置同步；Main 与退休请求六窗使用 Entry 修复后 Hostfa994，不混 binary lineage。
- 原失败全部保留：Host 缺 using、A01 启动父目录缺失、TCP01 错误 QA 假设及纯测试/编译错误。实际已提交 Claim 未重发，后续 TCP 使用独立 fresh 分支。
- PowerShell 仅官方 Linux 语言/AST 单元；headless 不是 renderer 或 Windows 启动验收。无属性/外观/多槽功能，未增加 31 图、XP 或战斗长链。
- 原 rawsave、凭据、角色姓名/私身份、token/nonce/capability 不进入本包。公开字段为计数、源码/结果 SHA 与安全审计摘要。

资源只在逐文件中央 SHA/size 恢复映射与根批准的明确路径上回收，所有失败与独有证据保留。原 85/90 秒、6/4 GiB、复制后8.5GB和运行8GB floor 未降低。
