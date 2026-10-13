# GS checker 上游调用机会与时钟边界复核（独立证据包）

2026-10-13。范围只读：原 ELF、既有证据/隔离实现及静态调用图；新增小型报告和核验材料。未执行 GS、未 CPU 仿真、未 SDK 编译、未改 production、未 Git/Library/Host/NEW32/36 接线。

## 结论

**“checker 有十槽”不推出100ms定时器，也不推出每玩家每全局逻辑帧必调一次。正常上游链和默认18目标门在既有 lifecycle / phase2 / property / first-world 证据中已经闭合，本轮完成源字节、全ELF直接引用及资格分支复核，不另造调度策略。**

- 0x52f74e 唯一已证直接入口是 Player update 的 0x4dc7f3；Player update 0x4dc0c2 唯一直接入口是 Region 玩家链循环 0x6cedf8。本轮全ELF扫描未发现这两函数跨函数内部入口、绝对LE32/LE64地址候选或匹配RELA间接引用。不能据此排除任意运行时算址。
- 一次 Player update 正常非重入调用内，checker site 最多执行一次。原函数内没有回到它的控制流；一轮 checker 也仅处理一个当前slot。
- 稳定、无重复、无迁移的玩家链中，一个处于有效world/活跃Region且通过Player资格门的player，才能随一次接受的core frame取得一次checker调用机会。checker自身还会因负link/NPC空而不推进。
- 正倒计时不是持续停更条件：player+0x8731c 每次到达此门时减一，**只有此次从1减至0**才写link=-1并跳过checker；原值>1仍继续。
- 原玩家调度没有NPC tick的“本逻辑帧已经执行”去重。动态迁移下，不能宣称每个player每个globalFrame至多一次。本报告保存一条明确的Region投射物重定位链作为条件式反例；它不等于已观测到该玩法频率。
- 已有 Lifecycle 使用 NEW snapshot/membership recheck，并明示动态Region拓扑不支持；ClockReference只是显式观测值的算术参考。它们可复用各自受证范围，不能把挂上checker就称原版生命周期全量等价。

## 1. 来源与核验

原文件 `gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`，SHA256：

`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`

本目录 `DEPENDENCIES.json` 原样保留历史输入路径/文件 SHA 及机器字节 SHA；这些路径是历史来源标签，不是当前仓库必须存在的文件。`EVIDENCE_INDEX.json` 将需要的证据映射到本包 `asm/`，`COMPARISON_INDEX.json` 映射仅作对照的 managed 小源段。原 ELF、整树和整 objdump 均不随包。原 GS 仓库/commit/blob/ELF 身份及归属核验边界见 `PROVENANCE.json`；仓库 checkout 不会凭空提供历史 ELF。`GLOBAL_CALL_REFERENCES.json` 是新一次3,888,026条反汇编指令扫描，SQLite只用于函数边界交叉索引；结论来自原ELF指令与数据。`PLAYER_CFG.json` 将每条普通call视为正常返回边界，检验checker返回地址0x4dc7f8能否重新到达callsite，结果不可达，且本函数无未解析间接jump。此为静态CFG分析，不是运行/仿真原GS。

既有证据仍是来源：

- `gs-checker-tick-contract-20261013`：checker tick自身、嵌入布局和外层Player局部门。
- `gs-attribute-helper-closure-20261013/init`：完整/局部reset、所有静态checker地址形成点与写集合。
- `gs-property-dispatch-doc-candidate-20261013/overlay/docs/gs-network-property-dispatch-20261013/evidence`：完整Player update及core/world调用链。
- `gs-world-sync-phase2-20261013`、其corrections：整数门、时钟来源和rate更改。
- `gs-first-world-sync-20261013`、`gs-visibility-lifecycle-20261013`：Ready挂接、Region顺序、receiver迁移/移除。

## 2. 小调用链：每层的机会边界

全部地址为ELF VA，范围右端不含。括号中为调用site：

