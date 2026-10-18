# 达摩31 / Next172原配置与第一主根typed factor

只读固定原GS Lua，经既有Lua5.5隔离桥取原字符串。无伤害、眩晕、子链、移动、MP或HP写入，也未把本批当当前可玩技能。

- 原31/L1 → mobile11038 达摩武经：MP14、damage_life X120/PB20/PX100，精确2记录。GS Type1/DamageType0/Series7；WeaponLimit40、mobile weaponMask80分域记录。
- 独立Next172：5条BASE（两个子概率0、两个子factor0、effect_persist_time2）＋damage_life X140/PB20/PX100＋state_vertigo概率X15，精确7记录。COST空保null，不当免费技能。原Next/wait18不因子173/174概率0消失。
- 当前其他入口/类别仍3槽含终止；仅匹配固定172/L1/原SHA的BASE允许6槽，实际读完5条再观察终止，不能截断或全局任意放宽。VM内存/指令/host调用/回包长度限制保留。
- DamoRootFactor只有31主根因子入口，Known真实攻击/武器/有效等级差缺任一即拒；沿TrainingArithmetic整数因子/概率。attack25/51对应raw30/61，不是固定120。172仅精确配置验证，不提供执行器。
- GS真戒刀来源(0,3,53)的Detail3与既有WeaponAllowed位8对应，40&8=8；普通原native权限全链不由此推定，未改新手、门派、学习或当前装备资格。本源批不授live权限。
- 原range200/cooldown108/NextWait18/missile59wait6不推单位；mobile阶段[0,466,400,433]、Ready1300/.8及末键1.3000001s分列。服务器新时钟未在本源批决定。

## 验证

2026-10-18，独立tiny首次实际求值1项目/19输入；首build0错误/0警告，2.40秒，exit0。前24断言原样保留＋8组新31/172检查，合计32全部通过，pure自然exit0。实际私有Lua桥读出31两条及172完整七条，包含全部五BASE和精确state_vertigo末概率15；空COST仍null。Known攻击25/51得到raw30/61，未知/篡改/错ID等级/源字节/重复读取边界均通过。

19实际输入＋8候选＋native/外部配置共31项后核零漂移；生产与测试零运行修。原受测README/首次日志保留，最终仅此文档后像交整合。BUILD_INPUTS SHA a6d3368da4cc72a9c6c014689e0bf7f8480b764c4ffe0cb0a29fd246597c7c89；完整逐输入和日志见作者FINAL_VALIDATION_RECEIPT。

没有Host/TCP/Godot，也没有伤害、子链、眩晕、MP/HP写入或RNG抽样；这是真实只读源验证，不是技能live验收。原Lua完整size/OID/SHA见SOURCE_PINS。
