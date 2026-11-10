# 实体目录到详情衔接：独立原生目标准备，未运行

测试工程WorldMapEntityDirectoryBridgeNative只含新Probe/项目/脚本和源码pins。32个生产/override输入引用既有combined-layout-snapshot的149同字节源码，另加新Probe，总33；不是跟随变化的HEAD，不包含后续hidden64门。原资产运行时只symlink，未复制。五批发布源、记录与whitelist均未修改。

静态调用链：Search识别实体前缀，FillMapList取entityQuery作为按钮闭包detailQuery；SelectDetail把它写入_npcQuery，BuildDetail原EntitySearch读取。目录按钮同时守generation+mapRowsGeneration。源码未发现需修补的衔接缺陷，本目标验证新增#行为与旧原型行为真实经过完整UI路径，而非分别调用两个纯过滤器。

矩阵：560/1920宽 × 实体:#123/实体:原型:123（4组），受控catalog地图2的出生点123原型555与出生点9123原型123避免混淆。真实键盘输入后目录仅2，真实点击2后详情分别继承#123/原型:123且ItemList显示123/9123，current/selected/owner保持，无NPC或portal请求。

每组在输入前捕获旧地图14按钮，在最后一个原键盘事件后、释放队列处理前触发原Pressed模拟已排队事件，核旧目录行代数失效。不是调用已释放Godot对象。详情构建后另捕获当前目录按钮，再公开SetLocation换owner，立即触发旧Pressed，核窗口保持关闭/无请求。不伪造generation或私有owner。

与冻结目标区别：旧fullClient OOM不运行；既有149是查询和详情输入各自的覆盖，新目标验证两者之间真实目录选择传参及旧行代数。使用相同已验证32源快照、无生产改动、无新语法。Probe继续核PE/PDB、33源身份，输出独立receipt/PASS/native-text。预算首次60s/group768MiB/process512MiB、原disk与32MiB输出/runtime.lock；尚未运行。无结果时不以静态判断冒称交互通过。

## first-01失败保留

编译0W/0E，进入Godot后首组Type读取LineEdit.Text时ObjectDisposedException（Probe57/_Ready96）。没有PASS/精确完成计数，不能报告4组完成或生产逻辑缺陷。源/原资产前后pins均一致；固定149快照32源+新Probe，总33。exit1、bounded_failure=null，5.52秒，group423128KiB/process262464KiB，无资源触限，输出2351104B，runtime.lock已实际重取/释放。

新Probe把旧按钮emit放在PushInput后/Frames前，但尚未记录这一时刻是否原TextChanged已经执行和行代数已经变化。因此不能断言旧按钮应该已过期，也不能把LineEdit释放直接认定生产owner门缺陷。需保留此源码/PE/PDB，并记录输入前/原键盘事件后/回调前后当前控件身份、query、generation和mapRowsGeneration，确认输入与回调的真实时序后再决定最小夹具修正。当前未修改或重跑。
