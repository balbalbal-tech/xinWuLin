# Godot认证会话与Lua业务界面：实施计划

2026-10-05，后端已独立发布，Godot界面已完成实机与状态机验收，见GODOT_BUSINESS_UI_VALIDATION.md。显式新业务模式；原默认demo和原存档保留。此计划先使用户在真实Godot客户端通过真实账号/选角操作已完成NPC业务，不冒充缺资源地图的3D切景。

## 单一权威

新business-world.json由一个独占owner持有：账号PBKDF2凭据、账号→角色归属、角色显示元数据、现有LearningState同一快照。等级/现金/1941/技能/配方/GS整数位置只在LearningState存一份。禁止将旧demo CharacterRecord.Gold/Vec3当权威，禁止双文件写后认为原子。

复用既有FrameCodec/版本1账号和选角消息、GameConnection、PBKDF2及恒时验证逻辑。业务模式不加载Unity/worlddb配置，不运行旧demo世界tick；未实现网络操作明确拒绝。监听仅回环，不开公网/TLS配置。业务存档独立且拒绝旧格式。

NPC服务增加受限的共享快照owner适配；业务host锁→NPC锁的顺序固定，无反向持锁调用。Lua仍在原保护桥内运行，存盘仍保留原有序前缀、失败Saved=false和后续共享快照策略。旧独立CLI保持原持久化适配。

## 身份与能力

AuthRegister/AuthLogin实际校验用户名格式和密码，PBKDF2 SHA256固定210000轮、16字节盐、32字节hash。只保存salt/hash，不回包/记日志密码。票据仅内存、到期与logout撤销；回环仅用于本机开发，非公网安全承诺。

CharacterSelect必须属于已验证Account，未登录或未选角不得调用NPC。每角色只持有一个活动peer；替换连接、离开、断线、退出必须清该角色NPC会话/令牌。所有业务请求从peer所选角色推导ActorToken，不接受任意playerId/代次/钱包/等级/位置。

新增严格DTO的BusinessState、NpcOpen、NpcChoose、NpcClose消息，选择只携来源NpcToken、session、revision、optionToken；不传函数名、参数代码或经济值。请求ID需有界、按op+payload摘要复用校验。旧已处理选择仅返回原结果，不再执行经济效果；不得重放跨账号或过期会话能力。

每玩家只回自己状态和事件，不回全LearningState/全部角色/凭据。事件做有界增量和必要完整自身状态；若客户端落后窗口，明确历史缺口和重新同步，不能默默跳过当前消息。不把整份128×24KiB历史塞进65531字节帧。原文从已验GBK转换Unicode显示，保持原base64来源可审计。

## 无原初值时的可信离线导入

注册后可以没有角色，UI明确显示“需可信导入角色”；生产CharacterCreate返回trusted_character_import_required。没有预置测试账号、默认高等级/银两，也不从旧空字段猜未组队或和平。

操作员停服后导入显式JSON档；同一独占锁拒绝运行中导入。必须绑定已经存在的正规账号，不创建密码/票据。所有角色字段须显式给出：Name、Level、Map、X、Y、Skills、Economy(或null Unknown)、Travel(或null Unknown)、AuthorizedBusinessNpcs显式授权列表。当前业务UI还要求该授权及角色恰在来源站点100/1607/2970；这是NEW验收站点策略，不是原3D距离半径。已知Economy明确Cash、ForgetTask1941、Skill3Recipes，未证字段用null；已知旅行域/无队伍仅来自可信档。ID与代次由服务端分配或验证，网络用户不可选。

导入先克隆/完整验证全部记录，校验账号归属、名/ID冲突、角色数和总字节预算，再一次提交同快照；任何失败不改旧盘。禁止覆盖已存在角色进度。NEW测试档必须带test-fixture provenance，不能成为默认生产初值。验收仅在临时目录注册两个本机测试账号，再执行同一停服导入过程。

## 客户端与地图

保留原登录/角色列表与NPC窗口素材，新增明确business界面；服务端发状态、原菜单、UnavailableReason、Saved状态和事件。实际鼠标/按键触发Open/Choose；等待回复期间禁重复按钮；会话关闭、断线/重连清旧UI能力。页面显示GS地图名、ID和原坐标及技能/钱包真实状态，未知显示待证。

地图桥另建显式版本表：GS100泉州↔Unity10025泉州为同名候选；713青水村、718盈民村、723岚岳村在已转换客户端目录无同名资源。名称允许筛选对应，不证明坐标变换/地标/碰撞。没有使用改ID或Unity[61,49.9]营地冒充GS[1607,2970]。客户端现Main.cs按MapId目录查找，直接发GS WorldSnapshot会断线，所以业务UI不得走旧MapLoader路径。

官方Godot4.6.3.NET可安装于授权workspace；源码固定远端e8859c6，只物化所需UI/字体闭包及代码，不覆盖未下载树。三方原美术许可沿用既有授权，Godot自有许可保留。

## 验收与发布门槛

真实TCP：注册/错密码/重复账号、归属篡改、未登录/未选角、版本/帧/大小/速率限制、重复请求冲突、双连接角色替换、注销与票据过期、断线/重启重登；离线导入锁/未知字段/批量失败原子性；原NPC57场景继续回归。

真实Godot：原文长对话和颜色、可用/Unknown按钮、学习取消/确认、等级/上限边界、进阶扣款、遗忘/退款、传送显示三原点、Saved失败提示、跨玩家/重连不留旧token。保存前后状态与界面同一证据链，截图及输入记录。认证/权限/同快照存盘/协议独立review通过后整片发布。

旧GS不运行；暂停STDERR/mixed-rehash和NPC列分支不涉及；无队伍联机先行，队长/小队及完整组队协议仍待证；未实现3D地图与原客户端协议不算已接通。
