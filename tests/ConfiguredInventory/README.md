# 可复用只读背包测试源码

State43/Options12直接链接仓库实际产品源和Shared项目，不含Godot桩或shadow协议。在已恢复依赖的仓库根目录运行：
```
dotnet run --project tests/ConfiguredInventory/State43/State43.csproj -c Release
dotnet run --project tests/ConfiguredInventory/Options12/Options12.csproj -c Release
python tests/ConfiguredInventory/Wire/test_audit.py
```
原43/12实际测试Program逐字保留；本次repo-relative项目在新隔离副本实际重新构建/运行55项通过（10.656秒，18,553,017字节）。使用实际210源Shared项目与资源，不编shadow协议；此纯组件结果不等于Godot/Host。

View56/Main22保留实际通过的Godot4.6.3原始probe/expected/scene/project/csproj。它们不是生产场景，不要用来代替client.bat。构建前将同一产品build的Jianxia2.Client.dll、Jianxia2.Shared.dll、MobileWorldProtocol.dll、MobileAttributeProtocol.dll放到相邻 `tests/ConfiguredInventory/inputs`（或隔离副本同结构），不得混DLL版本。probe内16bd/9fc MVID是历史实际产品pin；重建后MVID不同须明确新验证代，不应删检查冒称原验收。

必须在独立临时目录构建/import，先无assets完成官方headless import，再复制原字节assets到真实独立目录（不能软链或同inode硬链），不再editor import。新PNG产品应零ctex；输出/时间/子进程清理/独立fresh-save及loopback端口要有明确总driver控制。不要在正式资源目录盲目import或复制旧ctex。

View56要求BAG_VIEW_OUTPUT（fresh目录），使用受控snapshot/时钟，不是server证据。Main22要求BAG_MAIN_OUTPUT及BAG_MAIN_WIRE（真实透明proxy完整行只读日志），并使用生产显式InventoryRead/ManualLevel参数、全新实际Host存档；客户端请求走真实网络，不直接调用Open/Move/Receive。Wire/proxy.py透明转发未知binary，绝不注入包；audit.py在Host终止后读取wire/result/fresh-save，验证63项根链。test_audit.py的17合成正负例不等于live63。凭证不记录。

Main发布源码不含机器专属总driver路径/二进制/存档/访问令牌；精确历史构建、产品SHA、运行边界见QA。Linux headless通过不等于Windows/raster/任意长文本ink-fit通过。
