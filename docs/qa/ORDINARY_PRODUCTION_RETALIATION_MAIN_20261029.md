# 默认普通近身反击 → 原HUD死亡/复活：实际Main验收

## 实际结果

- 唯一组合 Client 完整编译：128.773秒，0警告/0错误；Client1269编译项/167引用/10资源/9分析器，Shared215/163/9/8。
- 同一次真实 Headless Main + TCP：**24个界面/输入检查、139个wire检查全部通过**，83.788秒；Host、Godot、proxy均退出0，所有自有进程组结束、双锁释放。
- 原source13186（entity100013186/prototype1087）在攻击距离外真实点击，产品自行移动到合法范围，只打一次普通攻击（目标HP100→75），实际ESC停止续攻。
- 生产服务端随后发四个合法Damaged，玩家原HUD真实显示 **100→75→50→25→0**；同life/health递增/proof攻击者与完整目标健康一致。死亡时禁止世界动作、实际hero.Dead，打开原免费复活按钮，付费入口隐藏。
- 真实原按钮只发一次63055，pending阶段不本地回血；匹配Revived、完整新epoch入场/ACK/健康后恢复100、life2/health6，回原配置entry并关闭死亡窗口。
- 真实“重新连接”按钮在复活后Alive状态建立第二连接；持久life2/health6/HP100不变。不是本轮伤/死重连验收，早期独立TCP持久场景另列。

## 精确产物与边界

Client SHA e7dc35a600fe8c86d3393176c50c39c18a9b2d561c9b9a735ea311816f58834a；Shared b6d59f3ef1e57aa47d6769fff82be8d58d2bf01c9b523f674906f3b328493ad2；Host 8bf876acb2c1499f71cc7376a9b1ca916e0ad14a9cced4247bdeb8f2d253e8b2。Main结果SHA 6e0743d2e68d2459633334d01389c1b6ff2567eecf972591f7adab725fbe445b，wire ae17722f193d6dad899da380aa9e69c078c2029f5abe1316bca2271802e4fdf9；client结果399025d307424164b55fb7a3b327730b1e0b27df5b4625600f1f78ea017acc28。

原HUD/Relife四生产源本轮未改，不重复提交；新增产品在配套服务端/协议/客户端Damaged批次。最大HP来自持久权威state，不在UI写死；MP/头像/技能未新增。近身1000ms间隔/25伤害/1.5m是明确NEW可调整配置，不冒称原GS数值；无追击，目标死亡/换代/离距等服务端规则另有源门。本次没有离线种死、fixture扣HP、改位置或直接调用攻击/复活API。

私有资源21124文件1,623,750,546B前后hash相同、独立inode、零ctex。峰值各组均在原守卫内（Host1,418,313,728B，Godot1,891,512,320B，总组峰值2,879,508,480B）。没有新增GC配置、提高guard或忽略日志错误。普通fresh地图1，不扩称所有模式/所有图可玩；Headless真实GUI输入不等于Windows/OS指针/栅格视觉。

独立真实持久后审另已PASS：20个commit完整前指针/aggregate/map链；root13–16四次25，17仍Dead新entry，18唯一复活，19为connection2同life2/health6。7个wire State与5个Previous共12条逐根相等，XP/等级/库存不扣不授。根审计receipt SHA e814e2b182f54e49743f07d8f0fd292310f946642d2b73a0895e89c2b7fb7709，wire-root receipt SHA 8116fa71a304e3e758ac4db3fb370214ba337b96b4c94285fb678180a4ba4467。仅只读文件审计，未另运行Store恢复；wire139本身不读save，二者分列。
