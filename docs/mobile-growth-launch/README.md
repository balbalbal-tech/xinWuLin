# Windows：野叟任务、角色1→2与同图玩家信息

本指南对应本批配套的启动脚本、成长服务端和 Godot 客户端。范围是 **新建男侠1011 → 野叟任务261“拜见野叟” → 实得10经验 → 原升级按钮升至2级**，以及另一账号在同图选中该玩家后查看真实等级/HP。任务262及以后、2级以上、战斗奖励和社交操作未开放。

## 1. 准备与资源

在自己的 Windows x64 机器上，用同一份完整项目检出启动服务端和客户端。先正常关闭旧客户端/服务端，确认本机9001端口没有旧服务占用。以下命令均从**项目根目录**运行。

需要已有 .NET 8 SDK、Godot **4.6.3 .NET/mono Windows x64**、x64 Python，以及由当前项目源码构建的 `business_lua.dll`。脚本不会安装这些工具。不要用普通非.NET版 Godot，也不要混用旧DLL和新Host。

| 项目根目录下的路径 | 用途 |
| --- | --- |
| `runtime/native-win64-business-01/business_lua.dll` | 服务端原生桥；启动器自动执行ABI探测，包含 `growth_lua_ordinary_api_version=1` |
| `maps_s.pak`，或JSON中 `Maps` 指定的实际文件 | 服务端地图输入 |
| `server-business/ModernLua/data/npc-learning/` | 现有业务基础数据 |
| `server-business/ModernLua/data/mobile-growth/growth/` | 原升级入口所需7份源码/表；含 `script/global/player_level_up.lua` |
| `server-business/ModernLua/data/mobile-growth/experience/settings/uplevel.txt` | 原经验表；本次1→2成本10 |
| `server-business/Online/StarterStory/Resources/` | 必须完整包含 `manifest.json`、`first-slice-source-contract.json` 和其 `original/` 原始文件闭包，不能只复制两份JSON |
| `docs/mobile-bootstrap-godot/godot-static-projection.json` | mobile引导映射 |
| `client/assets/maps/10025_quanzhou/` 和 `client/assets/maps/10008_quanzhoufuxi/` | 真实场景及各自 `navigation.json.gz`；即使本次只在25做任务，这个双图profile也要求两份导航 |
| `client/assets/` 的角色、NPC、UI、图集和字体资源 | 使用完整已发布资源，包含 `LegacyRoleBagForm.json`、`LegacyNpcMainWindow.json`、`LegacySecondHeadForm.json` 及其依赖 |

成长资源按原始字节/hash验证。不要转换GBK/GB18030文本编码或换行来“修复”加载错误。源码编译树或仅几个C#文件不能代替完整可运行资源。无需启动原版GS程序。

## 2. 配置JSON

编辑项目内 `runtime/business-launcher.local.json`。已有文件请合并下列键，保留自己实际的 `Maps`、`Godot` 路径以及其他入口使用的设置，不要直接覆盖原配置。

以下是**完整可解析示例**，前提是地图放在根目录 `maps_s.pak`，Godot解压目录也在项目根目录；若实际位置不同，替换这两个路径。相对路径从项目根目录解析；绝对Windows路径在JSON里须使用 `\\` 或 `/`。

```json
{
  "Maps": "maps_s.pak",
  "Godot": "Godot_v4.6.3-stable_mono_win64/Godot_v4.6.3-stable_mono_win64_console.exe",
  "MobileManualLevelUp": true,
  "MobileStarter261": true,
  "MobileNpcDialogue": false,
  "MobileNpcDialogueTest": false,
  "MobileOriginalNpcDialogue": false,
  "MobileTaskValueNotifications": false,
  "MobileTaskValueNotificationsServer": false
}
```

- 两个成长键默认都为 `false`，必须是JSON布尔值，不能写字符串 `"true"` / `"false"`。`MobileStarter261` 要求 `MobileManualLevelUp=true`。
- 同一文件供本机服务端和客户端读取。服务端开启能力，客户端显式请求并核对认证结果；修改JSON后要重启两端。只改一端不会自动降级或假装成功。
- 服务端还必须使用 **EquipmentCrossMap + BoundedPortalLifetime**；客户端只用 **EquipmentCrossMap**，不要给客户端加Bounded开关。
- `MobileNpcDialogue`、`MobileNpcDialogueTest`、`MobileOriginalNpcDialogue` 是另一条NPC/RPC能力，本次野叟261不需要；不需要为本指南填写 `OriginalNpcRealm` 或启用额外module-loader模式。
- `MobileTaskValueNotifications` 两键也不是本次任务状态/经验显示的前提。
- 普通业务启动器会保留这些JSON键，但不会因此变成mobile成长服务器。`SaveDirectory` 即使在JSON中存在，本入口也不使用它来换存档位置。

## 3. 按顺序启动

服务端终端：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Server -EquipmentCrossMap -BoundedPortalLifetime
```

等待终端出现 `business-ui listening 127.0.0.1:9001`。服务端会自动加入原成长/经验/任务资源目录，客户端不传这些服务端数据参数。

另开终端，启动第一个客户端A：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap
```

