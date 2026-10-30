# 普通入口1206配对增量（验证中，尚未发布）

本包以 selection + GoTo + worldmap 已发布版本3c18c8e652360c2d0ac0af3f581741beca24b2cd的最终源码为基线，组合 Generic 单根1206服务端、客户端严格adapter和原TaskForm/对白视图。当前构建/实际Main验证状态单独记录，不将底层TCP或合成回复计作真实UI通过。

## 文档时序

`ordinary-guide1206` foundation文档和`ordinary-guide1206-client` adapter文档记录前一阶段的显式工厂/默认禁用边界，不代表本配对候选的最终普通入口。只有本包与全部依赖原子合入并通过真实Main验证后，普通入口才切到五任务；此前的54/79 TCP不能替代本轮具名目录UI验证。

## 普通入口与新角色

既有 `server.bat` / `client.bat` 不新增替代入口。既有 `Start-ConfiguredWorld.ps1` 的普通具名目录默认版本由 `runtime/characters-ordinary-named-v1` 改为 `runtime/characters-ordinary-guide1206-named-v2`。必须在新目录通过原创建界面创建新的角色。

- 老v1目录及其所有角色、令牌、存档原样保留，**不迁移、不重置、不删除**。
- 显式 `-SaveDirectory` 参数语义不变。不兼容的旧Generic根在profile/marker校验时拒绝，不自动转换。
- Directory管理令牌仍采用既有本地创建流程；Client读取 `Join-Path $SaveDirectory ordinary-character-directory.access-token`，因此新默认v2不会附着旧v1令牌。没有外部账号或权限授予。
- 新marker `NEW-generic-root-guide1206-fresh-v2-20261030` 与五任务source closure一起发布；即使旧角色仅做1204/1205，也不能沿用旧Generic序列化根。

## 任务语义

仅Career2新增1206：实际1205前置完成后，在原publisher13421核验、主动接取、逐页确认7页原对白；最后一页服务端确认后才Active，0XP。实际停止并提交在源地图1 landmark2的权威位置后，服务端单根记录一次0XP访问。原verifier13548可提交650一次。无客户端Visit、无自动接取/ACK/提交、无新XP账本、无Career3/1209扩展。

任务追踪保留的是最近一次服务端Inspect的NPC。GoTo仅走近该NPC后重新读取，不是新增landmark自动导航，不会自动完成或领奖。

## 接线与生命周期

普通Client输入编译完整五任务closure，并将四任务presentation投影交给原1204/1205界面；正常直连与原角色Selector的Join都发送同一完整identity。Host普通入口使用LoadGuide1206；角色根由现成NewOrdinaryCharacterWorldRootFactory创建，没有QA生成任务进度。

新增Guide视图仅在已认证的真实新owner存在后显式启用。预认证空context、同owner rebind均不能清掉未知结果。移动命令、地图、生命、NPC generation、连接/角色切换、Close与失焦沿用原退休机制；Guide未知结果与原Talk/Kill共用阻断闸，不能换窗口绕过。回复先经过Main既有transport-generation dispatcher，再经过Guide source/page/root reducer。
