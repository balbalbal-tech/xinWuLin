# 剩余地图恢复：10 张原 Scene 预检失败图

日期：2026-10-26。原版资源固定于 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`。本报告不改变本轮 29 图入口，也不把目录记录数当作实际可进入地图数。

## 修正分母

在精确 `Assets/AssetUse/Scene` 目录索引范围内：

- **189 条配置 = 29 张已转换图 + 10 张有原 Scene、但转换前 GUID 预检阻断的图 + 150 条未找到该目录中精确对应 Scene 文件的配置。**
- 目录共 43 个 Scene；多出的 4 个是 `10519`–`10522` 婚礼场景，不在这 189 条配置中。
- **10 张失败图不能统称“已有原 Scene + 已验证原 NavMesh”。** 现有 linkage 对它们全部记录 `NoMaterializedNavigationSource`；29 个 NavMeshData 文件的目录存在，不证明另外 10 图分别引用了它们。
- 150 的目录缺项不等于整个原仓库、其他资源目录或打包资源中全局不存在；其他来源检索属于另一条证据链。

## 每图已证实失败原因

原转换 `catalog.json` 与 `conversion-manifest.json` 一致：下列地图均在 **`Converter.direct_missing` 的全场景 GUID 索引检查** 被阻断，尚未进入几何转换。并不是已经证明 mesh 解码、导航预算、引擎加载或渲染失败。

| 配置 ID | 地图 | 原 Scene 字节数 | 日志缺 GUID 数 | 当前可确认的具体缺项 |
| ---: | --- | ---: | ---: | --- |
| 168 | 胭脂小筑 | 13,365,662 | 1 | 已取原字节：缺的是 `NavMeshSettings.m_NavMeshData`，见下节 |
| 169 | 天涯海角 | 3,093,695 | 133 | 尚无 scene 字节，不能可靠归类引用组件 |
| 170 | 洞房花烛 | 20,480,241 | 1 | `e5e279d7d3326a04d9e38a5f129f9d35`；组件类型未取证，不类推为 NavMesh |
| 171 | 云山之巅 | 2,742,104 | 351 | 尚无 scene 字节，不能可靠归类引用组件 |
| 513 | 夺宝奇兵·准备 | 7,477,873 | 204 | 同上 |
| 514 | 夺宝奇兵·一 | 13,613,074 | 199 | 同上 |
| 515 | 夺宝奇兵·二 | 37,776,840 | 13 | 同上 |
| 516 | 夺宝奇兵·三 | 14,634,161 | 11 | 同上 |
| 517 | 成都·特别场景 | 33,368,148 | 804 | 同上 |
| 518 | 天牢 | 3,836,887 | 16 | 同上 |

全部日志缺项合计 **1,733 个不同 GUID**。只读扫描本 executor 中 97,259 个唯一 `.meta` 文件，未找到这些 GUID 的声明；10 场景在取证前本地文件与 17 个顶层恢复 ZIP 中均无 payload。**这是缓存缺口，不是全局原资源不存在的证明。**

## 168：真实原字节取证

首次 10 MiB 预算因最小候选仍有 12.75 MiB 而停止。root 明确改为只允许取 168 单图、16 MiB 上限后，使用新鲜固定版本目录 metadata 返回的 `download_url` 下载，大小与 Git blob 精确验证；未下载 170 或其他 scene。

- 原文件：`Assets/AssetUse/Scene/10168_yanzhixiaozhu.unity`
- 字节：`13,365,662`
- Git blob：`48b81f028170417ce9f02b2d2e5bd6b0c1ec2b7f`
- SHA256：`10267ac22528406e66788ca58c9e114813aed4256596d5f03fbaf403f39d0b60`
- 本地只读证据：`source/10168_yanzhixiaozhu.unity`

原第 113 行、Unity class `196`、对象 fileID `12250`：

```yaml
m_NavMeshData: {fileID: 23800000, guid: c3911e179bbfb6c439c9a1eb8e53590b, type: 2}
```

这就是日志中唯一的缺 GUID，非注释、非空 fileID、非可忽略光照或脚本字段。已缓存 NavMesh `.meta` 中没有该 GUID。**不能通过删掉这条预检就宣称恢复了原导航。**

该 scene 包含 6,094 个 SpriteRenderer、1 个 MeshCollider、1 个 BoxCollider；其非 builtin 直接 GUID 共 124 个，当前缓存一个也未命中。因此“原转换日志只缺 1 个 GUID”并不意味着本 executor 只需补 1 个文件：旧转换现场原本已有的其他 123 个 GUID 依赖也尚未物化到本 executor。

### 可研究但尚未成立的 NEW 导航路线

原 scene 确有明确道路碰撞体，不是任意碰撞面猜测：

- GameObject `19`，名称 `road`，Layer `28`，Tag `RoadCol`。
- MeshCollider `12245`：enabled、非 trigger；`road → Collider → Scene` 全父链 active。
- 其 MeshFilter 与 MeshCollider 均引用同一 mesh GUID：`3c1d49b3895824d4dae9b880babcee19`。
- 道路局部平移 `{x:1.1168255,y:0,z:11.683103}`；父链变换为单位变换。
- **该 mesh 的精确 `.meta` 与几何 payload 当前未缓存，未验证顶点、索引、坡度或非退化可走三角。**

最小实施路线：先取得该 GUID 对应的原 mesh + `.meta`，验证 Git blob / SHA 与场景引用；再验证三角拓扑、世界变换、地面坡度/高度、出生点以及路径连接。如果通过，可单独提出明确标记 **NEW `source-road-collider-triangles`** 的临时规则；保留原 NavMesh 缺失说明，不伪写 `unity-native-navmesh`。恢复渲染仍须继续完成原 Sprite → texture / material 闭包，不能用占位贴图或假地形补数。

## 其余 9 图的最小恢复路线

1. 取得精确固定版本 scene 字节并核验 Git blob；优先小体量的 169、171、518 或单 GUID 的 170，具体次序按下一轮资源预算决定。
2. 运行本目录只读 `inspect_scene_missing.py`，将每个缺 GUID 精确归属到 component class、对象、字段及原 NavMesh 引用链。不能按缺 GUID 数少就放行，也不能把全部缺项一概称为 Sprite。
3. 若缺的是原 NavMesh，按 GUID 恢复对应资源；或在原道路几何有完整证据后走独立 NEW 道路导航方案。若缺 active renderer / tile / texture / collider 必需依赖，恢复其原始资源与 `.meta`，不以同名文件替换。
4. 若最终证明仅是未消费且非玩法必需的元数据，才评估有明确作用域、记录原版差异的转换器策略；目前没有这种证据，故未删除全场景预检或修改转换逻辑。
5. 通过原始依赖闭包、四个 core 文件身份/预算、配置 admission、client/server 纯测试与真实地图渲染后，才能计入“实际开放”。

## 核验文件与限制

- `ten-map-audit-summary.json`：10 图完整缺 GUID 清单、场景 Git blob/大小与修正分母。
- `168-download-receipt.json`、`168-component-attribution.json`、`168-road-candidate.json`：168 字节、组件和道路候选证据。
- `cache-lookup.json`、`168-cache-dependency-lookup.json`：只读缓存查找范围与结果。
- `converter-source-provenance.json`：原转换代码从已有回执还原并再次验证 Git blob；代码未改。
- `fixture-tests.log`：**8 项诊断 fixture 通过**，包括原 `direct_missing` 纯方法会在几何阶段前阻断 MonoBehaviour GUID 的结构验证；这不是证明本批缺项可忽略，也不是任何地图转换验收。

未运行 GS、旧二进制、Unity/Godot 引擎；未改原资源、共享工程、Git、地图 admission 或 29 图发布补丁。尚无任何额外地图可宣称已开放。
