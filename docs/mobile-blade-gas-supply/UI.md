# K内显式补满测试气

菜单23–25的原K资源状态旁增加“补满测试气（NEW）”。catalog18与现存档路径保持，已耗气的145存档可继续使用；菜单22无此按钮。此为临时测试入口，不是原版NPC、药品或自动回气规则。

- 仅当前Root服务器确认exact GasSupplyPolicy时显示。旧服务器缺能力时隐藏；未知状态、死亡/资源未知、未停稳、施法/换装/查询/补气pending或气已满时禁用。无需先选技能、怪物或某件武器，Networking仍逐项复核当前scope与准入。
- 显式点击只请求将Gas补至10。UI不乐观改值；只有匹配回复与后继真实状态确认后才显示新气值。未知回复保留等待，拒绝显示安全短提示；打开K、换选技能、关闭或换角色不会自动请求或重发。
- HP/MP、冷却、随机、怪物与施法账不受此入口修改。原十三项技能、选技/快捷1、原装备页和布局继续沿用。按钮依原状态Label实际bounds排在下方，原字体复用；关闭、scope/owner/epoch变化使旧回调失效。

## 实际验证

- 客户端首consumer编译0/0，184项后exit134：fixture曾将采样deadline写在既有短等待门之外。仅该测试4601→4599后第二consumer196/0、Godot0警告/0错误、同DLL原UI381/0。首日志、exit、输入及具名单fixture修保留；本UI生产3叶与原QA均零运行修，UI为首次实际执行通过。
- UI381=原355+26，使用原场景与真实pointer验证：打开不自动补气、显式一次点击、pending重复点击禁用、未知/拒绝不增加气、确认状态才显示10、满气禁用、后来真实消耗再启用、原HP/MP/CD/目标/技能目录不变，以及关闭/换owner/旧模式回调撤销。该节点的确认状态为受控fixture，不替代Host持久账或真实服务器验证。
- 960×600原节点测得按钮rect(459.04498,337.38983)+(217.5,27)，位于原状态下方并通过viewport与祖先clip交集断言；选择达摩长说明后按钮y=376.88983，仍通过同一可见区域断言。仅此节点几何及pointer路径，不冒全窗口、像素或人工视觉验收。UI日志无warning/error。
- 实际Godot Csc917作者源+3生成=920；本Business、View、GameUi与QA四叶逐SHA真实编入。原26资源/scene逐SHA/OID/size核同，无新资源、PS改动或额外actor链。原static-overlay与实际受测文档字节保留；最终只本doc afterimage变化。

固定证据：mobile-blade-gas-refill-client/CLIENT_VALIDATION_RECEIPT.json SHA0015bac5a0ac9d890d638c8b28449a1929cac7186abf6a03d22c8b28e48729ec；validation/second/ACTUAL_CSC.json及ui-node.log/.exit。实际联合28叶使用recovery/blade-gas-supply-client-revision2-apply/JOINT_FILES.json SHA5e301cdd58397105a335c3a0f9dcb72a713eca2c86302f2ff023df3685f83c7f。最终DLL SHA51a41a1569e062404e42fb7c1c48469993973b57b8013ccf5954a509fc365eb2。
