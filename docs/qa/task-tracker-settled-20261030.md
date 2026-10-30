# Tracker 自动 Inspect 等当前真实完成状态

目录角色 Talk1204 旧实际负控已到接触圈、manual81与world81一致，但自动Inspect回复因上下文过期未打开。旧采样直接证明意图在 Active 时已消费，之后才收到 Arrived；近点与终点相差约.0622m，落在旧.08m容差内。旧采样没有直接记录 typed opened.Position，故这部分是源码/时序支持的提前消费解释，不冒充完整逐字段实测。

本片只收紧 tracker 自动 Inspect 的时机：先匹配该意图计划的精确 native endpoint、map/runtime/epoch/expected revision；已协商普通运动生命周期时还必须当前接收lease、当前hero对应actor、当前Owner/worldRevision的已匹配 Arrived。Active、未绑定、旧命令/旧epoch、terminal还等位置、Blocked/Cancelled/Died均不满足。不把网络ACK清空、动画idle、buffer耗尽或视觉像素到达当权威完成。

无协商旧模式仍要求精确原计划终点，不使用.08m容差作为tracker完成证明。该门槛不改变服务器路线/坐标；原native path、scope/target、完整准入、manual真实回复、45秒超时继续有效。普通非tracker NPC菜单接近保持旧逻辑。manual每意图/worldRevision只读刷新保持；typed完整Position/CAS严格相等不改；不自动重试Accept/Talk/Submit。

MotionState与Actor新增只读完成查询，不写运动状态，不给予任务权限。查询只用于UI请求排序；Inspect仍经过原真实服务器校验。新生命/跨图靠原owner/epoch退休和完整准入，不以“尚未绑定所以false”推导settled。

独立纯40检查使用已验证真实map1导航与合成生命周期负例：旧容差接受真实.0622m近点，但新门槛等待；Arrived先到/位置未到继续等待；当前精确终态一次消费；旧connection/epoch/revision、新command、取消/死亡/非Arrived终态拒绝。不是实际Main证明。正式Client完整编译与同失败目录真实重放另列；旧失败不改。
