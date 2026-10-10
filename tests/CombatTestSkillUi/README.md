# 战斗技能显示模型：独立恢复检查点

本小批只恢复两个不依赖Godot的生产模型及其纯.NET测试，不接通技能窗口、快捷栏、网络接收器或地图呈现。

## 来源与边界

- `client/Business/CombatTestSkillBook.cs`：SHA256 `c7d36c796d46d12d35399deea2b4757eb9481e021cc8881969d6565756d017c0`。
- `client/Business/CombatTestSkillPageBuffer.cs`：SHA256 `d85636c71b67de20325e6ac8498197a1a459aada671ee77ff888a46fdecf320c`。
- 两模型及本目录原Program/csproj从实际备份取回，四文件逐字保留。历史67项不是本次执行结果；新执行以本批验证记录为准。
- Book提供9个本地槽、24行显示分页、门派/执行支持筛选、等待确认及冷却门。Buffer以48项线分页、owner/generation/session/catalog/learned digest聚合完整学习集，最大4096项。
- 模型接收的是调用方已验证的状态。身份变化会清理绑定/分页，不负责判断来者是否当前会话，也不能自行拒收跨会话晚回复。真实transport必须先核owner、generation、session和请求来源；本批不恢复该transport。
- 新边界项目直接ProjectReference仓库真实`shared/Jianxia2.Shared.csproj`，用生产WireJson与CombatTestState/SkillSnapshot往返。其显式wire→view投影只作测试夹具，不能冒充遗失的生产映射，不能据此认定passive或执行等级规则已经接线。

## 相对路径复现

从仓库根目录，使用.NET 8 SDK；原测试项目不依赖Godot、Lua、GS或任何模拟客户端程序集。共享协议来自本批基准提交`b847be4e6cbb72fa1005329b3f5b856ee4501aa6`。

```sh
dotnet build tests/CombatTestSkillUi/CombatTestSkillUi.csproj -t:Rebuild \
  --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -nodeReuse:false --configfile tests/CombatTestNuGet.Config
dotnet tests/CombatTestSkillUi/bin/Debug/net8.0/CombatTestSkillUi.dll

dotnet build tests/CombatTestSkillUiBoundaries/CombatTestSkillUiBoundaries.csproj -t:Rebuild \
  --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false \
  -nodeReuse:false --configfile tests/CombatTestNuGet.Config
dotnet tests/CombatTestSkillUiBoundaries/bin/Debug/net8.0/CombatTestSkillUiBoundaries.dll \
  --repository-root "$PWD"
```

两项目必须按上述先后在默认Debug/portable PDB、无PathMap配置下构建。边界项目实际读取两份DLL/Portable PDB，核CodeView/PDB身份和两份直接生产源SHA256，并将自身加载模块MVID与磁盘PE交叉；不存在复制模型到测试stub。

原项目须退出0且出现`COMBAT_TEST_SKILL_MODEL_PASS 67`。新边界须退出0且出现`COMBAT_TEST_SKILL_BOUNDARIES_PASS N`，N应与本次PASS行数和验证记录一致。任一步失败均停止并保留输出，不能沿用历史PASS。完整UI、网络身份晚回复过滤、原像素和真实Host仍另需恢复并重新验证。
