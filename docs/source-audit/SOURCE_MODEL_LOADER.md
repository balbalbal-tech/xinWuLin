# 不依赖全项目导入缓存的原模型加载器

`client/World/SourceModelLoader.cs`只做原资源加载，不选择替代外观，不改变动画、shader、场景投影或服务器数据。

## 为什么需要

恢复工作区没有旧 `.godot/imported/*.scn`。已有 `.gltf.import` remap本身不是模型缓存；仅调用ResourceLoader可能得到空模型。全量导入1530个模型和地图不是本轮小模型恢复所需。

本实现读取精确的原glTF、同名bin、原PNG，把字节嵌入临时GltfDocument输入，直接GenerateScene并打包为PackedScene模板。该路径在独立空导入缓存项目中用生产文件测试，不写主client `.godot`，不下载任何东西。

## API与生命周期

- `SourceModelLoader.Instantiate(exactResGltfPath)`：返回尚未挂树的Node3D，失败返回null，查看`LastError`。调用方仍按原流程施加SourceMaterials/SourceRenderOrder与人物投影
- `SourceModelLoader.Clear()`：释放全部缓存模板，不删除仍存活的角色/武器实例。切换大场景或会话结束可调用
- `CachedModelCount`、`CachedPayloadBytes`：缓存数量和原输入字节预算统计
- 默认上限64个模板、64MiB原输入，LRU淘汰。该数字是原文件输入预算，不等于Godot最终CPU/GPU资源内存；解码后的资源会更大，现存演员还持有自己的资源引用
- 实例API `new SourceModelLoader(smallerModelLimit, smallerByteLimit).Create(path)` 用于独立测试或独立生命周期；上限不能超过默认64/64MiB。Dispose与ClearCache释放模板
- 仅主线程使用；它不是后台加载或并发资源API

## 边界与防越界

- 只允许manifest.json中精确列出的 `res://assets/characters/<源名>.gltf`
- 文件名只容许有界ASCII字母/数字/下划线/横线及内部空格。原语料确有 `monster_10385 1.gltf`；不为方便而更名
- glTF只允许一个同名 `.bin`，byteLength必须吻合；PNG只接受 `textures/<16位小写hash>.png`
- 拒绝网络、data URI、绝对文件路径、父路径、百分号转义、反斜杠和符号链接；不是过滤后再继续读取
- 限制glTF 8MiB、单bin32MiB、单PNG16MiB、最多32张图片；PNG签名、IHDR与尺寸验证，最多8192单边/16,777,216像素
- 未知模型、损坏资料、超预算或导入失败均fail-closed，通过LastError报告；不使用球体、演示角色、近名资源作为fallback

## 实际验证

2026-10-03 06:25 UTC：独立Godot4.6.3 mono构建0警告/0错误，**652条断言、19个原clip通过，干净退出**。

- 链接生产SourceModelLoader.cs，独立项目无原.godot预导入缓存
- 12个player原动作、4skin实际CPU蒙皮变化；原hurt/death、真实戒刀wea_knife_5手骨跟随
- 两个修复NPC idle、monster10001五动作、渔父左右道具
- 路径攻击/外部URI/symlink/损坏PNG/长度错误均拒绝
- 模板缓存命中、LRU、数量与输入字节上限、Clear；淘汰或清理后已实例化模型仍持有有效mesh

稳定证据为 `tests/SourceModelLoaderProbe/verified-result.json`、`verified-build.log`、`verified-runtime.log`，其中含所有生产输入哈希。`frozen-slice-sha256.json`列出本小切片。

这证明原模型可在没有预导入缓存时运行、播放与变形；不等于主client联网、图形像素、地图遮挡或完整战斗已经验收。

```sh
DOTNET=/path/to/dotnet GODOT_BIN=/path/to/Godot_mono \
NUGET_PACKAGES=/path/to/already-installed/packages \
python3 tests/SourceModelLoaderProbe/run.py
```

测试中的坏资源仅生成在忽略的 `.runs/` 临时目录，不修改生产glTF、源Unity或manifest。
