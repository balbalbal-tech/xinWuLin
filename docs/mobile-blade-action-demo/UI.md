# NEW 刀法动作演示 v2：双条目界面与启动

本批替换既有单条演示的UI/Business接线，保留其内部Tumo命名partial、一个原快捷1和一个渲染调用。它不是正常六技书、学习或换槽扩展。

## 当前有限入口

- 独立默认关闭 `BladeActionDemo` / `--mobile-blade-action-demo true`。服务端与客户端分别用 `Start-MobileRepeatedLocal.ps1 -Target Server|Client -BladeActionDemo`；继承已经验证的Repeated、OrdinaryCreature、EquipmentCrossMap、MultiCornerPath，服务端bounded portal与单活角色门由Host确认。
- marker `new-mobile-blade-action-demo-25-8-v2`，新档目录 `runtime/saves-mobile-blade-action-demo-20261018-v2`。仅复用原JSON内Maps/Native/Godot路径，旧SaveDirectory和玩法flag不读取为授权。
- 旧 `-TumoDemo` 参数（包括显式false）明确提示使用新入口与独立新档；旧JSON true也明确拒绝。旧v1存档不会迁移、删除或自动重发。菜单22更新独立验证后，与本批合成同一可启动发布边界；新菜单使用v2新flag与独立新档。当前文档收口时菜单后继尚待实际轻PS检查，不将历史v1菜单检查计为v2通过。
- 保106成功构建记录、原TwoPlayer共享锁、所有其它profile和原两个BAT。本批不增加常规第二客户端选项。

## 两条只读定义与输入

当前2961必须是 `ActionCatalogVersion=2`、精确两项有效Definitions与当前policy；展示MP消耗/级别/SourceSkillId直接来自这些已校验descriptor，不读旧单值ManaCost或移动静态表中的0。

| 原GS | 显示ID | 原名 | 原图标 |
|---|---|---|---|
|2359|1038|屠魔刀法|30039 / UI_Skill:tu_mo_dao_fa|
|2360|11027|无怖刀法|10024 / UI_Skill:wu_bu_dao_fa|

初入没有选中技能，K必须明确选择一条后原快捷1才可提交该display ID。点击K行只改变下一次本地选择，不施放、不学习。当前MP仍来自真实Hero82/85；真戒刀资格、目标创建身份和CanCast均由Networking当前状态最终裁决。空目标、自身、未知目标与旧外观戒刀不得施放。

一个pending根持有自己的definition。K改选不修改该根；若服务器有PendingDefinitionId，UI显示该在途条目，缺失时只说明等待确认，不把当前选择冒充在途技能。切图/换角色/断线/显式退出撤选中与旧面板；相同作用域中读取状态或更换下一条选择不会释放pending。

只演示两项原动作与声音，消耗当前源配置实际MP1，不造成伤害、不执行无怖子技能、不借用斩魔11036或legacy命中特效。原Ready/Go/Hit为空不是资源缺失。本批不改服务端伤害或冷重建。

## 实际有限验证

- 真实PowerShell配置准备检查覆盖新双端完整父参数、新marker/save、旧参数/旧JSON明确拒绝、原默认及106构建锁锚点；只在临时fixture做配置检查，不启动服务或SDK。
- 联合Godot同DLL运行既有 `QA/MobileTumoDemoUiProbe.tscn`，用显式合成的已验证descriptor/资格检查原K两行、原图标、pointer选择与快捷明确ID、pending不误放、owner清退和正常六技书未修改。不是TCP授权或伤害验收。
- 实际轻PS已在完整106＋独立overlay运行25项，自然退出0；12项保守输入前后SHA全同，日志 `integration/validation/mobile-blade-action-ui-launcher-first.log` 和 `.exit` 保留。未启动服务、游戏或SDK。
- 联合Godot首编自然退出0，0警告/0错误；真实CoreCompile为890项，其中本批6个C#叶逐路径/SHA核准。不是凭广义目录清单推断编译覆盖。
- 首UI节点自然退出1：前10项通过后，未选技能按快捷1的真实提示通路加载不到既有原 `LegacyPromptBubblingBox.json`，JSON解析失败。原首日志保留，没有改生产提示、QA或断言。
- 按固定官方beea1d03恢复上述JSON，并用官方精确OID核定后复用原 `UTM CAFETA_79_04d2424978.ttf` 字节。背景与SimHei原件已在；只补两条既有资源路径，联合资源闭包从40变为42。本批原24资源继续按现文件名加载，源pins只作追溯证据，不做运行字节身份门。
- 同一已编DLL `ea73a0e094fd68a184edb7b8315e9baced8c55b2e3a24a5e845c9281f1b43bd3` 再运行原UI节点，23项自然退出0。覆盖未选择提示、K两条原图标、真实pointer选中、不施放的选择、快捷1显式ID、在途定义与下一选择分离、旧owner撤销和正常六技书未修改。
- 原始983源码、44运行输入、Networking作者11候选及890个Compile项的后核由该作者保存；第二节点仅增加两项原资源，没有重编、没有生产或fixture修改。本批另外现场复核10叶和实际6个C#编译成员。
- 本UI验证使用合成已校验状态与真实原节点，不冒充网络授权、像素验收或伤害测试。Host/TCP68、Networking consumer71、actor32为各自独立证据；actor退出原ObjectDB警告仍单列。本次菜单22后继另作一次轻PS，并与live同批封存发布。

### 可复核记录

- `integration/validation/mobile-blade-action-client-godot-first.log` / `.exit`
- `integration/validation/mobile-blade-action-client-ui-first.log` / `.exit`（缺原资源首败）
- `integration/validation/mobile-blade-action-client-ui-second.log` / `.exit`（同DLL23项）
- `mobile-blade-action-client/ACTUAL_COMPILE-first.json`、`UI_SECOND_INPUTS.json`
- `mobile-blade-action-ui/NOTICE_RESOURCE_PREREQUISITE.json`（2新增物化路径＋2既有依赖）
- `mobile-blade-action-ui/FINAL_UI_VALIDATION_RECEIPT.json`（本批10叶、实际6个Compile成员与各日志完整SHA）
