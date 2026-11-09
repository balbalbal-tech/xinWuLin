# 已发布分支不等于普通 main 已集成（2026-11-09）

本索引只交叉核对现有提交和验收范围，不新增原版结论，也不重新运行历史测试。`git ls-remote` 本轮确认 main 仍为 `b40e2c87871573553ad2340f415fc12a3b67d7a2`；下列四提交分别为所列远端分支 tip，均不是该 main 的祖先。提交发布、源码包含与普通入口实际接入必须分开。

- **Q 单次近身选敌**：[`710af630e`](https://github.com/balbalbal-tech/xinWuLin/commit/710af630ef354a3cf90cfd9ee37242e4e6072072)，`dot/npc-skill-slot-audit-20261108`。该提交 `docs/ordinary-nearest-attack-20261109/README.md` 记录72条源码链接组件断言、10条选敌静态契约和11条既有tooltip契约。NEW规则只发一次显式攻击，不追击或逐帧重选；源码中的Godot handler只有静态检查，未完整编译Client或在线验收。不是原版技能/怪物AI恢复，也未关闭原弹体归属/到期缺口。
- **装备晚到取消故障**：[`6bd2c643f`](https://github.com/balbalbal-tech/xinWuLin/commit/6bd2c643ffd129f141282c73828f7c845f9f2fbf)，`dot/equipment-expired-prompt-20261109`。`tests/CombinedBagExpiryText` 的71条结果使用实际 `NewCombinedBagController`/`NewCombinedSelectedClient` 与合成FrameCodec对端；`shared/New_CombinedEquipmentProtocol.cs` 明确是schema16 NEW组合契约。它不是默认TrainingEquipment路径的验收。Rejected、OutcomeUnknown、EOF、IOException不被解释成取消或物品事务已成功；测试不是实际Host、真实网络故障或原生UI验收。
- **任务弱引用与TLS**：[`8885cb585`](https://github.com/balbalbal-tech/xinWuLin/commit/8885cb585e16e6a44ad6cdadb852bd7079e3c3bd)，`task-guide-unified-ui-exchange-20261108`。`docs/qa/task-weak-retention-tls-20261109` 记录389检查/32真实loopback TLS场景，验证生产 `bc5971aa2` 的关联组件组合；独立36条GC试验另计。`NewRebindTaskFormAdapter` 是read-only展示桥，只接受Inspect并调用ReadTasksAsync，阶段不是操作许可；不能从这轮结果推导面板接取/领奖，更不是完整生产Main/Host或原生客户端验收。此限定针对该适配器，不否定其他明确授权的任务写操作路径。
- **地图初始坐标R格式**：[`04dcee46a`](https://github.com/balbalbal-tech/xinWuLin/commit/04dcee46a1468c85658895cf72e5bfc07b9a8f5a)，`cloud/map-bianjing-tianbo-travel-20261108`。两处初始输入从三位小数改为 invariant `R`；`tests/WorldMapInitialCoordinateDraft` 记录173地图/1730样本/7283检查，是实际地图数据源码链接的纯C#格式及静态绑定验证。父提交 `cbef6ded540fee3389c7535366e840a1d311444d` 的60条原生UI结果属于旧源码，不作为这次改动的原生UI证据；没有新增Godot输入、Host或移动验收。

`cloud/map-arrival-heading-design-20261108` 远端仍为 `ba3194aff6959004f3b6e1540beaa3acad31b028`。同名本地分支后续提交不纳入本索引的已发布成果。以上均不能用“已推送”替代合并、普通入口组合回归或原版完整支持。

`verify.py` 只校验固定Git对象、证据文本、main祖先边界和来源摘要；`validation.json` 保存结果。远端tip为本轮读取时快照，不保证以后不变。无构建、启动配置或存档修改。
