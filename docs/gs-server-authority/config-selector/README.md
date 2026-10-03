# KTabFile selector: static plain / unsupported-transform classification

## 结论先行

原 GS `settings/xx_config.ini` 在 pin `5988037fa7f800370581c30c23d3b12a37655a9c` 的 loose 文件和 `settings_s.pak` 内成员**逐字节相同**：1717 bytes，Git blob `1b732fe27f3febfd19621116fbdcd190c7f61bcd`，SHA256 `56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5`。

第 3 行 `[Main] / Switch=0`。第 44 行 `[FilePath_X] / Count=38`，其中第 6 行 `X_1=\settings\npcs.txt`。在已证明的普通冷启动状态及这份固定配置下，原只读 KTabFile selector 选 **plain parser**，即使命中 38 条名单之一也不启用前置转换。配置和状态不同则必须重新按原选择规则判定，不能从 `.txt` 后缀推断。

本阶段只恢复布尔、原始路径比较、初始化/失败行为与转换调用边界。没有实现解密；没有提取、保存或打印任何密钥、密码、票据、servercfg 部署连接值；没有运行 GS / Lua / 原库；没有依赖 worlddb；没有修改已冻结的 C# reader 或 target。

## 一页证据链

原 ELF 身份沿用 [配置字节审计](../config-loading/CONTRACT.md)：26,589,960 bytes，SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。机器码短见证、rel32、原符号重定位见 `evidence/elf-witness.json`；只保留允许的字段投影，不保存整个配置正文或注释，见 `evidence/selector-source.json`。

| 入口/字段 | 原证据 | 可确认行为 |
|---|---|---|
| initializer 语义入口 | `0xf75e4a`，`0xf75ea6 -> 0xf56b28` | 用普通 KIniFile 打开 `\settings\xx_config.ini`，open 参数均 0 |
| `[Main]/Switch` | `0xf75ee9` vtable `+0x50`；call `0xf75f0d` | caller default 0；字段存在才写 mode；只有数值 1 为 true，其他为 false |
| `[FilePath_X]/Count` | `0xf75f45` vtable `+0x50`；call `0xf75f69` | default 0；缺失则 0；循环从 1 到 Count，带端点 |
| `X_i` 路径项 | `0xf75f99` format `%s%d` / prefix `X_`；`0xf75fdc` vtable `+0x48` | 空 default，输出容量 256，最多 255 个数据 bytes |
| 路径项处理 | `0xf75fde–0xf75ff7`；`0xf7605b` | 缺项和空项跳过，继续后续索引；非空追加 vector；不规范化 |
| 成功初始化 | `0xf7609c–0xf760a3` | 即使 Count 为 0、无有效路径或 Switch 缺失，也置 inited=true，只要配置 open 成功且流程结束 |
| lazy object 入口 | `0xf760e6` | 已初始化直接返回实例；否则尝试初始化；仍失败返回 null |
| selector 语义入口 | `0xf76124` | 空 path 指针直接 false；未初始化则尝试 init；mode=false 直接 false |
| 路径比较 | `0xf761af -> strcmp` | 按传入路径原 bytes 与每个 vector 字符串精确相等；匹配则 true，找不到 false |
| 只读表工厂 | `0xf5a13b -> 0xf760e6`；`0xf5a159 -> 0xf76124` | selector true 把 flag=1 传 `0xf5a394`，否则 flag=0 |
| stream 的第二次检查 | `0xf5a604 -> 0xf760e6`；`0xf5a60d–0xf5a61f` | 只有实例非空且先前 flag 非 0 才进入前置转换分支 |
| 转换边界 | 仅 `0xf5a678 -> 0xf73a70` 调用指令 | 后续实现及参数材料刻意排除，本阶段结果标为 unsupported-transform |

`KAes`、`KAes::m_bInited`、`KAes::m_bDecodeMode`、`KAes::m_vDecodePathVec` 与析构函数名有真实动态符号。其他 initializer / selector / lazy object 等都是语义别名，不伪称原方法名。

## 默认状态与正常启动

- `m_bInited=0x4904160`、`m_bDecodeMode=0x4904162`、vector 位于 `0x4904170`；这些地址在 ELF 的零填充 BSS 范围内
- 原文件 GOT 对应槽是 **0**，不是预先写入的变量地址；本报告核对 `R_X86_64_GLOB_DAT` 重定位及真实 dynsym。不可把 GOT 文件零值误认为符号不存在
- `.ctors` 槽 `0x1c1d1a8` 指向 `0xf762dc`，继而调用 `0xf7622e`。对象构造 `0xf76206` 将 inited 置 false；vector 构造链 `0xa80326 -> 0xa80ab2 -> 0xa81e54` 明确把三个指针置 0
- mode 在零填充初始状态为 false。本轮识别到的该变量 GOT 写入只有 Switch 的 true/false 分支；不声称已证明任意外部/动态写入绝不可能
- 在本轮识别的直接调用中，lazy initializer 来自只读表工厂和 stream loader。它不是每次启动必先执行的独立配置总入口；只有一个实际表被打开并进入这条只读路径后才会触发。尚未列出整个启动流程中第一个具体表的调用顺序，这不影响固定配置 `Switch=0` 的分类
- 正常启动文件 open 为 loose-first、再 PAK，见前阶段已证 `0x452263 -> 0xf558fc(0)`。当前固定 loose 与包内配置同 blob，所以二者选择结果一致；有更新包/用户改动时不能沿用该结论

