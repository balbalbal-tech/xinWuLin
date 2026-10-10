# 已测试的技能图标映射与单次攻击纯逻辑

这批只增加独立纯逻辑与可运行测试。图标映射测试实际通过 6,730 项；左键技能选择、单次意图与原导航规划测试实际通过 239 项。两个项目分别构建成功，零警告、零错误，并通过 PE/portable-PDB 与手写源码核验。两个检查数属于不同测试范围，不作为完整客户端验收总数。

## 范围与原版差异

- 图标目录是 NEW 的跨版本、仅显示用途映射。362 个唯一同名根技能沿原客户端技能→图标→精灵链取身份，381 个明确关联的派生技能使用对应系列图；派生图必须标作系列图。其余 502 个没有可靠对应，不猜图。此纯包不加载纹理、不显示界面，也不授予技能或执行权限。
- 单次攻击选择优先使用玩家已绑定且与当前武器相容的可执行主动技能；无合适绑定时，从完整已学集合中按技能编号选择可执行且相容的一级技能。原普通攻击槽身份缺失，这个确定性回退是 NEW 规则，不改 HUD 绑定、不取代玩家明确点选的错误武器技能。
- 路径规划使用原 105 导航，目标停距优先 0.35，有限候选 48 个，单次施法本地保守范围 0.45。新规划路径避开目标中心半径 0.10；该数值不是已恢复的原怪物碰撞半径。所有路径段与最终视线须通过原导航，服务端仍掌握实际移动、射程与伤害。
- 意图模型只允许一次发送，并约束角色、会话、地图、目标代次、已接受移动序号及停稳状态；取消、失效与未知结果不自动重发。这些测试使用纯状态输入，不证明 Main 输入接线、服务器接受或实际画面。

## 从仓库根复现

需要 .NET 8 SDK，以及完整仓库中已存在的 Shared、两个业务模型和原导航文件；精确身份见 DEPENDENCIES.json。无需 Godot、Host、账号或存档。

```sh
dotnet build tests/CombatTestSkillIcons/CombatTestSkillIcons.csproj --configfile tests/CombatTestFeedbackNuGet.Config
dotnet run --project tests/CombatTestSkillIcons/CombatTestSkillIcons.csproj --no-build
dotnet build tests/CombatTestClickAttack/CombatTestClickAttack.csproj --configfile tests/CombatTestFeedbackNuGet.Config
dotnet run --project tests/CombatTestClickAttack/CombatTestClickAttack.csproj --no-build -- client/assets/maps/10008_quanzhoufuxi/navigation.json.gz
```

两个 csproj 与全部六个 C# 文件保持实际受测字节。专用配置保持本次实际使用的 112 字节，只把复现命令中的配置路径从 tests/NuGet.Config 改到 tests/CombatTestFeedbackNuGet.Config；没有声称这个新命令路径已重新运行。已有 tests/CombatTestNuGet.Config 是 113 字节，多一处 XML 声明后的换行，二者不是逐字相同。

## 验证边界

同次整合后续完整 Client 构建在未发布的新增 Live QA 中遇到三处 RandomNumberGenerator 名称歧义 CS0104，整轮失败并停止。前面的两个纯项目成功事实独立保留；没有执行 Godot、1280×800 原控件指针、可见武器提示、原图渲染或真实 Host 验收。此提交自身不会让现有 UI 自动获得图标、新布局或左键攻击功能；界面与控制器接线必须在新的完整构建和实际测试后另行交付。完整事实与产物身份见 VERIFICATION.json。
