# 技能语义静态研究 2026-10-13

本批归档七招技能语义初审，以及2438魇蛊、2439麒麟蛊、2440踏影蛊的客户端输入与原GS静态范围证据。只包含研究文档和必要的参数／地址／来源数据，没有新增运行实现，没有执行原GS，也没有新增或汇总任何runtime通过计数。

## 当前停止边界

后续[范围几何复核](area-geometry.md)是最新研究结论：三招原版中心、最终半径与单位、开闭边界、目标上限0的含义、实际敌我过滤和稳定排序仍未闭合，范围执行保持blocked。Unity的FocusEnemies／Circle／[2]与GS的EffectRadius=1不能互换；effectMaxCount=1不等于最多命中一个敌人。等级Lua仍可能覆盖模板。

[七招初审](seven-skill-semantics.md)保留当时提出的NEW范围原语等下一步建议。这些是历史建议，不是已经实施或验收的功能；本批不实施任何新范围执行器，也不把后续独立评估的状态或未来结果写入研究结论。

## 阅读顺序

1. [范围几何复核](area-geometry.md)：最新结论及逐问题证据缺口。
2. [客户端证据](client-evidence.md)：普通施法输入、主目标选择、VFX与效果目标范围的区别。
3. [原GS静态证据](gs-static-evidence.md)：字段加载、Lua覆盖、双半径读序与命令提交边界。
4. [七招初审](seven-skill-semantics.md)：七根技能原模板、脚本／状态／子链需求及历史建议。

## 数据与出处

- [skill-parameters.json](skill-parameters.json)：七根完整Unity模板与UI内容；保留原审查已有的效果名称／默认阶段时刻注释；六表静态解码校验与去重后的补充行。
- [gs-skill-rows.json](gs-skill-rows.json)：七根和四个Next／Sub节点共11条原GS行。原字段保留字符串类型、空值和原游戏脚本路径。
- [resource-evidence.json](resource-evidence.json)：七招动画／音频静态身份及原先已有的验证限制。仅改变获取位置的表达，资源值和结论未改变。
- [gs-address-evidence.json](gs-address-evidence.json)：关键字符串引用、注册表、偏移、函数区间及未随附反汇编的哈希。通用能力不证明具体技能行为。
- [source-provenance.json](source-provenance.json)：固定仓库路径／版本／blob与SHA256、外部二进制身份、有限检索边界。
- [MANIFEST.json](MANIFEST.json)：原研究文件身份、逐输出转换说明和输出SHA256。清单不对自身计算哈希；其中的内容计数／字节数明确排除清单自身。

原GS ELF／skills.txt、Unity客户端／worlddb、重建xinWuLin主线属于不同来源与版本。它们的枚举、协议、时间单位、坐标尺度不能因数字相同而互相解释。所引主线快照固定为24bc4da8b06ef4e0707d2112c78aab81e701fa9f，只表示原研究时点，不声称它是阅读时最新主线。

没有附带完整ELF、SQLite索引、worlddb、原skills.txt全表、客户端源码集、动画／音频字节或反汇编。报告中的这些文件名是原研究定位，不是本包相对文件链接。固定源码可按来源URL定位；原始二进制按哈希识别，不声称本包足以独立重跑全部逆向过程。

## 整理和校验范围

原研究文件未修改。报告只去除环境／内部执行记录、调整附件说明并增加正确互链；参数通过逐字段比对保留，重复的三招摘录与七招数据一致。客户端原blob SHA1与LF规范化读回SHA256分别记录，不能混用。37个归档的文件名检索和有限树／索引检索不等于全仓库Lua不存在证明。

本批校验覆盖JSON解析、原参数逐字段一致性、固定来源身份、相对链接、内容哈希与私有路径扫描。它们是文档完整性检查，不是技能行为测试。
