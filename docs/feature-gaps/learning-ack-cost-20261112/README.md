# 原学习回执、费用显示与真实学习记录的边界

固定原客户端 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`，当前重建 `xinWuLin@1debb16e95d6e54ec63ed37f163fe76d1df8c885`。本次只补已发布 FG-COST-001、FG-LEARN-001/002 的实际客户端消费者，不重写历史，不新增学习规则或运行结果。逐文件身份与精确行证据见 [evidence.json](evidence.json)。

## 新闭合：419/418成功回调与421完整读取分开

原 [JinJiePage.Study](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L600-L616) 发送419及技能ID，成功回调才调用 `LearnOneSpellLearnInfo`；[升级](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L716-L735)发送418，成功回调调用 `LevelupOneSpellLearnInfo`。不能将这里的缓存修改描述成发送后立即授技。

其成功门有两层：[RPCSession](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/RPCSession.cs#L33-L75)按递增SN关联等待对象及响应；[GameSession检查包装](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L687-L723)要求 `resp.info.err == 0`，再读取响应首个int，只有其值为0才执行回调。超时或断线会设置非零err。这证明已定位的客户端回调条件，不证明服务端保存发生在响应之前，也不证明请求幂等、扣费原子性或失败退款。

[SpellState](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellState.cs#L22-L62)在学习回调中创建本地L1，在升级回调中对已有基础等级加1；这两个回调不从响应读取最终等级、熟练度或额外等级。页面打开另发[421](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L283-L299)，通过普通RPC回调清空并重读四字段学习快照。421走普通err检查包装，不能把419/418额外读取的首int零码套到421负载。本次未证明原服务端响应全文或其持久化事务。

## 新闭合：SpellCost至少用于学习和升级确认

已找到 `auto_spell_cost` 的真实消费者：同页[升级确认](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L618-L653)和[学习确认](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L679-L714)按 `spellid * 100 + (spellLevel + extLevel) + 1` 查询；未在缓存找到该技能时等级项为0。取到的 `costMoney/costExp` 用于确认文字，相关UI引用和表项均有非空分支。不能再笼统说“未找到学习或升级消费者”，但尚不能把显示值当成服务端已扣金额、全部实际费用或每次施法消耗。

同页[一键路径的资格计算](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/JinJiePage.cs#L1289-L1388)并非一律使用基础加额外等级：前置技能比较读取基础 `spellLevel`；升级判断读取 `levelRequire * spellLevel + userLevel` 与 `studyLevel`，另有costType3熟练度分支；学习还区分None/And/Or/All。这些是该客户端页面的条件计算，不能自动提升为服务端授权规则。本次未取得相应费用表行，也未闭合这些客户端ID与原GS39/42的同版本映射，故不填39/42金额，不用extLevel替代原39/L6前置。

## 与当前39/42及registry的对应边界

已有[42真实学习与投影专题](../wuying42-real-learning-projection-20261111/README.md)保持其原固定截点。本次在当前main重新核对的Host、学习policy和39 writer三份生产文件与该专题相同：39/L1已有真实提案及收据校验，Host进入既有完整保存链，并按当前peer能力筛选Learned。不能拿原客户端L1缓存修改代替这条链，也不能由显示缺39推出持久学习丢失。

当前[39 writer](https://github.com/balbalbal-tech/xinWuLin/blob/1debb16e95d6e54ec63ed37f163fe76d1df8c885/server-business/Online/BusinessStore.MobilePracticeWenshuLearning.cs#L42-L69)只stage私有提案，自己不发布或发送成功；其39/L1收据绑定owner代次、操作、接触和前缀hash。[Host学习与回复](https://github.com/balbalbal-tech/xinWuLin/blob/1debb16e95d6e54ec63ed37f163fe76d1df8c885/server-business/Online/BusinessServer.MobileCombatPractice.cs#L210-L260)另有当前lesson、代次、session、revision、token及能力门。原[42条件专题](../wuying42-player-learning-effect-20261111/README.md)和当前42未授权边界不因上述客户端取证改变，39/L1也没有因此变成39/L6。

已发布[registry55 QA](../../qa/mobile-practice-registry-20261112.md)只覆盖真实backing及opaque token生命周期，明确不认证Peer，不验证Wenshu收据、持久Store发布或UI。不能将该55项与只读学习投影合并成“真实学习已验收”。本次未运行任何学习、Store、Host、客户端或编译验证。

## 最小下一步

原版继续取证应针对同版本419/418服务端处理及对应费用表行，查明条件、借记、学习写入与回包先后，而不是由客户端零码或另一个GS版本的Lua顺序补出事务。当前实现的后续验收则分别记录“显示费用”“同请求回复”“已验证持久学习”“重读快照”“当前peer/owner可用性”；只读投影不新增权限。纯组件读取、真实保存/冷载及Host/界面流程各自报告，不用任何一层代替下一层。
