# 原46/11046 L1：ProgressStage 原行仍缺，缺口已精确到关联键

## 本轮结果

现存本地原表导出/恢复记录没有找到能逐行核验 `ProgressStage`、`UiSpecial` 的11046 L1关联记录。没有启动SDK、Lua或引擎，没有下载大包，没有修改生产。此为**有范围的未找到**，不是原记录不存在，也不是字段为0。

已从官方 `cc5f8847` 核验 `shared/MobileWorldProtocol/MobileFuhuTiming.cs`（blob15422da1b9dadc84f8d0e0fd74325f651d17fb9a）与 `docs/mobile-fuhu-root/LEDGER_SOURCE_PINS.json`（blob6c92de90d1f51dfe3253bf892dbc96e74790e874）：历史绑定明确 source46 / display11046 / L1，保存阶段633/0/433/0及原worlddb SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`。它们是已保存来源声明/当前常量，不是本次重新读出原数据库行；没有ProgressStage/UiSpecial值。

本地既有 `Fuhu/Source/fuhu-source.json` 则记录11046、动画 `skill_sl_2001_m1`、键尾1.0666667秒、serialized StopTime1秒等表现导出。其用途是动画曲线，不含目标表行，不能从动作号2001、GS46或11046猜出cast表键。633ms、动画尾时间与NEW正常停止下限也不能互相替代。

## 为什么不能直接查 auto_Spell_Cast[11046]

固定原 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` 已核：

- `Spell_Cast.cs`：表名是auto_Spell_Cast，键是独立 `id`；列包括animIdChant/animIdGo、readyTime/chantTime/channelTime/goTime、UiSpecial及ProgressStage，实际LoadFromBuffer消费这些字段。
- `SpellMgr.cs:37–70`：从技能等级记录的 `spellCastID` 取tblSpellCast，**不是直接拿spellID当castID**。
- `SpellLevelArgs.cs:51–73,167–185`：无spellLevelScript才按既有等级列表选择；有脚本则clone并填充阶段等，misc还可能改spellCastID并重新取sciInfo。未核11046的script字段前，不能假设静态默认行即L1最终记录，也不需要为查证而先运行Lua。

因此最小恢复材料是同hash worlddb的：11046 SpellInfo（含spellLevelScript）、对应L1 SpellLevelInfo（含spellCastID/阶段数组），以及由该castID选出的auto_Spell_Cast完整行。若脚本非空，另需既有L1解析记录或原脚本的只读内容与影响字段证据。需要每行表名、键/关联值、原字节定位或可信导出校验与解码版本，不接受手写几个期望值。

## 与原消息/显示链的对应限度

前一读条报告已核193/194/195→SpellExhibitionMgr→ShowAll→PlayUI：非零ProgressStage选择 `ProgressStage-1` 对应阶段，未配置时默认Chant；PlayUI的一般显示时间来自当次消息mAnimTime且须至少100ms，UiSpecial控制文字模板。这与原MainWindow空OnStartChant方法是不同入口。

目前能确认NEW的11046采用633/0/433分阶段值和193起条，但不能确定原11046 L1的ProgressStage究竟选择哪一阶段，不能据此判定NEW46起条已原版等价或有显示错误。客户端配置即便补齐，也不证明原GS实际发帧、网络延迟、实际动画完成或学习/扣费权限。

## 检索范围与下一步

定向检查了现存FuhuSource/曲线导出、mobile-fuhu-root来源记录、MobileFuhuTiming、恢复目录中的worlddb及spell_cast命名资料；战斗资料持有方也没有额外原行解码记录。原资源目录只读元数据查询遇到1000条列表截断，不能由列表未见worlddb认定远端不存在；未继续盲扫或下载。

当前待补的是上述**原行与关联证明**，不是新的编译窗口。若另一个已保存导出含这些行，先逐字复用并核hash；若必须取新大包/运行解码，先单独说明文件、大小、解码器和预算。原两个读条文档冻结不改，本补件不会给UI正在做的逐槽提示修复添加范围。
