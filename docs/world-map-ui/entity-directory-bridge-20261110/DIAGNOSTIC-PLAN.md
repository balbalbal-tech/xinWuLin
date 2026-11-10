# 原事件序列诊断准备，未运行

first-01-snapshot已保存首测全部33实际源、项目配置/Probe、PE/PDB、receipt、首日志/result/disk，逐文件sha256.json可核。生产与冻结发布五批未改。

静态调用链：原_search.TextChanged若Current(generation)则同步调用FillMapList，后者先递增_mapRowsGeneration再新建按钮；旧按钮Pressed只有捕获generation与rowsGeneration仍匹配才SelectDetail→BuildWindow→ClearWindow→释放原LineEdit。原测试是PushInput多字符后直接emit旧按钮，再await Frames后读原field.Text。

尚不确定Godot PushInput造成的TextChanged具体何时触发，也未确认原生focus步骤是否已经替换控件；因此不改生产，也不把异常当旧行门失效。诊断仅观察before_focus、after_native_focus、原TextChanged处理器之后、after_keys_before_callback、after_old_callback、after_frames。每点记录原field有效/在树/queued/text/instance identity、是否仍为_search、focus、mapRowsGeneration/ViewGeneration/current/selected/owner及当前checks，逐次落盘diagnostic-timing.json。保留原Callback调用位置、原Frames与原Text断言，不强套其他入口，不跳过异常。

诊断用独立receipt/source-pins/PASS/log命名，33源中仅Probe加观察，生产32源仍149同字节快照。原预算60s768/512、disk/runtime.lock、32MiB不变。尚未执行，排队等资源窗口。

## 实际时序（diagnostic-01）

38检查后原异常再现，exit1、5.02秒、group416436KiB/process264256KiB，bounded_failure=null，无资源触限，锁已实际重获/释放。33源/原资产身份前后一致；完整PE/PDB与源码/配置已保存在diagnostic-01-snapshot，trace和日志在diagnostic-01目录。

键盘后Text已经是实体:#123，但rowsGeneration仍1/ViewGeneration5，尚未收到TextChanged。测试此时emit旧按钮并非测试过期按钮，而是调用仍属当前目录的有效选择，selected变14、ViewGeneration7/rowsGeneration2，原field脱树。原TextChanged随后才到达，Frames后field释放，原断言读Text异常。故此次结果证实测试时序不满足“先筛选替换，再旧回调”，不是生产代数门缺陷。

最小夹具调整方案：在真实TextChanged通知中，原已注册处理器之后，确认实际field.Text目标值且rowsGeneration比捕获时增大，再触发捕获按钮原Pressed一次；不手动发TextChanged，不改query或owner，不换另一条入口。保留四组原生输入→点击目录→详情与所有断言。当前仅建议，未修改或重跑。

## fixed02通过84

仅将捕获按钮回调移至真实TextChanged原处理器之后，保持键盘输入/4组矩阵与断言；原早调用时按钮仍有效，非生产缺陷。修正版84项通过，7.53秒，0W/0E，group426436KiB/process274320KiB，无guard触限，累计4MiB，锁已实际核释放。33源/资产身份不变（Probe为修正版）。四组目录→详情传参、出生点/原型身份、旧目录行代数与owner失效均过，无NPC/portal请求。first和diagnostic失败及实际PE/PDB源码保留，生产未修改。
