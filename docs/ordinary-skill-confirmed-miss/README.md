# NEW 普通技能已确认 MISS 展示

- 将普通35/36 Whole技能的新已确认Miss事件接入既有ShowMiss飘字。不是原GS命中率或原版视觉恢复。
- 仅真实Miss、Damage=0、目标HP为正且前后不变，并通过fresh receipt、技能视觉slot/impact去重及完整目标引用后显示。StageRejected、Interrupted不当作Miss，Hurt不重复出字。
- 保留队列的角色对象、目标生命、视觉实例与fence检查；初始快照、历史重放、事件缺口同步均不补播旧Miss。
- 不增加资源、请求、资格、Gas、奖励或施放额度；不改变服务器命中计算或敌方反击。
- NPC、Map及Recovery完成限定源码审查。联合Client类型编译实际通过：2026-11-15 18:40:56.453761 UTC开始，63.390281秒；原工具终态0、csc0，1887pins稳定，进程组为空，12条既有info、无warning/error。
- DLL SHA256：30c96ea614bd6627be0d4e91f00c137628ea8c0e4a1197ecc95e08087985ad40。产物未执行；未运行Host、Store或客户端。原生字体、实际位置、动画与飘字时序未验；源码和编译不等同联机验收。
