# Root 两药：有界库存与原子使用账（163 实测终稿）

## 当前状态

作者来源基161，集成前驱162仅启动收据 UTF-8 修订，无本写集交叉；本批163。联合 fourth 编译0警告/0错误、TCP自然exit0；109总检查已含12同Gate及8私有组。作者4个生产叶与helper均为首锁原字节，零运行修。复用原 MobileBladeCooldown 项目，SDK 由整合者统一安排。既有 Root 存档以 RootMedicine=null 表示未领取，不强制新档，不改 catalog18、13技能或普通攻击定义。

## 原源与 NEW 许可边界

固定 usable.txt（115583字节，SHA256 3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7，Git blob 55597aab9f4d748a925bdc056cccb6c22c6d3dcb）。原行索引119：续命丹 GS(1,0,42)，maxStack99，SourceGrade7、cooldown3240、effect199、立即生命60%；索引122：无常散 GS(1,0,45)，maxStack99，grade7、cooldown1080、effect198、立即内力60%。两药原weight0/price1。沿已闭两个源reader逐字段复核，不运行旧GS。

原HP 713F58在本范围先乘60再有符号除100；MP 714216同样先乘后除，增量都截到实际缺口。独立Root入口精确105/110，故HP最多+63、MP最多+66。旧max100算术/准入不放宽。HP0或已持久死亡禁止任何药；HP药不会复活。

本片 NEW 封闭测试配置把未承接 native 槽的 PK5fd8/5ff0、override68f4、attr9b 置0，并将这些规则与原源SHA绑定到药owner ProfileSha256。只准现Root身份/属性域、实际FightState0/Party null、无旧Practice或学习/特殊状态owner。原grade7保来源，不冒角色等级门；物品 RequiredLevel0 是显式NEW库存映射。原正3240/1080只在上述NEW普通非PK、override0、无特殊状态域跳过；不凭表值造180秒/60秒，不声称native PK/状态槽已完整恢复。超出已闭域拒绝。

## 一次供给与真实四栈

玩家显式领取一次HP100及MP100，合法拆成99+1，每种总100。原真装备instance1/2/3及owner保持；新药instance4/5为HP99/1、6/7为MP99/1，sourceGeneration1。WireGuid与Serial分别取0x67/68/69/6a高字节加character低24位；显示34501/34511属于现已标NEW映射。

从当时实际背包选前四个空槽，一次冻结并持久保存；不足四空槽不写。没有固定6/7槽假设。NextInstanceId一次4→8，耗尽后仍8；同栈身份和槽不因重登重建。每次真88只减1，99栈使用后98；1栈用尽移除真实物品和bag占位，保历史receipt。冷开/选角不发药，所有200次用量有界且收据不截断。

供给receipt有operation/hash、character/generation、movementSession/map、服务器时间和player/actor/metric提交revision。Use receipt冻结完整before/after item、HP/MP双资源、精确上限和各revision。原88没有序号，Host以独立2967意图授权、当前scope/真实item/revision一次permit，随后真88做最终capture/提交；许可过期/离开/死亡撤销。相同operation/hash重放只返已有receipt，首次失败/满值/死亡/pending/stale不减药。

## 同proposal与冷核

新 StoredMobileRootMedicine 仅嵌metric。供给和使用都在未发布proposal中一次修改真实inventory、player.Hp/Revision、actor.Revision和metric.Resources/Revision；Host写盘并发布后才apply已验证typed resource lease，随后原102或109/103、85、89与最终receipt。

药owner Revision=1+Uses.Count。cast-owner、概率/外部RNG owner、Gas及其revision、装备owner、NPC反击账不变，因此原ordinary/GasSupply事件精确revision式不加medicine事件。三个必要库存校验锚点只为exact四药ItemShape开窄例外；普通库存和三武器资格继续独立验证。冷开完整重算每次60%恢复、栈计数、一次供给、源/profile身份、scope、时间与严格递增提交revision；资源当前值允许其后合法原idle/战斗变化，不拿旧receipt最后HP覆盖当前HP。

## 有限验证计划

沿现双TCP原项目：两端真实入场，旧null药账无自动发放；显式供给BeforeReplace失败→真实一次四栈；source46至多两次自然施法取得MP缺口，单28732真实正反击取得HP缺口，离场再入停止反击后各使用一次HP instance4/MP instance6。核授权→原88→数量/资源/FIFO、重放和无授权88不二耗；同Gate核其它资源与账域；实际同save冷启保98+1各99，不新consume。

