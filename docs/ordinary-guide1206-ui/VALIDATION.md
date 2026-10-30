# Guide1206 原界面验证

- 完整 Client Rebuild：109.49 秒，0 warning / 0 error；最高进程 RSS 3,284,688 KiB，均在原预算内。
- 原 Godot native 67 PASS，7.02 秒，无 engine ERROR。使用完整 Client 内实际新 view、原 TaskForm/DialogueForm、真实鼠标输入。
- 7 页逐次来源文字与 unity_source_text 一致；逐页显式 ACK、无自动 ACK、等待中不可重复、确认短标签全部宽度合格。
- Accept/ACK/Submit/Close 15 次原按钮点击均通过 _UnhandledInput 鼠标 press 哨兵：不会把该按下事件交给地面输入。最终 Main 仍应独立核对实际命令日志。
- 默认关闭/错误 paired identity 不发包；七 ACK 后 Active 显示 XP270 不变；仅 verifier Submit 回执显示920（delta650）；没有客户端 Visit、自动 Submit 或本地奖。
- 执行/ACK 在途关闭后重开与同 owner Bind 不解未知锁。
- 缺 TaskForm 可仅退役呈现并恢复；缺 DialogueForm 不 ACK；无效 owner 加缺资源仍抛协议错误。

服务器 replies 为明确合成的 component fixture，不冒充真实 Main/Host/Store 验收。初轮52 PASS也保留本地；最终67额外覆盖15次地面输入穿透负测。产品源未变。

完整编译的七项新增输入和 Client SHA 见 SOURCES.json。两新 UI 未在 Main/default 注册；需与 server/adapter/Main 成对发布，最终完整1204→1205→1206真实链路由 replay lane 负责。
