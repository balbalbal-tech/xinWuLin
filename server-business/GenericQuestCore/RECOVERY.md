# Generic Talk 恢复组件（默认未接主线）

复用已有GenericNewQuestCore；只新增可信journal恢复入口与独立Talk磁盘实现。**没有Host/UI路由，不改变当前Career1、1201/1202/1203槽、玩家XP或存档schema5。** 不把此journal当作玩家第二份XP账本。

## 构建与测试

正常.NET 8 SDK项目，无额外包、绝对工作区路径或BAT：

```text
dotnet build server-business/GenericQuestCore/recovery/GenericQuestTalkRecovery.csproj -c Release
dotnet run --project server-business/GenericQuestCore/tests/regression/GenericQuestCore.RegressionTests.csproj -c Release
dotnet run --project server-business/GenericQuestCore/tests/disk/GenericQuestRecovery.DiskTests.csproj -c Release -- .qa-output/generic-talk-disk-001
dotnet run --project server-business/GenericQuestCore/tests/resume/GenericQuestRecovery.ResumeTests.csproj -c Release -- .qa-output/generic-talk-resume-001
```

磁盘测试每次使用新的空输出目录；保留结果，不删除/复用旧fixture。省略输出参数则使用新的系统临时目录。测试配置明确TEST-only，原source职业4不改，career2只是既有NEW位掩码解释，不证明原版资格。未知任务不因测试或分类而开放。

`Online/Jianxia2.BusinessHost.csproj`原有GenericCore ProjectReference，core的SDK glob正常包含Recovery.cs。独立recovery项目通过相对ProjectReference构建原core和Quest1201/durability。**Host不引用或实例化DiskJournal**；只编译core新增API不产生运行期行为。

## 已验证与未验证

在Linux以实际主线622d源码项目图新构建：旧核心88 cases / 994断言通过，53+32=85项真实磁盘断言通过；5真实子进程涵盖冷开和3处提交边界退出。旧DTO/交易序列化4692字节SHA256 golden保持，旧7个公开方法保留，仅加Restore。

覆盖：单1204/70XP、重复奖励拒绝、硬CAS、异常/退出后按真实提交前缀恢复；Restore自己的3处不确定、零XP Resume、旧cap拒绝、写后world漂移、源/部署/policy更改拒绝、128提交上限与超限冷只读。原Contracts/Deployment未改，旧Accept/Talk/Kill/Submit逻辑不替换。

只支持Talk恢复（最多16任务）；Kill部署恢复失败关闭。每文件256KiB、总4MiB、128 commits（Resume也占一条）、孤立pending超过8个拒绝；无压缩/维护/迁移。达到上限可只读已提交状态，但不能继续恢复为可执行core。

复用QuestStoreDurability的Flush、同目录no-replace和目录sync。出错不返回奖励成功；旧core锁定，dispose/open后以新可信connection恢复，不自动重发不确定操作。测试不是硬件断电或Windows验收。可信world/contact由测试输入替代，未验证真实NPC几何、玩家身份或原服务器任务规则。

文件系统假设为可信本地目录及合作独占owner。hash不是认证；无外部可信checkpoint时，完整目录恶意回滚到旧有效前缀不能检测。

## 未来接现有主聚合的最小接口（尚未实现）

1. **可信World/Contact provider**：从既有owner lease、持久角色、当前位置/epoch、真实NPC来源与生命期取得；客户端不能传career、level、完成布尔或奖励值。
2. **同一个IRecoverableQuestJournal适配器**：ReadRecovered只投影主聚合内已验证的generic keyed partition；Commit必须在既有Host gate/owner lease下校验generic before revision/hash，并以完整root CAS提交generic状态、回执及XP/level输入。不能先落本独立journal再写玩家XP。
3. **统一XP派生与恢复**：原Quest/KillQuest/GuideQuest及manual spent ledger原样保留；generic receipts只在同一root中计一次。需要明确版本化schema/replay验证，不能将1204改名写入1201槽，也不能默默迁移现有schema5。
4. **恢复context协调**：本独立Restore要求旧/新level、career等相等；主聚合合法手动升级可能使历史generic.World.Level落后。未来须用同一权威等级回执验证/协调该投影，不能简单放开字段。
5. **交互路由最后接入**：在原职业/前置等语义或明确NEW政策逐项审定、原子存储与恢复验收之后，才设计单独capability协议/UI入口。本组件不做该决定。
