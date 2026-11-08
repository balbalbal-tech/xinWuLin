# 6ceffc 有限 NPC 区域登记

在明确观测的有限池索引/对象/region 域，实际执行既有 recovered intrusive node 的 AppendAt4d4810 和已恢复 region activity 字段写入，不使用 Dictionary/Set 的成员存在结果代替原链操作。

原入口 index 必须正且小于容量08；否则不解析对象、不改 region。有效索引但池解析空是原解引用故障域，本组件以 NEW NotSupportedException 阻止，不伪装正常返回。有限 owner 仅接收明确 detached 节点，不执行原 NPC 构造、初始化或分配。所有 region/slot 观察和字段观察更新都是 NEW 设置接口，不冒称原版 setter 或 live 状态。

NPC10C==0 时，kind15C==4 追加到 region38，其他追加到 region08，然后才将 nodeF0+1C（NPC10C）加1。10C非0跳过追加但**不提前返回**：仍读取 byte1924，非零对本次传入 region 调5d6e20。重复登记可使活动计数再次增加；即使传入另一个 region，原节点留在旧链，活动却增加到本次 region。本组件保留此结果，不自行迁移、去重或修正。

Activity1F80 为 signed<=18 时写19，否则 DWORD wrap+1。不能从限期、kind10创建模式或原表默认值推定1924；观察值由调用方提供，原5ce862与创建条件未在这里执行。

本子功能仅登记。没有4ca9f6/4cb242、构造失败清理、NPC reset/reuse、UID表、占用网格、脚本或Host调用。被冻结脚本与包含它的提交没有引入。

验证：原 guard 5.02 秒 exit0，无警告/错误和 guard 触发。真实 recovered 双哨兵链检查、两个 region、kind4与普通链分流、重复登记、非零byte2/255、无效索引/缺失对象及活动DWORD溢出负例均通过。结果与资源记录见 build.txt 与 build.txt.result.json。
