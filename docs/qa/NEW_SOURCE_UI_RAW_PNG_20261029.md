# 原始 UI PNG 直接加载修复

正常启动脚本跳过整库编辑器导入，但旧 SourcePrefabView 先信任 .png.import 的 ResourceLoader 映射，首次克隆没有对应 .ctex 时会加载失败。现在直接读取原 PNG，校验安全路径、PNG 头与有界尺寸，实际解码后创建/缓存 ImageTexture；仍保持原控件、图集区域和独占释放，不生成替代贴图。16MiB/4096×4096 是资源上限，不是固定历史长度或 hash 锁定。

验证：真实纯组件20项通过（路径/头部范围，不等于解码）；发布的仓库相对路径测试项目已单独实际编译并20项通过（3.344秒）；完整组合 Client1242产品源+3SDK生成、167引用/7资源，Shared210+3/163引用/9资源，0警告0错误；实际原生无缓存 HEADLESS View97项通过，先无资产导入fixture、后放原 PNG/TTF/JSON及.import，运行前后都无.ctex，真实ImageTexture解码尺寸与源一致，1440×900/1280×720/1920×1080原94项未删。新全编译包含另候选背包代码，但本补丁只发布独立PNG两产品文件，不宣称背包Main已验收。

旧全编译r4因人工2GiB RSS守卫停止，并非编译器错误；r5经明确预算调整后实际107.962秒/0警告0错误通过，没有修改GC/分析器/产品断言。HEADLESS97实际12.456秒，compile/import/engine均退出0。

边界：不是Windows、光栅截图、Main服务器交互验收；HasChar和Control边界不等于文字墨迹完全适配。旧Main的assets符号链接会被安全文件读取器拒绝，属测试stage错误，未通过放宽产品Actor/文件门禁处理。后续Main点击实测单独进行。

纯测试：`dotnet run --project tests/SourceUiRawPng/SourceUiRawPng.csproj -c Release`。无缓存原生测试源码、固定97期望和复现边界见 tests/SourceUiCacheFreeView/README.md。
