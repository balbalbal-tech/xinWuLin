# 128 路长预算差分补证（只读 QA）

保持原21文件报告/证据冻结不变。在同748结果中43条原helper失败、中心路径>128的记录，增加一个**非生产** helper副本，唯一语义变化为 MaximumPathDistance 128→256（另改类名以便并存）。脚本反向替换后与原生产源逐字相同。

43条全部：同真实entry/nav/NPC/1.5contact，原helper=false，诊断256helper=true。故本43条可确认原helper拒绝的单因是128局部预算，非NPC位置错误或地图不可达。独立build0W0E；实际差分18.31s，原代码/坐标/距离/Host边界未改。它不是默认修复、不是Main自动步行或超128服务器动作验收。

当前 Host MaximumPathLength=256、MaximumPathPoints=256；原helper128计算Unity X/Z世界路长。43条入口到中心路径最长164.055819，均低于Host256，但未由此直接开放；未来仍应保留请求/路径预算、生命周期/取消/距离权威。

原Unity来源：task-tracker-approach/overlay/docs/qa/task-tracker-goto-source-20261030.json 固定jian2Code28a9d045；Hero.cs blob7ca6c6997b795a30b1afe93e4d0eac9f6233a7a9约810 GoToQuester→AutoPath.RunMoveToQuest→MoveToAction。该证据没有128限制，因此不能称现128是原版规则。
