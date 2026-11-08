# 两个门户缺失目的地的有界来源审计

基于main b40e2c87871573553ad2340f415fc12a3b67d7a2，独立审计，不带入518链、focus草稿或被拒提交。不改生产代码、目标地图、Available、PlayableMaps或AllowedMaps。

## 新确认事实

- 地图86／出生点409／原型1293（雁门关-天阴圣地）：保留来源原型的isTransfer=true，teleportPointID明确为0。
- 地图107／出生点457／原型1350（凤翔府-华山）：同样isTransfer=true、teleportPointID=0。
- 保留teleport_point表不存在ID0。因此实际derive_population的points.get(teleportPointID)找不到到达点，按原实现保留destinationMapId、arrivalPointId、arrivalX/Z、destinationMapType为null。这不是投影漏掉一个保留来源中已有的非零目标。
- 两者playScriptIds=[16]、playScriptArgs=[null]，保留spawn/trigger/triggerReq脚本字段均空、triggerSpellID=0。合法控制例25/283／原型1165也使用同样的script16标记，但有teleportPointID=115并正确解析到地图8。因此仅凭script16不能断言这两条使用特殊动态路由，也不能按中文名字猜填地图。

## 证据边界

这里校验的是已发表的retained-source-fields和运行配置快照，不是重新解析原始worlddb字节。两者记录的worlddb身份均为53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7，reader revision为28a9d045635b830e32b03ef55364de13c1c4f6d8。压缩尺寸、压缩SHA256、解压SHA256及完整gzip消费均重新核对；解压上限32MiB。

已有SCRIPT-BUNDLE-ACTUAL-REVIEW记录的script.bin含907份skills脚本，未恢复SObjPlay16处理器。本审计仅核该索引和既有审计文件身份，没有读取或执行任何Lua正文，也没有读取guding或其他被拒资源。

准确结论为“保留来源明确零目标，投影没有丢掉非零目标；原始运行时处理仍未恢复”。不能推断原游戏一定不可通行、原版缺资源或确实采用某种动态路由。下一有效证据应为匹配版本的SObjPlay16/传送处理器或精确运行时路由关系，而不是再按名字或相邻地图猜测。两入口保持现有不可用状态。

## 可复现验证

脚本tests/WorldMapMissingPortalTargets/audit.py从固定main对象只读取来源，校验两条记录、空目标投影、合法115控制例及既有脚本索引。每次输出须为新文件，不覆盖既有证据。

两次独立执行均62项断言通过（含新输出路径检查）。两份report字节完全一致，SHA256均为ea8b332c8a57074b96d21d8d158f32f5c0a066218df62bc1ffc75b650efa091e。

均沿原共享runtime.lock和未修改run_bounded.py：60秒、2048MiB组、1024MiB进程。两次均exit0、0.75秒，无guard触发；峰值RSS分别96,800KiB和74,620KiB。稀疏树未展开新目录；使用另一保留树上的同一原guard脚本，其Git blob与main均为42fe32ec94062f164af4206811db26cb5eecf9d9。没有修改该树。空间仍约2.5GiB。

运行方式（外层仍需上述锁和守卫）：

    python3 tests/WorldMapMissingPortalTargets/audit.py <fresh-output.json>

无原始脚本执行、客户端/引擎/Host/TCP测试、导航或实际传送验收。此提交是新增来源审计，不是玩法修复或地图开放。
