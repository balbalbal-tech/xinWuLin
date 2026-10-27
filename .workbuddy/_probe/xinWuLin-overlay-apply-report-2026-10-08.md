# xinWuLin 累计源码包（Windows 兼容修订版）应用结果报告

- **日期**：2026-10-08
- **安装器**：`D:\temp-fix\apply_overlay.py`（v4 修订版，`--known-windows-checkout` 模式）
- **目标工程**：`D:\xinWuLin`
- **结论**：**应用成功**，预检 / 应用 / 复验三步全部通过；**已本地提交（`70327390`）、未推送**。

---

## 1. 结果摘要

| 步骤 | 命令 | 结果 |
|---|---|---|
| ① 只读预检 | `apply_overlay.py D:\xinWuLin --known-windows-checkout` | `PREFLIGHT_MATCH`；payloadFiles=1133；requiredBaselineFiles=1680；alreadyFinal=19；wouldWrite=1114；**conflicts=[]** |
| ② 应用 | 同上 `+ --apply` | `APPLIED`；**written=1114**；alreadyFinal=19；备份 `.cumulative-source-backup-20261008T052652Z-00e75475` |
| ③ 复验 | 同上（只读） | `PREFLIGHT_MATCH`；**alreadyFinal=1133；wouldWrite=0**；conflicts=[] |

三步 EXITCODE 均为 0。全程**未修改 Git 设置（`core.autocrlf` 保持 `true`）、未批量转换行尾、未强制覆盖**。

## 2. 先决条件与保护措施

- 工程状态：`main` @ `1961fd433e99ada95a0215d9f5e63dc72e88d398`（与包声明基线一致）；工作树干净；无未推送提交、无 stash。
- 应用前复核：无 Godot / 游戏 / 服务端进程写入工程；无残留锁与备份目录。
- 事务备份：`.cumulative-source-backup-20261008T052652Z-00e75475`
  - `before/`：68 个被更新文件的原始字节（含 CRLF/BOM 各按原样）
  - `journal.jsonl`（3344 行，末事件 `{"event":"complete","written":1114}`）、`PLAN.json`、`MANIFEST.json`
- 回滚方法（默认只读检查，加 `--apply` 才恢复）：
  ```powershell
  python D:\temp-fix\apply_overlay.py D:\xinWuLin --rollback "D:\xinWuLin\.cumulative-source-backup-20261008T052652Z-00e75475"
  ```

## 3. 变更规模

- **更新 68 个文件**：`git diff --shortstat` = `68 files changed, 1367 insertions(+), 321 deletions(-)`
  - 含此前争议的 `client/SkillVisual/QA/LuohanUnityVisualAcceptance.tscn`（修订清单按固定提交原 scene 哈希接受更新：`"1_test"` → `"1"`；原字节已备份）
- **新增 1006 个文件**（git 可见）：docs 370 ｜ client 230 ｜ tests 224 ｜ server-business 85 ｜ verification 25 ｜ validation 24 ｜ scripts/server 各 10 ｜ tools 8 ｜ shared 7 ｜ deliverables 5 等
- **40 个 `*.log`** 被工程 `.gitignore` 忽略（自动排除，不参与提交）
- 提交时排除项：`.cumulative-source-backup-*/`（事务备份）、`.workbuddy/`（工具数据）、40 个 `.log`

行尾现状（预期内）：更新文件为 LF（payload 原字节）；既有 required 文件保持原 CRLF 未动；部分原版资源本身即 CRLF → 混合行尾为包设计允许的状态，未做全局统一。

## 4. 应用后验证

1. **服务端构建** ✅：`dotnet build server/Jianxia2.Server.csproj`（net8.0；本机 SDK 10.0.302）
   → **成功，0 警告、0 错误**（36.26s；21 个子项目产物，全部位于被 .gitignore 覆盖的 bin/obj/runtime）
2. **安装器兼容自检** ✅：包自带 `test_windows_checkout.py`（独立临时夹具，不触碰工程）
   - 原脚本在本机直接运行会因脚本自身一处分隔符假设（`str(Path)` 键 vs 正斜杠访问）KeyError；作者声明该测试未在 Windows 实机运行过
   - 制作**仅改该一处的适配副本**执行 → **45/45 断言通过**（含：CRLF 变体接受、未登记空白/BOM/单字节/混合换行全拒绝、备份精确字节、回滚精确还原、部分写故障自动恢复、重复应用 no-op、旧 schema 严格模式）
3. **工程测试尝试** ⚠️：`tests/StarterStory` 因 `starter_source_length` 终止 → 平台边界（见下节），非应用缺陷
4. **Warehouse 转换复验** ⚠️：`tools/convert_warehouse_ui.py --check` 报 `Stale` → 平台边界（见下节）；工程中该 JSON 与包 payload 逐字节一致

## 5. 平台边界说明（均与工程内容无关，未做"修复"）

| 现象 | 根因 | 证据 |
|---|---|---|
| warehouse `--check` 报 Stale | 工具以平台相关路径生成 `provenance` 字段：Windows 产出 `Assets\Resources\…`（JSON 双反斜杠），包/工程为 Linux 正斜杠 | 重生成结果经 7 处分隔符归一后与工程文件**逐字节相等**（573906B，sha256 `83a325789110df86e22404492f675c22afde89837bcf4f6edcced9457543f0c8`）；前置的 prefab/图集/字体哈希校验全部通过 |
| StarterStory `starter_source_length` | 该类测试硬编码 **LF 字节长度**；本机为 CRLF 检出（长度更大），运行时严格校验 | `HEAD` 规范 blob（LF）= 代码常量（如 3878）；磁盘 = blob 的 LF→CRLF 形式（逐字节相等）。相关 12 个文件均为 required 基线依赖，安装器"已登记 CRLF 变体"合法保留、未改写 |
| 自检脚本直接运行 KeyError | 脚本内一处 `str(Path.relative_to())` 平台假设 | 仅改该处（`.as_posix()`）后 45/45 通过 |

以上与包 README 声明一致："实际验收环境为云端 Linux；Windows 脚本不能等同于已运行验证"。**在"不改 Git 设置、不批量转换行尾"约束下，这些属预期边界，无需处理。**

## 6. 未执行事项

- **未推送**——已按要求完成本地提交：`70327390`（2026-10-08 13:51，1074 文件：68 修改 + 1006 新增；提交时排除备份、`.workbuddy`、存档与编译产物）
- 未运行完整测试套件（字节锁定类测试需 LF 语义工作区；涉及换行策略，未做）
- `convert_warehouse_ui.py` 仅运行只读 `--check`（未执行写入模式）

## 7. 附件索引（`.workbuddy/_probe/`）

| 文件 | 内容 |
|---|---|
| `apply_commit_scope.txt` | 提交范围完整清单（68 修改 + 1006 新增 + 排除项） |
| `preflight_win.txt` / `apply_win.txt` / `reverify_win.txt` | 三步原始 JSON 输出 |
| `build_server.txt` | 构建输出（0 警告 0 错误） |
| `warehouse_diag.txt` / `warehouse_proof.txt` / `starterstory_proof.txt` | 平台边界完整证据 |
| `test_windows_checkout_adapted_run.txt` | 安装器自检 45/45 输出 |
| `apply_report_windows_overlay.md` | 应用当日报告（姊妹篇） |
