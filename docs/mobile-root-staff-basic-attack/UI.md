# 同目标再次点击：锡杖普通攻击

基线为已封local160。首次点击或更换目标只选中；再次完成同一当前目标的左键按下、释放，才请求一次普通攻击。复用原专用Can/Try入口，不读K选技、不新增菜单或按钮，没有自动连击、靠近或停步排队。

## 实际能力与装备

服务器独立StaffBasicAttack能力和定义确认后，真实slot10锡杖1010选择GS6/display11277。当前男1011使用原1021默认动作是明确的NEW测试适配，不称原职业学习或默认技能规则完整恢复。空槽GS1、飞鱼手GS2、戒刀GS3仍由各自已确认能力选择，K13不参与。

新requires_real1010拒因只提示按I/F4换上锡杖或卸下武器、等待同步后再点目标；独立杖能力不授予刀或护手普通攻击。旧连接的具名拒因保持原有提示，装备未知只提示等待同步。

GS6为0MP/0Gas，原阶段0/500/433、源动作键尾0.9333334秒/serialized stop1秒；本域NEW正常收尾及独立频率1000ms。初始准入按GS144/NEW32为4.5米，不能据此承诺命中。原Core1的5×5格遍历只在本域最初选中的单目标内判碰撞，不是群体攻击。Ready/Go/Channel声原空；正伤声依真实176，未闭Hit依赖不伪补。

生命、移动、pending、GUI、双creation、装备交易和频率门全部由既有路径保持；拒绝只提示，不乐观播放或重发。

## 本次最小变更与检查计划

Business仅增加一个新拒因映射，原手势/身份/提交代码不变。原UI场景保留439检查，再加2检查：新拒因不提交、保选中且不承诺其他独立武器；确认后必须新手势，只请求一次且K不变。原同场景实际441项自然通过。

节点用真实viewport按放、SourceClickGesture和同一生产Dispatch适配器，拾取身份与准入结果为合成前置，不冒实际换装、世界射线或像素验收；真实装备/能力/GS分派归Networking consumer，Core1/伤害归Host。

沿原28资源与scene，无新增资源。原静态候选完整保留，本终稿只改说明。

## 实际验证

客户端首链consumer489、Godot编译0警告/0错误、短actor25及同DLL原UI441全部自然exit0，生产/fixture零运行修订。UI无WARNING/ERROR；actor退出ObjectDB警告单独保留。实际联合36叶以mobile-root-staff-basic-attack-host/JOINT_FILES.json（b98758e0）为准。

实际Csc926项=923作者源+3生成，本Business和QA逐SHA实编；本3叶/28原前置与完整post回核无漂移。原状态行rect(459.04498,283.38983)+(217.5,62.5)在960×600视口内，visible=true/4行，仅该节点几何证据，不扩成全窗口像素验收。没有另跑PS或UI/SDK。

固定证据：mobile-root-staff-basic-attack-client/CLIENT_VALIDATION_RECEIPT.json（5c373cb79ce6905ac2d098b65697a612301e6411f0778de21fe91ca97b8afc91），validation/first/ui-node.log及.exit，ACTUAL_CSC.json（58b8bedc）。同DLL SHA256：593e14c48d8b271c6bd2a561e1620f3e1af6735587111882aecc587e4c34e5e1。

