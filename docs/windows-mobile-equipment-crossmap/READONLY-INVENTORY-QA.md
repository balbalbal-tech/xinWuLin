# NEW 同根只读背包：验收边界

状态：后端真实 TCP 空背包闭环已通过；客户端 Main 集成与完整用户体验仍待验收。该候选不是“装备、拾取、掉落、消耗已完成”。不支持旧档迁移。

## 能力与默认值

- 读取当前已认证角色、连接、地图 epoch 对应的实际聚合根 Inventory；无 NPC 接触要求，没有写能力。
- 保留 rawKey 与正整数数量，物品目录含义尚未恢复。不能把 rawKey 解释成物品 ID、货币或装备槽；真实空与尚未同步严格区分。
- 完整最多 4096 条，64 条/页，最多 64 页；实际编码每页最多 60 KiB。全部页同 request/owner/root/hash 并完整闭合后才能显示。
- 双端显式 `-InventoryRead` 协商；默认 null/off，旧 Join 默认字节回归已通过。原两 BAT 转发参数，不新增 BAT。待最终客户端验收发布后，原两 BAT 可带 `-InventoryRead`；不要只更新一端。后端40条实际 TCP 是 `-StartMap 1` 的新目录测试，不代表默认地图25或所有地图已运行验收；不得把未同步当作空背包。

## 本轮实际证据（2026-10-29）

| 验收 | 实际结果 | 限制 |
|---|---|---|
| 实际 Store readonly adapter | 36 PASS | 包括末次 owner 回调提交真实 root 后精确拒绝；非 Host |
| Store + 分页 Session + Protocol | 90 PASS | 4096 条合法库存与 Unicode/hash；测试合成数据不是游戏发放 |
| 旧/新实际 Shared Join | 73 PASS | bag-only Shared 0a9225；四模式默认字节，不冒用后续 merged DLL |
| retired-scope helper | 36 PASS；repo-relative 项目也实际 36 PASS | 三种上下文纯边界测试，不是实际复活/转图；Shared ProjectReference 完整编译0 warning/error |
| merged Guide + bag Shared | 全 210 产品源 PASS | 213 含自动生成；163 refs / 9 resources / 8 analyzers；SHA 85591275768631697d959262cb4684d5754998b3b0c5605666644eb853fe3561 |
| Host | 全 783 产品源 PASS | 786 含自动生成；248 refs / 58 resources / 8 analyzers；SHA 66ed6fe1fe4d2371f598d1f048cbcd58c94000d5cd1e01d5d426ba31f1e99abf |
| 实际 ordinary fresh 地图1 TCP | 40 PASS | 86 DLL PE 定义/引用闭包，真实 Join、12 页 Roster ACK、7 页 210 怪 health 哈希、Manual Read 同角色后，63051/63052 真空背包 |

真实 TCP 还验证重复读取、重复序号拒绝、错误 owner 的大序号不污染后续合法序号。读取期间 8 个持久文件字节不变；仅两个实际独占 lease 文件不打开内容句柄。最终只有 genesis + map entry 两个 commit，存储根 hash 与 wire snapshot 相同，inventory 为真正空对象。

## 失败历史与未覆盖

- 第一次 TCP fixture 已保留失败：误把 marker 中历史固定 catalog 文件 hash 当作当前语义目录身份。修复 fixture 为真实 Shared 对 29 native + 2 road 的 CatalogIdentity；没有删除服务端校验。第一轮未保存接受/拒因字段，不猜测实际线上的具体 code。新轮记录安全 JoinResult，不记录 token。
- 五种 combat owner 工厂均已编译；只有 ordinary fresh 模式完成实际 TCP。其他四模式、移动中读取与既有能力不失效、实际转图/复活旧请求排队，仍待独立运行覆盖。
- 客户端空窗、跨连接/页超时状态已有独立组件证据，不能代替完整 Main/Godot 运行。
- Tracker 与 Guide6 的其他未启用能力不随此只读背包自动开启。不会伪造 HP、MP、经验、物品或任务完成。
