# Slot4 candidate 只读实现复核

## 最终结论：PASS

原source oracle于2026-10-13 18:01 UTC在本审查者尚未读取任何slot4 production源码时冻结，manifest SHA256为 `8f1bc0256c6a9c777b3fd55915e87f21118e2b444615f547dad97a59c8817504`。随后才开始读取candidate。

完整caller、raw read-port适配、storage、测试录制器及真实reset组合的只读代码复核未发现实质语义错误。独立重算并匹配全部545次actual的读取事件SHA、完整checker SHA、count和consumed，以及8个actual reset完整状态SHA。20个NEW保护用例和9355次断言已由实施方实际运行通过；审查者没有另起SDK或执行candidate。

最终只读复算确认：25个已编译语义变体全部被测试拒绝（含另外补跑的2个真双向交换），4个缺fixture和4个空fixture全部fail-closed。恢复后的production、CacheReset与原overlay/既有依赖身份一致；最终重跑仍为545 caller +20 NEW保护 /9355 assertions PASS。15个复用source/staged文件逐字节身份不变。尚待实施方完成交付总manifest，这不是未解决语义错误。

## 核心源码核对

- 无正常null NPC分支；ArgumentNullException明确属于NEW保护。shape/count/alias检查也单独标为NEW域，不冒充原异常指针行为。
- 九个字段全部先读取signed16 cache并扩展为raw32，再读来源；第一组相等跳过第二组。错缓存snapshot、无符号比较、值重读后再判等等都没有出现在正确源码中。
- 第6项保留两次9e→9d读序；显式shift临时值先于第二个getter，`unchecked uint` SHL8+ADD准确回绕；无mask/OR。
- flag外/内两次独立读取；inner非0之后先index→global→pool pointer，再处理负index；signed count边界、index0及null entry合法；owner结果不控制九项。
- 使用原封未动scalar helper5329b2；count5没有caller提前返回，helper失败前已经完成重读，成功前缀保留；末项忽略helper返回而结束；API void。
- 模块仅引用现有scalar/pair基础模块，不引用Host、transport、reset或scheduler。Test项目单独引用真实CacheReset，执行外层边界组合。

## 测试真实性核对

`State`由每例输入构建初态，后续snapshot始终由actual cache、actual5个pair和actual count叠加原checker immutable区域重建。源码回调中的state mutation写回actual原数组，不会通过换数组绕过production Span。

读取事件仅由真正被production调用的接口记录，包括发生mutation前的完整状态；测试不伪造“cache-read/helper append”等内部回调。实际事件与oracle完整JSON在进程内逐字段比较，持久化结果只保留紧凑摘要。审查脚本从独立oracle以相同JSON字段顺序重新计算expected事件SHA，与所有actual摘要逐例匹配，并单独核对完整checker SHA、count、consumed。

双调用及三调用没有装载第二次expected initial bytes：实际首轮结果只经过显式count-only drain后继续。reset组合也先从actual存储重建完整checker，再调用真实existing reset，再把actual reset结果绑定回存储；中间状态及第二次初态的oracle只用于断言。partial保留+104、slot/count/pending的四例，以及full真实写集合四例均在实际状态链上验证。

这说明测试观察到NEW边界端口和存储行为，不证明原NPC身份已映射、原GS已运行、Host lifecycle/NEW32/36/scheduler/network已接通。

## 负变体命名修正

审查发现脚本中的“swap-composite-read-order”最初只把9e替为9d，实际为重复9d；“sorted-tail-order”也仅单侧替换。它们能验证错误索引，但不能宣传为真正交换。实施方保留原日志，并已另外补跑真正双向交换：true-composite-read-order-swap与true-tail-read-order-swap均成功编译且被测试拒绝。最终25个语义变体包含原23项与补充2项，不能将旧单侧日志单独描述为真正交换。正确production源码不受此问题影响。

## 可复算交付

- `verify_actual_results.py`：只读验证preproduction oracle及candidate拷贝身份、545次actual摘要及reset边界；不占SDK。
- `VERIFICATION_RESULT.json`：当前exact input hashes及已核对结果。最终negative_test_summary记录25语义变体、2个真交换、4缺文件、4空文件，以及恢复和15个复用文件身份。
- `--require-complete`：负变体和恢复代码身份尚未完成时明确失败，不能把中间结果当最终完成。

## 最终固定身份

- production caller SHA256：a353b983a083b8b56215bb8b0fe658968c40be4ec6d195f253786b8bda37cace
- Program.cs SHA256：7047fd1a4acbb7813761ea71bd1df7d20753b8c3e7bff627bd6d58fc255b3034
- FrozenInputs.cs SHA256：2a2ad65e647d392b330332423f909ec7a30c28b5afcba247ed26e81a88615dcb
- 恢复后actual结果SHA256：25b2457331a3ec2e931e271e79a5aeef760e58165c4caf34dd743c29cddcaebb

最终审查者没有执行SDK、candidate或原GS，也没有改production、上传或接Host。源oracle冻结后未被修改。以上结论仅适用于这些已核验身份的隔离caller/adapter/reset边界。

移入交付目录后复算时，请显式提供路径：python3 verify_actual_results.py --candidate <候选根> --oracle <候选canonical source/oracle> --require-complete。默认路径仅匹配原研究工作区；`--oracle`不会放松固定PIN验证。
