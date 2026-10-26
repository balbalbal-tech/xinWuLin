# NEW 配置世界：启动器与 29 地图交付核验

核验日期：2026-10-26。仓库：`balbalbal-tech/xinWuLin`。固定核验版本：`ffcc5b1e0b7b704367d106320b06c3a67a42be58`。

## 结论

- **29 张地图的 116 个核心文件与 20,337 个必需 PNG 均已在该 Git 版本中，未发现缺件。** 对这些文件，一次成功、完整的 checkout / pull 即可取得；不需要把本轮云端缓存另行拷给用户。
- **启动器两文件增量通过 44 项静态 / Python 纯模型检查。** 冻结的 19 文件没有变化，增量 manifest 的前置 SHA 与文件 SHA 均吻合。
- **已移除 NEW 启动器的强制全库 editor/import。** 已核查的 NEW 运行时消费者直接读取原始 PNG/TTF/model 字节，不需要每次启动生成整库 import 缓存。
- **尚未据此证明用户本机拉取完成、Windows 原生 PowerShell 启动或实机渲染成功。** 本 executor 没有 PowerShell；没有把 Python 模型冒充 PowerShell 执行。
- **29 不是 189。** 另外 160 条配置记录仍不在这份地图字节完整性结论中。

## 地图资源证明

完整地图 ID：`1, 2, 3, 4, 5, 7, 8, 9, 12, 14, 22, 25, 27, 29, 33, 34, 35, 36, 37, 38, 39, 41, 67, 71, 86, 93, 105, 107, 134`。

| 文件组 | 文件数 | 实际字节数 | 结果 |
| --- | ---: | ---: | --- |
| 每图 map / navigation / ground / rendering | 116 | 714,760,579 | 当前本地内容重算 SHA256 与 Git blob，逐项匹配固定远端版本证据 |
| 渲染闭包所需地图 PNG | 20,337 | 700,481,668 | 当前本地内容重算 SHA256 与 Git blob，全部匹配历史逐文件解码回执 |

PNG 的版本连续性不是猜测：

1. 所有 20,337 个所需目标路径都有 `c68294fadf3699c5e9892bf28839a628f893071d` 下的逐文件 connector 解码字节 / Git blob 回执。
2. 本轮重新查询上述旧版本与 `ffcc5b1e` 的 `client/assets/maps` 父目录。
3. 两者 `textures` 子树 SHA 均为 **`2d208b31ad6ab92ba996f0fee53685c3fc707f7d`**。Git 子树身份完全相同，历史逐文件路径与内容证明因此传递至当前固定版本。
4. 当前 Contents 首 1,000 条还独立确认了 500 个所需 PNG 的路径、大小和 Git blob 一致；其余条目包括 `.png.import`。

完整 textures tree 请求仍返回 `Transport closed`，故未把该失败请求当作证明；也没有把 Contents 的 1,000 条上限当作完整目录。本地只含所需 PNG 的重建子树与远端整体子树不同，**不能推出远端缺图**。

机器可读完整结果：`remote-29-map-asset-closure.json`；新鲜父目录证据：`remote-map-directory-continuity.json`。完整结果逐文件记录了本地重算的 SHA256、Git blob 与文件大小。

## 启动器增量

`launcher-supplement/manifest.json` 仅覆盖：

- `client/Business/New_ConfiguredWorldMain.cs`：header 增加 `Theme=Ui.MakeTheme()`，其他字节与冻结主入口一致。`Ui.MakeTheme -> SourceFonts.Load` 直接读取原 `simhei.ttf` 字节，因此字体加载本身不以 Godot import 为前提。
- `scripts/Start-ConfiguredWorld.ps1`：复用用户已有 Godot 可执行文件路径，不迁移旧存档、不导入旧玩法开关、不重写旧 JSON。正常 client 路径按 build → 检查 DLL → launch 顺序执行，build 失败不启动 playable client；`-NoBuild` 跳过 build。最终版本不含 `--editor` / `--import` / `--headless`，避免不必要的整库导入与额外缓存。

Godot 路径优先级：显式 `-Godot`；否则先读取 `business-launcher.local.json`、再由 `mobile-field-combat.local.json` 中存在且有效的 `Godot` 覆盖；之后才找已知目录、PATH `godot`、交互输入。存在但损坏的 JSON 或非法 `Godot` 值会失败关闭，而不是静默使用其他配置。

44 项检查覆盖 manifest 链和冻结字节、唯一 header 改动、Windows 前置检查、独立新档/token、仅 Godot 属性复用、失败阻断、禁止全库 editor/import、BAT 目标与退出码，以及显式/旧 JSON/候选目录/PATH/提示输入的纯模型与非法输入。结果见 `launcher-supplement-check.json`。

SHA256：

- 冻结 19 文件 manifest：`5d23e8b6b8aea094aab8b1775170bc8ca0529eb242fe6001f71b2e4ceb52312b`
- 两文件增量 manifest：`b6b97e602d934e2f99c2f492ef723f815a32e5ca48737be5ad3f43a8ae286eb1`
- header 文件：`cd7b6fecec79e409ec799d1b16a7f58c633ff0e59e6c387cffa5648f1e75ab52`
- PowerShell 文件：`107ea36c722ea2edf9ca43561fabeda7fe143ea73c5cc03a2bfe0c2cffaa1695`

## 复跑与验收边界

从本轮 scratch 根目录运行：

```sh
python prepare-full-world-entry-20261026/launcher-audit/verify_remote_asset_closure.py
python prepare-full-world-entry-20261026/launcher-audit/check_launcher_supplement.py
```

这些核验不启动 listener/引擎，不编辑共享工程，不执行 Git 写入、发布、分支创建或旧存档修改。C# 最终编译与 NEW31 可视验收由相应集成 lane 记录，不计入此处的 44 项检查。

尚待实机闭环：用户 checkout 的实际文件状态、PowerShell 原生解析与进程退出、真实客户端启动和渲染。全库 import 已有意删除，不作为此入口的待验收步骤。不能因为本报告资源闭包通过就宣称这些阶段已通过。
