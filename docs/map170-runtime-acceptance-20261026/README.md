# 170实际运行验收（含168回归）— 2026-10-26

**第二轮实际Godot运行与独立复核PASS。** Run`20261026T154413Z`完成 **25 → 168 → 170 → 25**，syntax/engine/geometry-audit均退出0，fresh save身份匹配，冻结输入未变，所有本次子进程已停止。

## 已运行的证据

-2,269/2,269断言通过（43种名字，含等待期间重复断言）；65次地面正常鼠标输入、66条move（含guide走近）、3条真实guide travel；71次正常鼠标press分发包含6次旧地图事件。两图同帧三击分别只发首末目标；旧事件未污染新owner。
-Wire seq197的170入口严格double等于 `(30.81443920597059,0,15.549697909108614)`；168入口不变；地图epoch2→3→4→5。入口Y=0，+.29只是视觉模型偏移。
-170原9332个source draw名称/mesh/material检查、112个实际解码独立Texture2D、319原road triangles；168回归6094/98/250。两图210份PNG文件与来源SHA再次核对。
-1,128个显示帧，1,124条同角色相邻帧段；334个权威位置和64条接受路线，严格几何审计0错误。显示边界点与相邻段的两ULP回退计数**均为0**；未放宽权威导航。
-168 frame81–538共458帧、170 frame541–1089共549帧均连续；分别238/313帧与全部对应服务端快照距离>1e-4，证实路径平滑而非快照跳格。每帧线段仍合法，不用中间点稀疏采样掩盖凹角。
-两图均有真实直线不可走而曲折可达的路线，完成正常鼠标绕路与返回。170实际导出曲折路长6.656208755250253。两次越界真实host返回`configured_world_no_path`，均保持位置和revision不变，之后恢复移动并回25。
-NEW/radius0/非原NavMesh HUD和地图详情已检查；原29份native导航文件哈希未变。独立新save的profile/config/最终25位置已核，存档和token不发布。

## 单一离线复核入口

```sh
python -B tools/map170-runtime-acceptance-20261026/verify_recorded_run.py \
  /absolute/workspace \
  /absolute/workspace/map170-runtime-acceptance-20261026/runs/20261026T154413Z
```

需要保留本次受控workspace、已有SDK、Shared/源几何和固定审计DLL；入口不启动engine/listener，不下载依赖，不打开token。会重新执行哈希锁定的实际几何审计（60s超时、源码限制最多1000错误记录、1MiB输出预算），独立检查wire、连续帧、入口、拒绝、纹理和native哈希。成功结果保留在`independent-runtime-review.json`。

`passed-run/pointer-result.json`只压缩空白，完整语义与实跑记录相同；wire在最初记录时即脱敏accessToken。tools保留实跑GDScript/plan/observer/实际C#几何audit源码；scene只调整为相对script路径，plan只压缩空白。源码仅用于检查/受控构建，此包不含二进制、SDK、原资源或完整运行工程。

## 保留首轮失败与安全修正

首轮`20261026T154032Z`在25角色挂载时因`asset_symlink_refused`被已有安全策略拒绝，0点击/0显示样本；保留原始engine/process/pointer记录，未将失败抹去。Root把新170工程assets物理化为20,719文件，共1,481,134,688字节，原symlink staging另存；**没有改产品代码、没有弱化symlink拒绝策略**。第二轮才通过。

物理client直接复用最终1126源文件编译结果，Release→Debug逐字节stage，无第二次产品源重编。346个生成ScriptPath逐条检查均project内，BusinessMain为`res://Business/BusinessMain.cs`；root PDB核3257物理文档匹配。`runtime-layout-summary.json`区分root完整物理化receipt与本QA独立核验范围，不冒充重复审计全1.48GB。

## 固定版本与范围

显式双端CLI：`--configured-world-navigation NEW-map168-map170-point-agent-isolated-test-v1`；profile仍`new-configured-world-v1`，config SHA `b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8`。

-Shared：`caffd95467e2a35f7628b6311469893915eb0a622a82c2c6d71d49393a2f38b3`
-Client：`41e2e895c2ad7dde0df817deb55c4d4e42900960335c5ee7808716876ad18560`
-Server：`6cae5239b04643e9ba2b464a446516b1863be2720457a8b5dcc9c0b6755ac3ed`
-Audit DLL：`22561e00b9c1f5b1aef4b50145c57a6dd777482de1af8b0b888886d09e53ba02`
-Integration manifest：`138c5451b983ae65c95bd3d21d280bf524a92b3629561940ef518824ffb6cab8`

这是headless实际正常输入/TCP/scene-node验收，不是物理鼠标硬件或GPU像素检查。Guide通过普通公开UI信号；地面行走通过真实InputEventMouseButton正常管线。不是原GS、原168/170 NavMesh、有限角色半径/高度净空/动态障碍恢复，不能据此宣称全29图或战斗已验收。169仍未注册/未准入。现有168发表包及typed-reader22文件包保持冻结。

外部publication manifest逐项给出path、sourcePath、源SHA、输出SHA和Git blob；无save/token/bin/rawassets。
