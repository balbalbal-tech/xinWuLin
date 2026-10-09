# 原来源与NEW边界

## 已证原规则

| 内容 | 原来源 |
|---|---|
| 293在玄慈接，玄明交 | gtask_main.txt:248 |
| 前置是完成283，无单独等级/门派/路线谓词 | gtask_condition.txt:256；gtask_head.lua:1161–1193 |
| 空完成条件为真 | gtask_data.lua:37–43 |
| 接取3360加1，不是设置为1 | gtask_prize.txt:188；gtask_head.lua:1713–1722 |
| 交付请求20EXP，无Lua倍率 | gtask_prize.txt:177；gtask_head.lua:1668–1674；globalfunctions.lua:333–342 |
| 接取与交付各3格/50重量储备 | gtask_main.txt:248；globalfunctions.lua:300–308 |
| 任务293完成位3017/8192与四组任务槽 | gtask_head.lua:20–40；gtask_data.lua:169–206 |
| Cancel_Task与Skip_Task均-1 | gtask_main.txt:248；本候选不提供取消/跳过操作 |

这里的20是传到原生ModifyExp的请求值。原生引擎最终经验上限、自动升级或其他副作用未由这些Lua证明。原注释中举例的数字误差不能取代实际代码。

## NEW只读计划约束

1. 只支持当前重建中的合法普通顺序283完成态，要求完整BusinessStore验证和真实完成收据，且当前Sect1/Route0。不能由仅完成位或任意布尔值获得计划。该范围比原condition305窄。
2. 只预览3360缺省为0的首次293；拒绝非0计数器。原Tv仍被准确描述为加1。原规则不要求计数器0，本候选为免引入未支持的前史而收窄。
3. 只支持所有10个活动槽和30个辅助槽为空的输入，不覆盖原引擎允许的其他并行任务；不自行清理脏槽。
4. 必须无持久化成长/制作/已恢复技能活动。计划不代表alive、地图、权威接触、session/owner、未保存运行态或网络命令已经获准。
5. 目前沿用 `StarterStoryPolicy.AwardExperience` 的2,000,000,000余额cap，且不自动升级。它是明确NEW的既有重建规则。
6. PlanId、generation、完整存档preimage SHA、原收据SHA、来源摘要和每阶段revision都是NEW一致性机制。摘要不带密钥，不能证明整个本地文件未被恶意整体重写，不是GS签名。
7. 所有投影保存在immutable副本，不触碰真实Tasks、EXP、Sect、Route、等级、技能、背包、HP和磁盘。没有293接受/完成回执，也没有fake cold-load成功声明。
8. 存在aggregate host callback时直接拒绝，不执行或假定其结果。该限制明确把当前实现留在隔离只读域，未来宿主适配器必须实现受保护的当前authority检查。
9. NEW revision容量预算是两次任务事务加 `FactionTravelPolicy.ReservedRevisions(p)` 的当前返程预留。少林Away态不得让预览消耗返程revision；两个revision计数均按这个契约判断。极值/恰好余量覆盖独立算术和真实Away存档上的显式计数器边界布置，任务、经验、地图、旅行收据均不伪造；原计数恢复后再验证完整前像与真实返回。

## 不可绕过的下一步

- 增加293接取/完成receipt存档域以及所有受影响全局验证；旧域向后冷读不改写。
- 给Quest283 EXP-tail和后续成长/兔怪/技能兼容加入真实246事件，不通过放宽尾余额校验绕过。
- 接受后真实存档必须包含3360=1、活动293与接取receipt；交付必须由该真实前态创建而非使用本候选完成预览。
- 真实3格/50重量在两个独立事务时刻重新核验，同时检查身份、容量、未保存状态、authority/contact及其他活动。
- 原子替换/失败关闭/冷读/请求重放的293事务专门测试，不借用283事务通过作为293提交保证。
- 玄明必须先完成GS spawn与权威接触、客户端模型/导航/对话的来源绑定，不从worlddb派生服务端权威。

## 玄明引用核对（仅静态）

已重新核验现有FactionTravel原 `settings/npc_search.ini` 的长度和SHA256。第557行区块204，第570–572行是玄明及1540,3154。原 `maps/map_list.ini:116–118` 定义204为中原一区/少林。`npc_search.ini`提供搜索目标，不独自证明spawn、碰撞、脚本绑定或可交互实体。

现有 `shaolin-npc-semantic-anchors.json` 将视觉玄明列为client场景10007_shaolin、entry1240、spawn15285、model4082/npc_10052、Unity84.718399/75.499901；这里只引用既有视觉记录，不将其转成服务器spawn。本任务未运行、修改或验证客户端逻辑，客户端逻辑基线仍为 `28a9d045635b830e32b03ef55364de13c1c4f6d8`，worlddb仅视觉。
