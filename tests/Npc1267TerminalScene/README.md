# NPC1267 成功终态四场组件验收

生产改动仅 View：Committed + PersistenceAcknowledged + 无 Pending/OutcomeUnknown，且 Phase 为 Active/Completed 时显示“已接取/已提交”。累计经验只显示回复 TotalExperience；按钮禁用，不主动请求、不续期、不改变 State 关联/未知结果规则。

## 已执行与边界

新的 16 源 + 官方生成器编译真实成功，57 个实际文档（16 原始、41 生成）全部嵌入 PDB。组件 MVID、PE/PDB hash 和实际执行统计见 evidence/RESULT.json。随后一次真实 Godot 4.6.3 Mono Debug API、.NET 8.0.34、LatestPatch-only headless 窗口 exit 0，四场共 317 断言（包括辅助断言），38 pointer / 6 layout / 2 pending / 4 terminal 观察。

顺序：committed_accept_terminal_960、committed_submit_terminal_960、committed_accept_terminal_1280、committed_submit_terminal_1280。交互前实际设置并检查 960×540、1280×720 视口，使用真实 Control/PushInput，不使用 EmitSignal。分别回复 Active/71、Completed/812；重复点击禁用终态按钮不发请求；关闭不发请求，Refresh 不续期。接取场包含四页确认前置；120 秒是阅读预算上界，不是网络等待期限（传输仍 10 秒）。

Harness 的 refreshSignals=1 只代表 State.Receive 返回 true。未证明 Main 接收接线、实际账本 Read、Host/store/TCP、真实奖励发放、OS 焦点/鼠标、GPU 像素或人类可读验收。成功不主动关页也不等于后续 Observe/Expire 永不关闭。原八场 833 断言是独立历史，不合并计数。原 hostfxr 失败未被本结果覆盖；宿主使用 LatestPatch，实际 CoreLib 固定 8.0.34，不允许 Minor/Major。

两份原始日志逐字相同，SHA256 均为 3e402d9c89e4bb81fff43f5707913d95c94de3a562c9db7924a5fbb8e2f2c45c；未改写日志。RESULT 只发布去路径的摘要；原始监督及 loaded receipt 的 hash 保留，不伪称摘要是原 receipt。SDK、字体和二进制需由执行环境提供。

## 可移植配方（包装后未执行 SDK/native）

准备需要当前仓库、官方 .NET SDK 8.0.428、官方 Godot 4.6.3 Mono 发行目录、source-contract.json 指定的新 Shared DLL/PDB、仓库已有 SimHei 字节。Shared 必须与合同 hash 一致，不接受旧八场 Shared。prepare.py 只复制/验证输入，不下载、不运行工具。输出目录必须全新。

```sh
python tests/Npc1267TerminalScene/prepare.py --repo "$REPO" --sdk "$SDK" --godot "$GODOT_DIST" --shared "$SHARED_DIR" --font "$FONT" --out "$OUT"
```

在独立有界环境中为 HOME、TMPDIR、DOTNET_CLI_HOME、XDG_RUNTIME_DIR、XDG_CACHE_HOME、XDG_CONFIG_HOME、XDG_DATA_HOME 提供私有可写目录。DOTNET_ROOT 指向 SDK；DOTNET_ROLL_FORWARD=LatestPatch；COMPlus_GCHeapHardLimit=10000000（十六进制 256MiB）；关闭诊断。仅在具有相应资源窗口时运行：

```sh
"$SDK/dotnet" "$SDK/sdk/8.0.428/Roslyn/bincore/csc.dll" @"$OUT/compile.rsp"
python tests/Npc1267TerminalScene/bind_contract.py "$OUT"
```

binder 原始读取 PE/PDB，不加载 CLR；核对全部原始与实际生成文档、嵌入源码、五模块、资源并打印新合同 SHA256。不预填新 MVID 或生成文件数量。将打印值设为 CONTRACT_SHA 后，使用该环境的官方引擎：

```sh
"$GODOT_ENGINE" --headless --rendering-method dummy --rendering-driver dummy --path "$OUT/project" --log-file "$OUT/runtime/godot.log" res://Bootstrap.tscn -- --identity-contract "$OUT/loaded-contract.json" --identity-sha256 "$CONTRACT_SHA" > "$OUT/native.log" 2>&1
```

严格日志结构检查不是执行/身份成功的替代。必须另核实际退出码、五模块 loaded receipt、原始双日志和前后输入保护。原执行采用 60s 工作/30s 清理目标、单/组 RSS 512/640MiB、全输出 26/28MiB（含外部 64KiB）、双日志各 64KiB，采样不是内核强制隔离。此可移植配方没有内置上述监督，执行方必须自行提供，不应直接用于无人值守无限制运行。

只读验证本发布包的真实日志：
```sh
python tests/Npc1267TerminalScene/test_package.py
```

此命令不运行 SDK/native；重建产物受路径和 InputIdentity 内容影响，不要求复现历史 MVID，必须重新绑定。
