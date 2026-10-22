# 原 GS 动态刷怪 loader 静态审计

## 可直接采用的结论

1. 每图动态刷怪确由服务端配置驱动：地图 INI 的 Main/NpcSorts、NpcSortN/Name、Number，与该地图的 Npc_S.dat 配合；DAT 的模板名再关联服务端 settings/npcs.txt。不是客户端 worldb.bin 的截取表。
2. **Number 是启动阶段逐类创建尝试次数**。泉州府西五类合计 351 次，不是 138 只；138 是 DAT 候选锚点总数。分配/初始化失败可使实际创建数更少，本审计没有运行服务器，不能给在线存活数。
3. **模板查找 key 是模板名的 32 位字符串哈希，不是 TXT 行号**。TXT 物理行号另有保存，不能直接当查找 ID。
4. **重生时间单位已用原代码证明为游戏逻辑帧**，不是靠中文表头猜测。计时在进入重生等待状态时设置，条件为当前帧严格大于截止帧。默认目标速度 18 FPS，但存在改速函数，因此 540 帧只可写“默认目标速度下名义 30 秒”，不能宣称精确每 30 秒刷一批。
5. **INI Level 的读取已证，随机等级效果未证**。已追的创建函数使用 npcs.txt 第 40 列等级初始化。泉州府西表中等级为 2/5/10/9/14，不能把 INI 的 1,5 / 8,10 / 8,10 / 20,20 / 20,20 直接称为实际随机等级。
6. 点位不是全地图均匀随机：按占用数选择锚点，或用 PRNG 对锚点数取模；再选 64 方向之一，沿方向逐步偏移到检查失败或上限。最终出生坐标不必等于 DAT 中原始锚点。

## 原件与复原来源

原仓库固定 commit：5988037fa7f800370581c30c23d3b12a37655a9c。原 packed Git blob 经内容计算复核为 dc8bf07d56e203fba4999f2c08d2f87ad8c903cc；大小 4,940,324；SHA256 882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884。

本次分析派生 ELF 大小 26,589,960；SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。没有执行、动态加载或仿真原件/派生件。没有构建、Git 操作、上传或修改生产环境。

本次另用自编 verify_static_bytes.py，读取已有恢复包中的静态块配方，通过 Python 标准库 LZMA1 在内存重新解压五块，逐块检查哈希，最后逐字节比较整个派生 ELF，全部一致。恢复包中的代码只读未运行，没有再写大 ELF。该验证是“基于已有配方的独立字节复原”，不是声称独立重新推导 UPX 格式。详见 static-byte-verification.json（块偏移、每块 hash、配方 hash、恢复包 hash）；脚本可复核。

VA→文件偏移以 PT_LOAD 为准：第一段 VA 0x400000、文件偏移 0、文件长度 0x161c72e；第二段 VA 0x1c1c740、文件偏移 0x161c740、文件长度 0x33e800。audit.json 的 evidenceRanges 给出每段有限反汇编的地址、文件偏移和原始机器码 hash。反汇编保留指令字节，删除不相关的“最近残存符号+偏移”标签，避免错认函数名。本结论不使用重建 C# 地址注释作为原 consumer 证明。

## 原生调用链与字段证据

### 地图装载和初始创建

