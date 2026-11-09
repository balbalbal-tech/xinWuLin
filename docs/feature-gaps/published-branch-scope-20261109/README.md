# 已发布分支范围与历史 main 基线（2026-11-09）

本索引只交叉核对现有提交和验收范围，不新增原版结论，也不重新运行历史测试。初次建立本索引时 `git ls-remote` 确认的 main 基线为 `b40e2c87871573553ad2340f415fc12a3b67d7a2`；下列分支发布记录均不是该 main 的祖先；下述旧提交保留为各自验证范围，后续发布不把旧结果重标为新源码验收。提交发布、源码包含与普通入口实际接入必须分开。

后续main整合记录：c570e9e58991ff507d6c6aaf32406d40a8cde794合入首批五个公开审计/持久化/工具尖端，d7bba7caebe9a985ecd6e6c77a00d2cfcb114be4合入装备7f2，609119141d160f12377fe5c0af3a1a541323502f合入技能98cb，ed4f51fa3b198f20bfb2e2b1489a5315c82da798合入任务6bd并保留独立Level分派。`verify.py`仍只核历史b40e基线，不是声称这些提交尚未进入当前main。任务/Level冲突的新同源12模式243断言见`tests/MainUnifiedTaskLevelIntegration`；这些有限console TLS/Store结果不等于普通Main、完整Host/Client、Godot登录scene或部署整体验收。其他地图/旧checkpoint仍逐项整合，不能称全部分支已完成。

