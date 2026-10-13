# 原 GS slot1 caller 0x52fc68：完整隔离恢复

## 状态

完整七项 caller 已实现并通过本地独立源 oracle、数值 golden、NEW 异常边界及旧 helper 回归。仅新增隔离模块与测试、证据；尚未接真实 NPC/player owner、Host、slot scheduler 或网络。没有执行、仿真原 GS，没有上传 Git 或 Library。

- 生产入口：`Recovered_Slot1AttributeCaller.Recovered_Run(...)`，返回 `void`。
- 原始范围：`[0x52fc68,0x52ff94)`，812 B；连同两个 helper、属性 getter、flag 与 owner/pool resolver 共 7 段、2308 B。
- 原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 新 caller 测试：261 cases / 229,698 assertions，checked Release，0 warning / 0 error。
- 复用 ScalarPair 回归：11 groups / 14,079,507 helper calls / 50,094,729 assertions。
- 复用 AttributePackets 回归：14 groups / 1,179,894 assertions。
- 9 个成功编译的语义突变均被测试拒绝；3 个缺失 fixture 与 1 个空 source fixture 负测被拒绝；另4个静态桥/短路/平台/返回契约突变被拒绝；还原后再次完整通过。

## 生产接口与接线边界

生产输入是原 helper 已支持的分离存储：164 B cache window `[+0xa8,+0x14c)`、五个 `Recovered_RawAttributePair` 槽、`ref int count`（正常域 0..5），加可空 NPC 与 player-pool 原始读取端口。

NPC 端口提供 flags `+0x138`、signed owner index `+0x13c`、QWORD `+0x1800`、原始 attr DWORD；pool 端口提供 signed count 与 indexed entry；owner 端口提供 DWORD `+0x87180`。这些接口是未接线外部边界，测试返回值不是生产身份或假映射。

本模块没有生产 448 B checker mapper。测试专用 adapter 仅把实际分离存储覆回初始 448 B 哨兵模板，用于比较全部字节；没有从 expected 状态重建实际结果。若以后与 CheckerDrain 组合，需要另外证明 count/缓存/pair 所有权及真实 owner/NPC 身份。当前结果不代表那条集成链已经恢复。

## 忠实保留的正常域语义

1. null NPC 先于所有参数/存储检查返回，不读任何端口、不动 checker。
2. 外层 flag 与 owner resolver 内层 flag 是两次实际读取；先读取 signed index，负 index 不读 pool count；`0 <= index < signed count` 才读 entry，允许 index 0 与 null entry。解析结果在七项前保存，第四项两次读同一个 owner。
3. 顺序为 raw64、HP attr2、mana attr15、owner DWORD、attr4/attr3 组合、attr23 WORD、attr68 WORD。owner 缺省仅跳过第四项，不跳整个 caller。
4. 除组合项外，先读 cache，再读来源作判异；判异后重新读来源，第二值交给 helper，不能再比较后取消追加。组合先各读 attr4、attr3 一次，再按 signed BYTE 高项→低项短路比较。
5. 组合折算是 `truncTowardZero(sign32(wrap32(raw + 11999)) / 12000)`；加法必须先 32 位回绕。pack 是 `(q4 << 8) + q3`，不是 OR。负低项借位和 signed BYTE cache 重复判异均保留。
6. type40/41 的 signed WORD cache 与 full DWORD 比较，不先截来源。稳定 `0x00008000`/`0x0000ffff` 可一直重复，`0xffff8000`/`0xffffffff` 可判同。
7. 满容量不预判：仍按源顺序读取、判异、二次读，再由 helper 拒绝。前三pair仅 count0/1 成功，双pair仅 count0/1/2 成功，单pair仅 count0..4 成功。失败保留已成功前缀，下一访从第一项重来，不修饥饿。
8. 不进位 slot、不清 count、不发包、不返回 bool；最后一项 helper 无论 0/1 都正常结束。

## 原 helper 原样复用与写入顺序

`REUSE_IDENTITY.json` 固定六份已发布生产输入（两项目与四份 C# 文件）的 SHA256；verification-tree 副本完全一致，新 overlay 不包含旧核副本或修改。

