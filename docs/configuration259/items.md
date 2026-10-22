# 259 药品能力审计（不改变运行时）

本次只增加审计工具、生成清单、独立验证和本文，不修改客户端、Host、领取、消耗、收据或存档协议。`ParserReadable=true` 不是已接入游戏、可领取或可使用的授权。

## 原始来源

- 原 GS `balbalbal-tech/gs` commit `5988037fa7f800370581c30c23d3b12a37655a9c`。
- `settings` tree `e812d8b278d1877bd6653133e1e1a97da4bcfc7d`，路径 `settings/item/usable.txt`。
- 原 blob `55597aab9f4d748a925bdc056cccb6c22c6d3dcb`，115583 字节。
- 原字节 SHA256 `3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7`，与现有部署资源及生产 pin 一致。直接读取，未重新手抄权威表。
- 原表严格 GBK936 解码。481 个物理行含表头，480 个唯一 tuple。清单物理行号包含表头；逐行 SHA256 来自原始字节，不包含 CR/LF，非 Unicode 重新编码推导。

审计 project 链接真实 `MobileImmediateMedicineCatalog.cs` 和 `BusinessStore.MobileMedicineSource.cs`，先走生产 Load 的 SHA/编码校验，再为每条 tuple 调用当前实际 Require 的 HP、MP 两种机制。原始文件双次读取的 SHA 必须一致；审计输出不能覆盖同一路径或文件/目录符号链接解析后相同的输入；逐级解析链接并在写入前复核，以同目录临时文件替换输出，避免截断既有目标。清单通过 OriginalHeader 和 OriginalColumns 保留原表全部 30 列表头及 480 行的每一格原值（含空格/空值），不因当前 parser 不支持而丢列；另保留每次真实接受定义或拒绝原因；辅助原因标签只是排查提示，绝不替代生产判断。

## 实际结果与边界

480 条中仅 3 条被现有 parser 接受：

- 120 行，续命丹 `(1,0,42)`，即时 HP 60%。
- 123 行，无常散 `(1,0,45)`，即时 MP 60%。
- 474 行，观音莲 `(1,0,422)`，即时 HP 66%。

第三条虽不需新增百分比恢复 handler，但本次没有将其加入当前仅有两种药品的库存准入/领取/消耗入口。它的原交易、丢弃、CD 等策略仍须独立核对。清单保留 CD 原格 `18`，不推断秒或帧，不推断交易开关的执行语义。

现有百分比计算支持 100% 不代表整条定义受支持：天王保命丹 `(1,0,43)` 与九转熊蛇丸 `(1,0,46)` 因替换栏空值被现有定义域拒绝，需先明确原策略语义，不可单纯新增数字或放宽校验。九转回魂丹、百花灵丹、瑶池仙丹有双恢复效果，需要完整的原子多效果执行机制；持续效果需要时序机制；脚本条目需要相应受控原脚本语义。本次不读取或运行任何脚本、GS 二进制、原用户存档或凭据，也不自动发放任何审计条目。

477 条拒绝项的标签可重叠，不是互斥分类：持续/时序 283；脚本 136；额外效果槽 48；首效果不是当前即时 HP/MP 百分比 470；替换域不符 177；PK 域不符 129；首/第三效果或数值不一致 157。部分条目不是药品，不能将这些数字误读成“待新增 477 个药品 handler”。所有原字段和每个实际 parser 拒绝结果以生成 JSON 为准。

固定实例、临时一次供给 99、现有等级/存档 profile 均是 NEW 兼容规则，不是原 GS 配置。本次完全不改变这些规则，不能用能力清单绕过所有权、接触、次数、背包空间、幂等收据或供给权限。

## 复现（在完整候选源码根）

```sh
dotnet build tools/MedicineCapabilityAudit/MedicineCapabilityAudit.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet tools/MedicineCapabilityAudit/bin/Debug/net8.0/MedicineCapabilityAudit.dll --check server-business/Online/MobileMedicine/Resources/usable.txt docs/configuration259/medicine-capabilities.json
dotnet tools/MedicineCapabilityAudit/bin/Debug/net8.0/MedicineCapabilityAudit.dll --self-test server-business/Online/MobileMedicine/Resources/usable.txt docs/configuration259/medicine-capabilities.json
python3 tests/MedicineCapabilityAudit/verify_report.py server-business/Online/MobileMedicine/Resources/usable.txt docs/configuration259/medicine-capabilities.json "$(command -v dotnet)" tools/MedicineCapabilityAudit/bin/Debug/net8.0/MedicineCapabilityAudit.dll
```

重新生成只将 `--check` 改为 `--write`；任何来源 SHA 变化先失败，不能静默生成新的权威数据。`--check` 检查结果字节新鲜度，不覆盖文件。

本轮实际构建 0 warning / 0 error，C# 1939 项自检通过；独立 Python 原字节/原字段校验与 CLI 边界共 2910 项通过，包含清单陈旧、来源篡改拒绝、输入不被输出覆盖、文件及父目录符号链接双向别名拒绝、正常创建/替换及临时文件清理。报告不依赖物品奖励状态。不把这次审计称为客户端技能测试、完整 Host 回归或新药已开放。
