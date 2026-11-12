# 168/170道路与29原生导航图：资源解码不等于入口准入

固定当前源：xinWuLin@5ab053bfc485c450e186067a48994ba72181d76f。仅定向官方源码/配置及字节校验；没有引擎、存档、Host或新导航执行。没有修改地图测试冻结包。正式行链接、配置JSON pointer与blob见 evidence.json。

## 配置与导航不是同一类

两个配置都有189条地图记录，不是189图可玩。maps.v1.json与maps.NEW168-170.v1.json均有29条NativeNavigationAvailable；后者另给168/170添加experimentalNavigation，仍保留SourceReferenceConversionFailed、原navigationSha256/entryX/entryZ/entryPolicy为null。其原生29列表为1,2,3,4,5,7,8,9,12,14,22,25,27,29,33,34,35,36,37,38,39,41,67,71,86,93,105,107,134。

168：客户端/scene ID168，NEW runtime1000168，资源10168_yanzhixiaozhu；170对应170、1000170、10170_dongfanghuazhu。不能把这些命名空间混作原GS地图号。两配置均明确originalGsPairingRecovered=false。

原生导航用navigation.json.gz，schema1内kind=unity-native-navmesh-v16，核scene/source commit与原生Contains(entry)。道路用NEW-navigation168.json或NEW-navigation170.json，经RegisteredCandidate装载；规则NEW-point-agent-on-source-road-v1，不是NavigationMesh还原。RoadAdapter.RuntimeAdmitted和IsOriginalNativeNavigation均固定false，单独Compile不授予运行权（Catalog 77–120；RoadAdapter 5–29）。

SourceRoadRegistry登记两条原场景/mesh身份：源revision10997606fbcb870f23762487239e6a5fa9f7db72；168场景Assets/AssetUse/Scene/10168_yanzhixiaozhu.unity、mesh Assets/Mesh/pb_Mesh248494_0.asset，252顶点/250三角；170场景10170_dongfanghuazhu.unity、mesh Assets/Mesh/pb_Mesh-277290_0.asset，321顶点/319三角。Scene/mesh SHA、GUID、缺失native GUID与矩阵/几何pin见证据。本轮核实的是官方注册源标识，不是重新取得原Unity场景/mesh原字节或执行原引擎；不能由常量宣称原完整碰撞、半径、净高、动态障碍或原GS配对已恢复。

## 两种“默认”必须分开

API的默认NavigationUse=NativeOnly，不准入道路；仅显式NEW-map168-point-agent-isolated-test-v1或NEW-map168-map170-point-agent-isolated-test-v1允许相应精确集合，且Bundle必须存在。Catalog只把已准入道路加入PlayableMaps；evaluation对象本身不是权限（NavigationPolicy 44–73，NavigationUse全文件，Catalog 26–32、116–133）。

但现有Start-ConfiguredWorld.ps1 345–347在没有-NativeOnly时主动选择maps.NEW168-170.v1.json及两路隔离测试选项。这是脚本的明确NEW选择，不可因API默认而写成“现启动脚本永不进道路”，也不能把脚本选择当作道路真实入口验收。

## 四核心、渲染与出生门

道路四核心是map.json、NEW-navigation{id}.json、ground.json.gz、rendering.json.gz，区别于原生四核心的navigation.json.gz。RoadBundleContract校验结构/source身份、资源预算与纹理路径，返回audit.RuntimeAdmitted=false。bundle内digest是当前源中的诊断元数据，不能笼统声称每个常量hash都被当作装载门比较；RegisteredCandidate另核source身份及几何结构；当前worldMatrix仅核12项长度/有限值，geometry虽写入BinaryWriter缓冲区却未与registry摘要比较，不能称geometry/matrix pin已完整强制匹配。冻结输入的原字节hash和可选协商navigation identity校验须与这些运行时结构检查分开。

WorldMain320–327先RequireRuntimeAdmission，再按experimentalNavigation选择专用道路loader；普通LoadConfiguredWorldMap要求原生navigation sidecar，不把道路静默降级为原生（MapLoader79–97）。道路loader验证四核心/候选后，还在entry中心和周围8个±0.05点检查road.Contains与真实ground可采样、有限高度；随后才卸旧图、创建纹理、source renderers和point-picking碰撞面（Road loader17–78）。单独PNG解码成功没有执行这些门、渲染资源创建或替换/卸载生命周期。已独立完成的r3只覆盖168：95份独立PNG经官方Image解码及尺寸检查，覆盖98目标引用，实际exit0、2.273秒，outer验收通过；不覆盖170。该纯GDScript解码结果没有验证Mono运行，日志仍保留dotnet未找到/hostfxr加载失败。旧r2字体缓存预算失败原样保留。不能据此改写RuntimeAdmitted或称道路可进入。此处引用已有运行记录，不是本专题新增执行，记录身份与范围见evidence.json。

原生entry采用NEW-largest-native-polygon-center-v1；道路entry采用NEW-max-triangle-inradius-entry-v1-not-original-spawn：168约(17.7779388,0,8.0462380)，170约(30.8144392,0,15.5496979)。两者都是当前入口政策，不是原出生点证明。Entry默认优先25、显式start必须RequirePlayable；还会按实际资源可用性限制catalog（Entry86–108）。

## 跨图不是恢复原道路出口

Entry从population保留portal字段，并构造NEW四海传送使图。Travel20–44只在PlayableMaps间生成NEW-guide，源/目的坐标取各自ConfiguredEntry；原portal还受地图类型、可导航坐标等门控制。Prepare47–61要求当前scope、源接触半径/整段可走、目的RequirePlayable与Contains后才产生proposal。提案不是持久写入或客户端成功装载证明。本轮未逐条核定原168/170真实出口/抵达点，不把NEW-guide网络称为原连通关系。

## 一个明确的下一准入缺口

**把“完整纹理可解码”与“道路entry可呈现”之间的四核心联合检查独立成一道可审查的CPU准入证据。** 对真实168/170四核心分别核RegisteredCandidate身份/entry、实际ground九点覆盖、runtime选项精确集合及协商navigation identity；同时保留NativeOnly拒绝道路、缺bundle拒绝、道路不能走原生loader的负对照。不得用synthetic43的合成nav或98 PNG解码代替。

截至本次冻结尚无这项联合CPU准入的正式通过证明，源级准备与后续实跑应分开。这是下一测试建议，本轮没有执行。即使该联合CPU检查通过，仍须另证纹理/renderer/collision资源构建、关闭/失败清理、服务器出生与跨图提交、客户端接收/装载的完整实际链；不能升级为全31可玩或原导航等价。测试预算/引擎窗口需另定，本专题不改任何冻结包或启动配置。
