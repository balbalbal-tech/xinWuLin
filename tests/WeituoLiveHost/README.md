# GS38 韦陀拳：正常客户端 UI / TCP 入口

这是显式 QA 场景，复用现有正常 BusinessMain、真实 Host TCP handler、原控件及 Saved 消费链。不改变生产入口、不预置账号/存档、不写注册密码，不调用 adapter.Play，不合成 Saved，不修改命中随机数。

## 构建与运行

由持有项目独占执行租约的调用方构建客户端及测试 Host，本目录准备过程不启动 SDK、Godot 或 Host。使用已验证的 .NET 8 SDK / Godot 4.6.3 Mono 和项目要求的原生库环境。

1. 构建 client/Jianxia2.Client.csproj。
2. 构建 tests/WeituoLiveHost/WeituoLiveHost.csproj，取得输出的 Jianxia2.BusinessHost.Tests.dll。
3. 调用小运行器，路径必须绝对且 output 不存在，其父目录已存在：

```sh
python3 tests/WeituoLiveHost/run_WeituoLive.py \
  --source-root /absolute/project/tree \
  --maps /absolute/maps.json \
  --dotnet /absolute/dotnet \
  --host-dll /absolute/WeituoLiveHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll \
  --godot /absolute/Godot_v4.6.3-stable_mono_linux.x86_64 \
  --output /absolute/fresh-weituo-run \
  --lease-granted
```

可加 --headless 做结构/流程验收，不能据此声称像素已检查。音频使用 Dummy，验证原 wtq 的真实节点、播放启动和自然结束，不声称实际听到声音。运行器不构建、不下载、不启用新权限，继承调用方已验证的显示/原生库环境；总观察保护为480秒。

单独启动时：

- Host：dotnet Jianxia2.BusinessHost.Tests.dll --source-root ABS_TREE --maps ABS_MAPS --output ABS_FRESH_HOST
- 读取 Host ready.json 的 port。
- Godot：设置 WEITUO_LIVE_OUTPUT=ABS_FRESH_CLIENT、COMBAT_TEST_LIVE_HOST_OUTPUT=ABS_HOST，再执行 --path ABS_TREE/client res://QA/WeituoLiveProbe.tscn -- --business-port PORT。

## 实际路径与检查

- 正常注册、创建默认男1011、进入泉州、真实世界测试 NPC。
- NPC升级60、学习1245、授予原19件装备；原包裹/物品提示装备 detail0/particular4219/WeaponType0 拳套。
- 正常外出地图105的40人形部署；原 SpellStudy 第3页 OriginalStudy306 选择38级1，绑定原HUD第8格。
- 一次原导航地面移动进入38默认0.96米范围，再正常目标选择。
- 原 HUD 根控件真实鼠标按下/释放，一次施38；读取真实 Saved 的完整同operation有序 Cast、Damage或Miss、Hurt（命中）、反馈、Completed，核对资源及CAS推进、Main采集和五参数receipt消费结果11072。
- 每帧只读观察原123曲线采样和48顶点/117索引Ready，在NEW166ms前没有命中、Hurt/Death或伤害/Miss文字；Saved已更新而显示反馈延后。
- Damage>0且Hurt后，检查七层原Hit与一次wtq；Miss则不出现Hit或wtq；等待全部自然结束，再取真实poll确认不重播、不再次扣费。
- 默认命中规则原样保留。首个Miss会记录，允许最多三次独立正常新cast；每次重新正常选目标、等待完整CanCast冷却/目标/范围/资源门禁。真Hit即停止，没有+200ms第二击，没有改seed或公式。
- 正常返回泉州、离开角色、退出登录、原生加载静止、释放所有拥有的节点；之后请求Host停止，冷构造验证完整真实存档且字节不变。

## 输出含义

- RESULT.json：运行器汇总和真实Host冷验证结果。
- client/RESULT.json：实际断言、每次Saved、只读逐帧观察、清理结果。
- client/observations.json：输入手势/正常操作/移动诊断，没有注册控制内容。
- host/ready.json、host/completed.json：真实默认策略、Host停止及冷验证。
- host/private-save：正常账号产生的私有存档，勿作为报告附件公开；不包含明文注册密码。

PASS：至少一次真Hit且正常流程及冷验证通过。PASS_MISS_ONLY：最多三次均真实Miss，Miss流程通过，但Hit/七层/wtq分支未证明。未发生的分支明确标记unobserved。FAIL表示任一实际断言或清理/冷验证失败；不会把未运行或失败写成通过。

尚未声称：原版伤害公式、原二段/组合链、未解析的Go Addressable别名、Unity粒子随机流完全一致、像素相同、真实音频可听。166ms为原表默认值用于NEW显示时钟。
