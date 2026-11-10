# 原版任务私有原型：复制边界的源码补充审计

## 本次新增与已有证据
旧 `docs/mobile-world-protocol-20261014/source-contract/REPORT.md` 已列私有原型标志及 wire 尾字段；本包不把它们重新计作新恢复。新增窄结论是复制行为的不对称：原客户端采用逐字段反射复制，随后对白数组原地写入，而条件、奖励列表在对应覆盖位下重新分配。

## 固定源码链
- QuestStorage.cs:114–130：CreateQuestByPacket 读取实例；仅父标志 0x10000 存在时，从 DB 的 questTypeID 原型取源并调用 CreatePrototypeByPacket；最终将所得对象和实例交给 QuestLog.Load。
- Utils.cs:266–274：创建 `new T()`，枚举实例公私字段，对每个字段执行 `SetValue(val, GetValue(obj))`。代码没有递归复制引用对象。
- QuestPrototype.cs:202/204、221/222：两对白字段为 readonly uint[]，构造时各分配 5 项数组。
- QuestStorage.cs:130–192：0x20000 新建条件 List；0x40000 分别新建奖励 List；0x80000 对已有两数组的 0..4 元素赋值；0x100000 写标量；0x200000 新建 verifier 对象。

因此，在该反射赋值于原运行时成功复制 readonly 数组字段的前提下，克隆与来源原型的对白数组引用相同，后续就地写入可能影响来源对象。构造器先分配数组不等于深复制，因为字段赋值发生在其后。本包没有运行 Unity/GS，也没有证明原运行时反射行为、实际触发数据或污染已发生；不能把这一源码风险写成已复现故障。

## 同一固定文件中的后续实例覆盖入口
补充复核 QuestStorage.cs:356–366：HandleUpdateQuestPrototypePacket 读取旧任务 ID，找到现有 QuestLog 后，以其当前 GetQuestProto() 与现有 questStatus 调用同一复制/覆盖函数，再 UpdatePrototype 并发 QUEST_UPDATE。这里不是重新从 DB 取得同一原型，也没有在该方法体重新检查 0x10000 父位；子位仍由既有状态决定。这是客户端消费路径，不证明服务端允许任何任意更新。

QuestStorage.cs:395–406 的 HandleChangeQuestPrototypePacket 则读取旧任务 ID 与新原型 ID，从 DB 新原型取得基础，再按现有实例 questStatus 覆盖，调用 ChangePrototype 并 Load。故创建、修改当前实例原型、切换原型是三个不同的基础对象来源。缺少 QuestLog.UpdatePrototype/ChangePrototype/Load 实现，仍不能推断最终拥有关系、完整身份迁移或原始任务 ID 的变化方式。普通 HandleUpdateQuestPacket 与这两个专门入口不能混为一个更新协议。

## 对当前 NEW 的可用指导
静态任务表不是原版所有实例覆盖的完整替代。若未来支持动态任务条件/对白，应显式定义每实例不可变投影或独立复制可变数组及集合，并将展示名替换与原始 Page/TextSHA、回执绑定和服务器资格分离。不要照搬潜在共享引用，也不要因为显示层可覆盖而授予任务操作权限。当前有限任务的名称展示、只读历史和本地停止显示均不能据此宣布已实现原版动态实例协议。

## 证据止点
此次有限已留来源中没有 QuestLog.Load 实现，不能闭合其最终引用保留/再次复制行为；没有 GS 此覆盖包的生产者与授权条件。也未覆盖所有更新消息：当前可见 HandleUpdateQuestPacket 调用现有 QuestLog.Update，不再次调用此创建函数，不能将创建路径概括成所有更新路径。待有真实生产者与 QuestLog 固定源码后再判断端到端行为。

## 执行范围
仅读取四份现有固定源码，重算 SHA256 与 Git blob SHA1；没有下载、构建、执行原程序、改正式代码或既有发布包。source-records.json 是定位与校验收据，不是运行测试。
