# 地图3木桩：已保留静态模型接线验收（2026-10-27）

## 范围

仅地图3的8个原始 entity/spawn 对、原型1182／模型4052，恢复使用仓库已保留的转换模型 `monster_10013`。原始 WorldDB 解码映射和当前 manifest 一致；3个 glTF/bin/PNG 文件已在主线，合计28,588字节，无须重复新增。该模型129顶点、110三角形，无 skin／animation／strike cover。原 Unity commit `10997606…` 的仓库归属未能验证，**不声称重新获得或验证原 Unity 工程**。

此显示选择属于 **configured 地图3精确8个来源的本地呈现**，不依赖 v3 启用旗，也不修改 v3 域规则。普通 configured 全图模式进入地图3、满足相同来源门禁时，源码同样允许该静态模型；这是调用链结论，**本次并未逐个运行所有模式的 engine 验收**。

改动只含5个客户端文件。正确闭包实际载入并通过原生结构检查后，健康显示资格绑定到同一实际模型节点及实体；单凭路径或 metadata 无法获得资格。原 source／owner／HP／generation／revision 校验不变。错误或缺失模型继续明确使用无赖 fallback，不吞掉资源错误。

地图3实际挂载164个实体，其中8个改为静态木桩、40个仍是原无赖、其余116个仍使用已披露的无赖占位。没有恢复其他116个模型。静态木桩不借用无赖的受击、死亡或攻击动画；不进入 v3 动态 actor pose/cue 字典。完整快照 assembler 仍接收其固定 pose1，攻击权限仍属于既有服务端链。Shared／Host／wire／domain policy／存档身份未改，旧协议分类不冒充新模型的动作证明。

## 已执行验证

- 40项源映射、普通Git blob、glTF accessor／索引／PNG结构检查；包括完整 manifest 的闭包1,696,739字节。
- 实际生产 presentation-policy 源编译并通过33项测试：八个准确来源、错误地图／实体／spawn／模型／角色／资源、原NPC和其他116个 fallback 边界。
- 完整 Client：1,208个显式源文件，加1个SDK metadata，37.61秒，真实实现及Godot生成器编译成功。保留已发布自适应header修改。
- 实际 Godot headless **50个唯一断言通过**，2.626秒：SourceModelLoader原生静态网格、全部164挂载和源准入；完整HP快照、75血、死亡隐藏、下一life恢复、过期revision/life拒绝；实际mesh-ray及 `TryPickAll31Monster` 选中、死亡不可pick；假metadata、未绑定body、错误来源、空闭包、借入animation/skin、已排队释放的owned节点均拒绝资格；合法CRLF排版通过，缺失／坏JSON／错误manifest／动画或skin载荷明确fallback。两份可变测试副本已还原，原输入不变，postflight和日志检查通过。
- 9a41→28bd公开／受保护ABI无删除，7个嵌入资源完全相同；仅新增两个Godot生成 `ActorView.PropertyName` 字段（owned body/entity）。严格相等测试如实为失败，另以这**精确两项**加法验收兼容；不宣称ABI字节或成员完全相同。

实际Client SHA256：`28bdde1618ca539e74a81fd0e8185179e293e6ad140e2ceccee947d4ec3363ed`。
Shared沿用：`94cd1be5aa2e58bbcca342d805cd2cbf14d2accd8a7bda10e9c091c5e4b5e960`。

## 保留的失败与边界

首轮fixture在27项通过后误读native actor不存在的合成torus选择圈，发生测试NullReference；源码明确只给非native actor创建该圈。第二轮仅修测试假设，保留真实mesh/pick断言，产品5源未变。没有声称恢复原版选择圈。

上述健康输入是受控组件测试，MapLoader为空容器；并非Host伤害／登录／Main完整地图／地形／GPU画面端到端验收。没有运行旧Lua、APK或原服务端二进制。审计hash只证明测试输入来源，不新增原资源固定长度/hash运行锁。
