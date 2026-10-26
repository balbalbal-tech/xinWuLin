# 旧 BAT 增加 NEW 29 图入口（冻结交付）

## 可整合结果

- `overlay/` 仅 4 个源码文件；精确文件清单、SHA-256 和修改前 Git blob 见 `manifest.json`。
- 基线：`balbalbal-tech/xinWuLin@703a35ef583f58390e02f07d037593750535a3ee`。
- `python check_static.py`：**53 项静态与字节完整性检查 PASS**，详情 `static-checks.json`。
- 执行环境没有 `pwsh` 或 `powershell`；**没有运行原生 PowerShell 解析/Windows BAT/游戏启动验收**。没有把静态检查声称为运行测试。
- 无共享目录修改、Git 写入、旧 GS/二进制执行或本地 PC 操作。

## 用户继续用原来的 BAT

| 原入口 | 新菜单选择 | 保留行为 |
|---|---|---|
| `Start-MobileTest-Server.bat` / `Client.bat` | 两端都输入 **26**：NEW configured world / 29 maps | 1–25 编号、首次默认 8、服务器上次选择、22/23/24/25 全保留 |
| `Start-MobileEquipmentCrossMap-Server.bat` / `Client.bat` | 两端都输入 **26**；M 打开完整旧测试菜单 | 回车或 1 仍是旧 EquipmentCrossMap 25/8 模式；旧 Client 随后选择 1 构建、2 复用 |

两组 BAT 在原版并非相同脚本的别名：Test 组调 `Start-MobileTestMenu.ps1`；EquipmentCrossMap 组原先直接调 `Start-MobileRepeatedLocal.ps1 -EquipmentCrossMap`。为不改变后者默认，本补丁新增薄选择器，而不把其默认变成完整菜单的第 8 项。

第 26 项不加入旧 preset 数组，不保存为旧默认，不迁移旧档。它在旧启动能力检查之前直接调用已发布的 `scripts/Start-ConfiguredWorld.ps1 -Target Server|Client`，使用既有 NEW 9007 / `runtime/new-configured-world-v1-save`。不把旧 `EquipmentCrossMap` 或 `SkipClientBuild` 传给 NEW，不要求旧 Lua/pak。原有 Godot 路径 JSON 自动读取、NEW 构建、源字节加载与无全库 editor import 均由原脚本保持，未修改它。

旧 BAT 的 System32/Sysnative x64 PowerShell 选择、相对于 BAT 所在路径的定位、ERRORLEVEL 转发和 pause 保持。新 helper 顶层保留子脚本 LASTEXITCODE，异常 exit 1，主动退出 exit 0。两组旧 BAT 原来均未透传任意 `%*`，本补丁未改变这个接口。

## 证据与可重跑检查

- `preimage-receipts.json`：8 个只读基线文件，逐个验证 Git blob/SHA-256/字节数。
- `new-file-preimage-absence.json` / `scripts-tree.json`：该固定提交的 scripts tree 82 项，`truncated=false`，新 helper 确实不存在。
- `check_static.py`：重跑 53 checks；覆盖旧 25 项数组、保存读写函数、旧 Invoke 尾部字节等价，22–25、默认 8、26 早返回、Target 转发、Client-only 复用、BAT x64/退出码、PS UTF-8 BOM 与 BAT CRLF。
- `prepare_overlay.py`：从只读基线可重建相同 4 文件与 manifest。

发布前原生 Windows 验收仍需在具备 PowerShell 的受控环境执行；不能据本静态检查宣称已真实启动 29 图。
