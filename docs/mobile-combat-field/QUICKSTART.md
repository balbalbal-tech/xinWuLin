# 地图8原坐标29个人形练习目标

在 runtime/business-launcher.local.json 中，两端同时开启 MobileCombatField=true、MobileCombatDensity=true，保留 MobileCombatPractice=true、MobileManualLevelUp=true、MobileStarter261=true，以及服务端 bounded equipment-crossmap、客户端 equipment-crossmap 模式。脚本可传 -MobileCombatField；底层参数是 --mobile-combat-field true。MobileCombatSecond 可以独立开启或关闭，场地不会自动授予第二招。

沿已有流程升级到2级，在野叟学习实际练习技能，经原传送门进入地图8。原位置的无赖分布将逐帧加载，完整一轮可能需要数秒。选择任意实际无赖，靠近停稳后点击已学技能。各目标独立保存运行期生命与创建身份，死亡后沿既有原帧前缀自动重建；旧目标引用退休后重新点击新目标。练习 Gas 仍共用同一角色账本，可返回野叟补给。

本批取原地图30条同1183/4058、等级9的配置，明确NEW去掉与28732完全重叠的28741，保留29个不同位置。不人工移动坐标。既有三目标客户端仍只接收原三个目标，单目标客户端保持原一个；两端能力必须匹配。

目前是可攻击、死亡、自动重建的有限练习目标。原怪物自主追击/反击、完整奖励和所有原AI行为尚未由本批恢复。原始Region_S中缺少部分区域记录的六个位置，使用当前已存在的NEW完整105.WOR矩形私有占格域，差异见OWNER说明。

实际Host36482自然退出0、Debug0警告0错误、107项真实TCP检查：29原坐标目标收齐、旧三目标peer隔离、28735实际攻击死亡和自动重建后再次攻击、其余28目标身份和生命不变。观察到657个接受帧的差值不代表精确重生计时。队列限制未扩大，未声称慢连接压力测试或Windows视觉验收。

Godot47439生产编译正常退出、0警告0错误、802输入逐字未变；44项静态接线检查通过。实际画面、声音及点击体验仍待用户本机验收。
