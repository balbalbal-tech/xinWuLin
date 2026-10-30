# 来源1206“前往地点”— 实际Main与独立存档验收通过

基线50d2bf7生命周期热修复。客户端9源（4修改5新增），Host6d99及86份依赖原闭包保持，无新服务端协议。原NPC追踪行仍只回访上次核验NPC；复用原隐藏$Jiao控件作为独立NEW“前往地点”footer，不是恢复出的原版功能，不复用原[交]的含义。

只允许当前已核验Active1206、同来源地图、当前完整角色/生命/连接/map代际、无未知任务或modal或未确认Move。原fresh manual ledger CAS严格保留；启动后短暂ledger读落后不等于owner改变。目的地只能来自已验证1206 binding，无UI坐标输入、假NPC、偏移、snap或传送。原native地图完整路径验证，长度256/corners4096，45秒本地intent；请求仅经原Move/FlushMove。Current-owned Arrived与准确终点满足才显示本地到达，不自动Inspect/Accept/ACK/Submit/Visit。

Escape/新输入仅取消本地intent，不能停止已经发送的服务器步行；旧路线仍可能合法到达并由服务端记Visit，不撤销合法进度。新地面输入按原规则替换。Goal专用只读manual ledger刷新按完整owner/binding/map/life/world revision一次，要求权威运动Arrived而非仅ACK清空；失败不每帧重试，既有显式manual重读入口保留。

纯组件84项通过，含真实map1来源导航final07位置到来源地点32.5164867长度/5corners；UI原控件29项通过；防御性真实Host TCP12项通过。完整原Client100.22秒0W0E，Client3e55/Host6d99；Shared不同编译闭包分别记录，不称DLL相同。首次完整构建漏掉Host-only stage没有的Client嵌入资源，失败原日志保留，随后完整final41 Client资源闭包逐SHA恢复并通过，不改变断言或预算。

实际Main三次pointer（Escape取消、ground同帧替换、最终真实到达/显式提交）91项通过／41.869秒，engine无ERROR；独立存档审计通过。551份原存档前缀精确保留，Visit266仅Ready且经验仍270；最终显式Submit276来源650仅一次，经验920。当前owned motion33.969秒Arrived，41.265秒显式提交；中途取消后重新前往必须等真实ground Arrived及新ledger，未自动恢复旧goal。

预复制磁盘floor失败、首实际Main的QA时序基线捕获过早失败均保留：后一问题在helper await前记录Position，修为真实按下前后同步观察，不更改产品、不放宽85秒／30秒要求。

未运行death-during-Goal的实际Main专项；pure owner/life负例与已发布Host生命周期证明分别记录，不将二者冒称该场景实际验收。组件README/早期contract是阶段历史，最新9源与实际Main配对证据优先。Windows/GPU像素未实测。原存档、运行凭据与二进制不发布。
