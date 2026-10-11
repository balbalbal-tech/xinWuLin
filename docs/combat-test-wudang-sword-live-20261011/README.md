# 武当三剑：原控件真实测试

本次新隔离存档完成 GS128 未央剑法、GS129 柔云剑法、GS130 烈焰剑法的真实测试地图105流程。696项游戏检查和六个执行阶段全部通过，Client/Host双端自然退出0，最终释放于2026-10-11 21:03:38.100246 UTC。187项独立只读审计另列，不与696相加。

## 实际结果

- GS128，1级、槽0、白兔：Damage50，目标HP50→0。
- GS129，1级、槽1、灰兔：真实Miss、Damage0、目标HP104保持；灰兔实际反击1点。
- GS130，1级、槽2、黑兔：Damage372，目标HP2415→2043；黑兔实际反击1点。
- MP70→69→68→67，体力100→99→98→97；角色HP3000→3000→2999→2998。随后正常返城、登出。
- 每项各一次原HUD Down及Saved施放，没有为命中重试。三次目标选择和三段普通移动保持原当前身份、导航、LOS、射程及同sequence Saved停步门。
- 9条CombatTest命令加3次Move，共12次测试战斗阶段变更。注册、建角与会话操作另计。
- 使用实际Saved默认剑0/2/14219“无我道人之四象法剑”，装备槽2、weaponType2。none分支没有背包装备请求，授权物品之后的变更数为0；49物品实例、44占用背包格、5装备、20空格保持，三种药各990、使用次数0。
- 共91条手势记录，3次HUD Down、3次ground Down和3次目标选择Down均有完整证据。Main/Adventure/Station/UI所有者树释放、连接关闭、加载静止及3帧释放等待均通过；没有另称逐视图生命周期全部观测。

## 原图和现行代理边界

三项均有自己的原专属图标：128对应UI_Skill:wei_yang_jian_fa，129对应UI_Skill:rou_yun_jian_fa，130对应UI_Skill:lie_yan_jian_fa。每项原技能列表、详情与HUD使用同一个技能ID，七项图标政策检查各通过一次。三项originalControlAndIconBound均为true，未借用其他技能图标。这里证明实际控件和纹理来源/引用，没有截图或像素审阅。

原GS三行属于Faction13/Route14，WeaponLimit4，UseRange600；当前按既有比例使用type2剑和6.0射程。本批只在近点施放，没有测试最远边界，也没有以另一份客户端字面范围5覆盖GS范围6。

当前是既有136项主动根技能的NEW单impact代理，每次MP1/体力1；本批没有修改Host规则。原子技能252/253/254、导弹及派生链、原打断率和时序、原技能动作/FX与声音尚未接入。这些子技能仍被严格loader拒绝，不能凭本次Damage或Miss称原版完整还原。视觉证据限Saved回执水位及旧效果不重播。

## 新构建及读盘身份

先完成新的四阶段producer：纯389项、完整Client编译及精确ab066 manifest零业务变更准入。随后本次六阶段实际流程使用该新Client DLL：9a247d43599019c88b18cee29a8d9c1e3541a8bd38a344bd2cd3cf66a9da421c，MVID2fb323e5-32dd-4f6f-87ba-05170e211405。

532份绑定C#源与523份实际编译手写源分别记录；3对Client/Shared/纯项目PE/PDB及14对普通Host PE/PDB前后逐字一致。Client源闭包包含main c9df已发布的38R2独立组件，但本轮没有重跑该组件的原生探针。普通Host仍为已核的v1闭包，被动v3编译失败仅作为前一个SDK槽的已释放事实，未复用其产物。

自然停机后消费同九份实际字节：存档、操作围栏、Client结果、手势、控制器观察、manifest、来源索引、覆盖数据、物品目录，消费前后SHA一致；零变更准入身份另钉。没有冷重连、全战斗账本重放或新原生视觉结论。体力来自实际Saved观察与固定规则，持久战斗事件没有单独体力字段。

## 复现

仓库中的tests/CombatTestSkillBatchManifest/README.md列出纯389的显式离线配置build与四输入命令。运行时manifest为tests/CombatTestSkillBatchManifest/manifests/wudang-sword-three.json；先用既有CombatTestSkillBatchLiveProbe的COMBAT_TEST_BATCH_VALIDATE_ONLY=1入口做零变更准入，四个来源路径及Client DLL/PDB必须固定。实际场再使用全新隔离Host存档、同一Client和原控件场景，保持单次意图、原资源门与有界清理。每次复现产生独立证据，不能替换本次原记录。

本目录五文件不含账户、角色/操作/地图代次标识、原始存档、原始日志、机器路径或二进制。1245学习条目、136代理准入、18项有限执行能力及累计20项历史实际技能是不同口径；20包含当前finite18之外的35/36。本次仅新增128/129/130三项实际观察。
