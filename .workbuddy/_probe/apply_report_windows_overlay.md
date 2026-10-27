# Windows 兼容安装器应用报告（D:\temp-fix → D:\xinWuLin）

日期：2026-10-08 13:3x（GMT+8）
安装器：`D:\temp-fix\apply_overlay.py`（v4 修订版，`--known-windows-checkout` 模式）

---

## 一、结果摘要

| 步骤 | 结果 |
|---|---|
| ① 只读预检 | **PREFLIGHT_MATCH** ｜ payloadFiles=1133 ｜ requiredBaselineFiles=1680 ｜ alreadyFinal=19 ｜ wouldWrite=1114 ｜ **conflicts=[]** |
| ② 应用（--apply） | **APPLIED** ｜ written=**1114** ｜ alreadyFinal=19 ｜ 备份 `.cumulative-source-backup-20261008T052652Z-00e75475` |
| ③ 复验（只读） | **PREFLIGHT_MATCH** ｜ alreadyFinal=**1133** ｜ wouldWrite=**0** ｜ conflicts=[] |

三步退出码均为 0。全程**未修改 Git 设置、未批量转换行尾、未强制覆盖**；所有字节校验（含登记变体）均通过，未使用任何绕过手段。

## 二、变更概览（应用后 git 状态）

- **修改 68 个文件**：`git diff --shortstat` = `68 files changed, 1367 insertions(+), 321 deletions(-)`
- **新增 1006 个文件**（git 可见；其中 6 个为中文路径文件）
- 另有 **40 个 `*.log`** 被工程 `.gitignore` 的 `*.log` 规则忽略（自动不进提交）
- 新增目录分布（Top）：docs 370 ｜ client 230 ｜ tests 224 ｜ server-business 85 ｜ verification 25 ｜ validation 24 ｜ scripts 10 ｜ server 10 ｜ tools 8 ｜ shared 7 ｜ deliverables 5 ｜ 根 JSON 2

**排除项（不提交）**：`.cumulative-source-backup-20261008T052652Z-00e75475/`（事务备份）、`.workbuddy/`（工具与探针数据）、40 个 `.log`（已被忽略）。

要点：
- 68 个修改 = 自 1961fd43 起交付链累积的源码/文档更新（含此前争议的 `LuohanUnityVisualAcceptance.tscn`，已由安装器从原 scene 哈希更新为 payload 版；原字节已完整备份）
- 1006 个新增 = 交付链累积新增（QA 脚本、文档、测试、FemaleSource/贴图资源、docs/verification 证据等）
- 更新文件现为 **LF**（payload 原字节）；既有 required 文件**保持原 CRLF 未动**；部分 payload 本身即 CRLF（如原版 Lua）——混合行尾为包设计内的预期状态

## 三、应用后验证

1. **服务端构建** ✅：`dotnet build server/Jianxia2.Server.csproj`（net8.0；本机 SDK 10.0.302）
   → **成功，0 警告、0 错误**（36.26s；21 个子项目产物，输出位于 bin/obj/runtime —— 均被 .gitignore 覆盖）
2. **安装器兼容自检** ✅：包自带 `test_windows_checkout.py`（独立临时夹具、不触碰工程）
   - 原脚本在本机直接运行会崩溃（见下节平台边界），制作**仅改一处分隔符的适配副本**后执行：
   - **45/45 断言通过**（`"passed": true`）：含 CRLF 变体接受、未登记空白/BOM/单字节/混合换行全拒绝、备份精确字节、回滚精确还原、部分写故障自动恢复、重复应用 no-op、旧 schema 严格模式等
3. **工程测试（尝试）** ⚠️：`tests/StarterStory`（net8.0，roll-forward 运行）在加载阶段因 `starter_source_length` 终止 —— 已定位为**平台边界**（见下节），非应用缺陷
4. **Warehouse 转换复验** ⚠️：`tools/convert_warehouse_ui.py --source <包>/source-audit/... --check` 报 `Stale` —— 已定位为**Windows/Linux 路径分隔符差异**（见下节）；工程中该 JSON 与包 payload **逐字节一致**（573906B，sha256 `83a32578…` 相同）

## 四、三个"平台边界"说明（均与工程内容无关）

| 现象 | 根因 | 证据 |
|---|---|---|
| warehouse `--check` 报 Stale | 该工具用平台相关路径生成 `provenance` 字段：Windows 产量 `Assets\Resources\…`（JSON 双反斜杠），包/工程采用 Linux 生成的正斜杠 | 重生成结果经 **7 处分隔符归一后与工程文件逐字节相等**（同为 573906B / sha `83a32578…`）；前置校验（原 prefab、图集 PNG、字体的 blob/GUID/哈希）全部通过 |
| StarterStory 测试 `starter_source_length` | 该类测试硬编码 **LF 字节长度**（如 3878）；本机 CRLF 检出使其为 3955，运行时代码严格校验长度 | `HEAD` 规范 blob（LF）=3878 = 代码常量；磁盘 = blob 的 LF→CRLF 形式（逐字节相等）。该组 12 个文件全部为 **required 基线依赖**（安装器"已登记 CRLF 变体"合法保留、未改写） |
| `test_windows_checkout.py` 直接运行 KeyError | 脚本内 `str(Path.relative_to())` 在 Windows 生成反斜杠键、却用正斜杠键访问（全脚本仅此一处；作者声明"未在用户 Windows 上运行过该测试"） | 仅将该处改为 `.as_posix()` 的适配副本 → 45/45 通过 |

以上与包 README 的一致声明相符："实际验收环境为云端 Linux；Windows 脚本不能等同于已运行验证"。**未通过换行转换或改配置去"修"这些**（遵循"不改 Git 设置、不批量转换行尾"约束）。

## 五、备份与回滚

- 事务备份：`D:\xinWuLin\.cumulative-source-backup-20261008T052652Z-00e75475`
  （`before/` 68 个原字节 + `journal.jsonl` 3344 行，最后事件 `{"event":"complete","written":1114}` + `PLAN.json` + `MANIFEST.json`）
- 回滚（只读检查）：`python D:\temp-fix\apply_overlay.py D:\xinWuLin --rollback "<备份目录>"`
  恢复（加 `--apply`）：同上 + `--apply`

## 六、未执行（按本轮要求）

- **未提交、未推送**（"暂不推送"）
- 未运行完整测试套件（工程量与平台条件限制；字节锁定类测试需 LF 语义工作区——涉及换行策略，超出本次授权，未做）
- `convert_warehouse_ui.py` 仅运行只读 `--check`（未执行写入模式）

## 附件（.workbuddy/_probe/）

- `apply_commit_scope.txt` — 提交范围完整清单（68 修改 + 1006 新增 + 排除项）
- `preflight_win.txt` / `apply_win.txt` / `reverify_win.txt` — 三步原始 JSON 输出
- `build_server.txt` — 构建输出（0 警告 0 错误）
- `warehouse_diag.txt` / `warehouse_proof.txt` / `starterstory_proof.txt` — 平台边界完整证据
- `test_windows_checkout_adapted_run.txt` — 安装器自检 45/45 输出
