# 第263批r2验收与复跑说明

## 修订与身份

基线commit为`55dc1c216200dc1bd89ddb1be4a3613a1bc26606`。

本次实际构建快照含4303文件，源码清单SHA256为`033a78601be6c803c05e4ace4621c61ccb313d82b6f76baad04e0333ae22f588`，随附`evidence/SOURCE_INVENTORY_R2.json`保留原始字节。完整构建身份原件SHA256为`d48ef4918cc997b710be8268bdddac7f8017f9762ce260b1a2222a2ad75e717a`。Shared、Host、Client串行完整Rebuild均0警告0错误。

核心DLL SHA256：

- Host：`c7a7de8c8a95638ce8f94dafdcf3f7a073bf673a7a688635d2286f0f9342fc94`
- Shared：`0755e4db028f467629331e19bd69352ad85ae75d1c04d35f88e6d52d28afc873`
- Client：`e1f78737524530a85eb8f24ed0b11b5bc288540a449ebf75060108ff7cb2d70c`

DLL/PDB只交付身份元数据，不含实体。报告/日志公开副本会规范化路径，因此公开SHA可能不同于原始SHA；各allowlist同时保留来源SHA和导出SHA。不能用原始日志SHA直接验证已规范化的公开日志。

生产验证后仅添加精确Git属性和公开验收文件，不改变已验证的生产实现字节。4303文件是实际构建快照，不是最终发布变更数量。

## 已执行结果

- 根组合：A92、B92、注册目标744、普通池750、契约65，共1743项。A/B验证配置变化但生产DLL/PDB不变，原生GS3实际伤害50/378，GS107/110分别实扣MP4/5；主Host与独立冷进程均已停止。
- 配置流20组：原261→262真实TCP、外部任务/物品变体、真622成长、任务源1272行审计、来源物品纯组与Host模型、新Root A只读并集60项；九技能original/NEW双部署各含TCP181、contract122、transaction38，双向冷拒各2项；商人实际Godot场景和独立进程内身份观察通过。奖励23/29各50项为新r2执行。
- 正常入口：121项新r2执行全部通过，0失败。实际Program/Business入口与Godot正常场景覆盖参数拒绝、成本配置、默认关闭、授权与未授权会话、1003重新连接和当前新fixture的资源身份。
- Git checkout：20条精确规则重新绑定r2来源配置，读取既有隔离索引向新目录实际checkout，索引和配置未改。`core.autocrlf=true`下旧属性12/20字节保持，新属性20/20字节保持且均`text: unset`。

注意：缺失/损坏成本文件会在监听前拒绝，但正常Host的更早启动步骤可能已创建profile标记。“目录完全不变”只适用于明确记录了该断言的参数早拒案例，不泛化到全部启动失败。

## 保留的失败与修正

r1普通261生产回归曾阻止发布。r2只修正`BusinessServer.cs`、`StarterStoryCatalog.cs`两处生产文件，调整现有能力测试并新增profile隔离测试，然后全套重建重跑。r1源码身份为`fad83c03cfb79e3083a8603d5c10cf08afb05060b165985b7c0fbb180beeab09`，不是本次验收身份。

r1另有过时任务奖励/schema测试预期、普通入口药物预期和可选ptrace启动受限记录。修正只作用于对应测试预期或使用已支持的进程内身份观察；没有放宽生产校验来“通过旧测试”，也没有重试受限追踪。r2报告仅统计实际r2执行，不把这些历史记录伪装成r2执行或r2失败。

## 复跑步骤

先按仓库的.NET/Godot项目依赖说明准备SDK和资源，在新的测试目录执行。不要使用真实账号、真实运行档或旧世界。

1. 在仓库根目录依次构建生产项目：

```sh
dotnet build shared/Jianxia2.Shared.csproj -t:Rebuild -c Debug
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -t:Rebuild -c Debug
dotnet build client/Jianxia2.Client.csproj -t:Rebuild -c Debug
```

本机重新构建的PDB路径、MVID或二进制SHA可能不同，须为新执行生成独立身份manifest。不要改写已交付证据后宣称仍是上述云端二进制；也不要关闭身份检查以强行运行。

