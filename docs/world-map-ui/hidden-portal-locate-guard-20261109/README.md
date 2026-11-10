# 隐藏传送入口只读定位门：独立候选，首次64项通过

baseline固定为hidden-locate fixed02实际63检查及其观测：同owner/generation真实隐藏102行后，已捕获locate回调仍把底图Y60改36，NPC/portal请求始终0。不是传送漏洞。其完整33源、配置、PE/PDB、receipt和结果保存在原工程hidden-locate-baseline-snapshot，原首次编译失败Probe/hash/log另保持不动。

唯一生产候选hunk在locate原if条件，Current(generation)之后追加GodotObject.IsInstanceValid(row)、row.IsInsideTree()、row.IsVisibleInTree()。顺序短路确保已释放Godot对象不读取后续实例属性，row静态类型仍Container，均为Godot既有生命周期API。原catalog identity/selected map/范围/CanLocatePortal/scroll有效门全部保留，preview/action和核心导航代码未改。基于compact合成候选独立提交，生产尚未应用。

回归保留真实Open、zoom、滚轮、键盘筛选、三旧控件事件、清空恢复原生定位及公开SetLocation更换owner和0游戏请求。仅把baseline已观察到的隐藏滚动改为断言不变，输出名与源receipt独立hidden-locate-guard。清空后正常点击仍会记录位置，不能让隐藏时拦截变成所有定位都禁用。候选与Probe/preparer SHA见prepared-sha256.json；前后View SHA见source-pins.json。

累计约7.31MB，仍同工程/同资产symlink、原32MiB累计cap、60秒/group768/process512、原disk/runtime.lock，不增预算。旧63是baseline不是修复通过，旧组合失败也不重标通过。

## 首次修复验证（2026-11-10 UTC）

64检查通过，33当前源，0 warning / 0 error，7.78秒，exit0、bounded_failure=null，group417384KiB/process265340KiB；累计峰值7356416B，预算未变无触限。准备源pins前后相同，原资产校验通过，runtime.lock已实际重获/释放。

同owner8/generation11的真实筛选隐藏行：preview/action/locate均保持innerY60，外层84、marker与map/selected不变。清空筛选后正常指针点击locate使Y60→36，说明未禁用可见定位；公开SetLocation owner9后旧三回调无效。NPC和portal请求始终0。完整逐阶段数据见hidden-locate-guard-native-text.json，身份见receipt，结果见PASS/log/result/disk。

仅修复只读视野一致性，非传送漏洞；不是Main/服务器/像素验收。生产patch尚未应用，首编译失败与baseline63、组合失败及149都保留原含义。
