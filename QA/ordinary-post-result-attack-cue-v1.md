# NEW 普通反击结果后的原攻击动作

默认普通两 BAT 通路，不新增用户开关。仅在当前连接、真实世界与完整怪物生命状态已接纳 `Damaged` 后，取实际 mounted source/body 播放原 `attack` 角色。伤害已由服务端提交，动画不能授予或重复扣血；这是 **NEW 结果后提示**，不是原 GS 起手、前摇或命中帧恢复。

方向只消费可空服务端单位 XZ；两值为空时不从玩家本地位置推断。怪物仍须当前 generation/revision/HP、原模型 owner。旧事件、旧生命、NPC、占位选择、缺原 attack 安全拒绝；有原 hurt/death receipt、普通 hurt/death、训练或技能时消费并丢弃此 cue，不排队覆盖。玩家本次死亡不屏蔽最后攻击者的结果提示。自然完成沿原 Actor 恢复 idle/run，保留原动画长度和 nonloop 合同。

## 本轮实证
- 客户端状态/协议 **63 PASS，4.298s**：原 57 顺序保留，加 nullable/unit 方向 6 项。没有放宽 Snapshot 更改 HP。
- 唯一完整 Client **1271 源 / Shared 215 源，0 warning / 0 error，122.070s**。实际 Client `bbede815da2f60d41262f670484e900859fc8727bcfd226aec502aa36db7b61d`；Shared `35089fac0e15bdb2cc14acd863673a68a8c54d55eec5a932ea3e54b5009bc9c4`。
- 原生 Actor **24 PASS，11.563s**：真实 registry map1 source13186 / prototype1087 / model4000 加载原 `monster_10001`，原 `act_290` 实际播放进度、自然 idle；服务端方向和 null 保向；重放、旧 life/revision、NPC 和 fallback-choice 负例；真实 hurt receipt 优先、被抑制事件不能事后重放。map8 source28762 / model1709 原 idle-only 身体保持，不借攻击角色。HP 为测试受控输入，未授服务器战斗权限。
- 原生运行完整保留 26 输入 pins、11 独立 inode 资产副本、4 Debug 产品副本、loaded Name/Version/MVID 对实际磁盘 PE；Godot 内存加载 Location 为空，如实记录。双锁释放、owned PG 空、cleanup 无错误。
- 首次 native 编译失败仅因 fixture 缺 `using StaticCompositionQa`，保留失败；新代只补 using，原 24 断言/产品不变。

## 边界
本轮不是新的 Main/TCP、Windows/GPU 截图验收；此前真实反击 Main24+wire139 是上一批生命链证据，不能重复算作本次动作集成运行。仅验证两个原模型代表，不称全部模型实际播放。服务端同批方向 proof 与编译证据由服务端 QA 单列。可参数化原生测试源码已附，但原资源/注册表/产品 DLL/外部监督器不重复上传，不声称 clone 后单命令可跑；须 Debug 构建，包装项目本身未另重编。
