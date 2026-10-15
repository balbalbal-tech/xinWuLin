# Region +F8：KObserver 来源与有限无观察者部署

## 已闭合的原来源

只静态提取原 GS ELF，SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。未执行原 GS。20 个完整 EH-frame FDE 的指令连续字节与 PT_LOAD 逐字节匹配；范围/字节哈希见 GS_FUNCTIONS.json，可用 extract_static.py 重新提取。objdump 最近符号标签不是函数名。

- Region 构造 6cdbfc 在 6cdc60 对 this+F8 调用 4b9cfa（6cdc69）；与 +08/+38/+68/+98/+C8 同型。4b9cfa 构造首尾两个 KNode（4b9cc6），head.next=tail、tail.previous=head，两端外链null。4f23a8→4f230c 读取首成员时检查下一节点的 next；新构造的tail.next=null，因此确实返回null。
- global+1307A8 是 KObserver pool，不是普通 Player pool/global+12A9E0。pool 增块4bcbe0在4bcc79调用4ba09a；4ba09a 的4ba0b9经 GOT 1E8D520 设置vtable。readelf relocation：1E8D520 R_X86_64_GLOB_DAT _ZTV9KObserver，符号值1C20B00。类型名由实际重定位支持。
- KObserver reset4ba020：+19C索引=0、+154关联Player=0、+158字符串首字节=0、+150 link=-1、+198 enabled=0；清零+F0长28h节点区域，再调用基类location reset。4d4a34把分配index同时写+19C与节点+108。
- 新建4cb6da从该pool分配，写世界slot+74、region slot+7C以及位置；参数不是-1且region有效时调用6d0f62；4cb8a2是坐标入口包装，4cb944从既有Player的NPC location创建，并可写关联Player+154和名字。shell674c46与674cce分别走这两入口。普通Player/NPC创建不是此观察者创建入口。
- 6d0f62：0<index<globalValue+4；从上述pool解析对象；+10C计数==0时把对象+F0节点追加到Region+F8，再6d8590增节点+1C（对象+10C），返回1。故原服务器的链并非恒空，且未enabled也可以挂链。
- 674f2a查同pool，将对象+198置1。6d1478在普通链后遍历+F8：节点+18即对象+108是pool索引；只有link+150>=0且enabled+198!=0才发送。过滤的节点也扣共享预算。创建、挂接、启用和发送是不同阶段。
- def9fc在enabled非0且+154关联Player可解析到NPC时，比较其当前world/region；跨区先6d0ff4旧区unlink，再6d0f62新区append，之后复制NPC位置。它不是普通Player wrapper本身。
- 6d0ff4在有效pool索引且+10C>0时unlink对象+F0，再6d85ac减计数。删除入口4cba26先依+150!=0条件发送0x56（这里只保留精确条件，不改写成>=0），旧world/region非-1则detach，调用4ba020 reset，再4d541e回收pool槽。

## NEW当前有限域

本项目有限Avatar Registry只拥有真实Player/NPC共享pool、Metric/Spatial authority与显式typedRegion sidecar；没有上述KObserver pool、shell建观察者、enabled握手、跟随tick或观察者删除producer。该部署限制是NEW，不推断历史GS或未来完整runtime没有观察者。

CreateTypedRegionMembership(world) 默认保持 Unbound，AuxiliaryAtF8仍throw。只有明确传 NewRegionObserverDomain.DisabledForFiniteAvatarDeployment 才分配 NewFiniteObserverEmptyDomain，为当前exact provider和全部真实WOR region构造私有双哨兵链。链有真实owned状态，调用First验证成员数组长度0，然后调用原链头算法；不是直接return null/Array.Empty。链不暴露，不提供append，不接受caller伪造观察者坐标或node。所有读取先过实际Registry gate、provider/world生命周期和exact region身份检查。

mode只读且不可切换；ObserverProducerEnabled和非法值在安装provider之前明确拒绝。今后启用观察者必须替换provider和生命周期，不能继续以Disabled状态运行producer。当前组件本身没有启用入口；所有未知aux索引/对象字段解析仍throw，不能用默认值掩盖漏接对象。default Unbound用于不明确声明该部署限制的调用者。

Region+F8原字段与此NEW sidecar不相同；不写原节点+F0/+10C或NPC location。旧typed membership的identity/ticket/Refresh机制不变。没有Host接入或AOI过滤；测试dispatch只计数，不伪装原modifier、网络sender或发送ACK。

## 验证

测试在原typed membership全部双图转场检查之上，覆盖默认Unbound、Enabled/非法mode拒绝且不占provider、795个真实region的owned空链、foreign region/非法chain拒绝、两个真实Player的原VisitRegion普通阶段及空aux阶段完整返回且预算扣2。driver86613自然exit0，Debug构建0警告/0错误，913项检查通过（2026-10-15）。
