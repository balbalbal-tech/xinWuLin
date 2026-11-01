# 冻结的 NEW 敌击预警基础设施：默认关闭

本提交以 b692639 为基线，恢复同一份16源候选（服务端/Shared 6，客户端10）。普通服务器入口保持默认false，尚无普通server CLI开启路径；客户端仅显式 --new-ordinary-warning 请求候选模式。实际图形renderer、默认启用及完整预警功能验收仍HOLD。

本环境当前完成的是恢复与逐字节核验，不是新的运行通过声明。两份持久归档的大小/SHA256及16源哈希均已核对。保留的客户端历史full-build收据记录exit0、90.37秒，绑定的12源（10客户端+2Shared）与本次恢复一致。服务端归档形成时自标WIP/NOT_RUN；之后父任务曾记录完整Host/Client、默认关闭Main31/38、纯状态及可信TCP测试通过，但部分原始日志未能随临时工作区中断保存，不把这些历史记录当作本环境新鲜证据。当前完整复测另行继续、另行交付。此前中断的上传不计为成功提交。

候选仅针对既有NEW自动Proximity来源map3/prototype1183/model4058。纯手动路径不变；非致死正伤不重置预警，避免新增连续打断规则。首次有效绑定ACK后server gate要求至少500ms且不早于旧NextAt；最终仍检查owner/life/generation、native范围/LOS、fresh root与原Damage事务。原25伤害与成功后1000ms冷却保留；过期重新入范围需等待，是明确NEW时序差异，不宣称原版技能恢复。

客户端使用严格后继PreDraw→PostDraw的render-admitted确认，不是人眼或持续物理可见证明。headless无强制ACK旁路；可信测试ACK不能代表实际UI验收。旧scope/序列/过期/actor或生命替换须失败关闭。

wire contract新增可选协商字段，持久化schema/factory不变。无新BAT、无存档迁移。默认关闭提交不等于启用态交付，不宣称Main pending-warning Travel围栏、可见预警、Windows或GPU画面已通过。未来普通入口显式启用或默认开启必须另行验证。
