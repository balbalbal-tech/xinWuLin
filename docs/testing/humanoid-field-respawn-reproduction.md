# 验证入口与复现输入

## 本地更新后继续旧测试存档

若使用仓库Windows脚本：关闭旧客户端与服务器，执行 `git pull` 后，以原来的Maps、NativeLibrary、端口和测试SaveDirectory参数重启 `scripts/Run-BusinessServer.ps1`，保留 `-Resume -EnableCombatTest`。再用 `scripts/Run-BusinessClient.ps1 -Godot <Godot4.6.3.NET可执行文件> -Port <同一端口>` 启动客户端。两个脚本都会执行相应 `dotnet build`，客户端脚本还执行资源import；不要直接打开上次的旧bin产物。

旧野外角色点击右上角“返回泉州（测试）”，再到泉州(76,0,79)“战斗测试员”选择“前往野外测试区”，即可在成功保存后切换40怪。按钮变灰时先停止移动并等待当前位置和操作保存。当前没有独立“重置怪物”UI按钮。

继续旧五/七怪测试存档应沿用同一目录，无需新建、删盘或编辑marker。脚本默认是ordinary；旧combat-test目录恢复仍必须显式 `-EnableCombatTest`，否则脚本会拒绝模式不匹配。只有打算另开一份独立测试存档时才使用全新绝对路径并省略 `-Resume`。普通玩法存档不能通过改marker转成测试存档。部署名v4不等同于启动marker或整个存储格式版本。

## 工程入口

`tests/HumanoidRespawn/HumanoidRespawn.Tests.csproj`为三个managed组的独立可执行项目，显式传入ProductionRoot，引用真实Host并链接原CombatTestNpc/QaEnvironment。进程参数顺序：生产源码根、全新私有报告目录、lifecycle/atomic/batch、历史五怪存档路径、历史七怪存档路径。每组使用独立目录和进程，原始存档只复制后测试。两个历史输入不随公开包发布。

`tests/HumanoidRespawnTcp/HumanoidRespawn.Tcp.csproj`为实际TCP测试项目，显式传入ProductionRoot。运行参数顺序：生产源码根、原始maps_s.pak、全新私有报告目录。地图包原SHA256为`97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`。项目使用真实Store、BusinessServer、原导航及已构建的business_lua原shim接口；动态库来自官方Lua5.5.1与仓库原三shim源码。

两个测试项目为访问现有internal接缝沿用同一friend程序集名，必须分开输出目录，不能以文件名相同当成同一编译产物。实际复用时同时绑定DLL、portable PDB、精确编译源和所有13个依赖。跨历史生产树编译ProjectReference可能更新旧assets.cache；应在独立构建树完整编译，或在另行验证的测试包装中使用精确二进制引用。不要把BuildProjectReferences=false当成旧工程绝对不写盘的保证。

## 判断成功

managed分别要求43、18、39个有序业务标签、各自terminal、进程自然exit0、完整RESULT以及逐路径/大小/SHA吻合的原存档清单。清单必须拒重复路径；完整relative path的Ordinal排序与Path组件排序不同。TCP要求19个有序标签及total=19、自然exit0、完整RESULT、原始wire与保存证据。成功回包的Accepted/Saved/WasReplay须验证原始payload，不能只看State字段。

受测单组预算为300秒；TCP编译原预算600秒，独立native构建120秒。测试规则只覆盖本文声明的场景。当前发布测试源码与精确顺序合同，不发布包含账号信息的原盘，也不声称仅克隆仓库就已具备历史输入、官方工具链和原地图包。
