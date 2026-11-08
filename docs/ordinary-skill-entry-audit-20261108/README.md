# 普通技能入口、来源配置和Host调用的分界

main基线 `b40e2c87871573553ad2340f415fc12a3b67d7a2`。这是静态审计，不修改UI、武器、技能或存档。

## 真实普通入口

普通BAT传入configured-world参数后，`BusinessMain._Ready`创建NewConfiguredWorldMain并return，关闭原BusinessMain处理。因此旧BusinessMain里的生活技能页、CombatTest技能栏或独立技能同步不能自动视为普通入口已开放。

普通SourceHud先禁用全部保留按钮，然后只绑定地图、手动升级、背包、人物和任务日志等具体功能；SourceHud接线注释明确equipped-skill wire absent。它保留图标不构成技能能力。当前可用的是单独的“NEW 徒手 · 非原版技能栏”普通攻击按钮/快捷键1。

普通`NewConfiguredAll31Attack`请求含目标EntityId/Generation/TargetRevision、地图epoch/revision、请求序号及可选RuntimePoseRevision，**没有SkillId或SkillLevel字段**。Host确实将该请求分发到all31.Attack，普通ManualLevel session调用当前目标的core.Attack/AttackAtRuntimePose。此结论限这个请求与入口；不否认其他协议有技能字段或其他模式已有学习/施法。

## 来源配置存在，不代表学习/施放授权

主Host项目确实嵌入`config/skill-configuration/all-source-skills.v1.json.gz`，SourceSkillConfiguration.Current的LoadEmbedded会校验并发布Coverage，不是未使用的文档。实际解包统计：2895 master rows、1245 learn-list rows、733 root candidates、512 derived stages、26 configured cost records。

但文件明确authority=source-config-coverage-only-not-runtime-admission、runtimeAdmissionChanged=false。这些是数据覆盖，不是普通角色已学2895技能、普通入口支持1245次施法或已恢复26种完整耗费。当前普通攻击wire并不读取玩家选择的来源skill/level。

配置内来源元数据为gs@5988037fa7f800370581c30c23d3b12a37655a9c的settings/skill/skills.txt，blob 965d2b04a914b5aa486dfa7ddb920beb4487b56d；本轮只核验仓库配置及嵌入消费源码，未重新读取外部原始资源。

旧生活技能页也不是缺失：main的`docs/original-skill-journal/README.md`记录既有F5/skill HUD进入crafting，生活页仅投影被接受的服务端生活技能。它明确不添加combat ownership/active-skill grants。后续应设计普通同角色owner/lease上的能力协商与分类协议，不能把旧生活技能兼容ID直接映射成普通战斗skill ID，也不应重做已存在的旧页面。

## 可直接交给战斗路的文案差距

普通攻击tooltip还写“没有技能学习、装备授予或原版公式。”前两项是此按钮不授予能力的边界；最后一项过于宽泛：当前TrainingDamagePolicy.Capture已经调用NewOrdinarySourceDamagePolicy.Resolve，再调用All31Combat内SourceAligned.PhysicalDamageResolver.Resolve。应说明“NEW普通攻击，非原版技能栏；有界来源伤害计算仍使用NEW输入”，不宜声称完全没有来源公式，也不能改成“原版战斗完整恢复”。本审计不修改生产文案。

精确来源与NEW边界：

- 当前All31 resolver策略为NEW-source-aligned-unarmed-or-owned-projected-type0-v2。源码声明是既有有界来源算术的NEW集成边界，不拥有HP写入、RNG或权限。
- 既存SourceAlignedDamage README将算术沿革定位到xinWuLin@17502e0e9a427ba7d72a082b7e2845aa47b6d9c1的TrainingArithmetic.cs、Recovered_EquipmentAttackSource.cs与BasicAttackSource.cs；tests/source-pins.json保留前两者摘要。本轮仅固定这些已存在记录，不重新执行/验证原GS二进制，也不把旧独立v1模块“尚未激活”的说明当成当前All31 v2未接入。
- 当前普通适配器显式使用NEW基础攻击25、命中100/闪避1、系数10/10、5–95上限，以及多项零防御/五行/暴击/天命输入。目标HP来自当前权威目标；武器贡献另走已拥有实例投影，不在本项重复审计装备源表。
- 种子来自前序root与目标生命的SHA256；外部攻击抽样也为NEW派生值，不是原版全actor或原生双RNG恢复。不能把伤害结算接入当作技能学习/等级/耗费/冷却/效果/持久所有权同时恢复。

## 已发布分支查重及局限

`published-heads.json`来自本轮只读ls-remote的316个heads快照。两条隔离FEATURE分支不读取；对其余314个head逐一只查五条精确入口/协议/伤害文件的Git tree：254组与main相同，60组无这些路径，0缺失对象、0不同版本。脚本复查固定快照，不联网上传或修改分支。

这证明快照中这些路径尚无不同实现，不证明其他文件、入口、未发布工作或稍后提交没有实现。旧生活技能/CombatTest既有能力已明确保留，不能以main未集成推断全项目缺失。

## 验证

`python3 docs/ordinary-skill-entry-audit-20261108/check.py /path/to/repository`输出result.json。固定16个输入文件身份、实际gzip内容/覆盖标识、普通wire字段、真实源码调用边界及已发布heads的五路径身份。输出重复一致；35项均是静态检查，不是学习/施法、网络或Host用例。没有重跑旧报告测试或启动Client/Godot/原GS。
