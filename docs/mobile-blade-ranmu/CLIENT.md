# 燃木 27 / 11037：真实 receipt 客户端呈现

## 状态与范围

本批基于已封118。客户端首轮有限链已全部自然通过：consumer25、Godot编译0 errors/0 warnings、实际原actor32、同DLL原K节点111。运行期间生产与fixture零修；未做完整地图或用户GUI视觉验收。

唯一生产改动是 `client/SkillVisual/Tumo/TumoDemoReceiptPresentation.cs`。Networking、同一executor、数字/受击、Adventure、原曲线sampler与Xft几何均沿现有实现。Root / Field / Endurance使用目录5的第四项 `gs27-mobile11037-l1-root-combat-v1`；Demo22仍目录2，不获得燃木资格。

## 实际阶段与原素材

- 188只绑定已经接受的根；真正193才启动原 `skill_sl_1009_m1` 和右手 `$youshou` 的原Ready。
- 原动画为男1011的123轨、1072键。41条Position轨末键为1.0333333秒，82条Rotation/Scale轨末键为1.0333334秒，全部123条末键超过1秒。原serialized `m_StopTime=1` 单独保留；既有sampler按完整key extent 1.0333334播放，不缩放到1秒。
- 原Ready是 `sfx_sl_ty_dg|true|self|$youshou|1033|0.8|CasterRotation`。复用原Xft、实际挂点、90顶点/348索引、材质纹理与世界空间采样，独立存活1033ms；不是服务器Stop阈值的别名。
- 真正194被精确消费一次，但原Channel声音为空，因此不创建声音节点。原 `rmdf` 属于missile声音字段，此链无相应missile事件，不能借用。旧三项的实际194仍播放原 `zmdf`。
- 真正195的原Go为空，不重播动作、不清Ready，不调用legacy本地666ms CastPoint、Hit timeline或missile。燃木原Hit为空；真实数字/存活hurt仍只来自当前根的合法176 receipt。
- 匹配197、作用域/actor退役或动作租约失效沿原同根清理；旧SN、instance、definition或两creation不得清新根。197不写Hero位置/朝向。
- Ready可选资源失败仍不阻已经准入的原动作；既有伤害/数字消费与此独立。

`0 / 666 / 333 / 1034ms` 是本测试Host的NEW编排，MP5是原源配置。normal197的服务器1034ms阈值不代表每台客户端从收到193到197已累计渲染足够时长；这里不宣称完整原GS时钟或网络时序还原。节点直接检查1.0333334尾键。

## Ready跨195的原源依据

原文件均来自固定官方b77f5f1的既有 `client/SkillVisual/OriginalCode`，按完整blob OID/长度/SHA从现Library复用；本地 `research/READY_LIFECYCLE_PROOF.json` 记录逐件身份和行号。

1. `SpellExhibitionMgr.cs.txt:48–85` 先调用controller stage callback再ShowAll；`PlayerController.cs.txt:412–420` 委托Unit base，`UnitController.cs.txt:259–265` 两stage callback为空。
2. `SpellExhibitionMgr.cs.txt:405–440` 为Chant Ready和Cast Go使用不同effect key，空Go直接返回。`SpellEffectComponent.cs.txt:345–378` 只替换同一个key的旧效果，Cast的另一个key不会删除Ready。
3. `ParserCache.cs.txt:110–117` 独立解析duration和scale；`SpellEffect.cs.txt:538–569` 按配置duration结束并激活原XWeaponTrail，`SpellEffectComponent.cs.txt:26–46` 清理已完成状态。
4. `SpellExhibitionMgr.cs.txt:202–229` 仅Channel播放音频，空soundGo返回。上述原链没有用195强行结束此Ready的证据。

因此1033ms Ready生命周期和原默认0/666/333阶段字段并不矛盾；本renderer在195保持Ready，按自己的原duration、匹配Stop或身份失效清理。

## 实际有限验证

- `tests/MobileBladeRanmuClient`：首轮实际25项自然exit0。目录5四项精确顺序、MP4/MP5、实际loopback187明确11037、held第四definition、normal197必需176、同根单次witness、旧斩魔仍可用、new creation不继承旧witness、Leaving目录5/精确根消费、Demo拒燃木。输入188/193/194/195/2961/176/197为合成帧；合成200/180只验证消费，不能当作原公式或实际Host伤害结果。
- `res://QA/BladeRanmuPresentationProbe.tscn`：首轮实际32项自然exit0，原男actor、真实戒刀3009/挂点、123原轨、193 Ready、194静音、195不重播与不截Ready、实际引擎帧更新后的手部端点、1秒/1032ms/1033ms边界。独立在租约仍有效时Sample(1.0333334)核全部123条实际骨骼/节点末键，再由Advance达完整终点清理。匹配取消、旧根隔离、scope退役及一条旧斩魔实际194原声回归也在此节点。
- 共用必要Godot编译后，UI作者原 `res://QA/MobileTumoDemoUiProbe.tscn` 串行首轮实际111项自然exit0，自己的日志/结果独立记录；不重复已验全部技能矩阵。

## 资源边界

客户端节点 `LOCAL_PREREQUISITES.json` 列精确15个既有原件，合计4,512,252B。仅本地此前缺的 `SkillVisual/Ranmu/Source/ranmu-m1.json` 新物化，官方blob `664ec4435a04c2946e083e0b1a37d51d56105998`、SHA256 `c006e3384181950b6227cc527bf6683f561244d896a89b52336fccb65efb6a0f`、252433B；不是新增Git素材。其余14件复用118实际在场原字节。旧斩魔profile和zmdf仅用于有限旧194回归；燃木自身不会加载音频。UI的26件原资源另由其清单锁定。

无整图GUI或用户视觉验收；无新增原模型、粒子占位、未知Shape19 fallback、Go/Hit猜测或本地推算命中。

## 实际编译与输入收据

唯一首链真实重锁5项目、997个实际求值输入、41件原运行资源及祖先NuGet/工具外部配置；编译前后均逐SHA回核。Consumer编译0/0（7.94s），Godot编译0/0（88.25s）。真正Client Csc为898个作者源码＋3个生成文件，共901；POST捕获1219行（含两阶段项目重复），992个求值源码全部覆盖，零漂移。完整原log/自然exit、DLL及实际Csc列表保存在独立CLIENT_VALIDATION_RECEIPT中。

Actor原末键验证在租约仍有效时直接Sample(1.0333334)，随后Advance经过完整终点；原Ready在1033ms自然退役，195没有提前清掉它。194确实没有生成燃木声音节点，旧斩魔194仍一次原zmdf。UI第四行通过原thumb滚动和真实clip交集pointer选择，未直接调用选择回调替代操作。

Host真实MP5/物攻抽样/X200、实际176/HP85与自然重生冷账由独立Host/TCP收据提供。这里的合成节点不宣称验证服务端伤害公式或全部客户端网络延迟下的末帧可见性。
