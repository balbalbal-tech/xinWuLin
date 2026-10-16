# 文殊命中表现与移动目标

本次没有新增技能槽或技能包。实际已学39的原技能按钮继续提交一次施法，原195播放一次角色动作；每个实际授权的176使用其真正defender/controller/creation，建立独立命中特效与音频，不从当前选择目标反推命中，也不预定固定伤害次数。移动碰撞资格与逐枚结算以本目录HOST.md为准。

## 原挂点语义

原HealthComponent的每次命中会把选中的`$hit/1`和新效果世界朝向重置一次，再通过SfxMgr的parent-object重载挂在该节点。AddressableManager保持这个父子关系。原`sfx_sl_skr3007_hit.prefab`五层均为`moveWithTransform: 0`，根`m_CantRotate: 0`；根EffectInstance没有逐帧锁世界朝向的Update/LateUpdate。

Unity的Local枚举值为0；Local粒子随父坐标系移动。因此不能把初始化时的世界单位朝向当成整个生命期的不变条件。[Unity枚举定义](https://raw.githubusercontent.com/Unity-Technologies/UnityCsReference/master/Modules/ParticleSystem/Managed/ParticleSystemEnums.cs)、[Unity2018.4粒子主模块](https://docs.unity3d.com/2018.4/Documentation/Manual/PartSysMainModule.html)。

原资源固定`jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`：Hit prefab Git`f3ba20a5742badf5e3cd34ee6b4a8de80c2a9a39`、SHA256`3d5b1ebf8ffee602ca7f85abacb8a3af964aa2bc5f93e522a138ad66a220c2aa`。原客户端固定`jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`：HealthComponent Git`0cc33c42a9bad6f498bb74c7e5c49265f55f2c94`，SfxMgr`c6d6b70bbfc78d80fe5598e43838427b3b6ca5a4`，AddressableManager`a36ff6c328c54cf91a69ab98631f082e4244b13b`，EffectInstance`661c5ab5437b1c9e7a0ebbf80582bdc1c22304ff`。

## 唯一视觉修正

现MobileWenshuVisuals每次176都建立独立WenshuMeshImpact。显示mesh虽设TopLevel，但每帧仍从当前Emitter.GlobalBasis与Emitter.ToGlobal(local)更新世界变换，所以跟随目标当帧位置，而非固定在176到达时的坐标。

此前Advance强制GlobalBasis始终Identity，目标后续转向会提前退休效果。本次改为保持效果自身localBasis为Identity、localPosition为零，世界变换有限且为单位缩放、正单位行列式、正交basis。原目标、模型、socket、挂点位置、SourceProjectionPose及祖先引用检查全部保留。不逐帧重置世界朝向，不放行重挂、镜像、缩放或局部旋转改写。

该修正仅延续已确认命中特效的原父坐标系语义，不授予伤害、不改变HP、不创建本地命中时钟。未知资源仍诊断并拒绝替代。窗口/角色/目标退休继续释放该实际实例。

## 核验范围

Host/TCP55841自然exit0、Debug0 warnings/0 errors，97项通过，包括真实moving39的逐枚碰撞资格与授权、实际不同revision源点及冷账；本次观察到3个impact，不把它当成所有施法的固定次数。

客户端Godot47156自然exit0，Debug0 warnings/0 errors；835项源码/项目输入与29项记录资源后核不变，唯一生产后像与编译输入一致。Windows移动目标转弯时的粒子画面尚未视觉运行；以上挂点判断来自精确原源、资源及现消费代码，不等于视觉验收。未执行原Unity或原GS程序。
