# 斩魔 24 → 11036：客户端实际回执呈现

基线为已封 114。客户端有限链已完成：consumer25、实际原 actor27、原 K 节点92；必要 Godot 编译通过。未做完整地图或用户 GUI 视觉验收。Root23 / Field24 / Endurance25 的新 fresh 目录统一为 catalog4，复用同一个 executor 和既有明确选技 API。Demo22 保持 catalog2、两技能，不获得 11036。

## 最小生产范围

- `MobileBootstrapClient.TumoRetirement.cs`：旧 scope 已捕获 root 的 2961 目录版本从 literal3/2 改读 Root/Action 各自 contract 常量。其 connection、epoch、Hero、请求、definition、SN/instance、target/generation、ordinal、health-policy 和 176/197 门全部保留。
- `TumoDemoReceiptPresentation.cs`：11036 读取现有 `ZhanmoSourceData.Load(1011)`，实际 193 启动原动作和原 Ready；194 才播放一次原音；195 不重启动作/Ready、不调用 legacy 本地 CastPoint；匹配实际 197 或 scope/actor 退役清同根动作/Ready。可选 Ready 加载/采样失败独立处理，不使已准入动作失败。
- Networking 的 187 和 MP 准入、state/frozen definition、真实一次 witness→176、generic 数字/闪避/存活 hurt/死亡处理均沿既有动态定义实现。没有新增伤害时钟或按 HP 差反算数字。

## 原来源及明确边界

原 `SkillVisual/Zhanmo/Source/zhanmo-m1.json`：GS24 / mobile11036，`act_j2_m1`，123 条曲线、863 个键，原最后键和 serialized StopTime 都为 1 秒。现 sampler 直接绑定男1011真实骨骼并使用原切线；持刀为真实 model3009，右手 `$youshou`。

原 Ready `sfx_sl_ty_dg|true|self|$youshou|1000|0.8|CasterRotation`，复用既有 `ZhanmoWeaponTrail` / `ZhanmoTrailGeometry`：原 XftWeapon 1.4.3 的有界算法，90 顶点、348 索引，世界空间历史、原材质纹理 `assets/skill_visual/zhanmo/dg_03_0.png`。先采样动作、再采样真实挂点；此顺序不触发命中。Ready 1 秒自然退役不合成 197；服务器匹配 197 可提前取消它。使用现端点转换和纹理 mipmap 兼容计算，不新造视觉资产。

原 Channel `zmdf|0` 的 body 选项对应同一原 `assets/audio/zmdf.ogg`；一次实际 194 仅播一次。Master 混音沿现 NEW 适配，不声称原 Unity 混音一致。音频自然尾巴不因 Hero197 强停，scope/actor 退役则清理。

第三项 MP2 / source24 / display11036 / L1 固定来自当前服务器验证目录。193/194/195 为 0/666/333ms，normal197=1000ms 是本次明确 NEW 服务器编排；不使用 legacy 本地666ms回调授权伤害。服务器阈值不保证网络传输后的本地实际 render 时间，故本节点独立验证完整1秒采样与真实197退役两条路径。

原 Go `sfx_sl_skr1011|false|self` 和 Hit `sfx_sl_skr1011|1` 的 Addressables 映射尚未闭合；不将名称相近的 `_hit.prefab` 当原地址，不接未知 Go/Hit，也不实例化旧 local hit timeline。真实176仍可显示服务器数字、闪避及存活 hurt，致命 hurt 不覆盖 Death。

## 原资源闭包

外部 `LOCAL_PREREQUISITES.json` 列14件既有官方资源，共4,259,819字节，固定官方 b77f5f1 的路径/OID/完整 SHA/size；7件复用本地原 bytes，7件由固定官方 blob 恢复。包含男1011的 glTF/bin/4纹理、角色 manifest、刀 glTF/bin/纹理、原持刀 locomotion bundle、zmdf、斩魔原曲线 JSON、原 Ready 纹理。不是新增 Git payload。静核 PNG CRC/解码、glTF 外部 URI 和 buffer bounds、123曲线全骨骼唯一绑定及原 `$youshou` 可达。

UI 的26件原资源由 UI 独立清单提供；不为本候选恢复整张地图。

## 实际有限验证与修订边界

- Consumer 第三链自然25/0，实际 loopback 出站187、入站为合成帧；验证 catalog4、MP1拒第三项/MP2允许、显式第三 definition、frozen digest、单次六字段176、原 Wubu、目标新creation及 Leaving catalog4 witness/176/197。合成180只是消费值，不证明服务端公式。
- Actor 第四链自然27/0：原男1011、真刀3009、act_j2/Ready/zmdf实际节点，193动作/Ready、194一次原音、195不重播、完整1秒尾、匹配197取消、旧root/目标creation拒绝和 scope清退。Godot第四编译0 errors/0 warnings。
- UI 第五链自然92/0，使用第五次必要 Godot 的同一 DLL：原 K 表单、第三项真实 pointer、MP2、原30045图标、快捷1、在途root与改选分离、切回Demo22不留第三项。只追加 Godot/UI，不重复已过的consumer25或actor27。
- 第五次真正 Client Csc 为897个作者源码＋3个生成文件，共900；4项目994个实际求值输入、40件原运行资源及祖先NuGet/工具配置独立锁定。先前完整consumer链为5项目996输入。每次都有独立原始log、自然exit和post零漂移收据；最终 `CLIENT_VALIDATION_RECEIPT.json` 逐阶段列准确来源。两生产叶在运行期零修。

保留所有首次失败：第一consumer编译CS0200来自测试写只读Hero，改显式snapshot构造；第二consumer11后134来自预期拒码晚于实际pending-definition门，仅修测试期望；第三actor9后1来自手动采样后立即读取尚未更新的Godot BoneAttachment。最后一项仅加实际引擎帧前置和四分量诊断，同样0.4秒采样/Ready时钟保持不动，再Advance(0)后原端点位移从0变为0.9664613，原端点断言完整保留，生产未变。

第四UI83后1来自第三行初始在原clip外，UI作者只修QA，先拖动原slider到既验位置，再点row/clip/viewport交集；第五92全过。未通过跳过pointer或直接触发信号隐藏错误。原首日志与修订历史均保留。

Host真实MP2、物攻抽样、X180、HP85与自然回血的实际顺序由独立TCP链给证据；不将此处合成回执节点当作真实网络或公式验证。原Go/Hit地址仍未恢复，本批不声称全部特效恢复。
