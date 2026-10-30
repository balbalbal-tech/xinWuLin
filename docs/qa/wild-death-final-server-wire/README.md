# 死亡播放最窄客户端修复：服务器最终时序对照

零Host/Shared产品修改，复用生产Host4c98闭包；新增Client74f5的唯一QA三实际Main：idle114/52.573s、Escape116/52.845s、ground116/52.245s均通过。原5文件服务器旧基线包不改，此为新增对照，不重复engine。

对三个新Main完整relay与已接受Health ledger逐项复核：每支4个实际AttackResult均紧随6页Health、6页Pose、Progress、State；HP依次75/50/25/0、gen1/targetRevision2..5，最后自然gen2/HP100/targetRevision6，同map3/epoch5。未出现提前复活、改伤害或新的玩家Attack。帧顺序是relay opcode证据，不声称重新解码全部payload；有效HP由Main状态记录与独立Store根审计交叉支持。Main与relay计时起点不同，不跨时钟求差。

旧ground基线也追加同样只读wire通过。新Escape22.781s与ground22.360s实际输入后仍visible=true/dead=true/clip=death/cancelled=false，区别于旧输入立即隐藏；服务端仍HP0，不恢复可选/攻击对象。ground原普通Move可继续到新点，不通过冻结玩家运动保尸。三支仍自然30秒新generation重生，无协议/时钟/存档规则放宽。

不产生XP/奖励和准确logical DiedAt差值以本轮Store独审为准，本包不重复从wire推断持久奖励字段。没有新Host测试或旧测试冒充；窄4客户端源之外的独立HP候选不在此证明范围。

可复核脚本见本包audit-wire.py，参数为QA实际run目录与输出JSON；需对应main-result.json/traffic-observer.json。原服务端source合同在docs/qa/wild-death-server-timing/SOURCE_CONTRACT.json；本轮只验证实际新结果，不修改该原审计。
