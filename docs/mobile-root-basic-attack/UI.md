# 同目标再次点击：空手普通攻击

基线：已封 local153；同菜单23–25、目录18，独立服务器能力 BladeRootBasicAttack。普通攻击 GS1/display11001 不加入K十三技能列表，也不读取或替换当前K选技。

## 操作与边界

- 首次点击或换目标仅选中；再次对同一当前对象完成左键按下、释放，才尝试一次普通攻击。每次都需要新手势，无自动连打、自动追近、停止移动后排队。
- 先按 I/F4 打开原装备页，点击已装备的武器格卸下，等待服务器确认 slot10 确实为空。三件现有武器均不作为本次空手普攻准入；选技能不会自动卸装。装备页按钮是单次点击，无需双击。
- 仅当前 owner/scope/entry/creation/death 身份可复点。死亡、退场、换creation、拖动、GUI/modal/text-focus、移动或写入未完成、pending、装备未知、范围/频率未就绪时不能成功提交。待同步/拒绝均保留准确提示，不乐观播放动作或改资源。
- 客户端专用API复核真实空槽与服务器 BasicAttack 状态，普通攻击范围按其独立3米规则；不借用K技能的1.2米门。GS1成本0MP/0Gas、频率1067ms，伤害只由服务器原Core74时钟处理，UI不由195或按键制造伤害。
- 原22仍只选目标、显式K/快捷动作演示；旧Basic/Practice入口及原技能快捷行为保留。

## 源与验证范围

原 jian2Code PlayerController.cs 696–708：同GUID再次点击触发 m_bAttack2Die；本批只借同目标再次点击意图，不恢复该自动攻击循环。原文件 OID30f8eb78144505e3ccb2a467a0fc74167e3a520d，固定提交28a9d045635b830e32b03ef55364de13c1c4f6d8。

本批仅一生产 Business 叶、既有 MobileTumoDemoUiProbe QA 与本文。原410检查加25个有限检查，第三次构建所得同DLL实际总435自然通过：真实 viewport 按放、原 SourceClickGesture、同一个生产 DispatchMobileRootBasicClick 适配器；覆盖首点/换目标、五身份变化、仅释放提交一次、在途/移动/能力未确认拒绝、K值保持、拖动、GUI及手势失效。拾取身份与提交门为明确合成输入；真实网络编码/空槽资格/范围/频率由原 Networking consumer 验证。此次不加载新世界actor射线或做像素验收。

## 实际验证

- 第二阶段必要Godot构建0警告/0错误；UI原410项通过后，首新增outside-GUI前置失败。QA使用WantedEnvelopeProbeOnly跳过GameUi._Ready，漏掉原第31行MouseFilter.Ignore，致合成全屏根默认Stop。保原410/exit1日志，生产未改。
- 仅原QA初始化补同原值并增加诊断，outside-GUI断言保留。第三阶段必要Godot构建0警告/0错误，同DLL原节点435/exit0，无UI warning/error；consumer389与actor24沿第二阶段已经自然通过的独立证据，不重复运行或冒称同第三DLL。
- 第三阶段实际Client Csc924项=921作者源+3生成，逐SHA包含本Business与QA。运行输入/原28资源回核无漂移。诊断原样：root=(0,0),(960,600)、filter=Ignore、point=(100,200)、gui=False；后续真实按钮覆盖点仍拒世界手势。
- 既有达摩/Gas状态行仍只记录960×600节点矩形可见，不泛化为全部窗口像素验收。本批没有新世界actor射线/人工双客户端测试。

固定证据：mobile-root-basic-attack-client/CLIENT_VALIDATION_RECEIPT.json SHA89a77cffa463c5bad579b2ca5f6175c6ef38bddf3896a843dee3c5292b01e853；validation/third/ACTUAL_CSC.json SHAad042550760c228c8b57dc77bd1ad5d65a23ace379d31d208197070d23fd9c2c；third/ui-node.log与.exit。最终DLL SHA940c62247971b02de9040791059ef9b0fc5c5694da59ec7680c423a6108e795c。首失败与QA_ROOT_FILTER_FIX_RECEIPT独立保留。本最终文档为单独afterimage，静态及受测原文档均未覆盖。
