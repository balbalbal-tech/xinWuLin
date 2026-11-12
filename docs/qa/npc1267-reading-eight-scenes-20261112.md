# NPC1267真实headless阅读场景验收

基线8998c39a16b1411caba17552c303851740422fc3。生产首屏等待View已经在8cf18236发布，本次只发布测试源码、小型来源数据、配方与QA，不重复改生产逻辑。

## 实际执行结果

2026-11-12，官方Godot4.6.3 mono真实单次headless运行exit0；外层监督终态success=true、complete=true，独立outer核验exit0。8个标签按顺序完成，累计833次Need断言（包括布局、等待帧与日志等helper断言，不是833个独立业务用例）。130条观察包括100pointer、20layout、10pending。双尺寸实际视口960×540/1280×720均在交互前设置并检查。

每个尺寸依次运行：
1. reading_four_pages_explicit_confirmation_close
2. pending_close_reopen_send_failure
3. native_focus_notification_unknown
4. actual_view_clock_boundaries

实际完整标签分别追加`_960`与`_1280`。覆盖四页显式确认、独立接取确认、关闭与重开、在途请求与发送失败、注入焦点通知、真实View读取合成时钟边界。首屏BeginAccept在保留Snapshot时显示阅读预算等待文字；10秒传输过期仍独立生效，不能理解为120秒网络等待。

两份真实日志各33,941B且逐字节相同，SHA256均为`2b43960496b91ee06a0090a336860d2ae19638c25d9b9b9e82458124c1571934`。最终PASS含8标签/833断言。外部身份回执3,430B，SHA256`70070995e686885ad560748049e62a6b462861a59036375d6df03946c54ea375`。回执在构造Probe前产生，其sceneCasesRun=false是设计；场景完成由之后的真实日志及exit证明。

## 源码和运行身份

16个固定原始C#源=11个仓库生产依赖+5个fixture源；41个官方生成器输出，共57个PDB文档且全部嵌入。逐源SHA256、11个官方Git blob、外部依赖身份记录在tests/Npc1267ReadingScene/source-contract.json。官方固定ref逐文件内容与实际编译输入完全一致。

实际组件MVID`998386ef-d686-41c7-98b2-417f31fd8b01`；DLL SHA256`4f94a43942838256d051387f8c14fa9a58055f3106127b4627d289de59faa8f0`；PDB SHA256`c56a4b001656ddb24bdaee40839bde51f38a63f2265a873d6c33af5187670c0b`。Shared、Debug GodotSharp、GodotPlugins与System.Private.CoreLib共五模块核验，CoreLib实际固定8.0.34。component/Shared为空Location的受控映射，只证明受限metadata/resource对应关系，不声称完整内存IL哈希或实际backing path。

## 失败保留及资源

此前原生窗口真实失败：DOTNET_ROLL_FORWARD=Disable使请求8.0.0的官方宿主不能加载已安装8.0.34，出现hostfxr错误、signal11与监督unexpected_executable；0业务标签、无loaded receipt。违规pid/exe未记录，不能事后猜成某个辅助程序或pre-exec race。所有原失败日志、输出与清理证据保持不变，没有放宽唯一engine allowlist。之后独立新窗口采用LatestPatch，并仍固定实际CoreLib8.0.34；不允许minor/major升级。

新窗口局部磁盘stop26MiB/final28MiB含外部64KiB；最终计费22,908,928B，outer实际40,960B。单进程峰值RSS238,682,112B、组峰值271,757,312B；总17.576秒，清理1.664秒；6次空扫描，锁释放/关闭。旧编译失败、原生失败、所有冻结输入及SDK均通过保护核验。磁盘结果的final_receipt_complete=false保持原写盘协议，真实终态stdout为true且exit0，未修改原记录冒充成功。

## 明确边界

这是真实headless Controls与viewport PushInput验收，时钟、owner与协议回复为合成输入，焦点退出为注入原生通知。不代表Host/Main/TCP连通、服务器奖励落盘、实际OS鼠标或焦点、GPU像素、人类可读性或完整游戏验收。

发布的portable配方只做了源码/结构/静态包装验证与33个Python日志解析测试，没有执行它生成的新编译或新原生窗口。成功证据来自上述已执行的固定云端窗口，不能移植成配方已经跑通的声明。新地点构建产生新的路径/InputIdentity/MVID，必须重新核验与运行；不上传庞大工具、字体或绝对路径授权执行包。
