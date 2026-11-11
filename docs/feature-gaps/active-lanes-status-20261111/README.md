# 原版功能差距增量：技能、NPC任务、地图、装备

核对日期：2026-11-11。当前实现固定在 `1a1a5d288a5a1f890e02173223e33e868efef794`。本轮是原版源码与当前源码的静态对照，未运行编译器、Host、游戏、原GS或业务Lua。历史组件检查只按各报告的实际范围引用，不充作本轮测试。

本文件补充 [FEATURE-GAPS](../../FEATURE-GAPS.md)，不替换其历史正文。每项分别列出原版依据、当前NEW规则、已经接入的源码、组件证据和仍缺的玩家流程。

## 1. 文档与分支核对

正式主文档为 `docs/FEATURE-GAPS.md`，当前blob `3fcfd7039a9eb121ba2472b94be4ccb9803f72d3`，704,580字节、4,000行。其文首最新索引仍停在11月10日 `495f08c00`，不能代表下面列出的11月11日进展。

- `cloud/feature-gaps-social-boundaries-20261108` 的当前tip `ddd740f3` 已是本次main祖先，比较结果ahead722/behind0。
- `cloud/feature-gaps-lobby-audit-20261108` 的tip `350c41be` 尚有2个分叉提交，merge-base为 `b40e2c8`。9个差异路径包括旧32行FEATURE-GAPS及lobby-boundaries/map-authority审计。当前main没有这两个同名目录；不能直接将旧主文档覆盖新全文，也不能仅因分支未合就认定每条结论都没有后续等价材料。逐路径清单见 [branch-status.json](branch-status.json)。
- 本增量只增加新截点和精确来源链接。历史来源材料、失败记录与未合分支保持原样。

## 2. FG-SKILL-20261111：先闭合玩家施放链，再声称原技能恢复

### 原版依据

