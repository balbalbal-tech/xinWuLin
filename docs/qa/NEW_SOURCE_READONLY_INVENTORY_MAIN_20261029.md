# 来源只读背包：本轮验收（2026-10-29）

## 已完成
- 原 Unity RoleBag273节点窗口，由原HUD背包按钮打开；真实服务端库存快照收齐并验根后显示。未同步、加载中、上次确认、真实空背包分开，不把失败解释成零物品。
- Refresh只读；原Close与ESC关闭，关闭恢复地面操作；旧连接/人物/地图代/请求超时退役，分页未齐不展示确认库存。原模板物品与金币隐藏，rawKey用普通Label原样显示，不冒充物品ID。
- 普通fresh map1实际Main **22** +独立wire/root **63**通过：三次63051/63052真实空快照，roots **1/1/2**；前两读不改根，关闭后一次真实Move、到实际端点再重开获得新根；三条持久commit及全部map payload哈希闭合，零Attack/Travel，零ctex。独立后审同结论。

## 证据范围
- 实际组合Client1242产品源（1245含SDK生成）、167引用/7资源，Shared210产品源（213含SDK生成）/163引用/9资源，完整编译0警告0错误。Client SHA `16bd72ce0d11c248768731103e5d865fd6b1c8da55b93717e0e6a151b9f38e9a`；客户端Shared `9fc79ce8f7e22e40742e1c49dec72e5ec5daaac857872d3e203dfaaeb439cba8`。该组合含已另行发布PNG修复，没有Actor改动。
- Host `66ed6fe1fe4d2371f598d1f048cbcd58c94000d5cd1e01d5d426ba31f1e99abf`，服务端Shared `85591275768631697d959262cb4684d5754998b3b0c5605666644eb853fe3561`，与客户端是同源分开构建，不能声称DLL同hash。
- State43、Options12是实际纯组件；本次发布的repo-relative项目另在全新隔离目录实际构建/执行55项通过（10.656秒/18,553,017字节），没有沿用旧包装结果。View56是在3个viewport受控快照的真实Godot GUI输入测试；Main22才是实际服务器链。二者不能混称同一run。
- Main总r3实际49.900秒，全部进程exit0/双锁释放；manifest `de0efd366ac90e76a419c058600976c43bfeb455ec35f7fcdbaa323ed898ffaf`；客户端结果 `1ec60905ba2ff988d5729310cec436a5ec74a3cc7b05512078a87694744e9e5d`；wire `bdefd9db11ac370d93c0e2c1be16dfa09c0f5ed7f8023c1fe02948e2bb5a8f7e`。完整20981资产独立copy，前后SHA/不同inode检查通过，不使用资源软链。
- 保留失败：总r1旧Mobile DLL输出pin误绑、未起Host；总r2前14项通过后fixture单地面点被原picker挡住主动失败。r3只增加有界合法地面候选，不修改产品、不忽略对象、不削减22/63。

- 后端独立TCP静止40项、移动中读取50项此前分别通过；移动中读取不清路径。这些不是本次Main22，也不扩大成五模式UI验收。

## 本地显式启用
继续使用原两个BAT，不新增启动器。项目根目录两个PowerShell窗口分别执行，使用同一全新存档路径：
```powershell
.\server.bat -InventoryRead -StartMap 1 -SaveDirectory "runtime\saves-inventory-new-test"
.\client.bat -InventoryRead -SaveDirectory "runtime\saves-inventory-new-test"
```
等服务器listening再开客户端。两个BAT已传ManualLevel/All31所需参数；InventoryRead默认关闭，不加开关不改变普通默认泉州入口。客户端与服务端需同一版本。此命令按实际PS参数核对，**未在Windows执行**。

## 不包含
只读库存，不发放物品、不装备/使用/丢弃/交易，不伪造金币/格子/已学技能；非空opaque key展示不等于物品目录绑定。仅普通map1端到端，未声称五种野外模式UI全测。Main是native headless合成InputEvent，不是OS鼠标、栅格截图或Windows视觉；关开UI不是进程重开。旧存档不迁移、不兼容承诺。
