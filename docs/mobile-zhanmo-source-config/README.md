# GS24 斩魔原配置与 typed X 因子

独立 source-only 小批。复用既有 NEW 隔离 Lua5.5.1 bridge，原 helper 与1262B GB18030脚本精确保留。新增 ReadZhanmo 只准24/L1，不扩大旧Tumo/Wubu入口。读取原两base行、MP2、damage_life及damage_add_enmity_p完整五记录；不执行命名魔法、子160、状态、仇恨、投射物或HP。

原L1主根为 `damage_life,0,0,0,0,0,0,0,180,0,0,0,20,0,100,100`。新typed parser精确检查全记录/15项，复用TrainingArithmetic.Factor/Probability；必须由调用方明确提供Known Attack、Weapon、有效等级差，未知拒绝。X180是实际物攻乘180/100并按源截断，不能作为固定180。Weapon系数F0仍不等于原采样器无需抽样；本批根本不抽样。第二enmity行保留作源数据，不合入HP。

斩魔mobile11036和旧屠魔mobile1038不同。原UseRange144、skill_cast_interval18/Burst18只静态来源数值，不推单位；本批不定义施法阶段。下一实际战斗的真实刀投影/双RNG/MP2/receipt/healthlease由独立联合批接线，当前未声称可施法或原完整机制。

## 验证状态

实际验证已完成：MobileZhanmoSourceConfig 实际求值1项目/11源码项目及Lua输入，首build自然0、0警告/0错误（2.49s）；随后纯8项自然0。精确链接生产reader/typed parser/旧factor与TrainingArithmetic。原Lua通过既有隔离Lua5.5.1 bridge实际查询，主记录/MP2/两旧根与未知/篡改拒绝均过；未运行Host/Godot/TCP。既有native及11输入/7候选/外部配置后核22项零差。未重建native。

## 来源

固定GS commit5988037fa7f800370581c30c23d3b12a37655a9c，原路径script/skill/少林俗家/斩魔刀法.lua。OID与SHA见SOURCE_PINS。连接器曾UTF8转码，严格逆回GB18030后原Git blob OID精确成立，原响应和恢复proof已保独立来源目录。原helper/旧两根继续由各已封来源固定；这是服务端规则身份要求，不是客户端外观运行hash闸。
