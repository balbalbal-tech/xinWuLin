# 6ab104 创建后字段与限期

`BindReached6ab2f7` 仅用于已经到达原函数非空创建结果分支的明确对象。它不调用 4cb242/4ca9f6、不复现冻结 NPC 构造、不判断或声称完成世界登记。创建参数 0x10 不是最终 NPC kind。

顺序与原代码一致：原 caster GUID→新对象 EC；原 caster index→E8；原先取出的32字节名称按 strncpy 语义写 AC..CB，首 NUL 后补零，再显式清 CB；目标坐标写98/9C；捕获 global frame1C；原 skill 虚槽20 selector14(level,原caster)；最后写1840=wrap32(frame+18*duration)，返回1。frame 在 selector 调用前捕获，不因回调变化重新读取；负 duration 和整数溢出不自行夹紧。

NEW 输入安全门要求非空、32字节且末字节NUL的原名称缓冲。这是上游已验证表读取域，不是原函数额外检查。测试 owner 是可变字节存储，不把初始填充或测试 GUID、frame、duration 冒称 live NPC 数据。异常保留之前的已完成写入，不回滚、不伪造成功。

测试组合上一片段的真实原 npcs.txt 物理行/名称读取，再对明确的测试 owner 执行本段；逐字节检查未涉及字段不变，覆盖负值/溢出、内嵌NUL、selector修改frame与抛异常。仅写字段，不执行后续到期回收或 phase1 调用。

来源复用前一子功能独立核验的完整6ab104 696 bytes（SHA256 b4d63d0621d4a1a314484596aeb624682264ee1ee53f5d3625afae33c1d3a298），本段6ab2f7..6ab3b3。原资源与三个完整体 pins 见 ../missile-npc-template-row-execution-20261108/SOURCE_PINS.json。无冻结脚本、被冻结提交或内容被引入。

原 guard 验证 exit0，3.01 秒，无警告/错误或 guard 触发。检查数量及资源记录见 build.txt 和 build.txt.result.json。
