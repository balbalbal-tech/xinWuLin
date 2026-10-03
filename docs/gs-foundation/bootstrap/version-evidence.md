# GS 最小 bootstrap：版本配置与包表静态证据

复核时间：2026-10-03 UTC。样本为 `analysis-inputs/SO2GameSvrD.decoder-verified.elf`，本轮重新计算 SHA-256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

仅使用 ELF 静态字节、`readelf`、`objdump` 与既有 lifecycle 报告；未执行、加载或模拟 GS，未读取 servercfg 的连接值/凭据，未读取 worlddb 或其导出。除本文件外不写入任何文件。

## 1. 必需版本与可选版本不是同一启动条件

| 用途 | 原调用使用的路径字节 | 节 | 键 | 默认值 | Init 层结果 |
|---|---|---|---|---|---|
| 必需 GS 版本 | `\settings\gs_version.ini` | `version` | `GameSvrVerion` | 0 | 打开/解析接口为空或结果等于0则失败 |
| 可选版本上界 | `version.ini`，无前导分隔符 | `Version` | `Upper` | 必需 GS 版本 | 文件不可用仍继续；最后取 signed max(Upper, GS版本) |

`GameSvrVerion` 的拼写确实如此，不应擅自改成 `GameSvrVersion`。表中大小写是二进制传入的原始字面量，不单凭这些调用点推断所有 INI 匹配规则。

### 必需版本的完整局部分支

1. `KSwordOnLineSever::Init` 入口 `0x45220e`；`0x452308` 装入路径 VA `0x1356bf3`，`0x45230d` 调用 INI 打开/解析工厂 `0xf56b28(path, 0, 0)`
2. `0x45232b -> 0x45b932` 检查包装器指针是否非空。失败路径 `0x452337–0x45235a` 打印/记录错误、设置 EBX=0，跳到共同清理出口 `0x452f93`；`0x452fcc` 将 EBX 放入 EAX 返回
3. 成功后通过 INI vtable `+0x50` 读取整数：`0x452375` 指定输出地址 `0x1f5b9f8`，`0x45237b` 指定默认0，`0x452380` 传键，`0x452385` 传节，`0x45238d` 虚调用
4. `0x45238f–0x452397` 只判断输出值是否为0；非零进入 `0x4523c1`。零值路径打印错误并在 `0x4523b7` 设置 EBX=0，跳共同出口
5. `0x4523c1–0x4523ce` 将该非零值复制到服务器 `+0x0c`。本调用点没有 `>0` 条件，因此“拒绝所有负版本”属于新的校验策略，不能称为原判断

决定性原字节：`0x452395: 85 c0` 是 `test eax,eax`；`0x452397: 75 28` 是 `jne 0x4523c1`。这里并非 `jg`。

INI getter 的目标也可直接解析：`_ZTV8KIniFile=0x1c265c0`，对象 vptr 为其 `+0x10`；vptr `+0x50` 的槽位 `0x1c26620` 存放 `0xf57e12`。该函数在 `0xf57e3e` 使用32字节缓冲读取值，找到键则 `0xf57e5f` 调用 `atoi@plt` 并写输出；找不到则 `0xf57e71–0xf57e78` 写默认值。Init 不检查 getter 的布尔返回，只检查输出整数。因此缺节/键会经默认0失败；严格整串数字解析、溢出拒绝等若在新实现中加入，应标为 NEW，不能声称完全复现 `atoi`。

### 可选 version.ini 分支

- `0x4523e0–0x4523e5` 打开字面量 `version.ini`，参数仍为 `(path,0,0)`
- 文件有效时，`0x452422–0x45243e` 读取 `[Version] Upper`，默认值是地址 `0x1f5b9f8` 的必需 GS 版本，再于 `0x45244f` 调用 `0x45b7f6`
- 文件无效时，`0x45247e–0x452490` 直接用必需 GS 版本调用同一 setter，然后记录日志继续
- `0x45b801–0x45b81b` 使用 signed `jle`，最终写服务器 `+0x0c = max(传入Upper, 必需GS版本)`。本路径没有“Upper为0则Init失败”的分支

