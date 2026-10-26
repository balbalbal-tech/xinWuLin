# 168 道路 mesh：精确输入缺口

本轮只评估下一增量，不影响已交付的 29 图 `main@703a35e`。

## 已核实

- 从已验证的 168 原 scene、MeshCollider `12245` 再次读取，mesh GUID **`3c1d49b3895824d4dae9b880babcee19`**，精确 **32 字符**，引用 mesh fileID `4300000`；MeshFilter `12244` 使用相同 GUID。
- 29 张成功地图的已保存 `sourceGuidIndex` 合计 **48,455 个不同 GUID**，没有这个 GUID。
- 另外定向检查 176 份已保存 map/source index、catalog、manifest、tree、envelope（约 26.1 MB）没有匹配。此前缓存 `.meta` 检查也没有匹配。
- 已连接 GitHub 代码搜索再次精确查询该 GUID、限定 `balbalbal-tech/jianxia2`，工具成功但结果为空。该工具搜索默认分支，索引范围未证明完整，不能据此断言固定版本或全仓库不存在该资源。

## 为什么现有 converter 不能给出路径

已验证原 `convert_maps.py` 第 67–74 行在初始化时遍历原项目 `Assets/**/*.meta`，临时建立 `self.index[guid] = asset_path`；第 328–348 行仅记录本次实际消费的 `self.used`，把这个子集写入每张成功地图的 `sources`。现有 map source indexes 是这些成功地图的依赖子集，不是原转换现场的完整 GUID → path 索引。

168 在全局缺 GUID 预检阶段被挡住，因此没有可读取的成功 `map.json.sources`。不能把另一个同名 `road` mesh 或名称近似的文件当成该 GUID 的资源。

## 最小所需输入

下列两条路径任选其一：

1. **原转换现场或固定版本原 Unity 项目的完整 GUID → asset path 索引**，其中含有上述精确 GUID 的唯一条目；或
2. **包含上述 GUID 声明的原 `.meta` 文件及对应 asset 的精确仓库路径**。之后对该 path 获取固定 `10997606fbcb870f23762487239e6a5fa9f7db72` 的 fresh GitHub metadata，核对大小不超过 16 MiB，才下载原 mesh 并验证 Git blob / SHA256。

若完整原项目已经在某个授权 executor，可先做一次本地精确查找，无需下载/枚举远端数千 meta：

```sh
rg -l --glob '*.meta' '^guid: 3c1d49b3895824d4dae9b880babcee19$' /path/to/pinned-unity-project/Assets
```

结果必须唯一且来自上述固定版本；零结果或多条结果都不能猜路径。

## 当前结论与下一验收

目前**没有精确 asset path，因此没有下载任何 mesh，也没有建立 NEW 可走三角导航**。已知 source `road/Layer28/RoadCol` 是合理候选，但真正成立还需原 mesh 顶点/索引、世界变换、非退化平面/坡度与拓扑连通性、可走出生点及路径检查。

原 NavMesh GUID `c3911e179bbfb6c439c9a1eb8e53590b` 仍缺失；即使将来道路几何验证通过，也只能单独标记 NEW `source-road-collider-triangles`，不能标记原生 NavMesh 恢复。

证据：`168-saved-guid-index-coverage.json`、`168-index-search.json`、`168-exact-github-code-search.json`。未修改原资源、全局预检、共享工程或 Git；未运行 GS/旧二进制。
