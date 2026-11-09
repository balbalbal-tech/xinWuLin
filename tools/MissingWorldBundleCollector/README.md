# 缺失8图：本地原 Bundle 只读收集器

> 2026-11-08 进展：天牢518的原场景与共享shader已通过官方Git LFS取回并按本清单验证，原件保存在 `tools/map518-source-recovery/input/`。原生导航来源恢复结果见 `docs/map518-native-source-recovery-20261108/`。这只是12文件中的2文件，不代表全部原包齐备，也不代表地图已开放。下文描述收集器编写时的历史状态；本地收集器仍未进行Windows实跑。

**现在不需要操作或上传。** 此工具仅预备，未联网取回原payload；Windows PowerShell实跑目前 **NOT_RUN**（准备环境没有 PowerShell），跨平台参考测试通过不等于Windows脚本已运行。

## 以后最小操作：先收518（719,817字节）

把本文件夹放在原 `jx2Res` 仓库**外面**。用户本地须已有真实LFS payload，不是约130字节的pointer文件。在普通 Windows PowerShell **5.1** 中进入本工具目录：

```powershell
.\Collect-MissingWorldBundles.ps1 -SourceRoot 'D:\jx2Res' -MapId 518
```

`SourceRoot` 是直接含 `vn.adnx.jx2` 与 `install_time_pack` 的原jx2Res根目录，不是 Android 子目录。默认写入桌面的**全新** `jx2-bundles-UTC时间-GUID` 文件夹；默认选择也是518。该最小项仅原scene593,839 B + 共享shader125,978 B。不扫描其他无关资源。

如需指定现有、本地且位于原仓库外的输出父目录：

```powershell
.\Collect-MissingWorldBundles.ps1 -SourceRoot 'D:\jx2Res' -MapId 518 -OutputParent 'D:\BundleExports'
```

全部8图（169、171、513—518），去重12文件合计42,798,307 B：

```powershell
.\Collect-MissingWorldBundles.ps1 -SourceRoot 'D:\jx2Res' -All
```

也可选数图：`-MapId 515,516`。`-All` 与显式 `-MapId` 不可同时使用。路径举例，请换成真实本地路径。若执行策略禁止运行，**不要提权、不要绕过组织策略或修改机器执行策略**；保留错误再确认。脚本不安装东西、不申请凭据。

## 做什么、不会做什么

- 固定原revision `80d85636b0cd82bd5f334a2a6a360f507f4abdb7` 的精确路径/size/LFS SHA256；清单自身也有脚本内固定SHA。没有目录搜索、自动下载、LFS pull或版本猜测。
- 每个源文件只以Read/FileShare.Read打开；Windows下保持已验证stream，直到ZIP生成并回读结束，防止其他写入者在两次读取之间修改。源文件绝不删除或写入。
- 明确拒绝LFS pointer、size错误、相同size但SHA错误、符号链接/junction/reparse point、UNC及映射网络盘。缺文件/权限拒绝逐项报告，不要求管理员、不绕过拒绝。
- 输出必须在源根外，只创建新的唯一目录；不覆盖既有输出。只写 `collection-manifest.json`、`SUMMARY.txt` 和ZIP，出错时可能留下 `.zip.partial`，**不能上传partial文件**。
- ZIP使用无压缩级别，按保守开销分包；**关闭后实际每包≤24MiB（25,165,824 B）**，再重开每个entry核完整size/SHA、拒绝缺entry/多entry/重名。每个ZIP另记录自身SHA。
- 缺项时可收集其余精确匹配payload，状态一定是PARTIAL；缺失不是成功。不会把不匹配版本打包来凑齐。
- 不运行原游戏/Unity/旧Lua/GS，不改客户端/服务端配置、导航、Git，不联网、不上传、不使用凭据。清单不会记录源根绝对路径。

## 看结果再决定是否上传

- 退出码0：`ALL_SELECTED_PAYLOADS_VERIFIED_AND_ZIP_READBACK_PASSED`。
- 退出码2：`PARTIAL_VERIFIED_PAYLOADS_COLLECTED` 或 `NO_VERIFIED_PAYLOADS_COLLECTED`，逐项缺件/错误见manifest。
- 退出码3：前置/ZIP/I/O失败，不能把现存输出当完整成功；保留manifest或控制台错误。

用户以后自愿提供时，只需审阅后提供最终 `bundles-*.zip` 与 `collection-manifest.json`；不用整个仓库、账户信息、游戏存档、token或脚本日志。总表42.8MB通常分两包，实际大小和分组以输出manifest为准。

**即使SHA匹配并打包成功，也不承诺地图已恢复。** 云端当前仍没有这些原payload；收到后还要typed Bundle解析、递归资源/原画面闭包、source版本配对以及server/client完整验收。若用户本地文件为其他版本，脚本仅报告SHA不匹配；另版本是否可用必须另行取证，不能伪装成本清单原件。

## 验证范围

`validation.json` 明示PowerShell 5.1语法与运行未执行。`reference_collector.py` 是Python标准库测试参考，不是供用户替换生产脚本：元数据/分包、130字节pointer、缺失、size/SHA错、reparse、输出隔离、ZIP读回/篡改/超限等19项测试PASS。另有12文件真实size、总42,798,307 B合成payload的两包完整ZIP读回；这些是明确非原件的测试数据且临时目录已清理。Python ZIP_STORED与.NET NoCompression的字节布局不宣称相同，Windows脚本仍独立检查其实际ZIP大小和entry hash。

可复查纯参考：

```sh
python -B tests/test_reference_collector.py
```
