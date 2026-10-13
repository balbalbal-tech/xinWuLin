# 嗜血 GS2452 原动作呈现候选

原版链：GS2452 → client12077 → level12095 → cast1035；cast的原名虽为阳炎刀，但配置是嗜血的明确原关系。stage [0,366,633,0]，Cast366ms，Channel lyza@0，原名义结束999ms，曲线和StopTime1s。原effect1989为Cast阶段Attack。GS weaponMask2048/type11，不能使用阳炎刀type3。

## 本次实现

仅新root使用一个小descriptor。复用已验证skill_mj_1003男女曲线读取与123轨/41路径，不修改阳炎JSON、不继承其2458/11926身份、633ms或无声配置。descriptor严格验证原level/cast、时序、体型、声音与武器证据。现有七个动作profile及其他旧呈现入口保留。新姿势数据引用原轨道，明确不标成阳炎技能。原lyza8779B从已在本地的官方ZIP窄取并核原blob；声音只在Saved动作owner的Channel0ms播一次。

新增NEW策略：保持原1x完整动作至1s后清理，不把999ms表结束当成原曲线截断；已有Saved单次代理伤害仍权威，只延后受击/死亡/飘字呈现到366ms。取消/换图/节点退出/新动作接管复用原租约与去重；新descriptor绑定保留target generation以清理Cast之后仍活动的声音/动作。

Ready/Go/Hit/missile及hit音在根表为空，不补造任何FX。GS2456派生、原吸血/光环/连招/Lua、速度和网络stage覆盖不在本次原动作呈现内，未宣称完整玩法还原。m2/w2未接入。

## 验证边界

独立overlay与最终大须弥overlay精确preimage。8项离线源字节/全曲线/身份/音频/最小差分检查已通过。Host与client增量编译均0警告/0错误；ShixueNodesProbe原生101项通过、退出0，覆盖两体型实际骨架123轨、366ms与lyza、旧阳炎633ms/无声、Saved/Miss/replay、粗帧、接管、死亡/退出/target generation取消与相邻profile。Dummy音频只核播放状态，不代表听感。退出日志有ObjectDB实例泄漏警告；无崩溃，不将其隐去。不等同真实UI/TCP施放或像素/听感验收。无全套20stage、700MB副本或PDB打包。

## 用户本地三步验收（编译小测及提交后）

1. 使用已适配男1011或女10212角色，在原明教法王基础技能第3行学习/选中嗜血（client12077），装备服务端认可type11武器，选训练目标。
2. 单次施放：确认原skill_mj_1003动作和一次lyza；受击/飘字在约366ms，动作约1秒回待机，不应出现额外Ready/Go/Hit形状或二次扣血。男、女各看一次。
3. 再施放并立即换目标/切图或让新动作接管，确认旧音/姿势不悬挂；重新进场仍可施放。视觉或听感不符时提供场景与截图/录屏，不能据此补猜原资源。
