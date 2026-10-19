# 同目标再次点击：飞鱼手普通攻击

沿已封157的同一普通攻击入口。首次点击或更换目标只选中；再次完成同一当前目标的左键按下、释放，才请求一次普通攻击。K所选技能不参与，没有自动连击、靠近或停步排队。

## 已确认装备与提示

- Networking按服务器独立普通攻击定义和真实slot10选择：空槽GS1/display11001、戒刀1001的GS3/display11017、新能力确认后的飞鱼手1005的GS2/display11001。界面不因相同display11001把护手称为空手。
- 本次GS2是NEW男1011使用原1031默认动作的测试适配；不称原职业学习或完整默认技能恢复。0MP/0Gas，初始范围3米、独立频率与正常收尾1067ms；准入不保证命中，仍由真实Core74与碰撞规则决定。
- 锡杖1010默认普通攻击仍未开放。收到新requires_real1005拒因时提示按I/F4换上飞鱼手或卸下武器，等待同步后再点目标。旧服务器的空槽或仅戒刀拒因保留原提示；装备未知只显示等待同步。
- 死亡、移动、pending、GUI、双creation、装备交易及频率等原门保留。拒绝保持选中，不乐观播放或重发。

## 本批最小范围

Business仅新增一个具名拒因映射，原真实按放与提交决定代码不变。原UI场景保留437检查，再加2个有限检查：新拒因不投递且保选中；确认后仍需新真实手势、只投递一次且K不变。同一原场景实际439项自然通过。

节点使用真实viewport按放、SourceClickGesture和同一生产Dispatch适配器；拾取身份及提交结果为合成前置，不冒实际换装或世界射线像素验收。真实装备/能力/GS选择与请求编码由Networking原consumer覆盖。

沿原28件前置，不加场景或资源。静态revision2原件保留，终稿仅更新本说明。

## 实际验证

正式前驱为local159（启动阶段提示）；两C#作者前像仍精确local157。实际联合31叶以客户端第二阶段ACTUAL_JOINT_FILES.json（0f6e2970）为准。

- 客户端首阶段在原consumer编译发现局部变量重名（exit1），尚未到Godot或UI；原日志保留。仅该consumer具名修订后，第二阶段consumer455、Godot编译0警告/0错误、短actor26和原UI439均自然exit0。UI生产及本QA没有运行修订。
- 原UI第一次实际执行即439/0，使用第二阶段同一DLL。实际Csc925项=922作者源+3生成；本Business与QA逐SHA编入。UI日志没有WARNING/ERROR，actor退出ObjectDB警告单独保留。
- 原状态行实录矩形(459.04498,283.38983)+(217.5,62.5)，960×600视口内、visible=true、4行。这是原节点几何记录，不扩成所有窗口尺寸或像素验收。
- 自有3受测叶与原28前置回核同，完整编译输入post无漂移。未另跑PS、SDK或UI节点。

固定证据：mobile-root-glove-basic-attack-client/CLIENT_VALIDATION_RECEIPT.json（46a93346c7a698c2ccdcac0e5a627204aeca56c57f16388282f3672cf497e158），validation/second/ui-node.log及.exit、ACTUAL_CSC.json（dd4675e0）。最终DLL SHA256：837beb4f1d5a059ffd025d204021ab25a0b3a2976ef8bc3cdb6d1c3feb17f996。

