> **计数口径纠正（2026-10-26）：150仅为map_info对应catalog场景包名与固定tree的差集，不是缺少150张常规游戏地图，也不是自动补齐目标。189配置条目、43种tree场景包、原UI候选和已验收29图是不同口径。先读 [COUNTING-SCOPE-CORRECTION.md](COUNTING-SCOPE-CORRECTION.md)。**

# 真实 catalog：189/189 地图 key 与静态依赖已解析

**已从“同名候选”升级到真实 catalog key → scene location → bundle依赖层。没有新增NavMesh、road、渲染对象或地图准入证明；原29地图成果不变。**

## 真实字节链，不依赖猜测 SerializedFile offsets

1. intake提供 `/workspace/scratch/82170c2f696a/jx2res-intake-20261026/library-upload-20261026/catalog.bundle`，本任务再次核验：795,842 B，SHA256 `e03a6e8dd7d5249e4a49d5b9d5b3fba7c4eda7ce064e8f998b9fdcda32276292`，匹配固定jx2Res commit的原LFS pointer。
2. 已验证UnityFS目录：format7，头内Unity字符串`2019.4.40f1`，唯一CAB节点`CAB-13e414cb40348034127bb33e735a0d8c`。data block按真实block表给出的范围限定LZMA展开至8,545,240 B；未依据导出项目2021版本猜格式。
3. 已有tree事先固定catalog JSON大小8,540,936 B、Git blob `c6cffc8e7a5b98ce440ee0f158b4193b85a336d9`。对限定展开字节中所有可能容纳该长度、首字节为`{`的候选做完整Git blob比较；**唯一命中**，起点4304。该offset是内容身份匹配后的观测结果，不是自编SerializedFile结构偏移。
4. 恢复 `catalog-exact.json`，SHA256 `046a492d443e277835f5acfabad0e7d1a7db40e7885a2ee4252f32fea01100c2`；内容身份与仓库JSON精确一致。`extract_catalog_exact.py`可复验，`catalog-content-addressed-extraction.json`记录过程。

这证明bundle中包含了精确原JSON字节，**不证明我们已解析TextAsset对象表或AssetBundle.m_Container**。不声称还原了对象pathID；这里不需要安装UnityPy或任何软件。

## 解析依据及严格范围

读取了两种独立实现的格式源码，均仅作为文本、没有执行：

