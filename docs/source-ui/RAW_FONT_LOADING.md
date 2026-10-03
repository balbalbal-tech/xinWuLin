# 无编辑器导入时加载原字体

首次主客户端实际窗口运行发现 `.ttf.import` 指向的 `.godot/imported/*.fontdata` 不存在。之前独立 UI probe 主动导入过字体，不能证明主项目无 import-cache 时能够启动。

`SourceFonts.Load` 直接读取指定原路径的 TTF/OTF 字节，交给 `FontFile.Data`，按完整路径缓存；不使用 ResourceLoader 的旧 remap，不要求全项目导入。`Ui.MakeTheme`、源 Label 和源 Input 都使用此入口。所有 FontFile 明确禁用系统字体回退。

## 中文字形

原 UTM CAFETA 副本只有 896 个 glyph，不包含“登录注册账号密码任务玄慈技能物品”等中文。保持其原字体作为 primary、保留原字号与度量；缺失字符显式回退到同一 Unity 项目的 `Assets/Resources/Fonts/simhei.ttf`。目标路径为 `res://assets/ui/source/simhei_aa4560dd8f.ttf`，SHA-256 为 `aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8`。原 SimHei 含 28,522 个 glyph。运行时校验此哈希，同字体的路径别名不会形成自身回退。

这个显式 CJK 回退链是迁移适配：所用字节全部来自固定原项目，但未将 Godot 的回退配置宣称为原 Unity 配置的逐字还原。没有使用未知操作系统字体。

## 验证

专用 `SourceFontRawProbe` 在从未创建 `.godot/imported` 的独立小项目运行，54 项通过，检查 9 个字体的字节一致性、缓存实例、禁用系统替代、中文覆盖及无自身循环。实际可见原登录 43、建角 120、HUD/行囊 93 个非空白字符均有字形。独立构建 0 警告/0 错误，最终日志无 ERROR；运行前后均无 editor import cache。

```sh
GAME_DEV_ENV=/path/to/shared-game-dev-tools/env.sh bash client/QA/run_source_font_raw_probe.sh
```

证据：`raw-font-build.txt`、`raw-font-probe.txt`、`raw-font-verification.json`。这是无 import-cache 的字体与界面初始化验证，不能替代主窗口真实 TCP、屏幕坐标转换或完整画面验收。
