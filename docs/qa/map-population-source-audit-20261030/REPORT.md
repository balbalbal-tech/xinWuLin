# 当前地图人口与未接入地图：只读审计（2026-10-30）

固定 main `8a29f347926ca81a4a5f11c61f1afb0c0c494e63`，48 个配置/分片按 Git blob 与本地逐一一致。本次没有改生产、没有运行原 GS、没有把地图资源目录数量当地图数量。

## 结论

- 当前开放 31 张：29 原导航转换 + 168/170 两张已有 NEW 点代理 road。配置 NPC **748**、Monster **6097**、Portal **78**。
- 原保留客户端 `map_info` 有 **189 条地图定义**，`scene_info` 189 条；resourceName 去重 **189**、sceneId 去重 **189**。这不是“原版189张都实际可玩”的证明。资源模型表1679条更不能当地图数。
- 当前还未接入 **158 条**定义：150 `NotConverted`、8 `SourceReferenceConversionFailed`。详见 `UNOPENED158.json`；每条保留名称、资源名、人口数、source type/subType 和当前缺口。
- 31 仅是目前转换/验收范围，不是最终白名单。原始可玩全集仍未知，不能把所有活动、实例、占位定义都直接作为普通开放世界。
- 168/170 的保留人口源都为0 NPC、0 Monster、0 Portal；这只证明当前源快照无这些放置行，不能证明原版地图空，也不能代替脚本/活动人口。

## 31 张逐图配置

| ID | 地图 | NPC | 怪物 | 传送实体 |
|---:|---|---:|---:|---:|
| 1 | 新手村武林盟 | 57 | 218 | 0 |
| 2 | 成都 | 81 | 0 | 3 |
| 3 | 成都府南 | 5 | 164 | 4 |
| 4 | 峨嵋 | 14 | 268 | 4 |
| 5 | 唐门 | 14 | 814 | 3 |
| 7 | 少林 | 18 | 370 | 3 |
| 8 | 泉州府西 | 2 | 250 | 2 |
| 9 | 泉州府北 | 1 | 181 | 4 |
| 12 | 汴京 | 87 | 0 | 3 |
| 14 | 汴京府东 | 8 | 218 | 4 |
| 22 | 襄阳 | 49 | 0 | 3 |
| 25 | 泉州 | 65 | 0 | 3 |
| 27 | 五毒教 | 12 | 206 | 3 |
| 29 | 扬州 | 49 | 0 | 4 |
| 33 | 明教 | 13 | 0 | 1 |
| 34 | 丐帮 | 11 | 469 | 3 |
| 35 | 天波杨府 | 10 | 591 | 1 |
| 36 | 武当 | 12 | 930 | 4 |
| 37 | 翠烟 | 12 | 214 | 2 |
| 38 | 昆仑 | 18 | 0 | 2 |
| 39 | 汴京府南 | 1 | 254 | 3 |
| 41 | 杏花村 | 3 | 425 | 3 |
| 67 | 玉融峰 | 35 | 1 | 2 |
| 71 | 大理府 | 26 | 0 | 3 |
| 86 | 雁门关 | 22 | 176 | 4 |
| 93 | 会宁府 | 50 | 55 | 2 |
| 105 | 华山 | 1 | 1 | 0 |
| 107 | 凤翔府 | 36 | 0 | 4 |
| 134 | 武林盟 | 36 | 292 | 1 |
| 168 | 胭脂小筑 | 0 | 0 | 0 |
| 170 | 洞房花烛 | 0 | 0 | 0 |

## “已放置”具体证据边界

解码 packed population 的30177行全量，逐图实体角色计数与189条coverage一致、ID唯一、provenance/sourceId表关联形状一致。当前31图的6097怪物和748NPC，与既有真实Main逐图证据的6845个可见实体总量匹配；该旧证据的entityCount明确不含78传送实体。因此不能拿可见怪/NPC数量冒充所有原传送特效完成。

本次引用 `client/configured31-same-baseline-coverage/coverage.json` 的实际Main逐图加载、点击移动和可见Mesh证据，没有重跑、也不冒称是本次main二进制。它明确原模型、任务、原传送链接未全验证，最小QA资源闭包有占位模型。人口方案是保留客户端行的 NEW preview-all-spawns，不执行原脚本/trait/stage/activity gates。原worlddb本体目前只得到LFS指针，本次不能独立重新解析原二进制覆盖率。

## 有来源的地图类型，而不是按名称猜测