- **Q 单次近身选敌**：[`710af630e`](https://github.com/balbalbal-tech/xinWuLin/commit/710af630ef354a3cf90cfd9ee37242e4e6072072)，`dot/npc-skill-slot-audit-20261108`。该提交 `docs/ordinary-nearest-attack-20261109/README.md` 记录72条源码链接组件断言、10条选敌静态契约和11条既有tooltip契约。NEW规则只发一次显式攻击，不追击或逐帧重选；源码中的Godot handler只有静态检查，未完整编译Client或在线验收。不是原版技能/怪物AI恢复，也未关闭原弹体归属/到期缺口。
- **装备晚到取消故障**：[`6bd2c643f`](https://github.com/balbalbal-tech/xinWuLin/commit/6bd2c643ffd129f141282c73828f7c845f9f2fbf)，`dot/equipment-expired-prompt-20261109`。`tests/CombinedBagExpiryText` 的71条结果使用实际 `NewCombinedBagController`/`NewCombinedSelectedClient` 与合成FrameCodec对端；`shared/New_CombinedEquipmentProtocol.cs` 明确是schema16 NEW组合契约。它不是默认TrainingEquipment路径的验收。Rejected、OutcomeUnknown、EOF、IOException不被解释成取消或物品事务已成功；测试不是实际Host、真实网络故障或原生UI验收。另有独立默认装备持久化回归 [`2c97a14c3`](https://github.com/balbalbal-tech/xinWuLin/commit/2c97a14c3d77dc68985fdf5990df8f2637d593fb)，远端 `dot/equipment-bag-persistence-20261108`：`tests/CombatTestNpc/EQUIPMENT_BAG_PERSISTENCE.md` 记录5份真实测试源码对86个经来源身份核对的生产DLL运行完整quick，465断言通过，含持久化faults；实际进程内服务/Store验证不等于新构建完整Host。capacity源码虽编译保留但未运行，TCP、Godot、fullClient未验收；这不把前述schema16的71条重标成默认路径。
- **任务弱引用与TLS**：[`8885cb585`](https://github.com/balbalbal-tech/xinWuLin/commit/8885cb585e16e6a44ad6cdadb852bd7079e3c3bd)，`task-guide-unified-ui-exchange-20261108`。`docs/qa/task-weak-retention-tls-20261109` 记录389检查/32真实loopback TLS场景，验证生产 `bc5971aa2` 的关联组件组合；独立36条GC试验另计。`NewRebindTaskFormAdapter` 是read-only展示桥，只接受Inspect并调用ReadTasksAsync，阶段不是操作许可；不能从这轮结果推导面板接取/领奖，更不是完整生产Main/Host或原生客户端验收。此限定针对该适配器，不否定其他明确授权的任务写操作路径。
- **地图初始坐标R格式**：[`04dcee46a`](https://github.com/balbalbal-tech/xinWuLin/commit/04dcee46a1468c85658895cf72e5bfc07b9a8f5a)，`cloud/map-bianjing-tianbo-travel-20261108`。两处初始输入从三位小数改为 invariant `R`；`tests/WorldMapInitialCoordinateDraft` 记录173地图/1730样本/7283检查，是实际地图数据源码链接的纯C#格式及静态绑定验证。父提交 `cbef6ded540fee3389c7535366e840a1d311444d` 的60条原生UI结果属于旧源码，不作为这次改动的原生UI证据；该04dc提交没有新增Godot输入、Host或移动验收。后续同分支提交 [`0ae2ca579`](https://github.com/balbalbal-tech/xinWuLin/commit/0ae2ca57973a2e3366f082e0fffd84662cf0b449) 的 `tests/WorldMapCoordinateBoundaryNative/README.md` 则记录针对当前R代码重新编译21份源码、运行时核验PE/MVID、PE/PDB配对与全部文档哈希，保留旧60条并加24条真实地图边界输入检查，共84条实际View原生输入通过。新增证据覆盖初始文本、长度、按钮、原生点击与同步请求归属，仍不含Main、Host/服务器移动、整画面或四段旅行验收。

`cloud/map-arrival-heading-design-20261108` 远端仍为 `ba3194aff6959004f3b6e1540beaa3acad31b028`。同名本地分支后续提交不纳入本索引的已发布成果。以上均不能用“已推送”替代合并、普通入口组合回归或原版完整支持。

`verify.py` 只校验固定Git对象、证据文本、main祖先边界和来源摘要；`validation.json` 保存结果。远端tip为本轮读取时快照，不保证以后不变。无构建、启动配置或存档修改。

## 本批增量：局部取消、只读选择与定位

以下固定提交均已发布但不在上述main基线中；只关闭各自实测的小边界，不新增原版行为结论。

- **Esc取消本地攻击选择**：[0c71daa8](https://github.com/balbalbal-tech/xinWuLin/commit/0c71daa8cb77492d48bc771fbcff20de4c5c4b55)，来源 `docs/attack-selection-cancel-20261109/README.md`。清click意图/selection及高亮，不撤销已发攻击、HP对账或步行；旧模态/传送取消优先。129条新增状态断言与947条既有检查组成1076条组件运行；Main按键/renderer只做静态接线核查，未执行Main/视觉验收，也未重跑TCP。
- **1267–1269只读任务选择器**：[29211d1c](https://github.com/balbalbal-tech/xinWuLin/commit/29211d1ca5ddd29c816cebf4786f4daf80fda3dc)，来源 `docs/qa/task-selector-native-20261109/README.md`。经原session串行入口关闭对白、等待Pending后Inspect；默认null有效性回调保持旧调用，失效排队正常返回且不关闭新owner对白。30项客户端检查分含真实Godot/TLS四次选择及受控exchange对白/排队场景，后者不冒充TLS正向对白；服务端另核4只读帧及Store字节/冷重开不变。布局只验1280×720，opt-in非Main，无接取/提交/发奖写入。
- **schema15到期提示**：[34f9135f](https://github.com/balbalbal-tech/xinWuLin/commit/34f9135fe104fd7e2c5dfb5ad3a8968cc6bb9542)，来源 `tests/MultiPartBagExpiry/README.md`。实际SelectedClient/controller、合成FrameCodec对端和受控时钟19条组件检查；到期提示与重开状态修正不改变CanConfirm/事务。不是原生Godot、默认TrainingEquipment、schema16或真实服务器事务，未重跑49/71套件。
- **地图入口底图定位**：[aa59ff13](https://github.com/balbalbal-tech/xinWuLin/commit/aa59ff1327e4c91413f250e6affce3e3a611f554)，来源 `tests/WorldMapPortalLocateNative/README.md`。64条实际View原生检查使用现有map25/8图片与标定，定位保留缩放；导航事件始终0。入口目录行是合成边界夹具，不证明这些入口属于原版数据；不移动/传送，不含渲染像素或权威移动验收。

本增量由同目录静态校验脚本核固定README字节与main祖先边界，不重跑任何组件、Godot或TLS测试。

后续同批固定来源：技能[95faaca3](https://github.com/balbalbal-tech/xinWuLin/commit/95faaca32cfc71dbc6ab4458315bcac1393d1797)新增默认关闭的独立NEW主动感知/打断组合，53真实TCP、12Bind/Preflight、8身份分域，非Main/动画/TLS；任务[40284c7e](https://github.com/balbalbal-tech/xinWuLin/commit/40284c7ef40abac477f6079e608001d2096bb5d2)修复排队旧对白关闭误关新对白，17真实Form受控exchange，非TLS/Main。具体隔离与未验边界见[FEATURE-GAPS后续条目](../../FEATURE-GAPS.md)，不将旧阶段结果累加为全量。

接入前置后续：[551cfcf5](https://github.com/balbalbal-tech/xinWuLin/commit/551cfcf54a88b536a2fa2f6a7b2dd35be9e2f1d6)完成真实选择到唯一Godot queued root，6TLS/73检查，默认Host/Main/selector尚未接；[93227dc6](https://github.com/balbalbal-tech/xinWuLin/commit/93227dc698a219fe022f92ebae79b807e60afba5)完成249真实源码/46Actor partial及真实模型五动作thin基线，非V4同intent动画/TCP/Main。两项仅解除各自前置，具体后续缺口见FEATURE-GAPS，测试域不累加。

最新有限接入：[22cfdbe8](https://github.com/balbalbal-tech/xinWuLin/commit/22cfdbe84c4be2570eda8427f77fd3d0c9387437)为默认关闭的同intent动画能力，TCP/真实Actor分域且Main静态、默认500ms恢复未保证；[47b515f5](https://github.com/balbalbal-tech/xinWuLin/commit/47b515f50fc869b32b0ec0669bb0b3b376456571)为43项实测的显式单会话TLS监听入口，完整BusinessEntry分派仍静态、真实部署/Main/selector未完成。详细边界见FEATURE-GAPS后续条目，不累加分域计数。

后续接入修正：[efa0ccca](https://github.com/balbalbal-tech/xinWuLin/commit/efa0cccad634397b213a565ccd3a94133a728cbc)以41条真实Actor检查验证同intent更早deadline只向前相位修正，Main/TCP/PS未重跑；[3ac034f4](https://github.com/balbalbal-tech/xinWuLin/commit/3ac034f4d248ee5833c0547f0658f62999000976)将真实只读selector显式挂到唯一queued root，26鼠标与5/5/7生命周期分域，非默认Main/完整guide。前述“selector尚未接”保留为旧提交边界，本提交仅关闭专用root挂载缺口。

躲避回归：[5cc66a66](https://github.com/balbalbal-tech/xinWuLin/commit/5cc66a66ecd411fbef6e98c1f87b35c73e9ae663)新增默认500ms合法移动躲避的281条真实TCP检查（含分片循环），生产未改、非Main/Actor/TLS；伤害归因是时间线而非wire intentId。任务独立启动scene因原进程guard中止，未发布且不计为3ac034f4的新完成能力，详见FEATURE-GAPS阻碍条目。

queued对白传输：[3e1ce929](https://github.com/balbalbal-tech/xinWuLin/commit/3e1ce9292e5de767375fa6d1d7452e934b45aef5)新增显式Begin/ACK/Cancel，60检查/7TLS含1267真实Genesis与六受控负例；1268/9仅前置拒绝。Begin非只读，未新增Accept/Submit或UI调用，独立scene原guard阻碍未关闭。

新增实际能力：[1aef0c94](https://github.com/balbalbal-tech/xinWuLin/commit/1aef0c94d5a739922d645e5007dd5d75cd51263b)为默认关闭独立NEW低血狂暴，43 Core/67 TCP/21+10配置分域，非原版/Main/Actor；[6d74fb70](https://github.com/balbalbal-tech/xinWuLin/commit/6d74fb701dcf4fd8f0ca6790cdd1692b3c694d49)为queued显式单次Accept，52/50/50真实事务分域，非通用幂等恢复/UI/Restore。旧条目“Accept未做”为旧提交边界，不覆盖此次有限传输接入。

后续有限闭合：[d0614abf](https://github.com/balbalbal-tech/xinWuLin/commit/d0614abf6e0c14f928bcb4923ffdd65e38098ebc)为显式持久OwnerBinding Restore，39/37真Directory冷开TLS检查，非未知Accept自动恢复/UI；[f10627e1](https://github.com/balbalbal-tech/xinWuLin/commit/f10627e1541555d95cacb5d5ad5ec6de0f1cfbf7)为已协商同intent NEW头顶剩余条，60实际Actor/Control投影检查，非像素/Main/TCP。默认无条，scene原guard阻碍仍在。

独占展示组合：[b8207ce6](https://github.com/balbalbal-tech/xinWuLin/commit/b8207ce622b0bea52b917bf1abd450831668a902)使readonly/guide共享永久handoff claim，显式guide复用唯一lifetime/Tasks；46/41/22/22四console模式分域，默认false保持，未接root原生guide/Main/受限登录scene。

专用原生对白：[6e286c6d](https://github.com/balbalbal-tech/xinWuLin/commit/6e286c6dbe626c1fe0b02987183fd4c6de48c4e2)为显式queued root到原DialogueForm，42原生+30独立pending协议检查；修复ACK等待展示误退休，未放宽发送门。非普通Main、NPC Actor点击或受限登录scene，旧“root原生guide未接”为历史阶段边界。

来源供给前置：[40b7bdf3](https://github.com/balbalbal-tech/xinWuLin/commit/40b7bdf368e079448c64441edf62501561e7bbeb)为显式协商的至多3个publisher快照，72源/8console模式；旧shape而非旧DLL兼容证据，尚无root/Actor点击接线，非完整roster或事务资格。

候选消费：[28db3581](https://github.com/balbalbal-tech/xinWuLin/commit/28db3581af31793a21b1b4999eb3360918359413)将同owner原快照/row经原guide串行入口消费，锁后失效拒绝；29/29/23为pre-null版本，最终legacy24验证null拒绝不伤合法owner，72源身份一致。root两文件仅静态，非Actor点击/原生入口重验，默认null与受限scene阻碍不变。

实际NPC拾取：[6bd4ee52](https://github.com/balbalbal-tech/xinWuLin/commit/6bd4ee5272d86e8678cbca52c8ac1b119889c00c)为68条真实三模型/Camera/CPU蒙皮AABB/PushInput检查，唯一adapter源码身份核验；fixture row非TLS来源，root/guide仅静态。sourceXYZ翻Z非sourceGround正式地图，非像素/Main/TLS整链，不与历史48/64/66相加。

二进制兼容修复：[98cbf1f1](https://github.com/balbalbal-tech/xinWuLin/commit/98cbf1f160312572bf860141424e4ed1436c3fa4)恢复四参Split ABI，固定旧caller在旧/未修/修后三依赖实证，ApiCompat及新五参四项回归通过；不改变wire默认形状。非实际Host业务或联合root/scene验收，组合内存风险仍在。

## 当前联合验收断点（计划，不是已通过）

来源供给40b7 → 同owner消费28db → 独立Actor拾取6bd4与旧root原生6e286是分域证据；98cb只修四参ABI。待验入口是实际TLS第三Ready原snapshot/row → root.MountNpcActors → 真实Camera/PushInput → 原guide Begin，不能用fixture row或外部entity参数替代点击。随后若关闭并通过原API重开再Accept，须分列为第二流程，不称一次点击直接完成接取。

联合依赖必须唯一：ABI修后Shared SHA256 `5f888f9446d5173a81b25baf28f4d0db11705bb9a88a99353352ecdb6e0176e9`（98cb results固定），不能同时装旧Host Shared或旧Actor Shared；实际运行还须核装载身份与任务GameConnection的单receiver版本。静态API兼容不证明整链业务或内存余量。原root峰值749292KiB仅余37140KiB至768MiB线；联合未验，不以资产文件大小推定运行上界。受限登录scene是另一失败目标，不能被此独立组合替代验收。
