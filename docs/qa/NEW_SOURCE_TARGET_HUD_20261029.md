# 已选中怪物目标栏：最小还原

复用原 MainWindow 的 `$OtherPlayerHead?/$SecondHeadIcon`，显示已选中当前生命的怪物名称和HP比例。名称取已匹配的服务器roster；HP只读已有完整分页/hash确认的All31健康快照，绝不采用局部页、模型插值或本地估算。没有新服务器协议、BAT或开关，也不添加攻击/技能权限。

当前连接、receive/local generation、地图/epoch、instance、选中生命必须匹配。旧owner、死亡/换代、不可见世界/模态关闭时清空；等待攻击确认时保留的是上次完整值且提示待确认。目标MP/头像/等级、boss面板未接入，保持隐藏，不显示原prefab样例数字。原SecondHeadForm使用SecondHeadIcon并在OnReset绑定Name/HP；原完整范围自动淡入淡出/玩家菜单没有冒称已还原。

实际完整编译112.871s，0warning/error：Client1259(1256产品+3SDK)/167ref/10resource/9analyzer，Shared213/163/9/8。Client SHA256 `0615b8c0c87ddfc235d8493200aee4ef8693d502a62159538cad0c4117d6bcd0`，MVID `d28a0ce6-630e-482d-a722-ba3bb253ed4f`；Shared `eb50289f0ec4c39068348e9de257dd8604f117560dbf55c115e68c9e1e378198`。

关键原生headless13条实际PASS/11.599s：原目标节点、75/100与0.75、partial/friendly/旧transport/receive/epoch/respawn拒绝、未知字段隐藏、最后完整HP标记、真实pointer穿透到世界、死亡和隐藏清空。47input/38stage+assets/4DebugDLL逐SHA、零ctex、全部child0/组锁释放。作者后审 `6f15e8be0ee76198abe2f84cc0e1230645e77a88ccf6bbefd2354e4f98269462`。

边界：这是实际View及真实投影方法的受控输入测试；Main接线已完整编译/源审，没有重跑Main选怪TCP、Windows或像素截图。此前点击普攻链是独立历史成绩，不挪作本次目标栏实测。技能配置/施放仍按用户要求暂缓。
