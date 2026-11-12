# 默认地图25入口与资源差集

固定当前仓库 `xinWuLin@b9385d97327635785f3064646dde2a126eaa0293`，原客户端 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。这是已有[普通入口对照](../ordinary-launch-baseline-correction-20261109/README.md)与[传送边界](../../FEATURE-GAPS.md#fg-travel-003自动触发地图指南与原脚本执行分开)的窄补充，不重复Map8组件或跨epoch静态审查。完整源身份与逐行摘录见[evidence.json](evidence.json)，逐目标资源差集见[map25-texture-delta.json](map25-texture-delta.json)。

## 新闭合的来源事实

原44处理器读取ObjGUID、InstGUID及Vector4；实例变化时按InstGUID.MAPID查MapInfo，继而由sceneId查ResourceModel.strFile，并另比较SceneInfo.strSceneFile的文件名。LoadingForm把选定场景交给AddressableManager；LoadComplete最终调用45完成消息。收到42进入地图又是另一处理器。此证据不提供原GS如何选新角色出生地图、坐标或失败重试策略，不能把25或导航面中心称为原版出生规则；也不将原45等同当前分页ACK。

当前两BAT启用ManualLevel与CharacterDirectory，脚本在未指定StartMap时置25。Entry把start交给真实角色工厂，fresh创建实际使用catalog.Entry(start)，existing分支打开原aggregate后校验已存位置。当前25配置入口为(70.40000534057617,78.9333381652832)，政策明写NEW-largest-native-polygon-center-v1。它也不同于导航sidecar声明的既有camp spawn(61.0,49.9)；后者不是默认角色入口的替代证据。本轮没有改出生策略或存档。

## 具体资源缺口，不是重新转换地图25

当前25四核心的本地原字节与固定远端目录Git blob逐项相符，共43,151,238字节；其中map.json为39,790,637字节。无需再次下载或重新转换这四文件。本次只核原字节及所列字段，不替代完整地形/渲染结构校验或Godot消费。

实际map.json声明887个纹理目标、873个唯一SHA256。与既有Map8素材池逐字节比对后：

- 两图目标路径无交集，不能直接把Map8目录当作25的完整目录。
- 125个25目标可复用已经保留且重新核SHA256的Map8 PNG字节，共1,817,125字节；物化时仍须写入25声明的目标路径并计量真实分配。
- 其余762个目标、748个唯一SHA256未在这个明确的Map8素材池中找到。差集仅针对该池，不声称仓库、其他电脑或所有本地来源均缺原图；本轮未下载或复制任何PNG。

189条配置仍分29个NativeNavigationAvailable、150个NotConverted、10个SourceReferenceConversionFailed；168/170的两项NEW道路实验包含在最后10条内，不能再额外相加或说原NavMesh已转换。默认启动选择这两项实验与29个native组成31图；这些是配置与源码准入，不是31图运行通过。

## 最小下一步与验收边界

先按差集为默认25准备独立材料恢复清单：复用四核心和125份已核原字节，针对剩余748个唯一摘要查找精确来源，按762个目标关系补齐，再核887目标及PNG结构、尺寸与完整bundle身份。获取前重核固定远端目标元数据与实际大小，单独提出材料/镜像预算，不沿用Map8窗口或额度。此文与清单不授权执行恢复、SDK或引擎。

随后才考虑25的真实MapLoader组件及fresh入口点观察。它仍不能代替普通玩家链：ClientInputs会读取默认全部native/实验导航身份，WorldSave还要求完整All31地图集合；即使25素材或Map8组件通过，也不能裁成8/25两图便称默认启动通过。真实默认角色、Host State/Roster、Main mount、最后页ACK及恢复控制须独立验收。保留现有同步Mount、早期页可ACK、失败不回滚Host以及旧owner隔离结论，不推导新的stale跨序缺陷。

本轮仅静态原源与材料核对，无生产修改、Git操作、SDK、Host、Godot或新玩家验收。

