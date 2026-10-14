# MobileRegionSampling 隔离候选

仅新 `server/GS/MobileRegionSampling` 模块。没有修改既有 Lifecycle、Host、旧项目、移动端packet或仓库；没有 Git/Library 操作。

## 已做与未做

- 独立 source cases/expected 在读取现有 Lifecycle 实现、写候选之前冻结：24 个正常/过滤 case，11 类显式窄域拒绝条件；`source-oracle/FREEZE.json` 保存 hash。
- Python oracle 24/24 通过，仅为原始机制的独立算术/条件转录校验，不执行或仿真 GS，不证明 C# 实现。
- C# net8 core已用8.0.425离线、serialized `-m:1`标准Debug/Release构建：两者均0 warning/0 error；各24个冻结source case与18组额外测试通过，两配置trace一致。真实KCore接受/拒绝门、sample先于NPC callback、实际窄域拒绝检查均通过；详见 `VALIDATION_STATUS.json` 与 `validation/`。
- 10种故意错误的Python源投影均被冻结oracle识别；这是oracle区分能力检查，不冒充C# mutation test。
- 独立review后已加固正式coverage gate：Python/C#均硬编码原fixture SHA256 `4e4986666c43f59ad8b32d5bec07b72a7b0cbc1e76ed9be4e03fe19fcda59c16`及24个ID/顺序，不以可编辑FREEZE为信任根；Python用显式异常，在`-O`下仍fail closed。原fixture未改。
- 加固runner导出每行完整 `RegionVisitResult` 与trace，并加入前一NPC回调改变后一被选对象、receiver尾部插入/activation19→20、异常前缀/尾部未变/guard重置三组NEW测试。加固runner及fresh repository布局已用默认相对Lifecycle引用完成标准Debug/Release复验；每行完整result/trace与独立冻结expected逐字段比较24/24通过。每配置70项coverage负测通过，包含10项真正compiled C#拒绝。详情见 `VALIDATION_STATUS.json` 与 `validation-final/`。
- 测试中单元fixture构造的 `CoreBreatheResult(true,...)` 是明确的输入，不冒充真实core运行；另有真实 `KCoreServerShell` 组合测试，用空 world 集合避免旧 RegionLoop 重复更新同一 NPC。这里只证明实际受限visit中的callback次数/顺序，没有实现或验证完整NPC内部frame-stamp去重。

## 为什么新增而不复刻已有core

检查了主仓库固定提交 `4478d39d2cbd7e628f10d76b64909dc1b8dceaa8` 的：

- `Lifecycle.cs`，Git blob `da5b51bc8c93efc5edb1d0fc72de8d85d6d93d81`
- `WorldLoop.cs`，Git blob `538ffa7af5963572fd2dafbcc80f7820448f1707`
- `Entities.cs`，Git blob `3e464579c75f5c54c80c1106d476371210932df4`

`RegionLoop` 没有持久同步cursor，直接调用NPC更新；`FidelityStatus.RotatingEntitySynchronizationImplemented=false`。因此不能复用不存在的cursor。新module只新增缺失的受限候选机会，引用现有 Lifecycle 项目、`CoreBreatheResult` 和 `FrameContext`，不复制计时门、18Hz配置或新的100ms任务。

## 接口与责任

`AcceptedCoreFrame.From(realCoreResult, elapsedMilliseconds)` 是NEW typed handoff。要求真实结果 `Advanced=true`，不接受拒绝帧；原GS没有这个DTO。frame只作内部上下文，不能添加到mobile wire，也不作dedup键。

`StableCurrentRegionSampler` 保存共享cursor，主NPC链在本实例生命周期固定。构造器显式给出初始cursor；没有“登录时必须0”的源证明，不把fixture值当原版初始化。`TryAttachReceiver/TryDetachReceiver` 可在visit之间操作，保持cursor不变；只处理当前Region的receiver与activation部分。`initialLinkedReceivers` 表示导入的已挂接状态，不重放attach激活。

`Visit(frame,onSample,onNpcUpdate)` 对每个主体在其访问点读取纯source state，按共享cursor选择候选；满足源资格与builder条件才遍历普通receiver。先调用`onSample`，然后该主体的`onNpcUpdate`，最后更新cursor与activation。重复传入同一accepted-frame事件仍可能推进两次，不增加源未证明的每帧去重。

