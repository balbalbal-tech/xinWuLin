# 普通地图入口的配置范围审计

固定main基线：`b40e2c87871573553ad2340f415fc12a3b67d7a2`。本目录为新的独立静态审计；只读取下列跟踪对象，不运行源脚本或游戏程序。

## 证据链

- `client.bat`、`server.bat` 传入普通All31/ManualLevel/CharacterDirectory组合；`scripts/Start-ConfiguredWorld.ps1`选择maps.NEW168-170.v1.json，NEW-map168-map170-point-agent-isolated-test-v1；新存档默认图25。
- `New_ConfiguredWorldCatalog.cs` 的PlayableMaps来自已解析native导航与明确允许的experimentalRuntime，不来自全部Maps目录。`New_ConfiguredWorldNavigationUse.cs`只为此选择允许168/170道路候选。
- `New_ConfiguredWorldEntry.cs` 先查各候选的资源再WithPlayableRestriction；`New_ConfiguredAll31WorldSave.cs`要求PlayableMaps精确等于All31Registry.AllowedMaps。缺资源不能被本次统计当成仍可启动。
- 同一Entry把population里的Portal映射为来源入口，并显式开启NEW导游网络。`New_ConfiguredWorldTravel.cs`还校验实例类型、源/目标导航、当前位置和epoch/revision、接触半径及ContainsSegment；ValidateCommit再次核验。**本脚本只统计配置集合，不复刻这些授权条件。**
- `New_ConfiguredWorldMain.cs`把全部configuration.Maps用于只读地图目录，把当前观察到的portal状态覆盖进目录；`WorldMapCatalog.cs`的路线预览只允许首段Available，后续参考路段不构成已执行旅行。

## 静态结果

目录189行：native候选29、168/170道路候选2、其余158。本统计不读实际资源闭包，不把availability字段当运行结果。

295条保留Portal按本脚本顺序互斥分类：

- 37条：源/目标都在候选集合，导航/接触仍未验证。
- 39条：来源在候选集合，目标在目录但不在候选集合。
- 195条：来源不在候选集合（先排除实例类型/缺目的图）。
- 4条：缺目的图。
- 20条：来源或目标实例类型不为1。

这里的分类名称是审计原因，不是Host原样错误码；顺序不用于推断Host运行时首先返回的错误。`result.json`列出全部295个source_id/source_map/target_map，方便后续按来源定位，不含原始脚本。

普通默认图25：281→46不具备目标导航候选；282→9与283→8仅为候选对。来源候选图中缺目的地的两条为86/409、107/457。导游网络覆盖最终PlayableMaps，不能用于证明这些保留入口成立。

## 重跑

执行 `python3 docs/map-entry-reachability-20261108/audit.py /path/to/repository`。输出应与result.json一致。inputs.json固定12个Git对象SHA-256；packed population先校验压缩及解压字节数/摘要，再按role=Portal分类。33项为摘要、源码关键条件、计数、来源边界和5个纯分类fixture，不是33次Host测试。

未运行现有 `tools/qa/configured-world-portal-travel` 或其他Host测试。本项未建立其环境/执行守卫，不建议在未核验时直接启动。没有地图导航几何测试、协议回放、GUI截图或全地图验收。下一步见上级FEATURE-GAPS；所有运行门、未知状态处理和存档隔离仍应保留。

补充远端状态：已只读核验 `cloud/map-unverified-portal-status-20261108@1c83f7ec7903c775f8dde4896f3d2f0acef96b4f` 及其README/反馈源码；该候选已有未知/已知不可用提示区分，未进入本审计main基线。其40+4历史检查不计入本项33项；本次未执行该候选。详见上级FEATURE-GAPS的集成边界。
