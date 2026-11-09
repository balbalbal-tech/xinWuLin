# 6cf0d2 同节点解除登记

扩展上一有限 NPC owner，实际使用同一个 recovered intrusive node 执行 unlink，再递减 NPC10C。仅 count>0 时执行这两个操作；随后无论是否解除过节点，都按当前 byte1924 决定是否调用活动减量。不会把重复 remove 自动视作无操作。

原传入 region 与节点实际所属链不是统一校验键：节点从它的当前链解除，活动对传入 region 处理。本组件保留该顺序与结果，不用Contains或region归属匹配替代原语义。单线程、完整观测、合法链为 NEW 有限域；缺NPC解析仍显式拒绝，而不是修成原版正常空返回。

活动 signed1F80>18 才减1，否则原函数调用日志。组件返回 NEW `ActivityDiagnosticRequired` 边界，表示日志未执行，不把它冒称完整删除成功；此前 unlink/count递减已发生，不回滚。`Completed` 也只是此片段正常结束，不代表完整 NPC reset、UID删除、占用移除、对象析构或索引归池。

测试以实际 recovered 两条链登记→解除→同节点再登记，覆盖kind改变后链选择、跨region传参、重复解除、活动阈值、非零byte255、无效/缺失索引。未执行冻结构造、脚本、原GS或Host，未引入被冻结提交。

本次三个完整体共273bytes独立对原ELF核验，见SOURCE_PINS.json。初次查找6d85ac旧目录不存在后改用既有完整证据路径，未生成或猜测反汇编。

原 guard 验证 exit0，4.77秒，无警告/错误、无 guard 触发；检查输出和资源记录保留于build.txt及结果JSON。
