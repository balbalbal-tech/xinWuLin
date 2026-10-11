# 昆仑进阶三根技能：同一构建的第二次独立真实场

2343落雷、2344旋风、2345风雷咒完成全新隔离存档的真实Client＋普通Host测试。六阶段全部通过，2026-10-11 22:54:15.348823 UTC自然释放；实际游戏1002项检查与独立只读191项核验分开记载。

本场沿同一finite27构建6c1a、新Client61e83fa0，未重编Client或Host。前驱是基础三根的972检查独立场，结果17e585；本场结果babb6d。两场不同manifest、不同存档路径/inode/字节，原基础场终态至本场Host启动实际间隔285.314984秒。额外只读关联核验85项，不并入任一游戏检查数。

- 默认Saved剑0/2/14219，none装备分支，槽0/1/2对应白、灰、黑兔。
- 2343：Damage50，白兔50→0。
- 2344：真实Miss0，灰兔104保持；未重试。
- 2345：Damage372，黑兔2415→2043。
- 每技一次原HUD Down、一次Cast；三个真实地面Down→Move→Saved停点。9条CombatTest回执＋3条Move属于战斗阶段，注册/建角等另计。
- MP70→67、Stamina100→97；后两次各一次反击，玩家HP3000→2998。
- 142条输入观测；原图UI_Skill:luo_lei、UI_Skill:xuan_feng、UI_Skill:feng_lei_zhou从技能页到HUD同ID对应，各七项策略门通过。
- 全49件库存守恒，三种药各990、Uses0；正常返城/登出、Client/Host双自然exit0。

原GS三项最高等级均1、weapon mask4/type2、射程600→6.0保持。原SpecialStateLimit均为空列，不按数值0伪造；原UseAR、Retrusive、打断率和间隔及2346/2347/2348/2349子链未由当前NEW单impact代理恢复。2345保留独立根身份。本包无生产或QA改动，不声称原动作FX、像素、听觉或最大射程边界已经验证。

两场分别完成原九buffer停机读盘，以及3对Client、14对Host PE/PDB的前后全身份核验。TWO_BATCH_AGGREGATE.json由只读工具重新消费两份完整证据，检查同一实际producer、独立存档和严格前驱间隔；它没有将两场改写成一次运行。

有限27能力及纯456/两份admission随基础批发布，原基础批的26历史快照保持不变。本包只新增进阶3项真实观测，使历史累计29；其中27项属于当前有限策略，另2项为历史35/36。1245来源、136代理、27能力、29历史实际ID仍须分别理解，完整原版全技能还未完成。

RESULT.json、CAST_AND_DURABLE_EVIDENCE.json、IDENTITIES.json和BOUNDARIES.json提供脱敏机器摘要；不会公开账户、角色、操作标识、私有存档或原日志。复现参数沿已发布tests/CombatTestSkillBatchManifest/README.md，选择kunlun-advanced-three.json并使用全新输出/存档。