输出 `ObjectSampleForRecipient` 是发送意图：source NPC ID、source region/frame、receiver player index/link、原生位置/方向/action/有损HP ratio。它不是完整mobile82，没有旧GS opcode、mobile GUID强制转换或绝对HP。移动端adapter负责已验证的GUID/profile、完整82数据、本人bootstrap与首次materialization状态、实际传输可发送性。

GS self例外可能产出负link的发送意图。模块保留源语义，Host不能把它当成成功交付或盲目给不存在连接发packet。receiver过滤失败仍消耗遍历预算；普通budget100、type6为1024。

## 明确限制与NEW差异

- 仅当前Region普通receiver。邻区receiver、auxiliary链、其余非空Region阶段会显式拒绝，不近似成全AOI。
- 普通主链类型；type4次链、type14特殊最小包显式拒绝。对象type固定，source ID唯一非零。
- 无expiry、链迁移、增删主体、无效pool/node、脚本回调/有副作用getter；主体state reader必须纯。NPC更新callback是外部边界，不代表已恢复全部GS行为。
- 负activation在源中也是活跃。这里明确拒绝该非正常域，绝不把它当inactive。world字段仍只对恰为-1的值skip，保留-2与-1的区别。
- callbacks同步且不可重入；receiver不能在visit中变更。异常原样传播，不事务回滚或自动重试；这是NEW安全边界。
- cursor只接受稳定正常范围；整数容量/activation溢出明确失败，不声称覆盖GS损坏内存或32位溢出全部域。
- 没有普通距离leave、TTL、首屏完成标记、对象分页、隐藏/释放生命周期实现、移动/属性协议或packet编解码。
- 没有mobile45字段扩展。45→receiver attach/42/Hero82是NEW Host桥接。Creature82只能由合格sample→recipient事件触发；不能45即时全场snapshot。
- 同一批NPC不能同时在既有RegionLoop与此模块中更新。首片既有world更新容器必须空，或明确把每个NPC更新只归到一个受控入口。组合测试检查真实accepted frame一次调度只更新一次且sample先于update。

## 核验命令

Python只读oracle：

    python3 docs/gs-mobile-region-sampling-20261014/source-oracle/check_expected.py

    python3 -O docs/gs-mobile-region-sampling-20261014/source-oracle/negative_coverage_checks.py

后一入口在临时目录同时测试zero/missing/duplicate/reorder/value以及配套FREEZE同改，原fixture保持不动。可在获得SDK使用权后加`--dotnet <sdk executable> --runner <compiled Tests.dll>`同时验证真正C#入口的coverage门。

以下命令从仓库根运行；SDK使用必须等唯一owner交接。发布布局使用同仓库既有Lifecycle默认相对引用，不覆盖它：

    dotnet restore server/GS/MobileRegionSampling/tests/Tests.csproj --configfile docs/gs-mobile-region-sampling-20261014/offline.NuGet.Config --disable-parallel -m:1
    dotnet build server/GS/MobileRegionSampling/tests/Tests.csproj --no-restore -c Debug -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false --disable-build-servers
    dotnet runtime/gs-foundation/mobile-region-sampling/bin/tests/Debug/net8.0/Tests.dll docs/gs-mobile-region-sampling-20261014/source-oracle/CASES_EXPECTED.json

输出在候选的`runtime/`中。只通过此候选测试也不等于Host接线、mobile消费者、原GS或完整世界同步互通。

## 源证据

GS历史解包SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。当前解包ELF缺失；依据已发布ASM，其字节已与保存的源区间hash核对，未执行/仿真GS。

- `6ce6a4`：候选游标/资格，`6ce986`最小sample早于`6ce992` NPC update，循环尾cursor。
- `6d9762`：world恰为-1跳过、activation非0才visit。
- `64a1ae`：普通广播state10抑制、type6 budget1024，其他100。
- `6d1478`：普通receiver gate含self例外，每遍历node扣预算。
- `6d0e58/6dd9c4/5d6e20`：receiver attach与激活；Ready不碰cursor。
- `6d0ee4/6ddb00/5d6e60`：detach与激活减量。

完整语义/证据分级仍见独立 `jianxia-gs-sync-lifecycle-contract-20261014` 契约。

## 最终审阅补测

source fixture和production core始终未改。另补精确type6预算1024边界：1025节点中前1023过滤时只发送给1024；普通type5到不了；1025全部合格时准确发送前1024。两配置完整actual一致。验证完已确认dotnet/MSBuild/VBCSCompiler进程为0并释放工具链使用权。
