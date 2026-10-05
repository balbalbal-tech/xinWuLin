# 已认证联机业务后端

本片接通现有服务器的显式 `--business-runtime` 模式：真实回环TCP注册/密码登录、账号下选角、李丰收NPC菜单与一次性选择、同一角色的学习/进阶/遗忘/有限传送、同一文件持久化。

此提交不包含尚在验收的Godot业务界面。旧Godot默认世界入口仍是历史基线；不能将旧客户端连接到GS编号后端并声称地图已经接通。新界面后续单独验收发布。

## 来源与范围

原NPC来源、价格、三目标坐标仍取自已验模块及[学习](NPC_LEARNING_PLAN.md)、[经济](NPC_ECONOMY_VALIDATION.md)、[传送](NPC_TRANSFER_VALIDATION.md)报告。官方Lua5.5.1保护桥和原脚本字节不变。GS原可执行文件未运行，旧暂停分支不涉及。

账号协议1000–1016及有界帧编解码沿用自有历史协议；PBKDF2 SHA256/210000轮/16字节盐/32字节hash提取为共用函数，原默认模式登录与重载已回归。它不是原商业账号协议兼容声明。新业务操作码1900–1908是NEW扩展。

## 单一权威存档

`business-world.json`将账号盐/hash、账号→角色归属、角色显示/来源/交互授权元数据与完整LearningState放在同一个独占快照。现金、等级、技能、1941、配方、GS整数位置只存一份，不向旧demo角色字段双写。旧`state.json`、独立NPC/鱼怪存档目录明确拒绝混用。

同一打开句柄有界读取8MiB；账号/归属元数据512KiB、角色2MiB、队伍256KiB及原有128事件窗口预算保留。历史由原哈希归档链提交，当前帧只回本人信息；终端无选项Say的完整原文和ChoiceCount会送达，不能因没有按钮而丢弃消息。

保存采用临时文件、Flush(true)、同目录rename；无目录fsync/断电保证。Lua运行后的真实部分效果不回滚，失败明确Saved=false；另一角色后续成功保存会提交整个共享快照。外部owner适配不改变旧独立CLI的文件格式与行为。

## 身份和交互

- 密码实际核验，不接受占位登录；业务请求从已登录且已选角的peer导出ActorToken。CharacterSelect只接受该账号确实持有的角色，其他业务请求不接受playerId、等级、现金或坐标
- 活动请求与缓存重放之前检查票据存在、账号匹配和到期；退出撤销票据，同票据其他连接也不能继续操作
- 替换角色连接、离开、断线、注销均撤销旧NPC会话；请求ID按操作码和payload哈希去重，不能换参数重复扣款
- NPC交互还要求可信档显式授予该NPC key，且角色确在100/1607/2970验收站点。该精确站点是NEW业务UI策略，不是臆造的原3D距离半径；网络没有任意SetPosition入口
- 联机首片只允许明确无队伍，或旅行状态Unknown（传送拒绝）。不把旧SocialParty当成原队伍。原队长/小队支线继续待证
- JSON拒绝未知/重复属性、数值字符串及null选择标识；帧、深度、请求数、发送队列、缓存和会话均有界。未实现操作明确拒绝
- 仅绑定127.0.0.1，明文适用于同机开发测试。不是公网认证、TLS、安全运维或生产承载结论

异常收尾会先终止接受、始终等待全部peer，再释放NPC/store/world；accept与peer异常保留到最终抛出。实际锁内故障通过保留ExceptionDispatchInfo、正常出锁后重抛处理，不将逻辑失败转成成功。故障回归含12次重复释放与存档重开；不对底层时序现象作超出证据的根因归属。

## 可操作启动

先按[现代Lua构建说明](README.md)构建原生库并设置LD_LIBRARY_PATH。

```bash
dotnet build server/Jianxia2.Server.csproj -c Release -m:1
dotnet server/bin/Release/net8.0/Jianxia2.Server.dll --business-runtime \
  --business-data server-business/ModernLua/data/npc-learning \
  --maps /path/to/verified/maps_s.pak --data-dir /your/new-business-save --port 9001
```

必须显式指定新目录、来源脚本和已锁定地图包。省略business-runtime仍启动原默认演示；默认帮助文本逐字节一致。业务集成复用已接受Pak程序集并去掉主项目对相同Pak源码的重复编译，没有改解码器源码。

注册之后没有角色是有效状态。原新角色初值未证，网络CharacterCreate返回 `trusted_character_import_required`，不得自动赠送测试等级、银两、配方或假定和平/未组队。

操作员停止服务后，运行同一入口进行[可信导入](TRUSTED_CHARACTER_IMPORT.md)。运行中锁拒绝导入；必须绑定已存在账号，不能由网络用户注入。生产初值仍需可信输入。测试工程只在隔离临时目录真实注册本机账号并导入明确NEW向量。

## 复现验收

```bash
python3 tools/modern_lua_business/verify_online.py \
  --archive /path/lua-5.5.1.tar.gz --maps /path/maps_s.pak \
  --dotnet /path/dotnet --output /your/fresh-online-acceptance
```

见[验收记录](ONLINE_BACKEND_VALIDATION.md)与[机器报告](online-backend-acceptance.json)。后续[Godot业务界面](GODOT_BUSINESS_UI.md)已完成独立引擎与真实鼠键验收；后端本身的验收数字不与UI重复计数。