最小 bootstrap 可以明确只完成必需 GS 版本读取，将相对 `version.ini` 的 cwd/虚拟路径解析标为未实现。此时版本门通过不等于完整 Init 完成，`ServerReady=false` 是必要边界。

## 2. server_package.ini 原始包表

`0x45224a–0x452259` 实际调用：

`0xf5590e("\\server_package.ini", "Package", 1)`

其中 mode=1 的指令是 `0x45224a: ba 01 00 00 00`。包装器 `0xf5590e` 验证路径/节非空，再将参数交给 `g_EnginePackList` 的 `0xf5e8e8`。GOT `0x1e8c098` 通过 ELF 重定位对应全局对象 `g_EnginePackList=0x48fe220`。

### 0..31 不是任意32个包名，也不是跳洞枚举

1. loader `0xf5e8e8` 先调用 `0xf5e772` 清理旧包列表；内部初始化失败返回0。包表 INI 以 `0xf56b28(path,1,0)` 打开，失败在 `0xf5e984–0xf5e9a4` 打印错误并返回0
2. `0xf5e9b5–0xf5e9e4` 先读取 `[Package] Path`，默认空字符串，capacity为64字节
3. `0xf5ea6e` 将配置键计数置0；`0xf5ea7a–0xf5ea90` 用格式串 `%d` 生成键名
4. `0xf5eaa1–0xf5eacd` 读取相同节中的数字键，默认空字符串，capacity也为64字节。原指令 `0xf5eaba: 41 b9 40 00 00 00` 明确是64，不是128
5. getter返回false时，`0xf5ead6` 跳出整个枚举；getter成功但内容首字节为0时，`0xf5eae2` 同样跳出。缺键/空值是终止标志，后面的数字键不再尝试
6. 每个非空包名拼到前缀后；mode=1在 `0xf5ec69` 调用包打开/校验函数 `0xf81db4`。成功才增加 `packList+0x100` 的已挂载数；失败析构/释放该对象，但仍执行下一数字键
7. `0xf5ecc6` 配置键计数加1；`0xf5ecca: 83 7d dc 1f` 与 `0xf5ecce: 0f 9e c0` 表明有符号 `index<=31` 时继续。因此最多访问键 `0` 到 `31`，永不访问 `32`

数字键顺序与成功包槽位不同：失败的包不占成功槽位，后续成功包压紧存储。可定位的按资源ID查找 `0xf5e7de` 从成功槽0向上遍历，首个匹配即返回；路径查找 `0xf5e850` 计算ID后调用该例程。这支持该查找路径按前面的成功包优先，不支持将包表自动倒序。

### 字符串容量与 Path 拼接异常

INI string getter为vptr `+0x48`，槽位 `0x1c26618 -> 0xf57d70`，实际查找 `0xf57c12` 在 `0xf57d51` 使用 `strncpy`，并于 `0xf57d65` 强制写 `buffer[capacity-1]=0`。Path及数字包名均最多保留63字节加NUL；若新实现拒绝超长而非截断，应明确说明。

- Path getter成功：直接复制返回字符串（`0xf5e9ef–0xf5ea00`），即使它为空也没有额外 fallback 判断
- Path getter失败：`0xf5ea11 -> 0xf55f61` 复制base目录。此前本 Init 的 `0x45223b -> 0xf55eb6(NULL,1)` 通过 `getcwd` 初始化该base，因此这是依赖运行环境的分支，不是硬编码某个项目目录
- 之后 `0xf5ea20` 取长度，`0xf5ea30` 读取最后字节，若不是反斜线就追加 `/`。若是反斜线，`0xf5ea44–0xf5ea4e` 又将同一字节与正斜线比较，只有同时满足两个不同字符才会跳过追加。这在正常非空字符串上不可能成立
- 因而已结束于 `/` 的 Path 仍形成 `//`，结束于反斜线的 Path 形成反斜线后接 `/`。未结束于分隔符的 Path也追加 `/`
- 若 getter报告成功且返回空串，会先读取路径局部缓冲之前的一个字节（length-1），然后仍走追加 `/` 的路径。这是明确的原始越界读取风险，不能把安全规范化join或空Path回退伪称为原实现

