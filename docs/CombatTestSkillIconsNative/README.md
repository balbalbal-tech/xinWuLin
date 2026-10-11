# 原资源技能图标：原生加载独立验收

本批新增图标读取适配器和一个原生 QA 场景。实际通过 5,952 项检查：743 个显示映射、原图集像素数据、精灵区域和边距、共享纹理及未映射标记。此前纯目录测试的 6,730 项另列在 `docs/CombatTestFeedbackPure`，不相加为完整客户端验收数。

## 原资源与新规则

- `CombatTestSkillIcons.Get` 依据已发布目录严格核技能编号、名称、门派、路线和显式原客户端技能身份；不相符时返回空。
- 362 个根技能使用唯一同名对应，381 个明确派生项使用系列图。此跨版本映射是 NEW 显示适配，系列图需由调用界面明确标识；它不赋予学习或施放权限。
- 其余 502 项不猜具体技能图。`GetUnmappedIcon` 返回原技能菜单通用图，必须配“未映射”文字；不能将其当作该技能的原图。空槽仍为空。
- 返回的图集/精灵属于共享缓存，调用方不得处置或改写。9 件既有资源的路径、大小、SHA256 与 Git blob 见 `DEPENDENCIES.json`，本批不重复上传资源。

## 从仓库根运行原场景

使用 .NET 8 与 Godot 4.6.3 .NET 版，并先配置好该版本自带的 Godot.NET.Sdk 包来源或缓存。完整检出仓库；不要只取本批三个文件。下面的 `godot` 指对应 .NET 版可执行文件，可替换成其本机路径。

```sh
dotnet build client/Jianxia2.Client.csproj
godot --headless --audio-driver Dummy --path client res://QA/CombatTestSkillIconsProbe.tscn
```

原场景的成功终标为 `COMBAT_TEST_SKILL_ICONS_RESULT`，其 JSON 应为 `status=PASS`、`checks=5952`，进程退出码为 0。可用环境变量 `JIANXIA_SKILL_ICON_PROBE_OUTPUT` 指定新的结果文件；未设置时仍在标准输出给出结果。无需 Host、账号或存档。

三个源码/场景文件与真实运行输入逐字相同，两份 C# 均与实际 portable PDB 对应。实际运行使用完整 R2 Client 构建，前后六组 PE/PDB 与输入身份相同；这次抽取到 main 的小集合未另做整库重编，因此不声称新 main 全部源码就是该历史 producer。

## 边界

此次读取并核对原 PNG 的解码像素与原生纹理数据，未验收整页渲染截图。适配器尚未在本批接入技能面板或 HUD，拉取此提交本身不会改变现有页面。该 R2 整轮布局测试此前在 173 项后因缩放下一个 HUD 点击区域不足 40px 失败；此独立图标测试没有重测或消除该失败。面板布局、实际点击、错误武器提示与真 Host 交互须由后续独立记录证明。
