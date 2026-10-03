> 来源范围纠正（2026-10-03）：最新要求不依赖 worlddb.bin 及其导出JSON/CSV/缓存映射。本文涉及角色、NPC、物品、技能、任务数值/规则的结果仅为历史 client-ref 重建 fixture，不是 GS 权威或 GS 玩法恢复；相关复现命令现暂停。原 Unity UI/美术及独立交互框架可保留。详见 [UI_DATA_AUTHORITY_CORRECTION.md](UI_DATA_AUTHORITY_CORRECTION.md)。

# Slice 2：原角色窗、确认与原数据展示

本批在已提交的第一 UI slice 上继续实现，仍不改动 Unity 源工程。不是把之前丢失的文件假称找回。

## 使用的原界面

- `Assets/Resources/RoleSelectorForm.prefab`：102 个 GameObject
- `Assets/Resources/RoleCreatorForm.prefab`：118 个 GameObject
- `Assets/Resources/InputForm.prefab`：18 个 GameObject
- `Assets/Resources/MessageBox.prefab`：原资源转换保留，本批不臆造其动态按钮

原选择窗 `$itemGrid?` 自带 UIPanel 裁剪。列表使用原 `item` 模板、原 163 行距、原裁剪矩形和有界滚轮滚动；未分页、移动原按钮或增加自绘列表背景。独立服务器允许的第四角色及封存历史仍可访问。

角色行只选中，使用原 `$EnterGameBtn` 进入。原 `DelBtn` 承接可恢复封存，原 `RenameBtn` 打开封存列表；封存列表用原 `$RecoverRole` 恢复。这些是独立服务器业务接入原控件，不冒称原商业服的删除/改名业务。

确认窗沿用原 InputForm 图集、坐标、输入框和两个按钮。提示明确保留存档/可恢复，只有输入完整角色名才启用确认；取消不发请求。错误通过原提示窗显示，不覆盖确认窗的后果说明。

## Native 模式边界

- `AuthResult.RuntimeMode` 在主程序处理登录结果前被读取，使角色页提前知道 `unity-source` 模式；收到 WorldSnapshot 后再次核对
- Native 创建只发送原角色 1011、男、原支持体型 1；其他原门派/体型控件保留但禁用。Demo 模式仍保留原独立服的流派及男女/体型选择，不冒充原门派
- 原 3D 选角/建角预览与旋转回调尚未接通，界面明确说明，不画替代人物
- 原经验账本使用 `NativeExperience`；原升级曲线未恢复时显示待恢复，不拼凑 30/等级或其他演示曲线
- `native_combat_host_unavailable` 的 HP1/MP0 是宿主哨兵值，原 HUD 显示“战斗属性待恢复”，不显示成已还原战斗属性
- LoadingForm 包装层位于原绝对 Z 模态层之上；保留原组件布局，防止开包/物品说明压住加载窗

## 原物品图标

`tools/export_unity_item_ui_icons.py` 只读 `server/data/unity_item_icons.json`，核验源 prefab/material/texture 及各自 meta 哈希后复制原 PNG，生成 `client/assets/ui/source/runtime-item-icons.json`。23 个初始物品映射到 22 个原图标、5 张原图集。

戒刀 1001：`UI_Item:wea_bla_003a0`，裁切矩形 `[1523,2,104,112]`，原 padding 左9/上4/右7/下4；AtlasTexture 逻辑尺寸保持 120×120，未将 104×112 裁片硬拉满。原物品没有映射时图标留空，不套通用兵器图标。

## 稳定 QA 控件名

- 空账户直接显示原创建窗；其他账户：`OpenCharacterCreate`
- 创建：`CharacterName` → `CreateCharacterButton`；返回：`CharacterCreateBack`
- 列表：`SelectCharacter_<id>` → `EnterSelectedCharacter`
- 封存：`ArchiveSelectedCharacter` → `CharacterLifecycleName` → `ConfirmCharacterArchive`
- 取消：`CancelCharacterLifecycle`
- 历史：`OpenArchivedCharacters` → 选中原角色行 → `RestoreSelectedCharacter` → 名字确认 → `ConfirmCharacterRestore`
- Native 原经验：`UnityMainWindow/$lblexp`，行囊 `$PresentExpLabel` / `$NeedExpLabel`

## 验证方法与已知边界

```sh
python3 tools/convert_source_ui.py --source ../source/jianxia2 --check
python3 tools/verify_source_ui.py --source ../source/jianxia2
python3 tools/export_unity_item_ui_icons.py --source ../source/jianxia2 --check
GAME_DEV_ENV=/path/to/env.sh bash client/QA/run_source_ui_slice1_probe.sh
GAME_DEV_ENV=/path/to/env.sh bash client/QA/run_source_ui_slice1_probe.sh SourceUiSlice2Probe
```

运行结果另见同目录 `slice2-*` 证据。测试是合成服务端数据与真实 Godot Viewport 鼠标事件的独立小项目，不是 TCP 端到端或完整场景截图验收。明确设置 1440×900 逻辑 viewport，合成滚轮必须配对按下/释放，文本设置显式发 TextChanged。

最终独立编译 0 警告/0 错误；slice2 49 项通过、退出 0、日志无 ERROR；slice1 回归 32 项通过（原 31 项加明确 viewport 尺寸）。已覆盖原创建固定组合、第四角色滚动选中、确认取消/错名禁用/正确提交、封存恢复、Native 账本/哨兵属性、原戒刀裁片 padding 和加载叠层。UI 已冻结后主工程完整构建/桌面验收由父阶段记录，未拿该独立 probe 冒充 TCP 或截图验收。

## 后续原 UI 缺口

- 原 NPC 长对白、QuestListForm / TaskForm 与一次性 talk 完成 token 尚待下一批接线
- SkillForm 3,903 节点及原 MainWindow 技能快捷槽尚待下一批；未知学习费用/货币不得免费授予或显示已支持
- `Assets/Resources/UnitIcon2D.prefab`：74 节点，原姓名、队伍/任务图标与血条，尚未接世界投影
- `Assets/Resources/BattleTipForm.prefab`：4 节点，原伤害文字/动画，尚未接权威伤害事件
- 原选择圈 `sfx_ty1003` 的源组件与绑定仍待审计/移植；自制 Label3D / Torus 不得冒充以上原资源
- 原 UI 控制器缺失、原场景未在 Unity Editor 运行，不能由“资源保留”推导逐像素或原后端完全等价