- **已学与槽位。** [SpellChoseForm:47–79](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellChoseForm.cs#L47-L79)先读 `allSpellLearnInfos` 的 `spellLevel + extLevel`，未学则隐藏；选择产生本地UserChangeSpell事件。[SkillGroupSlot:74–88](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SkillGroupSlot.cs#L74-L88)还要求实际SpellPrototype和安全区资格，之后才ManualPressSpell。目录条目、图标或本地槽位事件不能代替服务端学习授权。
- **资源。** [Hero:939–954](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Hero.cs#L939-L954)分别用固定HP/MP成本、最大值百分比、SpellModifierInfo和向上取整检查施放资格。这是原客户端消费者证据；本轮没有证明服务端借记、失败回滚或跨系统原子性。
- **冷却。** [SpellCooldownInfo:22–33、68–101](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellCooldownInfo.cs#L22-L101)从包读取RecoveryTime、StorageMax、elapsed、MoreCount及修正；再消费Hero字段14/13，按剩余时间和储存数判可施放。300ms前摇与750ms普通攻击间隔不等于这条原充能恢复链。
- **GS学习与有效等级。** 已有[玩家等级来源审计](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/feature-gaps/gs-skill-owned-level-consumer-20261110/README.md)证明HaveLearnedSkill依据拥有槽，GetSkillLevel(true)与升级成功后getter(false)读取不同byte。Player cap、有效等级更新、升级副作用及持久化仍未完整闭合，不能直接映射为Unity两等级字段或套用NPC有效FF。

### 当前源码与NEW规则

1. **v1准备普通攻击已经有源码入口。** [客户端:36–70](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/client/Business/New_ConfiguredWorldMain.PreparedStrike.cs#L36-L70)明确2准备、3请求取消，状态文字写明“300ms准备，非原版技能”。它使用63071/63072，最终沿已有AttackOwned结算，不是另增原701伤害。[服务端:145–169](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/New_ConfiguredManualLevelCombatSession.PreparedStrike.cs#L145-L169)将不确定结算锁住，不自动退款、取消或重试。不得沿用旧文“Host/UI尚无任何接线”概括当前状态。
2. **观察式v2的服务端已有路由，客户端完整接线仍缺。** [Host:227–228、690–701、823–839](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/New_ConfiguredWorldHost.cs#L690-L701)有显式协商、63073/63074、普通更新后的Advance和既有伤害后续发布。相同固定提交的[Main接收switch:194–209](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/client/Business/New_ConfiguredWorldMain.cs#L194-L209)只注册v1回复；当前准备partial也只有v1状态机。此结论限已核的真实Main入口，不能写成所有分支都没有v2客户端。
3. **14与22不能互换。** [v2 owner:208–224](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/New_ConfiguredManualLevelCombatSession.PreparedStrike.cs#L208-L224)硬性要求schema14。[启动解析:74–80](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/New_ConfiguredWorldEntry.cs#L74-L80)在显式22模式下拒绝prepared/observed组合。因此Host5/Shared3的22源码发布没有自动带上技能链。
4. **Store21历史候选尚未恢复为可审阅产物。** 本次已读主文全文未出现Store21、Store21-on22、schema21。旧第38行确实记载11月10日v2 Client15/61、原生窄接线54等未发布候选，但没有给出能在本轮取得的具体包。本次固定Store/Online文本及相关分支名检索未找到Store21包，故不把“未找到”写成“从未实现”，不复用旧检查数证明新的重建产物，也不把Store23掉落当成Store21技能恢复。

### 组件证据与关闭条件

旧v2组件证据属于旧候选，不证明当前Main、当前Host、TCP与玩家按键同一次组合通过。11月11日Host源码编译证据也没有运行Host。完整Client的既有OOM结果仍是失败/停止，不因窄编译成功而改写。

先补一条实际可达的、显式NEW的schema14施放流程：协商 → 当前生命/目标/位置绑定 → 用户准备 → 取消或单次结算 → 完整权威状态。分别验收移动/死亡/换图退休、取消与到期竞态、重复/乱序回包、确认丢失、Unknown保持锁定、任务击杀与反击后续。原技能学习、MP/气值、独立/类别/充能冷却和技能效果身份另列任务，不以NEW零资源准备槽自动关闭。

## 3. FG-701-20261111：有限701已走到NPC安装，仍非玩家原技能

### 已恢复范围不能倒退到旧停止点

较早 `gs-owned-original-skill701` 文档停在Lua lookup，后续[有限cache](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/gs-owned-skill701-cache/SCOPE.md)已完成真实原脚本查询、规范化、loaded和cache顺序。再后续[NPC安装报告](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/gs-npc-original-skill701/SCOPE.md)已将同一held KSkill安装到真实held NPC：

- 原表701/L2/权重100；row663、index662由真实表派生。
- ValidObject456经原分支规范化为0x721c8，先loaded后cache。
- 同一NPC槽1、base2/effectiveFF/flag1；原null-Player路径signed min(-1,2)转byte为FF。当前[安装源码:27–75](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server/GS/NpcFreshConstruction/Recovered_HeldOriginalSkill701.cs#L27-L75)保留该值，不能改成2或当作玩家上限。
- cache和NPC分别拥有生命周期；原容器的部分实现使用明确NEW的托管适配，不称完整原内存结构恢复。

本轮重新取得原 `gs@5988037` 的[npc普通攻击.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/%E6%99%AE%E9%80%9A%E6%94%BB%E5%87%BB/npc%E6%99%AE%E9%80%9A%E6%94%BB%E5%87%BB.lua)。连接器转码文本在内存还原GB18030后，936字节、Git blob `4960409a88bb3f69334567ae7d5e0c1b6547aec7`及SHA256 `d1268abb96fafe4421ee35e99638f91aef20c71d8dc86b0960b84532a32b4f5f`吻合。脚本提供damage_life和等级因子；这不独立证明最终伤害、玩家拥有701或技能已进入当前场景。

### 当前真正开放的差距

有限NPC安装报告仍停在e09e6f选择边界；command3、RNG选择、实战和默认普通角色没有由该包接通。原Player学习分支不能借null-Player样本补全。后续先明确技能ID/等级、真实所属对象、选择与动作分发，再接效果与命中事务；不得仅因loaded=1、有技能行或能调用有限cache就开放玩家施法。

该批历史8项运行检查只证明报告中的有限对象/安装/生命周期。本轮未重跑Lua、原ELF或NPC运行。

## 4. FG-DAMAGE-20261111：来源算术已接，输入仍有明确NEW域

[SourceDamagePolicy:11–36](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/All31Combat/core/SourceDamagePolicy.cs#L11-L36)实际调用来源对齐算术，但明确使用：

- 未装备基础攻击25，命中100、闪避1、系数10/10，命中率夹在5–95。
- 防御、穿透、五行、暴击、命运及调用者修正等取NEW零值。
- 概率种子从前根与目标身份SHA256派生；装备外部取样也使用NEW种子域，不声称原生RNG。
- 除实际目标HP外，所列角色输入标为 `InputOrigin.NewTemporary`。装备贡献来自实际持有实例，但不因此得到完整原角色属性。

[TrainingDamage:31–46、52–62](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/All31ManualLevelAggregate/store/TrainingDamage.cs#L31-L62)已从当前root、装备、lease/journal和目标姿态捕获并复验binding；不能再写成纯显示或固定假扣血。另一方面，来源字段、算术顺序与权威保存分别成立，不等于原属性生产者、原双随机域、全部技能伤害/状态和原平衡完成。

关闭条件是逐项接入真实原属性来源及其重算/撤销消费者，保留未知输入拒绝；再验证实际命中/未命中、伤害落盘、冷却、生命与技能效果的同一事务身份。不能通过把NEW标签去掉来完成移植。

## 5. FG-QUEST-20261111：1267源码推进与原任务协议分开

### 原版与NEW边界

[原GameSession:512–553](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L512-L553)中交付126、对白161/162/163、PlayExplorer363是不同请求。[原Hero:875–896](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/Hero.cs#L875-L896)以MAPID/TID及XYZ三维距离判断Guide区域，默认1.5且边界等值通过。该客户端资格不证明原GS363处理器。

既有FEATURE-GAPS的FG-GUIDE-001至003已区分1267–1269的PlayExplorer条件、NEW显式Visit、对白Cancel与真正任务放弃125。原chance0字段未证明通用概率语义。当前[Default1267Fresh:8–27](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/All31ManualLevelAggregate/store/Default1267Fresh.cs#L8-L27)直接标注 `NEW-guide1267-deterministic650-once-v1-not-original-chance`，独立fresh-only schema22，与默认六任务共用经批准的权威根。

### 已发布与未关闭

`1a1a5d2` 已发布Host5/Shared3及[专项报告](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/qa/schema22-host-shared-preparation-20261111.md)：显式22协商、1267会话、Equipment/Manual同根协议和死亡关联拒绝。默认14不改，未发布Client Main/UI。源码与原冻结编译产物身份已核，纯1267组件194、Shared/纯Client状态及99组装备wire向量各按自己的范围成立。

当前[Host session:29–61](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/ReviewedGuide1267/NewDefault1267HostSession.cs#L29-L61)仍可能在历史任务、冷重连、死亡/换图后只读；普通复活不自动补齐任务owner重新绑定。完整玩家选角、四页对白、接取、合法到达、交付650、权威HUD、死亡复活和冷恢复尚未验收。原服务端任务解释器、放弃/费用、概率/奖励经济链也继续开放。

## 6. FG-MAP-20261111：来源目录、素材、加载组件和玩家切图四层

[原RoleMapForm:231–265](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/RoleMapForm.cs#L231-L265)依spawn.map_id、非placeholder、CharPrototype.isShowMinimap，再以spawn.entry联MapNpcshow，并按inorder排序。不能把MapNpcshow.mapid当这条关联键，也不能把757条/79图目录项当全部可交互NPC。

`8010616` 的[Map8专项报告](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/qa/map8-material-player-status-20261111.md)已明确：

- 4个核心文件与382PNG共386文件、29,239,752字节的实际字节/结构核验通过。
- Map8到达点115与出口234位于同一静态导航连通分量。
- 尚未证明真实Godot MapLoader装载/卸载与画面，尚未证明Map25入口283 → Map8 → 出口234返回Map25的实际玩家流程。

后续141/142输入的独立加载组件编译及观察代码审查只推进组件准备；本增量未据此声称运行了引擎。其旧137生产基线也不是当前main Shared22整包。真正关闭切图差距仍需匹配的当前客户端/服务端、默认完整资源、门户准入与名单确认，不能用静态连通替代真实行走或回滚保证。

## 7. FG-EQUIP-20261111：当前装备/升级与原属性重算分开

[原ItemStorage:693–721、742–751](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ItemStorage.cs#L693-L751)穿卸只发送请求，属性更新包之后才通知OnItemPropChanged。当前已有训练1009同根Claim/Equip/Unequip和每击重读来源binding；原说明、图标、耐久文字或物品可查不授予使用/穿戴权限。原服务端完整CanEquip、属性/技能modifier重算、耐久与经济规则仍需分别闭合，沿用[权威来源审计](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/feature-gaps/default-equipment-authority-review-20261110/README.md)而非重复生成占位结论。

`6fc34c4` 已修正默认14升级ViewModel的一行TrainingSchema，真实reducer/Project/ViewModel/Shared的基线217与候选299专项检查通过，见[报告](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/qa/manual14-ui-contract-main-20261111.md)。服务端回包为构造夹具，没有运行完整Main、Host、Store或真实升级，不得写成玩家升级旅程已验收。

`1a1a5d2` 的显式22装备/升级协议是另一批源准备，默认14死亡回复问题没有在该批修复。当前14修复不可被旧22 ViewModel整文件覆盖。后续死后关联回复、复活恢复和未知结局分别等待精确源码与玩家链验证。

## 8. 掉落进展单列，不代替技能战斗

Store23的普通死亡→offer→拾取及 `96fff828` 两份回执源码已经发布，[实际Store/Core回执小链](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/qa/store23-receipt-lifecycle-20261111.md)包含一次合法miss、同根死亡/复活与丢回复对账。它只推进有限存储模块，不是Host/wire/UI玩家掉落功能。

map3/prototype1184死亡给1个31827箭簇是明确NEW确定规则，不是原掉落表/概率；训练1009与任务claim分开。原始小链、portable replay、回执生命周期各按自己的输入与报告计，不相加为全项目场景数。此成果不关闭玩家技能学习、施放、冷却或原701动作链。

## 9. 本轮核验与下一次维护

- 原客户端SpellChoseForm、SkillGroupSlot、SpellCooldownInfo、RoleMapForm四个完整文件的Git blob与SHA256重新计算吻合；原Lua转码还原单列。Hero/GameSession/ItemStorage按明确行段读取，仅声明返回blob身份及片段证据，不声称整文件字节已复验。
- 当前源码均按固定main读取；逐项链接、blob、行段及片段见[evidence.json](evidence.json)。GS反汇编地址/有限模块历史运行来自已有固定审计，本轮未重新读取原ELF或重跑历史验证。
- 全Host现有编译器exit0与独立静态身份接受，不抹掉两次监督窗口失败，也不等于运行Host；45项Content仍缺，冻结Host不含后加两份Store23回执源。完整Client已有OOM，当前无完整玩家验收。
- 下一次主文维护必须先核最新commit，再更新“源码已接/组件已验/玩家未验”三列。技能线补实际施放链；NPC任务、地图、装备各自继续实现和验证；独立差距线持续追原版输入与消费者，不以内部测试清单替代原版对照。