```
0x45318a 外层Breathe
  MsgLoop 0x4536e0 (0x4531ff)
  MainLoop 0x453868 (0x45323d)
    Core 0x67b442 (0x4538c8)
      timer 0xf6299e (0x67b464)
      gate 0x67b2e5 (0x67b471)
      接受后：global+0x1c += 1 (0x67b4d3)，只增一次
      所有world的消息pass 0x6e8744 (0x67b668)
      所有world的update pass 0x6e7f4e (0x67b698)
        每world 0x6d9762 (0x6e8306)
          每active Region 0x6ce6a4 (0x6d97fd)
            NPC主链 → NPC次链 → object → missile → player → auxiliary
            每player链节点：0x4dc0c2 (0x6cedf8)
              Player资格/工作完成后：0x52f74e(P+0x5cf0) (0x4dc7f3)
```

`GLOBAL_CALL_REFERENCES.json`列上述每个目标的所有直接call/jump和准确指令字节；对主链每层都只发现上表一个直接入口。core的gate支线0x67b2e5也只有0x67b471一个直接入口。扫描没有证明动态回调绝不重入，因此下文正常域明确排除重入。

### 时钟与单位

1. 默认写0x4b000c：`global+0x12ef08 = 18`。配置函数0x4b137a只在requested raw值与旧值不同后，将负requested压成0，写新rate，baseline+0x20=currentFrame，再停止/启动timer。不得把18当不可变常量。
2. gate0x67b2e5计算32位环绕表达式：
   `signed32((frame[+1c]-baseline[+20])*1000 - rate[+12ef08]*elapsedBits)`。
   <=0正常接受，>0进入CPU-clock fallback。非溢出的正常域可写成`(frame-baseline)*1000 <= rate*elapsedMs`。
3. elapsed在0x67b464真实来自0xf6299e/gettimeofday：`low32((now.sec-start.sec)*1000 + trunc(now.usec/1000))`。因此该门的名义单位毫秒已有源证，并非未知；**原函数不减start.tv_usec**，不是monotonic elapsed的证明。
4. 普通门拒绝后读clock()低32，unsigned差值>999999且旧clock样本非0时，经诊断正常返回才可强制接受。不能将其重新解释为一秒墙钟watchdog。
5. 接受一次只推进一帧；没有一次core调用内while追赶。落后时重复外层调用可连续接受，不保证相邻checker调用至少间隔1000/18毫秒。普通门拒绝后无world/player pass；外层idle分支0x453669请求usleep(1000)，它是1ms睡眠请求，不是55ms或100ms定时器。
6. 例如固定18、供给elapsed=0且frame==baseline，等号首次接受；随后elapsed=55仍拒绝，56才接受。只是供给值的门条件，不宣称原timer刚启动必读0。
7. Region在0x6ced9e调用time(NULL)，一次采样供该Region所有player的0x4dc0c2第二参数使用。这是另一个秒单位来源，不是checker轮换时钟。checker0x52f74e本身无时间参数。slot7关系expiry读的独立clock单位/更新者本轮仍未知，不能拿此处毫秒或time(NULL)秒替代。

在恒定18目标、每帧一次合格Player访问、无停顿/迁移/重入、正常时钟与正常slot返回的理想条件下，同slot名义重访为10个接受帧，即约10/18秒。此估计不提供任意玩家的最大等待、属性发送或收件者交付保证。

### World、Region及玩家链

- 0x6e82dd..0x6e83a7按world数组index递增，stride0xc70，上界为g_GlobalValue首DWORD；每world先前的消息pass已结束，但不是队列全局固定点。
- 0x6d9762：world+0x0c或+0x10恰为-1即跳过整个Region更新；其它值不在此处统一判负。
- 0x6d97af..0x6d982a按Region数组index递增，stride0x1f88，上界world+0x28；0x69b9ec读Region+0x1f80，**非0**即更新，负数也进入。tail仅对1..18减一；>18不减。不能把这套activation计数当tick分频。
- Player阶段没有NPC次链的100个上限和+0x1340间隔。Region+0xc8头在0x6cedb4取得，节点+0x18为player index。
- 0x6cedc6先取next并保存在局部，0x6cede9以global+0x12a9e0/0x4d4f3c解pool，随后直接传结果给0x4dc0c2，**本循环没有补null检查、去重set或Ready字段检查**。无效节点不是被源实现安全跳过的正常域。
- current正常返回后继续保存的next；不是先snapshot所有player，更不是回调后按player当前位置过滤。原节点/池有效性需作为正常域不变量保留。

