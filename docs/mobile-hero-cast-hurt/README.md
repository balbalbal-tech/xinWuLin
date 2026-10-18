# Hero 施法动作与 NEW701 受击反馈

## 原证据和实际缺口

固定 jian2Code 28a9d045 的 `GameSessionHandler.HandleUnitStrike` 把真实176交给 `HealthComponent.OnNetDamage`。该方法处理命中音效、挂点效果和数字，没有无条件播放 Hero hurt 或终止施法 sampler。`SpellExhibitionMgr.PlayAnim` 在 Chant/Cast 选取对应原动作；exclusive `SpellStop` 清 foreground 并回待机。Hero 不采远端位置/方向分支。

当前 ActorView 每帧先检查 `SourceSkillHoldsAnimation`，普通 idle/run 不覆盖有效施法；装备类别变更也只失效 idle/run 缓存。确认的另一覆盖点位于 `PlayMobileRetaliationAction(false)`：NEW701 正伤完成反馈无条件停止已有效的技能 sampler，再播原 hurt。服务器反击提交使用 `requireIdle:false`，35首次400ms命中后反击可在技能原键尾之前到达。

本批只验证35现有 NEW 有界动画0.4666667秒：在0.4秒调用实际 Hero 正伤反馈会提前终止剩余约66ms。900ms第二次伤害等待不是动画长度。没有将这一个差异解释为所有“技能没动作”的原因。

## 最小方案与边界

只有当前已准入 Hero 受击反馈且 `SourceSkillHoldsAnimation` 有效时，不抢占该姿态。没有有效技能时原 NEW hurt 保持；怪物完成动作、真实176伤害/FX/数字、Death和匹配197退役保持。此处修正当前 NEW701 命中后反馈的动画优先级，不代表恢复原701起手或完整反击AI。

没有修改94 SkillVisual资源加载、缺Sprite/Shape19、伤害时钟或协议。基线实际复现后只加入一条 `!attacker && SourceSkillHoldsAnimation` 守门；原当前actor/模型/Death校验仍先运行。

## 实际有限检查

2026-10-18，原生产在 K 第三次共同 Godot 编译后，同一 DLL 运行真实 `HeroCastHurtProbe`：基线13项自然退出0，实证0.4秒时 NEW hurt 提前停止 sampler。该共编0警告/0错误，单独保存其875个 MSBuild Compile 项评估及原生产/QA两叶哈希，没有重跑 K 或女节点来验证此修复。

唯一生产guard由整合者应用后，四项目966个实际源/配置输入及八原资源重新锁定。必要 Godot 编译首轮0警告/0错误，自然退出0（1分29.39秒）；CoreCompile 前记录878个实际编译项，精确包含新guard与未改QA。随后同一DLL fixed14项自然退出0。实际 sampler 在受击反馈后从0.4继续到0.45秒，再按原有0.4666667秒端点退休；每帧idle不覆盖、旧Stop不清新chant、匹配Stop调用仍退休、无技能时 NEW hurt仍播、Death仍拒受击动作。

该节点加载真实原男1011六文件与123轨，调用实际LuohanUnityVisuals.Chant、ActorView hurt与RetireChant方法；使用synthetic已准入事件seam，没有新增TCP或重演协议身份矩阵。Stop检查针对实际renderer方法，不能称本批重新测试了网络197。只用原actor6、原manifest及原Luohan profile，没有调用粒子或音效资源；伤害/FX/数字路径未改。这些是编译/节点证据，完整GUI视觉验收未做。

日志：`integration/validation/mobile-hero-cast-hurt-baseline-first.log`、`mobile-hero-cast-hurt-fixed-godot-first.log`、`mobile-hero-cast-hurt-fixed-node-first.log`及对应真实`.exit`。原基线始终保留，不将其复现成功描述为修复成功。