- 0x6db5c2：从 List/%d 找地图 stem，构造 rodata 0x13cfac6 的 `\maps\%s.ini`。Main/NpcSorts 读取调用在 0x6db71b，写 world+0xad4。为零即返回，不继续此动态路径。
- 分配每类 44 字节 config，NpcSort%d 格式串在 0x13cfae1。Name 调用 0x6db80b，Level 调用 0x6db8e5（保存两个整数于 +0x20/+0x24），Number 调用 0x6db94d（保存于 +0x28）。Name 经过 0x4ce422 的名称替换流程。
- rodata 0x13cfafd 为 `\maps\%sNpc_S.dat`。先读 12 字节头，首个 u32 为 DAT 类别数；每记录固定头 72 字节，接 scriptLength 字节脚本，再接 pointCount × 8 字节点坐标。
- DAT 固定头：0x00 模板名[32]，0x20 显示名[32]，0x40/0x41 两字节字段，0x42 uint16 字段，0x44 pointCount（native 按有符号 16 位使用），0x46 uint16 scriptLength。内存扩展记录 200 字节。读点调用 0x6dbeab；每点引用计数初始化为零。
- 0x6dc014 调用 0x4ce256 对模板名/显示名做替换。原 npc_replace_name_old.txt 和 new.txt 在该版本同 blob 99cb3bf35cc0aa4940f6c5656689205aef2df708，文件 SHA256 d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7，因此此配置替换表本身没有 old→new 名称差异。配套证据在主审计 evidence/extra-source-manifest.json / evidence/settings-tree.json。
- 0x6dc0ac 按 INI Name 与 DAT displayName 做 strcmp（0x6dc142）；保留最后一个命中，无命中跳过。
- 内层循环上限在 0x6dc3dc 读取 Number；每次 0x6dc364 调 0x6dca70 选点，0x6dc3a7 调 0x4ca85e 创建。即使创建失败仍推进循环，没有在这里保证成功数补足到 Number。
- 0x4ca85e 在 0x4ca8b3 哈希 DAT 模板名，然后 0x4ca8d2→0x4cb242→0x4ca9f6 分配/初始化 NPC；0x4cab1a 调 0x5ad3f6。保存锚点位置到 NPC+0x98/+0x9c，索引到 +0xa0，显示名到 +0xac，脚本到 +0x1058。分配/初始化可失败。

### 模板键与等级

0x4c7804 引用 rodata 0x13614b9 的 `\settings\npcs.txt`，0x4c7815 调模板装载 0x5f6eec。表首列名称在 0x5f70cd 调同一个 0x4b306a 得到 uint32 key，0x5f7cc9..0x5f7d16 插入 key→模板映射。0x5f70db 另存行序号。NPC 初始化在 0x5ad47f 调 0x5f816a 按该 key 取模板；找不到时返回默认模板 this+0x60。

0x4b306a 的 mode0 会先调用 0xf64d1c，仅把 ASCII A–Z 转成 a–z，然后按有符号字节逐个计算；精确 uint32 算法及五个结果见 audit.json，assemble_audit.py 内有独立计算函数。高位 GBK 字节不能按 unsigned char 或 Unicode 字符参与，否则结果不同。

等级证据：0x5f789e 指定第 40 列，0x5f78a6 保存到 template+0x5c；0x5ad5e7..0x5ad5f0 将其写到 NPC+0xd6。INI Level 的两个整数并没有在已追初始创建链中被传入此初始化。表字段之后可被脚本/其他流程改变与否不在此审计范围，故“在线最终等级”不作保证。

### 锚点和实际坐标

0x6dca70（初始，DAT index）与 0x6dc642（重生，displayName）都使用每锚点引用计数。

当 pointCount≤Number 时先按数组顺序找 usage=0、地图检查返回 0 或 4 的锚点；否则或找不到时调用 0xf628c6(pointCount)。初始函数按 DAT index 访问同索引 INI Number，说明原实现依赖相应排列，不能在通用导入时忽略这一点。随机 fallback 没有重复上述基点筛选。

随后 0x6dcd76 取 PRNG(64) 方向，r 从 1 到 249：dx=(2*cos[dir]*r)>>10，dy=(2*sin[dir]*r)>>10，遇地图检查非零停止，保留最后一个检查为零的偏移；最后加到锚点。0x5d787e / 0x5d7854 的 GOT 重定位明确对应 g_nCos / g_nSin，见 selected-relocations.txt。初始锚点筛选为 0x6da50a，重生锚点筛选为 0x6da05e；两者后续方向偏移检查均为 0x6da50a（重生调用在 0x6dca0e）；本审计只证明数值分支，完整地形枚举语义 UNKNOWN。

PRNG 0xf628c6：seed=uint32(seed*0xf25+0x7385)，返回 seed%n；n=0 时返回 0。共享 seed 和其他调用会影响序列，不能由静态表预测一次真实启动的最终落点，也没有“全图均匀分布”的证据。

### 死亡后重生状态与单位

