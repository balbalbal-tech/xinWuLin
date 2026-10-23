# 既有动作后端路由配置化，第三小批

原 VisualAdapter 中 1 个韦陀 ID 分支和 13 个 Zhanmo 家族 ID 列表移到嵌入 JSON。调用处按后端机制分发，不再在分发点追加每技能 ID。

先查通用 SourceSingle 注册表、再查此路由表的顺序不变。路由表只负责选择已存在后端；各后端原有的来源 ID、技能等级、体型、资源、保存回执和机制限制均保持不变。未知后端、重复 ID、非正 ID 显式拒绝。

重要：新增一条路由不等于该技能已获得后端支持。Zhanmo 家族内部仍有专用 profile 与差异化解析器，后续需逐机制迁移时长策略、通道掩码等数据。此批没有把不同动作机制强塞到 SourceSingle，也没有改变罗汉/迦叶/文殊的旧专用通路。

实际改动 4 个生产文件：VisualAdapter、通用路由加载器、路由 JSON、csproj 资源项。JSON 的 14 项顺序/ID/后端与原分支逐值相同；原分发点前后代码逐字不变。

项目文件叠加前两批 SourceSkillPresentation 与 SourceSinglePresentation 资源项，集成须全部保留。

只做 Python 静态比对，未编译、未运行 Godot 或实机验收；由用户自行验收。
