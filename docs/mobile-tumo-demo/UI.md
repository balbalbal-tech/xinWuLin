# NEW 屠魔动作演示：独立玩家入口

此批是显式协商 `TumoDemo` 的独立测试 UI，不向正常六技的 learned/book/快捷槽写入任何内容。默认关闭。UI层已实际完成Godot生产编译0警告/0错误、原节点18检查及参数19检查；网络和Host真链结果由联合记录单独给出。

## 用户操作

在两端分别执行 `scripts/Start-MobileRepeatedLocal.ps1 -Target Server -TumoDemo` 与 `-Target Client -TumoDemo`。本批没有新增菜单编号或改变默认8。

- 固定一个男1011活角色，独立新档 `runtime/saves-mobile-tumo-demo-20261018-v1`。原JSON仅复用Maps/NativeLibrary/Godot路径，不继承玩法开关或旧SaveDirectory，不迁移角色。
- fresh服务器授予的真实戒刀放在bag0；按I显式装备。旧六件外观道具不加入此档。是否能演示只由服务器新实例receipt/实际slot10投影的 `Weapon.Known/Approved` 决定，客户端不按type1001或手持外观猜资格。
- 沿现25/8门户与多拐点移动，手动走近当前map8无赖28732。点击实际场景对象并通过物理picker确认后选中；空处、自身、旧creation或别图对象不作为目标。
- K或“动作演示 K”打开原技能面板，只有原1038/icon30039一条；点击条目只看说明。每次手动打开读取一次状态，无后台轮询。关闭后点原快捷1或按1提交一次，未知/等待不会自动重发。
- MP消耗取服务器GS配置返回值，当前MP取当前Hero82/85投影。不预扣、不补零、不重随机。原屠魔MP1已经由源模块读取，但UI不把常量1当作已收到的配置。

## 范围

GS2359→mobile1038屠魔刀法，与GS24→mobile11036斩魔刀法不同。原图标是 `UI_Skill:tu_mo_dao_fa`，原Ready/Go/Hit/missile配置为空，不替用斩魔特效。演示不造成伤害；原新手武器限制采用本独立NEW测试例外。阶段/武器实例/真实MP提交由其它联合叶负责，本UI仅消费确认状态。

原47/门户门、最终预测/服务器停点偏差仍保留。本批不启54，不扩多人，不宣称普通六技或完整原GS调度已恢复。

## 生命周期与资源

Business用当前owner/Hero/scope、entry CreationIdentity/DeathIdentity绑定选择，任何退连接/换角色/换图/目标替换撤旧展示。独立目标圈不共享正常战斗/NPC圈。renderer按收到的cast root消费事件，不把后来UI选择传给已发root。

复用已恢复K/HUD24原资源；`runtime-skill-ui.json`的原30039映射为48×48 rect(860,1702,48,48)。资源仍是既有依赖，不新增图集payload。纯显示与实际原节点检查使用明确synthetic已确认输入，不冒服务器协议或视觉像素验收。

## 实际有限检查（2026-10-18）

- 同一实际Godot项目编译自然0，0警告/0错误；CoreCompile实际890项中本UI的7个C#叶逐SHA相同。未追加一套重复SDK或TCP。
- 同DLL运行原 `MobileTumoDemoUiProbe`，18检查自然0：known/unknown/真资格/当前MP、原30039图标区域、原快捷1一次pointer→一次事件、原K单行、modal/owner/reset门以及正常六技book未改。节点使用明确synthetic确认数据；不冒真实协议、像素、声音或用户鼠标验收。
- `tests/MobileTumoDemoUi/Check.ps1` 第二轮19检查自然0：实际PS配置片段执行、双端固定flags/新档、旧JSON只读、显式错误混用、默认off及普通launcher拒绝Tumo。
- 首轮轻PS自然1保留：测试路径 `$config` 被同作用域字典 `$Config` 覆盖，因为PowerShell变量名不区分大小写。仅路径变量改 `$configFile` 后重跑；两份生产启动器无修。

日志：`integration/validation/mobile-tumo-client-godot-first.log`、`mobile-tumo-client-ui-first.log`、`mobile-tumo-ui-launcher-{first,second}.log`，各伴随自然exit。实际CoreCompile列表由 `mobile-tumo-client/ACTUAL_COMPILE-first.json` 记录；UI单独收据保本批12叶和8个日志/exit SHA。联合renderer自己的节点结果与退出warning由其作者记录，不混入本UI18计数。

## 联调前作用域静审修订2

主动返回角色列表/退出登录在发请求前立即撤销本演示HUD、K面板、目标与renderer显示。原因：旧通用入口先RetireScope并把`_mobileShownMap`清空，有map的process与`else(_mobileShownMap!=null)`均无法再触发本UI的reset。原网络owner/Phase门已经阻止误施放；此修正撤销等待回复期间的旧显示，不把离开请求当作服务器成功。原失败/断线与43换图清退仍按原Networking处理。

静审还确认CanCast同时核实际Inventory Busy/slot10/GUID/Serial和当前Hero MP，不能只拿旧Weapon.Approved继续提交；目标保存entry/creation/death及scope身份。这些完整联机生命周期仍是静审范围；本UI18中的synthetic原节点检查不替代逐场景真实联机证明。
