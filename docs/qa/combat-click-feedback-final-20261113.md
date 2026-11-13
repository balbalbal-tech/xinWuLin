# NEW 点击普攻本地收尾提示

基线 f247e84a。3 个生产文件：Header 的 managed 写入身份、被动 Tick 失效提示，以及主动输入/Move 的本地取消提示。默认生命周期 Cancel 仍静默；不会声称撤回已经发出的服务器攻击或步行。

| 证据层 | 已实际完成 | 边界 |
|---|---|---|
| 历史 passive component | 22 断言 + 修改前源码预期缺口 1；四阶段均 0 | 历史完整 ClickAttack，不是最终文件重跑 22。六个完整方法与最终逐字相同 |
| explicit component | 修改前源码预期缺口 2 + candidate 15；四阶段均 0 | 完整当前 ClickAttack 与真实输入/移动方法，外围为 doubles；非原生输入分发 |
| 最终已知 Client 源编译 | 新窗口 csc 0，38.179 秒；12 info、0 warning/error；2480 generated | 1530 已知 Client 源 + GlobalUsings、固定依赖；不是完整资源构建或 native 运行 |

真实输入顺序先 _Input 退休旧意图，再 _UnhandledInput 处理地面移动。旧实现会丢失显示 ownership，inactive Tick 不再收尾。新 wrapper 在退休前捕获归属；只改仍属于该动作的标题。较新同文写入、新 label/generation/intent 及 setter 重入受控检查均覆盖。输入被 source HUD 消费时保留原有例外。

历史失败保留：四项目初次尝试 Client OOM，三依赖编译成功；后续 Client 独立成功不是整窗四阶段成功。窄 generator 首次输出目录 CS0016 失败也未改写成通过。

完整日志、身份、逐字关联及只读校验在 tests/ConfiguredClickAttackFeedback.Checks。大源码图、SDK、PE/PDB 本体不在本包，仅保留实际身份。编译日志仅去除宿主源码根前缀，原字节数/hash 与投影 hash 分列。当前包不声明发布完成。Map25 已发布 guard 保留，未合入 NPC rejection/MapLoader/Stop。
