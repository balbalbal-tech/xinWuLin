> 来源范围纠正（2026-10-03）：最新要求不依赖 worlddb.bin 及其导出JSON/CSV/缓存映射。本文涉及角色、NPC、物品、技能、任务数值/规则的结果仅为历史 client-ref 重建 fixture，不是 GS 权威或 GS 玩法恢复；相关复现命令现暂停。原 Unity UI/美术及独立交互框架可保留。详见 [UI_DATA_AUTHORITY_CORRECTION.md](UI_DATA_AUTHORITY_CORRECTION.md)。

# 原界面恢复：分阶段重建记录

这是从早期工程重新实施的恢复代码，不是从丢失工作区找回的文件。Unity 源版本固定为 `10997606fbcb870f23762487239e6a5fa9f7db72`，不改动源工程。

## Slice 1：启动链与行囊

| 已转换并接线的原资源 | GameObject 数 |
|---|---:|
| `Assets/Resources/UI/Forms/MainWindow.prefab` | 117 |
| `Assets/Resources/UI/Forms/LoginForm.prefab` | 112 |
| `Assets/Resources/UI/Forms/LoadingForm.prefab` | 23 |
| `Assets/Resources/RoleBagForm.prefab` | 273 |
| `Assets/Resources/ItemTips.prefab` | 44 |
| `Assets/Resources/PromptBubblingBox.prefab` | 7 |

- 原启动链使用前三个 UGUI prefab。NGUI 行囊、物品说明和提示窗是保留资源上的独立服务器适配，不宣称被原 FormManager 加载
- 转换保留每个 GameObject、组件原字段、Transform、hierarchy、原始源码行和 SHA-256；图片/字体按原字节复制
- `SourcePrefabView` 恢复 UGUI anchor/pivot、原图集裁切/九宫格/填充、原字号/颜色、NGUI 坐标/图层与组件交互，不重新绘制边框或图标
- 原 `UI_BG` / `UI_Button` 等过期材质引用只在全部 atlas sprite 名称、坐标与边框同纹理导入元数据一致时恢复；证据在 `manifest.json`
- 源缺图保留警告：`equip_001`、`item_lock`、`_fm-01`，不绘制替代品
- 行囊使用原槽模板和装备位，点击原物品说明按钮发送现有装备/使用请求；提示窗置于行囊之上，避免视觉在上但鼠标落在下面
- 文字是独立服务器数据和中文本地化绑定，未复刻源账号后端。新增本地注册只向当前连接的开发服务器发送

## 验证命令

```sh
python3 tools/convert_source_ui.py --source ../source/jianxia2 --check
python3 tools/verify_source_ui.py --source ../source/jianxia2
# 由父任务统一安排 build、import 与引擎执行
GAME_DEV_ENV=/path/to/shared-game-dev-tools/env.sh bash client/QA/run_source_ui_slice1_probe.sh
```

静态通过记录在 `slice1-static-audit.json`、确定性检查在 `slice1-determinism.json`。引擎测试文件使用原 UI 的真实 Viewport 鼠标按下/释放，检测注册往返、源 HUD 数值、开包/物品说明/装备层级和重新开包；不是 TCP 战斗测试。执行状态须以实际运行日志为准，提供测试文件不等于通过。

### 本阶段实际结果

- 整个 `client/Jianxia2.Client.csproj` 构建通过：0 警告、0 错误，见 `slice1-build.txt`
- 只包含 UI、字体和图片的独立 Godot 项目已导入并运行 headless probe：31 项通过、退出码 0、最终日志无 ERROR，见 `slice1-probe.txt`
- 静态源字段与资源哈希检查 2,698 项通过；生成器重复 `--check` 输出一致
- 首次引擎测试发现注册返回过程中 pointer-up 仍读取被释放 JSON 的问题，已改为捕获源颜色值并重跑通过。Godot 用户数据/配置目录显式置于可写 runtime，避免只读 HOME 引发启动失败
- 未导入地图或人物、未运行整场景 GUI，也未做逐像素截图结论。headless 控件/鼠标断言不等于完整画面验收

## Main.cs 集成接口

`GameUi.ShowSourceLoading(float progress, string message)`、`UpdateSourceLoading(float progress, string message)`、`HideSourceLoading()`；在真实异步场景加载前/进度/完成或失败时调用，不能用假进度声称加载成功。`SetAutoState(bool)` 同步原自动按钮开关。

本 slice 未修改 Main.cs；LoadingForm 的实际场景调用由集成方补线。其余角色、技能、地图任务、社交、商店/锻造、聊天/设置/复活等仍是下一阶段，不能把此阶段称作全部原 UI 已恢复。没有运行原 Unity Editor，不声称逐像素等价。
