# NEW NPC 接近路径预算与已有 Host 对齐

唯一生产差异：`NewConfiguredNpcApproachPlan.MaximumPathDistance` 从128米改为256米，与既有服务端 `NewConfiguredWorldContract.MaximumPathLength` 一致。此为重建客户端 NEW UX 预算调整，不是原 GS/Unity 128或256语义恢复。

复用独立受控43例：入口原helper全部拒绝，仅改常量的诊断副本全部成功；诊断副本仅还原类名后与本生产候选逐字相同。最长路径约164米。正式项目完整编译及实际Main远NPC接近另验，不把静态43等同实际全NPC可用。

未改变原导航或源NPC坐标，候选点16/角点预算、每段原导航验证、服务器256点/256米准入、实际接触距离、角色命中、真实ledger/CAS和45秒意图超时均不变。4个源NPC中心轻微离nav的问题不属于本补丁，保持另案。

服务端速度6米/秒，最长43例约27秒理论行走；整个256米上限理论42.67秒。45秒仍是有界意图，不承诺高延迟/长停顿下一定完成，不通过增加速度、吸附位置或超时后自动续跑来掩盖失败。原已发送移动仍由服务端处理。

候选基于最新Lobby+GoTo整合stage（14ffc Client/1bcfb Host）。不覆盖Lobby姓名、readonly取消、GoTo只读刷新、局部怪物reaction或默认移动显示。没有新增用户BAT/参数。
