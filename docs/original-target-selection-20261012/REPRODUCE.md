# 复验与依赖

本包是正式 edc416 源树的增量，不是完整独立游戏分发。保持原Client项目、Shared、Godot 4.6.3 .NET/.NET8与已有原模型资源闭包。新增C#仍由原Client项目glob纳入；重新编译Client/Shared，不复用本次前像DLL。源profile与两PNG在 client/World/TargetSelection/Source。

QA入口：res://QA/OriginalTargetSelectionProbe.tscn。输出目录 JIANXIA_SELECTION_OUTPUT 必须全新。节点模式 JIANXIA_SELECTION_PIXELS=0，headless/Dummy audio；本次实际仅此模式。消费者在 tests/OriginalTargetSelection，Python依赖Pillow，15方法可用 unittest运行。validate_results.validate(raw, expected_producer, pixels=False) 要求由实际新build的PE/PDB取得Path、SHA256、MVID、DiskMvid、LoadKind；不能直接信任结果自报producer。

节点输出唯一result.json，严格UTF8、4MiB、重复键/非有限数拒绝、完整66有序标签；images必须空，pixel标志必须false。可选pixel模式额外两检查与四1280×800 PNG，严格尺寸/CRC/同buffer哈希及独立变化比较；它要求实际可用渲染显示，并未在本轮运行。不要启动已知不可用显示或把跳过像素算作通过。

本次新Client构建600秒上限、原生节点300秒上限，前一阶段全部身份后验结束后至少30秒间隔，前后源码/工具/5PEPDB对精确核同，失败不能靠重试同receipt替换原记录。两个阶段自然exit0后总终态SHA见ACTUAL_VERIFICATION.json。

生产差异仅两个新组件/partial、AdventureView.CombatTest三调用和BusinessMain.CombatTestCast一处右键clear。GS24延迟pose依赖另一个未来候选，不包含stub、hold调用或相关资源。旧5/7与40部署仍由现有projection处理，本包没有改服务端或新建目标。
