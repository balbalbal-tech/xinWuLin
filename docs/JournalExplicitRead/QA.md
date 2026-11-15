# NEW 普通任务日志显式重新读取

日志新增“重新读取任务记录”，一次点击复用原 StateRequest、新请求号和读取权限；不关闭重开、不自动移动、交谈、接取或提交。F6 原开关、283 独立日志及任务资格不变。

源码核查：登记 pending 后原 busy 禁止重复点击；成功回包仍精确匹配请求与 owner，UI 回调后逐次验证 ReplyCurrent。失败或5秒超时沿原关闭退休，日志超时明确提示 F6 重开；关闭/换角色后的旧回包不能重开后继面板，等待期间 Changed 不消费请求。旧按钮受 panel/render/owner/revision 与业务 displayed-state 双重检查，下次绑定先验证当前所有权才退休旧按钮。

本地筛选、搜索及滚动沿既有新快照重绘保留；原选中任务不再存在时清选择，不以旧选择授予操作权限。

生产范围：client/UI/GameUi.TaskJournal.cs、client/Business/BusinessMain.TaskJournal.cs、client/Business/BusinessMain.StarterStory.cs。限定源码交叉审通过。2026-11-15 21:10:46 UTC 开始的联合 Client 类型编译成功，耗时73.259秒；1899输入校验稳定，0错误/警告，仅12条既有CS9258信息。编译图SHA256：3ef43d9d0f6a2b47d1e54a2c0e60cae2ac6d563b46ca74e2ec48152e693f093b。产物SHA256：e3612ee29dedc86ae89a19e5234e679a3a59365ba391c9faadc590b885db9329，未执行。未运行原生UI、服务器或真实任务，按钮布局与焦点未原生验收。
