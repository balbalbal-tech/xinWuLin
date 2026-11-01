# NEW 已记录任务：前往交付 NPC

本次仅修改 3 个 Client 源文件。在既有 1204 Active 导航之外，为已记录的 1204–1208 `AwaitingSubmit` 事实提供显式“前往交付NPC”入口。只移动到来源核定的 NPC 并停靠，不打开 NPC、不 Inspect/Prepare、执行任务、提交或领奖。静态目标不是操作权限。

- 1204/1205 → map1 的 13421；1206 → map1 的 13548；1207/1208 → map1 的 13422。1206 的原 Guide 目标是 MapId=1、LandmarkId=2，不能把字段顺序误读为 map2。
- 保持所选 quest/category/progress/source 的 fresh 日志复核、唯一 sequence/single-flight、owner/life/epoch 失效边界与一次预期跨图。NEW 60 秒总期限不重置；原路径及测试预算不变。
- 取消只停止后续导航，不能撤销已启动的普通移动/Travel。`Started`/`Attempted` 不代表 socket 已写或 Host 已提交；实际入场及新日志才是继续依据。协议不新增 instanceId 保证。

## 分层证据

- 原执行纯测 184 checks：生产 Intent/日志 State 与 Shared 合同，身份和五任务正例均为 synthetic。1207/1208 的 careerMask8 正例不代表当前普通创建可进入该职业分支。
- 完整 Client 编译 112.23 秒，0 warning/error。Host/Store 未重编或改源。
- R 是合法准备窗，不是全窗只读：Main 51 checks / 36.709 秒、joint 26、Store 完整 110→115；唯一 Talk 进度写在 113，使真实 1204 Active0→Ready1，XP0、无 Submit/奖励，随后原 guide 1→3。4 个 RootMarker 独立核验。
- N 独立继承完整 R115：Main 47 checks / 34.240 秒、joint 21、Store 完整 115→119，仅两次 Resume、Travel 和 position 写。真实 3→1 后 fresh 同一 Ready 事实、到 13421 停靠，零 NPC/任务请求；6 个 RootMarker（117×3、119×3）确认 Ready1、XP0、无奖励、装备/生命/目标不变。导航有 Move/Travel，不称全窗零存档写。

## 不同 Shared 的限定证据

新 Client Shared `42f03179…` 与固定 Host Shared `5f757851…` 不是同字节。原严格 Compare01 FAIL 保留。独立核对 263 个 Shared 输入及 88 个项目配置（87 个 csproj/props/targets + NuGet.Config，无 global.json）逐字相同；21472 个方法的 IL、MaxStack、InitLocals、LocalSignature 和 EH、16 项初始化数据及资源相同。除 MVID 外，metadata 的 17 个差字节仅属于 16 个 FieldRVA 地址列、各 +8。此为限定 managed 实现兼容证据，不是整个 PE 等价或 DLL 相同；实际新 Client→固定 Host 另由运行门核验。

## 复核与限制

测试 Program.cs/csproj 保留实际执行原字节及 QA 相对依赖布局，需要对应 pinned Shared、State 和环境，不保证干净 checkout 即独立运行。原含角色私值的 Main probe、存档、原始流量不发布；安全摘要保留其 hash 与范围。

实际任务范围只 1204 Ready；1205–1208 仍为来源与 synthetic 覆盖。本包不升级旧全31图 binary 矩阵，不宣称全部任务闭环、原版自动做任务、GPU/像素或 Windows 启动验收。原 af2ed 纯测稿未运行，实际采用最终 0e856 输入集；不倒改历史状态。
