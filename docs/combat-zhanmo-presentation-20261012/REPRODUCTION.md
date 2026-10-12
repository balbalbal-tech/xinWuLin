# 复现

在同一完整仓库树构建 Host、Shared 和 Client；使用匹配 Godot 4.6.3 Mono 的 .NET 8 工具链、原地图包及项目原生 Lua 库。Client 引用已经构建的同一 Shared，禁止一次 Client Rebuild 清理正在复用的 Host/Shared 产物。原地图、角色、NPC和界面全部资源必须可读取。

1. 构建 tests/ZhanmoLiveHost/ZhanmoLiveHost.csproj。给 launcher 传 --source-root 仓库绝对根、--maps 原maps_s.pak、--output 独立新输出目录。读取其 ready.json 的实际随机端口；该宿主使用真实 BusinessServer 构造函数、默认90%命中规则和独立存档。不要编辑已有玩家存档。
2. 构建 Client。用 tools/zhanmo_wire_contract.py prepare --project 客户端根 --producer 实际Client DLL --output 尚不存在的prepared.json --target 105004，记录同一文件SHA256。
3. 为新的客户端进程设置 ZHANMO_WIRE_PREPARED、ZHANMO_WIRE_PREPARED_SHA256、ZHANMO_WIRE_LIVE_OUTPUT（新空绝对目录）、COMBAT_TEST_LIVE_HOST_OUTPUT（宿主输出目录）。运行 Godot --headless --path 客户端根 --audio-driver Dummy res://QA/ZhanmoWireLiveProbe.tscn -- --business-port 实际端口。
4. fixture以真实鼠标事件操作当前正常界面：注册/建男角色、泉州测试NPC提升60级和学全部、获取装备并装备刀、进测试地图、技能书选斩魔一级绑定第8槽。按原导航一次地面点击绕障到位，选定无赖后仅点击一次原快捷栏；接收真实Saved，再返城和正常登出。不要因自然Miss重试或修改命中率。
5. fixture成功登出后写stop.request，宿主正常关闭并用真实Store冷启动验证原存档未被改变。核两个进程自然0、host/completed.json、客户端RESULT以及 tools/zhanmo_wire_contract.py read --directory 客户端输出 --manifest 同一prepared.json。其严格消费者重读原观察、输入手势、回执、骨轨和几何；准备文件或单个PASS标签不足以验收。
6. 原组件场运行 res://QA/ZhanmoNodesProbe.tscn，JIANXIA_ZHANMO_NODES_OUTPUT 选择尚不存在的绝对路径；结果用 tests/CombatTestZhanmo/validate_nodes.py 和同目录 NODES_CONTRACT.json 检查85有序要求。35/36、39以及来源回归分别遵循已发布复现说明，使用同一个新Client并分别保留104/61/30结果。

本仓库合同保留准备期状态字段；实际是否运行及通过以对应 RESULT.json/原日志为准。自动测试需要有界单场超时和拥有进程清理；不要在结果未知时重新发起同一次请求。
