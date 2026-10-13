# 0x34 AOI 最小 raw-memory 接口与借用规则

本文件为source-first设计约束，未读取任何未来production。

## 接口

- `ReadU8(opaqueAddress) -> byte`
- `ReadU32(opaqueAddress) -> uint32`；需要signed32处使用unchecked位解释，不钳制。
- `ReadU64(opaqueAddress) -> uint64`；opaque pointer/token，禁止在托管进程解引用native地址。
- `ResolveSender130b20(rawFunctionToken) -> synchronous sender`；映射实际读取的token，不能统一返回一个预捕获delegate。
- sender `(int link, borrowed packet, int originalLength)`；返回值可保留但本层忽略。

不需要ReadU16，也不需要写外部memory。remaining是一次调用的局部signed32并在region间共享；不是input memory中的可持久字段。真实对象状态的writer仍在本核外部。

可固定恢复 KNpc 默认虚函数0x5d74e8返回1，但仍保留source.vptr及vptr+0x10读取，再检查受证的函数token。source在此专用域为正常KNpc。非受证object-kind token的NEW拒绝不能命名为原GS false分支；若要支持player入口，应另按REPORT的第二虚函数与pool链实现。

table首QWORD为0时禁止额外读adjustment或访问packet fields作为“空modifier”。每eligible player仍先从packet[0]取得opcode，再读g_GlobalFunction GOT并计算+2950，随后读table+opcode*16。普通0x34即table+340。

## 外层读取宏（按原源码顺序）

源为正常KNpc、world=0、region=0的路径：

1. ReadU64(source+0) → vptr；ReadU64(vptr+0x10) → 0x5d74e8；调用已证纯返回1 leaf。
2. ReadU32(source+0x74) → world；ReadU32(source+0x7c) → region；region<0退出。
3. ReadU64(GOT 0x1e8df68) → set；ReadU64(set) → array；subworld=array+sign64(world)*0xc70。
4. ReadU64(subworld+0x18) → regions；current=regions+sign64(region)*0x1f88；调用Current region。
5. 对k=0..7：
   - ReadU64(subworld+0x18) → A；ReadU32(A+region*0x1f88+0x128+4*k) → firstNeighbor。
   - firstNeighbor<0：本项停止。
   - 否则 ReadU64(subworld+0x18) → targetRegions；再ReadU64(subworld+0x18) → B；再ReadU32(B+region*0x1f88+0x128+4*k) → secondNeighbor。
   - 调 targetRegions+sign64(secondNeighbor)*0x1f88 的region。

不能一次抓取两次neighbor之间数据，也不将第二次读取自动替换成第一次值。正常域中这些地址有效；按脚本读值变化的测试用于观察读取序，不授予运行期任意并发内存写权限。

## list head/next 精确宏

`Next(x)`：

1. ReadU64(x+8) → n1；若n1==0，return null。
2. ReadU64(x+8) → n2；ReadU64(n2+8) → n2next；若n2next==0，return null。
3. ReadU64(x+8) → n3；return n3。

所以“返回活动首节点”的Head为4次U64读取（head+8共3次，next+8共1次）；空链有尾哨兵时为3次（head+8两次，tail+8一次）；若head+8本身null则1次。不要将“重复三次读next指针”误数成整个helper只有三次load。

region总是先Head(region+c8)。每个body结束在budget--之后执行Next(node)。第一链结束再Head(region+f8)。所有Head先于budget>0检查；body循环条件先node是否null，再读局部remaining。

## pool宏

`PoolLookup(pool, signedIndex)`：若index<0直接return null；否则ReadU32(pool+8) -> signedCount；若count<=index return null；否则ReadU64(pool) -> entries；ReadU64(entries+sign64(index)*8) -> result。

第一链每body的原始读取：

1. ReadU32(node+18) → playerIndex。
2. ReadU64(GOT 1e8e4c8) → global1；ReadU64(global1+12a9e0) → playerPool；PoolLookup。
3. ReadU32(player+178) → npcIndex。
4. ReadU64(GOT 1e8e4c8) → global2；ReadU64(global2+12a9e8) → npcPool；PoolLookup。
5. ReadU32(player+2fc) -> signed initialLink。
6. 仅initialLink>=0：ReadU32(player+8720c) -> flags。
7. gate是(initialLink>=0且flags&4==0)或receiverNpc/sourceNpc identity相同。
8. gate真：ReadU8(packet+0)；ReadU64(GOT1e8c9e8)→globalFunction；ReadU64(globalFunction+2950+opcode*16)→method。
9. method==0后：ReadU64(GOT1e8e4c8)→global3；ReadU64(global3+130b20)→senderToken；ReadU32(player+2fc)→sendLink；调用该sender。
10. budget--；Next(node)。

第二链每body：ReadU32(node+18)，ReadU64(GOTglobal)，ReadU64(global+1307a8)，PoolLookup；ReadU32(object+150)，仅非负才ReadU32(object+198)；均通过后ReadU64(GOTglobal)，ReadU64(global+130b20)，ReadU32(object+150)，send；budget--；Next(node)。没有modifier/table/packet-opcode读取。

## NEW限定域拒绝

- 非0x34 buffer、托管memory形状无效、sender token无受控映射、非受证kind，明确属于NEW边界。
- 如果每eligible player的真实method读取非零，在sender捕获前拒绝。不执行native pointer，不自行替换null，不复制buffer再“尝试”。
- 若拒绝发生在第k个candidate，先前已经send/budget扣减的prefix保持；当前candidate不send、不扣budget、不Next。无回滚、自动重试、补发。
- 这仅定义恢复实现的unsupported-domain行为，**原GS对应位置会继续尝试member-pointer分派**。不得把该拒绝命名为原服务器协议行为。
- 为源读取序测试设置读值序列（如gate link和send link不同，sender token逐次不同）时，记录为可观察read-port fixtures；不把它们解释成线程/重入保证。

## packet与生命周期

一个byte buffer贯穿当前region及每个邻region；两个链均借用它。所有调用的buffer identity相同；sender必须同步消费或同步复制所需字节，不得保留借用。原length固定。

报告已证默认null modifier不写packet。测试可记录同一buffer identity、调用时snapshot及借用终止。若故意将packet+1改为其它length，原AOI仍转交originalLength；但原0x34 builder一致性属于正常输入前提，不能将畸形fixture当真实发包授权。
