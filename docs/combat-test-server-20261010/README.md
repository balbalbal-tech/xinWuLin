# 独立战斗测试服务端

本交付基于 main `d8cc4cbf617ad9c3c94e22c2c79e9c253b856925`，提供默认关闭、独立存档的战斗测试服务端与可在仓库路径复现的测试。客户端原 UI 的实际控件、渲染及联机闭环仍须单独验收；本交付不修改客户端 C#，不表示完整用户体验已发布。既有 NPC 靠近停距修正全部保留。

## 范围与隔离

显式 `--enable-combat-test` 才启用。必须选择新的空数据目录；已有普通存档不得改标为测试存档，带测试标记的存档重启仍须显式启用。不要复制真实账号、密码或普通游戏存档到测试目录。服务端只监听 loopback。

泉州新增测试 NPC，位置 `(76, 0, 79)`、原模型 `npc_10094`。五个独立的持久事务分别提供：升至 60 级；学习已配置门派技能；发放测试装备；补充药品；传送到泉州府西 GS105 / Unity10008。服务端决定 NPC 接触、菜单凭证、角色归属、导航、装备、技能消耗、命中和伤害，客户端只提交请求。

技能学习范围是原 GS 表中 Faction 为正的 1,245 行，全部学习为 1 级；数字门派字段不等于所有门派玩法完整还原。仅其中 136 个非派生、单目标候选使用 NEW `test-proxy-single-impact` 执行，其余 1,109 项只学习，不可施放。完整逐行说明见 `SKILL_SUPPORT_MATRIX_FULL.json`。原技能的子阶段、连招、持续/范围/弹道机制、原生伤害和专属特效均未完整还原。GS35/36 可沿用已有主阶段视觉适配，也不改变此服务端代理规则的性质。

装备使用六张原始物品表与固定目录，包含 19 件测试装备；三类来源药品各补到 990。野外五类目标为原配置的小白兔、小灰兔、小黑兔、无赖、小野猪。保留原模板、HP、属性、原始坐标及种群信息；当前只选择每类一个可达出生点，不是原地图完整怪物密度、刷新或 AI。回泉州动作可在地图尚未 Ready 或角色倒地时使用，并为测试角色复活/补满；成功旧 nonce 再次提交只查询原结果，不会再次补满或传送。

## NEW 临时战斗规则

默认规则：90% 确定性命中；每次接受施法消耗 1 MP 和 1 体力；冷却 1,000ms；距离取原 UseRange×0.01 并限制在 0.5–12 世界单位，另须服务端导航段校验。武器要求是 NEW GS 位到原武器 detail 0–14 的映射，bit15 代表空手，-1 无限制，不声称 GS/Unity 位掩码完全相同。

物理单目标代理伤害为 `(等级×2 + 已装备原武器物理伤害均值) × (100 + 技能等级×5)/100 - 原目标外防`，命中至少 1，最多扣剩余 HP。存活目标每次被接受的施法后反击一次，取原物攻 BONUS 均值加原模板等级减装备外防，至少 1；把该 BONUS 当作攻击值是 NEW 规则。没有自动追击、掉落、经验、原生脚本或完整状态效果。可使用 `--combat-test-rules` 指定有界服务端规则；已有历史绑定规则摘要，不能静默改规则继续读同一测试存档。

部署标识为 `new-combat-test-gs105-five-original-models-v2`，战斗策略为 `new-source-monster-single-impact-five-models-v2`；早期三模型测试存档不兼容，应新建目录，不能自动迁移。

## 启动与依赖

