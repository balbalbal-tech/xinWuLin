# 罗汉拳整链：重启后的证据恢复边界

2026-10-07。本文件不是旧报告的字节恢复。它明确区分：A. 已在恢复目录重新核验的源文件；B. 此前静态分析报告所形成的保留结论。B的原报告/片段尚未重新找到，不能写成“本轮机器字节核验通过”。没有新native分析、原GS/Lua运行或构建。

## A. 已重新核验的文件



- `target/docs/active-skill/gs35-source/source-manifest.json` SHA256 `84b86cf3928a8b46a8948c7e8dd1e14230cafd03b4e136c30482ca91746d1d65`，与重启前记录相同；其11份ordinary原源文件的SHA256、Git blob和长度全部重新核验。
- `target/docs/active-skill/gs35-source/skill35-level-vectors.json` 与 `target/tests/ActiveSkillHost/SourceEvidence/skill35-level-vectors.json` 均为 `7a937cc022599c5775c4b9c6fcf07fcc91ec8d6281ccf2f6e59c3ab44fb4c259`，与重启前21向量完全同hash。
- `target/docs/active-skill/gs35-source/skill35-contract.json` 当前SHA256 `d083fed3d310b575bfcc8d74fe69e1e06dbcfa8fb893ce122eaf183996d68c71`。
- `target/docs/active-skill/runtime35-evidence/README.md` 当前SHA256 `c421f7da25237969a7b80274b9f4d362c38631ab41e2b81f25a239bddc42ed04`，匹配同目录artifact-hashes.json声明。这里保留Type1防御、gas局部和state103报告；未重开binary消费者分析。

原GS权威commit：`5988037fa7f800370581c30c23d3b12a37655a9c`。普通源脚本身份：

| 文件 | Git blob | SHA256 |
|---|---|---|
| 罗汉拳.lua | 89b36bfea8d85595879d0c98f68e0df9b5d726eb | 43cf934188f3603fe8d9838f789fdb1d48466772c3b33ac7d168eda96c1ed734 |
| 罗汉拳(子).lua | 7110747eeff492ee95bee1f97f88152a2911b892 | 3246497cb994822365ec6268956c9d7584f5085f778fa80d029c30be75fc652e |
| 罗汉拳(招).lua | 49393adf726a7234863749ed19af367a9f80894c | 950318e396f5f1b0f7d77db7859cecfebeecf1d534c2422f191869e26d55e881 |

三脚本均在 `target/docs/active-skill/gs35-source/original/script/skill/少林武僧/`。原字节GBK/gb18030，读取时解码，不改源字节。

| 等级 | 35X | 177X | 178X | burst | next wait | 主段missile数 | Sub基础P | Sub factor |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 95 | 95 | 145 | 12 | 9 | 1 | 0 | 0 |
| 2 | 100 | 100 | 150 | 12 | 9 | 1 | 0 | 0 |
| 3 | 105 | 105 | 155 | 12 | 9 | 1 | 8 | 10 |
| 4 | 110 | 110 | 160 | 12 | 9 | 1 | 9 | 12 |
| 5 | 115 | 135 | 185 | 19 | 14 | 2 | 10 | 15 |
| 6 | 120 | 145 | 195 | 19 | 14 | 2 | 12 | 17 |
| 7 | 125 | 155 | 205 | 19 | 14 | 2 | 15 | 20 |

三段DamageType1/Series7/missile45。UseAR是35=1、177=1、178=0。35/177 fetter Z1/PX25；178缺省Z0/PX100。恢复的runtime35报告证明state103 handler不读effect值，不能把Z0当禁用。三段persist raw2；原生期限转换与免疫门槛仍未知。

## B. 从重启前已读报告保留的分派结论（报告原字节未恢复）

旧报告名：`runtime35-next/README.md`；另有 `local-golden-vectors.json`、`binary-evidence.json`、`direct-call-index.json`、`static-validation.json`、`artifact-hashes.json`。重启前读取过报告与5个Sub/4个Next局部向量。未保留这些文件的独立SHA256，不能造hash。报告当时声明36有限片段共4542bytes，来源静态ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`；该ELF本次未读取或执行。

### Next177

旧报告段落62–102：actor处理5bea98内5bef40调用69c818；5d74f8在actor状态7/8/15/14/16读取当前skill1388/138a。阶段表在actor+13c4，当前progress+18b0，动作上限+18ac，目标参数+12f4/+12f8。

表S共10槽，槽i的ID=S+4+12i，due=S+8+12i，active/processed/nextAdded=S+12/13/14+12i。第一次初始化slot0主ID、due0、active1，另两标记0。

按0→9扫描；只有active且due==progress取该slotID与**当前传入等级**的skill对象；对象不存在清active。due<progress在后部清active，不补发。未来due保留。

当前slot还没加入Next且NextID>0：先设nextAdded，再从slot9向0找空槽。满表不扩容，nextAdded不恢复。Next入队先于目标command9、Sub选择和6a2804。

```
speedFactor = actor.kind==14 ? f32(1) : f32(f32(actor[byteOffset0x1398])/f32(100))
nextDue = T0(f32(f32(progress)+f32(f32(rawNextWait)/speedFactor)))
```

新增槽due==当前progress且槽index小于当前时，会调整扫描index、从较早槽重新走，并跳过本轮当前槽的后续处理。不能直接用FIFO替代。Type1不走阶段函数内列举Type的附加MissleWait块；这不证明6a2804下游忽略wait4。

35自动排177，不要求新玩家输入。slot及所选Sub对象均用当前等级；没有证据证明等级从cast开始冻结，或直接等于存档base level。动作进度真实时间、1398速度来源和中断清理未知。

### Sub178概率与字节RNG

旧报告104–155；目标编码−1且目标不是自己时，先actor事件command9，后Sub选择。P1使用32位中间算术：

```
P1 = clamp(baseP + T0(actor[0x9f]*factor/100)
           + actor[0x105] + actor[0xe3]
           + s16(modifierRecord+4) + u8(byteBonus), 0, 100)
