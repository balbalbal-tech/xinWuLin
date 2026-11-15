# 新明确 Move 替代旧未发送 Stop

仅在新 Move 通过前置准入并登记 generic 请求、进入 Track 时清旧排队 Stop，且在 UI 回调之前。前置拒发不清，回调中新 Stop 保留；不删除已发 pending，不改 Path、死亡门、服务器停止语义或回包处理。

这不是发送成功时点：Track 早于 UI 回调和 SendAsync；零字节拒写、等待锁取消或连接代变化仍沿原 pending 未知/断线恢复流程。源码证实旧失败终态后的排队标记可能影响后继 Move，未声称原生复现。

验证：NPC、Combat 限定源码交叉审通过。联合 Client 类型编译于 2026-11-15 18:37:59.941527 UTC 开始，耗时 61.560271 秒，原工具和 csc 退出 0；1885 pins 稳定，无残留进程，stderr 空，0 warning/error、12 项既有 CS9258 info。联合图另含任务279独立候选，本包仅一生产源。输出 SHA256 a75d42b96418c0dac33b63a54c3a8eafe0666521ef5d2875c9444b28ef0069a3，未执行。无 Godot、真实网络或原生键鼠验收；不扩大为原 Send 全部同步重入已验证。
