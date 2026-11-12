# NPC1267 首页到达前显示阅读剩余上界

## 修正范围

基于 `3c9dc685d58a7180b37df7090786d58156acaffc`，只改 `client/UI/NewDefault1267View.cs` 的一个展示条件。读取当前固定提交确认旧文件 Git blob 为 `bcd1654d7b762eec0d4caeb6e0776d55ca0b60ae`，与120秒阅读/10秒确认版本逐字节相同。

State.Request(BeginAccept) 保留之前的 Snapshot，同时开始阅读期限并设置 Pending。旧 View 只在 Display 为 null 时显示等待来源对白，导致普通首次等待路径仍显示旧 Snapshot 的到访说明。本修正也在 IsReading 且 Pending 操作为 BeginAccept 时显示已有等待文字与本地剩余上界；不更改 State、协议、服务端、按钮授权、持久化或经验。

120秒是 NEW 阅读预算上界，不是原版期限，也不是120秒网络等待保证。待回 BeginAccept 仍在10秒传输期限到达时关闭并保留 Unknown。等待期间按钮仍由 Pending 禁用；关闭不能取消已发请求。Page 到达后恢复页内容；BeginSubmit、初始 Snapshot、确认、关闭及失败路径不新增自动请求或重试。

## 本次真正执行的验证

一次独立窄编译，真实进程退出码0。编译13份完整源码：新 View、现有 State、真实 UI 依赖及编译辅助文件；引用真实 Release GodotSharp 与 Shared。编译器stdout/stderr为0字节，零警告、零错误。

- 新View源码：3720字节，SHA256 `e98884c2f3a87ea145a7314a06240fcad632463ed42c1e7ec4092d3285e69de0`；Git blob `57f674265353f73a9cdef5be8c6aae7dbaabdb49`。
- DLL：95,744字节，SHA256 `5c0a358f8a7467976958ed7a42f35358a3c8441bccebf7b70225e3f6ada71797`。
- PDB：64,504字节，SHA256 `eba3d0a4fc773a8edea5a83ebc7427982c030e0e958a37458ee10aff783607d8`。
- MVID：`ad73ec51-0659-4312-82f3-3d61cabbc3a4`。
- 精确13份源码文档和13份嵌入源码匹配；PE/PDB链接及引用身份通过。
- 实际IL中 Refresh 调用 IsReading、Pending、LocalRemainingMilliseconds各2次；Configure保留2个真实按钮订阅。State两个只读getter没有写字段。此项只验证编译后方法与调用面，不证明UI分支语义执行。
- 原始执行记录SHA256 `96c627fce38970a4f96ba47750eca8c1aeebbb7b989e9963427356c08cd130b2`；编译结果SHA256 `76e301e17eead09ca1b5da3f3d9e4636e7e09e2314d1aa923bc27882504fac58`。

七个Python源码/闭包测试方法全部通过，涵盖：精确单表达式改动、源表达式28种布尔组合、7个向上取整边界、未来fixture断言存在性、编译计划输入身份、IL检查器调整、旧冻结源码保留。测试脚本SHA256 `461c24bb7b08100f44a67eb1019ff6cd6d0995d8af2ff5387b49c3206d7e86ee`；结果日志SHA256 `e3346ce1213bd004a94e11525e9ce38a6a3c1c2b8cc0426336687b9e9fb5a8d9`。这些Python测试没有执行C#界面。另有40个模拟进程guard测试、27个合成元数据/IL检查器测试通过，不能算游戏场景通过数。

本次编译输出及记录占用249,856字节；外部执行证据24,576字节。观测峰值单进程RSS140,177,408字节、组RSS172,335,104字节；6次清理扫描无残留，锁释放。磁盘结果按既有最终写盘协议保留complete=false，真实最终stdout为complete=true且真实exit0；两者共同作为完成证据，原记录未改写。

## 明确未验证的范围

没有运行Godot、源生成器、真实UI分支、完整Main、Host、网络或玩家持久化。本次没有执行任何C#业务fixture。未来真实View fixture为4组流程×2种视口，共8个最终标签，当前执行0场；七个Python测试不等于七场或八场UI通过。

13源Release API编译不能替代16源Debug API及官方源生成器场景编译。真实字体布局、首次等待文字可见性、实际按钮点击、焦点通知、迟回及关闭时序仍需独立场景验收。不得把旧146项组件结果升级为本次View运行证据，也不据此宣布完整客户端构建、GPU视觉或玩家闭环已通过。

本发布仅包含一个View源码和本QA；不包含未执行的scene fixture、运行器或生成产物。