需要 .NET 8 SDK，原项目 `maps_s.pak` 与平台匹配的原有 Lua 桥接库。它们由现有部署流程提供，不包含旧 GS 可执行程序，也不是本次提交的新二进制。测试验证过的 maps_s.pak SHA256 是 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`；Linux 桥接库验证值见 `ASSET_DEPENDENCIES.json`。使用原项目对应平台的构建/库加载说明；不同平台库不会与 Linux 文件有相同 hash。

Windows 用户可用 `scripts/Run-BusinessServer.ps1 -EnableCombatTest` 显式启用，并传入一个不存在的新 `-SaveDirectory`；测试恢复必须同时传 `-Resume -EnableCombatTest`。脚本用模式标记阻止普通/测试存档混用，旧 v1 标记仅兼容普通恢复，不迁移或修改角色存档。完整命令、NPC 检查表和当前客户端边界见 [Windows 战斗测试启动](../windows-combat-test-launcher-20261010/README.md)。最新客户端已接入第五项野外传送，并完成 [C1 Linux 无头联机验收](../CombatTestC1Live/README.md)；原文描述的是本服务端交付时的边界。后续 [C2 独立验收](../combat-test-client-c2-items-20261010/live/README.md) 已通过 278 项真实检查及换装/服药停机读盘，补足旧 C1 未测的背包范围；FX 与 C2 合成版本仍在另行验收。上述 Linux 结果仍未证明 Windows 端的背包装备/用药、实际画面、音效或完整原版战斗机制。以下仍保留直接启动 Host 的说明。Windows 须使用平台匹配的 `business_lua.dll`，不复用普通存档；不要把 Linux 服务端测试结果当作 Windows 端到端实测。

在仓库根执行（将 `<maps_s.pak>` 和 `<new-empty-save-dir>` 替换为自己的路径）：

```sh
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj --configfile tests/CombatTestNuGet.Config
dotnet server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll --business-data server-business/ModernLua/data/npc-learning --maps <maps_s.pak> --data-dir <new-empty-save-dir> --adventure-navigation server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz --enable-combat-test --combat-test-map-data server-business/Online/CombatTestMap/Resources --combat-test-item-data server-business/Online/CombatTestItems/Resources
```

普通模式不传 `--enable-combat-test`，并继续使用各自普通存档。普通 World 报文不输出 combatTestPolicy 字段、不增加测试 NPC，测试请求被拒绝；已通过实际 raw World 兼容断言。这是测试范围内的普通模式兼容，不是每个旧客户端版本全部功能的回归保证。旧客户端没有本次测试 UI，不能凭服务端更新体验测试闭环。

新增服务端 map/items 资源已全部进入项目 Content 输出；不要求外部 MapSources 目录。地图测试的小型 `combat-test-map.json` 是 NEW 呈现清单；三份地图 sidecar、382 张地图纹理、五套原怪物模型/纹理和字体均已在基线仓库，无需重复发布。完整 clone/checkout 必须包含它们，详情见依赖清单。

## 在仓库路径复现测试

两个项目都直接引用仓库内生产 Host，不引用预编译私有 DLL 或云端路径。它们有相同友元程序集名，但各自独立输出目录；请分别运行。测试需要可写的临时目录，结果目录应放仓库外；生成的测试账号/存档只供本地测试，勿提交。执行前按实际机器限制内存/进程；容量阶段会产生真实持久化记录。

```sh
dotnet build tests/CombatTestHost/CombatTestHost.csproj --configfile tests/CombatTestNuGet.Config
dotnet build tests/CombatTestNpc/CombatTestNpc.Tests.csproj --configfile tests/CombatTestNuGet.Config
dotnet tests/CombatTestNpc/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll <quick-report.json> <repo-root> quick
dotnet tests/CombatTestNpc/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll <capacity-report.json> <repo-root> capacity
python tests/prepare_combat_test_fixture.py <repo-root> <new-fixture-directory>
dotnet tests/CombatTestHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll <new-fixture-directory> <maps_s.pak> <unique-report-directory>
```

fixture 校验的是 Git 原字节。本次仅在 `.gitattributes` 追加 21 个精确资源路径的 `-text` 保护，保留既有规则、不改 C# 设置；包含 11 个原始/固定配置资源，以及实测受自动换行影响的新地图清单、8 个 npc-learning base64/JSON、泉州导航来源说明。已在 Linux 临时 Git 仓库以 `core.autocrlf=true` 实际 checkout 全部 423 项依赖，逐项恢复相同原字节；用户无需关闭 autocrlf。该验证不等于 Windows 游戏启动/运行已验收。

TCP 测试先用固定清单生成 423 文件、29,730,208 字节的轻量 SOURCE_ROOT：402 项客户端资产与 21 项服务端资源，每项先核对大小/SHA256，缺失或不匹配即失败，拒绝覆盖已有目录。原地图负例会复制 SOURCE_ROOT 内的全部角色资产到临时目录；使用这份轻量 fixture 可避免完整仓库全部角色资源的额外拷贝。它保留原 60 项地图/资源断言，不裁剪测试。

NPC/Store 测试无需 maps_s.pak、Lua 桥接库或 Godot。完整 TCP 测试需要 maps_s.pak、Lua 桥接库及上述完整原地图资源；它使用真实认证、TCP、角色选择、持久事务，模拟单调时钟按每个角色 RPC 前进 25ms、显式移动 tick 前进 100ms，因此不表示长时间真实时钟压测。不要去掉地图 60 项断言来声称完整 156 项通过。

## 验证边界

已测生产源与这次 48 个生产文件字节一致。原 TCP QA 的 156 断言、NPC quick 的 329 断言、capacity 的 2,140 断言均已通过。两份 repo-relative csproj 属于交付位置适配，已在最终仓库布局重新构建，零警告/错误；随后同一份新构建输出实际重跑 quick329、capacity2140 和完整 TCP156，全数通过。两个项目各 14 对 DLL/PDB 完成 PE 关联与源文件校验，13 对生产依赖在两个测试输出间同字节。轻量 fixture 准备脚本也实际通过精确输出与拒绝覆盖/缺失/篡改测试。详见 `VALIDATION.json`。

容量测试真实执行 1,023 个角色收据及 1,063 次跨角色重置，包含返城预留的测试段达 2,095,729B，距 2MiB 仅 1,423B。最后收据/修订仍能返城，整档增 1,584B、测试段增 1,494B，三个角色均返城并冷重放。实际首先触及更严的 2MiB 测试段上限，未用伪造普通数据填满 8MiB 整档上限。修订边界使用明确的合法 fixture seed，不代表执行十亿次移动。各阶段是分开的测试，不是连续稳定性压测。
