# 原版同步机制静态审计（2026-10-13）

此目录保存既有研究的最小文档发布副本，不包含运行实现、原版程序或私人运行材料。

- [原生 GS 登录技能与发送缓冲](gs/REPORT.md)：登录角色记录逐条生成6字节技能应用消息，连接级缓冲聚合；升级复用单条更新链。
- [原生 GS NPC / AOI](gs/npc-sync-findings.md)：最小/详细NPC消息、区域及邻区广播、逐观察者修改；未证明的删除opcode、tick频率和客户端补全时机保持未知。
- [原 Unity 客户端](unity-client/REPORT.md)：独立精简角色技能查询、本地静态目录、学习/升级后的单条更新与对象/血量同步分工。
- [原静态证据清单](gs/EVIDENCE_MANIFEST.json)：14个函数范围、ELF机器码SHA256及关键指令字节。
- [发布文件清单](PUBLICATION_MANIFEST.json)：每个发布文件的相对路径、字节数、SHA256、原始来源及转换说明；清单不自包含自身摘要。

## 必须保留的边界

原 native GS 与 jian2Code Unity 客户端不是已验证可直接互通的同版线协议。native技能0x32/0x03与Unity 421/41等编号不得直接混用。所有结论基于静态字节、反汇编或固定提交的源码阅读；没有执行原 GS、运行原客户端联机、抓包或验证NEW改造后的运行结果。

报告中的NEW 78页请求、61请求/0.718秒等是审计时点的背景问题记录，不表示仓库当前仍有这些问题；建议是重建设计，不能标成已经恢复的原版字段或已通过的验收。

## 输入与随附材料

GS来源固定于 `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`，Git blob、原输入SHA256、解包ELF SHA256及静态归档摘要保留在 [GS报告](gs/REPORT.md#来源与版本边界)。Unity来源固定于 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`；报告中的源码路径与行号可按该提交复核。

仅随附证据清单列出的14份关键函数 `.asm`。NPC探索反汇编、Unity `source/`、另外两份回调注册片段、原4,940,324字节程序、26,589,960字节解包ELF、架构数据库、恢复归档、截图及私人QA材料均未打包。缺失材料不会被本清单伪装成已随附证据。

## 发布准备差异

1. 两份原REPORT分别置于 `gs/` 与 `unity-client/`，避免重名；修正相对链接、来源定位及未随附材料说明，保留原结论与未知边界。原工作协调措辞改为审计背景说明，不带本机路径。
2. 原14份 `.asm` 文件保持不动；发布副本只将objdump首部输入locator替换为逻辑文件名 `SO2GameSvrD.unpacked.elf`。该行之后的汇编、指令字节及空白逐字节相同。清单同时记录原始与发布副本的摘要。`EVIDENCE_MANIFEST.json` 本身逐字节保留；其 `codeSha256` 是ELF函数机器码摘要，不是 `.asm` 文本摘要。
3. `capture_evidence.py` 改为显式 `--elf`、`--architecture-db` 和 `--output-dir` 输入；数据库只读打开，导出的objdump首部统一为逻辑文件名。原14函数选择、数据库范围查询、两份补充片段、跳表/指令字节校验与清单结构不变；错误处理改用显式异常。脚本不执行输入ELF。

## 需要重新静态核验时

自行提供与报告SHA256一致的解包ELF及原架构数据库，并安装Python 3与GNU objdump。示例从本目录执行，输入不属于发布内容，输出应使用独立目录：

```sh
python3 gs/capture_evidence.py \
  --elf inputs/SO2GameSvrD.unpacked.elf \
  --architecture-db inputs/architecture.sqlite \
  --output-dir recaptured-evidence
```

该操作只读输入，生成14函数反汇编、原脚本另含的两份注册/跳转片段与证据清单。相同输入的机器码SHA应一致；objdump版本可能影响文本呈现。发布准备中的复核结果以最终发布清单记录为准，不代表运行验收。
