# 默认14手动升级UI契约修复专项验证

基线：`5ea3544f58087fa33362842ea4ae5f11da2c14de`。本文记录本次已验证的基线和候选。

## 修改

仅修改`client/UI/NewManualLevelViewModel.cs`的一行`TrainingSchema`，将`NEW-ordinary-training-equipment-manual-level-ledger-v1`纠正为`NEW-ordinary-training-damage-manual-level-ledger-v1`，与真实Shared协议的`LedgerUiContract`一致。其余字节不变；不改wire、身份/回执校验，不新增schema22或Host行为。

## 本次实际结果

- 基线217项检查通过，其中真实默认14状态和Prompt经协议解码、Manual reducer及Project后，在原ViewModel稳定触发`manual_level_ui_snapshot_scope`。
- 候选299项检查通过：同一合法Prompt可显示，明确确认后产生Confirm请求并经真实编解码验证；收到通过校验的当前回执前不在本地加级，收到后正确显示等级、余额和持久化确认文字。
- schema5/12原路径通过；13类身份错误和6类回执错误仍拒绝。重复点击、重复回包、Close、授权过期、未知结果锁定与同会话换角色边界通过。
- 两次专项编译及两次运行均退出0。编译日志均为空；运行日志各只有一行PASS。本次未进行完整工程编译。
- 两版均使用真实基线Shared；实际加载的PE/PDB、嵌入源、资源及每版7个显式源输入身份校验通过。未以旧批次测试结果替代本次检查。

两个固定报文经真实编码和成帧后的SHA256在基线与候选间完全一致：

- Confirm：`f34260424c198e942da1a24462c3b4d5a79e32ffd331241e1b4fd1f44dc75bc9`
- Receipt：`29e7b8c28ce324bb610ceeb1e0d34ea21ecc133372623408b90a44bd9ee7fa7d`

## 验证范围与证据

覆盖真实Manual状态机、Project、ViewModel及Shared编解码。服务端报文为测试构造；未运行完整Main、Godot画面、Host、Store或真实玩家流程，不能据此证明服务端实际落盘或完整UI联调。

- 源文件base blob：`55199e3077cb412a36780dbab0b65b309f0910d5`
- 源文件final blob：`94297fa5f98eca1574002264934f493f75ac028c`
- 候选源SHA256：`a4fd4680e33da734a6254bd079baa53e6ec3952c2fe2fe26f3a4d1b9868db4dd`
- Shared PE SHA256：`47e96e71f242cf21ee5e0780938620ccfea9648a4fefaf98b8a8ff03a97ca39c`
- 本次结果SHA256：`f9f866ab638a092f9bd177cdd7b7c19426e4a27e53836d6baeefcdc891619dc6`
- 差分检查SHA256：`0618493b41334a4c655d19ff37d247ee1106867f1a533d690db30f20ddac76df`
