# 默认怪物 AI 的真实入口与下一依赖

2026-11-10 静态审查；不修改入口、profile 或存档，不运行测试。不把历史 schema11 文档当当前默认 schema14 的完整描述。来源固定于 source-pins.json；原 GS 部分是既有已保全反汇编/证据的复核，不是本轮重跑原程序或重新读取原 ELF。

## 默认已经有的动作

`server.bat:18` 使用 All31Combat/All31SourceMotion/ManualLevel/CharacterDirectory。启动脚本 54 行禁止目录角色混入 Field profile；59–60 行默认传普通 map3/1183 proximity pilot，除显式 DisableOrdinaryProximity。实际普通 owner 是 Host:226–228 的 NewConfiguredManualLevelCombatSession，非 MapScopedFieldCombatSession。

- 普通 Session:135–147：玩家已提交正伤、目标非致死且来源 Eligible 才武装命中反击；同生命重复命中不任意重置。Eligible 要求精确 prototype/model、Monster/creature_spawn、joinCombat、非 undead/方向锁定/静态体且能移动。这些是 NEW 准入，不是恢复原敌对性。
- Host:717–733 在独立普通生命分支执行真实 TickOrdinaryChase 与 TryOrdinaryRetaliation，发布 durable pose 与生命消息，伤害使交互许可退休、死亡清路径。它不受上方普通 respawn Tick 的 stationary 条件约束。
- OrdinaryPose:34 起按来源几何寻路/移动步骤、批次与 scope 门原子保存坐标；普通反击使用最新坐标、距离/视线和实际生命事务，不只是客户端播放动作。
- 默认主动范围仍仅 map3/prototype1183/model4058，6 米检测、500ms 扫描、一次一个、目标和出生点双距离/视线检查。其他怪不能据此宣称默认主动仇恨。
- Proximity:14–22 返位仅允许该 pilot 的单一 proximity 追击者、ReturnEligible、越出生点 leash，使用既有返位路由与持久 pose。普通 Session:131–132 手动命中撤 ReturnEligible。通用受击追击不是通用返位；不自动回血/传送。

## 已发布 Field 改善为什么不等于默认改善

Field V4 启动脚本 228 起要求独立显式 FieldAiV4、已启用 policy 副本和地图9/39/93；默认目录模式明确排斥。Host 依据真实保存 profile 决定 owner。ContactLimitedStep 在 NewMapScopedFieldAiController:172–188，仅限该 owner。实际地图9/39导航的组件补证不证明普通 owner 使用相同 controller。不能仅放开 flag、替换存档 schema 或合并单次 runtime 选择就声称默认接通。

## 原版追击/攻击/返位的证据边界

既有 gs-chase-disengage-boundaries 证据：AreaActive registry10 的 E0A2DE 比较 self-to-target 与 F10，向 self+98/+9C 发 command2；这两个字段的初始化不足以称出生点。返回0后共同 tick 仍可能调用 C0 成员，不能解释为立即停止。Escape registry9 的 E0A4C2 则是逃离计算，不是返家。

原目标清除设置 F24=1、清 F5C；后续维护还有 actor14D0、flags1448 等外层条件及精确计数相等门。F24==2 的恢复分支没有已证到家谓词。已保全这些数值/分支不等于当前 prototype 的真实策略 owner、时钟及初始化已闭合，不可由 flags 推敌对性或统一返位/回血。

## 最小下一步候选（尚未实施/验证）

优先沿当前普通 owner 做明确 NEW 小项，而不是把独立 Field controller 强接默认：例如扩展“已命中追击者脱离后的有限返位”，复用现有普通返位 route、durable pose、scope/生命退休，先说明同时多追击者、再命中、失败停步和玩家死亡规则。现有逻辑特意限定 pilot，不能当 bug 直接放开。若要原技能伤害/前摇，则还需来源技能许可与当前普通生命事务/动作协议映射；Field 的 cue/health permit 不可跨 owner 直接借用。本文仅给依赖与可达性，不主张这些候选已完成。
