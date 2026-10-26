> **计数口径纠正（2026-10-26）：150仅为map_info对应catalog场景包名与固定tree的差集，不是缺少150张常规游戏地图，也不是自动补齐目标。189配置条目、43种tree场景包、原UI候选和已验收29图是不同口径。先读 [COUNTING-SCOPE-CORRECTION.md](COUNTING-SCOPE-CORRECTION.md)。**

# 后续补包选择：150缺包与10图闭包

本次只统计已验证真实catalog及已有源码/目录；**没有下载新文件、运行游戏或推测远端地址。**

## 能否直接沿明确资源URL继续取150缺包？

**当前证据不能。** 全catalog的5,391个bundle InternalId都以
`{UnityEngine.AddressableAssets.Addressables.RuntimePath}` 开头；150缺scene包也全部如此，后接 `\Android\<bundle>`。InternalIdPrefixes为空；全部10,843个locator中明确HTTP/HTTPS地址为0。

catalog使用stock AssetBundleProvider/BundledAssetProvider及SceneProvider，provider初始化data为空；当前settings声明local catalog in bundle、startup catalog更新禁用、extra初始化数组为空。settings的“RemoteHash”只是key名称，其InternalId仍是RuntimePath本地路径，不能按名称当作远端host。

所以，catalog中的路径是**精确但带运行时占位符的资源路径**，不是已验证可访问的下载URL。不能将它改成猜测CDN地址，也不能把key存在当作文件已发布。

## 150缺scene包声明值是否为空/placeholder？

| 项 | 结果 |
|---|---:|
| 缺scene bundle数量 | 150 |
| catalog声明bytes合计 | **887,460,300 B**（846.35 MiB） |
| 单包最小 / 最大 | 290,405 / 31,051,051 B |
| size<=0或非整数 | 0 |
| 非32位hex或全零hash | 0 |
| 非uint32或为零CRC | 0 |

这些字段是**格式合法、非零的catalog声明**，不是已验证的实际bundle bytes。尚未能用payload校验Hash128/CRC/真实大小；也没有这150包的LFS OID。不能仅因非零就宣称包已发布/一定可下载。catalog m_Hash（Hash128）不是Git LFS SHA256；Unity bundle CRC也不能不加区分地用压缩文件普通CRC32代替。

150地图的静态依赖闭包共162个去重bundle，声明总量888,083,335 B；其中12个依赖已有tree basename候选，共623,035 B，其余就是上述150 scene包。缺项范围仅限固定commit `80d85636b0cd82bd5f334a2a6a360f507f4abdb7` 的完整tree，不是全游戏/所有发布渠道的不存在证明。

**精确150路径清单：** `missing150-exact-paths.json`（每项含mapId、原key、scene路径、catalog InternalId原文、bundle entry、声明size/hash/CRC）及 `missing150-runtime-paths.txt`。这些是catalog路径；没有伪造一个“仓库内存在”的路径字段。

## 哪些scene key与实际bundle命名不同？

189条真实依赖中只有以下两条不满足简单`scene_scenes_<loadAddress>.bundle`拼名：

- Map507：`10507_shimenshouxizhan 1` → `scene_scenes_10507_shimenshouxizhan1.bundle`
- Map508：`10508_shimenshouxizhan 2` → `scene_scenes_10508_shimenshouxizhan2.bundle`

key和scene路径的空格都保留；bundle名由catalog实际依赖给出，没有修改原数据。其它地图仍同样按catalog边取依赖，而非因碰巧命名一致就跳过验证。

## 仓库已有候选的10图：最小去重包集合

十图为168–171、513–518。它们的catalog静态闭包仅需**14个不同bundle，声明共45,148,223 B（43.06 MiB）**；逐图简单相加46,338,790 B会重复算共享依赖。mapbound不属于此集合。

