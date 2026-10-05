# NEW训练回放：最终脚本验收

2026-10-05，基于`20dd44b527aacbcc7ee9087cba733cc24fda2689`。用户最终选择“直接写脚本来运行”，因此本片验收是真实服务器与Godot的程序化联调，**不包含手动按钮、布局或可用性通过结论**。

## 实际执行结果

| 层次 | 结果 | 证明范围 |
|---|---|---|
| 完整BusinessHost测试 | 20组 / 683断言 | 原17组业务/认证/默认入口回归，加算术、真实训练TCP、生命周期与容量 |
| 训练模型引擎组件 | 39断言 | 两个原模型各4mesh，真实clip长度、重复动作、双向受击/倒下和生命周期 |
| 训练控制器负例 | 20断言 | 请求/代次匹配、迟到、取消、失败；此组不构造模型 |
| 原业务UI状态回归 | 12组 / 22断言 | 原认证/选角/对话状态与竞态 |
| 原站点回归 | 12组 / 29断言，另8控制器断言 | 895原资源、加载取消、NPC展示、持有者和渲染登记 |
| 最终真实服务器→Godot | 85断言 | 真注册/登录/本人选角、HP/抽样/动画、实际停服重启和存档恢复、训练结束、返回原业务 |

这些层次分别统计，不合并成“完整游戏通过”或原GS执行次数。机器记录见[汇总](training-acceptance/summary.json)及该目录的各层报告。

## 最终真实联调观察

使用新建隔离账号及明确NEW可信导入角色。密码由每次运行随机生成，只在进程内存和该loopback验证中使用，不写明文文件、仓库、报告或影片。测试从生产`BusinessMain`的Authenticate、选角、训练请求路径发出真实TCP消息；没有ScriptedPeer、注入TrainingReply或客户端自行扣血。

1. 开始时双方训练HP均180，原业务角色等级/现金/地图仍来自原独立档案
2. 第一回合后确认真实存档与客户端RoundId/revision/HP一致，实际结束服务器进程，再用同目录、同端口重新启动
3. 客户端确实收到断线，清理训练场景并重新认证/选角；恢复同一轮和相同HP/版本，继续出手
4. 最终运行共5回合、9次出手，6次命中、3次未命中；本人HP107，镜像HP0。HP0只结束训练，终局后新出手被阻止
5. 返回原业务后，整个服务器Gameplay快照完全不变；没有现金、生活技能、配方、地图、任务、掉落或原击杀事件副作用

这些数值是本次NEW随机测试profile的实测，不是原角色/怪物初值或下一次随机运行的固定预期。依据和排除条件见[实现边界](TRAINING_REPLAY.md)。

## 原动画与画面

六个原资源文件实际核对字节数、Git blob、SHA256，总计1,727,592B，内容未改变。两个显示角色各4个原mesh。Godot4.6.3.NET实测clip长度：idle2.53333354秒、attack1秒、hurt1秒、death1.33333337秒。无manifest统一duration1假设。

完整组件验证了双方各自致死的attack→hurt→death顺序、完整death持续、重复attack从0重播、终局刷新不重播death、注销/断线/返回清理；3个候选/持有场景创建=3释放。最终真实联调观察到idle、attack、hurt、death四类clip，HP面板始终采用已提交的服务器快照，动画不改变HP或版本。

真实X11引擎生成初始、攻击、受击、重启恢复、训练结束五张PNG。交付四张训练页PNG（不包含登录/账号界面）。逐图与影片首/中/末帧已查看；原模型、HP、命中反馈及倒下姿势可见。图像没有重绘、拼贴或生成替代素材。

原生MovieWriter录制314帧、12fps的MJPEG AVI。交付只保留原帧区间`[77,309)`，232帧/19.333333秒，1280×800、12fps，H.264/yuv420p CRF20；去掉登录/重连片段及无声轨，未加覆盖物或插帧。原AVI与交付文件hash见[编码记录](training-acceptance/video-encoding.json)。视频是脚本演示，不是人工操作录像。

## 存盘与异常

- 实际TCP覆盖匿名/跨玩家拒绝、重复请求、旧revision/旧轮次、会话替换、未知字段、null和数值字符串；网络不能指定伤害、HP、随机seed或playerId
- Start和重开/出手保存失败时，HP、seed、revision、轮次及原磁盘保持旧训练状态；失败明确返回。原业务部分效果规则不因此被全回滚
- 真正active-round进程重启后的继续结果与不中断的同seed对照一致
- 五个实际损坏存档重开负例，包括不一致的Damage/AfterDefense、双方同时0，均被拒绝。加载并非全部历史可达性证明
- 1000个持有角色/训练轮次、各2条事件的真实近界快照：Training946002B，距1MiB尚余102574B；账号/归属元数据354827B，角色数据308020B。已保存、重开并通过真实TCP推进一个已存在轮次
- 临时文件、Flush(true)、rename仍没有目录fsync/断电持久性保证；共享快照策略与容量为明确NEW设计

## Review、警告与未覆盖

[独立只读review](training-acceptance/INDEPENDENT_REVIEW.md)检查有限公式、权限/版本、存盘、客户端取消/资源生命周期与真实联调脚本。review自身没有执行dotnet/Godot；上面的数字来自另外实际执行。

服务端构建0警告/0错误。客户端构建成功，有一项已缓存NU1900警告（只读NuGet漏洞缓存目录）；没有为消除警告禁用安全检查或安装新包。无头引擎组件最终日志无错误/警告；真实X11/Mesa录制有一项不支持切换V-Sync的驱动警告，PNG/影片及断言正常完成。

排除：手动按钮/布局/可用性、完整原战斗等价、原NPC资格/免死/死亡归属、碰撞/移动、原技能时间、全部职业/装备/状态、AI、原杀怪任务/掉落、生产负载、公网TLS部署。原GS未执行；NPC column16与旧Lua STDERR/rehash暂停分支保持暂停。

## 复现

先构建服务器和客户端，提供已核验maps_s.pak与官方Lua5.5.1桥。使用有真实显示的已授权云端环境、新输出目录运行：

```bash
python3 tools/modern_lua_business/verify_training_live.py \
  --dotnet /path/to/dotnet --godot /path/to/Godot4.6.3.NET \
  --maps /path/to/verified/maps_s.pak --native /path/to/native-library-directory \
  --output /your/fresh-training-acceptance --movie
```

脚本只对自己创建的loopback进程/新存档操作，自动执行可信导入与真实重启。`isolated-save`、`isolated-import.json`以及包含登录阶段的完整原AVI是私有临时测试材料，**不在仓库/Library交付清单**；只交付白名单安全报告、训练截图和剪出的演示视频。
