# 目录Enter最新查询：fixed01 100检查通过

首测用原生键盘确认缺口：560宽等待TextChanged后map:25+Enter正确选25；同帧把map:14替换map:25后Enter却选旧14。48项完成后第49项失败，1920组未执行，三类游戏请求为0。首测失败源码/PE/PDB及trace保留。

最小候选在TextSubmitted原Current/提交文本一致/非空门内先调用既有FillMapList，再调用重新计算的唯一结果。Search、routesOnly、scope和行代数均复用原逻辑，不扩大导航权限。

fixed01实际100检查、10场景通过：560/1920 × 正常等待map:25、立即Enter map:25、无匹配map:999、多结果2、空白。原四组未减，六个新增无效/多义场景不误调旧唯一地图；NPC/portal/point-walk请求均0。

源码边界：候选View基于当前57d2（包含已发布hidden64），候选SHA256为1f254029c65e5123bb6b890abade7d68d7c992326f1f9f2ef880a68fe033e938。其余31生产源与核验时当前源码逐字相同，总33源含新Probe，PE/PDB与原资产hash前后核验。149→当前唯一View差异是已发hidden可见门，本测试没有重新覆盖hidden64所有场景，不能把那64算进本次100。

实测9.54秒、0W/0E、exit0/bounded_failure=null，group415848KiB/process263908KiB，累计输出3530752B。原60秒/group768/process512、disk阈值、32MiB cap和runtime.lock不变，无触限，结束实际重取释放锁。

受控Catalog、headless真实原生键盘/控件，非Main/服务器/像素验收。生产尚未应用本候选。first-01和fixed01各自记录真实结果，不重写旧失败或更改预算。
