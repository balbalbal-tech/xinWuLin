# Root 单目标反击：死亡与显式复活界面

本批基于已封 149。现有测试入口协商 `BladeRootEnemyCombat` 后，复用原 `LegacyRelifeForm` 死亡框与原默认复活按钮，不新增玩法入口。

- 原地反击是 NEW 单个 28732 的有限测试规则，不代表原索敌、追击或 29 只怪物 AI 已恢复。
- 死亡时输入被锁，自己的选中目标、K 选技和快捷键意图清除。不会因恢复而自动重放攻击，也不清除其他玩家独立的观战尾效。
- 按钮仅在当前角色可以申请复活、且服务器能力确认恢复政策时可用。Root 显示 **53/105 生命**；未知政策保持禁用。旧练习模式仍为 50/100。
- 用户点击一次原按钮才请求原 159 method2。等待真实生命 85 与复活 172，界面不预先写回 HP。内力、Gas、冷却及怪物状态不改，死亡前消耗不返还。
- HP0 冷登录仍显示死亡框。旧 owner、hero/death identity 的按钮失效；Esc 沿既有路径返回角色列表。

## 实际验证与边界

本批首轮客户端 Godot 编译自然 exit0，0 warning / 0 error；同一 DLL 的原 `MobileTumoDemoUiProbe.tscn` **410 项自然 exit0**（原381＋本批29），没有本路生产或 fixture 运行修订。实际 Csc 为921个作者源码＋3个生成源码，共924项；本路2生产＋1原QA逐SHA包含在真实输入中。

原框实际960×600节点几何：提示框 `(352,243)+(258,72)`，按钮 `(445,325)+(80,30)`；两者可见，完整落在 viewport 与祖先 clip 内且不重叠。真实 pointer 一次请求、pending 禁重复、政策未知禁按、owner/death 更换与关闭后旧按钮失效、旧练习50/100、Business死亡输入门及owner缓存保留均通过。这仅是该原节点的实际几何与交互验证，不扩称全窗口人工像素验收。

UI只合成已确认政策/生命状态来检查真实原框，不冒服务器或线协议验收。同链独立 consumer332、短原演员节点16均自然exit0；159、85→172、冷账死亡、197取消顺序和权威资源保持由对应Host/consumer证据约束。原框与字体恢复为固定官方原件；本UI闭包为旧26＋2，共28项，没有替代素材。没有新增PS、菜单、存档目录或玩法profile。

固定证据位于 `mobile-root-enemy-life-client/CLIENT_VALIDATION_RECEIPT.json`，原日志 `validation/first/ui-node.log`、`.exit`，实际编译 `validation/first/ACTUAL_CSC.json`。最终DLL SHA256：`6351387b5df8e971831f979148b850d1dd6561cc62c16d44fe37dedd9d466dfd`。UI受测原文仍保留，本文为唯一doc-only终稿。
