# 大须弥掌 GS41 → client11075

本次接入男1011原动作123轨/866key、原Channel音dxmzA、真实非零Damage对应的lhq命中音；沿用现有已学页、拳套type0与Saved单击测试代理。没有改伤害、范围、冷却、学习、连续技或子技能玩法。

## 3步本地验收

1. 使用男1011、已学习大须弥掌并装备拳套，在现有测试场选择目标，正常点一次技能。应播放原skill_sl_3014_m1动作及一次dxmzA声音；不得出现刀光或借来的圆形掌印。
2. 分别观察命中和Miss：命中反馈在本次NEW表默认433ms呈现，一条真实Damage只播一次lhq；Miss只显示原有Miss反馈，不播lhq。重复回执不重播动作或声音。
3. 连续切换其他技能、目标或离开地图再返回，旧声音/动作不能跨新目标继续。正常结束后回idle；留意动作、声音与脚底朝向的实际观感。

## 仍未完成的部分

- 原Go `sfx_sl_skr3014|false|targetpos` 的3个可见mesh全部指向deadbeef占位GUID，Shape19/null-sprite和3×2 UV也未完成闭环。因此不生成Go、不画自造掌形、不借韦陀圆形。原Ready与Hit字段为空，不添加替代效果。
- 原stage表为[0,433,266,0]ms，名义总长699ms。现Saved代理只使用NEW展示时钟：Channel从零Chant阶段之后的同一起点开始；真实Damage音与目标反馈在433ms一起呈现。它不是原网络阶段或原Damage到达时刻。
- 动作按原source秒1x播放，原key结束于0.70000005秒，之后夹持末值，到serialized stop1秒退休。这是明确的移植播放策略；原Unity clip.length及castSpeed尚未证明。
- 女体型、原GS伤害/命中/子技能与完整玩法未恢复。声音使用现有NEW Master混音，原空间混音和实际听感尚需本地核验。

离线检查：原866key逐值、原音频字节、阶段/空字段、Go不渲染与共享前像patch，共8组通过。已提供小型Godot原生检查入口DaxumiNodesProbe；编译与原生运行结果以本次统一构建记录为准，不含全套UI/TCP或像素/听感验收。

## 本次联合增量检查

Host与client各一次增量构建均0警告/0错误；封魔原生64项、大须弥原生57项、生产decorator元数据10项全部通过，所有进程exit0。两次Godot原生检查退出均有ObjectDB instances leaked提示，未称运行零告警。原生检查使用合成Saved收据和Dummy音频；真实UI/TCP、本地像素与听感仍待上述本地验收。
