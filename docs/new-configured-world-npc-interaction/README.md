# NEW NPC 来源只读交互切片

## 已实现与明确未实现

独立于普通/Blade/GS旧profile。基线为冻结NEW168+170（原29 native + 两个显式点道路地图），并保留root的guide final-parent生命周期修复。实际人口NPC可点击：服务端验证当前连接、map/epoch/revision、entityId、spawnId、prototypeId、generation/alive/Npc角色及XZ距离，再返回精确worlddb来源的发布者/核验者/功能资料，选择条目读取已核中文来源对话。

**此切片不是任务执行。** 不判定前置条件，不接取/完成/取消任务，不执行Lua、NPC功能或奖励，不伪造原opcode，不跨接GS gtask同号任务。UI始终标明NEW只读，执行按钮禁用。原人口依旧是NEW retained-row展示规则，stage/trait/activity等原激活门槛未恢复；模型占位不改变身份。168/170源人口均为0，不制造NPC填充地图。

实际Godot引擎/鼠标验收由root串行执行；本manifest不自行授予引擎通过或发布。

## 双端显式开启

沿用 `config/configured-world/maps.NEW168-170.v1.json` 和双端
`--configured-world-navigation NEW-map168-map170-point-agent-isolated-test-v1`。

新增双端参数：

```
--configured-world-npc-source <绝对路径>/config/new-configured-world/npc-readonly-source.v1.json.gz
```

JoinRequest/Result的可选`npcSourceSha256`必须双端一致；未开启时字段不写出，原移动/传送模式不变。建议验收使用独立 `runtime/new-configured-world-npc-readonly-v1-save`。保存类未修改，仍只保存原位置/背包，未增加任务状态、修改旧hash策略、迁移或清空任何存档。

## 来源合同

- 冻结包gzip 940,912 B，SHA `320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10`。
- 解压10,908,164 B，SHA `511d9812c6467a7487029caf199b00c59957f333afbba1762b040e942daed380`。
- loader独占snapshot、预算1MiB gzip/12MiB解压、双hash和重复JSON拒绝。完整源包只读；来源表中有未准入地图，不因有资料而开放地图。
- 1152 NPC与实际Population实体逐个校验源recordhash、map/spawn/prototype/name/原XYZ；2→spawn、4→prototype，绝不按名字连接。
- 1563可展示任务角色边 + 200功能声明；18 headless边保留证据但不显示。功能名称未恢复时使用显式NEW审计标签，不冒充原功能菜单。
- 任务名来自`string_text_list` type15；正文type32，key=`(type<<32)+id`，本轮明确选择原`stringCN`。每条文字再核独立hash，不拿`quest_dialogue.title`补造正文。
- 对话按确证阶段Accept0/Finish1/Failed2/Cancel3/Submit4和before/after保留；只是来源预览，不表示当前可执行阶段。NpcName/PlayerName占位符原样保留。
- **不包含全部剧情闭包**：例如TalkNPC条件Args[1]另外引用的条件对话仍属下一阶段。任务1284/1305的group1四处缺引用保留missing，未造文字；这些缺组没有当前NPC直接角色边。

源生成/验证：`population-task-acceptance-matrix-20261026/runtime-source-v1/`；其20项验证通过。客户端来源面板复用原`LegacyNpcMainWindow`框、字体、网格和滚动；6件原资产已存在main，仅运行目录补物化，不重复提交原资产。

## NEW临时交互/协议

- 半径为NEW XZ 2单位，不声称原半径/高度/视线或条件门槛已恢复。当前不自动寻路靠近；先正常行走靠近，再点击。
- 独立NEW opcode63008 Open、63009 Read、63010 Result；没有执行/领奖opcode。
- 每连接递增RequestId；菜单随机256bit token、30秒单调时钟、每次Read先消费后轮换。即使失败也不能重用已消费token。
- Move/Travel/重连/换图使服务器菜单失效；怪物、portal、NEWguide均不是任务NPC。
- NPC错误经原63005返回，新增仅NPC错误携带的可选`npcRequestId`，避免旧拒绝错清新请求。普通移动/传送错误字段不变。
- 客户端纯owner保存实际发出请求完整目标/key/page，核对响应、同hash本地重算内容及轮换token；旧响应不抢新UI。M/地图按钮/guide/Esc/Close/移动/换图/断线取消；pending和已开菜单均用单调时间过期，长期暂停不会续命。失败关闭失效token面板，需重新点NPC。
- 每页24菜单项或8段≤1000UTF-16字符来源正文，所有页实际编码预算验证。

## 构建与验证

Shared186 / Server696 / 物理Client1130源文件。客户端不是外部Link，资源为真实目录+常规文件hardlink，零symlink；禁止通过hardlink修改资产。harness三个`WriteLinesToFile`已改本任务本地，PDB/source-inputs是证明依据，不使用旧共享scratch实际输入txt。

NPC纯23项覆盖全部1152来源身份、1165菜单页与4439预览页、门禁/重放/token/跨session/期限、完整client request correlation、取消和旧error隔离；旧168完整60项、170完整27项同新Shared/Server回归通过。独立UI39项纯model和8项资产校验通过。

19171真实TCP15项：双端source hash/认证、25真实NPC正常路径走近、菜单和正文、伪造spawn/proto/gen、真实怪物/portal/guide拒绝、重放/跨NPC选择/移动失效/25→168→1→25和重连旧token拒绝；进程退出，未写任务或奖励。最终build/PDB/ScriptPath及文件hash以manifest为准。所有纯/TCP证据不代替真实引擎鼠标/视觉验收，也不表示791任务已可完成。
