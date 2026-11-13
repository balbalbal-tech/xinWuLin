# NPC 空来源菜单说明（NEW）

只在已显示的 Menu 结果 Choices 为空时增加一行解释：没有来源选项不等于没有任务，也不表示当前接取/提交资格。SourcePreview 不加此行。仅 Model 一行，不增加选项、接口、权限或自动操作。

完整 before/candidate Model 的 6 组受控测试已通过，before 仅 namespace 改名。覆盖空/非空菜单、源预览、源文本及状态保留、替换/关闭/重开和 8 种非法输入同拒绝。原 csc 与 model 两阶段均 exit0、process-group closed；1.269s，四日志与两产物身份记录完整。

固定测试基准为 4a58e6a3；80cbb1f5 的 Model before 字节未变。不是新的完整 Client、View/native 或真实 catalog/network 验收。实际 catalog 数据未载入，未声称具体 NPC 是空菜单；旧89156仍未知。

公开证据与仅 prepare 配方见 ../../tests/NpcEmptySourceMenu/README.md。公共 reader 不启动进程；记录中的 DLL/PDB hash 是历史产物身份，不是交付二进制。
