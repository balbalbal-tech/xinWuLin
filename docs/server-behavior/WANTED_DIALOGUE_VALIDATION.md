# 原通缉目标对话：有限运行与验证

此片接通了原 `killer_talk.lua` 的三函数对话，在官方 Lua 5.5.1 上执行，
经过真实认证、本人选角、服务器菜单权限和同一权威存档，再由 Godot 的生产
控制器读取结果。它使用显式可信导入的逻辑目标。正式地图出生、移动、怪物
HP/战斗、击杀归属、背包奖励和捕头接取/交付尚未接通。

原来源固定为 `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`。
原 GBK 字节保存在 `server-business/Online/WantedQuest/Sources`，读取时校验
Git blob。主入口只改名为 `WantedTargetMain`，没有执行整个 Include 图或原 GS。

## 已跑通的结果

- 原 task1100=1 且 task1105 匹配当前逻辑目标时才抽样。91–100分支按原顺序
  说话、置任务2、发任务提示、读取/移除计时器500、清除目标脚本、将寿命设0
- 1–90分支保留先说话、换成fight脚本的真实前缀，在尚未实现的
  `ChangeNpcToFight` 明确失败；没有追加伤害、击杀、经验或掉落
- 网络只接受服务器发出的assignment/session/option，不能声明playerId、脚本、
  目标属性或随机结果。跨角色、过期、代次变化和重复请求均有实际负例
- 源效果和保存结果分别返回。NEW持久策略在执行前保存调用标记，按源调用顺序
  保存已完成前缀；存盘失败不回滚原效果，也不重抽或重放。未完成标记重载后阻止
  继续调用。同一存档同时持有账号归属、旧NPC业务、训练和通缉状态

## 验证证据

| 层次 | 实际结果 | 证明范围 |
|---|---:|---|
| 来源目录/奖励投影 | 39 + 559断言；13原文件hash通过 | 目录与纯参考规则，没有实际结算奖励 |
| 官方Lua保护桥 | 16组493断言 | 真实C/托管ABI、GBK/scalar、预算、异常与生命周期 |
| 原生检查 | ASan/UBSan 35,748检查、7,059受保护调用、250次生命周期 | 无诊断；没有LeakSanitizer结果 |
| 通缉服务 | 443断言 | 原分支、部分效果、存盘故障、重入、int32域、容量和重载 |
| 实际TCP | 12场景323断言 | 真实认证/导入/选角/源执行/同存档恢复 |
| Godot边界 | 54断言 | 生产控制器与连接；明确注入畸形/迟到回复，未渲染UI |
| 真实server→Godot | 26断言 | 独立真实服务器、生产GameConnection/BusinessMain、注销重登状态 |
| 历史回归 | 20场景683断言 | 旧business、旧默认demo认证/存盘、训练行为保持 |

最终客户端和包含旧Server的测试工程构建均为0警告/0错误。真实联调的89项
源码、程序集及原生库hash与最终运行一致。头部报告分别见
`client/QA/WantedFinalVerification.json`、`tests/WantedHost/results/live-r2`、
`tests/WantedHost/results/acceptance-r2/report.json`、
`docs/server-behavior/wanted-lua-bridge/test-results.json`。

测试与独立只读审查发现并闭合了：嵌NUL入口名、save回调重入、越出原任务int32域、
空展示字段、错误回复版本及State/Close携带菜单。审查与实际执行分开记录。

## 可复现入口

先按 `tools/modern_lua_business/build_native.py` 从校验hash的官方源码构建原生库。
普通运行需要现有的真实业务参数以及下面两个显式参数：

```text
--wanted-source server-business/Online/WantedQuest/Sources
--wanted-catalog server-business/Online/MonsterConfiguration/Sources
```

已有账号及角色归属不变。逻辑assignment通过停服后的
`--import-wanted TRUSTED.json --wanted-catalog ... --data-dir ...`导入；使用独占
存档锁和完整快照原子替换。没有导入时返回未知，不能从网络补等级、任务或位置。
导入DTO见 `StoredWantedAssignment.cs`，每项原状态必须显式提供。

自动验收使用 `tests/WantedHost/run_godot_live.py`，其独立测试host会注册临时账号、
停服导入测试值、仅在测试进程固定抽样91，再连接真实Godot控制器。
生产CLI和网络没有强制随机开关。临时密码仅在内存和0600本机文件中使用，
不进入报告；stdin、EOF、SIGTERM和启动失败清理均已测试。

## 未覆盖项

两个Godot通过的入口均明确 `uiRendered=false`、`sourceAssetsTested=false`。
内部、默认false的QA开关只抑制展示，认证、连接、请求与业务状态路径继续执行。
原UI仍缺8个唯一大素材（10路径，含字体/登录图别名）；原UI入口会先核验来源，
缺文件即拒绝，没有换字体、画替代素材或生成截图冒充验收。

`server/data/unity_skills.json` 在本次环境恢复中仍缺失；原旧默认demo/auth回归已
独立通过，不据此声称依赖该文件的Unity-runtime模式通过。

导入目标不是地图上的真实NPC，不证明距离、碰撞、阵营、有效属性或死亡派发。
寿命和计时器是此片明确持有的逻辑字段，尚无原引擎调度器。生产随机流与每条API
checkpoint为自有策略，不能宣称重现原随机序列或原崩溃保存机制。历史原Lua暂停
分支和NPC column16解析均未恢复；原GS始终未执行。
