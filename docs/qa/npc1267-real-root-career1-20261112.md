# NPC1267：职业1真实存储链验证

## 本批发布什么

发布 [7份实际测试源及构建适配器](../../tests/qa/npc1267-real-root-career1-20261112/README.md)、已发布生产依赖契约和结果记录。不修改生产 Store、Shared、Host、Main 或默认玩法路线。

7份 C# 字节均来自已实际通过的构建。`.csproj` 是新的显式编译适配器，尚未执行 MSBuild；完整复现仍需生成10库 reference closure、20份语义源、完整身份/输入清单和受限外层监督。缺项会明确失败，不能把它称为 clone 后一条命令可运行的仓库入口。生产依赖已逐项核对当前固定基线 `73b14aa101115cb82ba362a9a6d5040d4ef559ee`，不存在未发布生产源码依赖。

## 实际完成的单条链

2026-11-12，一个 fresh 职业1角色从真实 Store Create 的等级1、零经验出发，在同一个 root 完成：

1. 真实1201任务 Accept、对话页/nonce ACK、Submit，唯一获得70 XP。
2. 真实 Manual capability 两次单级升级，分别扣10、20 XP。收据落在全局 root revision6、7，等级变为3，可用经验40。未直接灌 XP。
3. 真实1267 Genesis、Accept、GuideVisit、Submit。四条业务事务位于全局 root revision9、10、12、14；到访零奖励，只有 Submit 写入唯一650 XP收据。Genesis 本身是写入，取消后仍保留，不能描述为完全只读的任务准备。
4. 重放及再次提交准备被拒绝，完整业务字节与 lease 元数据无变更，没有重复650。关闭后同根 cold 历史、账本、收据和业务 hash 校验通过。

实际结果为 **60项具名检查、15个commit、等级3、earned720 − spent30 = available690**。60是单场景断言数，不是60条完整玩家旅程。Reviewed 的4条业务 revision不能冒充相邻的全局 Store revision。

本次最终 state/root SHA256：
`61203ba605618bfd4c5e82ec34353cd447654b1ba31779be4bb9aa5c944adee1`

最终 commit SHA256：
`4ed6b0c7fdd16fb41a42af37b323785556af21c05a0133e1007db76f5a9c3e11`

唯一650奖励收据：
`3bac277f757c4b4a514bf7bba79855ccf52d81c439f2c266487f017e39b5b8e3`

10与20升级收据 SHA256：
- `fc73d839f2c801e7fc08ded13febe6127c0c64bfa6a7c5730e5a73a8e8d0619f`
- `c3dddb47df6e66b0ccf43060e5c8c41366c842fa866231d9d2972777cb61e4ad`

[结果记录](../../tests/qa/npc1267-real-root-career1-20261112/tested-result.json)列出15个commit/state hash、全部检查名称、真实前根CAS与事务/收据链。本次随机角色和操作标识不会成为未来运行的硬编码预期。

## 构建、身份及最终计账

实际使用 .NET8.0.428 SDK / runtime8.0.34，direct-csc 编译7源入口。独立核对新 PE/PDB、7份嵌入源码，以及10依赖库的368份文档和14个公开资源；其中Shared为269生产源＋2语义源。Store同进程首先核验全部11个已加载程序集，然后进入业务链。不是默认 MSBuild、分析器、完整 Main 或跨平台验收。

本次最终稳定分配为643,072 B，primary421,888 B，overhead221,184 B，最大业务文件216,975 B；运行约5.316秒。进程清退、6次末扫、串行锁释放及独立外层 exit0/完整终态均通过，最终稳定收据之后再次核全量业务预算。盘内中间 result 的 complete=false 不独立证明成功；最终判断来自真实外层终态及实际产物。

源码和结果索引摘要可供追溯：
- 实际入口 DLL：`98e276ad0db743b08c41b9e6f5a059813babbc4519fd79d7a999dee5c672866e`
- 实际结果索引：`24e77b3e7ad40610aba5016487a09a339f3256c43b01511cf36cceda3f4a7b90`
- 实际外层终态：`1bd28276c03824b0c2d5a2b723f3fcae9cb0997a2a9dfc40c3b920096a8f76a3`

## 失败修正与不扩大结论

此前两个独立实验分别在2个commit后因测试读取独占 lease、在9个commit后因测试 world 回调重入 Store而失败。两份原始失败保留，未改生产独占锁或防重入门。本次新源码改为 lease只读元数据、world 回调读取操作外采集的实际不可变投影，并重新编译和运行；未沿用旧 DLL 冒充修正通过。

本次仅职业1。源码中的14个 `WithWorld` 调用点不是全动态覆盖，3个 Generic 调用属于未运行的职业2/3。负例证明拒绝且零持久写，不声明一定命中某个错误分支。

接触、认证、位置推进和时间由明确测试适配器提供；位置绑定真实目录并调用真实 Store API，但没有玩家导航。1267奖励是 NEW 确定性一次650规则，不是原版概率算法恢复。

同根 cold 结果仅限历史/账本/收据与全部业务文件 hash、lease元数据。未证明冷 owner 续接或变更，未读取 lease 内容，也无 inode/句柄身份结论。C# FileInfo 不自行证明 Unix regular；本次成功另依赖外层全树 lstat 检查。

**未覆盖 Host/Main/Godot/网络、1267四页共用10秒窗口、完整客户端或其他职业。** 既有14源客户端接线候选仍独立且未整体编译，不在本Store结果或本次发布中。后续完整可移植 producer 与真实玩家接线各自需要新的验证，不能复用本次PASS。
