# 普通动态 pose：真实 TCP 死亡／复活追加验收

在上一轮真实 TCP 21 项及独立 22-root 只读审计通过后，追加了同一原生地图27 /
来源实体100025095 的死亡与显式复活边界。**生产 Host/Session/Store/Client 源未改**；
只是扩展已存在的真实 wire 测试。

最终 `run4-lifecycle` 实际退出 0，`PASS TOTAL 28 REAL_HOST_WIRE`，13.29 秒，
进程组峰值 RSS 549,676 KiB。前21项全部再次通过，额外七项：

1. 重连后等待实际保留的 750 ms 战斗冷却，再以当前 pose 命中并重新触发反击。
2. 实际反击将玩家持久 HP 扣到 0，死亡 nonce 和状态合法。
3. 死亡玩家对应怪物位置投影立即 idle，怪物 HP 仍为25。
4. 真实 TCP 移动请求被 `ordinary_player_dead_actions_disabled` 拒绝。
5. 死亡后位置继续冻结，不新增追击坐标变更。
6. 明确发送复活请求后，生命代次与地图 epoch 都恰好加1，玩家 HP 恢复100。
7. 该新地图轮次将怪物重置 source/idle，但怪物 HP25 不回血。

独立只读落盘审计也通过：31 个根、13 次 pose 提交、3 次怪物 Damage、玩家死亡1次、
显式复活1次；最终根 SHA-256 为
`753811c3948428e31ba5c6c9965f1a0d80c58f53974930b01ffd3adbdb84abd1`。
审计读取 commit/state/map 与固定 registry，不读 token、不调用 Store.Open、不持有写 lease。
其中 #28 为 HP0，#29 为新 epoch4 的 dead entry，#30 为 life2 / HP100；怪物 HP25 / generation1 保持。

**精确边界：本轮怪物在玩家死亡之前已经达到1.2米停步并 idle。** 因此本轮证明死亡后
投影/坐标继续冻结，但没有实跑 `Moving=true` 恰好撞上死亡帧的客户端停播竞态。
真实 Move 拒绝来自 wire 日志 PASS25；只读根链只能辅助证明该请求没有新增提交。

前一次追加尝试 `run3-lifecycle` 在旧21项重过后，被服务端正确拒绝为
`Rejected:cooldown`：测试误以为重连/短距离接近已经消耗完权威冷却。
修正测试等待后使用另一个全新存档根重跑；不放宽服务器冷却，也不计失败尝试为通过。
原 `run1` 的部分 health 页观察器错误和 `run2` 成功证据仍分别保留。

本测试使用真实 Host API、真实 TCP/逐页 ACK、真实31图 catalog、实际原生导航数据、
当前 Store/Core；不伪造导航，不启用 Field AI。它没有运行 Godot Main/视觉场景、
CLI 的 mesh/texture 准入、Windows BAT/PowerShell 或移动设备。仅一张原生地图的
交互通过不能概括为31图全部玩法通过；12米 leash 与 blocked-stop 的原生场景边界
也不应从本轮死亡／复活测试中推断为已实际覆盖。

运行入口与输入约束见 `tests/OrdinaryPoseHostWireSmoke/README.md`。只使用新独立测试目录，
不读取旧玩家角色、不迁移、不删除旧档。普通玩家复活回血是明确请求的临时规则；
重连、退追、堵路和怪物位置复位均不自动回血。
