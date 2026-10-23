# 从完整 GS 源目录重建固定 NPC 文本输入

## 已确认的问题与边界

原 8692 是历史目录里未取回的差异 loose / loose-only region 引用，不是已证实的8692个解析器格式错误。原导出器为了不把包中的旧内容冒充有效覆盖，明确保留了 unresolved。

本批从用户已有的 GS checkout 读取实际文件，不下载 maps_s.pak、不运行 GS、不激活地图、不造坐标。blob/pin 来自显式输入 manifest；prepare_fixed_source_manifest.py 通过只读 git ls-tree 对指定提交产生 manifest，不写 Git、不联网。仅 manifest 声称提交不能代替验证：实际每个 loose 文件和包必须匹配所列 Git blob，输出记录 manifest/catalog SHA256 和来源。

新增通路的先后顺序：manifest 中存在 loose 条目时必须使用匹配的 loose 字节；丢失、坏 blob 或 symlink 明确拒绝，不退回包。没有 loose 条目才查包，发现未登记的同路径文件也拒绝。所有 GS 文件路径限制在显式 gs-root 内，拒绝 traversal 和 symlink。包的解析方法复用原 extract.py 的格式和算法并增加边界检查，属于读取数据，不执行原 GS 二进制。

固定 section 保留原 key/name/XY、record offset/hash、script及raw72/74/76，不把未知字段命名成等级或方向。短头、越界、坏GBK、script长度错误、尾随字节或region坐标矛盾标为DecodeRejected，不当成零NPC。

## 使用

在重建工程根目录执行，下列输出文件和目录必须不存在：

    python3 tools/source-population-config/prepare_fixed_source_manifest.py --gs-root <GS目录> --source-revision 5988037fa7f800370581c30c23d3b12a37655a9c --map-catalog tools/gs-map-source-catalog/effective-map-catalog.json --output <source-input.json>

    python3 tools/source-population-config/import_fixed_regions.py --gs-root <GS目录> --source-manifest <source-input.json> --map-catalog tools/gs-map-source-catalog/effective-map-catalog.json --output <fixed-text目录>

    python3 tools/source-population-config/compile.py --source-catalog tools/gs-map-source-catalog --runtime-bindings config/new-source-runtime-map-bindings-v1.json --fixed-input <fixed-text目录>/fixed-regions.manifest.json --output <population新目录>

后续仍使用 prepare_launch.py 更新启动引用。不能同时使用 --full-regions 和 --fixed-input。

固定输入按每条记录生成可读JSON，最多128KiB一片；零记录、缺失、拒绝也显式保留。编译器校验分片大小/hash、来源catalog/revision、每region记录连续性、每图计数与stem。历史 sourceEntry.fixedRecordsDecoded 以及 coverage.fixedRecordsReportedBySource 不改写；本次实际数量见 fixedRecordsMaterialized，当前缺口见 importedFixedInput.unresolvedRegions，整体输入凭据见 fixedInputReceipt。

新发现固定记录的模板若不在原399-key导出中，不丢记录、不造模型，明确列为 missingFixedTemplateKeys / fixed_template_rows_not_materialized。当前生产仍有地图绑定、模型、投影与原源证据校验；仅增加输入覆盖不会自动变成地图实例。固定创建本身尚未接入，运行地图数不因此增加。

## 验证与剩余限制

    python3 tools/source-population-config/test_fixed_regions.py
    python3 tools/source-population-config/test_fixed_compile.py <source-catalog输入目录>

20项合成格式/来源优先级测试，3项编译器接入测试，以及前批20项配置回归通过。不是原8692条实测，不是完整包重放。合成数据明确用于边界测试；没有发布为原GS配置。C#未编译，未运行游戏。

当前没有完整GS checkout或包，所以未生成新的真实全量fixed配置，实际已取回48条状态不变。包压缩解码代码来自已发布算法，本轮只有合成stored-member及拒绝路径测试，未重放压缩包。过大输入、未知压缩方法和单图population输出超过现有128KiB分片行上限会明确失败，不截断；fixed-input本身以记录切片，不受单region记录数集中限制。

## 集成依赖

本批接续前批51文件的 source-population-config。只改 compile.py 与 SourcePopulationCatalog.cs 的输入接口/实际计数校验，其他文件新增。必须基于前批进行增量合并，不能覆盖集成者对生产文件的后续修正。原始region读取器和运行时地图激活是不同边界。
