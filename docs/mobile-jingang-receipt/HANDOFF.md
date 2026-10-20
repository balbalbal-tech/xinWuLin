# 金刚怒目：专属回执表现与 Cleanup3 纯门控

## 状态与权限
此包只追加专属文件，依赖已冻结金刚 primary-preparation 的 17 文件。没有公共 catalog 编号、技能授权、Store 字段、资源许可、Host 时钟、普通网络 dispatch 或真实 TCP 验收。

候选身份 gs2376-mobile11065-l1-cleanup-primary-candidate-v1 只用于类型边界测试；真正公开 typed identity / policy / activation 必须另审。不重解释任何旧存档。所有 gate decision 的 GrantsExecutionAuthority 恒为 false。

## JingangCleanupPolicy
- 纯输入输出，无 Stopwatch/DateTime/计时器，无 HP、RNG、保存、资源余额、packet 修改。
- 源 stage 0/266/600/0：Cast2=266ms、Cleanup3=866ms；只产生 ordinal1/source2376/phase3 的 due。195 对应 Cast，不因到达195就提前执行伤害。
- elapsed 为未来 Host 已接受 runtime 单调时钟计算的毫秒；不把 UTC、GS wait6/burst22 或源 frame 转成该值。调用方需保证时钟 token 与真实 runtime owner 一致。
- 接受身份包含 character/generation/cast/operation/serial、原大小写 MovementSession、runtime clock token、目标 UID/原大小写32位hex epoch/int64 creation、health hash 和修订。相同目标允许间隔合法再生，不强制先前 HP 连续。
- 只有 caller 已在同一 whole-store 事务验证的独立 AggregatedQi cost2 事实才能经过结构门控。Fact 的 PolicyId/Hash/Digest 不是本 helper 验证过的真实 owner 许可或密码学签名，不能由 request 构造。现行冻结刀法 owner 明确拒绝本候选，负向测试真实引用该 reducer，未扩 enum。
- pending 冷载、取消、离图/退场、caster 死、旧 target 死、重生 epoch/creation 改变、修订倒退均停止。已有 ordinal1 从不补发；不制造第二段或把原子2380折算成主击。
- 本包没有持久 journal/历史 validator；记录 roundtrip 是测试 DTO，不是可直接落盘的新存档协议。

## JingangReceiptPresentation
- 两个显式入口：BindAccepted188(owner) 和 BindObserver2964(observer)。调用方必须已验证对应真实接收路径，不能把 observer 当 owner188。
- 两端使用完全相同的候选 definition、2376/11065、cast/serial、session/scope/target-creation reference 和 ordinal1。
- observer2965 的原 stage 由公共 decoder 规范化为现有193/194/195/197，不添加新 opcode。
- 193 绑定原3002动作，194 尊重空 Channel，195 是空 Go / Cast2，不执行本地伤害。动画到866或自然到1s都不会生成176、费用或197。
- ObserveCommitted176 需要未来已验证的 SourcePhase3 和 ordinal1；该 phase 来自新 admitted definition/commit adapter，不能由195或动画时间推导。此方法只消费表现回执，不写HP。
- 原 Hit 为空，missileSoundGo=fhqgA 只属尚未恢复的 missile。正伤、零伤、miss均不造 Hit mesh、音效或借梅花/罗汉表现。
- 相同生命实例的已投影致死目标可以消费最后176；重生、旧scope、caster死亡、取消或退场阻止迟发。197/Retire/ExitTree 释放动作，高水位拒绝重绑。
- 每个 caster/scope 应使用独立 presentation owner，不能把不同 caster 的 cast sequence 放进同一 high-water。

## 公共桥接待办（未完成，不可绕过）
1. 新 typed root definition 与严格五属性 witness / producer replay，沿已冻 provider Capture/ValidateSnapshot/Resolve，不重用别招 trace。
2. 新独立资源 policy 明确允许2376 accepted cost2，实际接受事务、能力激活、容量/不足/重复/冷读全部验证；既有少林 Gas 不得借用。当前 Qi initial1 无被动恢复，不能为了凑可用而擅改初值。
3. 把 Host 当前 root 的195-at-Cast即时伤害路径改为此根专属 Cleanup3 事务。保持从真实 accepted 单调时间计时与 current owner fences，一次最多主段1；197不可先于该段提交又迟发176。
4. 旧存档此候选字段必须为空，activation append-only；所有源 snapshot、cost receipt、目标健康、全局/外部 RNG 必须重播；本 helper 不替代存档验证。
5. owner188/193/194/195/176/197 与 observer2964/2965 双入口白名单、typed解码、ordinal、取消/断线/切图/重生与本地正反回执都接通。
6. 实际 TCP 需验证 cost只扣一次、insufficient不变更、866前无主击、866后的真实176/HP、取消266前与266..866间、pending冷读不补发、死亡/重生、重放、observer无owner增量、老版本兼容。
7. 原 missile634/sub2380概率30-factor20/selector 未闭合仍保持具名未执行。若新规则先接 primary-only，明确用户授权的 NEW 单NPC/时序/范围/CD差异，不能称完整原版恢复。

## 复跑
- tests/JingangCleanupPolicy 是纯窄 net8.0 项目。可选 -p:QiReducerSnapshot=冻结 AggregatedQiOwner.cs 的绝对路径启用4项实际负向边界，普通76项/带该边界80项。
- client 专属文件叠加到独立原动作测试 checkout，排他整编后 Godot --headless --path CLIENT res://QA/JingangReceiptProbe.tscn。它使用合成 admitted receipt 与真实 source 模型，不是网络技能已通。
