# NEW 任务279持有数量投影

- 同一已验证玩家根按现有任务279目标谓词计算：行囊实例、合法兔尾元数据、已拾取兔子实例绑定。不是击杀数、历史拾取数或同名物品数；完成交付消费后不显示未完成的0/5。
- 可选 HeldVerifiedTailCount 沿现有 StarterStory 状态回复投影，继承父状态角色和修订。没有新增查询、保存字段或任务权限；ObjectiveMet/CanFinish保持服务端原逻辑。
- 新客户端接受缺字段旧快照，明确不推算数量；有字段必须为0..5整数，并与进行中任务ObjectiveMet一致。旧严格客户端不能接新字段，需成组升级，非双向兼容。
- 日志只显示已接取未完成279的上次确认数量与修订。仍须显式重新打开日志核对变化，接交仍用现有NPC菜单。
- 验证：Shared/Online/Client实际类型编译退出0，输入分别464/1275/1885稳定，stderr为空；Client仅12条既有CS9258信息。应用产物未执行，未运行客户端/服务端/真实存档或原生交互。
- 真实 StarterStoryEnvelope 整源配合明确摘录的 AdventureEnvelope 外层编译后，小程序实际通过11项 StateShape/DTO断言。检查可选字段缺省、0/5、越界/类型、重复/未知字段与序列化增量；不是完整StateValid、物品根或最大网络包验收。合法0..5来源由生产根校验源码审查确认，不由这些DTO断言证明。
- 紧凑JSON可选字段增量实测26字节，不代表full maximum packet已验证。未修改帧上限。
- 编译图：Shared `83c0e49e`、Online `3a66486f`、Client `2af7254a`；纯检查图 `a46ef139`。2026-11-15完成。

## 静态复现项目（未运行）

`tests/Task279HeldChecks/Task279HeldChecks.csproj`仅引用明确提供的已编匹配Shared程序集，链接仓库实际StarterStoryEnvelope，不自动构建Shared或读取正式资源。实际通过的是上述直接csc小程序，本公开项目未运行。

```sh
dotnet run --project tests/Task279HeldChecks/Task279HeldChecks.csproj -p:SharedAssemblyPath=/absolute/path/to/Jianxia2.Shared.dll
```

须提供本批匹配Shared程序集。缺参数或路径不存在则报错。

## 生产源码SHA256

- `shared/StarterStoryProtocol.cs`: `b626cd3562e88a2142836410070fc7b4cedeffe3e8ba89290957aa2822b83b45`
- `server-business/Online/StarterStory/StarterStoryService.Validation.cs`: `6319c677c7ea4199fcfacd512d6ac568e93ed1c0f9c0574abeb6d744ba80fd02`
- `client/Business/StarterStoryEnvelope.cs`: `71b2191f657009401530ad704dd5e160831d9147a58b81663fc36390697c7004`
- `client/UI/GameUi.TaskJournal.cs`: `46471421726166019633fb52eb3c5b10a440db947acdde1110be6549d04ee000`
