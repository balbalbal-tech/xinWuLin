# 技能 HUD：冷却显示与逐槽不可用反馈的边界

固定当前源码 `df7a8dfe`；原 Unity C# 固定 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。本次仅源码分析，没有 SDK、原引擎、NEW 场景或服务器运行，没有生产修改。逐项 blob、行号和摘录见 [evidence.json](evidence.json)。

## 与既有差距去重

FEATURE-GAPS 的 FG-CD-001/002 已记录原储能、属性修正、两套容器及 NEW 冷却政策，FG-CD-003 已列 CombatTest 冷却迁移闭包。本次不重开协议/存档迁移，而补具体消费者：**逐技能灰态与共用肯定提示可能不一致**。这是当前可单独开发的显示合同改进，不是已运行重现的漏洞，也不是要求恢复全部原版冷却。

## 原版源码实际做了什么

- `GameSessionHandler.cs:3949–3974,4510–4511` 把198/199分别路由到添加/移除冷却消费者；添加读取 Type、Key 与 SpellCooldownInfo，交给 CoolDownMgr。`CoolDownMgr.cs:80–102,113–116` 按键存取，GetCoolDown 会 Flush，GetCoolDownSpell查询Type0。消息到客户端容器的边已定位，不代表原GS生产/持久化规则已闭合。
- `SkillBigItemSlot.cs:226–269` 每帧按该槽 spellId 查询，失败且有物品时再查 itemSpellId；可施放的冷却记录清掉遮罩和数字，不可施放时显示 remainder/(RecoveryTime+CDTime) 与截断到十分之一秒的文本，缺记录也清遮罩。它不是“所有槽都显示同一个截止时间”，也不能用数字为空推出服务端允许施法。
- 同文件80–89用 `!slotData.canCast` 控制独立 `BackGround` 灰层。冷却覆盖与canCast灰层是两条显示输入。这里未追完所有slotData.canCast生产者，不能声称该灰层精确代表全部原版拒绝理由或原版有逐项文字提示。
- 当前固定的 `LegacyMainWindow.json` 是带原来源声明的保留资源导出：源提交10997606fbcb870f23762487239e6a5fa9f7db72、Assets/Resources/MainWindow.prefab、声明SHA4041f656…07709a4。已核当前导出blob，包含BaseSkill1、$SpellCD、$CDTime节点。原prefab字节与脚本GUID关联本次没有独立重取；不能把导出存在或C#字段当成原Unity场景已实跑。

## 当前 NEW 已实现，不应倒退称缺失

`GameUi.MobileCombatHud.cs:50–76,119–141` 复用原六槽资源，隐藏原BackGround/Joystick并以图标调制表示本地逐技能allowed；已学1级且非模态时显示，公共冷却快照驱动遮罩及向上取整的十分之一秒。各槽按钮保持可接收提示，castable集合及回调门限制动作，并非单凭颜色发包。共享冷却、数字舍入和有限桌面排列是NEW显示政策，不据此推定原版等价。

`BusinessMain.MobileCombat.cs:76–104` 已分别计算35/36/46/39/38/41的可提交布尔值。`CanCastCombatPractice`仍检查活角色、技能拥有、伏虎MP、38/39/41 Gas2、大须弥窗口、冷却已知且归零、Ready/保存状态、无在途序号、移动及地图/目标身份等；TryCast再次复核，不由HUD文案授予权限。伏虎MP已另有详情投影，不能称资源提示完全缺失。

## 适用入口，不是默认所有主界面

正式 `BusinessMain.cs:213–218` 的 `_Process` 先排除 configuredWorldEntry/profileRejected，仅 MobileBootstrapEnabled 分支调用 ProcessMobileBootstrap；后者要求已配置 `MobileDecompressedBootstrapV1`（MobileBootstrap.cs:79），在角色动作未阻塞时调用 ProcessMobileCombat（543–547）。因此本问题定位到 **BusinessMain 的显式移动解压 bootstrap 有限练习 HUD**，不是 NewConfiguredWorldMain，也不能泛称默认 BAT/所有模式玩家必遇。

`MobileCombatPracticeLaunchOptions.cs:7–23` 无 `--mobile-combat-practice` 时返回false；true还依赖mobileWorld/equipmentCrossMap/manualLevelUp/starter261。Main解析后保存 `_mobileCombatPracticeEnabled`。`MobileCombatOwnerCurrent`另外要求非退出/离开/logout/rejected、adventure页、同一mobile owner处于InMap、连接有效、HeroReady及CanUseCombatPractice。后者要求客户端请求与服务端practice/starter261接受、当前WorldOwner等。HUD还需已保存策略 `new-mobile-l2-practice-gs35-v1`、yesou和精确已学1级；其他槽还各自受能力门限制。这是一条已定位的真实生产调用链，不是本次实际登录运行证明；原版资源复用也不意味着原版主窗的全部行为被启用。

## 具体剩余缺口

Main在任一六技能canCast为true时，生成共用“当前目标……点击提交一次施放”；HUD把这一条reason写到每个可见槽Tooltip。**当35可提交、41已学但窗口未知/关闭时，41可以是灰图标，却继承肯定的“点击提交”文案。** Gas不足、伏虎MP不足也可能与其他可用技能并存；伏虎已有附加MP详情，不应删掉它。此为源码可构造的状态组合，尚未用真实Main/鼠标执行。后续点击仍受逐技能castable和TryCast门阻止，未证明越权或重复发送。

公共“冷却已知/剩余”本身不等于技能可用；冷却未知时图标可灰而无倒计时，应保留“尚不可提交/等待状态”的未知语义，不能擅填0当就绪。原版截断与当前向上取整仅列差异，暂不把舍入策略变化当必要修复。

## 最小可开发增量

先只修**逐槽显示肯定语句**：保留公共目标、资源、冷却信息，将“点击提交一次施放”限定于该槽已经计算出的allowed=true；allowed=false的槽使用明确中性“本技能当前不可提交，等待服务器状态/满足现有条件”，不要把别槽的OR结果带入。让公共状态与逐槽动作提示成为不同字段/投影，避免字符串替换或复制一套施法准入。可随后基于同一次权威本地状态补Gas/窗口具体原因，但不能把重复reason计算器当新的权限门。

必须保持现有学习/拥有、server拒绝、在途序号、owner/地图/模态门和点击时重新复核；不增加自动施放或队列，不改变共享冷却/扣费/窗口，不扩39L1、42或其他技能范围，不修改服务端协议与存档。

### 最小验收设计（均未执行）

1. 六槽中35 allowed=true、41 allowed=false且窗口未知/关闭：35有提交提示，41灰态且无肯定提示；41点击不发包。
2. 35可用、38/39 Gas不足及46 MP不足：各槽提示与其allowed一致，伏虎既有MP详情保留；这些都是受控输入，不能冒称真实服务器状态。
3. 冷却>0、冷却未知、pending/错误：不出现肯定提交；确认倒计时为空不当作授权。
4. hover后状态变更、换槽、模态打开、角色/地图退休：实际Tooltip刷新/清理，旧回调仍拒绝，不使用快照外的旧allowed。
5. 保持39L1/42边界及原TryCast负例。先真实投影/方法测试，再有限真实View鼠标验证；完整Main/网络需另验，不能用新纯测试抵充。

尚未知：原canCast全部生产链、原版同版本场景中错误提示的完整时机、原GS198/199发送与费用事务、真实Main中上述组合的玩家到达路径。源码差异不填补这些未知。
