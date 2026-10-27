# NEW 1201→1202→1203 实际客户端验收

实际运行 20261026T201945Z：fresh 6932 项，真实 Host 重启后 5 项检查通过。真实鼠标完成1201获70，再1202三杀交付200累计270；接取1203后正常步行Guide2，到达、Open、关闭、地图关闭、10秒过期均不完成。明确点击三行NEW替代确认按钮后Ready，再到原NPC13548明确交付650，总920。真实重启保留同任务/探索/提交事件，Read920不生成奖励回执。

**1203是明确NEW测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点。不是恢复原剧情。** 首屏固定NEW提示及实际按钮Label.Text/完整可见区域均有节点证据。Guide2是地点不是伪造NPC。650是临时固定解释；此前战斗HP100/25伤害/750ms/30秒复活仍为NEW规则。

本证据是Linux Godot4.6.3 headless普通鼠标输入、UI节点、原生导航和真实TCP/重启；不是Windows/GPU像素、原版AI/动画、全地图战斗或断电耐久证明。HMAC别名只关联同进程能力，不是签名服务器日志。无存档、access token、原始能力、HMAC密钥、产品二进制。

保留两次引擎失败：v1后台Read错误停步（首修又出现同revision中途落盘冲突）；最终Host只读分离修复通过真实Move/Cancel+重启及前台capability保留40项回归。v2 QA误读原资源unity_source_text而非实际Label.Text；只改QA读取真实文本并记录完整clip，产品未改。

异地离线验证：`python -B tools/new-world-quest1203-runtime-qa-20261026/verify_recorded_run.py .`。纯记录验证不启动游戏/服务器；C#原生导航复跑需对应源资源与SDK。运行输入全部哈希冻结，历史失败不作为成功。
