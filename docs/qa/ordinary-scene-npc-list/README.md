# NEW 普通场景人物入口

普通100/204仅列已接纳 World 中 InteractionImplemented 人物。新增列表是本地呈现，不额外查询列表；明确点击“前往并交谈”才复用原 ApproachStarterNpc 及其已有状态查询、靠近与到达后交谈流程，不直接传送或接取/交付。列表不是任务资格；业务现场复核 owner、generation、session、map、位置修订、人物值及当前 HP/ready/pending 门。旧列表不能借新位置发移动。空格沿原停止/取消流程。

验证：NPC 与 Combat 限定源码交叉审通过。联合 Client 类型编译于 2026-11-15 18:40:56.453761 UTC 开始，耗时63.390281秒，原工具与 csc 退出0；1887输入 pins 稳定、无残留进程，stderr空，0 warning/error、12项既有 CS9258 info。联合图还包含其他独立候选，本包仅三生产源。输出 SHA256 30c96ea614bd6627be0d4e91f00c137628ea8c0e4a1197ecc95e08087985ad40，未执行。

未执行 Godot、真实网络或资源 IO；原生布局、键盘、焦点及实际可见性尚未验收。不扩大为旧 Approach/Send 全部同步回调安全证明。
