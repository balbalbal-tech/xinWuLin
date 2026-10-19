# 大乘如来心法 GS30 / mobile11045：原配置与独立贡献模块

当前独立模块已实际首编0错误/0警告及24项纯检查自然exit0。此模块没有接到实际角色、Host命令、学习、保存或网络；不能据此说角色已获得被动。

## 选择和来源
- 原30/L1仅三条STATE：state_life_max_percent_add Z5、state_neili_max_point_add Z10、state_accuracy_point_increase Z20。无COST/DAMAGE，缺失成本保null，不说MP0施法。原GS Type3/WeaponLimit40，mobile静态层不构成学习或装备准入。
- 原29舍身诀包含突进、反弹、受击等状态，当前现模块不足以完整执行；不把通用移动解码拼成突进。
- Lua原件固定GS提交5988037fa7f800370581c30c23d3b12a37655a9c，1127B/OIDa923f1aee6aa94532f7fc2d0ad1ee070b8b3abbc/SHAf35875b6ae08f616448a56833a65ab01dd20fac9c15575cc2fc0c97832f2ec7b。隔离Lua5.5仅读取配置字符串，不调用原状态/角色上下文。
- Reader仅exact30/L1原件获得STATE三项+slot4终止。原172的BASE五项+slot6与其它域的两项+slot3不放宽。不截断第三条命中属性。

## 明确NEW贡献功能
- 仅已知baseline，未知输入拒绝。+5%生命上限采用base+floor(base*5/100)，+10内力上限、+20命中为NEW聚合适配，未声称恢复原native状态槽或HP/命中重算函数。
- 创建时未选中。选取永远基于不含本被动的baseline重算，重复选取不叠加、不涨revision；提供新的装备/角色baseline必须显式Rebase，不能把上次增强结果当新baseline。
- 选取不免费回血/回蓝；移除或缩小上限仅clamp当前资源。HP0保持0，不代死亡/复活流程。幂等退役清贡献，旧character/generation/revision拒绝。cold只校验与投影，不重新施加增量。
- 计算完全纯、返回immutable proposal；无save/world writer。调用方将来必须验证baseline来源并把proposal与实际metric资源CAS/wholecommit同事务提交。模块本身不能授权学习或修改真实装备。

## 当前真实接入缺口
- PlayerBaseAttributePrefix明确仅五属性前缀，后续原HP/MP重算未闭；1228模块只原回生两槽，不可冒作30状态执行器。
- 当前Root存档/StageAccept仍精确MaxMp100，fresh角色HP/MaxHp100；Root命中为独立NEW Hit100/Dodge0并写入定义/trace。不能只改属性面板或把+20静默计入已封算术。
- live后继需明确选择/移除契约、已学习来源、baseline排除本贡献、死亡/换图/重登、资源上限CAS及精确新配置身份，再由现82/85显示服务器值。当前未加新profile、菜单或伤害目录项。

## 有限验证计划
新tiny直接链接真实reader、typed配置、贡献模块和现Lua桥，实际预期9输入；原30、helper和原172均逐SHA锁。24项涵盖原3记录、未知/篡改/截断拒绝、旧172边界、选取/移除/clamp、重算不叠加、死0、owner代次、退役/cold和有限域。只验证独立模块，不冒Host/TCP或GUI验收。

## 实际有限结果
- 1项目/9真实输入，首build0/0，2.47s；pure24自然exit0，POST21逐SHA零漂移。原30三个STATE、旧172五BASE、纯贡献生命周期与冷读都已执行。
- 日志：work/mobile-dacheng-passive/validation/first/{build.log,build.exit,pure.log,pure.exit,BUILD_INPUTS.json,POST_READBACK.json}。独立读回recovery/DACHENG_PASSIVE_INDEPENDENT_READBACK.json（a46a50c4810944317d5c505064030061d2d7322b47d67de5fa4d620cf1a743f9）。
- 没有Host/TCP/GUI或实际角色属性接入，原值与NEW聚合/移除clamp边界仍如上。
