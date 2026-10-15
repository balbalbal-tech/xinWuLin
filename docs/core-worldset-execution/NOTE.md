# Core → WorldSet 执行入口

第一步仅将 KCoreServerShell 的具体 KSubWorldSet 构造依赖改为 ICoreWorldSet，现 KSubWorldSet 实现接口。原 MsgLoop→MainLoop 顺序、accepted frame计数和现Host EMPTY world行为均保持。构造函数二进制签名改变，消费程序集需重建；本批直接编译真实 BusinessHost 调用点。

目的：后续原WorldSet coordinator可以在Core内部67b668/67b698边界被调用，不能在Breathe返回后追加raw24冒原时机。接口不是原WorldSet完整恢复，也没有默认空服务provider。

## raw24接线事实与下一实施边界

固定GS `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。已有 WorldSetTime24.SampleAt6e8251 精确实现fresh global+1c读、frame&15门、time(NULL)full64、fresh global地址后低32写+24。其值是秒样本，不是frame或毫秒。Region Player阶段另取一次full64 time(NULL)，不得合并。

已有 WorldSet完整FDE6e7f4e..6e8743证据确定前置：九timing槽清零→clock基线→Player pool next/find与每Player native60通知→4f2fdc/c3aa84→计数器172c4c/172c48→AntiPlug配置/可选文件操作→mission6eeb1e→raw24→localtime及两业务回调→activeRegionCount清零→world遍历→尾服务。异常留下已写prefix，不伪造回滚。

可复用：native60 notifier、WorldSetTime24 sampler、callbackmemory接口、Region Player有序遍历。当前 TimeProvider.GetUtcNow().ToUnixTimeSeconds() 可以作为明确NEW宿主的秒时钟provider，但不能证明原已到达sample点或初始化raw24。未采样不得默认0。

仍缺真实实例：全Player pool next/find语义、global/config计数字段、AntiPlug配置及条件副作用、mission/service回调、localtime业务接受者、world动态数组及原exact-zero三清理、尾服务。现KSubWorldSet把world返回值相加，不能当作原完整WorldSet。下一coordinator须先取得这些mandatory实例/字段，或者明确拒绝不支持分支；不能仅塞一组空callback。

Host真实Region仍由既有NEW mobile顺序调度；本批没有启用原WorldSet或raw24。后续真正替换时才能把Region调度放入合适的原coordinator继续位置，并保留Portal在所有Visit之后的现生命周期约束。

验证：2026-10-15 session66469 自然退出0，真实 Jianxia2.BusinessHost Debug 编译零警告/错误（含原Host构造调用点）。无运行时启用声明。