## 3. Player update内的精确门

全部直接跳过checker的入口到site路径见完整`4dc0c2.asm`，不把前方每个timer任务误当成checker调度条件。早期globalFrame%18/%1080/%10800/%90等分支做其它工作后合流；没有包围checker的固定取模门。

按真实顺序：

1. 0x4dc274用P+0x178查NPC pool；空于0x4dc282跳尾部。其前已有其它业务工作，故“checker不调用”不等于“整个Player update无副作用”。
2. 0x4dc362检查`DWORD[P+0x8720c]&0x10`，非0退出。此字段由0x4d49b8读取其它mask；不凭mask猜业务状态名称。
3. 到0x4dc640：
   - 若flags含0x40000，只有`signed32(globalFrame) > signed32(P+0x87208)`且flags不含0x80000的分支触发0x4dcea8(mask0x80000,true)、0x4e7024，并可发状态通知，然后始终退出。
   - 若上述条件不满足（包括frame==deadline或已含0x80000），直接去倒计时门0x4dc7a0，**并非0x40000一律停更**。
   - 若不含0x40000，读link=P+0x2fc。恰为-1时走0x8000/0x93c3bc等离线路径，无论该子分支结果如何均在checker前退出；link!=−1则调用0x51ec10后到倒计时。
4. 0x4dc7a0读signed32 P+0x8731c：
   - <=0：保持该counter并继续；
   - >1：先减一并继续；
   - ==1：写counter=0，写P+0x2fc=-1，直接退出。
5. 0x4dc7f3调用checker(P+0x5cf0)。CFG显示从返回地址往后再也不可达此callsite。后面0x4dc813的十次loop是别的任务调用0x7e677e，不能误认成检查十slot。

上述字段会被前置业务callback改变；等价接线必须在原program point读取，不能在Player update入口一次快照所有gate。没有恢复全部这些业务callback的实现，本报告也不把它们替换成无副作用no-op。

### checker自己的再次资格检查

0x52f75f读checker+0x1a0 owner然后直接读owner+0x2fc；原入口没有owner-null guard。负link立即退出，所有checker字节保留。否则重新读owner，再读owner+0x178并重新查NPC pool，空也全状态保留。这里不能因为Player刚查过NPC就省掉第二次查找。

通过后才按slot选择一个方法，正常返回才推进slot、处理pending并清count。默认十方法表非空；slot8为空体仍算一次推进。十次这样的**合格推进**才完整绕一圈；跳过Player访问、Player退出或checker link/NPC早退均不消耗槽。既有composition/decoder已处理的内容无需重新发明。

## 4. 同一player一次“loop”能否调用多次

必须区分三个范围：

- 一次0x4dc0c2调用：正常非重入下checker为0或1次，已做完整局部CFG证明。
- 一次0x6ce6a4，well-formed且本Player阶段链稳定/唯一：一个节点访问一次，因此同player至多一次。
- 一次0x6e7f4e全world/Region pass：链可实时迁移，原Player/checker没有frame去重，所以以上“至多一次”不能直接提升至这个范围。

### 新补的条件式迁移见证

原NPC tick入口0x5aa0a4..0x5aa0d4比较`NPC+0x18e8 == global+0x1c`，相等退出，否则先写当前frame。此去重在NPC更新中；Player0x4dc0c2不调用这一入口来取得自己的调度机会，不能借NPC不重复模拟证明checker不会重复。

Region在player阶段**之前**于0x6ced7c调用投射物更新0xe236ae。新保存完整小函数说明：

- 正索引M+0x4c解析主关联NPC，并核验ID M+0x50及world index；失败走移除边界退出。
- 0xe23789查投射物模板，模板+0x20==4时存在第二关联NPC分支；在主对象状态/可选回调门通过后，M+0x5c>0于0xe238af解析第二NPC，非空且ID==M+0x60才继续。
- 0xe23acd取得更新后的投射物坐标；第二NPC非空时0xe23b00调用0x6401f0，target正是该第二NPC，notify=0、resetAction=0。
- 0x6401f0仍有目标虚方法/世界/坐标资格门；成功且newRegion!=oldRegion时0x6404e5迁移NPC链。target含player位时0x640535→0x6dd502，继而0x6dd548移旧receiver、0x6dd5bc加新receiver。

