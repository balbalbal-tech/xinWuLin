# 同机制武器根技能定义生成

本候选基线为已正式发布第257批，commit 93f6c97c5b3b3c3f573acc43bfad0276130c8d6c，tree 8fab6f90fc02d595d6a058a1f010175cb45fcd4f。仅云端开发，未提交或推送。

本配置是已验证重建兼容层，不是旧 GS 原始技能表，也不是原始数值的新权威。数据由257已发布spec机械提取，混合原来源身份/摘要与NEW阶段、冷却、协议约束；未人工重新设计数值。可由旧GS表或Lua证实的字段，后续应优先直接读取或自动导出，并保留与冻结快照的一致性校验；不能用本JSON覆盖旧GS事实。本轮仅迁移重建spec，未完成原始表直接接入。

把当前棍116、枪722的完整 MobilePlayerRootSpec 数据移到 config/player-root-weapon-definitions.json。tools/generate_weapon_definitions.py 生成兼容命名别名、定义身份常量及 All 注册列表；定义构建、Find/FindClient 与 shape 校验直接消费同一列表，不再另改 All 或写死 MP3 比较。成本仍经257既有Host定义投影进入sealed扣费能力，不新增成本维护表。

配置只支持 single-primary-mp-v1，固定 DirectAttack、mp、单主击。不能配置任意业务handler、未知效果或其他资源机制。来源SHA、整数范围、重复身份、阶段时长及字段集合均校验；生成器 --check 拒绝过期产物。构建期生成不是运行期权限授予。

历史兼容底线：已发布catalog21不可追加或修改。本轮黄金快照由未改257 Shared实际编译导出，包含整个spec、顺序、策略摘要和整个definition（含表现时间输入、来源、requirement、cooldown及配置摘要）。候选必须逐字相等。生成器测试的第三条仅隔离测试数据，用于证明同机制列表自动注册，不进入生产配置，也没有执行能力。

后续新增同类内容时可复用此编译器减少重复定义/注册代码，但必须建立新的版本化目录和来源/准入验证；不能直接往冻结历史目录塞一行并宣称可释放。原来源校验、学习/装备准入、事务、存档及renderer代码均未变。本轮不验证客户端画面、世界施法或新技能上线。

测试：python3 tests/WeaponDefinitionConfig/test_generator.py；生成检查：python3 tools/generate_weapon_definitions.py --check。C# fixture 参数为 tests/WeaponDefinitionConfig/published257.json，禁止用候选重写黄金快照掩盖历史变化。
