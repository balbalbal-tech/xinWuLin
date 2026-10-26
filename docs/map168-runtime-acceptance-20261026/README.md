# Map168 实际运行验收 — 2026-10-26

**已运行并独立复核通过，不是计划。** `20261026T151929Z` 使用 Godot 4.6.3 Mono headless、实际客户端/服务端 TCP 与正常鼠标事件管线完成 **25 → 168 → 25**；engine / geometry audit 退出均为 0，所有本次拥有的进程已停止。

## 实证

- 1,117 / 1,117 检查通过（35 种断言名，含等待期间重复断言），32 次地面点击；33 条实际 move 包含 guide 走近，两条普通 guide travel。三次同帧点击只发首末目标；4 次旧地图输入不污染新 owner。
- Wire seq24 的168入口双精度值严格等于 `(17.777938801303524, 0, 8.04623803528476)`；epoch 2 → 3 → 4。原路面 Y=0，显示模型 +0.29 不是角色高度碰撞恢复。
- 原168场景6094个 source draw 名称/mesh/material 全匹配，98个独立实际解码纹理资源；98份纹理文件与来源元数据 SHA256 全匹配。原250 road triangles 作为显式 NEW picking surface，未伪装原 NavMesh。
- 578个显示帧（168为458），575条同角色相邻帧段；162个双精度权威位置、32条接受路线，几何审计无错误。168同角色 frame77–534连续；236帧距离**所有**权威快照均大于1e-4，排除仅20Hz快照直放。
- 凹角测试目标的直线被实际 adapter 判定不可走，实际路径经过原路面拐点；每帧相邻线段审计通过。权威导航不加容差；仅显示 float 转换最多两 ULP，解析三角形区间并集，不用稀疏采样放过孔隙。
- 越界请求 seq77 → `configured_world_no_path` seq78 → seq79；位置和 revision13 完全不变，随后能返回、再进弯道、再回25移动。
- NEW168 / radius=0 / 非原NavMesh 的 HUD与地图详情已检查；独立新 save 的 profile / config 哈希与最终25位置已核对，**存档与 token 完全不发布**。原29份 native navigation 文件哈希未变；本轮实际运行只覆盖25和168，不冒充29图全测。

## 单一复核入口

在保留本次受控 workspace 的机器运行（离线、不启动引擎或监听、不下载包）：

```sh
python -B tools/map168-runtime-acceptance-20261026/verify_recorded_run.py \
  /absolute/workspace \
  /absolute/workspace/map168-runtime-acceptance-20261026/runs/20261026T151929Z
```

入口只读具名证据、场景/导航/纹理哈希和两个公开 save JSON 身份字段，从不打开 token；自动用已建好的、哈希锁定的 `Map168Acceptance.dll` 再跑一次实际几何审计（60s timeout、固定1000错误记录上限、1MiB输出预算），核对记录。需要原受控 workspace、已装 SDK、固定 Shared / geometry / audit binary；此包不包含 SDK、产品/QA二进制或资源，不承诺在缺少这些输入的机器上直接运行。

`tools/.../qa` 保留实跑 GDScript 与完整 plan；scene仅改为相对 script路径以便复制，plan仅压缩JSON空白。`audit/Program.cs` 是实际几何审计源码，`NuGet.Config` 禁止自动包源。完整正常事件记录和显示轨迹在 `passed-run/pointer-result.json`（仅压缩空白，内容相等），脱敏 wire 已在记录时把 accessToken 替换为 `[REDACTED]`。

## 首轮失败与二次通过

`20261026T151543Z` 首轮因外部 Compile Include 导致 Godot 生成错误 ScriptPath，无法实例化 `BusinessMain`，在25挂载时失败，**0 clicks / 0 samples**。保留失败原始 engine / process / pointer 三份记录，未洗掉失败。
Root 将同1126份产品源码放入物理 project layout重编，ScriptPath为 `res://Business/BusinessMain.cs`；无产品逻辑修改。第二轮才通过。随附 root 的 PDB summary：1126 explicit inputs、3257 physical documents、0 mismatches；这是验证构建，不是发行包。

## 固定边界

不是物理鼠标硬件或GPU像素验证；guide选择通过正常公开UI信号，地面移动通过 `Input.parse_input_event` / 正常 Window→Viewport→产品输入→TCP。不是原GS配对、原168 NavMesh、角色半径、身高净空或动态障碍恢复，不声称战斗已验收。当前是单独CLI启用的 NEW point-road 测试策略，原29 native / ordinary / Blade存档未迁移、删除或重置。

实际冻结Shared SHA256：`eec2c3d4672be1ecf7f7e8718e1e2aaadb6dd1fade8dcae8f988cbe041c426a4`。物理布局实跑Client：`be8a87aecd7f75c3d8866f0c15fd427926e5fe1fb69f8b76cb6f6fdee50f4167`。Server：`0df251ac0b0320ba3bb3dec87be5a4410c35bb2dc8f63078ad1f8dc2067c005e`。Audit DLL：`ca89f0c1973f1f85411fbb21852e962a0c727c33530057571b15f7aa651082ed`。

`independent-runtime-review.json` 包含原始证据SHA、连续帧区间、入口/拒绝wire位置和独立审计结果；外部publication manifest提供每份文件的 sourcePath / 源SHA / 输出SHA / Git blob。22文件typed-reader发表包保持冻结，未改动。
