# Mobile187 网络写入观察与反馈 QA（2026-11-11）

## 修正范围

本次仅修改 MobileBootstrapClient.TumoDemo、MobileTumoDemoView、BusinessMain.MobileTumoDemo，并新增 MobileSkillWriteObservation。沿用既有 187 编码与真实 GameConnection 观察接口，不改协议、Host、技能资格或默认开启方式。

每个已创建施放 root 只派发一次。仅 SocketWriteCompleted 是本地写入完成证据，Task 完成不等于写入成功，写入成功也不等于服务端接受。失败、缺少观察或矛盾结果保持“执行结果未知”，不会清掉 pending root 或自动重发。观察按同一 root 引用及当前 epoch/scope/hero 隔离；退休先脱离观察，再取消旧任务。发送提示改为“已发起一次”，不把同步失败显示成已提交。

## 三批独立验证

- **31 项 helper 检查**：单次派发、失败保持、迟到回调及 root 引用隔离。发送代理是测试替身，不是 transport 验证。
- **54 项真实 Network 内存流检查**：编译实际 GameConnection 三个 partial 与完整 Shared，运行真实读写队列、观察回调、取消及 generation 清退。使用内存 Stream，不建立 TCP，也不证明 Closing/FIN。
- **84 项真实调用切片检查**：52 项场景断言，加 16 个 fixture 各两项清退检查。新编完整 Shared、MobileWorldProtocol、调用切片及独立 verifier 四个程序集；实际 322 份 PDB 文档与 322 份私有程序集源码资源，另 11 项公开资源。PDB EmbeddedSource 为空。包含真实 187 编码、单次调用、pending/未知保持、合成 188 回执替换、退休顺序及错误文本。MobileTumoDemoView 整文件编译，Bootstrap/Main 使用精确摘录和明确 doubles。两运行阶段均退出 0，含外层收据实占 339968 B。

三批均使用分别绑定的编译、身份与实际运行记录，并经独立复核。外置身份验证与测试 Program 分进程。采用 direct-csc，不代表完整 MSBuild/Godot 构建。三批测试源码不包含在本次最小生产提交中。

## 必须保留的边界

DisconnectedUiRoutes 由 readiness/mode doubles 强制准入，连接从未建立；它只证明准入后的 NotConnected 方法行为，不是实际 Connected→断线竞态。真实 Connected=false 的 UI 门仍要求 Reset；完整 Failed/登录恢复路径未执行，不能承诺断线后 K 面板可见未知提示。

普通点击的 trySubmit 使用技能 Submit double，不证明普通攻击真实 writer；188 是真实 codec 处理的合成输入，不是 Host 业务确认。目标、移动、资格及显示 doubles 不授权玩家动作。完整 Mobile/Main、TCP、Godot、Host、Store、费用、伤害与实际玩家闭环均未验证。本次不给技能 42 新权限，不改旧 owner/Eligible、学习账本、气或冷却。

## 实际测试输出 SHA256

- helper31：f44a5cdee3b5d7cfe6873bcaaa73008ddc2fd0e38c8591d17053166774a44f3a
- Network54：126c487675a367109f5159c573f2570057f3802825ebc3034f836c91df3f4be3
- callsite84：7a9da0507a6ed8e6de10bccbcd9009fc754b026abd54d15ec597da76d3bd5510
