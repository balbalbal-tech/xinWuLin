# 260 原 GS 即时恢复机制消费

本批两处生产修改：ImmediateMedicineDefinition 的纯资源计算入口按原定义 Effect 分派；Root StageUse 与历史 receipt 重算共用此入口，去除使用时按实例号判断 HP/MP 的重复计算。实例到获准药品的准入映射仍保留，不是由任意配置生成领取权限。

来源仍为 balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c 的 settings/item/usable.txt，blob55597aab9f4d748a925bdc056cccb6c22c6d3dcb，SHA2563e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7。保留全部480x30原格；只有既有获准tuple(1,0,42)和(1,0,45)进入Root库存。完整原行第8/12效果及第9/13百分比列（按1起算）经既有生产parser校验，机制仍为先乘、整数除100，再按缺失量截断。

NEW边界不变：Root最大HP105/MP110、实例4..7、一次100各药分99+1栈、现有所有权/幂等/接触/版本/非PK/无特殊状态域。旧Max100入口不扩大。药满、死亡、状态过期、pending施法、旧档拒绝/兼容规则仍沿原门控。不添加脚本、持续、双效果、交易或冷却机制，不把parser可读观音莲自动开放。通用方法无库存写入或授权副作用，仅返回两个资源值；扣栈、记录收据、Publish仍在既有原子提案内。

新Host测试直接引用实际Host assembly，遍历受限HP/MP域验证效果分派与未受影响资源保持不变；完整原表副本修改百分比两原格，经真实ParseVerified→Require→实际Apply检验传播，生产SHA仍拒绝篡改。沿用RootMedicineDefinitionIntegration和RootMedicineReceiptChecks验证真实StageUse、历史收据、单栈耗尽、重放、满值及pending失败不改状态。源输入只读，测试旧档只在私有内存副本使用，不随备份上传。

重要兼容边界：shared/MobileRootMedicineProtocol 的 v1 IsUseValid 仍固定当前 +63/+66，TCP Registry 的 HP/MP 事务入口保持原样。本批完整原行比例变更测试证明实际 Host 纯机制 Apply 的配置传播，不声称修改比例即可穿过完整旧协议或改变历史收据。要开放不同配比/新实例须单独设计协议与保存迁移，不能绕过现有校验。

本轮实际结果：完整 Host 及 Root 测试构建均 0 warning / 0 error；ImmediateMedicineEffects 46222 项、既有 parser454 项、旧工厂/enablement481项通过；RootMedicineDefinitionIntegration229项及8组历史ledger全部通过，实际 StageUse/StageSupply 在内存克隆上执行，原测试存档只读且字节未变。没有声称本批跑过TCP、断电持久性或原GS程序。

复现：在完整候选根 dotnet build tests/ImmediateMedicineEffects/ImmediateMedicineEffects.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false；运行该测试输出 Jianxia2.BusinessHost.Tests.dll 并传 server-business/Online/MobileMedicine/Resources/usable.txt。随后构建 tests/RootMedicineDefinitionIntegration/RootMedicineDefinitionIntegration.csproj 并运行其输出，参数为既有只读历史测试fixture。旧两测试 ImmediateMedicineCatalog、LegacyMedicineDefinitions 使用原项目/测试代码未修改。精确本轮命令另记 evidence/COMMANDS.txt。

本批是已获准药品的执行机制去重，不是全物品实现。

公式溯源精度：本批复用基线已实现 Restore，不更改数学。正式256 BusinessStore.MobileHpMedicineSource.cs:10–13 记载原函数713F58的 <=10000 先乘后 signed /100 及713D2C的attr9B==6反转拒绝；该基线文件SHA256为4e71f844fe424cec85608565932680b514d0761187f6a6fbdacdd0d9eabbbf75。MobileMedicineSource.cs:16记载714216 AddNeiLiPercent；其SHA256为3a7983470a8fe195e87a8782abc7aea17276c71356cbbed11d7495eef43b9bba。当前可用资料未找到这三个函数的原反编译体，因此这是既有工程溯源记录，不声称本次独立重新证明原GS数学。完整 usable 表的实际Git blob与字节SHA证据和运行parser测试是独立已核验事实。
