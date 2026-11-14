# 制作精力与恢复字段的原版证据边界

核查日期：2026-11-14。原版参考固定为 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`；重建阶段固定为 `balbalbal-tech/xinWuLin@330e6e5d91f7afe7e98101b0e9afc29f35fea179`。文件与精确字节哈希见 source-pins.json；本次仅读源码，未运行原版或恢复表数据。

原版 `LifeMakingSkill` 对应 `auto_life_making_skill`，分别序列化 `costStamina`、`costCoin`、材料与产物列表、`expGain`、`makeTime` 等字段。它证明制作配置存在相关消耗和时间字段，不证明具体配方数值或计时、扣费、返还和服务器确认的顺序。

原版 `PlayerAttribute` 对应 `auto_player_attribute`，另有 `strength`、`energy`、`strengthRecovery` 与 `energyrecovery`。恢复数组的声明不等于恢复算法：当前证据没有给出这些数组的实际行值、单位、触发条件、上下限或时间基准，也没有证明哪个字段与当前重建的制作精力对应。因此不能声称“原版没有恢复”，也不能把数组的名字直接译成当前的定时回复规则。

当前已发布的新档身份基础把“明确休息 10 秒、增加 20、上限 100”写为 **NEW** 规则，canonical 明确包含 `NEW-not-original-regen`。这只是选定的新设计，不是由上述字段推导出的原版公式。身份标记只在新的同一创建提案中成对绑定 player 与创建收据，不从旧角色、首次制作或加载过程自动补发。

该阶段没有开放休息入口，Service 与 Store 对新意图仍有禁用门；不能把身份类型、纯模型或窄编译称为玩家已能恢复精力。后续完整实现还须把恢复事件与制作消耗、取消、并发活动及保存历史一致校验，明确未知提交与重开后的处理。原版具体恢复规则如需恢复，仍须取得对应表行和实际消费者证据，不能以本 NEW 规则填充缺失来源。
