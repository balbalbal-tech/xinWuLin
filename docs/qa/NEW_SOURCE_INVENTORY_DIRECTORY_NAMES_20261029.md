# 只读背包来源名称增量

仅对已完整验证、同owner库存快照中的明确 `NEW-mobile-item-v1:<canonical itemTypeID>` 成员，显示来源物品名称与数量。其他键仍为普通Label原文；不把字符串解释成路径或BBCode。不发放物品，不装备/使用/丢弃，不改变数量、格子或货币；目录不等于玩家拥有物品。31509兔尾、34546窝头来自原worlddb；1011/1084同名仍为两个来源类型；超过源stack的数量不截断，源stack0不推测为无限或可操作。

验证：目录组件44、投影实际源码41分别通过；统一NPC/static/UI完整Client1253产品+SDK3=1256、9资源编译0警告0错误。真实Godot headless View86在1440×900/1280×720/1920×1080实际PASS13.899s，使用受控完整快照，四实际DLL前后核对、零ctex、日志无错误；包含未知/空包、混合6行5映射、同名不同ID、quantity原样、刷新/拒绝/超时、换owner与关闭不穿透。

此结果不是实际服务器非空发放/装备、Main非空物品流程、Windows或栅格视觉验收。此前真正Main22+wire/root63只证明服务器真实空背包，与本86不合并为一次运行。新增repo-relative纯项目已实际重放41检查，3.248s通过；原Program和86原生probe字节未变。此重放使用原96MiB启动/64MiB预留程序守卫，调度方512MiB预留更正在终态后到达，未冒称本次执行了新512守卫，也未为标签重复运行。原生fixture项目参数化包装未另重跑，原86运行证据范围不扩大。

图标Control/cache仅存在于测试组合编译的未接线seam，不包含在本产品增量，不能宣称图标已显示。原UISprite奇数logical size补像素（31570为80×79）与NEW aspect-fit差异仍未完成native图案验收。

实际回归Client SHA f9f83ac629ecda8fe2a29058ae8d7200035348a3de2a8011950ec3f1938c770e，Shared SHA640eaacf910e73bc2042709e20108f1b1e84d9228a4d65c49505873c06dbbe95。该产物含另路候选模型，不能据名称View通过宣称模型全部完成；最终应继承新的无人工scope模型图再整体验证。
