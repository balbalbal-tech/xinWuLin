# 达摩武经第七项：K / 快捷1 / 同菜单新档

## 能力与原数据边界

菜单23–25沿原cap/runtime与单executor扩为目录8七项。新增GS31 / display11038 / L1“达摩武经”，图标30096 / UI_Skill:da_mo_wu_jing，原图集区域(768,802,48,48)。不改称达摩刀法，菜单23称“七项单主根试验战斗”。菜单22仍目录2的屠魔/无怖两项无伤害演示，其存档、能力和入口不变。

界面成本、等级、source/display和实际MP均读取服务器确认状态。原GS31 L1成本14；mobile静态UI表spellCostMP为0，不能拿其0或本地常量代替server ManaCost。MP13不足和MP14可提交仅在已确认目录、当前目标、实际武器资格、非pending及现CanSubmit同时成立的受控展示输入下检查。没有新学习、奖励、MP预测或自动补蓝。

原WeaponLimit40与真实戒刀Detail3位8符合已核位规则；本测试仍仅服务器确认的NEW唯一戒刀实例准入，非原版学技资格，不据Type1001或图标自行授权。原名中的“武经”和原说明“刀棍武器至高武功”不代表本档开放所有刀棍。

原四stage为0/466/400/433，原Ready1300/.8、动作末键1.3000001秒与serializedStop1秒分别保留。当前服务器有限编排0/466/400与正常结束1301ms明确为NEW；第四原stage433未增加wire字段，未据其推完整后继。原Go未闭、Hit为空；本项仅第一主根，不执行Next172多段伤害与眩晕、子173/174或missile59。原动作/Ready/声音由独立client作者核验，本UI不触发或补造效果。

## 输入与旧状态

K继续克隆原LegacySkillForm列表行，行数只来自当前已确认Definitions。点选只是下一次快捷1的显式displayId，不攻击、不学习；已受理PendingDefinitionId不随改选重绑。保留未知配置、目标creation、武器资格、owner/scope、modal、textfocus和pending等现门，回22及reset撤销第七行与旧快捷资格。普通六技book/learned/换槽不启用。

原129的RevealBladeRow不再依赖滚到底：按目标行实际中心和可见clip计算偏移，转换原thumb端点真实press/motion/release，再点击row∩clip∩viewport交集。第三至第七行分别计算，不缩行高、直接SetOffset或程序选中。

23–25默认save folder尾缀由-catalog7改-catalog8，marker/runtime/cap不变。旧档具名提示使用目录8独立新档，保留旧档且须用原版本读取，不迁移。默认8、原22、两BAT与构建成功receipt/锁流程保持。

## 实际验证

独立脚本shadow首轮实际配置93、菜单240均自然exit0，实际输入前后SHA全同。旧22定义/顺序/default8/两BAT，以及实际build/import/成功receipt锁函数仍逐字核；没有在这条轻检查启动SDK、游戏、Host或写业务存档。

联合首轮Godot实际0警告/0错误；同DLL原K节点168项自然exit0（原149＋新增19），本批生产与fixture均无运行期修订。实际Client Csc包含903个作者源文件＋3个生成文件，本批View/QA两C#均在真实编译集合中。

QA按每个目标行实际中心与可见clip计算滚动量，再操作原thumb真实press/motion/release。第三至第七行的实际offset分别为259.9961、389.99615、519.9961、649.9962、650.9961（最大650.9961）；每行都在row∩clip∩viewport交集内点击。第七行初始中心(139.92001,771.8485)在窗口外，实际滚入后交集约228×65，才点击选择11038；拖动保持原选择11041与请求数8，随后快捷1才提交一次。没有程序选中、直接SetOffset或改变生产行高。

实际通过原名达摩武经/icon30096、server MP14/MP13不足、未知配置、旧22不接受11038、Field/Endurance同源cost、第一主根与NEW武器资格提示、第七行原节点与真实pointer、快捷1显式11038一次、旧无常pending与新达摩pending不重绑、切22撤五新增行、owner/reset撤旧快捷。节点使用合成已确认状态，不能代替Host实链或原Lua执行。

联合consumer25、actor46由客户端独立收据证明；actor退出有ObjectDB warning，原日志保留。本UI168日志没有warning/error。原26UI资源与scene逐OID/大小/SHA复用，无新增图或替代资源。原source0/466/400/433、Ready1300/.8、末键1.3000001与NEW normal1301ms分列；当前结果不冒完整原GS时钟、Windows人工画面/听音、Go或Next172多段/眩晕已完成。