- scalar/doublepair：直接调用 `Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6`。双pair仍为高pair→count→cache32→低pair→count；单pair仍为 cache→pair→count；splitBYTE高字节先于低字节。
- raw64：`MemoryMarshal.Cast<byte, ulong>(cacheAtA8[..8])` 取得实际缓存的 ref，再直接传给原 `Recovered_ThreePairAttributeHelper.Recovered_Append(0x0f, ...)`。没有本地 cache copy-back，没有替换成旧 selector0f 的 raw32 双pair。原核仍 cache64→pair0a→count→pair0e→count→pair0f→count。
- raw64 缓存保留全部 64 位，wire pair 仅低48位；owner DWORD 缓存全32位、pair低16位。

直接 ref 桥的运行域要求 little-endian .NET，并要求该运行时支持此视图的内存访问。当前 SDK8.0.425 的 Linux x64 已测试包含偏移1的非对齐8字节视图；cache 长度检查确保切片至少8字节。没有宣称未经验证的平台、原生指针、机器 WORD-store 粒度或并发原子性。内部写入顺序由未改旧核源码身份和实际 ref 桥的静态检查保证；动态测试检查后续实际读取回调与最终状态所能观察的效果。

## 验证方法与证据

独立 worker 在读新生产代码前，仅从原 asm/契约冻结 `source_scenarios.json`，SHA256 `c0501047f80db41ccc38fd8ca659814b637a7578f108ded0afbf92ff8fc5478f`。185 场景包含 177 正常域来源注入与 8 个单列 alias-order 探针，1596 个真实端口读取期待。`oracle_model.py` 保持原字节 SHA256 `a81fe23525d4af57b935e40a852af47da4e5cc36cd75b10f82e945dc6498d5ab`。

runner 捕获实际端口、索引、次数、返回 raw 值及当时实际 cache/pairs/count；与冻结期待逐项核对。最终448 B逐字、SHA256、cache/count/全部五个物理pair全部比对。oracle 的 `source_internal_trace` 只作源码证据，未复制到 actual，也未冒充动态观察到 helper 内部所有写入。

另执行21折算、10组合、7 WORD数值golden及真实第二次访问；200,000个确定性 full32 样本以独立 signed-multiply/shift式交叉检查；测试反复 raw64 更新导致后方 HP 饥饿不会被新增游标“修复”；使用 owner A/B 身份替换探针检查已解析 owner 被保留。

正式记录在 `verification/`。`actual-slot1-results.json` 中 byte[] 的 `Before`/`AfterMutation` 使用标准 JSON base64；每项最终448 B另保留 hex 与 SHA256。源静态重核为 7 段 / 2308 B / 84 指令锚点 / 19 直接call / 51 helper跳表项 / 38 golden / 134,937复发条件数学格点。

## NEW 边界，明确不等同原 GS

`NEW_BOUNDARIES.json` 强制执行21项：长度/count/三种别名保护、null NPC先退、null pool到达条件、getter及pool异常、成功前缀保留和非对齐ref视图。NEW 参数检查发生在有效非null NPC路径的来源读取前；无效输入抛托管异常，不对应原C++返回码。

来源回调异常原样向上传递，保留此前真实成功写入，不加事务回滚。重入、并发及回调修改生产存储不在支持正常域；别名/owner替换探针只是测试注入，用来区分可观察的读取先后，不是生产并发能力。大端平台有明确保护，但当前执行器未动态覆盖该分支。

## 本地复核

仅现有 SDK8.0.425、本地 BCL、空 NuGet sources、package count0；所有6个 assets 已审计。使用 `.sdk-owner.lock` 且开始前确认没有 dotnet 进程；无下载/安装、无大 Host 构建。

在同时提供旧依赖的树上运行 `verify_candidate.py --tree <tree>` 可检查完整依赖身份、直接ref桥、关键语义和冻结fixture。源证据重核运行 `evidence/verify_static.py --elf <matching ELF> --input-root <source workspace>`；oracle重核使用 `evidence/oracle/verify_oracle_relocated.py`，再带 `--fixtures <source_scenarios.json>`。这些脚本只读取原ELF字节，不执行它。重定位版验证器只增加路径参数，原验证器副本也一并保留。
