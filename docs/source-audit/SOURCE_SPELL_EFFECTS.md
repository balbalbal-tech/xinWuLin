# 原普攻五层受击特效与缺口矩阵

固定Unity来源 `10997606fbcb870f23762487239e6a5fa9f7db72`，原worlddb SHA `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`。本切片只支持11017的原 `sfx_d_hit`，不实现新的命中/伤害/技能规则。

## 确切绑定

- **11017刀普攻**：原 `spellHurtSfx=sfx_d_hit|1`。HealthComponent第135–170行从目标 `$hit` 下找 `1`，把该挂点世界旋转置identity，再实例化确切Prefab并把effect世界旋转置identity。Prefab根localPosition原值(.945,.298,.507)，Godot只反射Z为(.945,.298,-.507)，不居中或改成猜测胸部高度
- identity只在生成时设置；之后保留父节点运动及旋转继承，不每帧把特效强制锁在世界方向
- 原Prefab含一个maxParticles=0的容器和五个实际ParticleSystem，实际每层一个确定性burst。没有生成泛化火花、光球、附加粒子或改成手工多图组合
- 所有实际发射器simulationSpeed=1.39；第一层life=.4，其他四层life=.25；最后两层delay=.04。五个系统有各自原rotation/scale/SizeModule，末两层为5×4 UV序列。EffectInstance的对象life=1.5，粒子结束与对象清理是两条不同生命周期

## 材质、曲线与排序

每层沿原Prefab→ParticleSystemRenderer→Material GUID→Shader/Texture GUID链解析；PNG字节不变，保存源路径与SHA。源Unlit/Transparent使用材质_Color及_MainTex/_ST，SrcAlpha/OneMinusSrcAlpha、Cull Off、ZWrite Off、透明队列3000。

该Shader没有读取粒子vertex color，因而ColorModule的色彩/alpha在提供源Shader下不会生效。本实现不会为了“更好看”额外添加透明度曲线。尺寸与UV使用原无权重Hermite曲线和scalar；保留源View alignment、三轴开始旋转、Local simulation与Local particle scaling。纹理使用原repeat、mipmap及UV变换。原sortingLayer/order经SourceRenderOrder排序，不擅自改成演员feet-order或最高优先级。

这是有界参数移植，未运行源Unity验证其原生粒子渲染器。billboard相机对齐、mipmap硬件过滤及viewport相对粒子尺寸钳制的逐像素等价尚未验证；序列图/粒子生命周期测试不能冒充Unity画面对照。

## 明确不支持或不生成

- **1001天阴死卫普攻、1038屠魔刀法**：原ready/go/hurt/missile字段全空、无SpellMissileInfo；调用这些空字段必须零生成。NEW敌人反击规则也不能凭空添加原SFX
- **11027无怖刀法**：确切资源sfx_ks_hit在场，但前三系统开启Sprite Shape(type19)，m_Sprite.fileID=0；第四系统需要球形随机分布、随机尺寸和StretchedBillboard。整effect拒绝，不把可画的一部分冒充完整原特效
- **11033诸法空相**：原sfx_sl_skr1004_sf可找到，6个mesh发射器有原视觉参数，但effect201/script213宿主仍未恢复。本切片不会启用它或声称光环有效
- **11254【NO】NPC箭攻击**：原SpellMissileInfo stage2/instType0确切sfx_ym_ty_dd，args为600,12,0.3,2,0,0,0,0,0,0。这里只记录NPC箭证据；没有给玩家增加飞弹技能或调用它
- **11036斩魔刀法**：ready为sfx_sl_ty_dg原武器拖尾，脚本GUID5c38a4059c4167cc6a66f1c72a8c47eb缺失；SpellEffect源码自己注释XftWeapon插件未引入。go/hurt的确切sfx_sl_skr1011缺失，没有找到地址catalog/alias证明。存在近名_hit不能授权替换

提供源AddressableManager是Resources.Load shim；效果Prefab实际保留在AssetUse/Effect，而非该shim查找的Resources目录。这次按原数据库的精确名字移植现存Prefab，不因此声称提供的Unity客户端原本已能正常加载这些效果。

## 组件接口与生命周期

`SourceSpellEffects.PlayImpact(sourceSkillId, castId, casterId, targetId, exactHitSocket, casterGeneration, targetGeneration, hit)`只处理显式成功命中。调用者必须提供ActorView.ResolveSourceSocket("$hit/1")，目标不对就拒绝。组件不读取HP差值，不改变血量或行动状态。

保留256个已收命中身份用于重放去重；身份包含cast/caster/target/双方generation。最多48个effect，超量拒绝而不替换原视觉。`Stop(handle)`、`StopCast`、`Despawn(entityId,generation)`、`Clear`真实移除节点；旧generation清理不误删新生命。目标挂点销毁、源1.5秒寿命和显式清理都释放effect并发出Released记录。

Main、ActorView、UI、共享协议与服务端在此切片中不修改。普通攻击事件接线和实际联网录像是后续独立验收。

## 重现与验证边界

```sh
python3 tools/export_source_spell_effects.py
python3 tools/export_source_spell_effects.py --check
python3 -m unittest tools/tests/test_source_spell_effects.py -v
DOTNET=/path/to/dotnet GODOT_BIN=/path/to/Godot_mono \
NUGET_PACKAGES=/path/to/installed/packages \
python3 tests/SourceSpellEffectsProbe/run.py
```

17项纯Python测试已经通过，涵盖确切绑定、数据库无尾数据、五层、时间/尺寸/UV、材质及原PNG哈希、空效果、无近战飞弹和全部缺口。

2026-10-03 07:17 UTC本工作区实际Godot4.6.3 mono独立组件探针：**构建0警告/0错误，92条断言通过，干净退出**。验证实际monster10001的$hit/1、identity/原local offset、五层出生/曲线/UV/原order、1.5秒生命周期与节点真实释放、重放与generation、取消/销毁/48上限，以及所有零生成或拒绝项。Shader使用普通uniform，没有instance uniform容量依赖。

稳定证据：`tests/SourceSpellEffectsProbe/verified-result.json`（含逐时刻5层位置/尺寸/UV状态及生产输入SHA）、`verified-build.log`、`verified-runtime.log`、`verified-static-tests.log`；变更清单为`frozen-slice-sha256.json`。这是本次92条，不引用丢失工作区旧95/98项成绩。原World地图上的像素、遮挡与实际联网命中仍由主任务随后验收。