| bundle | 声明bytes |
|---|---:|
| scene_scenes_10168_yanzhixiaozhu.bundle | 999,783 |
| scene_scenes_10169_tianyahaijiao.bundle | 3,908,428 |
| scene_scenes_10170_dongfanghuazhu.bundle | 1,350,133 |
| scene_scenes_10171_yunshanzhidian.bundle | 10,000,568 |
| scene_scenes_10513_duobaoqibingzhunbei.bundle | 4,433,275 |
| scene_scenes_10514_duobaoqibingyi.bundle | 2,170,389 |
| scene_scenes_10515_duobaoqibinger.bundle | 1,530,987 |
| scene_scenes_10516_duobaoqibingsan.bundle | 2,577,750 |
| scene_scenes_10517_chengdu1.bundle | 17,349,655 |
| scene_scenes_10518_tianlao.bundle | 593,839 |
| 37b79cc81a4f760e00a53924468da54a_unitybuiltinshaders.bundle | 125,978 |
| audio_assets_liu_shui.bundle | 50,673 |
| audio_assets_niao_ming.bundle | 31,916 |
| audio_assets_xiao_huo.bundle | 24,849 |

十scene及shader候选位于 `vn.adnx.jx2/assets/aa/Android/`；三个audio候选位于 `install_time_pack/assets/assetpack/`。**运行时assetpack重定位尚未证明**，因此这里只确定可供核验的仓库文件路径，最终必须验证其LFS身份和实际payload。完整精确路径、hash/CRC、共享地图、已知LFS pointer列于 `ten-map-deduplicated-downloads.json`。

按最小传输：先518 scene＋shader，共719,817 B；按最强已有原场景引用证据：先168 scene＋shader，共1,125,761 B。168已有精确NavMesh/RoadCol witness，故更适合对照恢复试点；两文件LFS pointer也已核验。十图整体包齐仍不是“十图已恢复”，须继续对象引用/导航/渲染/转换验收。

## 已有源码里是否存在另一个重定向入口？

**有热更新设计的静态消费者，但没有已确证的host/version/重定向配置。**

- 原decompiled `UpdateMgr1.cs:54,56,173,232–278`：以AppStart.UpdateURL和服务端配置hotfix值构成`{UpdateURL}/jx_hotfix/ver_{version}/Android/`；配置请求由AppStart.WebSite构造。该份源码的UseUpdate为false。没有实际WebSite、UpdateURL或hotfix版本值，不能执行模板地址。
- 原 `ResHotfixMgr.cs:19,28–30,49–117,146–150`：处理Res目录的res_version/settings，然后CheckForCatalogUpdates→UpdateCatalogs→DownloadDependenciesAsync。它证明有此设计，不证明当前catalog含远端地址，也不提供150包可访问位置。
- Unity重建源码 `Boot/AppStart.cs`：UpdateURL默认空，可能从StreamingAssets/cfg/appstart.txt读入；**这是重建代码，不当作原retail配置证据**。重建 `ResPathBase.cs`只构造本地路径/file URI。
- 对当前保留的47份相关C#文本做限定检索：InternalIdTransformFunc、TransformInternalId、WebRequestOverride、RuntimePath、assetpack、AssetPack、AssetDelivery均无命中。scope、逐文件SHA及搜索词在 `resource-acquisition-facts.json`；不是全仓库/未取得的原程序中绝无重定向的证明。
- retained hotfix.txt给的是资源文件名、校验/长度等记录，没有下载host，不能把它当base URL配置。

**决策依据：** 目前可以请求补齐明确14包（或先168+shader两包），或恢复可用的受支持Git LFS取文件通道；150缺包需要额外原资源归档/匹配发布源，或提供有实际host与版本的原settings/catalog/启动配置后再验证。不能凭当前RuntimePath模板自动联网取它们。

统计JSON：`resource-acquisition-facts.json`。独立只读peer复核catalog索引PASS；新增25项+原17项检查均通过。无新的准入或动态副本动作。
