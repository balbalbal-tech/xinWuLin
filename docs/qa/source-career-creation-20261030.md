# 普通新人物职业入口：来源与实现边界（只读设计/独立组件阶段）

## 已核原来源
- jian2Code 固定 `28a9d045635b830e32b03ef55364de13c1c4f6d8`：RoleCreatorForm.cs、RoleSelectorForm.cs、RoleCreateItemSlot.cs、PlayerCareer.cs、JX_Create_role.cs。original/ 每份原始 UTF8/CRLF 字节按 Git blob 核对，receipt 保存官方返回身份。
- jianxia2 固定 `10997606fbcb870f23762487239e6a5fa9f7db72`：Assets/Resources/RoleCreatorForm.prefab，Git blob `62a74d88d6519d4aff024be2b8b782387a7d60a4`，302218 bytes。
- xinWuLin 固定 `8927943` 已有导出 LegacyRoleCreatorForm.json（118 节点，blob f2951d2df333ccdd467cf1872694c7f3123d6e7b）、LegacyRoleSelectorForm.json（102 节点，blob 62a41440eab47b855bd1a78e855dbab90fe5e904），指向上述 Unity commit，不需新画 UI。
- 原创建流程 m_itemGrid(门派) → m_LiuPaiGrid(genre) → m_TixingGrid(体型)，生成 `RoleIndex=sect*1000+genre*10+size`，`OnClick_createBtn` 调 SendCreateCharacter(trimmedName,RoleIndex)。**RoleIndex 不是 Career，不能把 Career2 当原模型配置2。**
- 原角色列表来自服务端 CharacterHandler.Characters；OnClick_EnterGameBtn 发送选中角色 GUID；OnClick_AddNewRole 进入创建窗。原三角色上限是来源事实，尚不直接照搬为 NEW 安全/持久化合同。
- 原 $inputLbl / $createBtn / $returnBtn 及 LiuPaiSlot 模板可复用。原职业枚举含少林俗家/禅宗等，并不充分证明当前 PC GS 职业编号到手游 RoleIndex、模型/初始技能的绑定。本轮只显示明确 NEW 支持的职业1/2，不伪称已恢复全职业。

## 当前真实默认路径（尚无公开建角）
`New_ConfiguredWorldMain.Connect` 直接读本机 token，Send Join(local,新侠客,...)。无登录/建角窗口；Join 的显示名字不选择 root。Host 是单 save /单并行游戏 owner。UI 单加 career 或改名字绝不能创建或切换人物。
服务端已存在合法非测试 factory：OrdinaryGenericFreshCreationPolicy.Create(career=1) 仅1/2；FreshCombatQuestStore.CreateOrdinaryGeneric 建真正独立 level1/XP0/空包 normal root。NewConfiguredManualLevelWorldSave 接可信 normalCreation。Open 要求 marker career 一致，不允许 relabel。默认 Career1 和现有角色保持不变。

## 最小公共协议方案（与 server lane 协作，未实现/未宣称可用）
1. 本机既有 credential 认证到明确 account scope，再提供服务端 List/Create/Select。不能从客户端任意给路径、root hash 或 CharacterId 认领角色。
2. List 给服务端已授权 opaque slot、显示名、职业、目录 revision。显示不等于当前游戏会话已切换。
3. Create 仅支持职业1/2、经界定的显示名、请求去重 nonce；服务器生成 slot/CharacterId/存储目录，调用 normal fresh factory。持久化创建 receipt 后才列出/可选择。失败不能残留半目录当可用角色；断线/超时为未知，需同 nonce 对账而非重发一个新创建请求。
4. Select 只接受列表中的 opaque ID，服务器映射到已授权 root，给受限/短期 selection 身份；正常 Join 继续实际认证 root。旧 gameplay lease 必须完整退役再切换；新连接/角色不能沿用旧任务 capability、背包 owner、tracker cache、life scope。
5. 初期单 active gameplay owner，拒绝并发争用/创建覆盖。已有角色不迁移、不改职业、不删档；Career3+拒绝。创建和选角入口仍在相同 server/client 两 BAT，不加实验 flag。
6. 存储目录、掉电创建/去重、可信 root 选择由 server/store 先定义；UI 不先自创 wire 消息。

