# Map25 纹理当前 main 状态（2026-11-16）

## 检查范围

固定当前 `main@16f025e7d7943939df8fa4c6ed8b0be9d4319ff1`。按 [Map25 纹理差集](default-map25-entry-assets-20261112/map25-texture-delta.json) 的 887 个 target texture ID，在当前 `client/assets/maps/textures/{textureId}.png` 路径核对工作树字节、Git 跟踪状态、SHA-256 与 PNG IHDR 尺寸。该检查是静态文件核验，不运行 PNG 解码器、Godot、MapLoader 或玩家入口。

## 当前观察

- 887 个 target 路径全部存在并已由当前 Git tree 跟踪；本次检查没有目标文件的工作树修改。
- 887/887 文件的 SHA-256 均匹配 Map25 差集清单中从 map.json 得出的预期摘要；PNG IHDR 尺寸均与清单一致。873 个唯一摘要对应的文件总大小为 29,759,600 bytes。
- 差集清单中的 125/125 个 Map8 donor 也存在；donor→目标映射逐项满足预期 SHA-256、声明文件大小及 IHDR 尺寸，125 个 donor 文件共 1,817,125 bytes。没有复制或覆盖文件。

## 对既有差集的解释

原报告中的其余 762 个 target／748 个唯一摘要是“未在被比较的 Map8 donor pool 中找到”，不是“当前仓库缺失”。本次发现它们对应的 Map25 target 路径已经在当前仓库内，且字节摘要与 Map25 预期一致；本次没有判定这些文件最初来自哪个素材池，也没有把历史 Map8 差集数据改写为当时错误。

该结果只关闭当前仓库中 Map25 纹理文件的存在性、摘要与 IHDR 尺寸检查。它不验证 PNG 完整解码、材质/纹理引用加载、完整 bundle 身份、Map25 渲染或完整地图/玩家流程。
