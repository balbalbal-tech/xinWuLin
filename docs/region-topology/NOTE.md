# 原矩形 Region 槽拓扑（有限正常域）

新增 `Recovered_RectangularRegionTopology` 实现已提交的 `IRegionReceiverTopology`。它只持有调用方显式给定的 world 身份与全部 Region 对象身份；不会构造原生 Region、Player 链、地形或 Host AOI。生命周期归调用方：world 被替换/退休时必须停止使用这份不可变拓扑。

## 静态依据

固定 GS ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`，只读反汇编：

- 完整 FDE `6da5a6..6dad9b`（2037 B）为本次 world 加载定位范围；`6da825..6da8c1` 读取 `MAIN/rect` 四值，left/top 写 world+2c/+30，width=right-left+1、height=bottom-top+1，count=width*height。正尺寸检查后分配 count 个 stride `0x1f88` Region，数组写 world+18。
- `6daa0f..6daabf` 以 y 外层、x 内层创建全部矩形槽，index=yRelative*width+xRelative；调用 `6cde00`，然后写 Region+0 的 index。
- 完整 FDE `6cde00..6cdf44`（324 B）构造 packed region ID 与 +148 八方向；顺序为 `(0,+1),(-1,+1),(-1,0),(-1,-1),(0,-1),(+1,-1),(+1,0),(+1,+1)`。这是源坐标轴顺序，不擅自命名屏幕方位。
- `6daacb..6dac07` 从 packed ID 取坐标，与 left/top 作 signed16 差；负值或超过宽高写邻接 +128 槽为 -1，否则写 dy*width+dx。另一 world 加载入口 `6dad9c..6db5c1` 的 `6db2d7..6db413` 同式。
- 全槽/邻接完成后，`6dac61..6dad13` 才遍历每槽读取 Region_S；文件存在与否不改变槽索引、邻接或 count。
- 完整 FDE `6cdf44..6ce2e7`（931 B）：whole-open 返回空在 `6ce277` 调 `6ce2e8(this,null,0)` 和 `6ce362(this,null,0)`，清 +170、+970 各2048 B；`6ce2a9` 返回1。world 调用点 `6dacdc` 不检查返回而继续下一槽。存在但长度<=51的分支仅清+170，不能混同缺文件。

现有 `Maps.Recovered_MapInputs` 已解析真实 inclusive Rect、枚举全槽和构造原路径；`RegionGrid.Recovered_RegionGrid.LocateGsPoint` 已实现源坐标/数组索引。本批复用它而不重写索引公式。真实 GS105 Rect `[85,87,101,101]` 是255槽；已有输入研究观察171个PAK成员，不能压缩为171槽。PAK成员缺失也不证明完整原open失败（还有原资源访问路径）；更不能默认可行走。

## 界限

NEW 安全域要求坐标1..65534、宽高<=32767、总量沿用 Maps.MaxRegions，排除原packed16截断/回绕边界；不声称恢复那些越界行为。Region身份不能为空、重复或少槽。每次provider调用验证world/array/region身份；没有未知默认列表。

拓扑与 barrier/trap load decision 分离。没有接入现 metric Business X/Z，没有随意距离阈值，没有改变82/83集合策略。Host 接入仍须真实 region membership/迁移时机与明确 known-creation 策略。

验证：独立 Debug 编译零警告/错误；12项拓扑、方向、边界、身份、缺槽/重复槽拒绝检查通过。2026-10-15 session24587 自然退出0。未运行原GS或接入Host。
