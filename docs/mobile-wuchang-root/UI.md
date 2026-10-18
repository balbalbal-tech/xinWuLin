# 无常刀法 UI 与目录7入口

## 有限范围

菜单23–25在服务器确认目录7后提供第六项：GS28 / mobile11041 / 无常刀法L1。名称来自原表；icon30047保原key `UI_Skill:wu_chang_gun_fa` 与已恢复图集坐标(460,1426,48,48)，不按key改名为棍法。MP6由服务器源配置descriptor返回，UI只显示实际已确认cost和Hero当前MP，不从本地图标或数字授权。

仍复用原K与快捷1。选择只影响下一次提交，原pending的DefinitionId不随改选改变；未知目录、武器、目标、MP或scope时保持原拒绝门。原UseAR0/TargetType1与本档NEW单个已确认敌人命中试验区分，未执行击退、Next1910、子168或missile58；Go/Hit网格身份缺失，不生成替代网格。

菜单22仍为catalog2屠魔＋无怖两项无伤害演示，路径/marker/能力/文案保持；普通六技book没有新增准入。23–25各自新档后缀改为-catalog7，旧档保留，按服务端具名错误提示使用新档或原版本读取，不迁移。菜单序号和默认8不变，不增加新profile。

## 来源与行为边界

无常原动作skill_sl_1008_m1，Ready700ms的原scale字面null按原实现保prefab比例；不是封魔的0.6。原Channel声wcgfA由renderer跟随实际194；本UI批不处理声音、动作或命中特效。原mobile阶段0/600/266与NEW normal1000ms分列，UI只收已确认descriptor。另一原声音wcgfB只可由客户端按同一held根、同一target creation的实际非零176处理；Miss/零伤害静音。该接线由客户端独立验证，本UI不推算或触发声音。

生产C#仅View的原名称/icon映射、源差异说明和目录7新档提示。原GameUi遍历已确认Definitions，原Business显式displayId输入、server target/weapon/MP门不变。

## 实际验证

独立脚本shadow首轮实际配置93、菜单240均自然exit0，实际输入前后SHA全同。旧22定义/顺序/default8/两BAT，以及实际build/import/成功receipt锁函数仍逐字核；没有在这条轻检查启动SDK、游戏、Host或写业务存档。

联合首轮Godot实际0警告/0错误；同DLL原K节点149项自然exit0（原130＋新增19），生产与fixture均无运行期修订。实际Client Csc包含901个作者源文件＋3个生成文件，本批View/QA两C#均在真实编译集合中。

QA使用实际目标行与可见clip的canvas坐标计算所需滚动量，再读原foreground端点操作真实thumb press/motion/release。第三至第六行的实际offset分别为259.9961、389.99612、519.99615、520.9961（最大520.9961）；每行点击使用row∩clip∩viewport交集。第六行初始中心(139.92001,706.8485)在窗口外，实际滚入后交集约228×65，才点击选择11041；拖动仍保持旧选择11040与请求数7，随后快捷1才提交一次。没有程序选中、直接SetOffset或改变生产行高。

实际通过原name/icon30047、server MP6/MP5不足、未知配置、旧22不接受11041、Field/Endurance同源cost、源差异提示、第六行原节点与真实pointer、快捷1显式11041一次、旧封魔pending与新无常pending不重绑、切22撤四新增行、owner/reset撤旧快捷。节点使用合成已确认状态，不能代替Host实链或原Lua执行。

联合consumer25和actor46由客户端独立收据证明；本UI149日志没有warning/error。原26UI资源和scene逐OID/大小/SHA复用，无新增图或替代资源。原mobile阶段0/600/266、Ready700/null-scale和NEW normal1000ms分列；当前结果不冒完整原GS时钟、Windows人工画面/听音、击退或后继链已完成。