因此有以下**条件式源层控制流**：Region A的Player阶段已经访问P；同一次world pass随后访问Region B；B的投射物阶段在上述门通过且合法目标坐标属于B时，将P的关联NPC与receiver从A迁至B；B随后从当前+0xc8取链头，于是又可调用P update/checker。该调用链没有检查“本frame已经跑过checker”。旧checker slot会再推进，+0x8731c也可再减一次。

这不是runtime捕获、不是声称已有脚本必然产生这一状态，也不恢复投射物模板/关联字段全部生产者。它说明支持一般动态membership时，不能由单一player callsite和NPC frame stamp推出全局每帧至多一次。最小稳定membership契约可排除这一域，必须显式写出限制。若要全动态兼容，应继续实际绑定链节点/回调状态，而不是偷偷增加per-frame dedup。

反向迁移到已经完成Player阶段的Region，也会使一个原本尚未访问的player在本pass没有访问机会。单次snapshot、按帧统一选一次player、迁移时slot归零，均不是本链已证行为。

## 5. Ready、离线、切图与初始slot

### 分配/复用与首次slot

已闭合初始化链：0x4bbbaa的pool数组构造0x4bbc36、或临时栈对象0x64a137→KPlayer constructor0x4d9010→0x4d914c→checker constructor0x52f1e4。constructor先reset(this,NULL)，装十槽表并slot=0。**此时owner=NULL不可直接调用正常checker**。

真正owner绑定：0x4cb2f2分配/复用player的成功路径0x4cb372→0x4dacd6→0x4dafa4→full reset0x52f3a2(checker,P)。写owner=P、slot=0、pendingCount=0和已证cache初值；随后0x4cb462才写P+0x178。full reset只是规定初始状态，不在这里运行slot0。

因此第一次通过Player与checker资格门的访问处理slot0，并推进到1；在此之前即使经过多次global frame也不能据帧数跳过slot。slot0最多五pair容量限制仍适用，第一次不会强制发送18项完整实时属性。

### Ready后的membership

沿既有登录证据，Ready state转换后0x6745d6普通路径：0x6746c8加NPC链；0x67477c→0x6dd9c4→0x6d0e58加player到Region+0xc8。0x6d0e58仅接受player index1..0x707且P+0x5f64==0，使用P+0x5f48的内嵌node；成功后node+0x1c（P+0x5f64）加一，激活当前及邻区。

Ready不是0x52f74e参数或该函数的额外flag gate；它通过已证明的receiver挂接建立普通循环访问资格。没有在Ready普通函数找到checker reset/立即checker调用。网络MsgLoop先于本次MainLoop，因此不能简单规定Ready总要额外等待整一帧；真实机会取决于状态建立时点、core gate和Region遍历。

### 离线/退出

link<0使checker早退，不推进且不清pending。Player canonical link=-1且非0x40000分支更早退出；0x40000分支有其独立截止帧门，不能用一个`online bool`替代全部路径。物理移除receiver通过0x6d0ee4 unlink并减P+0x5f64；玩家释放0x4ca520在其入世界条件成立时经0x6ddb00移除receiver及activation计数，之后该节点不再被未来稳定链遍历访问。

断线时间、对象释放时间与checker停更时点不是同一事件，本轮不恢复所有网络断线字段生产者。离线/移除不等于full reset；重新pool分配绑定才在已证路径执行full reset。

### 同图/跨图迁移

0x6dd502依次remove(old)/add(new)，无checker reset。0x6406da成功跨world路径0x640e48移旧receiver、0x640e7e挂新receiver，同样没有checker reset调用；原slot/cache继续持有。跨图转服的准备早退不等同这个成功路径，不能一概宣称所有切图不经重新分配。

