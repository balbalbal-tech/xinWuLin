# 已验证证据与只读工具整合（2026-10-26）

**这是证据/工具发布包，不是新产品修复，不是全部场景可游玩的声明。**
整合前四份handoff共85文件、785,034 B；每份manifest声明的bytes/SHA256/
已有Git blob均重新核验，文件逐字节保留，内部路径无重叠。
新SceneInventory工具/报告另列，不复制大catalog、原上传或可执行游戏产物。

## 本次新做的离线复核

| 项目 | 本次结果 | 边界 |
|---|---|---|
| pointer冻结证据 | PASS，内部packet 44文件；外层handoff 45文件 | 不启动engine/Host；保留2次QA-only失败与1次真实成功 |
| script.bin reader | 33/33 PASS | 合成边界测试，不执行907份Lua正文 |
| typed reader真实catalog | 20/20 PASS | 使用既有锁定CPython3.12 venv；1 AssetBundle + 1 TextAsset；JSON逐字节相同 |
| typed reader无实物参数 | 19 PASS + 1明确skip | 同一锁定venv；不是20实物测试全过 |
| 原SceneInventory | 33/33 PASS | 13份外部输入重新验hash、三张world表重新解码 |
| 打包后的SceneInventory adapter | 同一33/33 PASS + 8项adapter合成安全测试PASS | 同一33项不可重复计作新增覆盖；缺输入明确exit2 |
| compact catalog/source matrix | 25/25 + 17/17 PASS | 原审计工作区离线复核；大索引与数据不随包携带 |
| Lua导出范围 | 9无截断tree、19,790项、10份Git正文40,193 B全部PASS | 直接调用只读verify；结果与原发布JSON相同；无新Lua正文/portal FX绑定 |

最初用系统`/usr/bin/python3`运行typed-reader默认测试，因未安装UnityPy而出现
2 errors + 1 skip；原始失败日志保留为`typed-reader-default.log`。随后改用本来
已锁定的venv，得到上述成功结果；没有安装依赖、修改系统或把这次失败隐去。
精简UnityPy profile仍省略4项导出依赖，**full pip check不通过**是既有边界。
原handoff里的2项真实CLI负例是历史成果，本次没有重跑，不能标为本轮新增。

真实解析临时产生的8.54 MB TextAsset已在hash/逐字节核验后移出发布范围并删除
本次生成副本；这里只保留小型report/process receipt。原输入保持不变。

## 严格的运行版本边界

本包记录的真实pointer运行仍是：

- world代码 `703a35ef583f58390e02f07d037593750535a3ee`；
- client DLL SHA256 `8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991`；
- Host DLL SHA256 `48fb0587498fc7599609869113463356ee17bc03c97875a008318224918a12ef`。

它证明旧pin的25/8/35正常Godot pointer→真实loopback Host→角色位置与原生导航
审计路径：51 clicks、49 move requests、280权威样本、45 routes、954渲染位置
样本、950 same-instance segments，3051次断言/27种check名。不是GPU像素、
硬件鼠标、战斗、原GS配对或所有场景验收。

`a6e24dcf6a4d7c3c2e7689a2213c23720beb9260`仅是整合上下文main。
本次没有构建或运行它，也没有把703/8a的engine信用转移到它或任何后续候选。

## 43/189/150必须分开

最新口径：43种tree scene包名＝29保留＋10待恢复＋4 catalog-only，新增准入0。
189是源配置/真实catalog map-key集合。150只是固定tree的包名差集，不是必须
恢复的150张常规地图。4个catalog-only场景的原map/scene身份保持nullable；
数字519–522的catalog键实际指向Texture2D，不能作导航/地图身份。

旧catalog报告中“尚未解析TextAsset/container”的措辞保留历史原文，现已由
后续typed-reader实物证据补齐catalog对象层；**scene/NavMesh对象仍未因此证明**。
Lua环境导出审查仍未恢复7份环境TextAsset，不能把同名C#或迁移stub当原Lua。

## 路径与发布边界

仅`docs/`及`tools/`文件；不含client/host/shared配置或生产patch。无venv、wheels、
8.54 MB catalog、17 MB索引、3.58 MB矩阵、原上传/bundle/bin、存档、token、
程序集或缓存。`SOURCE-LATEST.json`及原报告里的scratch路径是历史来源引用。
SceneInventory复验需要显式提供现有外部审计工作区，缺输入fail closed；它不是
自包含资源包。入口见[SceneInventory README](../resource-audit/scene-inventory-20261026/README.md)。

与三份有限本地基线未发现目标路径重叠。随后基于root绑定a6e24的docs/tools
无截断tree，并只读补取configured-world及portal-presentation-review两棵小tree，
**全部129个目标路径已核实在该pin不存在，大小写归一化也无冲突**。7个新增
一级目录不存在；其余13份portal文档名也不存在。无需获取巨大全main递归tree，
因此`completeRemoteMainTreeChecked=false`仍准确，定向目标覆盖则为true。
发布前root唯一Git writer仍需复查HEAD未前进；本任务没有Git写入或推送。

各过程的精确命令、退出码与输出见`verification/`；`source-manifests-verification.json`
给出四份handoff的hash和计数。包根`publication-manifest.json`提供每个待发布
文件的path/sourcePath/sha256/gitBlob/mode/bytes，由`verify_pack.py`可重复核验。
