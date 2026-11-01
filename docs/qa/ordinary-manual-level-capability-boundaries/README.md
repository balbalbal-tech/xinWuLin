# 手动升级能力边界：真实 Main 与独立 Host TCP 证据

本包只发布安全证据，不改产品源码、能力寿命、时钟或存档。`actual-main-E6/`与`raw-host-six/`分别保留原6文件；各自MANIFEST仅覆盖自己的5个payload。不要把两个测试面的请求或存档分支合并。

## 真实 Main E6：62项，通过，但没有发送Confirm

使用合法E5等级2、earned70/spent10/available60存档的独立字节副本。原UI取得真实10秒能力，10.252秒后确认按钮失效；点击已禁用按钮、关闭、有效能力主动Cancel、重新打开均走实际Main输入与界面。Main22.756秒、Host正常退出。

wire为Read1/Open3/Confirm0/Cancel3。11个只读操作边界均保持相同aggregate与序号157；等级2、70/10/60、HP100、原升级回执1不变。仅合法Resume/RootResume产生入场提交。E6证明客户端过期/取消/重新打开，不单独证明服务端会拒绝raw过期Confirm。这里是Manual能力10秒，不是另批NPC源资料菜单30秒。

## 独立真实Host TCP：6案、15次Confirm、2次合法提交、13次拒绝

| 独立分支 | raw Confirm | 合法提交 | 观察边界 |
|---|---:|---:|---|
| replay | 3 | 1 | 同请求ID replayed_request；新ID同能力 stale_capability |
| expired | 2 | 0 | 真实等待10300ms后 rejected_or_stale，再 stale_capability |
| cancel | 1 | 0 | Cancel后 stale_capability |
| wrong-scope-preserves | 4 | 1 | 错map/epoch/revision三次world_or_owner，原有效scope仍可成功 |
| reconnect-owner | 3 | 0 | 同角色实际重新连接，旧连接能力被拒 |
| cross-map | 2 | 0 | 真实合法Travel后，旧scope或新scope借旧能力均拒 |

前五案分别从合法E5等级2/70/10/60独立复制；跨图案从合法近guide等级1/70/0/70终态独立复制。两个正例各自在自己的副本中完成一次2→3、cost20，最终70/30/40；不能把它们加到原E5或彼此连续累加。跨图分支仍等级1/70/0/70。

各拒绝/只读步骤均检查完整aggregate不变；独立Store审计逐案验证源前缀、完整commit/map hash链，并单独分类必要Resume/RootResume/Travel。没有重复奖励，没有伪造XP/位置/HP；原HP、库存、非等级字段与schema保持。完整安全汇总见`raw-host-six/store-safe-summary.json`。

## 证据边界

- E6 UI的0次Confirm与raw Host的15次Confirm是两组不同证据；不是把UI重复点击当服务端重放。
- raw能力重放、过期及取消已经实际测试；不是只做状态模型推演。
- reconnect-owner是**同角色新连接owner**，未宣称不同角色互换测试。
- 10300ms等待是超过期限后的验证，不证明9999/10000ms精确边界。
- E6冻结Store摘要中的“separate pending Host cases”是当时说明；本包另附已经完成的raw6结果，不改写原文件。
- 测试使用已发布232aea修复基线；没有启用warning，也无伪造RenderAdmitted。图形/GPU renderer仍HOLD。
- 不发布capability值、账号token、角色名/ID、原始存档或原始引擎日志。