当前源扫描full reset仍仅两个入口：constructor0x52f211和player reset0x4dafa4。Notify subtype0x0e通过0x664f77调用的是partial reset0x52fab2，保留slot/count/pending/owner；它没有立即checker调用。Notify0的full18缓存重发0x52f964也不推进/归零slot。source范围内没有“切图/请求重同步后从slot0重新开始”的依据。

## 6. 可实现的最小正常域契约与现有模块边界

最窄可接受契约是“在受证Player访问边界注入一次checker调用机会”，并保持如下条件：

1. 原owner已绑定、默认十槽、slot0..9/count0..5、pool/node有效；调用同步serialized且不重入。
2. 上游提供**实际接受的core frame与实际player visit事件**。时间门使用已有Normal18非溢出域或更完整ClockReference算术投影；两者的NEW/外部观测边界分别保留。
3. world validity、Region activation与原六阶段顺序保留。若只支持稳定membership，明确限制一个pass期间相关链结构/归属不变；不得把该限制叙述成原GS的全局规则。
4. Player资格依原program points读取；保留counter从1到0的两次写和skip，其它正常值继续；全局frame本身不能代替visit计数。
5. checker依自己的owner/link/NPC早退、单槽、advance、drain契约执行。不替它增加100ms、每秒十次、每帧去重、丢帧补槽、迁移reset或失败重试。
6. 未恢复的Player其它业务callback、动态链/脚本调用、时钟观测和系统调度留为实际边界，不能以无副作用stub冒充原Player tick已全量复原。

以下为历史冻结的 managed 重建实现对照（不是当前 main 内容断言，也不是原 GS 证据；对应精确 Git commit 未核，文件 SHA 已核，便携小源段见 `comparison/`）：

- `server/GS/Lifecycle/Lifecycle.cs`默认18正常门、注入monotonic时间、checked范围和无CPU fallback，均有明确NEW声明。
- `server/GS/Lifecycle/WorldLoop.cs`以`ToArray()`及membership/generation重查遍历；不是本ELF保存next的live链。它保留阶段顺序/稳定域价值，不承担动态链完全等价。
- `server/GS/ClockReference/Recovered_LegacyClockReference.cs`实现原32位门、timer计算和fallback program-point投影；其源码明确不读真实clock、不调world callback、无IO/调度。不能把算术reference说成已运行的原时钟。

本轮不改这些模块、不跑其测试、不宣称checker已与它们完成组合。已有composed十槽工作可继续独立验收；本报告解除的是“正常调用链/资格/名义门完全未知”的源疑问。

## 7. 未闭合项与交付

- 可静态复核的normal cadence、直接上游/下游、主要Player gate、绑定初值与已证Ready/迁移membership已闭合。
- 尚无真实运行频率、墙钟抖动或玩家必达时延保证；全间接callback/脚本闭包、动态链合法生产者全生命周期不由这次扫描证明。
- 本任务未恢复slot7独立clock单位，不把time(NULL)/elapsedMs混用；未猜GS↔jian2Code bridge，未碰Host、NEW32/36。
- `CONTRACT.json`给机器可读的源门与case边界；`SOURCE_CASE_MATRIX.json`只列将来验证应覆盖的源预测，全部明确NOT_RUN，不伪造production测试PASS。
- 本包复核：`python3 verify.py`。它只核包内文件、机器字节摘要、局部 CFG 与指令引用，不需要历史 workspace 或 ELF；不会把未重跑的全 ELF 扫描称为已重跑。
- 如另已合法取得匹配 ELF：`python3 verify.py --elf /absolute/path/SO2GameSvrD.unpacked.elf --scan`。通过 SHA 后，只读核所有历史机器字节范围，并以流式 objdump 重做全 ELF 扫描；不写整 objdump，不需原 SQLite。
- 若还拥有原历史 workspace，可加 `--source-root /absolute/path/evidence-workspace`，逐项重核 76 个冻结输入、15 个原 manifest 文件和 9 个 source-chain 范围；该历史目录不由当前 repo checkout 提供。
- `STATIC_VERIFICATION.json` 原样保存原静态结果；`SOURCE_HASH_RECHECK.json` 记录本次打包独立复核。二者的静态 PASS 都不表示生产测试或 26 项 case 已运行。全部命令详见 `README.md`。
