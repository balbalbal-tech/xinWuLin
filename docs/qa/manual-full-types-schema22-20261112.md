# Manual 完整控制器与视图：可选 schema22 基础接线

## 本次范围

仅更新 [Manual 控制器](../../client/Business/New_ConfiguredManualLevelClient.cs) 和 [Manual 视图](../../client/UI/NewManualLevelView.cs)。不开放 Main 的任务1267入口，不改变默认 schema14 路线，也不加入新的任务视图、启动参数或其他 Main 接线。

控制器的 AuthenticateTrainingEquipment 增加可选 agreement，默认 null；视图的 ResetAuthenticatedSession 增加可选 default1267，默认 false。旧参数个数的调用保留源码兼容，需要重新编译，不承诺已编译调用方的二进制 ABI 兼容。只有显式传入有效 agreement 才选择22的账本说明、状态和视图模式。Invalidate 会清除 agreement。

HasUnsettledMutation 读取真实状态的 ConfirmPending 或 Faulted，供之后的跨功能互斥接线使用；本批不宣称 Main 已使用它。已发布 State 的30秒确认期限与 ViewModel 中 schema14 对应的 TrainingSchema 字符串保持原值：`NEW-ordinary-training-damage-manual-level-ledger-v1`。

## 本次实际编译

两份完整生产类及其完整依赖共14份生产源，加2份编译支持源，以 .NET SDK 8.0.428 编译为独立 NpcManualControllerClosure 库。引用实际 GodotSharp 4.6.3 API、当前 Shared 和163份框架引用，无成员 stub，未抽取或删减这两类。Nullable、checked 和所有警告视为错误均启用。一次 csc 退出0，警告/错误均0。

真实 PE/PDB 的16份文档及嵌入源逐字匹配编译输入。静态解析实际元数据与 IL 确认：

- 两类均继承真实 Godot.Control；agreement 的可选默认值为 null，视图三个模式参数的默认值均为 false。
- 视图清理面板后，把 connection 和三个模式参数按原顺序转发给 ViewModel。
- HasUnsettledMutation 实际调用 State.get_ConfirmPending 与 State.get_Faulted。
- ViewModel 中 schema14 对应的 TrainingSchema 字符串仍为 `NEW-ordinary-training-damage-manual-level-ledger-v1`。

产物 SHA256：DLL `49e77303acb45d1a81445bc8b980354f6f0fba799f6b3f80538b083995208981`；PDB `d592d406ceaae8e6cb0bcd54981bace078bdabae741b6c28fc2711812a81e8cb`。MVID 为 `e8459eea-6725-4dab-89ce-f9c157662025`。

## 证明边界

本次是完整类的 C# 编译与产物静态检查，没有加载或执行该库，没有运行 Godot 源生成器、场景、布局、信号回调或 UI。整个 Main/Client 尚未完整编译验收。

此前真实 Store/任务组件桥接使用了这份控制器的11个原字节成员，配有明确的场景与传输替身；它补充了所到达路径的行为证据，但不代表11个成员的全部分支覆盖，更不替代真实 Godot 视图验证。新的任务视图与其 Main 接线仍是独立未发布候选，不属于本次结果。
