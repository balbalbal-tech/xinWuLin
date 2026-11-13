# NEW 任务记录：待提交记录筛选

固定基线 ffe1a91db3f04ca39851a3eb9355c8dc447a3d0a。仅增加本地阅读模式，不改任务进度、导航、结算、服务端权限或网络请求。文案“待提交记录/已记录待提交”不可解读为“当前可提交”。

实际8组 managed facade 检查通过，完整真实 View 与真实状态/协议/选择逻辑参与，synthetic JSON 在本地解码，不证明服务器或网络。空筛选与服务器确认无任务记录不同；原 Selection 语义和关闭后 All 默认保留。

另完成固定已知 Client 图 + 2生产文件的真实 Godot API/generator 编译：0警告/错误，12条既有 CS9258 info。生成器处理新 enum 属性与序列化桥，但未执行 native/UI。该 fixed ffe 编译图未纳入当时独立的 NPC27，不作全资源 MSBuild/Auth/Store/1267 验证。旧89156仍 UNKNOWN_AFTER_ENVIRONMENT_LOSS。

NPC27 后续已发布 bea033fd5296442228c780242c9843719cb26394，当前发布背景为 e61a8e34；本轮不是该新 main 的组合编译，Journal 两文件仍待发布。

详见 [测试与边界](../../tests/RecordedJournalAwaitingFilter/README.md)、[受控实际记录](../../tests/RecordedJournalAwaitingFilter/evidence/controlled.json)、[已知图编译记录](../../tests/RecordedJournalAwaitingFilter/evidence/known-client.json)。prepare-only recipe 不运行进程。
