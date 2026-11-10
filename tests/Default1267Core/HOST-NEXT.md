# 下一真实default-owner Host接线最小依赖计划（不执行）

目标不是另建一个18式测试服务，而是在普通目录选角后的真实world owner上显式启用新22候选。保持默认14不变、独立新鲜目录；只为1267做窄接线。

## 顺序
1. **先一致应用13源候选**，核每个base。确认9号RootDeathHistory专项待测与观测/预备攻击仍14专用，不带20/21功能、不改19只读。元数据/46检查只支持源码核心基线。
2. **WorldSave与目录factory新鲜组合**。现有INewCharacterRootSession.WorldSave和NewOrdinaryCharacterDirectory.Gameplay均实际返回NewConfiguredManualLevelWorldSave；NewConfiguredWorldHost:174也直接转该类型，不能只新增一个独立FreshCombatQuestStore就称同owner。给该真实WorldSave添加明确22 opt-in配置/创建打开分支与独立identity/marker，绑定两个deployment；新factory提供独立目录命名空间，不改原NewOrdinaryCharacterWorldRootFactory默认14分支。
3. **真实选角手递与拒旧凭据**。复用NewOrdinaryCharacterLobbyHost:95→ServeSelected、NewOrdinaryCharacterSelectionAuthorization.Consume的同transport/同save/当前directory selection/root hash单次门禁。22必须只接受新鲜22目录factory生成的实际世界根；不能套18的transport/service或输入旧凭据。现有WorldSave.Authorize:144仅专门拒18旧token路线，22接线时必须显式拒普通token绕过选角；不能因22没有分支而继承可用旧token路径。
4. **新wire显式协商，不改旧63061/62**。在已认证同连接加入22 Mode/version/manifest/binding、角色/connection/map epoch确认；未协商的新63075立即拒绝。服务器从实际WorldSave/current Store派生NewDefault1267Negotiation，绝不反序列化客户端声明当成可信协商。顺序request-id、root CAS、页ACK/单用能力、unknown outcome均受同session gate；响应准确带新root/phase/receipt。
5. **同owner contact与到访挂点**。用真实OwnerLease、当前MapJournal、catalog/source binding构建22 contact adapter；callback一律contact.Run，实际world不拿客户端坐标或测试World代替。Host现有State:418在路径结束做普通guide visit，22应在同一实际运动提交/roster已确认后独立检查1267，并保持每次读到最新根；不让Inspect或任意Visit wire推进状态。所有普通任务/打怪/升级/过图根变动废除旧能力。
6. **生命周期先收窄**。当前只支持首次fresh同owner；换图/死亡/换角色/退役立即cancel/dispose、旧回复不能重开。冷开已有任务默认只读或明确拒绝续办，不能静默重置partition；owner重绑需独立审查和实现，不在此包承诺。
7. **最后普通主场景UI**。协商22成功才在既有NPC菜单显示1267接取/提交与追踪，用户四页显式ACK；手动走到目标、显式提交。不改默认14菜单或假装22默认存在，不自动移动/自动交任务。

## 接线验收顺序（另报预算与窗口）
先真实选角→ServeSelected→22 root的只读协商与双向拒旧profile/selection，再实际Host普通运动/消息处理接取4页→landmark8→提交→720冷读；验证过图/失联/stale root/重复mutation/普通任务并发。Host认证应走既有已授权通道，不进入暂停Host隔离探针/安全审查任务。网络对外/默认启动/用户真实存档均不在本计划执行授权内。

单独补训练伤害/死亡冷读及故障注入exactly-once，不用当前46检查替代。无自动运行，无新schema/opcode分配；继续占用已批准22/63075/63076候选保留。
