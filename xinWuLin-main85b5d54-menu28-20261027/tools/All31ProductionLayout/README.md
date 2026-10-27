# All31 生产布局核验（独立稀疏树，不是主仓库更新）

## 精确生产 csproj delta

基线：`guide1203-main-integration-20261026/overlay/server-business/Online/Jianxia2.BusinessHost.csproj`，SHA `78db56d4cfe5f7fa3359e794d62867c305aee8d403ef9d73f64f5bdb52f96dee`，原 27 个 ProjectReference 全部原序保留，其他字节不变。追加三个引用，27 → 30：

```xml
<ItemGroup>
  <ProjectReference Include="../All31MonsterRegistry/src/All31Registry.csproj" />
  <ProjectReference Include="../All31Combat/core/All31Combat.csproj" />
  <ProjectReference Include="../All31CombatAggregate/store/All31CombatAggregate.csproj" />
</ItemGroup>
```

可复用补丁：`host-project.patch`；完整候选：`overlay/server-business/Online/Jianxia2.BusinessHost.csproj`。三引用显式列出，尽管 store 已传递引用 core/registry；MSBuild 按项目去重，不会复制类型。不要替换或删除旧 CombatQuestAggregate/CombatQuestAggregate1203/WorldCombatCore 引用。

组件目标严格取各冻结 manifest 的 recommendedProductionRoot/targetPath：
- `server-business/All31MonsterRegistry/src/All31Registry.csproj` → All31MonsterRegistry.dll
- `server-business/All31Combat/core/All31Combat.csproj` → All31Combat.dll
- `server-business/All31CombatAggregate/store/All31CombatAggregate.csproj` → All31CombatAggregate.dll
- store 同时依赖已有 `server-business/Quest1201/storage/QuestStore.csproj`，后者依赖同组件 model 与 durability；不能只交付三个 DLL 后漏掉这些运行依赖。

Shared 文件位于 `shared/New_ConfiguredAll31CombatProtocol.cs` 与更新的 `shared/New_ConfiguredWorldContract.cs`。63028/63029/63030 分别 Attack/HealthPage/AttackResult；63025–27 保留。采用默认 Compile glob 的生产 Shared 自动包含；若最终组装使用显式 Compile，则两文件只能各加入一次。Host 中新增/替换文件以冻结 Host manifest 的 13 个 files 为准，不能从 build 目录扫取。

## 验证边界

`stage.py` 仅按 manifest 校验并物理复制；三个新组件和旧 1201/1202/1203 组件形成完整稀疏生产布局。`check.py` 通过实际 MSBuild 求值递归获取项目引用，要求所有组件引用存在且留在本 layout 内，不使用外部 scratch fallback。单线程构建 probe，实际加载七个旧新程序集共存，最后重验源文件哈希。

原 Host 的 27 个引用按字节保留，但本稀疏布局没有复制整个旧业务/GS/Shared 树，因此**不声称整个 Host 的 30 引用全树已在这里编译**。图验证覆盖新增组件及旧任务/战斗组件闭包；完整 Host 与 Client 的物理构建证据属于独立 integrated-host 包。此任务不启动 listener、engine，不访问 Git，不提交主仓库，不编译完整 Client。

复跑（在 workspace 根，加载现有 dotnet 环境）：

```bash
python new-world-all31-production-layout-check-20261026/stage.py
source cumulative-compile-20261025/env.sh
flock /tmp/new-world-combat-build.lock python new-world-all31-production-layout-check-20261026/check.py
```
