# xinWuLin 项目长期记忆

## 累计源码包（overlay）应用 —— 已成功应用（2026-10-08）

- 应用方式：`D:\temp-fix\apply_overlay.py`（v4 修订版）`--known-windows-checkout`：只读预检 → `--apply` → 复验，三步全过（最终 alreadyFinal=1133、wouldWrite=0）。written=1114（1046 新建 + 68 更新）；事务备份 `.cumulative-source-backup-20261008T052652Z-00e75475`；**已提交 `70327390` 并推送至 GitHub**（`balbalbal-tech/xinWuLin`，fast-forward `1961fd43..70327390`，经 ls-remote/API + 抽样 blob 校验；提交排除备份/.workbuddy/存档/编译产物）。
- 工程为 Windows + `core.autocrlf=true` 检出（无 `.gitattributes`）：工作区文本为 CRLF、git 索引为 LF。**全程未改 Git 设置、未批量转换行尾。**
- 兼容模式原理：修订清单逐项登记"LF→CRLF 纯字节替换"变体（严格绑定 source/checkout 双哈希、字节数增加、哈希不同）；只接受登记变体，未登记改动整批拒绝。**旧安装器（无此模式）在本工程会报系统性假冲突**（首轮 670 项中 669 项为纯行尾差异）。
- 旧 tscn 差异（id `"1_test"` vs `"1"`）已由修订清单正确处理：从固定提交原 scene 哈希接受更新，原字节完整备份。
- 平台边界（记录、勿"修"）：
  1. `tools/convert_warehouse_ui.py --check` 在 Windows 报 Stale —— 工具用平台相关路径生成 provenance 字段（反斜杠 vs 正斜杠）；归一后逐字节相等。该检查在本机天然不通过，属预期。
  2. "字节锁定"类测试（硬编码 LF 长度，如 `StarterStory` 的 `starter_source_length`）在 CRLF 工作区不可运行——需 LF 语义工作区（Linux 验收环境）；相关文件均为 required 依赖，安装器合法保留 CRLF 未改写。
  3. 包内 `test_windows_checkout.py` 直接运行会 KeyError（`str(Path)` 键 vs 正斜杠访问）；适配副本（`.as_posix()` 一处）45/45 通过。
  4. git 对 `refs/remotes/**` 的自动更新（push/fetch/update-ref 的 ref 落盘）在本环境会**静默丢失**：reflog 有记录、ref 文件未创建、退出码正常。处理：以标准格式手工补写 `.git/refs/remotes/origin/main`（40 位 hash + `\n`）即恢复；远端状态永远以 `ls-remote`/API 为准。
- 应用后验证：`dotnet build server/Jianxia2.Server.csproj` 成功（0 警告 0 错误）。
- 预检/分析/报告产物：`.workbuddy/_probe/`（`apply_commit_scope.txt` 为提交范围清单；`apply_report_windows_overlay.md` 为完整报告）。

## A/B/C 分阶段交接包应用范式（2026-10-15，已验证可复用）

包结构固定：`INDEX.json`（全包逐文件 sha256/bytes）+ `STAGES.json`（阶段顺序/manifest sha256）+ `stages/<X>/{MANIFEST.json,payload/,preimages/}` + `apply_stage.py`（默认 dry-run，无 Git/网络）。

**标准流程（顺序不可颠倒）**：
1. 解到仓库外新目录 → 逐条核 INDEX 与各阶段 MANIFEST 哈希 → 115→113 唯一路径去重、识别跨阶段共享路径。
2. 只读预检：remote/分支/HEAD、worktree+index 状态、`git check-attr -a` 全部目标路径、`.gitattributes`/`core.autocrlf`/LFS。
3. `apply_stage.py --repo <repo> --stage X` 默认 dry-run；确认后才 `--apply --confirm X`。
4. **CRLF 阻塞的标准解法**：CRLF 工作区对 LF preimage 必然冲突。判定"仅换行差异"的充要证据 = `HEAD blob 逐字节 == preimage` + `git diff HEAD -- <path>` 为空 + index 无暂存 + attributes 无 filter/eol + `crlf==lf==cr` 无孤立 CR。满足后按 §5 手工写**精确 payload 字节**（不是 CRLF 版），官方脚本随后会把它判为 alreadyExpected 并接管其余路径；若先写精确 payload，后续阶段（如 C）反而零冲突。
5. 逐条核 worktree after sha256 → 只 `git add -- <manifest 路径>`（禁止 `git add .`）→ 核 `git diff --cached --name-only` 集合完全等于 manifest 集 → 用 `git ls-files -s` + `cat-file --batch` 复核**索引内 blob 字节** sha256。
6. 构建/实跑可用验证 → `git commit -F <utf8 文件>` → 复核提交内 blob（`ls-tree` + `cat-file`）与 afterSha256。

**可复用脚本**（`D:\handoff_verify\`）：`verify_pkg.py`（包内哈希）、`preflight3.py`（对当前 HEAD 的逐路径状态分类 + 换行差异判定）、`apply_crlf_variant.py`（受控 CRLF 变体写入 + 备份 + 回滚）、`stage_verify.py`（worktree/暂存/blob 三重校验）、`verify_commit.py`（提交内 blob 校验）。

**坑点**：
- 各阶段测试程序集的 `AssemblyName` 常与目录名不同（`tests/MobileCanonicalCreatureRepeated` 产出的是 `Jianxia2.BusinessHost.Tests.dll`）——先列 bin 目录确认。
- 服务端测试需 `business_lua.dll` 位于**测试输出目录**；来源 `runtime/native-win64-business-01/business_lua.dll`（静态链 Lua 5.5.1，无外部依赖）；先跑 `tools/modern_lua_business/probe_native.py --library <dll>` 验 ABI。
- 服务端测试第 3 个参数要求"**尚不存在**的输出目录"；D 盘 `Remove-Item` 会被 safe-delete 拦截 → 直接换新目录名，别删旧目录。
- 校验哈希**不要用肉眼比对字符串**：用 `bytes`/`int` 比较（`int.from_bytes(digest,'big') == int(field,16)`），避免把 64 位十六进制误读成非十六进制。
- 提交信息：仓库风格为**单行祈使句、无正文**。