2. 按各套件README和项目的相对引用布置独立`final-base`，复制新构建的依赖、来源资源、成本配置与身份manifest。配置流项目在`projects/<项目>/`，以其上两级`final-base`引用生产DLL，并共享同级根目录的`RuntimeBindings.cs`。这些是原样执行源码，不是重新编译生产实现的替代测试。

```sh
dotnet build "$VALIDATION_ROOT/projects/RuntimeSkillConfigurationTcp/RuntimeSkillConfigurationTcp.csproj" -c Debug -p:BuildProjectReferences=false
dotnet build "$VALIDATION_ROOT/projects/MobileOriginal262/MobileOriginal262.csproj" -c Debug -p:BuildProjectReferences=false
```

3. 将新测试产物和身份/资源manifest布置到独立deploy目录，设置测试源声明的`FINAL_SOURCE_ROOT`等环境和对应配置，再运行记录中的实际命令。例如：

```sh
dotnet "$VALIDATION_ROOT/deploy-runtime-tcp-original/Jianxia2.BusinessHost.Tests.dll" "$SOURCE_ROOT" "$PINNED_MAPS" "$PRIVATE_TEST_OUTPUT/runtime-tcp-original"
dotnet "$VALIDATION_ROOT/deploy-task-original/Jianxia2.BusinessHost.Tests.dll" "$SOURCE_ROOT" "$PINNED_MAPS" "$PRIVATE_TEST_OUTPUT/task-original"
dotnet "$VALIDATION_ROOT/deploy-source-item-host/Jianxia2.BusinessHost.Tests.dll" "$PRIVATE_TEST_OUTPUT/source-item-host"
```

完整参数、开始/结束时间和退出码见`tests/Configuration263/ConfigurationFlow/execution/`。其中路径标签不是可直接执行的真实路径，必须显式绑定到本次新目录。原地图资源必须按已有仓库身份准备，不从测试包中猜测或替换。

4. 根组合/注册目标/普通池/契约见`tests/Configuration263/Composed/README.md`，分别使用原样执行的四个小测试项目。例如：

```sh
dotnet build "$COMPOSED_ROOT/RootCurrent/RootCurrent.csproj" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:BuildProjectReferences=false -p:FinalBin="$FINAL_BIN"
dotnet "$COMPOSED_ROOT/composed263-deployment-r2-root-a-r1/Jianxia2.BusinessHost.Tests.dll" "$SOURCE_ROOT" "$PINNED_MAPS" "$PRIVATE_TEST_OUTPUT/root-a"
```

上述`r2-...-r1`是r2中的第一次尝试标签，不代表复用r1产物。每个部署必须包含`RuntimeBindings.cs`要求的独立身份manifest与匹配资源。完整原命令见该套件`evidence/*-command.txt`，保留180秒根路由预算、56ms模拟步长和原生生命周期门，不通过调快时钟减少断言来复跑。

5. NormalEntry保留原执行runner、真实Godot观察器和身份检查器，说明见`docs/releases/263/evidence/normal-entry/README.md`。先准备新私有fixture与完整生产部署，随后按原runner布局运行，不把只有源码的归档称为开箱即用的便携包。其目录重定位本身没有被冒称再次执行。

6. 配置A/B必须共享同一组生产DLL/PDB；各世界全新生成。记录源码、配置、DLL/PDB、实际退出码和断言数，再比较冷进程与重连结果。保留失败和实际重跑，不只保留最后一次成功。

源码Git blob与源码ZIP保留规范字节。若工作区启用了换行转换，验收文件SHA请对Git blob或原ZIP字节核对，不将工作区文本转换误报为来源变更；生产中依赖原始字节的新增配置已有20条精确`-text`规则保护。

## 交付限制

不交付密码、账号名、token、服务启动授权文件、runtime saves、生成的fixture、部署副本、DLL/PDB/EXE、bin/obj/.godot或原始私有路径。`FULL_SOURCE_ADMISSION`是1272行任务源能力审计，不是服务授权文件；`FixturePreparation.cs`是生成器源码，不是生成出的fixture。

这些是云端实际构建与headless/TCP验证，不是GitHub CI通过证明。没有GUI鼠标、导出EXE或完整实机战斗证明；没有历史存档兼容承诺，也不包含第264批MP18或原始任务263装备执行行为。
