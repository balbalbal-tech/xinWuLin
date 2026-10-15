# 每图保留自己的 Region sampler

仅新 crossmap 两图域：NPC始终留在所属图的 sampler，每图各自保有 activation/cursor/receivers。切图只退休旧Hero和receiver并切换active引用，不把旧region剩余18次转给新NPC。Scope捕获自己的Sampler；171使用通知owner的Sampler，仍要求同图scope/knownness/精确lease。旧25内部retire入口明确操作25 sampler。

每个现有 accepted Core frame 依次访问25、8，全部Visit完成后才做portal membership变更。固定25→8是NEW有界Host排列；原WorldSet按实际world数组slot遍历，尚无slot到地图映射证据，不能宣称该排序复原。没有增加timer，也没有改sampler的既有进入/离开/activation规则。初始0是现有NEW无receiver实例初始化；真实45 attach到19，离开后19→18、随后18次Visit更新原NPC并自然降0。仅覆盖当前一图一NPC、单Hero域。

一次Debug构建零警告/错误，实际TCP48检查通过：8→25与25→8，旧图每次正好18次NPC更新，新图45前零次；Loading无82/85/171串图；45后新图才更新、旧图保持休眠，两个canonical身份不变，保存地图重开继续正确。测试使用现有可控时钟推进真实Breathe；不直接调用NPC heartbeat或写activation。

首轮29602的构建通过，但遗漏scope.Sampler初始化造成Ready超时（exit134）；已补显式赋值。最终增量43745自然exit0；logs-final/build.log、run.log及三个exit标记保留本地。无额外矩阵、Godot/Windows视觉验收。基底为Map8 NPC13文件候选，测试客户端输入合其83修复v2；本包不覆盖客户端。
