# 头顶血条恢复

本轮覆盖战斗地图全部 80 只怪物、自角色及 World 已报告 Hp/MaxHp 的其他玩家。NPC 没有血量字段，不猜满血；既有木桩/任务兔/独立旧试炼 UI 不在本轮接线范围。

## 原来源

- `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8/UnitIcon2D.cs`：Awake L120 将人物与怪物同时绑定 `$playerHp`；ShowHpValue L901–949 读属性 3/4 的权威 HP/maxHP，普通怪及玩家高度 5，精英/BOSS 高度 10；至少 50% 绿、至少 20% 黄、更低红。非选中专属血条。
- 同仓 `UnitIcon2DManager.cs`：按对象持有/回收节点；独立 Hero/Player/Creature 字典；设置可隐藏相应群体。
- `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Resources/UnitIcon2D.prefab`：`$baseObj/$playerHp` 位于 (0,0,0)，fg/bg 宽 100、高 5，中心 pivot；`$name` 字号 25、底居中、y=10、黑描边 2。fg 是 UI_BG 的 `bg_0038`，bg 为 `bg_0033`，背景灰度 .4339623。
- `Assets/Resources/UI_BG.prefab` + `.meta` GUID `f2227846de96faf4882a20eedb985b80`：fg rect (210,1078,32,32)；bg rect (1292,945,114,15)、九宫边距 (10,1,10,1)。两个矩形/边距与原 `Assets/Texture2D/UI_BG.png.meta` 独立匹配。
- 复用已恢复 `assets/ui/source/UI_BG_9edae7ec1a.png`；2048×2048，SHA-256 `9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec`。新增零纹理，不手绘替身。Legacy atlas 的旧 material GUID 不匹配同名 `Assets/Material/UI_BG.mat.meta`，因此本次依赖已验证的 atlas/TextureImporter/PNG 显示等价路线，不宣称移植原 Unity 材质链。

## 明确的 NEW 适配差异

- 原 `UpdateUnitIcon2DInPanel` 使用世界位置投影、NameHeight、原型 NameOffsetVar、镜头距修正；人物还会考虑 SkeletonObj 偏移、坐下/骑马/特定技能的 ±40px。当前 DTO 未给这些信息，保留当前 Godot 角色名字锚点 (0,.08,-1.12)，统一像素比例 .007，并恢复名字高于血条 10 源像素、同屏缩放。这不是声称原版全部模型逐像素锚点已还原。
- 原背景九宫与前景左到右裁剪沿用原像素；屏幕投影 UI 和原版一样不被树木/地面深度挡住。出屏、角色本体隐藏、角色呈现死亡时隐藏。不会建立物理射线遮挡规则，也未虚构原版显示距离或缺失设置。
- 原 slider 最低强制 .0011；本轮取消这条非零残线。Saved 权威 HP=0 即显示空条，视觉死亡等待原 Cast/Hit 时条不会提前消失；ActorView.Dead 真正切换后隐藏。无客户端伤害、回血或复活计时。
- 10 秒重生来自原有服务器实现；只有收到新 generation 才复用 ID 建新 actor/bar。旧 generation 或旧 revision 无法回写新血条。
- 怪物名改回“名字(等级)”单行；沿用既有选中/已击倒后缀与名称颜色，血量阈值颜色不随选中改变。现有姓名点击保留，新增血条实际矩形点击，空白间隙不是命中区。

## 小检查与本地验收

1. 合入候选后正常编译客户端；运行 `dotnet run --project tests/OverheadHealth/OverheadHealth.Tests.csproj`检验纯收据、阈值、旧版本/旧世代拒绝。
2. 可运行 Godot `res://QA/OverheadHealthBarProbe.tscn`：80 个空 ActorView 根的真实 Control 节点测试，读取真实原 atlas，不跑地图/网络/怪物战斗。验证重复快照不新建节点、不反复重绘、空血延迟死亡、出屏/隐藏、释放。
3. 正常登录战斗地图：自己与未选怪均有细血条；选怪不丢条；攻击后条比例跟随服务器；击杀时空条随呈现死亡隐藏，服务器约 10 秒重生后恢复。窗口缩放、树遮挡、名字和血条间隙请本地肉眼验收。

已通过合并客户端编译（0 警告/0 错误）、19 项纯数据检查和 80 个 Actor 根的 91 项真实 Godot UI 节点检查；未执行全套 TCP 回归，未声称已在用户屏幕确认效果。两个既有 QA 断言已从旧“气血数字文字”迁移到相同权威 Hp/MaxHp 的新控件读取。
