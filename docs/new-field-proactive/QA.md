# NEW 主动感知 phase1 验证记录

范围：已发布 Kill 基础之上的779源码候选；本记录不表示所有新功能/平台已验。保留 Kill 的 WorldEntry/WorldSave 和 launcher 分支，逆补丁检查可逐字还原 Kill 父文件。Shared、Core、Store 未因主动感知修改。

## 实际证据

- Host：`d939e203bd10375b71bd0e40dbe746e9c6f94fa2a9075210c42b8b388f5e4dce`；MVID `2fe793aa-03a7-43a1-affb-13dedab1e4a2`。
- 完整779源/85引用/58资源编译：13.676秒，0警告/0错误；944输入前后 SHA 不变。
- 独立只读元数据：118实际加载身份（含 Name/Version/SHA/MVID）和566请求/解析引用逐项核验；30原2009均有原生入口路径。此步骤未启 Host/Store/玩家。
- 最终 phase1 协议元数据：76,232B，SHA `1cf06cd9424c2008d1a8d1f205607ec98b06e6bf4380232c0235c878bd453d91`。量化后2段路径均由实际 Catalog 验证；完整前缀距其它29感知源最小16.89709755；入口距全部感知源>6，末点仅进入706感知圈。没有改源位置。9/39只提供真实 map/identity 供 portal 校验，未进入。
- 真实 fresh Host phase1：36.788秒，13项严格顺序通过，Host exit0/EntryReturned，observer退出，两锁释放。RSS峰1,650,450,432B<2GiB；无GC hard-limit或生产内存改动；产物1,880,064B<16MiB。
- 发送记录：1 Join、10 ACK（map epoch2/3各0..4）、4 Move、514真实poll、2 Revive请求；**0 PlayerAttack、0 Travel**。
- 11次真实 ContactDamage 全来自原706：life1由100逐10到0（healthRevision2..11），life2由100到90；第一观察到的cue到实际HP变化约0.49649秒。旧 nonce 返回拒绝且新 life state 不变。
- 2份持久 map 变更恰为 Genesis/Resume；每份55源HP100、lastAcceptedAttackAtMilliseconds=-1，无伤害/死亡credit。7份 aggregate 的任务/库存/XP语义相同；**不是完整 killQuest 字节不变**，combatTransactions正确新增Genesis/Resume两个ID。
- raw result SHA：`7a18f76ff6a16448b3de5782440ea7ba0a70e209d65e2bd226b995030f6dae13`；独立复核 receipt SHA：`1d757f9f8788b172a05be449c70cff01df230c0a4f6cec7eb34d29200dff226d`。完整本地token/会话trace不随仓库发布。

## 失败保留与限制

元数据初代曾因旧 Core 版本标记1.0.0.0（实际0.0.0.0）被 identity guard 拒绝；修正来源为已成功实际 raw 的118闭包，之后逐118真实 PE 重核，未删版本断言。另两次因256KiB证据JSON cap失败（含已执行的 Catalog），均不计PASS；最终紧凑全量JSON264,409B在明确批准的新512KiB证据上限内通过，其余RSS/总预算/断言未变。

旧默认91项完整组件结果属于较早明确源码闭包；不冒称已在当前779完整 Host 全部重跑。当前声明仅完整编译/metadata和上述实际13项。expiry/evade/跨图/重开/错根进程负例与Main/Windows/GPU仍未测试。

`tests/new-field-proactive` 提供便携 raw probe 和5项离线守卫检查；phase1主体/13断言 AST 与实际通过版本相同。便携CLI只改变输入定位/显式元数据身份参数，未再对另一真实服务器重跑；需要独立真实元数据、已转换原资源和一个匹配的 fresh opt-in服务器，**不是clone即可全跑**。
