# Player8731c 有限初始化

固定GS静态证据复用 player-counter-lifecycle-study：KPlayer ctor FDE4d9010..4da29c在4d964d明确写DWORD P+8731c=-1；cleanup FDE4db5de..4dbf5c在4db6e4也写-1。checker-owner reset4dacd6自身没有该写入。

本批在现owned persistent slot每次NEW wrapper准入初始化中写该4字节，属于NEW准入重置策略，不宣称执行整个原constructor/cleanup。已释放旧wrapper仍被原代际守卫拒绝；复用地址清known bitmap后只把支持字段重新标known，邻接未支持字段仍未知。当前值是same-P实际可变存储，不在getter或每tick合成-1。

源4dd146 OfflineLive赋low32(30*fresh targetRate)，4dc7a4..c9 reached tail按fresh读取递减；本批不启OfflineLive、不发包、不调用Player runner、不把计数当wall-clock秒。其它prechecker mandatory依赖保持未就绪。

验证复用现MobileOwnedPlayerPool小测试：初值-1、实际改2、退休复用恢复-1、旧wrapper及未支持邻字段拒绝。

执行：10537自然exit0；实际Host依赖Debug 0 warnings / 0 errors，61项owned storage/lifetime检查PASS。
