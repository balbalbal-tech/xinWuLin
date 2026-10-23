# 通用 SourceSingle 动作显示配置，第二小批

4 个生产文件：新增嵌入 JSON、新增通用读取器、原注册表改为读配置、客户端项目增加资源项。

本批只迁移现有穷途棍法、灭魂印、杨家狂雷枪的 3 个注册条目，各 1 个已定义角色体型。不新增技能执行准入，不将图标映射当成动作映射，不恢复缺失特效。原 JSON 动作资源中的逐字段校验、注册对象身份校验与 TryGet 规则保持不变。

## 数据与能力边界

- 相同 SourceSingle 机制的新条目通过配置定义 GS ID、原客户端 ID、阶段、动作 profile、骨骼完整路径、音效与效果缺口。
- 配置为本地程序集嵌入资源，不接收服务端/脚本下发的任意路径；改配置需重新构建。
- 允许的机制仍为 test-proxy-single-impact；不把群攻、弹道或召唤自动改成单体。
- 此通用播放器尚没有 Ready/Go/Hit/Missile 特效渲染能力，因此拒绝在配置中将这些层标为 Supported。已有 Hit=Unresolved 逐值保留。
- 未配置技能 TryGet=false；未绑定体型 TryGetBody=false。原已学/等级/保存战斗回执准入不变。
- Qiongtu/Miehun/Kuanglei 保留只读兼容访问器供已有探针使用，不是新增条目必须复制的分支。

## 来源

原仓库提交 b761e6f320a68d0e44b9b3f3cc6c5291931d9bec，原 SourceSinglePresentationRegistry.cs blob 16f98c51262f93506a6f66a0473495b4c95699cb。
ModelPath 的原常量值已核对同提交 ZhanmoSourceData.cs（blob ee7348ecbbd4036cb76e91f6d35bdbbc4acf7dfe），不是猜测路径。其余标量、数组及 42/42/41 个骨骼路径从原代码逐值转出。

## 检查与集成

Python 静态检查：3 个 profile 和 3 个 body 满足通用读取器等价约束；原动作数据校验和查找函数体不变。未编译、未运行 Godot、未做游戏验收，由用户完成实机验收。

本批 csproj 基于前一批 skill-client-config-20261023，包含前一批显示配置资源项。集成时须保留前一批资源项并新增 SourceSinglePresentation 资源项，不可用旧项目文件覆盖。

只迁移这 3 个已有通用配置；其余专用播放器/技能分支没有在本批完成迁移。
