# 普通升级：同页换选与关闭重开的生命周期边界

原版客户端固定源：balbalbal-tech/jian2Code @ 28a9d045635b830e32b03ef55364de13c1c4f6d8。承接已发布 e3fa5d681e92d7a7c24ebd8d7431ef2f99bb5491。仅静态源证据；未执行原引擎或 NEW，不修改协议、不宣称漏洞。正式 blob/行链接见 evidence.json。

## 新闭合的源码边

- 普通关闭不是一律销毁。JinJiePage → TableForm → AnimationForm → Form 完整继承链没有 ForceDestory 覆盖，Form 205–207 默认 false。TableForm 根页关闭经 OnExit 到 AnimationForm.Close（51–78、101–124）；有退出动画时 OnClose/RemoveForm 可延迟到完成回调（AnimationForm 98–105、155–174）。按下关闭不等于已经入缓存。
- FormManager.RemoveForm 调 ObjectBundleRef.RemoveGameObject 再禁用对象（182–194）。缓存已有数量 >10 时立即销毁，否则入缓存，非应用退出时移到 CacheRoot/禁用（ObjectBundleRef 57–71）。ClearCacheForm/ClearAllForms 与 UnLoadCache/UnLoadAsset 是另外的销毁分支（FormManager 123–150；ObjectBundleRef 16–54）。
- 再次 GetFreeInCache 从同名缓存 LIFO 取回未空 GameObject；已有 FormBehaviour 时直接返回 component.Form（FormManager 197–237；ObjectBundleRef 73–108；FormBehaviour 50–84）。所以关闭完成、未清缓存/超容量销毁、同名对象未被别处先取走时，同页实例复用有源码支持，但不保证所有重开均复用。
- JinJiePage.OnOpen/OnClose（292–332）不重置 mCurId，也无本地 RPC 取消。字段仅在620、657、681赋值；普通升级719发包读取，722成功回调再读取捕获实例字段。仅关闭重开且未再次赋值，不足以推出另一技能ID。

## 两条不同的可测试路径

1. **同页 A→B：** A418发送后，回执前由另一学习/升级入口写B，再执行A成功回调。只点选已学技能不等于写B。该路径不依赖缓存，真实输入可达性/锁/调度仍未执行验证。
2. **关闭重开 A→B：** 在上述缓存复用条件下，完成关闭，取回同一实例，另一入口写B；若A协程继续且成功回调执行，仍读取该复用实例字段。这不等于旧委托自动绑定新建页，新建分支不可混称。

## 仍缺最小闭包

GameSession 712–722 使用 X0.StartCoroutine，不是显式 JinJiePage.StartCoroutine。定向读取 X0.cs、CodeShare/X0.cs 均404；CodeMain/CodeHotfix/CodeShare目录的文件名核查未定位定义，Session.cs 也未提供定义。这是本轮未定位，不是不存在。还缺 **X0.StartCoroutine 定义、宿主创建/停用/销毁、StopAllCoroutines 或等效取消调用边**，因此不能保证关页后协程继续或取消。

RPCSession.OnDisconnected → InterruptAllRPCRequests（20–25、74–80）将仍在字典中的 waiter.err 设2并清字典；WaitRPCPacketResp 11–31遇错误/超时结束；GameSession 687–723成功回调要求运输错误0及响应体结果0。但 OnRPCReply 64–71已移出字典的 waiter 不受随后中断遍历覆盖。因此“先收成功包、后断线、再恢复协程”不能仅由这段代码推断取消，仍缺实际连接断线分发和协程调度顺序；没有跨连接污染实测结论。

## 下一最小测试（均未运行）

- 同页记录A418载荷、B入口后的字段、A回调传入 LevelupOneSpellLearnInfo 的ID，并以仅换选已学技能作负对照。
- 补足X0宿主证据后，记录动画关闭完成及缓存取回的对象身份；重开写B再释放A回执。清缓存后新建实例另作对照，不混入同实例分支。
- 分别令断线发生在 OnRPCReply 前、OnRPCReply 后但协程恢复前，检查业务成功回调是否触发。只描述客户端回调，不推导服务器事务/回滚或 NEW 应修改协议。
