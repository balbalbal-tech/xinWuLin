# 场景计数口径纠正

**“150”不是游戏缺少150张常规地图，也不应直接变成补齐150图的开发或上传目标。它只是：189条 `map_info` 引用对应的 catalog 场景包名称，减去在这个固定仓库 tree 中找到的39种，所得的目录差集。此前“缺150场景”的简称容易误导，应停止使用。**

本次仅重新统计现有配置、真实 catalog、固定 tree、原世界地图 UI 源码与 prefab，并只读取一个133字节的 LFS pointer；未下载任何新场景 payload。

## 已核对的不同分母

| 口径 | 数量 | 能证明什么 |
|---|---:|---|
| 原 `map_info` 配置行 | 189 | 配置定义，不等于常规开放地图 |
| 这些行不同的 sceneId / loadAddress / SceneInstance entry / .unity InternalId / scene bundle entry | 各189 | 没有发现这些配置彼此只是同一个 catalog 场景的别名；仍不证明189套独立美术或玩法 |
| 原地图显示名称 | 186 | 太虚幻境130–133四行同名，但路径不同 |
| 整份 catalog 的 SceneInstance entries | 193 | 189配置引用 + 4个 `jiehun` 命名场景条目 |
| 固定仓库 `scene_scenes_*` 文件路径 | 44 | 包含一个相同资源的双路径存放 |
| 按场景包 basename 去重 | 43 | 39个命中map_info，另4个是上述catalog-only条目 |
| 已验证原生导航、已通过现有验收的地图 | 29 | 本轮没有增加可玩准入 |

**实际不同美术地图数量、实际开放的常规地图数量：现有证据不能给出一个可靠总数。** 不同场景文件可能对应准备区、战场、分层、命名变体等，但不能只凭名字推定共享几何。未在这个 tree 中出现，也不能据此断言旧残留、未发布或全游戏不存在。

例子：成都2与成都攻城战517原type分别1和30；太虚幻境130–133均type10；师门秘室135–144共10行type12。这些不应全算成玩家理解的独立常规大地图。新手村武林盟1与武林盟134有不同路径；168–171与519–522的`jiehun`条目也不同，尚未证明它们的美术复用或实际玩法启用状态。

## 原 WorldMapWindow：列表与图上标记不是同一个数字

`WorldMapWindow.cs:147–184` 的列表循环排除 `Id=1/134/67` 和 `type!=1`：

- 原189行中，type1 `WorldMap` 132行；按上述规则剩 **129个列表配置候选**。
- 当前仓库有包名的39行中，只有 **30个**符合列表条件。
- 这是列表入选规则，不是运行时实际展示、资源已存在或能进入的证明。分页、搜索、UI状态仍会改变实际显示项。

原 `WorldMapWindow.prefab` 另有 **78个数字命名地图标记对象**，与留存 `world-regions.json` 的ID/坐标/尺寸逐项一致：

- 76个命中map_info；888/889没有相应map_info行。
- 78个中 **74个自身 `m_IsActive=1`**；67/134/888/889为0。
- 74个self-active标记都命中map_info，其中 **26个**命中当前仓库39行。
- 78个记录总数与39的交集为28；不得把78当“实际可见地图数”。74也只证明自身静态启用，不证明父级、运行时可见或准入。

## 当前39项的严格配置分组

不按印象把全部type1叫野外，也不因 `isDungeon=false` 就认为没有活动/实例。189行该flag全部为false，不能替代MapType语义。

| 原配置依据 | 数量 | 名称 |
|---|---:|---|
| `isMainCity=true` | 8 | 成都、汴京、襄阳、泉州、扬州、玉融峰、大理府、凤翔府 |
| 其他type1 `WorldMap` | 25 | 新手村武林盟、成都府南、峨嵋、唐门、少林、泉州府西、泉州府北、汴京府东、五毒教、明教、丐帮、天波杨府、武当、翠烟、昆仑、汴京府南、杏花村、雁门关、会宁府、武林盟、胭脂小筑、天涯海角、洞房花烛、云山之巅、天牢 |
| type6 `HuaShanZhiDian` | 1 | 华山105 |
| type3 `GuildHome` | 4 | 夺宝奇兵准备513、夺宝奇兵一514、二515、三516；保留原枚举与名称的不一致，不擅改分类 |
| type30 `GongChengZhan` | 1 | 成都攻城战517 |

另4个仓库/catalog条目是 `10519_yanzhixiaozhujiehun`、`10520_tianyahaijiaojiehun`、`10521_dongfanghuazhujiehun`、`10522_yunshanzhidianjiehun`。这里“婚礼”仅为明确 `jiehun` 命名层归类，没有map_info行，不代表婚礼系统可用。

门派：留存GS原 `faction_head.lua` 确有10门派表，但使用GS地图ID，不能直接替代客户端map_info ID；现有客户端配置未提供足够专门字段，故不把25项强行拆成“10门派已确认+其余野外”。教学：原表确名“新手村武林盟”，但名称不证明完整教学流程。玉融峰按原flag列入主城组，不根据现实地名擅自改归类。

## 两处武林盟不是两个副本

- `install_time_pack/assets/assetpack/scene_scenes_10001_wulingmeng.bundle`
- `vn.adnx.jx2/assets/scene_scenes_10001_wulingmeng.bundle`

两路径指向同一个Git pointer blob `2ad0b4d6f5d7c5eae9f2b6eb2a00e8db214e187d`；独立读取并重算blob身份通过。pointer内容指定同一LFS SHA256 `eb2899f4bd7c5cf96f9caf56ed5adfd8d2e1e95a568a9efa1464d5b2f34b7249`、真实对象大小 **18,192,469字节**。因此是同一资源的两个存放路径，不是两个不同场景或两个玩法副本。本轮没有取该大文件。

## 后续采用的边界

- `missing150-*` 历史文件保留为**固定tree差集审计**，不是用户需要补齐的150图清单或正常地图计数。
- 39/43仍是资源目录层，不能直接等于可玩地图；现有29验收成果不变，另外10项仅为可优先核查的资源候选。
- 原MapType16（例如map164剑冢）与NEW静态测试分类继续分离，不新增动态副本权限。
- 精确数字、各组ID、原始文件hash、重复pointer、独立口径及限制见 `counting-scope-correction.json`；可运行 `python audit_counting_scope.py` 复算。独立复核已确认上述计数、prefab标记及active状态。
