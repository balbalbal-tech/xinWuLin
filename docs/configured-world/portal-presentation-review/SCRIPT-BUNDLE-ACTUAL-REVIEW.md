# 新 script.bin 实物审计与 main.lua 精确资源链

2026-10-26；输入固定为 `jx2Res@80d85636b0cd82bd5f334a2a6a360f507f4abdb7`。

## 已完成，不再是下载404或旧worlddb结论

用户上传的 **script.bin 60,611 B** 已由 intake 物化，本 lane 再次只读校验 SHA-256：
`ececaca03d542ecc22567c10d0bbfa2f3489487cfa1593a25ac63ed18b9ca1e3`。

依照已核验原 `LuaMgr`/`Utils0`/uint7 源字段，只读解包得到：

| 项目 | 实测结果 |
|---|---:|
| 压缩 | raw Deflate |
| 解压总量 | 640,739 B |
| 目录含结束字节 | 33,552 B |
| 脚本正文总量 | 607,187 B |
| 条目 | **907**，无重复名 |
| 未消费字节 | **0** |
| 正文形式 | **907/907 严格 UTF-8 可读 Lua 文本** |
| 路径范围 | **907/907 都在 skills/** |
| main 函数 | **907/907 含 function main** |

解压 SHA-256：`9106aa90fd77469907d24bd9578d664b7f21c1fb04a86d9c6e0dc70374400c1a`。
这不是把 LFS pointer 当正文，也不是只有外层目录通过：实际正文中可直接读到技能参数分支与数值表。本批**没有遇到待解密的正文层**；没有调用任何 Lua/API 来解密或求值。

逐脚本名称、长度、正文 offset、SHA-256 和表示类型已记录在 `script-bin-index.json`。原脚本正文、原包和解压二进制不放进发表 packet。

## 原 script16/373、FX 调用链的实际命中结果

对这 **907 份完整正文**进行静态文本扫描：

- `scriptable`：0行；`SObj/staticobject`：0行。
- `scriptId/scriptType/scriptFile/SObjPlay/GetDBEntry`：0行。
- `effectArgs/CreateEffect/PlaySfx/playScript/sfx_/SpawnEffect/CreateSObj`：0行。
- `portal/teleport/chuansong/传送`：0行。
- `require/dofile/loadfile/loadstring/load(...)`：0行。
- 独立数值 `373`：0行；数值 `16`：490行。记录中的样例是技能数值表，例如 `{16,10}`、`{20,16}`，**不能据此声称找到了 scriptId16**。

结论限于这份实际包：**907份客户端 skills 参数脚本中未恢复 SObjPlay16/373 或 portal→FX 绑定**。这不是因为旧worlddb无表，也不是因为脚本被加密；不能把静态关键词扫描说成执行验证或任意动态构造的语义穷尽证明。

`script-text-scan.json` 保存全部查询表达式、命中计数、函数名计数与数值16的可定位样例。没有运行原 Lua、APK、GS、原 C# 或引擎。

## 新增的确切资源链：下一件不是按文件名猜

原 `LuaMgr.SyncInitEnv` 在加载 script.bin 前明确以 **`main.lua`** 作为 Addressables key 读取环境 TextAsset。对用户上传 catalog.bundle 恢复出的真实 JSON，我们重核了 **8,540,936 B / Git blob `c6cffc8e7a5b98ce440ee0f158b4193b85a336d9`**，并复用依赖审计 lane 已验证、零未解索引的 packed-table 结果，得到：

```text
原 LuaMgr.SyncInitEnv: Addressables("main.lua")
  keyIndex 14151 / key "main.lua"
  → entry 9803
  → BundledAssetProvider / TextAsset
  → Assets/Lua/main.lua.txt
  → dependency key "lua_assets_all_2f09875f2aa50c909f3f7c587996cbd5.bundle"
  → bundle entry 3871 / AssetBundleProvider
  → {RuntimePath}\Android\lua_assets_all.bundle
```

该依赖包的 catalog size **11,328 B**、CRC **1874250534**；新 repo 已验证 LFS pointer 声明：

- 源路径：`vn.adnx.jx2/assets/aa/Android/lua_assets_all.bundle`
- SHA-256：`df0aef2a23042b2bb0e378206b902a08a658b578abd83d34e82e006cef88ad3f`

同一包还有 **AttrName.lua、Base.lua、GetDBEntry.lua、NetBuffer.lua、RunScriptArgs.lua、SpellLevelArgs.lua**，连 main.lua 共7个已经由真实 catalog 建立 key/provider/dependency 关系的环境 TextAsset。

`main-lua-catalog-chain.json` 保留全部7项精确 key/entry/provider 与依赖记录。这里证明的是**环境脚本载入链**，不是 portal FX 的 provider，也不是说7份正文已读取：本轮只收到 script.bin 与 catalog.bundle，**lua_assets_all.bundle 的有效载荷仍未提供**。

下一最小输入因此是上述 **11,328 B** 包。取得后应只读恢复7个 TextAsset，检查环境的 GetDBEntry/RunScriptArgs/SpellLevelArgs 是否有 scriptable/处理器引用；仍不保证服务器端 SObjPlay16/373包含在客户端环境包中。若环境仅提供技能参数包装，应据实际文本继续把缺口定位到原服务器处理器/相关 EffectObject 创建关系，而非挑一个像传送门的资源。

## 验证边界与实现

- 新 Python reader 的 **33项合成边界测试通过**：Deflate/GZip/raw、UTF-8名称、uint7/Int32、重复名、缺结束符、截断/尾部、解压预算、字节数/哈希门槛、表示分类等。
- 真实包源字段读数通过；每个 body SHA 都在静态扫描时再次核验。
- reader 比原客户端更严格：拒绝重复名、非规范uint7、溢出及额外尾部；不声称这些加强项是原玩法规则。
- `DoXScriptFile(...,2)` **从未调用**；参数2在所读源中语义仍未明，不必为了阅读此次明文而猜它。
- 没有新下载、没有重复物化附件、没有安装软件，没有运行Unity/Godot或listener。
- 没有生产patch：**保持 NEW pulse**，已发布main/shared/Git均未修改。

## 重现（纯 Python 标准库，无 Lua 依赖）

```bash
python3 tools/configured-world-portal-script-review/script_bundle.py \
  /path/to/verified/script.bin --output /path/to/review-output
python3 tools/configured-world-portal-script-review/test_script_bundle.py
```

`scan_script_text.py` 额外接受已校验 `catalog-exact.json`、由 catalog 审计工具产生的 `catalog-decoded-index.json` 及来源 LFS pointer 记录；用 `--help` 查看参数。它复用该经过验证的 catalog 索引，不是另一套猜测 compact-catalog 格式的解析器。

这一结果已在 Linux/Python3.12 上实际运行；不是 Windows 一键启动器，也不是原游戏脚本运行/画面验收。
