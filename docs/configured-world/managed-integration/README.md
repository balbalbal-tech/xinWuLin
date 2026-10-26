# NEW 独立世界：托管运行时验证

**结论：保留的运行结果 PASS，且已与最终入口源码及当前 semantic Shared 产物核对一致。** 本包是对既有成功运行的源码/产物追溯，不是再次执行运行测试。

> 原 worlddb 仅作为 **NEW 临时独立世界**的数据输入；原版 GS 地图配对、GS Lua 和原版 authority 均未恢复。812 条 NEW guide 是临时全连接导游路线，不能表述为原版路线恢复。

## 实际覆盖

| 范围 | 已验证内容 |
| --- | --- |
| 执行对象 | 通过反射调用实际生产 `NewConfiguredWorldHost.Serve`，使用生产帧编解码和内存双工 Stream；没有替身版移动/传送算法 |
| 地图与旅行 | 29 张已具备原生导航的地图；同一会话沿 Euler 回路完成 812 条有向 NEW guide 边；37 条可用 retained portal 分别执行实际传送 |
| 人口会话 | 849 次旅行退役旧人口 owner，清空旧实体、撤销旧 generation 回调和待复活；新 epoch 的 roster 分页交付并确认 |
| 移动与过期命令 | 每图一条短距移动，共 29 图、232 个姿态样本；路径段/速度界限及命令 revision 检查；30 条旅行期间排队的旧命令被排空；拒绝旧 scope、伪造 portal、越界目标 |
| 存储与重连 | NEW 角色名及两个测试库存项保持；重连撤销旧 epoch；人为制造独立测试文件替换失败，验证故障锁存、无 finally 覆写、冷重载恢复；错误 access token 拒绝 |
| 复活与路线接续 | 人口 owner 的确定性时间推进验证 30 秒临时复活、旧 epoch/generation 撤销及卸载取消；37 条 retained 路线均有导游入口到 portal、arrival 到目标导游的有界导航路径 |

retained 路线测试会将每个独立 NEW 测试角色初始化在该 portal 的来源位置，再执行真实 Serve 传送；导游入口到来源/到达点到导游的接续是单独的导航可达性检查，**不是**实测客户端走完全程。

29 图内有 **6,923 条不同的 retained 人口记录**：748 NPC、6,097 Monster、78 Portal。全人口配置含 30,177 条记录、目录有 189 张地图，不能据本次结果称全部地图都可运行。

`checks=287274` 是重复执行的断言次数；`rosterFrames=9655`、`rosterEntities=218641` 是多次旅行重复发送的帧/记录次数，**都不是独立玩法、独立实体或全游戏覆盖数**。正式范围以以上行为与 29 张地图为准。

## 源码与输入绑定

- 最终入口 manifest SHA256：`5d23e8b6b8aea094aab8b1775170bc8ca0529eb242fe6001f71b2e4ceb52312b`。
- 最终入口 / runtime / population 三个上游 manifest 的 19 / 11 / 14 个文件全部匹配。
- 9 个生产 Compile 输入、2 个配置输入与当前 `semantic-integration-20261025/src` 字节一致；29 个 navigation payload 匹配目录固定 SHA256。
- 实际 managed DLL/PDB 身份一致，15 个 PDB 源文档全部与当前字节一致。Shared DLL/PDB 与 semantic 当前产物一致，其 178 个 PDB 源文档和 9 个实际嵌入资源也全部匹配。
- Shared DLL SHA256：`bd1e464fa2852025e50dc8e7dfb029930551d9ea1a5e71984ccc603bc31d284d`。
- 细目见 `input-audit.json`、`pdb-input-audit.json` 和原样保存的 `upstream-manifests/`。原运行结果的 SHA256 保留在审计中；公开 `integration.json` 仅删除本地 `saveRoot` 字段并补充边界说明。

这是一份**事后核对**：原结果没有内嵌运行前完整 digest 清单；PDB 能证明当前源码与保留构建产物一致，不是第三方签名的执行证明。没有发现需要重跑耗时测试的源码差异。便携复现器仅改路径/输出 plumbing，已通过独立编译；未再次执行整个运行矩阵。改动见 `reproducer-plumbing.diff`。

## 复现（不启动 listener）

需要 Python 3、已安装的 .NET 8 SDK，以及精确的生产源码、29 图导航和已构建 Shared DLL。默认 Shared 位于 `REPO/shared/bin/Release/net8.0/Jianxia2.Shared.dll`；可用 `--shared` 指定。输入不匹配即停止，不重建/修改共享源码或 Git。

```bash
python3 tools/configured-world-managed-integration/reproduce.py \
  --repo /absolute/repository --maps /absolute/assets/maps --verify-only

# 只编译便携复现器，不执行运行矩阵：
python3 tools/configured-world-managed-integration/reproduce.py \
  --repo /absolute/repository --maps /absolute/assets/maps \
  --dotnet /absolute/dotnet --build-only --output /absolute/new-build-check

# 需要重新实测时，去掉 --build-only；输出目录必须为空：
python3 tools/configured-world-managed-integration/reproduce.py \
  --repo /absolute/repository --maps /absolute/assets/maps \
  --dotnet /absolute/dotnet --output /absolute/new-managed-run
```

复现器在独立临时目录编译，NuGet sources 为空，不构建共享项目；运行前后检查固定输入。临时 access-token、character/profile 存档和编译缓存在结束时删除；输出仅保留日志、结果及复现摘要。随包不含任何临时 token、测试存档、二进制或缓存。

## 明确未覆盖

没有运行 TCP listener、Godot 引擎/渲染/实际点击、GS Lua、旧角色存档迁移、多人联网或原版 combat/reward/quest/AI parity。本结果不代替 Windows 启动器、客户端视觉或端到端验收；临时 NEW 规则也不代表原版 GS authority。