- Unity包1.20.5镜像中的ContentCatalogData、SerializationUtilities、ContentCatalogProvider；分别Git blob `df1c236f57de955c6daf116f2e267f6d1f3d26b8`、`211ae0b479c11a082a0000d12a4c3c89b10c1470`、`6831c6ebc0cea91c6b1c085fd179c594b72f1acb`。
- 独立[AddressablesTools实现](https://github.com/nesrak1/AddressablesTools/blob/master/AddressablesTools/Catalog/ContentCatalogData.cs)，Git blob `d56ee2b388f8ed37f793b91651f7b8b8318bdbeb`；`ReadResources`的key/bucket/entry顺序与上述格式一致。

已保存精确原字节并再次核验Git blob：`format-reference/source-identities.json`。**格式兼容不等于证明本游戏Addressables版本是1.20.5。** 原settings该版本字段为空，仍保留未知。

参考ContentCatalogProvider的bundle分支是加载TextAsset后解析其JSON；它与settings的local-catalog-in-bundle声明和此次精确JSON恢复一致，但这只是来源明确的参考实现，不是对游戏二进制provider代码进行反编译的结果。[源码](https://github.com/needle-mirror/com.unity.addressables/blob/1.20.5/Runtime/ResourceProviders/ContentCatalogProvider.cs)

本次独立Python reader只接受实际观测到的compact JSON profile：ASCII key tag0、JSON extra tag7、空InternalIdPrefixes、没有旧版m_Keys。四表全范围、索引、key唯一性、primary反向绑定、额外记录边界、依赖环及深度均检查。extra中assembly/class字符串只保留为数据，**绝不加载程序集、反射创建对象或调用游戏代码**。未知profile fail closed；未实现“通用所有Unity版本解析器”。

## 结果

| 项 | 已核实 |
|---|---:|
| locator keys / buckets | 18,749 / 18,749 |
| resource entries | 10,843 |
| AssetBundle resource entries / extra options | 5,391 / 5,391 |
| SceneInstance entries | 193 |
| map_info加载键精确匹配SceneInstance | **189 / 189** |
| 额外4个SceneInstance | 519–522婚礼场景，仍不加入189地图 |
| 四packed表尾字节 / 悬空索引 / 重复key / 依赖环 | 0 / 0 / 0 / 0 |
| 新serialized scene/NavMesh/road对象证明 | **0** |
| 新准入地图 | **0** |

四packed表（key719,554 B、bucket240,044 B、entry303,608 B、extra4,534,111 B）全部从解码结构重新编码到**逐字节相同**，不只是“输出几个看似正确的名字”。25项新单测通过，另原17项source/矩阵检查保持通过。

189 scene location的internalId全部精确为`Assets/AssetUse/Scene/<原loadAddress>.unity`。location记录的provider是BundledAssetProvider，resourceType是SceneInstance；catalog另有全局SceneProvider配置。两者均原样保留，不把它们与catalog本身的ContentCatalogProvider混为一谈。

## 重要纠正

### mapbound是纹理，不是导航

真实key **`168`** → keyIndex15666 → entry10580 → `UnityEngine.Texture2D` → `Assets/OtherAssets/Texture/mapbound/168.png` → bundle entry3932。

`mapbound_assets_168.bundle`不是168 scene的catalog依赖，不应放进“先恢复NavMesh”的下载队列。其18,167 B的原LFS声明与catalogBundleSize一致，但payload仍未取证；名称也不能赋予它其它玩法用途。

### 地图507/508不能按名称拼bundle

原加载键分别含空格：`10507_shimenshouxizhan 1`、`10508_shimenshouxizhan 2`，scene路径也保留空格；真实依赖bundle却是`scene_scenes_10507_shimenshouxizhan1.bundle`与`...10508_shimenshouxizhan2.bundle`。此次按真实key/bucket/entry依赖解析，未做名称替换或修正原数据。

### 150个scene bundle缺于此固定tree，不是catalog缺key

catalog全部5,391 bundle记录中，恰好150个scene bundle basename在固定完整tree里无对应文件；其它5,241个catalog bundle basename均有目录候选。tree另有catalog/startgame/updateform三个非主catalog bundle，以及新手村同名的第二份副本，合成目录总数5,245。

这说明当前快照没有包含那些150个目录项；**不证明远端更新源、其他版本或其他位置不存在这些资源。** 不构造/请求猜测更新URL。install_time_pack与RuntimePath的运行时重定位机制也尚未证明，故目录对应保留为“精确basename候选”，不冒称实际加载路径已测试。

## 最小后续下载（只列清单，未擅自下载）

### 优先证据试点：168

`10168_yanzhixiaozhu` keyIndex13397 → scene entry9425 → dependency keyIndex18233（值`1777721659`）→ bundle entries **4937、0**：

| 文件 | catalog声明bytes | 已有LFS pointer一致 |
|---|---:|---|
| `vn.adnx.jx2/assets/aa/Android/scene_scenes_10168_yanzhixiaozhu.bundle` | 999,783 | 是；OID `e075da0682c4c08ccdb6a4286e490f6f7409c350baa1f48e6cb6e16913c073aa` |
| `vn.adnx.jx2/assets/aa/Android/37b79cc81a4f760e00a53924468da54a_unitybuiltinshaders.bundle` | 125,978 | 是；OID `225c8109be59b85790b1415d9ec4c97dc7e7ce6716b298807893d0ae924bf948` |
| 合计 | **1,125,761** | 实际payload仍待SHA验证 |

选择168不是因为其bytes最少，而是已有13MB原scene的精确NavMeshSettings/RoadCol witness，能最快检验新包是否填补原缺口。catalog静态闭包未列独立纹理/mesh bundle；这不替代scene内部的NavMesh/road/Sprite/Texture对象引用检查，也不证明所有动态加载资产已闭合。

### 按catalog静态闭包声明bytes排序

518:719,817；168:1,125,761；170:1,476,111；515:1,681,814；514:2,328,283；516:2,779,250；169:4,034,406；513:4,591,169；171:10,126,546；517:17,475,633。

精确每条依赖的路径、entry、hash/CRC/size与tree候选在 `ten-map-catalog-download-order.json`。未读LFS pointer的文件仍须先核对声明OID/真大小，下载总量按去重闭包计算；不能把catalog m_Hash当LFS SHA256。

后续scene对象解析必须先取得真实scene bundle并核验SHA，再检查它自身的SerializedFile版本/type tree。catalog包的Unity字符串不能单独保证所有scene文件同版本。选择匹配parser属于该阶段；当前没有安装UnityPy、AssetsTools.NET、Unity或执行任何源内容。

## Lua同事可直接用的已验证key链

`main.lua` keyIndex14151 → entry9803 → TextAsset `Assets/Lua/main.lua.txt` → bundle entry3871 `lua_assets_all.bundle`，catalog声明11,328 B，与已有LFS pointer大小一致。七个TextAsset都依赖该bundle：AttrName、Base、GetDBEntry、main、NetBuffer、RunScriptArgs、SpellLevelArgs.lua。**这是catalog链，不是七份Lua payload已取得或执行。** 已将完整索引交给portal脚本分支。

## 复验与交接

```bash
/usr/bin/python3 jx2res-map-dependencies-20261026/extract_catalog_exact.py
python jx2res-map-dependencies-20261026/decode_catalog.py
python jx2res-map-dependencies-20261026/test_catalog.py
```

- `catalog-decoded-index.json`：完整key/location/dependency/extra记录，保留每表offset与entryIndex。
- `map-dependency-matrix.catalog-v2.json`：189行最终元数据矩阵，原type/flags、NEW基线及导航对象未验证状态不变。
- `catalog-map-summary.json`、`catalog-bundles-missing-from-pinned-tree.json`：覆盖和准确缺项。
- `catalog-decoder-validation.json`、`catalog-tests.log`：全表校验和25项测试。
- 原 `map-dependency-matrix.json` / `minimal-download-sequence.json` 是上传前历史阶段，保留但不再作为最新catalog结论。

所有输出只在本scratch目录；未改生产、Git、29图准入或动态实例；未重复下载用户资源，也未执行Lua/APK/GS/Unity。
