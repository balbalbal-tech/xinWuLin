# Business 启动资源：有界审计与换行恢复

适用资源版本：b3466ff7f2391090282941f6425a145720cccfc4。默认只读审计；不运行服务、不安装软件、不改 Git 配置、不访问网络、不操作存档。先通过正常仓库更新取得配套工具和清单，保留本地修改，不使用 reset/clean。

## 使用

在仓库根目录，用现有 Python 3.12+ x64 执行（若 python 未指向该环境，替换为自己的 Python 完整路径）：

```powershell
python .\tools\windows_playtest\audit_business_resources.py
```

只在客户端、服务完全停止后，审阅结果并显式允许修复：

```powershell
python .\tools\windows_playtest\audit_business_resources.py --repair
```

审计退出码：0全部原件；1发现可精确修复的已知换行变体；2存在未知/缺失/读取故障。默认审计不会写报告文件或资源。工具不请求安装Git或下载内容；修复需要本地Git能读取固定提交对象，缺少时停止，请通过正常仓库更新取得该历史，不用别的分支文件代替。

## 范围与拒绝规则

固定清单包含 Run-BusinessServer.ps1 的九个业务资源root中全部已发布文件（含manifest、模块与原始文件），以及泉州导航压缩文件，共72项。目录是 npc-learning、StarterStory、CityTour、StarterTraining、StarterTown、player-growth、WantedCombat/ExperienceSources、NoviceHunting、OrdinaryCrafting。工具不会递归修改仓库，也不处理外部 maps_s.pak、DLL、客户端资源或存档；未列入清单的本地额外文件不会被改变。这不是全部游戏资源或玩法验收。

每项原始长度、SHA256、Git blob 和已证明的换行变体哈希由云端已验证源码生成，工具固定校验清单本身的SHA256，不信任可变工作树manifest来定义正确值。任一文件未知、缺失或经过编码转换，整批修复在写资源前停止。不能以跳过这些文件的方式强行修复其余项目。

允许变体仅是原件的全文件LF形式或全文件CRLF形式，且必须匹配固定候选哈希；任意混合换行或编辑不在候选内即拒绝。原件本来CRLF或混合行尾时，修复从固定Git对象提取并逐项验证精确原字节，不统一改成LF、不解码重编码。压缩等含NUL二进制没有换行候选。原件已经正确时保持不动。

例如 growth_source_identity: script/global/playerloginin.lua 对应 server-business/ModernLua/data/player-growth/script/global/playerloginin.lua，原件53725字节，SHA256 332a18129b05a61ce8537882cddefffc6cb1d8341c29a6c99a98ac8ccb967349。无需再逐个询问哈希；审计同时检查其余列入范围的资源。

## 备份、故障与恢复

修复前先验证所有待修复项及其固定Git原件，再创建 runtime/business-resource-backup-随机后缀 唯一目录，将全部将被修改的文件按原路径放在 before/ 内，逐项核对备份。journal.json 记录每项原哈希、变更前哈希、备份路径和进度。所有备份完成并验证后才开始替换。

每个文件使用 os.replace 原子替换；整批不是单一事务，断电/磁盘故障可能让部分文件已恢复、其余未恢复。出现失败时：保持停服，保留整个备份目录和日志，重新运行只读审计；以实际文件哈希判断状态，不能仅靠最后一条日志。已恢复项应为固定原件哈希，未恢复项可能仍是记录的变体。确认没有未知变化后可再次显式 --repair，新的备份目录只处理余下项目。不要盲目整批回滚、覆盖后续编辑或删除失败目录。

若需要撤销修复，先逐项确认当前文件仍是该条 originalSha256、before/备份匹配beforeSha256，且没有服务运行或后续编辑，再人工恢复相关备份；未经核对不要覆盖。备份保存的是修复前可能无法通过Host校验的字节，回滚不能解决资源校验错误。发生磁盘写/权限错误时先解决原因，工具不会提权、修改安全设置或自动重试覆盖。

若此前 Run-BusinessServer 已为 playtest-save-01 创建标记，资源恢复后用原完整服务命令加 -Resume，不删存档或伪造标记；从未创建的新目录仍用正常首次启动方式。看到Host真正的监听输出后再启动客户端。

## 验证边界

已做轻量Linux字节夹具、真实隔离Git对象读取和72项原始基线审计，涵盖原件、CRLF变化、原始CRLF、混合原件精确恢复、未知混合/编辑拒绝、备份和替换故障。Windows Python、PowerShell、文件替换及游戏启动未由此任务执行；不宣称Windows玩法通过。

## 重跑工具测试

在完整仓库根目录执行 `python tools/windows_playtest/test_resource_repair.py`，会检查独立临时夹具和当前72项资源原件。若只想验证工具逻辑，不检查当前工作树资源，追加 `--fixtures-only`。测试不修复当前工作树；Git夹具在独立临时仓库运行。Git对象读取设30秒超时，找不到Git或超时均清晰停止，不安装工具。
