# 普通训练读取后的角色状态同步

普通移动推进玩家/角色 revision；Movement、Growth、World 更新本身不更新客户端缓存 BusinessActorState。三个现有 Host 仅在 accepted Read 回复后补发既有权威 State：普通反击、死亡训练和手动对练。拒绝读取不进入新增分支。

反击/死亡训练的既有 Process 观察 Fresh 变化并重绘；对练按钮仍采用服务端状态，点击时重新检查当前角色切口。不放宽 Fresh、owner、nonce、HP、额度或物品权限，不创建/恢复训练、不攻击、不复活，不改变已有 mutation、Check 与 cold 处理。State 仍走正常 actor-bound 发送链；既有客户端角色状态呈现可能读取事件，不能称完整链路零请求。

源码审覆盖实际移动生产者、读取回复、角色状态接纳和上述 UI 更新/现场门。联合 Online 类型编译基于此前四入口同步修复，INPUTS 019af63f202154b799904c2854a4298e3ccdc81c1f38d435f5dbb2e37df87e3b：2026-11-15T19:57:57.226679Z 开始，耗时 33.836588 秒；工具与 csc 均退出 0，1,281 个显式输入及选定工具 pins 前后不变，进程组为空、stderr 为空，两条既有 CS9236 info，无 warning/error。DLL SHA-256：c69886a817982dadd48427631dc1051b436b95b6f540d04f85f8f229299c7c23。

产物未执行；未运行真实 Host、Store、客户端、网络或原生 UI，未做存档/联机流程验收。不新增测试夹具，也不声称覆盖所有读取入口。