- 0x5f7310 指定模板表第 10 列，0x5f7318 读到 template+0x54；0x5adb22 将其复制到 NPC+0x18c0。与原表头“重生时间(游戏桢数)”一致。
- 状态 5 回调 0x5bf086 在条件满足时通过 0x5bf1af 调 0x5ba0e0。后者在非玩家通常分支 0x5ba2c7..0x5ba2dd 设置 NPC+0x18ac = g_GlobalVariable+0x1c + NPC+0x18c0，并设状态 6。不是直接等同于致死瞬间。
- 0x5aaec6 按 state×16 从表 0x1c225c0 取 member function pointer。state6 项在 0x1c22620，值 0x5bf1e6，另一个 this-adjustment 字为零；见 state-table.json。
- 0x5bf1e6 首先调 0x5b55e4，仅当 signed currentFrame > deadline 才继续。NPC 分支在 0x5bf981 调 0x6dc41e 释放原点引用；成功后 0x5bf9d3 调 0x6dc642 重新选点；0x5bfb96 调 0x5ad3f6 复用同一 NPC 初始化，然后 0x5bfbd9 移回地图。存在玩家/标志条件分支，这不是无条件全图补刷器。
- 帧单位有独立 native 证据：0x67b4bf..0x67b4d3 每次逻辑步把 g_GlobalVariable+0x1c 加一；rodata 0x13ada08 的日志将该值称 GameLogicFrameTime，并用 frame×1000 与 elapsedMs×GameLogicFps 比较。
- 0x4b000c 写默认目标 FPS=18；0x4b137a 可修改速度并重置时基。严格 `>`、前置死亡动作/状态、调度、服务器负载、改速共同影响墙钟间隔。即使默认18FPS，540帧也不能精确说成“死亡后整30秒”。

## 泉州府西（GS105）五类核对

|模板 key / 显示名|哈希 uint32（hex）|初始尝试 Number|候选锚点|模板等级|重生帧|默认18FPS名义延迟|
|---|---:|---:|---:|---:|---:|---:|
|小白兔 / 野兔|2832777657 (0xa8d8c1b9)|85|29|2|540|30s|
|小灰兔 / 灰兔|2838262670 (0xa92c738e)|100|44|5|540|30s|
|小黑兔 / 月亮兔|2837822315 (0xa925bb6b)|1|4|10|3600|200s|
|无赖 / 无赖|3984787558 (0xed830866)|85|31|9|540|30s|
|小野猪 / 野猪|2840477676 (0xa94e3fec)|80|30|14|540|30s|

合计 351 次初始创建尝试、138 个候选锚点。表中的哈希是模板查找键，不是声称所有网络消息/客户端字段都使用此 ID。GS100 的 NpcSorts=0 仅证明该动态 INI/DAT 路径不创建怪，不能排除固定 NPC、脚本生成或其他路径。

## 仍为 UNKNOWN

实际在线创建/存活数量；真实墙钟重生间隔与运行时 FPS；INI Level 在其他流程是否仍有作用；完整地形检查语义；运行时空间概率分布；模板哈希碰撞处理；脚本或其他系统对数量、属性、刷新点的修改。以上不能用当前重建实现补作原版证据。

机器可读结论：audit.json。原字节独立复原：static-byte-verification.json。有限反汇编/rodata/重定位/状态表均在本目录。原配置和完整坐标继续引用主审计 priority-maps.json，避免重复大文件。

## Portable input and rerun boundary

Only the two byte/record verifiers were adapted: their input roots are explicit environment variables or the catalog directory relative to the verifier. Parsing, reconstruction, digest pins and assertions are unchanged. The adapted source files were actually executed in a clean catalog copy, not credited with an earlier version's results.

```sh
GS_STATIC_INPUT_ROOT=/path/to/pinned/static-inputs python3 -B native-loader-audit/verify_static_bytes.py
GS_SPAWN_AUDIT_DIR=/path/to/this/catalog python3 -B native-loader-audit/verify_region_records.py
```

The first command requires the external packed input `SO2GameSvrD`, the independently retained `static/SO2GameSvrD.unpacked.elf`, and `Jianxia-GS-Static-Unpacked-Recovery-20261014.zip` under the supplied root. Those binary containers are not included here. Archive members are read as data only; the original packed or derived program is never executed. The second command reads the existing catalog raw files and `priority-fixed-npcs.json`. Run in a writable verification copy because each verifier writes its result JSON.

The clean rerun reproduced all 26,589,960 derived bytes exactly and passed all GS100 38 / GS105 10 region-record checks. All 80 preceding catalog files remained byte-identical. Public report input paths and assembly file headers use labels; instruction addresses, opcode bytes and conclusions were not changed. This is static evidence, not live GS execution, world activation, AI recovery, or a runtime spawn-count guarantee.

`files-manifest.json` covers exactly the other 32 delivered files in this directory, including the six-entry region manifest. It does not claim that omitted generation scripts or external binary inputs are bundled.
