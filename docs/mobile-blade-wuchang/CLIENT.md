# 无常28 / 11041：独立原动作、刀光与原声

## 范围与源依据

- 同现Root23 / Field24 / Endurance25单executor，catalog7第六项；source28 / display11041 / L1 / MP6。菜单22仍两项无伤害演示。没有额外profile或选择协议。
- 原11041表：`skill_sl_1008`、Ready `sfx_sl_ty_dg|true|self|$youshou|700|null|CasterRotation`、Channel `wcgfA|0`、伤害音`wcgfB`。原默认阶段0/600/266/0；本次正常1971000ms是NEW编排，不称原GS时钟。
- 原`skill_sl_1008_m1.anim` Git blob `ae17da29655645965d1ee43ecc2017cf3fe150fc`，SHA256 `c92dada4cf9714c595662a453922fe497db14e7da24b4850adb62c401131a5d4`，594604 bytes。123条原轨/1261键，41原路径在当前男1011骨骼全部唯一可达。位置末键0.8666667，旋转/缩放末键0.86666673，serialized StopTime=1。
- 新`Wuchang/Source/wuchang-m1.json`为本批从该原anim确定性提取的派生payload，绝非原有JSON；工具`tools/export_wuchang_visual.py ORIGINAL.anim OUTPUT.json --check`保全部值/斜率/权重/切线、无重采样或删键。运行解析只校验有界结构/原身份，不设历史digest资源门。1x采样到原末键后保持末姿势至serialized1秒；实际匹配197仍可提前退役，服务器阈值不能证明客户端累积render已足。
- 原ParserCache跳过null scale，SpellEffect仅非零scale覆盖，故本Ready保prefab根1、子.002。不能套封魔.6或斩魔.8。刀光沿原Xft手挂点/原纹理/原700ms寿命。

## 真实回执路径

193启动独立原动作与Ready；194一次wcgfA；195不重播、不清Ready、不发本地Hit；197只退匹配根动作/Ready，不写Hero姿态。正常Ready自行到700ms退役。FX缺件不阻动作；音频失败不阻数字/hurt/Death。

原HealthComponent.OnNetDamage的`m_damage != 0`分支读取Spell_Cast.spellSoundCatalog，因此wcgfB接在现admitted176反馈入口。Networking原witness六字段、SN/instance/definition/双creation/scope/ordinal门保持；Adventure再次确认current actor后才交声音。

- 仅11041、RootCombat、真实result2且Damage>0一次，原miss/0无音并消费该次impact。
- renderer须已持同一193/195根，精确scope/caster/target creation/SN/instance/descriptor；不能用相同数字、当前选中或本地计时拼根。
- 致命同creation可播确认伤害音，不调用hurt盖Death；83/新creation/scope退役撤旧音，目标TreeExiting即时清。音频NEW Master混音，不称原AudioController混音器一致。

## 明确缺口

Go `sfx_sl_skr1008_sf`和Hit `sfx_sl_skr1008_hit`原prefab确实存在。其7个mesh层全导出为同`deadbeef / fileID4300000`，原几何身份不可逆；另父粒子使用native材质10308尚未闭合。此处不是Shape19 null问题，也不能猜Quad/Plane或补白粒子。本批不创建Go/Hit几何。原击退Z1、Next1910及其子链未执行；本批只有28真实单主根。

## 有限验证计划与边界

静态导出重现、123轨/1261键、41路径唯一骨骼绑定与原16资源逐OID/size/SHA已核。新增consumer仅有限合成入站/真实loopback187，验证目录7/MP5拒绝与MP6/六项根/Leaving及旧creation，不作公式证据。

必要Godot编译后运行`res://QA/BladeWuchangPresentationProbe.tscn`：原男/刀/手挂点、123末键、700ms/null-scale、1秒保持、194wcgfA、匹配正常/取消/旧根/新creation，以及合成确认176 seam的正伤/重复/零/闪避/致命尸体wcgfB与退役。该音频seam的target使用已载入原Actor节点，非新NPC网络/听觉验收。随后同DLL运行原K UI场景；真实Host/TCP由后端独立记录。



## 本地首轮实测结果（2026-10-18 UTC）

- 同一checkout、联合41完整输入，first session24049自然全0，运行中生产/fixture零修改。
- consumer编译0 warning/0 error（8.12秒）；25项自然0。真实loopback187，入站合成；例值200不作原算术证据。
- Godot必要增量编译0 warning/0 error（89.39秒）。实际Csc 901 authored + 3 generated = 904，与CoreCompile完整capture逐路径相同。
- 实际原actor节点46项自然0：独立原123轨/1261键、末键0.86666673、序列化1秒保持、Ready700根1/子.002、194一次wcgfA，以及确认正伤176一次wcgfB/零与闪避静音/重复与旧根拒绝/新creation与83退音/同creation尸体Death不被覆盖。
- 同一DLL原UI节点149项自然0，由UI作者独立记录真实thumb/pointer和六项状态。actor/UI日志本次未报warning或error。未做完整地图GUI、听觉或用户视觉验收。
- 实际求值5项目/1001输入，996预期编译源码全部capture；跨consumer/Godot捕获1224行含重复，不当独立源码数。12候选、41联合、42原资源和外部配置前后全同。

固定收据：`/workspace/shared/mobile-blade-wuchang-client/CLIENT_VALIDATION_RECEIPT.json`，SHA256 `2a5d7fe0e7b4418a0a60eb9bb37fdbaef044137881e64aff5ab45e74e9771b4c`。编前/后核、五阶段原log/exit及actualCsc在同目录`validation/first/`。实际DLL SHA256 `bf15005be91c12b92202190e536dabc70b30d93a71eea2917928671a6f69bdf2`。
