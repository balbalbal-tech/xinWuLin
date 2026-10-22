# 原始技能字节驱动的现有棍枪字段

本轮仅处理现有116、722在L1的MP成本与原Lua字节SHA。258兼容JSON不再包含cost或sourceSha256；生成器拒绝重新添加这两个手写字段。NEW时间、冷却、装备、身份及协议留在兼容层，不从原GS数据臆造。

原字节已存在于重建仓库 server-business/Online/CombatSkills/Resources/root-weapons/116.lua（1502字节）、722.lua（1173字节）与native/skillfunctions.lua（7016字节）。既有RootWeaponSourceConfig对长度/SHA锁定，再经受限Lua桥查询真实SKILL_LEVEL_COST_ATTRIB记录。新exporter从返回原记录解析cost_mana_point数值并计算实际字节SHA，输出确定性的weapon-source.generated投影。没有执行GS二进制、原服务或游戏行为；Lua访问仍限于既有私有桥、内存及指令预算。

链路：python3 tools/update_weapon_definitions.py --dotnet /path/to/dotnet，依次构建源码读取器、运行原Lua、导出只读投影、合并兼容字段并生成C#；--check逐字拒绝原数据投影或C#过期。单独generate_weapon_definitions.py --check只检查投影到C#，不能代替完整来源检查。

上游来源已经实际树核验：balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c，script树5319ec7381b0392c9d400caf8fd8d064961db646未截断。116对应script/skill/丐帮污衣/驱蛇棍法.lua，722对应script/skill/杨门枪骑/杨家破风枪.lua，helper对应script/skill/skillfunctions.lua。逐文件由本地原字节加Git blob header计算SHA1，与上游树实际blob及size完全匹配；同时记录SHA256。确切映射在config/player-root-weapon-source.provenance.json。不读取GS日志/存档/凭据，不运行二进制。本候选基线为正式258 commit c6d566e3c75467945078fa9383f5c78bb7a70291、tree 560e19c41560584c854a14a99b5e5f6aab562212，未改变任何冻结catalog21记录或摘要。

原来源读取器仍严格仅允许这两技能L1/原MP3；本轮去掉的是兼容JSON重复权威，不是放宽原成本或开放新技能。隔离测试变更投影成本仅证明生成器消费来源字段，不进入生产。黄金快照必须与258逐字一致，后续同机制新技能仍需新版本来源与授权。
