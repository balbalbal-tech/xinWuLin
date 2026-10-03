# GS configuration loading: static byte contract

本阶段恢复配置读取的基础语义，为后续自写服务器读取原 GS 文件提供证据。原 GS、Lua、共享库均未运行；未依赖任何 worlddb 或其派生内容。此前 `npc-quest/` 的 11 个冻结文件未修改。

## 已得到的结果

- 正常启动在 `0x45225e–0x452263` 显式把查找标志置为 **0**。通用读取器 `0xf55a87(path,0,0)` 因此先尝试 **KAloneFile / loose file**，失败后尝试 **KPackFile / PAK**。数据段初始值虽然为 1，不能据此断言正常启动 PAK 优先。此发现补足上一阶段留下的标志最终值缺口。
- KIniFile 使用原始字节和区分大小写的 signed-byte hash；默认节为 `[MAIN]`。缺键、空值、非法数字不是同一种结果。通用 INI 库自动 trim、忽略大小写或把非法数字视为缺值，都会改变行为。
- KTabFile 明文表按 TAB / CR / LF 切分，保留空行的行号；宽度取全表最大列数。公开行列索引从 1 开始，空 cell 返回 `-1`，越界返回 `0`，两者都可写入调用者默认值。
- 字符串截断按字节计数，可能切断多字节文字。查找路径、字段字节、显示字符串需要分开处理；本阶段不做整文件转码。
- 30 个自写转写测试通过；141 项可携带证据检查通过；提供已固定原 ELF 与输入备份时为 197 项检查通过。它们验证静态证据和我们写的代码，**不是原 GS 的动态等价测试**。

## 文件与验证

从项目根目录执行：

```sh
python -B docs/gs-server-authority/config-loading/test_reference.py
python -B docs/gs-server-authority/config-loading/verify_evidence.py
python -B docs/gs-server-authority/config-loading/verify_evidence.py \
  --elf ../analysis-inputs/SO2GameSvrD.static-derived.elf \
  --source-dir ../inputs/gs-authority-source-texts
sha256sum -c docs/gs-server-authority/config-loading/FROZEN.sha256
```

- [CONTRACT.md](CONTRACT.md)：地址、vtable、调用链、原行为与 NEW 安全边界
- [config_reference.py](config_reference.py)：无 I/O 的 byte-only 安全参考转写
- [test_reference.py](test_reference.py)：合成边界与四份原游戏配置的测试
- [verify_evidence.py](verify_evidence.py)：固定 ELF 身份、rel32 调用、vtable、原配置 Git blob/SHA256 核验
- [evidence/elf-witness.json](evidence/elf-witness.json)：27 段短机器码/数据见证、17 个调用、8 个虚表槽
- [evidence/source-fixtures.json](evidence/source-fixtures.json)：四份共 1,094 字节的小型非秘密原配置，保存原 bytes；未包括 servercfg 账号、密码、地址或连接值
- [validation.txt](validation.txt)：此次实际执行记录

## 当前不够的部分

1. KTabFile 完整 Load 有路径条件控制的前置转换分支；该策略和转换算法尚未收束。这里的解析器只接受已经确认的明文表，不把“某些表能解析”推广成“所有 PAK 表都能直接解析”。
2. 尚未覆盖 writable table、所有数字/数组/浮点 getter、配置 cache 生命周期、所有路径根目录设置、包间覆盖顺序和所有启动错误策略。
3. 未接入 production server，未证明它已能启动、连接客户端或驱动任何 NPC/任务。数据语义和 gameplay 可达性仍需各自证明。
4. 原实现存在无界字符串复制、非正输出容量、无 `=` 行、数字溢出等风险。本转写明确拒绝部分输入，属于 NEW 安全边界，不冒充原 bug 的逐指令模拟。

## 建议的下一小阶段

先把已证明的配置/包读取边界接到独立自写模块，输出原类名、文件来源、原字节 hash 与 getter 状态；不修改源数据。随后按用户指定顺序继续网络连接 / 会话 / 池 / 消息分派，再 world / map / NPC / player heartbeat，最后处理 script / persistence / gameplay。当前网络与心跳尚未由本报告恢复。

所有依据固定于 [`balbalbal-tech/gs@5988037`](https://github.com/balbalbal-tech/gs/tree/5988037fa7f800370581c30c23d3b12a37655a9c)。源码路径与完整 blob/hash 保存在证据 JSON；本报告无需读取任何部署秘密。
