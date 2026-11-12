# 实际收据验证正例：12项通过（2026-11-12）

真实离线 restore/build/fixture 均 exit0。完整86项目生产依赖编译通过，0 warnings/0 errors；实际运行只启动小型测试程序，不启动 Host。

已验证：受控35+39内存收据图经实际成长/owner/ValidateSkill/Wenshu前缀链，通过 Read39=true；整状态只读；合法无技能/仅35返回false；代际、前缀哈希、联系对象代际和余额篡改均按精确错误拒绝。实际 bool 进入纯投影的 Verified 也已覆盖。

未验证：Capture=Verified、真实鉴权/注册身份、已挣得或已保存/提交的学习事务、Store持久化、施放/补气/装备正例，以及 Host Main/TCP/Lua/native/Godot。纯fixture中的完成任务位和收据不冒充真实游戏接受结果。

第一次r2在任何SDK子进程启动前因不可变源目录新增Python派生缓存而停止，失败记录保留。仅该缓存获准隔离，原412源码内容未变。r3为新输出/新attempt，并保护旧失败及隔离证据；不是覆写失败重跑历史。

实际运行171.292秒，采样进程树含supervisor峰值RSS1,698,410,496字节。完整实际stdout、MSBuild binlog和exec/poll已归档并由RESULT.json哈希绑定；此目录保留可扫描的实际12项输出。编译/清理/资源限额边界详见RESULT.json。
