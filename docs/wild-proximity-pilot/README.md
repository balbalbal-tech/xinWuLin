# NEW 普通野怪近距获取：默认关闭的单原型试验

## 已实现边界
这是授权重建项目内的 **NEW 临时玩法**，不是原 GS AI 恢复。1183 的原 sense 字段在当前保留材料中未知；camp0、Race2、JoinCombat、技能覆盖行均不能证明原主动敌对。

仅 trusted server 内部显式传 `NewConfiguredOrdinaryProximityPolicy.Pilot`；正常 WorldSave/角色 factory 参数默认为 `null`，既有 launcher、BAT、客户端和协议没有改动。只在 map3/proto1183/model4058 原40个无赖实例上获取目标，不改原source行、出生点或数量。

- 获取门槛：实际怪物 pose 与玩家距离≤6m、玩家离原source home≤6m、native LOS。
- 每500ms最多进行一次有界获取检查，无补帧追赶；**整个现有 retaliation 表为空时，最多新增1条**。不会替换或限制玩家后来主动攻击形成的多怪反击。
- 已有条目的首延/冷却不重置。沿用现有1s首延、1s冷却、25伤害、1.5m攻击距离/native LOS、200ms追击/速度2/停距1.2、**续追仍用原12m leash**。home6只控制获取，不把续追改成6m。
- blocked/leash等退休后的同entity/generation/life再获取至少等2s；表最多40键。连接/map/instance/life变化清空瞬态状态，重连可按新scope重新获取，但不恢复旧计时器。
- 没有新技能、游荡、额外伤害路径、奖励、任务事件或假玩家Attack。敌方hit沿既有同根life proof，pose沿既有native逐步解析/提交。

## 持久与配置身份
没有新增schema、root marker或持久target/cooldown。factory Identity刻意仍表示同一持久数据契约，**不能仅凭相同Identity声称运行行为相同**。每次测试必须另外记录trusted `Pilot` 或 `null/default-hit-only`。正常入口本轮没有可激活配置开关；父任务会在实际Main与来源审查后另行决定，不隐式默认启用。

完整Roster ACK的保障来自真实Host同步 await Roster 后才进入Tick主循环，**不是纯selector自身校验ACK**。旧地图/死亡/复活仍沿既有所有者退休流程。

## 测试
- 纯获取gate34 PASS：范围/home/LOS、dead/source exclusions、空表、500ms、只选1、2s backoff、generation/life/epoch/connection、逆时钟与40行/键预算。是合成候选，不冒称Host/原AI。
- 真实Host default-off10 PASS/15.8s：5m和1.35m均不主动，玩家一次实际正伤后仍原25反击。
- 真实Host opt-in17 PASS/31.59s：0玩家Attack即合法追击/25伤；近距重连首Roster ACK故意延迟2s期间root revision/HP完全不变；越12m leash停止伤害；自然死亡、原复活、新map epoch不恢复旧aggro。
- 真实Host manual11 PASS/10.29s：开启试验仍允许玩家实际激怒两只非pilot兔，各独立反击，不受自动max1限制。

三个Host分支均是可信创建API生成的独立fresh AiPilot角色、真实TCP/native31地图，不是Creator/Selector或Main。XP/任务/奖励保持0，独立Store审计另包记录。实际Main旧/新对照尚需对应QA证据，不能用本包替代。

首off1未完整通过：分页Health清表到目标页之间，测试helper直接索引target导致KeyNotFound；真实Host无此异常。保留原失败日志/源码，修为TryGetValue等待目标页，另fresh off2通过；产品源未因此改变。

## 复现依赖
纯gate csproj在本包overlay相对结构可构建。实际Host helper csproj引用本地已编译Host闭包绝对路径，需先将Reference调整到同源闭包，并提供匹配config/native地图。参数：`stage fresh-root maps-directory off|on|manual`。默认关闭/off不可省略地标成开启。串行runtime.lock，按各raw预算结果限时/内存运行；不能复制租约、伪造HP/任务或执行原GS/Lua/APK。生产stage是 `recovery-2350/server/wild-proximity-pilot/stage`。
