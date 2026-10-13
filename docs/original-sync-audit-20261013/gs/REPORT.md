# 原 GS 登录技能同步：静态证据报告

2026-10-13。只读解包与反汇编；未执行原 GS，未改生产源码或共享 SDK。

## 已证结论

原 native GS 在角色数据库加载阶段主动发送逐条技能状态，应用消息与怪物状态分离。每条应用消息仅 6 字节，但通过连接级缓冲聚合，并非每技能一个 TCP 包或一次 socket write。登录全量装载与后续单条等级变化复用同一发送函数。审计当时的 NEW CombatTest 每页反复请求并夹带80怪的完整快照不来自这条原链。

### 来源与版本边界

- 原仓库 [balbalbal-tech/gs](https://github.com/balbalbal-tech/gs/tree/5988037fa7f800370581c30c23d3b12a37655a9c)，提交 `5988037fa7f800370581c30c23d3b12a37655a9c`；SO2GameSvrD，Git blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`。
- 原输入 SHA256 882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884；纯 Python 解包 ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf，与既有静态恢复完全一致。
- 审计输入文件名 SO2GameSvrD；原静态归档 GS_Architecture_Static_Recovery.zip 的 SHA256 为 0bd7e1c8913490661522f713d4936d3f15079ef5b22812bba6ed52979be8baae。
- 本 native GS 普通入站协议是首字节 opcode 0x20..0x73；Unity jian2Code 的 RPC421、ushort count+四uint记录是另一套线格式，不能声称两者同版或直接互通。

## 1. 登录触发与全量角色记录遍历

可复核调用链：PlayerMessageProcess 0x486894 的正常角色加载路径在 0x487224 调用 0x4889ec；后者以 step=0,param=0 开始，循环调用 0x674478。step==11 传 final=true，成功后设置链接状态2并 flush。

0x674478 在非final分支，把 player+0x47120 与 player+0x87120 的角色缓冲传入 0x51ed2c。0x51ed2c 的 11项跳表位于 0x136bd20，stage1→0x51efec→0x52111a（callsite 0x51effe）。因此这是服务器内部阶段循环，不是客户端按技能页推进。

0x52111a：
- 从角色缓冲 header+0x0e 读32位相对偏移；0表示无此块。
- 块首 DWORD 是记录数，后续从块+4开始；以有符号 count>0 和 index<count 判断，步长4。
- 每条读两个16位值，传参与查表时 sign-extend 为有符号short：+0技能ID，+2等级。字段语义由 g_SkillManager GOT重定位0x1e8d920、0x6c0140查找及NPC+0x14d8技能容器调用共同支持。
- 无效/过滤技能可跳过；0x6b2e4c成功后，0x5212d0调用0x64c6ea(link,skillId,level)。这是已保存角色记录的遍历，不是所有技能原型库的全量传输。
- 此函数本身未见块长度/记录数上限校验；上层角色缓冲验证并未在本次穷尽，不能宣称整个解析器安全。不得照抄缺失边界检查。

## 2. 单条应用消息布局

发送函数0x64c6ea..0x64c73e：

| offset | bytes | 内容 | 指令证据 |
|---|---:|---|---|
|0|1|opcode 0x32|0x64c700|
|1|1|子类型0x03|0x64c704|
|2|2|skillId低16位，小端|0x64c70b|
|4|2|level低16位，小端|0x64c712|

0x64c72b将长度6传给 g_GlobalVariable+0x130b20 回调。没有page、pageCount、怪物数组或原型描述。6包含应用opcode，不包含传输长度/identify等外层封装。写出16位机器字节自身不区分signed/unsigned；登录输入明确按signed short解释，不能把它描述成已验证的uint16业务范围。

## 3. 变化更新同走单条消息

原脚本表 GameScriptFuns[319] 将 LevelUpSkill 绑定到0xe63883。该函数在0xe63a9c调用同一0x64c6ea，参数来自此技能更新结果。另 AddSkillExp 表项313→0xe739e2，在0xe73bfc调用0x6b4dd0；0x6b4dd0升级成功分支0x6b5017调用0x64c6ea。该分支不是遍历全部技能。

因此可以证明原 native 既有登录批量遍历，也有等级变化的单条推送。删除技能、熟练度的全部通知格式尚未穷尽；不应推断只有这一个技能消息。

## 4. 发送缓冲与flush闭环

- 初始化0x452e88设置回调地址0x485df4，type1调用0x676a16；跳表0x13ad840第1项→0x676ab6，继而0x67b1c8。
- 0x67b1f8把此回调保存到g_GlobalVariable+0x130b20，正是技能函数读取位置。
- 0x485df4→0x49b88e→0x4a6906。
- 0x4a6906维护缓冲 start(+0x18)、tail(+0x20)、end(+0x28)。可容纳时0x4a6b53..0x4a6b7f仅复制此次消息并推进tail；缓冲不足0x4a6a76先调用0x4a6c74，超过单缓冲容量还有独立大块路径。
- 登录步骤完成：0x488b38→0x48643c→0x49b95e→0x4a6c74；flush取tail-start长度交给stream虚方法+0x28，然后重置缓冲。

结论：小消息逻辑分离与物理批量发送同时存在。不能用“原版逐条技能消息”支持审计当时的逐页请求、逐条TCP写或取消限流。完整传输封装与加密不属此次实现授权，不做替换。

## 5. 进图是否重复

本次明确证明登录DB阶段触发，未发现通用“每换地图重发所有技能原型”证据。仅凭这个调用图不能证明所有跨服/换图路径绝不重新加载角色。Unity侧Hero重建时是否重查421也须按Hero生命周期核验，不应写成“原版只在选角一次”。独立客户端核查见 [Unity 报告](../unity-client/REPORT.md)。

## 6. 审计当时的 NEW 差异及最小改造建议（设计建议，非原协议照搬）

审计当时已复现链：BusinessMain.CombatTestSkills.ProcessCombatTestSkillUi 对NextMissingPage调用2700 StateRequest；BusinessServer.CombatTest每次View并Reply2703，16技能一页同时重带80怪等完整CombatTestState，1245条共78页。61请求/0.718秒触60/sec保护。50ms仅止血。

最小结构修正：技能定义留本地/单独静态目录；角色技能状态使用独立消息与缓存，只发ID及必要状态；初次角色装载一次请求或服务器启动流，服务端按字节预算分块推送，不让客户端逐页反复触发全世界状态。实体初始化、AOI/地图变化与技能书分离，等级变化仅更新单条。保留Host限流；分页若仍存在，需显式transfer/generation/count/完成语义，重复与中断测试。上述新增字段为NEW可靠性设计，不能标成已恢复原字段。

## 验证与材料

[EVIDENCE_MANIFEST.json](EVIDENCE_MANIFEST.json)保存14函数地址范围及代码SHA；同目录各地址.asm为原静态导出的反汇编发布副本，仅清理objdump首部输入路径，指令主体不变。[capture_evidence.py](capture_evidence.py)静态验证源SHA、stage1跳表、回调type1跳表、10处关键指令字节；原审计执行PASS。没有运行原二进制、真实原客户端联机或改造验收。NPC同步见 [NPC / AOI 报告](npc-sync-findings.md)。发布范围、复现前置输入与转换记录见 [说明](../README.md)及 [发布清单](../PUBLICATION_MANIFEST.json)。
