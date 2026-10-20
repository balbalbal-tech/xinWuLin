# 金刚怒目：严格主伤算术与原动作准备，不是普通链已接入

## 可交付边界
- 身份：GS 2376 / Unity 11065 / Study 399。专属 provider、原 GS 主/子 Lua、原 Unity 3002 动作完整 123 轨、981 键及窄测试。
- 严格显式五属性输入，含根骨；没有 X30、隐式 five10 或借别招 Resolve。依赖既有已证实基础 Factor / settlement 原语，不更改它们。
- 实际现存 1005 拳套 owner 捕获、三类 revision、真实装备实例重建、JSON 必填字段、历史精确 producer replay。1005 hand0 原本无手部模型，客户端只保留真实装备身份，不造拳套 mesh。
- 独立纯算术 trace；没有公共 catalog、Store、Host、普通 cast、收费提交、176 回执或 TCP 技能能力。RequireExecutableCostOwner 始终具名拒绝。

## 精确源与差异
- 固定 GS commit 5988037fa7f800370581c30c23d3b12a37655a9c，原 GBK 2376.lua blob 3de63fc728c588d4e76babe040c4e15072494ef4；2380.lua blob 52618eb1c4c1c5538760619504e4c5093ab61371。后者由官方 fixed-ref contents 解码响应重新 GBK 编码，并核对官方目录 Git blob / byte count，不将 UTF-8 响应误当原字节。
- GS L1 damage_life_monster A/B/C/D/E=280，F/M/X/Y/Z=0，P B20/D100/X100。Type1、Series0、UseAR1、WeaponLimit1、原 Route4。每个系数项分别整数截断，显式 [11,22,33,44,55] 对应 460，不是先求总和乘2.8的462。
- 原表 DefaultAttrib cost_gas_point=2；Lua cost 空绝不等于免费。原 skill_cast_interval=1 只记原值，未猜帧/秒。Unity 展示成本与 CD 都为0，不能压过 GS 成本。资源 owner 尚未接通，不借少林 Gas，不私自授权刀法 AggregatedQi 允许列表。
- 原子技能 2380，probability30、factor20；子伤五项350、UseAR0。factor20/dispatch 未闭合，不直接加进主击或照主击随机流掷子招。原 missile634/wait6/burst22/speed150、子 speed100、ValidObject128/UseRange160/Radius1，均只记源值，不猜延迟或范围。
- Unity stage=[0,266,600,0]，Cast名义266ms，Cleanup名义866ms。effect153 的 spellStageTrigger=3，原 jian2Code 枚举明确 Cleanup=3，不是梅花 Cast=2。isMissile=true，selector5/mode3/args[3,1,1]、effectType2/args"1,"、maxCount1；没有声称已恢复原导弹/扇形或 PVP。
- Unity jianxia2 commit 10997606fbcb870f23762487239e6a5fa9f7db72，原 skill_sl_3002_m1.anim blob ed7a4a80fbd4b49dd5072166e7ae2b63deaac7f8。原键尾 .86666673s、serialized StopTime1s、30Hz、非循环、无 events。NEW 1x 原曲线采样，尾键保持至1s；不 time-warp，不触发本地伤害。
- Ready/Go/Hit/Channel sound 都为空；只有 missileSoundGo=fhqgA。当前未执行导弹，不能把 fhqgA 挪到 Channel/Hit，也不伪造 visual。
- Unity 11065 JSON 是已有全表 literal export，不是本次已取得原 Unity Lua 字节；明确保留该证据层级。

## 临时算术域（具名 NEW）
Contract=NEW-jingang2376-L1-NPC-explicit-five-Type1-primary-v1；producer=NEW-jingang2376-L1-route0-finite-attributes-input-v1。后续公共桥若选 five10，必须另立明确的值策略并保存激活点，provider 自身不造值。
- 玩家当前有限世界 L1/route0，不冒称原 Route4/birth。
- NPC-only，显式有限目标 health；NEW fixed4/percent3/penetration10、中性 Series0=100；等级差/dodge/critical modifiers0。
- NEW 独立 hit/factor/critical 私有 LCG，hit3 draws/miss1 draw，external0 draw；不是原 byte RNG 顺序。无 X/F/PA 攻击抽样。
- 必须检查实际装备、owner witness 和 producer replay；任一未知属性具名拒绝。历史 revision 允许当前非倒退，不用实时 revision 重写历史。

## 下一普通链接口建议
1. 保持本 provider 冻结后另立新的 typed root identity 与 capability/history activation，不往旧 catalog 偷塞2376。
2. 独立 AggregatedQi owner 需显式允许此根接受 cost2，并绑定实际 whole-store 接受 witness；不得只因词名相同借少林 Gas。缺口未解前普通入口拒绝。
3. 当前 195=Cast 阶段不能作为本招伤害点。公共阶段 owner 需明确 Cleanup3/866ms commit 与 197 stop 的事务顺序、取消/冷载/离图/目标 epoch 守卫，owner+observer 同步验证。
4. 可按用户授权制定具名 NEW single-NPC primary-only 与 CD/stop，但必须记录暂不执行原 missile/sub2380/selector，不能宣称全招恢复。
5. 实际回执表现仍须加入新专属 receipt presentation 与普通客户端 owner/observer 接线，不能把本地 source probe 当 TCP 验收。

## 复跑
- tests/JingangSourceEvidence/check.py PREPARATION_ROOT：hash / exact source fields；不执行服务。
- tools/export_jingang_action.py SOURCE.anim OUTPUT.json --check：精确导出重放。
- tests/JingangRootArithmetic/run.sh HOST_BIN SYNTHETIC_WORLD_JSON：恢复工具环境并设置现代 Lua native 搜索路径。仅只读先前云端合成测试投影，不是真实用户账号；不运行旧 GS。
- 单独客户端源码 checkout（不覆盖冻结发布）拷本 client 专属文件后整编，再 Godot --headless --path CLIENT res://QA/JingangSourceProbe.tscn。普通大 build 需与 catalog 排他协调。
