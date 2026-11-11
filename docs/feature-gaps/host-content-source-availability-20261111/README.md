# 45项 Host Content：原字节可用性与玩家入口影响

固定对照：当前 main `1a1a5d288a5a1f890e02173223e33e868efef794`，原输入清单基线 `50fee8474d7b3dc35af59f954c1a691f0b52bdb1`，原 GS `5988037fa7f800370581c30c23d3b12a37655a9c`。本专题只确认来源身份和静态消费条件，没有恢复资源、改玩法、编译或运行 Host、Lua、游戏。

## 结论与分类

这45项是待补齐的输入文件，不是“仓库丢了45个资源”。固定 main 的完整 config 与 server-business 子树中，45项的路径、大小、Git blob 均与原清单相同。没有发现大小写或改名导致的这45项缺口。

- **44个 Lua 路径，30个唯一原文件：可从已有归档精确恢复。** 三个现有原字节 JSON 容器已经逐项核验；未写回资源路径。
- **1个 other.txt：已证明原版与当前仓库条目存在，但本轮未获得并验证完整原字节。** 不能说它不存在，也不能将结构化配置或任务摘录当作已恢复的文件。
- **0项新增执行或玩家验证。** 原输入清单的未恢复状态不因本报告改变。可恢复、已落地、组件已验、完整玩家已验是四种不同状态。

逐项的45条路径、字节数、blob、归档记录指针、当前消费条件和下一动作见 [evidence.json](evidence.json) 的 `targets`、`originals`、`consumers`。同一blob在成本目录和原技能目录出现两次时，保留两个独立部署目标。

## 第一优先：城市任务入口，不扩大为全部地图故障

`server-business/Online/CityTour/Resources/original/settings/item/other.txt` 的固定身份为：

- 1,917,130 bytes；Git blob `9e3571b29c42198aedd71b76e5984ca1b6be45d5`。
- 声明 SHA256 `06fb4e0834ff35e85a2d883ff4363c80422fc76ce2ae8533798ed862a7a31378`。这是 [原表 manifest](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/CityTour/Resources/manifest.json#L35-L41) 的声明，本轮没有对完整表重算该值。

[BusinessServer.cs:90–99、131–134](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/BusinessServer.cs#L90-L99) 中，CityTourRoot 非空才加载该 catalog；训练与新手镇配置又显式依赖 CityTourRoot。加载发生在打开 Store 前。

[CityTourCatalog.cs:50–83](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/CityTour/CityTourCatalog.cs#L50-L83) 会读取 manifest 的全部8个原文件，再核任务、奖励、物品行。other.txt 对应新手上衣包等来源；只有任务行摘录不足以满足此加载路径。因此，该资源未落地时不能宣称这套城市任务及依赖入口已具备完整输入。它不是当前所有 Host profile、schema14/22 或地图切换失败的证明；地图素材本身不属于这45项。

须注意 [ReadVerified:142–146](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/CityTour/CityTourCatalog.cs#L142-L146) 的旧 length/hash 参数只是来源说明，当前实现实际做有界读取。本报告的独立字节校验不能归功于该方法名。

下一动作：保留完整原表缺口，只接收同版、完整、三重身份匹配的原字节。不得填空表、拼造任务子集或换用 other1.txt。

### 物品发放的另一个边界

[Host项目:60–61](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/Jianxia2.BusinessHost.csproj#L60-L61) 把同一 other.txt 另映射到 `SourceItems/Resources/original/settings/item/other.txt`。这是一个输入、两个输出用途，不是第46个独立缺口。

但 [SourceItemCatalog.cs:71–75、92–125](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/SourceItems/SourceItemCatalog.cs#L71-L125) 的 Shipping 和普通 LoadDirectory 已使用 SourceItemConfiguration.Current；显式 LoadDirectoryRaw 及三参数 LoadDirectory(..., configuration:null) 会读取 loose 原表；Shipping 与普通两参数路径不走该分支。不能从项目文件别名推断当前任务发物普遍受阻。

现有物品配置分块是结构化表示，本轮没有拼接、解压或反编码重建完整 other.txt。SourceNativeItemTemplateKeyConfiguration 虽有按物理行组装字节数组的代码，但当前代码没有把该数组与声明的总长度、blob、SHA256做一致性比对。保留其潜在来源线索，不把声明或历史报告升级为本轮原字节证明。

## 第二优先：成本源完整性与既有技能参数

[RuntimeSkillCostSource.cs:8–33](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server-business/Online/ActiveSkills/RuntimeSkillCostSource.cs#L8-L33) 在相关 BladeRoot Combat/Field/Endurance 配置启动时遍历全部成本行。它在选择 lua-level-cost 或 server-table-default 之前就读取脚本，所以“成本来自表”也不能省略这些 Lua 文件。原45项中的19个 runtime-skill-sources 路径全部在可恢复名单内。

三个已有原字节容器的整文件和所需记录均已独立校验：

| 容器（config/skill-configuration/） | 容器 bytes | Git blob | 本次覆盖 |
| --- | ---: | --- | --- |
| literal-sources.inventory-00.v1.json | 52,066 | 0af0582c36f8e0945cd031d7a5b530080bfbf70e | 19唯一Lua / 33目标路径 |
| literal-sources.batch-02.v1.json | 60,060 | 28f670aec9171559665df4932da53e1e36233a8a | 6唯一Lua / 6目标路径 |
| literal-sources.inventory-13.v1.json | 284,191 | 3d76772ddfdcd5b28471bc9209b38d4e49bfc15d | 5唯一Lua / 5目标路径 |

容器均声明 `source-bytes-not-runtime-admission`。本次只是严格解码已有 base64 字段并在内存核 length、Git blob、SHA256，未猜编码、改换行或执行 Lua。所有30条又匹配固定 source-script-index 的原路径、大小和blob；详细记录指针与完整链接在 evidence.json。

恢复时必须保留各消费者的边界：

- 金刚2376/2380、梅花2374/2377、烈炀1056/1069/1070/1201都有源读取闭包；补子源不代表补了子效果。金刚成本owner仍有明确未集成分支。
- 无影42/188/189是现有NEW有限三击参数源。190/191在源验证方法里被读取，但本轮未闭合该方法的实际调用者，也不新增它们的伤害执行。
- 阳炎2458根参数已有读取。2465/2481当前根类明确列为未实现的关联效果/气值owner；两个原文件的Content恢复不改变该结论。
- 原技能参数、成本源与NEW观察式300ms普通攻击链不能互相替代。此次没有认定原701、冷却writer、取消退款或完整技能链已经完成。

## 最小下一步与验收边界

1. 根据45项ledger，在新的独立资源恢复候选中精确恢复44个Lua目标；每一目标验证 length/Git blob/SHA256，保留原目录区分和重复映射。不要修改已有冻结输入记录来制造“当时已经完整”。
2. other.txt 保持单独待证，不生成替代内容。先取得可证明的完整原字节，再核两处部署用途和实际profile。
3. 资源恢复完成后，另行确认输出目录与所选profile的完整输入。编译成功也不能证明通配Content全部复制，更不能证明玩家入口、技能结算、切图或重连通过。
4. 本报告是独立FEATURE-GAPS增量；不覆盖旧文档，也不把其他未发布候选当当前 main。


