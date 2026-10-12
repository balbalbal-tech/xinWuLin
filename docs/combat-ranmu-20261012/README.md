# 燃木刀法 GS27 → client11037

本包生产源码、QA代码与资源保持同一17阶段验收全通过的实际字节；仅 tests/RanmuLiveHost/README.md 的状态说明是验收后doc-only更新，SOURCE_IDENTITY.json仍保留执行时原README摘要作为历史身份。包内共25份源/测试说明变更及5份洁净说明/契约，不附全量资源、运行二进制、私有账号、存档或TCP原始证据。目标基线为 main 9dc9344d3e63adb102e1de78f4bcb305f39a04cc；Git发布由项目统一处理，此包本身不表示已发布。

## 原版来源与边界

- 男1011使用原 skill_sl_1009_m1，123轨、41骨骼路径、1072关键帧。完整保留1.0333334秒尾部；原serializedStop=1独立保存，不删最后关键帧。
- Ready复用原 sfx_sl_ty_dg、$youshou、缩放0.8，时长1033ms。沿现有Xft几何/采样和动作租约，GS24旧1秒默认不变。
- 视觉Cast以真实权威Saved单次回执驱动，暂用NEW原表默认666ms；原Lua运行时stage/network时序未证，不将此代理描述为原版服务器算法。
- 原Go、Hit、soundGo、spellSoundCatalog为空，不添加火焰、受击特效或普通声音。rmdf只属于原投射物事件分支；本单击代理未实现missile事件，不将其当chant声音。
- 女动作未证，保持不可用。数值、范围、冷却未改。职业与页签分离：career1/slot7→Study107；打开原进阶页page1，不能将career ID当page ID。测试角色的默认career1浏览器是现有NEW辅助，不声称原Hero默认职业为1。

## 实际通过，分别计数

- 8项新构建，均0警告/0错误；Ready纯642、Hit纯138、receipt133、来源55条/26页。
- 27原生641；38原生160；GS24原回归85，含原男/女及旧时序，跨技能租约、中断与粗帧边界均覆盖。
- 38正常原UI真TCP回归218条通过。
- 27正常原UI真TCP210条通过：正常注册、教学、刀type3/particular2219、原Study107与HUD第8格，野外GS105/client10008，对105004真实Damage144致死；HP144→0、Mana70→69、Stamina100→99。权威Cast/Damage/Hurt/Death/Completed各一条。致死路径不声称额外观察到非致死Hurt动画。
- 27原123轨及Ready网格在真实运行中被只读观察；666ms前无反馈，首个显示反馈采样帧约0.67768秒。狭窄尾帧确实采到1.0052023333与1.0333333333秒；sampler自然Completed精确1.0333334。Ready1033ms按下一正常帧结束，新增Hit/音频数均0。
- 两条真实UI各1次命中、0次Miss；真实Miss分支本轮未遇到，独立原生负例覆盖Miss，二者不混淆。无强制随机种子、假Saved、手动生产时钟或额外伤害。
- 正常回城、登出、节点清理、连接关闭通过；27冷存档83184字节重开验证未改变。所有17阶段自然结束，无强停，父进程ECHILD且无存活子身份。

## 保留的问题与未覆盖项

GS24回归退出时仍有“ObjectDB instances leaked at exit”警告，85断言及exit0通过；如实保留，不称整个套件零运行警告。当前没有人工像素观感或音频可听性验收。

27实际17阶段使用已通过R8源基线。最新main9dc旅行提示12文件与本25差分没有路径交集；11既有前像Git blob/bytes全部匹配、14新增路径均不存在，故最小发布不覆盖旅行提示。没有额外运行合并后的9dc+27整包SDK，此兼容核不冒充联合动态验收。

详见RESULT.json、SOURCE_IDENTITY.json、MAIN_COMPATIBILITY.json。NATIVE_CONTRACT.json是执行时冻结的641条有序期望；实际运行结果在RESULT.json。不要复制整个受测旧树覆盖main，只应用本包列出的增量。
