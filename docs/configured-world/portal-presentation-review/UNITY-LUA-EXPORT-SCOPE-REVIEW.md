# 原环境 Lua 的普通 Git 导出检查

2026-10-26；固定 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`。

## 本轮新增结论

**没有从这个 pin 恢复七个环境 Lua 正文；但已查明这不是“完整原导出已读仍缺脚本”。** 仓库自身文档和实际 C# 明确表明它是按系统逐步移植的 NewClient，LuaMgr 尚未移植，Addressables 被 Resources.Load 模拟。不能拿它的同名 C#、框架 Lua 或模拟加载器冒充原环境 TextAsset。

- [`Docs/MIGRATION_README.md:3,10–11`](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Docs/MIGRATION_README.md#L3-L11)：说明 ExportedProject → NewClient 的移植关系，按系统复制而非一次性完整拷贝。
- [`SpellLevelArgs.cs:78`](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Combat/SpellLevelArgs.cs#L78)：实际赋值 `string text = null`，注释明确 LuaMgr 未移植、技能等级 Lua 数值降级到表默认；同类赋空共 **12处**，Reset 另有1条未移植注释。类里的 `RunScript/effectobject` 是 C# 效果类型名称表，**不是原 Lua 正文或 portal FX 绑定**。
- [`AddressableManager.cs:9–13`](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Resource/AddressableManager.cs#L9-L13)：明确简化版、Resources.Load、未引入 AssetBundle；[`UnityEngine.AddressableAssets.cs:22–31`](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Core/UnityEngine.AddressableAssets.cs#L22-L31) 的实际实现也如此。
- [`.gitignore:61–63`](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/.gitignore#L61-L63) 排除运行时下载的 persistent 数据；它不是“原环境 Lua 必不存在”的证明。

## 实际目录覆盖，不以近似名称替代

完整 Assets 一级目录不存在 `Assets/TextAsset`、`Assets/Lua`。`Assets/TextAsset` 目录 metadata 首次404后按要求额外重试3次，均404；这是**目录查询**，不是已存在资源的 payload 下载失败。其他10份普通 Git 小文本均读取成功，无403/429/权限拒绝、无改端点绕过。

对下列 **9棵无截断树 / 19,790项元数据**，检查七个逻辑名称的原名、扩展名变化与 `_数字` 导出重命名：

| 完整候选子树 | 项数 |
|---|---:|
| Assets/Resources | 10,568 |
| Assets/OtherAssets | 1,854 |
| Assets/AssetUse | 4,002 |
| Assets/MonoBehaviour | 1,182 |
| Assets/FakeServer | 10 |
| Assets/XLua | 172 |
| Assets/Scripts | 1,469 |
| Assets/Editor | 14 |
| Assets/Plugins | 519 |

目标：`main.lua`、`Base.lua`、`GetDBEntry.lua`、`AttrName.lua`、`NetBuffer.lua`、`RunScriptArgs.lua`、`SpellLevelArgs.lua`。

- 未见这些环境文本候选；仅同 stem 的 `SpellLevelArgs.cs`、`NetBuffer.cs` 及2个meta。已读正文与meta，meta为 MonoImporter，不是 TextAsset；不会把 C# 当 Lua。
- Scripts 完整树没有 LuaMgr 文件名或任何含 Lua 的文件路径。
- XLua 完整树只有5个 `.lua.txt`：memory、profiler、tdr、util、TemplateCommon，全部框架/模板路径且非目标名称；**未读取这些无关正文，也不冒充环境脚本**。
- 另查了仓库根、Art、Editor、Docs的一级完整列表；Art只有 animation 子目录。没有对材质/网格/贴图等所有文件逐一全文扫描，**不声称穷尽任意改名/嵌入文件，也不声称完整原 ExportedProject 已审计**。

## 源字段与校验

读取 **10个小文本（含4个meta），40,193 B总量**；最大13,291 B，均远低于单件1 MiB和30件预算。全部按 Git blob SHA 重现原字节（必要时还原 CRLF），再记录 SHA-256。没有读 LFS pointer 冒充正文。

`evidence/export-scope-validation.json` 保存每棵树的 SHA/count、同 stem 排除项、框架Lua清单和13条明确未移植源行；`source-provenance.json` 保存10个文本的路径/commit/Git blob/size/SHA-256。验证结果 **PASS**：9棵树均无截断且与 Assets 父目录pin一致，10个正文的字节数/Git blob/SHA-256一致。

重现本 checkpoint 的静态核验：

```bash
python3 tools/verify_export_scope.py /path/to/portal-lua-environment-export-review-20261026
```

此命令需要该 checkpoint 的 metadata/source 输入；不是网络下载器、Windows一键工具或原客户端运行测试。只运行审计 Python，未执行原 Lua、C#、APK、GS、Unity/Godot；未安装软件、改 Package、shared 或 Git。

## 精确剩余输入与生产决定

本轮没有取得环境脚本文本，因此**没有新增 scriptable16/373/PlayScript/FX 调用链的文本结论**。前轮907份 skills 脚本的实际读取结果仍成立；这次没有重复获取用户附件。

最低缺件仍是 catalog 已确证的 `vn.adnx.jx2/assets/aa/Android/lua_assets_all.bundle`：

- **11,328 B**；SHA-256 `df0aef2a23042b2bb0e378206b902a08a658b578abd83d34e82e006cef88ad3f`。
- 原 LuaMgr 加载 `main.lua`，真实 catalog key14151→entry9803→TextAsset `Assets/Lua/main.lua.txt`→bundle entry3871；同包共7个环境 TextAsset。
- **替代输入可以是尚未迁入 NewClient 的原 ExportedProject 中这7份 TextAsset+meta/原导出对象表**，需要原名称与引用/内容可验证；不是要求重复上传已读取的 script.bin/catalog.bundle。
- 环境包是否含服务器 SObjPlay16/373 仍未知，不保证拿到后必能恢复 portal FX。

没有凭外观选 FX、没有生成生产 patch；**继续保持 NEW pulse**。
