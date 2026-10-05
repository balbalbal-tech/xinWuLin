# 泉州原场景与李丰收模型：独立渲染验收

2026-10-05。官方Godot4.6.3.NET已在真实云桌面窗口中显示原泉州场景全景及李丰收模型近景，并通过O/N键切换、F12原生PNG保存及Esc退出。本入口只检查客户端原素材，没有服务器连接、登录、移动权限或GS坐标变换。

## 原素材闭包

来源固定为 `balbalbal-tech/xinWuLin@734547111a317ff8f5a90921732b79f7bcfe398f` 的已有转换资源；其原Unity源提交为 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`。

- 原泉州场景10025：map.json、rendering.json.gz、navigation.json.gz、ground.json.gz，合计43,151,238字节
- 场景引用的887张PNG原纹理全部齐备，不用替代图或重绘素材
- 原npc_10088.gltf、对应bin、原PNG及完整原模型manifest.json
- 共895个地图/模型文件、74,751,853字节，逐文件同时核验SHA256及Git blob，见[闭包清单](quanzhou-asset-closure.json)。这些原资源已在仓库中，本提交不重新加入它们
- 复用已经验收的原SimHei字体，SHA256为aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8，额外验证但不混入上述895文件计数

原场景文件 `Assets/AssetUse/Scene/10025_quanzhou.unity` 的转换来源SHA256为45f662b274c95d140e8c868e928c8b36052c751e338c14667ab126c04d8b8441。默认Main、项目配置、网络连接、MapLoader、SourceModelLoader、ActorView及地面/排序实现保持原字节，见[未修改代码清单](quanzhou-unchanged-code.json)。既有业务UI入口也未修改。

## 实際加载与像素检查

完整重新编译0警告/0错误。实际加载5475个原场景精灵、113321个原地块、6965个渲染批次，其中1490个地块批次；887张纹理和原NPC模型成功加载。这里是渲染资源数量，不是GS城内NPC出生数量或碰撞网格数量。

资源/节点无头验收与真实像素验收分开：

1. 可复现脚本核验895文件及原字体/未改代码，运行显式无头检查场景并核对加载计数
2. 实际桌面Godot窗口中观察近景的原房屋、街道、树木及原NPC模型，再切换全景观察完整城墙、港口与城市布局，最后切回近景并退出
3. 两张图片均由运行引擎F12直接保存，已查看真实PNG像素并核对哈希；没有使用图像生成或绘制UI来替代截图。证据见[机器报告](quanzhou-visual-acceptance.json)

概览缩放是NEW诊断视图，不是对原游戏相机操作的等价声明。无头报告中的realPixelScreenshotVerified保持false，真实图像检查由单独证据记录，不将无头成功包装成像素验证。

## 展示位置的来源限制

客户端李丰收（桑耕）的展示候选取自已有 `server/data/unity_npcs.json`，Git blob6596c830c0046d7ecbd22cc47f6a33db263fec19：spawn24860、entry1449、客户端数据地图25→场景10025、模型npc_10088、位置(125.55599975585938,0,52.40060043334961)、朝向270、缩放1。该既有文件的provenance明确是客户端worlddb导出。

这些数值只用于这次客户端素材展示。它们不是GS服务器权威，也不能证明原GS距离、属性、出生规则或坐标变换。当前模型显示地面高度0.29由现有客户端场景地面采样得出，不是GS碰撞证明。

GS真实业务仍使用已证来源站点：map100/(1607,2970)、李丰收语义身份与现有会话权限。本检查场景没有把该GS点转换到Unity点，没有使用worlddb导出的interactiveBestDist作为游戏规则，也没有沿用旧NEW营地(61,49.9)。其他同名NPC和同名地图只能作为继续核对的候选。

GS713青水村、718盈民村、723岚岳村仍未在已转换客户端目录找到同名资源。这个单地图渲染检查不补齐传送后的三维场景，也不代表地图玩法已经接通。

## 复现

完整仓库与上述原资源齐备、官方.NET8/Godot4.6.3.NET已配置后：

```bash
python3 tools/modern_lua_business/verify_quanzhou_visual.py \
  --dotnet /path/dotnet --godot /path/Godot.NET \
  --output /path/to/fresh-visual-check
```

真实图形窗口使用既有合法显示，不启动新显示服务或改变系统安全设置：

```bash
mkdir -p /your/visual-evidence
QUANZHOU_VISUAL_OUTPUT=/your/visual-evidence godot \
  --path client res://QA/QuanzhouVisualAudit.tscn
```

O全景，N近景，F12保存实际视口，Esc退出。不要从未验证的来源安装二进制。默认或业务入口没有改为这个检查场景；本片没有运行原GS、触碰已暂停分支或改变任何存档。
