# 原版功能差距：基线与社交链路

本页在 xinWuLin `b40e2c87871573553ad2340f415fc12a3b67d7a2` 上进行静态对照。它是持续差距清单的第一批证据，不是全量功能验收，也不改变运行规则。未执行原 GS 二进制、Lua业务函数或客户端GUI；历史报告中的测试计数不作为本轮测试结果。

## 基线必须分开

- 当前普通启动入口与可玩边界以 [README](../README.md) 为准：31张已接入地图、NEW职业1/2、单活动角色会话。地图配置存在不代表全部玩法或模型恢复。
- [FEATURE_MATRIX](FEATURE_MATRIX.md) 与 [SOURCE_FEATURE_BASELINE](SOURCE_FEATURE_BASELINE.md) 包含29地图、四角色槽、四人小队等较早NEW发布口径。它们记录另一发布范围，不能直接当作当前普通入口已接通的证明；本次不删改其历史证据。
- `jianxia2` Unity基线 `10997606fbcb870f23762487239e6a5fa9f7db72` 的桩/未迁移结论，不能扩展成“所有原版来源都没有该系统”。本次实际读取的 `jian2Code` 基线为 `28a9d045635b830e32b03ef55364de13c1c4f6d8`，其中存在更完整的组队与聊天客户端代码。
- GS参考基线为 `5988037fa7f800370581c30c23d3b12a37655a9c`。客户端与GS的版本、ID及端到端协议兼容性仍需逐项证明，不因名称相同而默认互通。

## FG-SOC-001：组队容量与真实成员链路仍不等价

**原客户端事实。** [TeamMgr.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/TeamMgr.cs#L5-L9) 定义 `Team_Max_Member_Count = 8`、`Team_Max_Group_Count = 4`，并包含邀请、申请及成员信息处理方法。[GameSession.cs](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L1111-L1177) 包含创建254、邀请256、邀请应答258、申请260、申请应答262、退出264、踢人265、转移队长266、分配设置280的写包路径。发送函数存在不证明当前服务端接受这些包。

**当前实现与GS边界。** [SOCIAL](SOCIAL.md) 明确是NEW四人小队与1810–1813等新增协议，不能视为上述八人原协议恢复。[TeamStorage](../server/GS/WalkStep/NewMobileRuntimeRegistry.TeamStorage.cs) 只恢复新鲜Player的已知团队字段；正团队状态进入 `live_player_team_pool_not_bound` 拒绝，而非使用伪造空池。其 [历史验证](live-player-team-size/NOTE.md) 证明的是新鲜零团队读取/生命周期边界，不是创建、加入、离开或真实成员枚举。

**关闭条件。** 先恢复受生命周期约束的真实团队池及成员归属，再贯通上述请求/回包、邀请确认、队长权限、断线/跨图清理；测试原版容量与分组规则。不要仅将NEW人数上限从4改为8就标记完成。

## FG-SOC-002：团队Lua构造不等于团队业务可执行

[VerifiedMissionTeamEntry](../server-business/ModernLua/VerifiedMissionTeamEntry.cs) 的团队输入是精确路径 `\\settings\\static_script\\lib\\teamfunctions.lua`，不是同名 `script/lib/teamfunctions.lua`。保留资源为11790字节，Git blob为 `9d4da2c58ed10bd46c623853cc60fe0584f8bbb3`；本轮重新计算吻合。见 [原GS路径](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/static_script/lib/teamfunctions.lua)。

[构造适配报告](verified-mission-team/NOTE.md) 只覆盖固定Lua4语法转换和函数定义构造，不调用业务函数。缺少真实团队池、游戏API、完整拥有者和依赖调用链时，不能把19个函数定义存在视为组队恢复。后续移植必须保留精确路径与字节身份，防止两个同名脚本混用。

## FG-SOC-003：聊天配置恢复不等于原聊天发送链恢复

[原GameSession.SendChatMsg](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L881-L900) 使用opcode72，写入有符号频道、目标ObjGUID和打包正文/参数；[ChatSocialHandler](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ChatSocialHandler.cs) 还包含发送与显示路径。NEW社交1820/1821消息不能直接等同这一协议。

[GS chatctrl.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/chatctrl.ini) 本轮直接读取并验证36字节、blob `87dc20a7f0f038855efedb8a98229f008f044946`。TaskValue=2012，Interval=58。[当前配置拥有者](../server/GS/Configuration/New_FixedChatControllerConfiguration.cs) 保留低32位乘18得到1044，并在资源缺失/损坏时拒绝启动；这是明确NEW封装策略，与原缺文件保留构造值的分支不同。

[配置集成报告](player-chat-configuration/NOTE.md) 明确没有执行任务增量/setter、mission回调或发送。关闭差距需分别证明真实Player访问、计时/任务变更、频道与接收人路由及客户端收发；只加载配置不足以关闭此项。

## 本轮验证与后续顺序

1. `jian2Code` 的TeamMgr、GameSession、ChatSocialHandler读取内容重新计算Git blob，均匹配返回身份。GS聊天配置直接读取匹配；保留的团队Lua资源匹配其已固定blob。
2. 当前本地相关链接与源码标记检查通过；详细身份记录见 [静态证据](feature-gaps/social-boundaries-20261108.json)。这些是静态检查，不是多人/网络/完整构建通过。
3. 下一批先补当前普通入口的可达性证据，再实现真实团队池/所有权及原聊天发送链。保持NEW社交实现与原版恢复两条证据链独立，不扩展本轮冻结的技能、NPC及怪物候选。