## 缺项、缺文件与状态边界

| 情况 | 已证明的原行为 |
|---|---|
| 请求的表本身 open 失败 | 工厂返回失败，尚未尝试 selector init |
| xx_config.ini 在可用后端均 open 失败 | init 返回 false，不置 inited；冷态 mode 仍 false；只读表继续以 flag 0 走 plain；以后调用重试 |
| 非空表完整读取且配置连续失败 | 一次工厂尝试 + 一次 stream 尝试；因此一轮可出现两次失败初始化 |
| 可打开配置缺 Switch | integer getter 写 default 0，但因 return status=0，mode 不被赋值；冷态仍 false，既有状态则保留 |
| 缺 Count / Count<=0 | 无路径循环；成功后 inited=true；若 mode=true 但 vector 为空，仍无路径匹配 |
| 中间 X_i 缺失或空 | 跳过该项，继续后面的 i，不能套用 package mount 的缺项 break 规则 |
| 已成功初始化后修改配置 | lazy 调用不会自动重新加载，原 mode/vector 保持；热更新须另证 |
| 第一次缺配置，第二次配置出现并启用 | 当前表已经固定 flag=0，因此仍 plain；下一表才可能选 transform |
| 空表 | stream 取长度为 0 后提前成功，第二次 lazy init 和转换都不执行；此前 selector 可能已选 true，故须区分“选中”与“实际进入转换” |
| stream 短读 | 在第二次 lazy init 之前失败 |
| writable 模式 | 工厂转至 `0xf5c1b2 / 0xf5c1c8`，不在当前只读 selector 分类范围 |

INI 的大小写、hash identity、atoi defined subset、默认值和字节截断沿用前阶段。路径查询用原调用者传入的字符串指针；打开文件时的路径规范化不会自动修改 selector 比较输入。`\settings\npcs.txt`、`/settings/npcs.txt`、不同大小写、缺前导斜杠、尾随空格都可能有不同选择结果。255-byte 截断后的名单值可能与完整原输入不相等。

原 initializer 没有展示清空 vector 的步骤，而是逐项追加；手动重复调用可能保留旧 mode（缺 Switch 时）并追加重复路径。正常 cold lazy 成功后不再调用 init。本报告不授权新增“自动热重载”。

## 给自写入口的分类建议

1. 保留 selector config 的实际来源、完整 hash、冷/暖状态和查询路径 bytes。只用经过证明的原配置读取器取得字段；不要从文件后缀或名单名称猜格式
2. 已验证 cold state + 固定原配置的 Switch=0：标记 `plain-parser-selected`，然后仍需做实际明文表结构/边界检查；selector 选 plain 不保证任意内容天然有效
3. Switch=1 且路径精确命中：标记 `unsupported-transform`；当前 C# 明文 reader 必须拒绝，不能尝试把变换输入直接当明文读取
4. 已证明缺配置时，原行为为 cold plain fallback，但恢复入口应单独暴露 missing-selector-config 诊断。未知来源、未知暖状态或不安全/畸形 INI 不得悄悄伪装成已证明的缺文件情况
5. writable/未知分支继续显式 unsupported。本小片没有给生产 reader 添加自动 selector 或解密功能

这些诊断名称和安全策略是 NEW 设计建议，不伪称原日志/返回 enum。

## 验证与文件范围

从合入后 repo 根执行：

```sh
python -B docs/gs-server-authority/config-selector/test_selector.py
python -B docs/gs-server-authority/config-selector/verify_evidence.py
python -B docs/gs-server-authority/config-selector/verify_evidence.py \
  --elf ../analysis-inputs/SO2GameSvrD.static-derived.elf \
  --settings-pak ../inputs/gs-packages/settings_s.pak \
  --pak-reader docs/gs-foundation/pak/gs_pak.py
sha256sum -c docs/gs-server-authority/config-selector/FROZEN.sha256
```

20 项自写控制流测试；279 项可携带证据检查；带原 ELF/已固定 settings 包时 417 项。静态验证仅记录允许字段与短代码见证。核验包成员时固定 PAK reader SHA256 和整包 SHA256，解码内容只存在内存，不落原配置正文；输出只为计数/通过状态。

`selector_reference.py` 是 NEW、无 I/O 的布尔控制流转写，不含 cipher、密钥字段或原代码执行；`RecoveredConfig` 接收已经证明的 INI getter 结果，不是另一个 INI parser。模型增加 Count<=10000、NUL-free bytes、类型等安全守卫，明确属于 NEW 测试边界，不冒充原 initializer 的资源限制。

白名单仅本目录 8 文件（README、reference、test、verifier、两份 evidence JSON、validation、FROZEN），不含 staging runtime 下的一次性收集脚本、原 ELF、原包或部署配置。
