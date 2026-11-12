# 学习确认之后关页：原版放弃与 NEW 请求待回不能混为取消

固定当前 [xinWuLin@686444d](https://github.com/balbalbal-tech/xinWuLin/commit/686444d947ae7a9864a64b6328fc9718ea262658) 与原 [gs@5988037](https://github.com/balbalbal-tech/gs/commit/5988037fa7f800370581c30c23d3b12a37655a9c)。本轮只有源码对照；没有运行原引擎、完整 Main、Host、Godot 或学习存档。逐行摘录、完整来源身份见 [evidence.json](evidence.json)。不把以下条件路径说成已复现故障。

## 原版：放弃回调为空，确认时再核条件

原 `script/global/技能树操作.lua` 70–100行生成“确定/yeslearn”和“放弃/no”。136–137行的 `no()` 为空；在这段脚本中，放弃分支没有扣款、授技或回滚动作。103–133行的 `yeslearn()` 重新取得 `GetLearningSkill()`，调用 `canlearnskill(id)`，只有结果为1才依次扣经验、调用 Pay、学习/升级、调用 afterlearnskill。

所以原版可见的“放弃”是未走确认分支，不是“已确认请求取消成功”的证据。原生对话调度、GetLearningSkill设置者、Pay失败语义、事务/持久化与断线恢复均未在本项取得，不能从顺序调用推出原版扣费和授技原子完成。原始确认文本包含声望，检查声望的条件却被注释；这一既有差异不应因文本存在就恢复为强制门。

## 当前：离开退休页面，未撤回已经提交的 Learn

当前链条的三层职责要分开：

- `GameUi.MobileCombatLesson.cs` 34–40、87–95行：确认按钮依赖 Ready、Saved、当前 offered、CanLearn 与 token；提交成功即禁用按钮。“离开”始终可用。界面不先行把技能写成已学。
- `BusinessMain.MobileCombatLesson.cs` 40–56行：Close 清 selection、view token、教学技能和 State→Open 链标志，再关闭界面。Process 在 selection 为空时直接返回。因此迟到数据本身不会恢复被关掉的学习页或续发这条 Open。
- `MobileBootstrapClient.CombatPractice.cs` 69–75、91–98、123–136行：Learn 带 offered skill、学习 token 与期望版本；Submit 有共享 `_combatPending` 门。正式 Reply 仍按 request id/opcode 与 Correlate 匹配，再更新 `_combatLesson`/Ready或Error。Close 学习页没有调用该 client 的退休方法或清除 pending。

结论只针对同一存活会话的源码路径：关闭学习页不等于服务器没保存，也不等于本地已取消发包。只要相应回执仍满足正式关联检查，页面已关仍可更新会话中的状态；这不是旧面板复活。断线、换owner与control deadline另外处理，不能套用本项推断。

## 新收窄的玩家恢复缺口：过早重开不会自动接续教学

设 Learn 已提交、其 `_combatPending` 尚未解除，玩家关闭后经有效NPC菜单重新进入教学，且owner/距离/能力等前置条件均成立：

1. Main 尝试 `TryRequestCombatPracticeState()`，共享 pending 门会返回 false；Main 设置 `_mobileCombatLessonOpenAfterState=false`，显示“练习状态查询未发出，请关闭后重新交谈”。
2. 旧 Learn 回执随后通过关联门并更新 client 状态，也不会把上述标志改回 true。Process 只在标志为 true 且取得不同于旧引用的 Ready lesson 时链式 Open。
3. 新页面可能显示保存后的已学信息（由正式 Saved/learned 判断决定），但这不能证明已重新取得新一轮教学接触；没有 learned 时也不能自动重发 Learn。特别是35供给还依赖新的 contactQueued/CanSupply。

这意味着“关页→立即重开”与“请求已经完成后重开”是两个不同恢复场景。前者存在有意的保守失败/人工重开路径，不能凭后者通过就声称关闭恢复全覆盖。没有证据要求删除 pending 门、自动取消学习或自动重发写请求。

## 当前菜单修正已落地，但没有恢复原技能树

[54085aff](https://github.com/balbalbal-tech/xinWuLin/commit/54085aff83d9aa72bfe2c3741ef82f02e653e469) 已在当前Main源150–184行给36/46/39/38/41回调构建与回调复核同时加装备模式排除。早期专题在7b51d8固定点提出的“装备模式显示随后必拒的教学入口”不再是当前这段菜单源码缺口；保留历史分析，不改写旧证明。

修正保留35、只读装备入口及其他菜单项，未移植原教师/流派/技能树，未增加42权限。57断言是已发布的真实摘录加替身菜单证据，不是本项新测试，也不覆盖真实学习持久化或这里的迟回/过早重开时序。NPC1267的120秒阅读/10秒确认属于另一任务协议，不能用来给 Mobile 学习页添加同样期限或替代其token规则。

## 下一最小验收与改进边界

优先补真实Main方法与正式client关联链的受控时序检查，分别记录：

1. 未确认就离开：没有 Learn 提交；旧按钮/旧view失效。
2. 已提交后离开：一次 Learn 保留关联；成功或拒绝迟回都不重开、不重发。
3. pending期间重开：State被拒绝，迟回后仍不自动Open；界面不谎称取消或新接触成功。
4. pending完成后再次明确重开：新State→新lesson→Open，已保存技能只读展示，不重复学习；35供给另取合法接触。

这些是待执行场景，不是新增通过数。若随后改善文案，只提示“上次学习仍在等待服务器确认；关闭窗口不会撤回，收到结果后重新交谈”，且仅在能识别确切待回学习操作时使用；不能把所有查询拒绝一律诊断为学习待回。是否需要等待态自动刷新，应独立评审只读查询的关联及owner条件，不自动提交 Learn。完整Host保存、实际Godot点击与断线重连仍分别验收。
