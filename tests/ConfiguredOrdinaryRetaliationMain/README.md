# 开发者证据夹具：普通近身反击与原复活界面

玩家继续使用默认 server.bat / client.bat，无需额外测试命令。本目录是开发回归源，不是另一游戏启动模式。

保留本次实际执行的 C#、项目、Godot 场景、24 项精确预声明和透明 TCP 观察/139项审计源码。源码不直接调用 Move/Attack/Revive，不改 HP、位置或存档；通过实际 BusinessMain、原 picker、SubViewport.PushInput 和原按钮。四次伤害必须来自生产 Host 的 Damaged proof。审计第三个可选 save 参数不读取存档，持久根独立后审须另外执行，不能以 wire 审计冒充。

开发环境：.NET8、Godot4.6.3 Mono SDK；app 项目通过相邻 inputs 目录引用同一次完整构建的 Jianxia2.Client.dll / Jianxia2.Shared.dll / MobileWorldProtocol.dll / MobileAttributeProtocol.dll。先仅导入空 fixture，再将当前精确来源 assets 独立复制到 app/assets；禁止符号链接/硬链接/共享inode，禁止复制源后再editor导入。原始PNG加载，不需ctex。不要提交DLL、私有存档、token或运行日志。

运行控制接口：CLICK_MAIN_OUTPUT 指向私有输出目录，CLICK_MAIN_WIRE 指向透明proxy的完整JSONL；客户端通过正式普通Manual参数连接proxy，token只用私有token-file，不能写进日志。proxy接两次串行连接并逐字透传，未知二进制不作JSON解码；输出不含Join token，deathNonce仅hash/长度。实际总driver另受双锁、300秒/2GiB输出、3GiB起始/1GiB储备、engine90秒及进程组RSS守卫约束。此处不发布含私有绝对路径的执行包装；项目/source与实际执行逐字相同，不能将包装说明称重新跑过。

24项expected是原14点击接近攻击回归加10生命/原按钮/复活后Alive重连；139项wire包括原36攻击链。仅fresh map1/source13186，不代表全部地图、原GS平衡、Windows鼠标或栅格截图；此次重连在复活后的Alive状态，不能称本轮伤/死状态重连。