P2 = 0  // 177无Sub2，但P0抽样仍保留
```

modifierRecord来自4e6812，byteBonus来自6b15a2；初始化/写者未知。L1/L2基础0不能被解释为永远不可触发178。

```
a = signed8(actor+1440)
b = unsigned8(actor+1441)
c = unsigned8(actor+1442)
rawByte = ((a*b+50)*c+b) modulo256
actor[+1442] = c==255 ? 1 : c+1
draw = rawByte modulo100
passed = draw < P
```

先roll50决定尝试顺序：成功→rollP1，失败才rollP2；失败→rollP2，失败才rollP1。P0与P100都推进c。无Sub2不能剪去P2=0抽样。Sub1成功总共2或3draw；失败3draw。这个生成器不是4d4a00全局LCG。

选择178且该等级对象存在：先6b156e记录选择号，复制目标参数，69c222检查/调整目标，成功才6a2804(178)。不论目标检查是否成功，选中存在对象的分支不回退177。未选中或所选对象不存在才走177回退路径。

所以178替换第二段177的dispatch；不与177叠打，也不抹掉第一段35。实际dispatch不等于已命中或已施加状态。

### 扣耗caller顺序

旧报告23–60。可从恢复的runtime35 README核验局部gas公式和模式：`max(resolvedPoint-reduction,0)+T0(percent*currentGas/100)`，gas槽0xbd、减耗0x10e。检查模式不足return0；扣耗模式不足写0并继续后续资源分支。

以下caller细节仅来自保留的runtime35-next报告：

| call | check/skip | 已读顺序 |
|---|---|---|
| 5ac3a1 | 1/0 | check；失败不进入紧随扣耗 |
| 5ac3d7 | 0/0 | check成功后debit；返回值未测试就6a2804 |
| 5c2ffe | 0/0 | 选定actor当前/指定skill后扣耗 |
| 69c9c3 | 0/1 | 阶段函数前缀；跳过gas，不代表全helper无副作用 |
| 6a1cda | 1/0 | 6a0776验证内；后面还有UseRange |
| 6a98c0 | 0/0 | 先4e03b2，再扣耗 |

actor路径5b880c先调用6a0776验证，后部5b9de2–5b9ec5有免耗门槛：虚槽index6=3/7直接扣；否则正slot108消耗1并跳扣；否则slot107全局概率成功跳扣、失败扣。两区域之间其它逻辑未闭合。

5c2ecc选对象：显式ID非0用其ID/level；否则positive signed16(actor1394)和u8(1396)优先；否则signed16(1388)和signed8(138a)。有对象才69ea1c(check0,skip0)。

不能由此证明GS35只走某一caller、总成本必1、子成本必0、失败退款或事务原子性。现host接受时check/debit一次、不退款等须标NEW。

## C. 保留的局部向量（非本轮原生运行）

来自旧local-golden-vectors.json：

| 输入a原字节/b/c；P1/P2 | threshold→raw/draw序列 | selected | c后值 |
|---|---|---:|---:|
| 0/0/1；8/0 | 50→50/50；0→100/0；8→150/50 | 0 | 4 |
| 0/0/2；100/0 | 50→100/0；100→150/50 | 1 | 4 |
| 0/0/1；100/0 | 50→50/50；0→100/0；100→150/50 | 1 | 4 |
| 0/0/255；8/0 | 50→206/6；8→50/50；0→100/0 | 0 | 3 |
| 128/1/1；25/0 | 50→179/79；0→101/1；25→23/23 | 1 | 4 |

Next：progress0/wait9/speed150→6；0/14/150→9；5/9/100→14；5/9/200→9。只表示显式actor速度的进度算术，不能转成原版毫秒。

## D. 未恢复证据与范围

原runtime35-next报告及其局部反汇编包未恢复。本文B/C保留的是重启前已读取报告的重建结论，不能当作本轮原字节校验结果。没有新native分析或原GS执行。

精确缺口：动作进度/速度更新；Type1+missile45时刻/碰撞；目标及退出阶段清理；Sub modifier/byteRNG初始化；AR/magic/state消费序；persist2期限/免疫；扣耗/退款；177/178原动作。NEW整链使用明确QA输入与时间/清理规则，兼容逻辑完成不等于原版完全一致。
