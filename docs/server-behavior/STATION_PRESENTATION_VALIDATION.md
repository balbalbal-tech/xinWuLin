# 有限站点展示桥验收

2026-10-05，官方Godot4.6.3.NET和Lua5.5.1，现有云工作目录。原GS未运行，两个历史暂停分支未接触。机器报告见[station-presentation-acceptance.json](station-presentation-acceptance.json)。

## 自动执行结果

- `verify_station.py`通过：895原地图/模型文件74,751,853字节、887原纹理及原字体全部核验；旧默认入口和原加载器字节不变
- 原泉州实际加载：5475源sprite、113321源tile cell、6965批次、1490tilemap批次
- 已发布业务UI回归12场景/22断言通过
- 新站点引擎12场景/29断言及8个控制器断言通过：站点/权限/版本/hash拒绝，真实mesh屏幕命中，同owner更新不重建，跨图清景，慢加载取消，迟到旧owner结果，资源错误，私有候选取消，owner退出，同步loading回调退出，同角色新Generation清菜单与旧按下，断线/登出/返回以及首次无映射说明
- 静态SourceRenderOrder注册表在清场/失败/owner退出时回到起始基线；不靠未来地图帧清理，不只计Created/Released节点
- `verify_online.py`通过：实际loopback TCP17场景/242断言；主server可编译，旧默认help字节相同，旧认证/角色保存回归保留
- 同一源码现代Lua回归57场景/2079断言、16个独立进程验收、原生保护调用/生命周期/对话/经济/传送ABI及Address/Undefined sanitizer通过。LeakSanitizer未运行，环境与其退出扫描不兼容，不能称泄漏扫描通过
- 最终client重建0警告0错误。引擎日志没有ERROR；桌面图形驱动仅报告不支持更改VSync

## 真实鼠标键盘与实际服务器

只使用本轮自行注册、停服可信导入的隔离loopback测试档。随机口令仅在测试内存中；没有生产初值、真实用户账号或对外游戏服务。以下不是脚本peer模拟：

1. 注册后明确没有角色；停服导入两份显式NEW测试档，再真实口令登录/选角
2. 进入原泉州场景，侧栏显示本人GS100/(1607,2970)。直接点击原李丰收模型，收到真实服务器原菜单
3. 取消学习，显示完整“想清楚再来吧，我就不送了。”，技能/银两不变。另一次确认自然超时，显示expired_dialogue、清菜单、没有业务效果；重新从NPC开菜单继续，不延长超时
4. 确认学习后技能3为1/79，银两10400000不变，原消息和保存结果同时可见
5. 换另一自有角色进阶，双击确认仍只扣10000000，余额400000，技能79/99。再遗忘扣400000、次数1941变1、技能及该adapter所持配方清除；另一角色不变
6. 换回学习角色，选择盈民村。服务端持久化GS718/(1708,3405)、和平状态；原泉州立即清除，NPC按钮不可用，四步有序事件保留，技能/银两不变
7. 再进入泉州角色后实际停止测试server，客户端清场回登录。重启server并重新口令登录，两个角色的经济/技能/旅行状态仍从同一存档恢复；缺少村落素材的角色保持状态界面

四张PNG均由F12保存真实Godot视口，未经重绘/合成，1180×737。文件SHA256列在机器报告中；图1是场景点击原NPC对话，图2学习，图3进阶，图4跨图缺资源回退。不含密码、票据或账号存储内容。

## 独立检查与限制

独立只读检查发现并闭合三项生命周期问题：静态排序登记缺少成对注销；同CharacterId新Generation加载未清旧菜单/按下；快速失败可能出现failed→loading倒序。检查者复核了修复diff，实际测试由执行方另行记录，二者不混称。

此功能只闭合有限站点交互。没有自由移动、角色外观、全图战斗/碰撞、一般GS坐标变换或其它村落场景。原音效/SFX编号目前是可见事件记录，不是已播放音效/特效。原队长/小队离队、宿主失败语义等既有待证边界保持；NEW失败与保存策略不得声称原GS保证。

## 重跑

先按现有业务UI说明用官方Godot导入原UI资源并准备原素材闭包，再运行：

```
python3 tools/modern_lua_business/verify_station.py --dotnet /path/to/dotnet --godot /path/to/Godot_4.6.3_mono --output /fresh/client-output
python3 tools/modern_lua_business/verify_online.py --dotnet /path/to/dotnet --archive /verified/lua-5.5.1.tar.gz --maps /verified/maps_s.pak --output /fresh/server-output
```

所有构建串行`-m:1`。GUI复现沿用[可信离线角色导入](TRUSTED_CHARACTER_IMPORT.md)及[业务UI入口](GODOT_BUSINESS_UI.md)，只在显式测试档中授予该NPC站点资格，不把未知生产初值补零。默认Main场景、旧存档入口和原素材不覆盖。
