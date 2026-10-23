# 大固定 NPC 地图续片 v2

此增量仅在单个地图 JSON 超过原128KiB阈值时使用。所有图仍在阈值内时，继续原 v1 writer，现有43个配置文件逐字节保持不变，不升级版本、不重新提交数据。

## 格式

v2 manifest 的 schemaVersion=2，format=NEW-source-population-text-shards-v2。普通地图仍使用原 mapShards，模板仍使用 templateShards。largeMaps 声明每个大图：gsMapId、header、fixedRecordCount、parts、mapSha256。

header 文件是原 map 对象去掉 fixedRecords。它本身仍必须≤128KiB。仅 fixedRecords 记录序列分片，每条固定记录完整保留，不拆字段、不截断。

每个 part 文件包含：gsMapId、partIndex（从0连续）、partCount、recordOffset（前面记录累计数）、totalRecords、records。manifest 中每个 header/part 引用包含 path/bytes/sha256；文件名也绑定 mapId 和partIndex。跨图、重复文件、缺片、乱序、空片、偏移不连续、计数不符或hash错误都会拒绝。

## 整图摘要链

mapSha256 不包含自身，也不依赖 Python/C# 对 JSON 的重序列化一致性。

SHA256 输入为下面 ASCII 文本字节，使用LF且包含最后一个LF；数字为不带符号前缀、不补零的十进制正整数，hash为64位小写十六进制：

    NEW-population-map-fragments-v2\n
    <gsMapId>\n
    <header原文件SHA256>\n
    <fixedRecordCount>\n
    <part0原文件SHA256>\n
    <part1原文件SHA256>\n
    ...

这里显示的 \n 表示一个实际LF字节，不是反斜杠和字母n。每个原文件摘要先验证原字节，随后再验证整图摘要链、结构、顺序与总数；不把语义近似JSON当同一个文件。

## 生产消费与预算

SourcePopulationCatalog 保留v1入口，增加显式v2分支。重组后仍为原 map 对象，交由既有源身份/分类/来源校验和生产策略消费。最多10000地图，原文件总量及重组输出均限制64MiB，单文件128KiB，manifest256KiB。C#重组输出使用有界流，不能先任意膨胀再无界解析。

prepare_launch.py 可验证v2并写入该manifest的绝对路径/hash，原启动字段仍保留。输出manifest文件名为source-populations-v2.manifest.json，不把v2伪装v1。

header 因dynamic点或其他元数据而超过128KiB时，当前明确拒绝；单条fixed记录超过上限也拒绝。本轮只支持fixed序列续片，不声称所有超大dynamic地图已解决。来源真伪、模型、坐标投影、脚本、运行时激活等边界均未扩大。

## 验证

    python3 tools/source-population-config/test_map_fragments.py <原source-catalog输入目录> <冻结v1配置目录>

14项合成续片/损坏拒绝/启动迁移/摘要链与v1逐字节回归通过，另外旧配置20项、fixed输入3项回归通过。本轮未编译C#，未运行游戏。合成大图只用于测试，不发布为真实地图配置。

此候选依赖 fixed-region-input 前一批8文件，尚未包含在统一b8b434截止版本中。
