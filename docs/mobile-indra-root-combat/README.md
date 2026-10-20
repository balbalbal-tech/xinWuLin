# GS51 因陀罗雷印破：普通链专属增量

本增量只负责 **GS51 / Unity11058 / L1** 的真实锡杖计算、源动作与声音。它不是把目录中的全部玩家技能自动开放，也不是旧 CombatTest 沙盒的另一个映射。普通角色的学习/授予、同事务持久化、原 187→188→193/194/195→176→197 处理与 UI 公共接入由同批的封闭扩展统一实现；此目录本身不发协议或授予技能。

## 原始来源

- GS 仓库 `balbalbal-tech/gs`，提交 `5988037fa7f800370581c30c23d3b12a37655a9c`，`script/skill/少林禅僧/因陀罗雷印破.lua`，Git blob `cd679f339ad32cac31148ab046c9fc944e3a2a23`。原 GBK 1246 字节 SHA256 `0662677a5e34bf1548cabeb90d3eedcd33402f8534dcdce7b72b72c5484aef78`。工具的 UTF-8 文本返回被还原为 GBK，并核对 Git blob 完全相同，未执行 Lua。
- GS 技能表 SHA256 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`，行51：Type1、DamageType1、Series5、UseAR0、WeaponLimit256、TargetType2、range600、Burst48/speed133、missile5/wait36/count1、sub201。
- L1 Lua：MP65，X180、Z100、PB20、PD100、PX100；sub概率0/factor0，状态表为空。不能借用伏虎的 MP8、X70/Z90。
- Unity仓库 `balbalbal-tech/jianxia2`，提交 `10997606fbcb870f23762487239e6a5fa9f7db72`。Unity11058 有真实 Study207 玩家学习记录；原角色等级26与伏虎5级前置保存为证据，不声称已还原原门派师傅流程。Unity `isAttack=false` 不代表它是辅助技能；GS51是目标攻击。Unity武器位512与GS256是不同编码。
- Unity level stages 为 `0/1166/433/466`，总2065ms。自动施法配置 `goTime=2066` 不是同一个阶段数组，不能混淆。
- 动作 `Assets/Resources/skill_sl_2008_m1.anim`，Git blob `df882c260f6ce9bb4fb3323b93bbd5cbc19ec34f`，SHA256 `f2af1d695c168df66aa096eb748d108b08b81db7e02391a128e78f361ae3dd0c`，578718字节。123条曲线、41条完整路径、1237个key、30fps、无AnimationEvent。所有41路径与已实接male1011锡杖骨架一致。
- 原曲线尾2.0666668s与序列化StopTime1s分开保留。确定性导出保全全部key，1x采样，不截到1秒、不按技能阶段重采样、不伪造CastPoint。导出JSON SHA256 `fa663edd84cfe5aa34065f31255f0bd3735a3464d0384d53f6c82cfb4406f30d`，加载时严格校验。
- Channel源 `wzzC.ogg`：21723字节，Git blob `7f5a23e3eb778bfb7b08891c249673dcb4ed3bb6`。正伤源 `ytllyp.ogg`：25133字节，Git blob `07105e53b49018ac87592fc3b1f8a2a3f2c3fad9`。二者不互换，Miss/0伤害不播正伤声。

## 普通服务器和显示边界

`IndraRootCombatArithmetic` 只接受当前真实源建1010锡杖（GS0,8,86、实例3/代1）的冻结 `LuohanMagicAttackSnapshot`，复用已经核实的伏虎装备捕获/快照校验，不把外观预览当武器。原装备seed/time重建、物理/内功投影、属性、耐久与身份逐项验证。源Lua资源的原字节SHA在首次使用时强校验。

采用明确的NEW测试主击：原195后仅对当前持有目标生命代次结算一次；伤害因素X180+Z100保留，装备、等级1/route0/五属性10、零修饰、固定防御4/内功百分比3/穿透10、命中上限95及两个独立随机账沿当前普通主击测试规则。原Series5针对水系加成未恢复，临时使用已命名中性100%，不冒充原版克制。原UseAR0没有被当作完整命中调度证据。

NEW消耗MP65、冷却6000ms、normalStop2067ms由本批共享封闭能力定义接入。原GS48/133/36等数值没有被直接当毫秒。原missile5、多阶段sub201、范围枚举、原师徒/职业前置与整套平衡未启用；不偷偷补猜测伤害或状态。

客户端复用同一个 `TumoDemoReceiptPresentation`、原骨架lease与 `ZhanmoSourceAnimation`，没有第二控制器或本地伤害计时器。193启动动作，194播放原wzzC，195不重播空animGo；只有实际已确认正伤176才播ytllyp。重复/乱序/换生命代次、Miss/0伤、取消、目标退出、作用域退出均沿同一证据门处理。

Ready `sfx_sl_skr2008_sf|true|self` 和Go `sfx_sl_skr2003_hit|false|targetpos` 已定位到固定原prefab，但渲染依赖仍未闭合，当前不画替代几何。原Hit/missile和animGo为空，不能把源空槽报成资源丢失。

## 本组可复现验证

- 38项源字节、源表、Study、原阶段、武器掩码、原音频、骨架路径与确定性导出检查通过。
- 17项独立算术测试通过：固定seed命中、miss抽数、真锡杖快照、X180+Z100、精确重放、致死夹值、错误装备/实例/序列/武器数值/角色等级/目标HP拒绝。该窄fixture引用冻结已构建模块，不是新Host全构建或网络验证。
- `tests/IndraRootArithmetic` 提供完整工程集成后的同组回归。
- `QA/IndraPresentationProbe.tscn` 提供真Godot actor/骨架/Ogg与合成已准入回执回归；它不是原GS二进制测试，也不能替代实际TCP或人工游玩。执行状态以本批最终验证记录为准。
