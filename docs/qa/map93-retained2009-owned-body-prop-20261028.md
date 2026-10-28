# 地图93：2009 / 4343 辽国探子保留模型与右手装备

## 接线范围
- 四个客户端呈现文件：配置地图93的精确30个来源实体（100035653–100035663、100035678–100035688、100035699–100035706）使用已保留转换的 `monster_10122` 和默认右手4369 `wea_monster_10122_sword`。不修改prototype/model、SourceAttr、出生行、位置、模板、网络身份、服务器技能/伤害或保存规则。
- 独立五角色来源：idle `stand_422`、run `walk_229`、attack `act_183`、hurt `hit_103`、death `die_175`。这只是NEW动画呈现接线，不是原技能公式恢复或任意装备覆盖。
- 该选择绑定configured map93精确来源，不依赖v4启用旗；本次实际验收是V4策略下的受控组件，不声称所有模式已整图验证。其余25个map93来源仍诚实使用无赖fallback。

## 来源与挂点
只读解码原表关联2009→4343→10122、右手4369；六个既有普通Git资源共677,312B，取得字节与固定Git blob精确一致，本次不新增资源。生产仍只做安全路径、预算、格式、引用和实际owned对象校验，不恢复文件固定长度/raw hash拒绝。

body有32个skin绑定。`$youshou`是原glTF node3、位于`Bip001`下的实际Node3D，**不是skin joint，也不是1184式BoneAttachment3D**（characterization中sourceJointSlot/rightBone均-1）。4369根变换为identity；内部+90°X来自保留模型，不猜附加偏移。五个角色均有该Node3D实际位置/旋转轨道。

实际Animation.Length为idle1.26666677、run1、attack1、hurt1、death1.36666679秒；manifest统一1秒不是权威时长。独立资源characterization65与新产品组件84口径分开。仍未认证历史Unity109来源，亦未做视觉握持位置校准。

## 所有权及回退
正常Mount同步完成加载、装配与首次绑定；之后锁定同Actor/entity/body/player/root、实际socket及父节点、prop和mesh/skin/动画引用。post-bind同名伪socket、引用替换、socket/prop/整个body转挂均不能继承原资格。曾成功绑定native后，失效不能在同Actor降格为Wulai；资源缺失则销毁失败候选，另建合法fallback，真实来源身份不变。

范围不包含在可信同步首次绑定之前用本地反射伪造整个节点树；根加载记录不被宣传为任意子节点防篡改证明。既有1184骨挂点/3027和1185无装备合同独立保留。

## 实际构建与验证
基于已接受8246完整图，保留当前Generic/Main、scroll、HP、modal修复，仅替换四个模型文件。1216显式源（含新程序集元数据1217）、167引用、7资源、7个新生成器，完整实现编译通过。
- Client SHA256：`8aacae0d05760e257dd9ec578e8ce17d099ee71a11dcfa6da9a636fe8e0afe1f`
- Shared SHA256：`2371ffb396d463b6504aeb4de7fb71b1c85f283ffeb2fb62851f5f78909c3016`
- 198条纯策略检查通过，含原143条；真实方法体tinycompile通过，不用reference-only冒充实现编译。
- 新headless Godot组件r2 **84/84 unique PASS**，10.218秒，engine exit0、日志clean、资源postflight0：实际55来源挂载30native/25fallback；五动作自然Finished及逐帧右手prop跟随；受控HP、受击/死亡/新life、pick；post-bind同名socket及foreign/reparent负例；合法缺body/右手装备fallback；BOM/CRLF资源；最后实际map3旧47个1184与24个1185 owned/HP和1184骨挂点回归。
- 该实际组件使用受控权威输入、关闭Actor自动Process；不是Main整图、真实Host伤害、TCP、全地形或GPU端到端，也不宣称全部自动tick/cleanup路径已测。

ABI严格全等FAIL保留：0移除、7嵌入资源相同，20849→20850仅新增一个Godot生成 `ActorView.MethodName.HasConfiguredRetained2009Body`。仅精确这一项得到加法验收，名称本身不授权；不宣称私有实现全等。

## 保留失败及空间口径
r1已运行84条全部通过、日志与postflight正常，但最终scope字符串漏`prop`，外层验收正确FAIL。r2只修该字符串及stage输出中遗留`static-wood`标签；84个expected名称、断言逻辑、生产四源完全不变，重新实际运行后整体PASS。r1原失败未覆盖，其两份重复app DLL由root可恢复回收，canonical及所有日志/资源/源码保留，原位重跑需restore-only。

r2独立复制输入19,133,246B；35,946,496B峰值是含不可变硬链接的目录字节，不等于私有新占用。glTF/manifest可变测试副本与app DLL独立inode，其余原资产只读硬链接；finally及postflight确认恢复，不改原资源以过测。