首次会编译客户端并执行Godot导入。等A成功显示登录界面后，才启动第二客户端B：

```powershell
powershell.exe -NoLogo -NoProfile -File .\scripts\Start-MobileRepeatedLocal.ps1 -Target Client -EquipmentCrossMap -SkipClientBuild
```

`SkipClientBuild` 只复用第一次已成功的构建/导入。更新源码后先关闭两个客户端，再重新跑不带它的首端命令；不要删除构建锁来强行并行编译。

也可使用已核实的根目录入口：

- 服务端：`Start-MobileEquipmentCrossMap-BoundedExperimental-Server.bat`，实际包含 `-BoundedPortalLifetime`。
- 客户端：`Start-MobileEquipmentCrossMap-Client.bat`，第一次选1，第二次选2。
- **不要改用不带Bounded的 `Start-MobileEquipmentCrossMap-Server.bat`**：JSON成长开关不能替它补上服务端Bounded参数，会按设计拒绝。

这些命令不修改系统执行策略。如果本机策略阻止脚本，按本机管理规则处理，不要为了本测试全局放宽策略。

## 4. 建立真正可成长的新角色

1. 在登录页使用本地测试账号注册/登录，不要复用真实服务的密码。A、B必须是两个不同账号；同角色重登会替换旧会话，不能当作两人观察测试。
2. 登录后在原角色选择页使用“创建新侠客”入口；无角色时也可进入创建页。保持当前支持的男侠外观1011，输入2–16字姓名，点击“创建角色”，等服务器返回列表，再选择新角色进入游戏。不要使用其他旧模式的角色导入流程。
3. **角色必须在服务端已经开启成长后新建。** 服务端在真实建角事务中写入 `GrowthPolicy=new-mobile-task261-earned10-level1to2-v1`。这是存档内部标记，用户不用也不应手填。
4. 旧未标记角色仍可能正常进入原有限地图，但不会因开关而自动获得成长资格；升级/任务会被服务器拒绝。已经标记的成长角色以后也应继续配套开启成长再登录。

本入口固定使用独立目录：

```text
runtime/saves-mobile-two-player-equipment-crossmap-v1
```

首次不存在时由Host创建。已有目录必须带正确 `mobile-bootstrap-save.json`：schema为 `mobile-bootstrap-separate-save-v1`，profile为 `new-mobile-two-player-equipment-crossmap-v1/portal25-8-radius2-v1`，sourceSha256为 `84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e`。这些值用于辨认，不是让用户编辑marker的模板。

不要把普通、旧preview或其他profile存档复制进去、改名冒充或删除来绕过检查。需要完全空白试验时，优先使用另一份完整项目目录，使其拥有自己的新保存目录；保留原存档。现存同profile目录中新建角色可以获得新标记，旧角色不会被迁移。

## 5. 从0经验到2级：实际操作与预期

### 先确认0经验时不会假升级

1. 新角色进入泉州：mobile地图25、场景资源10025、服务端GS地图100是本profile的不同编号。
2. 按 **I或F4** 打开原角色/背包页。查看“等级”、当前经验、升级所需：新角色应为 **1、0、10**。未同步值显示 `—`，不要当作0。
3. 点击角色页原升级按钮。此按钮沿原客户端行为，不因经验不足而阻止发送。服务器应提示 **“经验不足，升级需要10点经验。”**；仍为1级/0经验。鼠标提示的“请求已加入发送队列”只说明请求已排队，不是升级成功。
4. 关闭背包页（I/F4或该页关闭按钮；Esc在页打开时先关闭页）。不要在任务窗口/背包挡住场景时点击NPC。

### 找真正的野叟并完成261

1. 出生点附近找场景中的 **“野叟（游戏指引）”**，对应实际NPC24849；不是李丰收24860。其当前绑定的场景X/Z约为74.416/79.482，仅供定位核对，不需要手工输入坐标。
2. 用鼠标左键**单击NPC模型并松开**，不要拖动、点击遮挡它的UI或只点其他物体。客户端会沿当前已支持的直线移动靠近，约1米处停下，等真实移动发送队列完成后查询任务并开菜单。这不是任意绕墙寻路；若路线被拒，先点击邻近可走地面靠近，停稳后再点模型。空格可停止当前移动，之后须重新点击野叟。
3. 菜单应显示任务 **“拜见野叟”**。点击“接受任务”，等状态变成 **“任务已接受（服务器记录）”**；再点击已可用的“完成任务”，等 **“任务已完成（服务器记录）”**。
4. 261在同一个野叟处接受和完成，无需战斗、购物或额外物品。完成的真实一次性奖励为10经验；它不会再发武器或银两，也不会自动升级。
5. 对话保留的原文可能提到右侧任务追踪自动寻路；**本批没有接通那个入口**，请按以上模型点击路径操作。菜单仅限261，不用寻找262后续页。
6. 交谈需要同图、活着、停稳、移动队列为空并符合服务端接触检查。菜单有60秒有效期，移动/换图/换角色也会使旧菜单失效。用“离开”或Esc关闭；关闭后重点击NPC才能取新菜单，晚到回复不会自己重开。