Run(snapshot,id)八组使用Gate内不可变真实快照。首组核实际供给及两次99栈使用；其它明确为私有clone：原60%/截断/夹取、重复/冲突/一次领取、旧null/容量原子拒绝、1栈耗尽删除、满值/stale/已证源致死后两药拒绝、pending/冷篡改、跨账域不变和状态超域拒绝。clone已知seed仅制造私有死亡负例，不代表真实死亡或live强命中。真实链结果如下；私有负例不冒实际客户端用药、死亡或200次耗尽。

## 实际 fourth 与历史失败分期

实际证据根 `mobile-root-medicine-host/validation/fourth`。递归求值69项目/1336输入；33联合候选、13运行输入、3外部配置、34前置、25配置探针。Host build.exit=0、tcp.exit=0；POST与作者再次独立逐项读回均零差异。109是包含12同Gate和8私有组的总数，不另加20。

- 首次显式供给在双方真实map8入场后。BeforeReplace具名失败无owner/库存半发布；后一次成功才发4个真实102，instance4/5/6/7落实际slot2/3/4/5，99/1/99/1。不同operation不能再次领取，NextInstanceId永久8。
- 仅一次真实46耗8MP、0Gas，自然hit107；目标1440→1333。一次真实701反击在elapsed1035ms造成8伤，角色103→95；没有实际死亡、复活或强制seed。真实Leave/reenter停止此engagement后才用药。
- HP instance4实际99→98，HP95→105，MP95→95；随后在实际105满血状态用当前98栈请求被拒，不耗药。MP instance6实际99→98，MP95→110，HP105→105。两次都由原88消费，每次先109再85、89及最终2969，资源与同instance数量相符。
- 相同RequestId/operation重放返原receipt，不重授权、不再88、不减药；无授权的重复88也不消费。剩余HP98+1、MP98+1，各99；药owner Revision3。原角色Gas10/revision1，cast-owner及该角色概率/外部RNG与NPC账在三次药提交时均同Gate不变，观战者私态没有药记录或资源修改。
- 供给和每次使用各4条实际同Gate检查，共12。玩家唯一46根仍castRevision4、概率owner5抽/外部2抽；恢复药没有新增技能cost、冷却或任何RNG抽样。HP/MP以各receipt当时真实值核，后续合法idle不伪造为药效。
- 实际关闭Host后同save冷启并登录，保留一次grant、两次use、四真实栈、HP105/105与MP110/110；无102/103/109/89/2969历史用药或发药重放。
- 八私有组完整通过。1栈耗尽的103对应逻辑、容量拒绝、pending/stale、死者两药拒绝和源/profile篡改均为不可变clone，不声称本实链实际消耗1栈或实际死亡。clone已知hitseed仅用于源有效的死亡负例。

历史自然终态全部保留：first test build1（Program184 CS8602），未TCP；second build0/TCP134在首次Auth medicine capability断言，未创建/用药；third build0/TCP134在client `root_medicine_ack_order`，当时实际HP95→105与99→98已持久提交，尚无MP用药/helper/cold通过。fourth才完成本段全部实链并自然0。

Host修订分明：一次Program nullable修；Auth/Resume当前cap赋值顺序修；第三失败后加有界药包诊断，并补已协商RootMedicine的owner85出站门。第三当时未捕获CreatureKnown，不能把静态85门缺口宣称已观测的唯一失败原因。作者4生产/helper零运行修。各阶段原log/exit/POST保留，客户端独立consumer/Godot/UI结果由对应收据记录。

## 精确身份

- 作者原6清单：SHA256 `c8a50025b7f495dac823824203f653b343503256470b7f810149aba88ae34acc`。
- 原源pins：SHA256 `f42f5cdf9f9c7827442be3c7a1ae38fa0df55416a9800df589fe320e77080b16`。
- 第四实际输入：SHA256 `7dc7af66026677fa713693fcf04852da280e95cb4af08fbd1fdb36f47a600fa1`。
- 第四POST：SHA256 `364be49b6c4a22b3ce0c5627ea2f51fe3fe09f7f54982c3b28294fc5fb840cb6`。
- 作者独立逐项读回：SHA256 `9858acdcd5c846b0fbc0ef057c7fe0037f83e93eec658d79c8661e1566e5d578`。
- 第四build.log：SHA256 `35689ea04cb2c9e9355598706bdc34cd3b7a436672fb812603bfeca4dfd2dd57`。
- 第四tcp.log：SHA256 `fa90f9e60fd6ec3f9ec7677e3c87525ba3fd0713b273c30afe1c7bccb3c8c867`。

最终仅此LEDGER单doc后像，原受测overlay及其余五叶保持；不额外运行SDK或修改活动checkout。
