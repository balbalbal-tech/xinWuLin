# other.txt：现有物品配置归档的原字节边界

固定 main：`031072598611092e3f40d5339e8a6569fe071e36`。本专题补充原45项Content中的最后一个完整原字节缺口；不修改此前固定基线报告，也不把44个Lua资源恢复候选视作已部署或玩家验证。

## 本轮查到什么

[现有物品配置分块清单](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/config/item-configuration/all-source-items.v1.parts.json)及32个分块与当前固定树的路径、大小、Git blob一致。各分块SHA256以及整个压缩、展开载体的SHA256均已独立核验：

- 压缩载体：6,496,233 bytes，SHA256 `3482eed7f3144270cf319b7ba764e6304df8f1d6353b314bd10b7b370f81b45c`。
- 展开JSON：50,469,371 bytes，SHA256 `a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7`。
- 载体声明原 GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`；authority为 `full-item-source-configuration-not-capability`。

检查仅在内存进行有界读取，未生成展开文件。

## 不能当作已恢复other.txt的原因

`/tables/155` 是 `settings/item/other.txt`，有7,850个物理行记录。它声明原表1,917,130 bytes、blob `9e3571b29c42198aedd71b76e5984ca1b6be45d5`、SHA256 `06fb4e0834ff35e85a2d883ff4363c80422fc76ce2ae8533798ed862a7a31378`。

但该条目的 `opaqueBase64` **实际为null**。行只有physicalLine、rawRowSha256、cells、sourceKey、presentation字段，没有raw/base64字节载荷。字段名称存在，不代表其中保存了原字节。

因此，本轮验证的是完整配置载体及其中的结构化记录，**没有对完整other.txt原字节重算身份**。编码、物理行和源hash声明也不自动等于无损原表证明。本轮没有反编码cells、拼接行或产生替代文件。

## FEATURE-GAPS保持的状态

- 在本次检查的既有载体中，没有可直接提取的完整other.txt原字节；不扩大成“所有归档都没有”。
- other.txt仍未恢复。先前CityTour条件性加载缺口保持；正常SourceItemCatalog结构化读取的边界不变。
- 不重试先前已停止的原表读取，不用空表、摘录、其他版本或未经逐字节验证的重建结果填缺口。
- 后续只有取得并核对同版完整原字节，才能改变该项状态。资源存在不证明原版功能或完整玩家链已通过。

详细33文件身份、JSON pointer和检查范围见 [evidence.json](evidence.json)。

