# 两个不同账号的有限同图互见

服务端显式 profile `new-mobile-two-player-repeated-v1`，独立新存档标记，固定 mobile25 / GS100。客户端须先选 `--business-world-profile mobile-decompressed-bootstrap-v1`，同时启用 `--mobile-ordinary-creature-v1 --mobile-repeated-v1 --mobile-two-player-v1`。旧 profile 仍容量1；不自动迁移旧存档。本批不扩展跨图、战斗或NPC行走演示。

每个玩家持真实角色UID/Type11 GUID、独立真实根、Player槽1或2、每槽generation和发送lease。角色UID、池槽、receiver index、link是不同标识。只允许两个不同账号；同账号另一角色不能占第二位；既有同角色接管保持。离开83通过接收者当前授权发送，先旧83再新82，同GUID替换按同FIFO处理；线格式没有creation字段，不能声称隔绝任意跨连接重放。

远端82读取该角色实际姓名/外观与当前位置、方向、剩余路径。使用PlayerCreateBody（38I32/80I64）且无Hero专有尾；明确限定已验证男性Cfg1011、无装备等有限合同。本人仍使用Hero链及56/57。首次移动中82带Player专属路径及绝对游标。

47/48/49采用固定mobile GameSessionHandler3310–3365对应Player布局，不能套用NPC215/216/217。GUID后的U32原客户端读取丢弃；本适配填0是NEW取值策略，不是速度epoch或ACK。47/49只来自真实成功出队cmd2/cmd1，在C→S后、动作callback前取得不可变快照，通过实际Player控制门及预算100/node的command receiver资格。自然到达不生成49。48沿原qualified sampling机会，仅对已知且有活动路径的远端Player发送。排除本人是NEW Hero预测分流。

原Player控制门为5af9e6→5ffb94→P+5b20与root UID比较，未抑制时5afa98→64935a；当前真实backing初始化0、source UID非零。保留既有诊断Events，不把诊断等同发包。每accepted Core frame每region仅Visit一次，不为每Peer重复更新。

NEW安全边界：在源dispatch点取得发送快照与接收资格，有限outbox在本帧存档成功后才发布，并重验接收scope/lease及known source。存档失败沿既有fail-closed恢复链，不释放该outbox。shutdown先停止远端发布；即使离开广播失败也必须撤销本人的lease/root。

远端速度槽9=4F32来自现实际Metric策略，槽10=0配合客户端显式NEW瞬时朝向。Cfg1011外观表没有CharPrototypeId/isFastTurn，不据此外观猜原转向逻辑。

真实TCP检查包含两账号互见/显式路径与停止、第三人容量拒绝、同账号另角色拒绝、同角色接管83→82、离开与槽复用。选中角色UID刻意与1/2池槽不相等。小registry检查覆盖独立slot generation与旧handle拒绝。客户端组件/Godot编译由配对批提供；没有运行两个图形客户端的视觉联测。

## 本地验证结果

最终 session58720 自然exit0：Debug 0warnings/0errors，真实两账号TCP46项PASS，registry21项PASS。初次只有测试nullable编译诊断，后一个registry测试把Bind写在Publish后，均保留本地诊断且仅修测试；生产没有为测试放宽顺序。客户端final8 manifest `9788cbcee22f67da54db41f82ef3ac149e8cb3ac4b41418601554c686c46d885`，组件14项/Godot Debug0/0，须与本批联合应用。
