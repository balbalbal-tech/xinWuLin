> 来源范围纠正（2026-10-03）：最新要求不依赖 worlddb.bin 及其导出JSON/CSV/缓存映射。本文涉及角色、NPC、物品、技能、任务数值/规则的结果仅为历史 client-ref 重建 fixture，不是 GS 权威或 GS 玩法恢复；相关复现命令现暂停。原 Unity UI/美术及独立交互框架可保留。详见 [UI_DATA_AUTHORITY_CORRECTION.md](UI_DATA_AUTHORITY_CORRECTION.md)。

# 原控件中的配置来源声明

绑定已提交的 `RuntimeConfigurationProvenance` 契约：AuthResult 和 WorldSnapshot 中的 ValueAuthority/Notice 等字段来自经过校验的服务端。`RuntimeMode=unity-source` 不被当作所有数值仍是原始值的证据。

- 原 HUD 角色名控件的 tooltip 保留完整 Notice、ValueAuthority、修改总数、原提取基准、配置摘要
- tooltip最多列4项字段标记；超过4项或服务端已截断时明确说明列表不完整，完整差异仍以校验后的配置清单为准
- NEW-over-Unity 进入世界时，用原 Prompt 只提醒一次；重复快照不覆盖后续任务/系统提示
- 原 HP/MP/XP 窄标签保持数值或“—”，不塞来源段落，不新增状态面板
- 即使配置值为 Unity-unmodified，战斗宿主仍独立展示 NativeCombat.HostProvenance 的 NEW_RECONSTRUCTION
- 缺少 Configuration 时明确“服务器未提供配置来源声明”，不从运行模式猜来源

来源小probe12项通过，独立编译0警告/0错误，运行日志无ERROR。合成包测试不替代真实编辑配置TCP验证；服务端该验证见 `docs/native-runtime/STAGE_D_CONFIGURATION.md`。证据为 configuration-ui-build.txt / configuration-ui-probe.txt。

```sh
source /path/to/shared-game-dev-tools/env.sh
bash client/QA/run_source_ui_slice1_probe.sh SourceUiConfigurationProbe
```
