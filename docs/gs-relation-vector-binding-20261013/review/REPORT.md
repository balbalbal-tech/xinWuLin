# 持久 relation vector / 448 B checker 独立复核

结论：**PASS，限隔离正常逻辑域与已测三核组合。** source-first oracle、最终实际输出、原 API 回归、真实 sender 快照、语义 mutants 和真实 fixture 损坏证据均已独立复核。本审阅者没有执行 SDK、原 GS 或仿真，也没有改 production、旧候选、Host/NEW、Git 或 Library。

## 1. 独立 oracle 与来源

先读 composition 第6节、原 slot7 契约/反汇编和已证 reset 源，再独立写 Python 逻辑模型；未导入旧 Python 模型或新 production。`ORACLE_FREEZE.json` 记录先于新 production 阅读的冻结文件。原 219 scenario 被作为输入重新绑定到完整448 B与canonical132 B arena，独立求出的401轮逻辑 trace、packets、cache与override余项，与旧冻结 source oracle一致。另15例覆盖持久缓存、full/partial reset、inactive capacity、active-prefix恢复、跨epoch owner/link/record变更、两个checker共享record/override、负结果后续跳过、超过五条关系、名字NUL后非零存储和高位token。

原 slot7 静态验证31段/3833 B通过；reset的16段/2445 B对原ELF逐字节重核通过。ELF SHA256为 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。没有执行/仿真原二进制。

## 2. 实现与最终实际输出

- 234 cases、458 operations、242个实际13 B sender调用，逐字段与冻结expected完全一致。
- 每一步核对所有checker完整448 B、整个capacity arena（包括inactive bytes）、真实route读取、实际sender收到的完整packet、sender调用时已提交的canonical cache prefix和共享override余项。
- arena仅创建时拷贝一次；之后每次EntryAt借用同一byte[]切片。没有每轮重建List/copycache、延迟回写或清除唯一backing。
- begin/capacity恒定，finish直接读+158。full reset直接调用旧raw核，finish=begin后自然为空，旧entry/cache全部保留；partial保持全部relation header与arena。重新激活后保留cache，正常相同值不补发。
- +1a0 owner直接按需读取，link通过真实共享owner对象取值。发送前重新取sender，再读owner/token及link。lookup/evaluator/hash复用既有真实核；同record identity、exact bytes名称、signed pair key/expiry、expiry erase和负cache行为均保留。
- 旧List API的219 cases/401 calls、1280 hash向量、121 pair-key向量实际结果与其独立source oracle一致；另12 probes、7 guards、3005断言通过。
- 新binding另30 probes、1451断言通过，覆盖canonical slice identity、显式共享arena、独立checker extent、外侧非零guard、正常sender返回0/1/-1/33、malformed保护及gate优先序。

## 3. 真实0x88早于外层drain

另冻结 `composition_expected.json`，没有从新组合harness生成预期。实际harness调用旧 `Recovered_CheckerDrain`，slot执行边界直接调用真实新bound caller，34边界调用旧真实encoder。实际0x88 sender看到slot7/count5及已提交arena；34构包看到slot8/count5；完成后只有slot7→8和count5→0，stale20 B pending保留。两包完整字节及所有448 B/arena快照精确匹配。

外层NPC resolver与最终网络边界仍是明确测试adapter。这证明这三个既有核的同步组合，不宣称raw outer adapters、十槽dispatcher或网络集成已完成。

## 4. mutants与fixture故障

12个mutant均确认成功编译后因目标语义故障被拒绝，未把编译错当作kill：

- capacity代替finish：full reset后错误访问inactive entries
- 复制entry：实际sender时canonical cache仍为0
- 绕过负cache：错误进入lookup/evaluate
- 复用gate sender/link：真实route读取少一次，不能靠observer事件蒙混
- 复用gate owner：明确NEW时序stress看到旧identity
- 复制owner registry：epoch间link333错误仍为111
- stride128：下一次真实EntryAt因错位token拒绝
- 发送后才写cache：packet/sender快照含stale cache
- 每call固定finish：明确NEW时序stress漏第二entry
- 深拷贝relation state：实际共享override表仍保留已过期项
- 跨epoch缓存owner：raw reset换owner后仍发向旧link9而非987

逐个纯文本重建mutant源码并验证其SHA256与驱动记录相同；独立读取各自两个成功CSC编译日志及实际异常/expected-vs-actual差异。每mutant二进制hash由驱动记录，最终恢复后二进制另行独立重算。

9个缺失/空/截断fixture测试使用真正的byte-copy，runner环境变量指向该目录，健康copy对照先通过。日志指向真正打开的目标文件/identity检查，恢复后每个文件hash与冻结原件相同。不是修改未被读取的source侧symlink。最后完整binding+旧API重编译复测仍PASS。

## 5. 最终身份与复现

`FINAL_IDENTITIES_AND_COMPOSITION_REVIEW.json` 独立重算181个编译器、ref、源码、response及assembly文件身份；压缩actual解压与原始actual逐字节一致。三个最终assembly的源文件与实际源码匹配。主模块SHA256：30be6fe48acb63825c3d8c06a0708249316670c6da4cb416adf9882c0df2d449。

实际构建方法是本地Roslyn CSC + 显式已安装net8 reference pack，checked/nullable/warnings-as-errors。没有restore/MSBuild/NuGet。**标准csproj build尚未执行，不能称其已验证。** 新模块把旧slot7/reset源码类型编入自己的assembly；后续组合必须明确唯一类型owner，不能同时引用本模块与旧定义assembly并声称二进制类型身份不变。

本目录只读复核脚本：`verify_actual.py`、`verify_final_identities.py`、`review_negative_evidence.py`。最终证据：`ACTUAL_FINAL_REVIEW.json`、`FINAL_IDENTITIES_AND_COMPOSITION_REVIEW.json`、`NEGATIVE_EVIDENCE_REVIEW.json`。

## 6. 不扩大结论

Opaque token、132 B映射、非零generation与header验证是NEW托管representation/保护，不是真实地址或原native分配器。CheckerGeneration与Arena.Generation是独立创建者标签，不是自动发现backing被复用的epoch registry。full reset不销毁allocation，partial不清relation。

正常等价范围是有效、稳定、串行逻辑状态及正常外部返回；不保证原CPU load条数、JIT指令、std::map节点拓扑、跨线程可见性、并发/重入或C++异常ABI。两个callback改状态的时序probe与managed sender-throw仅描述NEW实现的诊断行为，明确不扩展正常域。

真实record/override生产者、clock单位、订阅生命周期、名字编码、Host/客户端identity、sender安装/网络送达和完整十槽组合仍未由本轮闭合。
