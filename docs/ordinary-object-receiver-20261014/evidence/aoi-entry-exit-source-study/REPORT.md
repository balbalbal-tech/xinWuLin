# 普通AOI进入/离开、创建/删除与当前移动端接收缺口

2026-10-14；静态证据第一交付。原GS未执行/加载/仿真，没有SDK或Git操作。GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf；mobile固定28a9d045635b830e32b03ef55364de13c1c4f6d8；当前实现固定main fa5de83e228d10a44b7104e17c1cb49b00724848。两种原版来源不假定同版本协议。

## 直接结果

普通Region迁移改变后续广播资格，不能据此发送每观察者create/remove集合差。周期GS0x25与按ID请求返回0x24是不同事件。jian2Code未知对象运动通知在查找为空时丢弃，没有在该接收链请求详情；82自身携带完整对象数据，已有普通对象走原位刷新。当前重建客户端明确拒绝重复82、远端Player以及超过2个对象，而Host只物化一个固定Creature。因此可以先恢复独立普通82/83接收组件；不能把增加服务端AOI producer当成已闭合，也不能改隐身技能来宣称解决普通AOI。

## 1. 周期选择和真正的接收范围

27个完整FDE、33519字节已重新从原始PT_LOAD取字节与连续objdump指令逐字节匹配，保存在GS_FUNCTIONS.json和gs/*.asm。全函数保留不表示恢复所有opaque call的业务。nearest-symbol标签不是函数名证据。

6ce6a4主对象链先保存next；非player的过期分支可4ca324(index,1)后跳过正常候选。正常序号与Region+1f70共享游标比较：奇数且trunc_s32(cursor/2)==ordinal才检查attr[c1]&2及player标志/action5/6/1358/135c资格。type14走64acea，其他64a1ae(NPC,-1)。本轮末游标增加并与2×当前链长比较重置。不是每观察者游标，不是新增receiver的全量快照，没有首屏结束消息。

64a1ae完整函数把0x25打成17B位置/状态最小包。负target link广播路径另检查NPC+133c==10抑制；type6预算1024，其他100。非负target link直接发送不走该广播抑制。它未把不知道的对象转换成0x24，也没有由此证明每个观察者已经创建对象。

64844a按主体NPC world/region定位：先当前Region，再8邻区索引顺序，负邻区跳过；同一预算地址传给所有6d1478。该层没有距离/屏幕矩形/遮挡检查或known-set求差。邻区和region-array重新读取处不能改为任意集合快照。

6d1478先+c8普通player链后+f8另一接收者链。普通player过滤为(link>=0且flag4未置)或receiverNPC==sourceNPC；self并未自动排除。合格时先650380逐观察者modifier，再读取sender和link并调用。每个遍历节点都扣预算，包括过滤掉的节点；预算耗尽没有补发公平性保证。不能把候选机会/recipient资格/发送回调/移动端创建合并成一个已交付事件。未完整恢复modifier间接业务，不能从有限代码断言全程序绝无其它集合。

6d0e58/6dd9c4 receiver attach不访问共享采样游标、不枚举周边对象。6dd502 old detach→new attach；5ffd94普通移动调用对象迁移6dd0de和receiver迁移6dd502。所核函数没有直接调用6495a0详情builder，也没有0x29构包链；不外推未知间接入口。

## 2. 0x24详情请求不是mobile未知实体自动补全

6648f8 C2S Notify入口先解析请求player和requesterNPC；subtype0普通非负分支664b04从消息+2读NPC ID，经4cde1e取得正索引、4bb42e取target。5d0c1a(target)非零才调用5d0dfc(target,requester)；后者非零跳过请求。不得按猜测的visible名称倒转该布尔。

新补查5d0dfc→53b546/54b458/54b412：player+5f28关联对象条件解析到global+12a9f0池，再查对象+11c起8个DWORD ID槽位。此具体8槽关系查询不是已证的逐观察者已物化对象集合；本轮不凭地址和宽度命名业务类别。还有关联ID、同对象、属性条件；递归与opaque helper不能省略。

成功调用顺序：664bbc→6495a0(0x24详情)，664bdc→60ce14(注册状态0x27/0x0b零到多条)，target可解析为player时664c20→52f964(0x34的18项缓存)。没有等待详情ACK/再次Ready。负player分支在本函数入口先前player lookup为空而不可达，不能当备用成功路径。

0x24详情builder长度300+strlen(name)，并非mobile82；0x27部分栈字节未初始化；0x34缓存不是现场重算。原PC客户端未知0x25是否自动发0x26、如何重试、距离出视野何时删除仍需对应PC客户端或运行抓包。jian2Code不能充当这一链的同版本证据。

## 3. jian2Code真实未知实体和可见性行为

固定源Handler48 MovePathSync、52 MoveSync以及UnitSyncMove/Stop/Turn等先读ObjGUID，再查AppGame.GetLocatable/GetController；缺失则直接正常返回，无发送、详情请求、延期队列。AppGame getter仅m_Dir查找和Hero fallback；不存在查询失败时的隐藏发送。该结论限定列出的源方法，不依赖GitHub搜索空结果，不声称扫描整个程序所有可能回调。

82→HandleCreateObject→SpawnGameObject：
- 已存在且非Hero：直接existing.m_locatable.ReadFromCreatePacket(recvPacket)，随后return；不重新创建controller，不再AddGameObject/ConfigComponent/PostInit。
- 已存在Hero：另走HeroController.LoadFormPacket和ConfigComponent。本轮普通组件不处理Hero。
- 新Creature TID10→CreatureController；新Player TID11按Hero GUID选择HeroController或PlayerController。
- Real_CreateGameObject先建立controller并设controller.Guid，LoadFormPacket读完整正文，再设locatable.Guid、挂_UnitRoot；返回后AddGameObject→ConfigComponent→PostInit。
- AddGameObject排除Hero；普通Player加入m_PlayersDir，Creature加入m_CreatureDir并按Neutral加入m_NpcDir，之后m_Dir并ADD_OBJECT事件。

Player正文需要完整38×S32+80×S64、Locatable/Unit尾、slogan/name/CreateConfigId、guild字段、可选导航path、最多42槽装备数据、interactive、title字段；它不是Hero额外inventory/schema。PlayerController首次LoadFormPacket构造Player；普通重复82不走该工厂。现有MobileWorldCodec已能区分并编码/解码Creature/Player/Hero，不能因为有codec就说远端Player渲染已经完成。

83→HandleRemoveObject→DeleteGameObject：lookup为空无操作；存在则RemoveGameObject先撤各分类/m_Dir并发REMOVE_OBJECT，之后若gameObject存活，UnloadAssetBundle→DestroyImmediate。这不是服务器实体池释放的证明，也不证明距离阈值。

排除两个误线索：LocatableController.OutOfRangDisTime在所核基类仅初始化；Locatable.m_lastLifeTime由create包时间字段赋值，但所核Player/Creature控制器继承链没有按该值删除。AppGame.CheckModleVisiable每0.1s只处理ShowSelf和显示人数，CheckPlayerVisiable为空；CameraCullDistance仅设置渲染layerCullDistances。SceneProxyManager管理背景场景加载/移除，不是m_Dir实体AOI删除。不能把这些字段/显示行为推成对象TTL。

## 4. 离开和换图：明确触发与未知

普通Region跨界只迁移链；同图显式6401f0 notify分支和跨world成功6406da有旧AOI0x29，发送时仍是旧位置、receiver迁移前。跨world之后写位置/加入对象链、内部动作重置、迁移receiver，最后6dd646图信息。0x29的9B仅明确写opcode和ID的5B，尾4B未定义，不得假造原因或generation。

4ca324是实体release，notify且旧位置有效时旧AOI29→unlink/占格清理，之后ID/池释放；与普通距离离开不同。隐身/尸体也可产生29，因此29不等价实体池释放。普通距离出视野的原客户端清理规则仍未闭合。

mobile42建立Hero身份；43先令IsInWorld=false但不清场；44通过BeforeLoadScene清普通对象，Hero不在m_Dir；地图变化不等价Session.Reset。82/83本身没有map epoch guard。空45没有地图身份，不能声称内部token解决同连接跨load迟到45。

## 5. 当前真实Host/客户端缺口与最小推进

当前main官方回读两文件/receipts已保留。
- Host PublishMobileSample仅接受固定CreatureSpawnId，并用每scope一个CreatureKnown；其他source NPC/player不物化。83仅显式RetireMobileBootstrapObject fixture退役。
- 当前client82明确拒绝remote PlayerCreate、duplicate82和_objects.Count>=2。这是受限bootstrap profile规则，不能静默删除并改名生产AOI。
- 现有codec已支持完整remote Player正文；其余entity注册、重复刷新、远端资产/动画、选择target等需真实接收生命周期支撑。

可实施第一块是独立ordinary82/83接收编排及明确有容量/退役边界的headless完整包adapter；现有两对象profile和Pump保持不变。该组件不产生AOI进入/离开，不引入计时，也不认定0x25→82或0x29→83已获跨版本等价。后续接入清单和mandatory reader/factory可复用范围见候选INTEGRATION.md。
