# 双人迦叶同步独立入口

第15项 RemoteJiaye 是第14项双人罗汉35测试的36扩展。旧编号和首次默认JiayeTiming保留，第14原六能力及存档不变。两稳定BAT不增加。

1. 一服务器与两客户端均选择15，用两个不同账号和角色。同一地图8实例，每端仍仅一位已知远端。
2. 首客户端选构建；成功构建/导入并进入游戏后，第二客户端选复用。沿第14同一缺失DLL/导入目录/构建锁预检与原共享读锁。源码更新后关闭两客户端再重建。
3. 施法者必须实际学35后学36。当前一键人物准备只按原261→真实等级2→35→36计划；观察者无需学习，可以留在1级，不必准备。
4. 六能力父集加Second、JiayeTiming、RemoteCombatJiayePreview，共9个唯一cap；仅server开启BoundedPortalLifetime。没有药品或枪弓补给、复活、SourceLoop与其他高级技能。
5. 独立save runtime/saves-mobile-remote-jiaye-preview-20261017-v1。只导入Maps/NativeLibrary/Godot三路径，忽略共享功能与旧SaveDirectory，不迁移旧档。

验证结果：实际新入口参数71、菜单/helper106首次自然0。静审随后把复用检查拆为独立的原14与新15条件，保留旧14检查精确入口；改后新71、旧14的60、菜单106均自然0，语义与首次通过相同。旧14个helper和两BAT逐字节保留，首次默认仍JiayeTiming。

这些仅为轻PowerShell参数与无游戏调度检查。前序Remote36独立实际双客户端TCP84、客户端consumer59、Host/Networking及Godot0警告0错已通过，验证的是已锁非对称source/observer链；本批未重跑对称九能力双窗口TCP或Windows GUI，不把入口检查冒称画面验收。
外部Git/Library发表仍暂停。
