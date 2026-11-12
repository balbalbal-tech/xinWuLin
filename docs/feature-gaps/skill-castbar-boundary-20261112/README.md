# 技能读条：原阶段选择与 NEW 本地计时结束的边界

本次只读固定原 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` 与当前 `xinWuLin@cc5f8847`。源码行、blob与资源导出身份见 [evidence.json](evidence.json)。未运行引擎/SDK、未修改生产或协议。

## 去重与选题

FG-CD-001/002/003已经记录冷却储能、容器和迁移；前一技能HUD专题已覆盖 SkillBigItemSlot 的遮罩/十分之一秒和逐槽灰态。这个消费者没有把MoreCount渲染为储能层数标签，不能把模型字段存在改写成“原版必有充能数字、NEW缺失”。不重复该专题，转查实际读条启动、结束及等待反馈。

## 原版实际显示调用链

1. GameSessionHandler 3840–3882、4505–4507：193/194/195分别进入Chant/Channel/Cast消费者，将实际包字段交 SpellExhibitionMgr.SetSpellData，不是从冷却归零伪造阶段。
2. SpellExhibitionMgr 189–215：确有MainWindow的Spell_Start_Chant/Stop事件，但 MainWindow.OnStartChant（2111–2113）为空。不能只看到其RunChantProgress协程就说这条事件路径启动了进度条。**另外的真实显示入口已经定位**：ShowAll在有非零ProgressStage时要求 `ProgressStage - 1 == stage` 才PlayUI；未配置时仅Chant触发。
3. PlayUI（445–476）只处理本地Hero。一般分支要求mAnimTime至少100，使用UiSpecial与mAnimTime/1000秒调用Castbar.Run，并给该spellInstGuid注册停止回调。GlobalValue375匹配技能且有相应物品时另走物品数量×500ms分支，不能泛化为所有技能时间。
4. Castbar.Run/StartProgress/RefreshProgress：普通技能名加百分比，yandu和custom另有文本；以本地realtime和至少float.Epsilon的时长更新，每0.1秒刷新，到时隐藏。停止回调也隐藏。这些是显示时序，不证明服务器动作完成、伤害提交或退款。
5. 当前保留LegacyCastbar导出固定blob `8dd8ad2504eb4d06f9ee6fa872773915e9867588`，声明原10997606…的Assets/Resources/Castbar.prefab，包含Castbar/$bottom/fg/$progressText。原prefab字节和同版本脚本GUID关系本次未独立重取，不称原场景实跑。

## 当前已实现，不是空白

显式移动练习的 MobileBootstrapClient.FuhuTiming 接受真实193时校验当前46/11046、已学、hero/target、请求序号/施法实例、等级、动画时间、速度/flags和阶段顺序，才保存本地接收时间。快照限当前owner/life/目标及阶段1，计算剩余时间；GameUi.MobileFuhuCastbar复用LegacyCastbar，显示伏虎名/百分比。收到下一阶段、退休或本地剩余为0即不再显示该条。RootChant另有既有根技能显示入口并排斥伏虎条，不能为增量绕开它。

这些入口不恢复全部原ProgressStage/UiSpecial/物品分支，也不能泛称NEW完全没有读条。固定伏虎实现是有限已准入能力；没有证据要求它自动支持所有原技能阶段。对于原表中具体46的ProgressStage/UiSpecial，本次没有新增同版本表行核验，不能仅凭原通用函数断言当前46显示阶段错误。

## 一个可开发的 NEW 显示增量：读条计时结束后的等待状态

当前伏虎快照以 `remaining > 0` 决定Active；本地估计到时可先隐藏条，即使 `_fuhuTimingStage`仍是1且施法请求/实例仍在等待真实下一阶段。现有公共HUD有一般不可提交/等待状态提示，超时另有通知，**不是完全没有等待提示**。具体窄缺口是：读条自身消失没有提供“本地计时结束，仍待服务器确认”的阶段区分。该组合仅由源码推导，未运行重现。

如产品需要，可新增只读表现状态 `None / Chanting / AwaitingStage`：仅在现有owner/life/目标/实例门全部满足、stage仍1且remaining==0时投影AwaitingStage；让已有HUD状态文字显示“读条计时结束，等待服务器阶段确认”，停止百分比动画。保持现有读条到时隐藏语义，不把进度卡100%当成功，也不新增计时器或自动请求。此等待文案是明确NEW设计，不能冒充原版已有文案。

先仅为现有显式46 timing能力做状态投影；不扩大RootChant、学习、39L1、42或其他技能。读阶段/根/序号/实例必须在真实客户端统一投影，UI不得根据看不见条自行推断等待。到194/195、真实197/终态、当前owner退休即退出等待；错误/未知与其它根条的显示优先级必须保持，不能隐藏已存在错误通知。

### 最小验收计划（未执行）

- 真实已关联193方法接收后、到时前显示Chanting；时钟刚到阈值而未收194时为AwaitingStage，pending与实例原样保留且没有发送。
- 194到达后等待结束；迟到/错误serial或instance仍按原接收门处理，不能为了UI绕过拒绝。197/终态、死亡、目标换代、map/owner退休均不留下旧等待。
- 未接193、未协商timing、duration0、非46或已有RootChant时，不凭本地时钟制造条或等待授权。
- 原百分比条与新增文字分别做真实方法/有限View测试，再考虑实际Main路径；不以doubles声称正向认证或网络时序通过。

尚缺证据：具体原技能ProgressStage/UiSpecial行与所有调用实例、原GS发送时序、原界面真正可达入口/玩家观测、NEW上述延迟组合的实际Main运行。若只要求原版等价而不接受NEW等待提示，应先补同版本表行和场景观察，不应凭推测做生产修改。
