# 任务私有原型：QuestLog 消费者补证

本包补正独立 `feature-task-private-prototype-copy-review-20261110` 当时“已留来源缺 QuestLog”的证据止点。那不是原版无该文件。随后仅从同一固定提交 `28a9d045635b830e32b03ef55364de13c1c4f6d8` 的精确 `QuestLog.cs` 路径获取完整34,495字节，Git blob `93bfbcbec5bedb7b4a2dd156d9c29757354ab027` 与原字节独立验证一致。旧5文本保持原样；本补证独立，不混入已发GS26或技能14。

## 实际消费者已闭合的部分
- GetQuestProto():59–62 直接返回 m_pQuestProto；没有副本。
- Load():109–138 拒绝实例typeID为0；传入原型为null时才从DB回退；要求原型ID与实例ID相同。127–128直接保存传入原型与实例引用，再按任务ID取得名称/描述/intro/done/notdone/customize/tracker，调用ApplyQuestArgs。没有深复制。
- UpdatePrototype():151–154 直接替换原型成员，不在该方法重建文本。与已固定 QuestStorage.UpdateQuestPrototypePacket 链合并后，可证它消费当前实例原型复制结果，不是自动每次从DB重建。
- ChangePrototype():156–160 替换原型并将现有实例 questTypeID 改为新原型ID。已固定 QuestStorage.ChangeQuestPrototypePacket 随后调用Load，故这条客户端路径确实更新ID并重取文本；不据此推出服务端许可或事务原子性。
- 普通 Update():141–149 要求同实例任务ID，仅替换实例成员，不调用ApplyQuestArgs。不能混称所有更新路径等价。

这消除了“QuestLog最终可能再次深复制”的未知：该固定源码所示方法没有深复制。因此前包 Utils逐字段复制＋对白数组原地写入的引用链已闭合到最终成员。仍保留原运行时 readonly 字段反射赋值是否成功及真实包触发未知；没有执行Unity或证明实际共享数组污染发生。

## 实例展示参数的真实消费
ApplyQuestArgs():178–229 在questArgs非null时：键1覆写名称TextMgr.GetText；键2覆写描述并按既有字符串参数走TextUnpacker；键3覆写追踪栏；键4覆写自定义文本；键5设置QuestRing。缺相应键时回退静态任务文本（轮次为0）。UpdateArgs():172–176赋入字典并调用ApplyQuestArgs；UpdateStrArgs():167–170仅赋入字符串字典，本方法没有自动重算描述。因此不能仅凭静态任务ID表示原版实例的全部展示，亦不能假定任一字符串参数更新立即重排全部UI。

这不是允许当前NEW任意修改奖励/条件/对白请求。当前角色名/NPC名仅作显示替换，原Page/TextSHA/nonce和owner校验应继续独立。若将来实现动态实例文本，应定义实例身份、原型版本与参数版本的绑定与更新顺序，不复制原客户端共享可变引用作为新的权限依据。

## 仍未证明
GS生产者与授权条件、完整网络调度/界面刷新、原Unity反射实际行为、持久化或跨任务迁移事务。TextUnpacker的全部模板语义本包未展开。仅固定源码审计，不是测试通过、业务执行或新功能上线。
