提交说明（2026-10-27）

此 ZIP 是基于 main 85b5d54668c61e138f4a3763d653b63a1d63bcc7 的源码/配置覆盖包，不是完整独立客户端或安装程序。
1. 先备份或提交 D:\xinWuLin 中的本地改动，确认工作区与基线匹配；不要无审阅覆盖自己的修改。
2. 将 ZIP 内容直接解压到 D:\xinWuLin（根目录直接包含 client、scripts 等），按相同路径覆盖。
3. 使用 git status 和 git diff 审阅变更，再自行选择文件并手动提交。FILES_SHA256.txt 可用于逐文件校验（不包含自身）。
不需要运行任何 Python 安装或合并脚本；仓库原有 .py 仅作为普通源码交付。两个根目录说明/校验文件是交付辅助文件，可不提交。

范围：新增菜单 28，原 1–27/default 不变。保留 main 85b5d54 的 road raw-file-hash 修复；不加入未联合 engine 验收的 schema6/1267–9 候选。
新联合实际验收仅 map1/map2，不代表全 31 地图新回归，也不宣称原 GS 行为。打包阶段仅核验源文件和 ZIP 字节，未运行 Host/Godot/编译或新运行时测试。
JSON 和记录保持明文；原四个巨型逻辑 JSON 已由基线明文读取方案替换为 16 个 parts，不包含 .gz。
包含已授权原始配置二进制 auto_paly_levelinfo.decoded.bin（level table）及 UTM CAFETA 原字体 TTF；它们是数据/字体资源，不是编译程序。不包含 DLL/PDB/EXE/SO、.git 或用户存档。
该覆盖包不补齐基线已有的其他资源；请保留现有仓库资源。新资源补入 LegacyManuallevelupForm.json 和 UTM CAFETA 字体。
