# 实际Player的checker存储初始化（第一步）

现Metric Player实际分配的同一byte backing内，P+5cf0增加448B checker视图。未调用RunOnce、未添加时间调度、未产生HP/速度包。

原52f1e4正常写序：关系vector三个null→52f3a2(C,0)数据reset→前0xa0 memset→十组函数身份/零adjustor→slot0。函数身份依次5318ce、52fc68、52ff94、5302f8、5305e0、530a04、530fb6、53159a、5317c6、5317d4，均仅固定源码身份token，不是运行期native指针，不可执行。

复用已有Recovered_CheckerDataReset，逐byte knownness只承认已证写集。448B中409B已知；未知洞a4..a7、c2..c3、10a..10b、112..113、132..133、14c..14f、1a8..1bb、1bd..1bf保持unknown。默认分配零不构成可读证据。pending payload未初始化，count0已初始化；关系vector空，不造记录。

原4cb325取得Player、4cb372调用整4dacd6，内部4dafa4执行checker owner-reset，随后才有NPC关联。当前Host没有执行完整4dacd6。本批仅明确NEW将已恢复成员reset映射到真实Prepare、NPC关联前，将owner0改为同一Player逻辑地址；这不证明原完整生命周期相等，也不授予checker运行资格。

两槽各自独立实际Player地址/known-mask，退休随已有canonical撤销。不会重置为slot1/2，也未初始化Player+8731c以伪造尾段资格。后续仍须真实region Player列表和4dc0c2前置路径，之后才可能接原self drain。观察者PC25只有HP比例，本批不将它扩成绝对HP/MaxHP85。

验证：独立源码轻审确认十槽写序及409B写集；最终session18613自然exit0，Debug0warnings/0errors，实际双槽registry30项PASS。首编项目引用指向不存在的CacheReset项目，已改用实际编译该源的RelationVectorBinding项目后通过；恢复算法/写集未变。未做发包或图形验收。
