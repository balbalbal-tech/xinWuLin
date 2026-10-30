# 189地图定义、原场景资源与原世界地图菜单，不是同一个数量

本报告追加在已冻结人口审计之后；只读原静态文件，没有运行原GS/Unity/APK，没有开放额外地图。

## 按资源证据分层

|证据层|定义数|可以说什么|不能说什么|
|---|---:|---|---|
|原Unity场景 + 已转换原生导航|29|已有原场景与导航闭包，现重建已验证可加载|不等于全部原任务/AI/活动完成|
|原Unity场景 + 现NEW点代理road|2|168/170现可体验点代理地图|不能称原NavMesh恢复|
|原Unity场景存在但引用转换失败|8|169/171/513–518原场景存在，失败有GUID证据|不等于全部无原导航；518仅已证指定Nav目录无所需GUID|
|定义 + Addressables场景/依赖条目，但指定源Scene目录无该unity|150|189定义中的这些确有打包索引见证，不是凭空虚构的名字|尚未检查bundle二进制/真实导航，不能当150张完整可还原地图或原版不存在|

以上是独立于“活动/实例类型”的资源证据轴，合计189。该源 `Assets/AssetUse/Scene` 完整树实际90项，其中43个unity+43个meta，另4项是Snipaste asset/png及meta，不是45个场景。43场景中39对应189定义；另4个519–522结婚场景不在这份map_info表，不自行补成新地图。

## Addressables：不只是字符串命中，但仍不是二进制已恢复

原catalog SHA256 `f98c75fb2d6b63ffdd0e8fc8af7851ef17ce5030ad6d722da4c4e7019ce5f012`。按标准LE7int解析10843 entries，按key/count解析18749 buckets，长度均精确结束。

189个定义全部各有唯一精确 `Assets/AssetUse/Scene/<resourceName>.unity` entry，ResourceType为SceneInstance，provider为BundledAssetProvider，并可解析到bundle dependency bucket（本表每个2项，场景bundle+shared shader）。`ROWS189.json`逐条记录entry、bucket、实际bundle地址，不只按文件名猜。

InternalIds有193条unity路径，189定义全部覆盖，额外4条就是519–522。**打包索引含条目 ≠ LFS/bundle原字节已取得 ≠ NavMesh可恢复 ≠ 原服当时开放。**本片没有下载大包或以目录元数据代替原数据。

## 原世界地图UI本来就不列全部定义

原 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8/WorldMapWindow.cs` 的 SetMapinfoGrid：

- 排除ID1、134、67；
- 排除 `type != 1`；
- 其余按搜索和分页显示。

套用当前保留的189条原定义，列表候选为129，另60不进这个列表。`OnSelectedMapSlot`→`LoadOtherMapTexture`只打开RoleMapForm，并不直接承诺服务器允许传送。界面13页常量不是所有地图都可玩的证明。

所以用户说“游戏没有那么多场景”完全可能指普通世界地图菜单/当时开放区域，而不是活动、实例及资源定义合集。本报告不据此断言原版实际上恰有129张可玩地图。

## 开放/禁用字段与显示门槛

原MapInfo序列化字段包括type/subType、level/player上下限、pop返回点及flags；本次检视没有简单enabled/disabled字段。WorldMapWindow列表代码没有统一开放状态校验；不能因此推出原服务器不存在其他活动、任务、等级、实例门禁。

此外原RoleMapForm.GetStaticCreature还排除 `flags.isPlaceholder`，仅显示prototype `isShowMinimap`，map106额外按TID/map_type过滤。这是原地图UI标记逻辑，不是完整刷怪权威，但已经说明当前NEW preview-all-spawns与原显示策略不等同。不能因当前配置行全显示就称原NPC/怪物行为完整复刻。

活动/实例分类来自上一片原MapInfo.Type enum：132 WorldMap、53其他明确type、4个type99unknown。这个分类不能与资源证据层混为“活动资源必定不可玩”或“WorldMap必定开放”。

## 未解决项

- 原服当时实际开放状态/可进入总集合仍unknown。
- 150个Scene目录未见定义的bundle二进制和导航是否完整尚未实查。
- 当前31是实际重建转换范围，不是最终白名单；158是未纳入这轮转换的定义，不是已证明158张完整可玩地图在排队。
- 天牢518精确导航资源配对由导航线继续核；没有绕过缺引用、没有引入新的临时road。

## 已提供jx2Res资源目录再次核对

固定 `jx2Res@80d85636b0cd82bd5f334a2a6a360f507f4abdb7` 的两个完整非截断树：`vn.adnx.jx2` 2014项、`install_time_pack` 4356项。按上面实际dependency的scene bundle文件名逐条查找，189定义中仅39条有匹配的已提供bundle Git元数据，恰好对应原Unity Scene目录的39条；另外150条在这两个树均未找到对应scene bundle。

这些39项元数据多为LFS指针对象，**不是已取得的bundle本体**。本报告没有将131/132/133字节Git对象当场景资源下载成功，也不把余150在指定树未见解释为原版绝不存在；可能仍涉及未提供资源/远程更新/不同构建，当前不能确定。

因此更准确的说法是：“已提供可定位场景候选39张，其中当前29原导航+2点road可用、8引用阻塞；另150仅保留定义和Addressables索引，尚无已提供场景本体证据。”不是“还有158张完整地图等待开发”。额外519–522有独立scene及bundle元数据，但不在189地图定义中。


## 复算方式与环境依赖

附带的 `audit.py` 是本次恢复工作区的审计脚本，不是任意仓库检出后即可运行的测试。它依赖 `INPUTS.json` 列出的原 Addressables catalog、固定 Scene/jx2Res 树快照及人口审计结果。`INPUTS.json` 记录每份本地输入的 SHA256 和长度；这些大输入并非全部包含在本证据包中。恢复所列字节与 `recovery-2350` 目录布局后，可从工作区根目录运行 `python3 recovery-2350/server/map-availability-source-audit/audit.py`。本包保留原始路径与来源，不将原脚本改写成不完整的“独立复算器”，也不声称取得未提供的 bundle 二进制。
