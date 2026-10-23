# 客户端技能显示配置化，第一小批

实际接线：原菜单继续读 OriginalSkillUiCatalog；原图标通路继续读 CombatTestSkillIconCatalog。两者现在由 SourceSkillPresentationCatalog 从嵌入 JSON 载入，不再逐行生成 C#。

配置：client/assets/config/source-skill-presentation-v1.json。
内容：原 22 流派、395 学习展示条目、743 个 GS 技能到原始客户端图标的既有映射。逐字段保留，没有新增名称猜配。

显示 schema 独立于服务端 2895 条 GS 技能完整原表。`icons[].gsSkillId` 可关联服务端 `skills[].sourceSkillId`。配置包含原提交、原文件 SHA256 和原始资源提交来源；原桥接仍是 NEW 跨版本展示映射，不声称 GS/Unity ID 天生相同。

必须区分：
- 出现在源表，不等于角色已学习。
- 图标有映射，不等于动作、特效、伤害执行已支持。
- 未映射的 ID 继续 TryResolve=false；同名但身份/流派不符仍拒绝，不借用近似技能图标。
- 动作与特效现有有限能力注册表尚未在此小批迁移。不能据此称所有技能已完整配置或可释放。

JSON 被嵌入程序集，改配置需要重新构建客户端，不是热加载。它不接收服务器下发的任意资源路径或脚本。不改变现有已学校验、等级或战斗准入。

改动：2 个 Catalog、1 个新增通用加载器、1 个客户端项目资源项、1 个 JSON。
已做：Python 迁移及静态逐值比对。未做 C# 编译、Godot 或游戏验收，由用户完成实机验收。

旧的独立 QA 若显式链接这两个 Catalog，需同时链接新加载器，并按正式项目的 LogicalName 嵌入 JSON；未打包资源时明确失败，不回退旧硬编码。
