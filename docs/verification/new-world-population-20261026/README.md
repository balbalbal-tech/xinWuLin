# 31 图人口：真实六批验收与可携带证据

```sh
python docs/verification/new-world-population-20261026/validate.py
# 或直接 python /任意搬迁目录/validate.py
```

仅 Python 标准库；不启动 Godot/server、不联网、不读原工作区、资产或存档，不写产品。入口验证包内字节/Git blob/解压 SHA，重新逐帧审计真实脱敏 wire，并重核实际节点证据和 31 图身份矩阵。`package-index.json` 是包内压缩/原件对应表。

## 真实结果

Root 串行执行六个独立 host/proxy/Godot 进程组，每批新 save，结束全部清理；31 个唯一图（每批重复25作为起点）。当前计划 SHA `61f8ed85752c9756cc65494700ab566877a5d2f35939cb98f7737a66bee8946e`，实际 client DLL `43f46587a582ee7076e8133849cc04d1ecea774595f7157a43382722cc3a152e`，输入基线 main `cbfb4bfba34a4481995b7c17e011d27d86aa5959`；DLL 是 root 独立 guide-parent 修复版，不冒用旧170 engine信用。

- **6,923 源实体：748 NPC + 6,097 Monster + 78 Portal**；逐图完整 entityId/source/prototype/name/role/sourceRecordSHA、位置、每页总量及精确集合一致，不以 UI 前60行替代全量。
- **另31 NEW 四海传送使**，不计源人口；168/170 源人口均0。
- 758 条实际 wire 帧、325 roster 页与325 ACK（包括重复起点25）。同一实际 Godot→host 会话的字节透明 observer，join token 保存前已替换为 `[REDACTED]`。
- 6,876 实际角色 body（6,845源 +31guide），全部具有真实 Wulai ArrayMesh 430 顶点/1,641索引，与精确原 GLTF 的完整坐标 multiset/无向三角 multiset 一致；每个实例 SourceMeshCount>0、source shader/texture override、姓名、父链/位置通过。几何资源可复用，逐实例注册和材质仍各自检查。
- 6,682源 body 明确 fallback：6,674未知pair +8已知但缺模型；另外163是既有真实Wulai pair。不能声称原NPC模型全部恢复。
- 78源 model0 portal 保持空人体载体，加3个明确 NEW pulse，不冒称原FX。Guide 的 body 也是明确NEW选择。
- 29 native严格使用 `SourceMap_<resourceId>`；NEW168/170按已pin kind+mapId使用确切 `NEW_PointRoad168/170`。原29导航不替换。

## 保留的两个失败

1. `20261026T160638Z-2-batch01`：首图25源68实体通过，guide实际1个MeshInstance，但SourceMeshCount=0。真实产品缺口：Reparent触发ActorView._ExitTree，清掉 source 注册/render-order/shader overrides。Root修复为在最终carrier下直接创建/Initialize。QA未放宽，反而增加全几何和逐实例shader核验。
2. `20261026T162519Z-2-batch01`：新产品修复后25/36通过；170因QA错误硬找native节点名失败。QA v4改为显式kind+mapId选择精确road节点，原失败不删；6批全部重新运行才计PASS。

两次失败原wire/节点/process结果均保留压缩原字节，旧QA脚本一并保留；旧plan只保留其原SHA及工作区原件引用，不混入新版成功信用。失败wire亦按未变源配置重放其真实已完成前缀，不能算完整批次。

## 包与边界

`evidence/` 是精确31图aggregate、独立replay、完整plan/身份矩阵和冻结记录；`runs/` 六批成功原始脱敏wire、节点、分页snapshot与process/audit；`failures/` 原两次失败；`audit-source/` 为当时实际QA/observer/runner源码（审计原件，不是迁移后启动产品入口）。压缩固定mtime0，解压hash与源字节完全一致；没有原assets/bin/save/token/cache/重复engine日志。

独立产品fix/compiler/PDB及旧170前置原件仅hash引用于 `references/product-build-reference.json`，其源代码和编译发表由root单独提供。包内 source input pins 是来源记录，不要求验证器访问原绝对路径。

**这是 headless TCP + CPU场景节点/几何验证，不是GPU像素、AI战斗、任务交互、原GS权威或原版玩法等价证明。** SourceGroundSampler的12个miss按现有规则保留原Y，不假造地面；NEW168/170是radius0源road策略，不冒充原native NavMesh。
