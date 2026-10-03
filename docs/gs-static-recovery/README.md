# GS 静态恢复资料

本目录可随重建服务器源码提交 Git。它包含旧 GS 的局部静态恢复报告、数学/行为转写、测试、API/协议目录和经过选择的汇编证据。它不是原 GS 完整源码，也不证明与当前 Unity 数据或 Godot 协议完全兼容。

## 阅读入口

1. [战斗公式](combat/GS_COMBAT_RECOVERY.md)：魔法数值、命中、暴击、防御阶段和整数/浮点顺序
2. [生命周期](reports/lifecycle.md)：启动、帧门控、世界/区域/实体更新及延迟删除
3. [网络](reports/network.md)：连接状态、71个处理器、84项帧长度和二级分发
4. [领域模块](reports/domains.md)：类型、配置、任务、物品、持久化及Lua宿主边界
5. [子技能与Aura桥](reports/subskill-and-aura-bridge.md)：脚本ID213、概率因子、NPC随机状态和一次子技能替换
6. [本次验证](VALIDATION.md) 与 [恢复来源](provenance/archive-recovery.json)

其中历史四份报告和既有转写来自已校验的两份交付ZIP；最新子技能报告重新编写，并用重新取得的同哈希旧GS样本核验机器码。未声称环境变更前尚未保存的临时文件被原样恢复。

## 证据与压缩后的文件组织

- A：字节、机器指令、重定位或RTTI直接支持的事实
- B：名称、源码/配置与A级证据共同支持的解释
- C：设计建议或未完全证明的结构推断
- U：本文明确列出的未知映射或语义

历史报告提到的独立 `.asm` 文件在这里合并保存，内容可按地址或 `ARCHIVE ENTRY` 搜索：

- `combat/evidence/selected-functions.asm`：战斗函数
- `evidence/domains-selected.asm`：领域函数
- `evidence/lifecycle-selected.asm`：生命周期函数
- `evidence/network-selected.asm`：网络函数
- `evidence/subskill-selected.asm`：本次重新导出的子技能分支

前四项的原ZIP文件名、原内容SHA和起始行见两个 `assembly-index.json`。新提取的关键指令字节、技能表名称和虚表指针在 `evidence/subskill-byte-witness.json`。objdump 的“最近符号+偏移”不一定是该函数真实名称。

保留了6组脚本表、模块入口、业务RTTI、选定调用图及协议目录。没有收入原/解包ELF、ZIP、大型SQLite、全量调用/函数/字符串索引、缓存或内部会话资料。历史报告的36,131函数和485,938调用等统计属于旧完整索引，不能误读为本目录具有同样的全量索引。

`sources/skillfunctions.lua`、`sources/gblvar_cfg.ini` 是历史源码读取返回的UTF-8内容导出；原仓库提交和Git blob见恢复来源。它们不是宿主实现，不应仅靠Lua注释推导机器码的舍入顺序。

## 可重复验证

本地仅需 Python 3 标准库：

```sh
python3 -B tools/run_checks.py
python3 -B tools/verify_evidence.py
```

有授权的同哈希样本时，可做额外静态字节验证：

```sh
python3 -B tools/static_unpack_sample.py /path/to/SO2GameSvrD /path/to/derived.elf
python3 -B tools/run_checks.py --elf /path/to/derived.elf
python3 -B tools/verify_evidence.py --elf /path/to/derived.elf
```

第一个脚本仅解码固定样本中的压缩数据，拒绝不匹配的输入。后续脚本读取字节，不加载或执行ELF。未提供ELF时，12项网络字节测试明确跳过，其余18项局部语义测试可独立运行。

## 实现边界

当前重建可采用 GS 的模块边界和已证明的局部数学契约；当前Godot协议和Unity数据应通过明确的适配层连接。KPlayer与KNpc在此GS中是组合关系。旧GS同名天阴死卫80级、Unity1087为1级，不能直接替换属性。

最新证据只证明 Unity 201效果参数提取脚本ID213，以及旧GS中 factor 对触发阈值的作用。脚本213宿主实现、Unity子技能执行桥和属性来源未恢复。因此不能据此开启未经验证的Aura或宣称恢复了原始最终触发概率。
