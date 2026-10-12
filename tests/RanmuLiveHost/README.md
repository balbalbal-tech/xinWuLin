# GS27 燃木刀法：正常原UI / 真实TCP候选入口

本入口窄适配GS38已验父入口的正常注册、NPC、物品、原技能页、HUD、导航、真实Saved、自然观察和冷存档验证。现已在同一验收父中完成17阶段全PASS：27正常原UI真TCP210条、38原UI回归218条、27原生641条、38原生160条与GS24回归85条分别通过。详见[实际结果](../../docs/combat-ranmu-20261012/RESULT.json)与[范围说明](../../docs/combat-ranmu-20261012/README.md)。

## 入口与差异

- 项目 `tests/RanmuLiveHost/RanmuLiveHost.csproj`，实际Host默认策略不改；无profile预置、clock/seed强制、虚假Saved。
- 场景 `res://QA/RanmuLiveProbe.tscn`，环境变量 `RANMU_LIVE_OUTPUT` 与 `COMBAT_TEST_LIVE_HOST_OUTPUT`。
- 运行器 `tests/RanmuLiveHost/run_RanmuLive.py` 参数与38父入口完全同形，仅显式改为27；只由持独占租约的外部成熟parent guard启动。
- 正常创建男1011，NPC升级60、learn-all1245、grant19；原包裹装备刀detail3/particular2219/WeaponType3。
- 真实出城GS105/client10008现有40怪野外；原技能页第1页Study107选择27/level1，绑定原第8格HUD；从完整真实已学页核对mask8、SourceClientSkillId11037。
- 保留已测原导航候选搜索与一次真实地面移动。候选落点保守在目标0.86m以内，且最终核对27原GS范围300经现有scale为3m；不拓宽生产攻击门禁。
- 正常HUD真实按下/释放一次，原Main Capture与五参数receipt消费；保留默认随机Miss，最多3次不同正常新cast，真Hit即停止。不伪造打点、不改冷却/费用/伤害。
- Read-only witness核对原123轨、41骨点、1.0333334秒完整尾帧、1033ms原Xft90/348网格、666ms NEW表默认Cast；不驱动动作/时钟/FX。
- 27原Go/Hit/soundGo/catalog皆为空。命中只来自真Saved的hurt/数字，没有额外impact/音效；rmdf投射物事件不实现。
- 自然结束→真实poll不重播/不重复扣费→正常返回/离角/退出登录→继承SkillBatchOwnedCleanup→Host停止→真实全存档冷构造字节不变。

## 入口参考命令（须由获租约的guard启动）

```sh
python3 tests/RanmuLiveHost/run_RanmuLive.py \
  --source-root /absolute/project/tree \
  --maps /absolute/maps_s.pak \
  --dotnet /absolute/dotnet \
  --host-dll /absolute/RanmuLiveHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll \
  --godot /absolute/Godot_v4.6.3-stable_mono_linux.x86_64 \
  --output /absolute/fresh-ranmu-run --headless --lease-granted
```

上述命令由外部guard执行，不能手动绕过独占与源码/PE/PDB绑定。已完成的17阶段运行继承38 R8的真实通过源，全部自然释放，release SHA256为4fcaf54c3fe36cafcf435fde2749be35091bb76b9ff084849e06c0b07eef300b。27本轮真实Damage144致死、真实Miss未遇；完整1.0333334秒自然结束及狭窄尾帧实际观察分别记录。GS24原回归退出仍有ObjectDB警告，保留该边界，不称整个套件零运行警告。音频Dummy/Headless不证明人工像素检查或实际听感；与最新main旅行提示的组合仅做前像/路径兼容核，没有额外联合SDK。

输出`PASS_MISS_ONLY`表示3次均真实Miss，未证明真实Hit反馈；最终统一验收不能把此状态当成Hit已覆盖。输出私有存档不能作公开交付附件；不记录明文注册密码。

本README状态更新属于验收后的纯文档修订；生产源码、QA代码、资源及其实际受测字节未改变，不为文档改动重新启动SDK。
