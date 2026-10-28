# 地图93：2008 原型的保留模型与双手道具

## 本次范围

- 仅接入已核对的地图93十一条 `creature_spawn`：原型2008、模型4177、`monster_10051`。左手3083为箱子，右手3082为刀；不改变来源实体、领域规则、技能、伤害、网络或存档身份。
- 使用仓库已保留的转换 glTF/BIN/PNG，八个原资源文件已经存在，本次不新增资源。转换来源闭包经固定普通 Git blob 核验；**未认证历史 Unity109 commit，也不宣称完整原版战斗恢复**。
- 新增独立 owned partial。右 `$youshou` 是真实皮肤骨骼的 `BoneAttachment3D`；左 `$zuoshou` 是真实 `Node3D`，父 `Bip001` 是另一骨骼附件。不能把左右都当作普通节点或复用2009挂点契约。
- 仅在实际加载、双道具、当前 body/player/socket/mesh 引用与祖先关系成立后准入本地呈现。已绑定后失效不降格冒用无赖；新 actor 缺资源可明确 fallback。既有1184/1185/2009六个核心 Bind/Has 方法原文未改；不扩大地图9/39或未知角色的原模型资格。
- 不增加历史文件长度/SHA运行时锁；保留路径、格式、预算、glTF声明的实际 buffer 长度及当前加载闭包检查。

## 验证

- 234项纯 policy 检查通过（此前198项中，仅新增十一条准入使地图93剩余 fallback 从25变14）。小型 helper 使用实际 Godot API 做完整方法体编译，不是 reference-only。
- 完整组合 Client 编译成功：1223显式源，含元数据1224，167引用、7资源、7个生成器，2218新生成输入，0旧生成输入。实际 Client `31c772e818ee7cf61280c52def0ae73779f4da9961b356dd5145555837019f12`，Shared `b15ebc2e7d996c8e5bd6d157ae26b44f7082491d1030f9fefafb1d4c09c98e3d`。组合同时含独立 bundle/NPC改动；编译共同不等于各功能共同验收。
- 最新受控 Godot 组件 **97项唯一断言全部通过**，10.410秒、engine退出0、日志干净、资源后验0。地图93同场55个来源保持：11个新双道具模型、30个既有2009模型、14个明确 fallback。另测地图3既有47个1184与24个1185的 owned/HP契约。
- 覆盖五动作自然完成及双道具逐帧随动、受控HP/死亡/复活、当前life/revision、实际选择、替换/foreign/reparent/伪元数据/清空witness不能降格、缺左右任一道具、坏结构及BOM/CRLF合法资源。idle左手实际仅有position轨道，不补造rotation。
- 先前资产 characterization70独立证明29个 skin bind与混合挂点。五个真实 Godot时长约为 idle1.266667、run1、attack1.033333、hurt1、death1.400000秒；manifest统一1秒不作为实际时长。

## 保留的失败与选择诊断

r1在55项通过后，沿用旧 fixture 的未蒙皮 `Mesh.GetAabb()` 中心对准射线而失败，不能记作95通过。r2保留原95个断言，另加两项几何证明，未改产品picker或五个生产源：

- 原射线在实际当前姿态对皮肤body和两个prop均未命中。
- 独立按真实 skin bind计算501个变形顶点、652个三角形，所得AABB与产品当前CPU skin AABB一致。
- 新射线独立相交实际变形三角形242，距离约4.990000；产品皮肤body AABB命中约4.703246，两个prop均未命中。实际完整picker仍选中原实体，死亡后仍不可选。

这证明本次失败来自 fixture 的未蒙皮中心假设，不是通过扩大hitbox或只命中箱子来规避。r1失败、失败后资源复核与r2诊断数据均保留。

## API与验证边界

模型五源的公开/保护表面无移除，仅精确新增两个 Godot `MethodName`：`HasConfiguredRetained2008Body`、`Retained2008BoneSocket`；7个嵌入资源相同。严格全等检查与最初只预期一项新增的失败均保留，不称ABI完全一致。组合内其他bundle/NPC的API差异由相应范围另审。

97项是实际原生节点/组件加受控状态，不是整图Main、真实Host伤害/TCP、GPU视觉握持校准或原技能公式。首次绑定假设同步可信Mount；不宣称抵御绑定前任意反射修改子节点。应用缓存可恢复式回收，重跑需先从保留的canonical恢复；原输入、日志和失败证据不删除。
