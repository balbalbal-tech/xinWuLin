# NPC 只读页脚键盘入口

本项为 NEW 可访问性扩展，不是原合同缺陷修复。只将既有“查看人物状态”和“当前库存”两类只读入口纳入 Tab；训练、领取、升级及未知/通用测试入口保留原焦点限制。生产只改 NewConfiguredNpcReadView.cs 与其 Keyboard partial，不新增接口、交易或权限。

## 已验证

- 8 组受控 managed 行为通过，完整日志保留 8 CHECK + PASS。实际完整 View/Keyboard/Model 与明确 UI facade 一同编译。
- fixed 4a58e6a3 的统一目录 known-Client 图只覆盖上述两源，API 编译通过，未执行产物。1,535 + 1 源、167 references、2,480 生成文件、12 info、0 warning/error。
- 原 API reader 因错误假设 bool 返回形式失败。原失败保持；独立只读更正验证 callRet → CreateFrom<bool> → return true 与 metadata，保留 10 负例及 4 配置负例记录。没有重跑 SDK。
- API stdout 的内部绝对源前缀投影为 validated-source，原始 hash/bytes 与公开投影分别记录。其余四份 managed 日志字节不变，stderr 均为空。

## 不作的声明

未测 native Enter/Space 分派、真实 prefab/GetImage、Main、网络或服务端权限。关闭/owner/generation 回调为受控 facade 边界，不是线上轨迹复现。未声明完整资源 MSBuild、全局 PID 清场或 RSS 配额。旧 session 89156 仍 UNKNOWN_AFTER_ENVIRONMENT_LOSS。

公开 reader 从仓库根运行，仅核该精确源码阶段及精简证据。prepare.py 只生成输入与命令文本，不启动进程，也不代替原监督器。没有 Overview31、Prepared timeout 或分页候选混入。本包准备不含 SDK 或 Git 操作。

详见 ../../tests/NpcReadOnlyFooterKeyboard/README.md。
