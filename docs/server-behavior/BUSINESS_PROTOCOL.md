# NEW认证业务协议v1

继续使用shared/FrameCodec的小端长度+操作码帧，payload最大65531字节。JSON必须有version=1、1–64字符requestId；数值字段必须JSON number（不接受带引号数字）。协议新增扩展，不声称原GS包号。

| 操作码 | 方向/内容 |
|---:|---|
| 1000/1001/1003 | 客户端注册/密码登录/票据恢复，沿用既有DTO |
| 1011/1012/1014 | 角色列表/选择本人角色/离开 |
| 1010 | 初值未证，明确返回trusted_character_import_required |
| 1900/1901 | 本人业务状态请求/状态，含GS原位置、技能、现金、未知字段和Saved |
| 1902 | NPC Open，只传Npc(Key,Generation)，由peer推导角色 |
| 1903 | NPC Choose，携Npc、Session、Revision、Option能力标识，不接受函数/代码/业务数值 |
| 1904 | 关闭本人NPC交互，不表示撤销已经发生的业务效果 |
| 1905 | ScriptSucceeded、Saved、Code及可选Dialogue；附CharacterId用于客户端相关性检查 |
| 1906 | 事件页请求，After仅为本人已读游标 |
| 1907 | 本人单条事件，CharacterId、Sequence、Kind、完整Text与SourceTextBase64、ChoiceCount及值/落点 |
| 1908 | 页结束/下一游标/More/RetainedHistoryGap，附CharacterId；每页最多16事件 |

State只含自己，不回完整账号表、角色表、hash/salt或他人事件。1907的Say且ChoiceCount=0仍是必须显示的原对白；不能因1905没有下一菜单而丢弃。GUI需要忽略不属于当前角色/当前请求的迟到结果；关闭界面不等于原业务回滚。

相同requestId+opcode+payload只重放有限缓存结果，不重复执行。改变payload复用ID拒绝；活动票据失效在缓存前检查。客户端不能借旧缓存继续使用已撤销身份。未知操作、未知属性、重复JSON键、无效标识及超界请求拒绝。

有限事件窗口过旧会标记RetainedHistoryGap并提供当前真实状态；旧事件仍在服务端原归档中。本片未把完整历史档作为单个网络响应，也不假称该增量页覆盖全部旧消息。

公开网络的TLS、操作系统权限、服务运维、原始协议和完整玩法未在此版验证；仅回环开发环境。

## 可选有限显示描述符

`BusinessActorState.PresentationStation`为可空输出，只在既有本人CanContact谓词成立时给出固定`Id/Version/ConfigurationSha256`。没有新的输入opcode。客户端核验版本化NEW配置后显示原素材锚点，点击仍用NpcOpen/NpcChoose；权威GS地图/坐标/角色状态未修改。旧端可忽略该可选字段。详见[站点桥](STATION_PRESENTATION.md)。
