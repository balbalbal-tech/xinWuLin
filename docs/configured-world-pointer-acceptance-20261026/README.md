# NEW 配置世界：真实产品输入链路验收（2026-10-26）

## 结果与准确范围

**PASS**：独立存档、官方 Godot 4.6.3 Mono headless、实际产品 Business 场景及本机 Host，代表地图 **25 泉州 → 8 泉州府西 → 35 天波杨府**。成功轮 `20261026T120834Z` 用时 **31.015 秒**；engine / 精确导航审计均退出 0，所有本轮所属进程已停止。

这次是验证既有 **703a35ef583f58390e02f07d037593750535a3ee** NEW 世界行为，**没有产品修复**。精确程序集：

| 输入 | SHA-256 |
|---|---|
| Client | `8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991` |
| Shared | `bd1e464fa2852025e50dc8e7dfb029930551d9ea1a5e71984ccc603bc31d284d` |
| Host | `48fb0587498fc7599609869113463356ee17bc03c97875a008318224918a12ef` |

当前 main817 只是交接上下文，不等于执行了完整 main817 构建。**后续合计数文案修改或候选程序集不继承此次测试通过结论。** 输入与 PDB/来源子集见 `tested-provenance.json`。

## 验证了什么

- 三图正常鼠标事件：真实 camera 投影 → 普通 `InputEventMouseButton` → 产品 `_UnhandledInput/FlushMove` → 实际 TCP Move → 权威位置与公开 `Actor_1` 渲染位置到达。
- 三次快速点击只发首目标及末目标，中间目标被合并；末目标到达。
- 按真实 NativeNavigation 生成的边界外目标得到 `configured_world_no_path`；位置与 revision 不变，之后合法点击正常恢复。
- 真实源 polygon 之间直线阻断、但有合法绕行的近程目标：由 Host 原导航路线抵达。
- 普通 NEW 四海传送使 UI 25→8→35；跨图期间四个旧地图鼠标输入不移动新 owner，旧场景退出。
- 故意断开真实 transport：旧 queued 点击、离线点击均不在重连后重放；epoch 4→5，正常重新连接按钮及新点击成功。

数值证据：**280 个已观察权威位置、45 条可重建并审计的已接受路线、954 个渲染位置样本、950 段同一实例渲染位移，导航错误 0**。离线审计使用同版 Shared 精确 `Contains/ContainsSegment`，且权威位置须沿各自重建路线单调前进。断线期间未收到的状态不冒充已观察轨迹。

51 次计划地面点击、58 次普通鼠标按下观测。报告中的 **3051 是包含逐帧轮询的断言执行次数（27 种检查名），不是 3051 个功能**。

## 一条 WARNING 为预期断线诊断

成功日志中唯一 `WARNING` 紧随 `disconnect_pending_pointer_then_normal_reconnect`。这是产品 `Fail → GD.PushWarning` 的断线状态提示，附 C# warning backtrace；没有 `ERROR` 或 `SCRIPT ERROR`。Host 的唯一 `Connection reset by peer` 也由其 session 边界捕获。

故障控制 nonce `27249` 的 armed/acknowledged 一致；wire409 为刻意放行后关闭 transport 的真实 Move，下一帧410已是 session2重新 Join，411返回 epoch5。未发送旧 queued 目标；之后465新 Move 正常、468到达。参见 `warning-audit.json`，不将预期 warning 隐藏为“零日志”。

## 保留两次 QA-only 失败

| 原轮次 | 分类 | 后续仅改 QA |
|---|---|---|
| `20261026T114539Z` | viewport 局部坐标直接送入 window 输入，被再次 stretch；Host 正确拒绝错误目标 | 用公开 final transform 转换坐标，记录实际 `_input` 观测 |
| `20261026T115410Z` | 输入缓冲到下一帧时 camera 已跟随移动，首/末目标出现同向约0.00706 X偏移；首末合并本身正确 | 普通 parse 后调用公开 `flush_buffered_events()`，再核对派发时 camera world ray |

两次失败原始报告、脱敏 wire、日志都保留；准确 QA preimage/patch 与诊断在 `harness-corrections/`。最终 arrival、目标匹配及导航阈值**未放宽**。失败轮不是被删除、改写或算作产品修复。

## 边界与复核

这是**程序生成的普通鼠标事件输入**，不是硬件鼠标测试；验证 headless 场景节点、输入、传输与渲染坐标，**没有 GPU 像素验收声明**。不恢复原 GS 映射、不声称原传送特效、战斗或所有地图全面通过。

透明观察代理不制造/修改/重排游戏帧；只给新 epoch state 加250ms延迟以暴露旧输入窗口，并在指定下一条真实 Move 转发后关闭连接。访问 token 一律脱敏。此发布包不含 token、存档、bin/obj、程序集或地图资产。

`evidence/*/*.gz` 是确定性 gzip 的原始 JSON/JSONL，解压后的原始 SHA-256 位于 `packet-manifest.json`。成功 probe 原状态 `PASS_PENDING_OFFLINE_NAVIGATION_AUDIT` 原样保留；整体 PASS 来自随后成功的 `navigation-audit.json` 与 `process-result.json`。

在 repository/packet 根执行：

```sh
python tools/configured-world-pointer-qa/verify_packet.py
```

此命令只读核对冻结内容、脱敏、三轮分类、warning 因果及计数，**不启动 engine/listener**。精确已运行的参考源码位于 tools 的 `reference-workspace/`；它们不是通用安装包，依赖原固定工作区布局与外部受保护程序集/资产。
