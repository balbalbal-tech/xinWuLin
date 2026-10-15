# Region 迁移的有限正常域

复用已有 `IntrusiveLists.Recovered_KNode` / `Recovered_DualSentinelList`，提供两个分开的操作：

- `MoveNpc`：6dd0de 的 old/new region index 均非负分支。参数给真实旧/新 Region，mandatory pool view 解析 NPC。先原 reset(1,0)，再旧链移除、写 NPC+7c=-1、新链加入、写新索引。
- `MoveReceiver`：6dd502 同域。原 Player 池索引必须1..1799；旧 c8 链移除后才尝试新 c8。成功的移除/加入分别更新当前 Region 与八邻区 activation；world+abc>0 时再读取 global+24 写回。失败不把此前写入回滚。

原固定 GS ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`，静态函数窗：
- 6dd0de..6dd280，6ceffc..6cf0d2，6cf0d2..6cf16b：NPC 节点+f0、成员计数+10c。kind+15c==4 进 Region+38，其他进+08；activation 条件是 fresh NPC byte+1924。
- 6dd502..6dd5d4，6d0e58..6d0ee3，6d0ee4..6d0f61：Player 节点+5f48、计数+5f64。新链只在计数==0加入；旧链只在计数>0卸除。外层不检查旧detach成功与否后才决定新attach。
- 6dd9c4..6ddb00、6ddb00..6ddc11：current 后 ordinal0..7，邻区只跳过exact -1，每次fresh array/region读取。最后可选更新world+abc。失败加入原printf由mandatory diagnostic提供。
- 6d8590 / 6d85ac：节点+1c计数加减1，raw32 wrapping。
- 5ffd94 的600457调用NPC迁移、600537调用receiver迁移；两者中间还有位置和状态处理。本批不提供把两者直接拼接的虚假完整移动入口。

`IRegionMigrationFields` / 节点view必须绑定实际相同生命周期字段和链，未知必须失败。原NPC reset与activation操作由mandatory提供，不默认为空。当前两玩家 RootSlot、Host link 和 NEW ReceiverIndex 不能自动充当原 Player pool index。调用方需核旧/新region index所属world、node归属；本批没有创建这些映射。

NEW安全域先拒负old/new索引，所以-1首次进入/退出、-2特殊链不产生半卸除；原这些分支仍未恢复。现有IntrusiveLists的安全成员验证/容量限制沿用。异常原样传播，既有前缀保留：如旧卸链后ReduceActive抛错，节点已卸、成员计数已减，+7c尚未写-1；没有补偿回滚或自动重试。managed provider异常是接口边界，不宣称原二进制任意异常的ABI等价。

不接Host、不推测metric→Region、不触发82/83，也不改原认证权限。

验证：2026-10-15 session23946 自然退出0；独立 Debug 编译零警告/错误，6项实际链移除/追加、receiver时间顺序、卸链后异常前缀及负索引预拒绝检查通过。
