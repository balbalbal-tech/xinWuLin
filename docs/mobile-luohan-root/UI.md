# 罗汉拳共用K与快捷1

菜单23–25使用catalog13独立新档，同一K和快捷1现有八项。菜单22仍为原两项无伤害演示；旧档保留，须原版本读取。

- 第八项为GS35/display11069罗汉拳，原icon30089。服务器Requirement确认真实飞鱼手1005/Gas1；原七项仍真实戒刀1001/各自MP。按I手动卸刀、装飞鱼手，再在K选罗汉；装回戒刀可选原七项。选技能不换装备、不自动攻击。
- K与快捷显示服务器确认的Gas当前/最大值、当前技能成本和装备要求。NEW fresh Gas10；accepted35扣Gas1，MP0不能称免费。未知/不足Gas、装备不符、距离、pending或独立CD均保准入门。UI不回填Gas、不预测扣费，服务器最终判定。
- 本模式仅一次Type1主击；原动作、命中特效和声音按真实回执接入。原定身及177/178后续未接，不冒原学习或六槽书。NEW stop1000/CD2000与原动作键尾466.6667ms分列。

## 本批实际验证

- 原脚本shadow：配置93首exit0；菜单首exit1仅旧“先装备戒刀”断言。具名单测试字符串改为按技能要求装备戒刀或飞鱼手后，菜单240第二exit0；未为此修改生产。两次输入post无漂移，首日志保留。
- 客户端首consumer编译因其独立测试叶nullable检查失败，未运行UI；该单QA修后第二consumer103、Godot0警告/0错误、actor28、同DLL原UI261均自然exit0。本UI四个C#无运行修。
- UI261=原237+24：真实原slider将第八行滚至offset780.9961，点击row/clip/viewport交集；选择不攻击，确认1005资格后显式快捷提交35，pending定义冻结，Gas未知/不足拒绝，模拟已确认换回戒刀才允许原七项。此节点使用合成已确认状态；实际98/100换装、扣账/重放/cold由独立Host/client证据负责。
- 原状态Label实测rect(459.04498,283.38983)+(217.5,62.5)，960×600内，visible=True，三段文本实际换行为4行。这仅证明本次真实节点几何位置，不冒全窗口尺寸、像素或人工视觉验收。
- actual Csc 907作者源+3生成=910，含本UI三生产+原QA四叶精确后像。原26资源/scene逐SHA和官方OID核同，无新资源；默认8、菜单22及构建receipt流程由原脚本检查保留。

固定证据：mobile-luohan-root-client/CLIENT_VALIDATION_RECEIPT.json SHA71327238eba31afadad6ee0c3ab7ce2a3974199c1f57983546b148fed9208af9；validation/second/ui-node.log/.exit、ACTUAL_CSC.json；DLL SHA86bfbc1d2ee7987a080e82c682d09f42a683c669a8d428663f8455ef2209c9d1。PS时点原文档保留在overlay，只有本最终文档后像变更。