### 再升级并验证保存

1. 关闭任务菜单，按I/F4：实际经验应已变为 **10**，等级仍为1。
2. 确认站定后点击原升级按钮，等待服务器实际值变为 **等级2、经验0**。页内状态应为“已达上限”，后续升级按钮不再可请求。所需经验变为 `—`，因为本批没有2→3成本。
3. 关闭所有面板，Esc正常返回角色列表，再选择同一角色，应仍是2级/0经验。若误按Esc只关闭了面板，再按一次才会返回列表。
4. 要验证冷启动，先让两个客户端正常退回列表/退出，再在服务端终端Ctrl+C结束；使用同一配置、同一保存目录重启服务端和客户端，登录同一角色核对2级/0经验和已完成任务状态。不要修改保存文件来制造预期结果。
5. 再次打开野叟菜单，261仍应显示完成，接受/完成不能再次领取；没有新的10经验。

## 6. 同图远端选中信息

最好在A升级前先让B进入同一张泉州地图并站在A附近，保持B为新建1级角色。两人不要互相遮挡到无法点中模型。

1. 在B窗口单击A的**实际角色模型**并松开。头部信息栏复用原SecondHeadForm子树，显示A的真实姓名、等级及已知HP；MP未知显示 `—`。不通过聊天名字或背包打开。
2. 让A按上节完成任务并升级。B仍选中A时应看到A等级由1变2；B自己仍为1级/0经验，不能收到A的经验。该实时等级刷新是明确NEW适配，原客户端该栏只在重置时重读等级。
3. 让A退回列表：B原选择应消失。A重新进入同图后，B须重新单击新出现的A模型，显示其保存的2级。离图、离线、死亡、对象替换或超过约8.37米（原距离平方70）时会清掉旧选择。
4. 信息栏头像没有好友、交易、组队、PK或自动战斗功能。点击其他场景目标会更换/清除选择；任务和背包窗口打开时应先关窗口再做本项。

## 7. 常见失败怎么分辨

- `MobileManualLevelUp must be a JSON boolean...` / `MobileStarter261 must be a JSON boolean...`：去掉布尔值外的引号。
- `MobileStarter261 requires MobileManualLevelUp=true.`：两个键配套打开。
- `Mobile growth requires the equipment cross-map client or the bounded equipment cross-map server.`：检查第3节Server/Client命令，尤其服务端的Bounded入口。
- `mobile_manual_level_capability_unsupported` / `mobile_starter261_capability_unsupported`：两端版本或开关不匹配。关闭两端、核对同一份配置/产物后重启，不能只重试按钮。
- `Save profile mismatch...` / marker缺失：保存目录不符合当前profile。保留原目录，使用正确配套目录或新的项目目录；不要改marker绕过。
- `Native DLL validation failed...`：使用当前 `tools/modern_lua_business/build_native_windows.py` 按自己已有的源码/输出参数重建DLL；启动器已提示所需ABI。若提示Host旁边有不同DLL，先核查来源，脚本不会自动覆盖。
- 缺资源、`starter_source_hash`、成长资源hash/长度错误：恢复对应版本的完整原始文件；不要转码、改hash或拿空文件代替。
- “当前角色状态不能升级。”：可能是旧未标记角色、正在行走/交谈或保存未就绪。先停稳并关闭任务菜单；旧角色请新建，不要重复点来绕过条件。
- “任务操作未完成：starter_session_stale / starter_revision_stale / starter_npc_contact_required”：关闭窗口，靠近当前野叟、停稳后重新点模型，取新的真实菜单。
- “任务请求未发出……” / “野叟任务查询未发出……”：本次没有成功提交。按提示关闭重开，并核对连接、角色和已协商能力；不要视为领取成功。
- “Client build is running...” ：等待首端构建/导入完成，第二端用SkipClientBuild；需要重编时正常关闭全部客户端。
- NPC点不出菜单：先确认两成长键、生效后的新角色、当前地图25、面板已关闭、点击的是野叟模型且没有遮挡。若控制台出现 `MOBILE_NPC_APPROACH path_rejected`，改走附近可通直线地面后重试。

## 核验依据与边界

命令逐项对照 `scripts/Start-MobileRepeatedLocal.ps1` 的实际参数分支、资源路径和构建锁；两个BAT核自官方a169732edfe092b64071fea88a3358f71e4a4c97。JSON键与本批配套的新脚本一致。角色创建、I/F4、NPC拾取/靠近/菜单、原升级按钮、远端选中均对照当前实际consumer；任务名和原始条件核自StarterStory已校验资源。

已通过的是生产Host/TCP成长与双玩家链、Godot生产编译及启动器参数检查。**本文没有宣称已在用户Windows机器完成双击启动、画面、鼠标点击或完整本地验收**；上面的界面步骤是可执行检查清单。GS原版完整任务/寻路/社交体系并未因此恢复。