## 独立 UI 组件当前计划
- 从已导出原窗提取原姓名框/流派行/创建返回按钮，资源沿原图集字体，明确 NEW 模式/职业支持范围，不伪装完整原创建。
- 只消费 controller 给出的当前 presentation owner/revision、支持职业列表、可创建状态；事件只回调 controller，不制造 root/receipt/token。
- Create 一次后锁 exact snapshot；Close/重开/换本地显示不能解锁未知创建，必须旧 controller 对旧请求给确定结果。取消只退呈现，不撤销已发送创建。
- 原控件测试：选择1/2、拒绝3、姓名输入、创建重复点击/关闭重开/旧回调、已失效账号 owner、确定拒绝后的重新准入、创建未知不能重发、资源失败不残留原生节点。
- 当前没有接 Main/公共协议，没有改变游戏默认角色。tracker 最终27、motion 与真实回归证据保持冻结。

### 新补实证
normal factory 当前 CreateFreshCharacterSeed 的 Name 固定“新侠客”。姓名编辑组件只验证/交付请求草稿，**并未宣称姓名已保存**；public create 真接入前，必须由 server/store 在非测试 normal factory 添加可信 validatedName 并写入真实 Genesis，不得只把别名存在角色目录/UI。组件暂不接 Main。


# Original supported-career creation component review

This is a standalone original-control component, **not default login, not a public Create RPC, not actual saved Career2**. The adapter is synthetic admitted presentation state. No root is created or selected and no factory is called.

Final source is 2 UI files + retained 18-node subset of original RoleCreatorForm. Original buttons/choice/name field are rendered by the already compiled SourcePrefabView. Only careers1/2 are requested; no model/gear/skill mapping is inferred from Unity RoleIndex. Name is a proposed draft (1–32 BMP non-control characters after trim), not claimed written to Genesis.

## Run
After the full client includes these two classes, build the harness with default ClientAssemblyDirectory (`../../client/.godot/mono/temp/bin/Debug`) and no CompileCareerSources. Copy the subset JSON and resources listed in the QA receipt into this harness's `assets/ui/source` before Godot runs.

The component-before-integration evidence used `-p:CompileCareerSources=true -p:CareerSourceDirectory=<overlay/client/UI> -p:ClientAssemblyDirectory=<ui-task-tracker-owner full Client bin>`. This explicitly compiles only the two new classes against frozen Client SHA `3b1f826775f8839a206a355cfb1a1f64f180308af8a0d6ddfb2e4cb3e7b13ce9`.

Do not compile local sources again if Client already contains them (CS0436). A full integrated Client build and default-reference harness replay have **not yet run** for this new component. Native component pass does not substitute for those or a true server creation flow.

Run Godot4.6.3 Mono with `--headless --path <harness>`. All final checks use original retained controls, including actual pointer career choice and create/back; test assigns the name LineEdit.Text directly and does not claim OS keyboard testing.

## Coverage
30 checks: original source identity, exactly two choices, create/back at1280x720/1920x1080/2560x1440, no implicit action, pointer selects2 and submits exact trimmed draft, duplicate/close/direct-ready cannot erase prior unresolved create, exact old request proof, old callback retirement, name empty validation, controller denial, waiting→ready without proof blocked, cancel only presentation, owner invalidation/nonresurrection, invalid model before missing asset, typed missing resource cleanup/recovery, explicit career1 callback, Back after sent create remains locked, exit cleanup. Also covers equal-value distinct opaque leases not being merged and exact old lease retaining its unresolved request. Pending keys use ConditionalWeakTable, not a strong value-equality account dictionary.

No timeout/socket failure is treated as definitive. Server/controller must retain the real issued request beyond this view's destruction and reject arbitrary new-owner assertions. Public protocol must not use snapshot object identity as authentication.

First native1/native2 failed at check7: original NGUI button MouseFilter defaults Ignore, so choice2 was not selected while Create requested default1. The adapter now explicitly binds choice pointer handling; no tests weakened. Native3 passed22; final/portable runs passed27; final weak-owner build/native passed30, clean no ERROR/WARNING/leaked. Historical diagnostic logs are retained privately.