这里说明的是 getter返回值及其后的控制流；没有声称所有可能的INI文本编码/空值写法都必然被解析成相同记录。新实现对空Path拒绝、规范化或fallback的选择应标为 NEW。

## 3. mount失败与完整Init的关系

正常返回路径可明确区分：

| 情况 | 包表loader返回 | KSwordOnLineSever.Init此处 |
|---|---:|---|
| 内部包支持初始化失败 | 0 | 不检查返回值，继续 |
| 包表INI打不开/解析失败 | 0 | 不检查返回值，继续 |
| INI成功，但第一键缺失/为空 | 1，挂载数可为0 | 继续 |
| 某个包打开/校验失败 | 继续下一键；枚举结束返回1 | 继续 |
| 所有声明包均mount失败 | 枚举结束仍返回1 | 继续 |

关键证据：所有枚举退出路径汇到 `0xf5ecdf: bb 01 00 00 00`（EBX=1），最后 `0xf5ed11` 返回它；没有用已挂载数决定成功。Init在 `0x452259` 的调用后立即执行 `0x45225e: bf 00 00 00 00` 和另一个调用，没有 `test/cmp EAX` 或按mount结果早退。

结论是“包表/mount的正常失败返回不会直接使Init失败”，不是“包失败后完整Init仍必定成功”。后续必需版本及其他资源仍可能因不可达而失败；异常、分配失败或进程故障也不属于上述正常返回路径保证。成功读出一个版本同样不证明连接、全部核心资源、外部服务握手或完整GS就绪。

## 4. 原始字符串位置与字节

以下都在第一个 PT_LOAD 中；文件偏移=VA−`0x400000`，末尾NUL计入所列hex：

| 字面量 | VA | 文件偏移 | 原始字节hex |
|---|---:|---:|---|
| `\settings\gs_version.ini` | `0x1356bf3` | `0xf56bf3` | `5c 73 65 74 74 69 6e 67 73 5c 67 73 5f 76 65 72 73 69 6f 6e 2e 69 6e 69 00` |
| `version` | `0x1356c72` | `0xf56c72` | `76 65 72 73 69 6f 6e 00` |
| `GameSvrVerion` | `0x1356c64` | `0xf56c64` | `47 61 6d 65 53 76 72 56 65 72 69 6f 6e 00` |
| `version.ini` | `0x1356ce5` | `0xf56ce5` | `76 65 72 73 69 6f 6e 2e 69 6e 69 00` |
| `Version` | `0x1356cf7` | `0xf56cf7` | `56 65 72 73 69 6f 6e 00` |
| `Upper` | `0x1356cf1` | `0xf56cf1` | `55 70 70 65 72 00` |
| `\server_package.ini` | `0x1356b8c` | `0xf56b8c` | `5c 73 65 72 76 65 72 5f 70 61 63 6b 61 67 65 2e 69 6e 69 00` |
| `Package` | `0x1356b84` | `0xf56b84` | `50 61 63 6b 61 67 65 00` |
| `Path` | `0x157bff4` | `0x117bff4` | `50 61 74 68 00` |
| `%d` | `0x157bff9` | `0x117bff9` | `25 64 00` |
| 空默认字符串 | `0x157bff3` | `0x117bff3` | `00` |

可复核的最小静态命令：

```sh
sha256sum analysis-inputs/SO2GameSvrD.decoder-verified.elf
objdump -d --start-address=0x45220e --stop-address=0x4524b1 analysis-inputs/SO2GameSvrD.decoder-verified.elf
objdump -d --start-address=0xf5e8e8 --stop-address=0xf5ed21 analysis-inputs/SO2GameSvrD.decoder-verified.elf
objdump -d --start-address=0xf57c12 --stop-address=0xf57e86 analysis-inputs/SO2GameSvrD.decoder-verified.elf
objdump -s --start-address=0x1356b82 --stop-address=0x1356d79 analysis-inputs/SO2GameSvrD.decoder-verified.elf
```

这些是静态局部证据，不是运行时启动测试、完整INI兼容性证明或完整GS启动实现。