原 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8/MapInfo.cs` 的 `Type` enum：132条 WorldMap，53条有其他明确enum（如门派密室、活动、比武、帮会、战场），4条type99超出该enum，标unknown。subType原数字保留，不根据名字猜。4条unknown为148海外孤岛、165回风寨、167夺宝奇兵二层、511同心试炼。源flags.isDungeon在此快照全false，不能据此否认其他type表示的活动/实例语义；也没有证据将某条称“测试地图”。原代码只读副本在original/，未执行。

## PC GS 是不同集合

`source-populations-v1/maps-000..038.json` 有693个不同GS mapID，却只有255个不同stem；server1选择318个ID/158个stem。重复stem可能是配置复用，不能自行等同独立场景或推断实例生命周期。原配置摘要还记载8692 unresolved region、3814 fixed records reported但仅48 materialized、32933 dynamic candidate points，故更不能宣称GS人口已全还原。

目前明确跨版本runtimeBinding仅2条：GS100→手游25为IdentityOnly、投影Unknown；GS105→手游8为ValidatedDisplayPlan但明确NEW投影策略。其余691条无显式绑定。`GS693.json`逐条列selected/source行/区域缺失/绑定，不把名字相同当可信坐标映射。原GS实际可玩总数没有得到证明。

## 八条转换失败

169天涯海角、171云山之巅、513夺宝奇兵准备、514夺宝奇兵一、515夺宝奇兵二、516夺宝奇兵三、517成都攻城战、518天牢。当前canonical converted资产根无这8目录，catalog无原导航/实验导航。原source-witness ZIP仅含29个unity，未含这8的场景文件。具体缺引用原因已由导航线独立复查，见下方补充；仍不能从状态标签断言原bundle资源不存在，也不以新road绕开原几何修复。

复核注意：本审计最初把旧Main的entityCount与NPC+Monster+Portal相加比较，断言失败；检查逐图差值恰是Portal计数后，改为正确的NPC+Monster可见实体范围。没有修改旧证据或将传送显示验收混入怪物/NPC验收。

## 八条失败的实查补充（导航线独立证据）

`recovery-2350/map-reference-failures/EVIDENCE_MANIFEST.json` 的10项证据已得到：原失败报告是 **failed-missing-source-references**，在convert_maps执行几何转换之前，因为场景引用GUID在Assets meta索引找不到而跳过；不是Windows换行/hash错误、也不是已证原导航解析失败。GUID缺数：169=133、171=351、513=204、514=199、515=13、516=11、517=804、518=16。

天牢518已取得同版原unity3,836,887字节，16缺项实际为11Sprite、4AnimatorController、1NavMeshData。原场景确引用导航GUID `2fe37badee0411f46b052183a1d11aca`；固定原仓库Assets/NavMeshData目录的29个asset/meta（完整58项树），全部原meta与本地witness逐blob一致，但没有这个GUID。只查了该精确目录，未声称整个APK/bundle都没有。其余7张不能照天牢结论外推。

### 一个可执行的下一小片：天牢518精确资源闭包恢复

先从已授权原APK/bundle静态索引寻找同版场景→NavMeshData的精确配对，核原GUID/对象引用及11Sprite、4Controller引用，不创建假导航、不替换road、不按名称猜。拿到原导航之后才运行现导航转换器并做实际ContainsSegment/入口连通/真实Main加载验证；原人口只有1NPC、0怪物，放置仍必须按原行及模型验证。若拿不到精确原导航，保持不可进入并记录阻塞，不先新增catalog白名单。这是有明确缺项与验收门槛的小任务，**当前尚无证据足够宣布可发布第32张**。

若天牢同版导航无法从已有资源恢复，另对515/516等较少引用缺项逐场景分类，或150个NotConverted定义中选已拥有完整原导航/渲染见证的一张；“缺项较少”不等于已可玩。不能为满足新增地图数量而降低导航证据门槛。


## 复算方式与环境依赖

附带的 `audit.py` 是本次恢复工作区的审计脚本，不是任意仓库检出后即可运行的测试。它依赖工作区中的 `recovery-2350/combined-client` 固定配置副本、`client/configured31-same-baseline-coverage/coverage.json`、`map-reference-failures/RESULT.json`，以及 `assets-restore/client/assets/maps` 的本地存在性观察。原始输入身份由 `MAIN_BLOBS.json`、`REGISTRY_BLOBS.json` 和 `original/SOURCE.json` 保留。只有恢复这些精确输入与目录布局后，才可从工作区根目录运行 `python3 recovery-2350/server/map-population-audit/audit.py`。本包发布的是审计证据和原脚本；未承诺包含全部外部复算输入，也不把脚本文件存在当成独立可移植测试通过。
