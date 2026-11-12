# 普通升级的选择变化：确认框退出已闭合，实际输入可达性仍有限

固定原客户端`jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。只查官方源码，不运行原引擎、不修改NEW协议。[证据](evidence.json)包含本次定向读取及复用完整文件的身份与行号。结论是**存在明确的条件交叉路径，尚未证明真实用户输入能完成该时序**，不是已复现漏洞。

## 1. 确认框不会在这条代码链中一直挡到RPC完成

JinJiePage618–647行写mCurId=id并将无参数SpellLevelup绑定确认。MessageManager100–119行把回调放入MessageBox；MessageBox把listener交给MessageButton。MessageButton.OnResponsed先设置父框IsMustClose=true，再调用listener。

CodeShare.Form61–73行的setter不是单纯标记：先尝试SafeClose。顶层同类型框时，271–276行立即PopForm；UILayerStack252–280行弹出、Close，并对下面未标关闭的页面调用DirtyFromPop。然后才回到MessageButton调用升级listener。若不是顶层，SafeClose失败才保留待关标志，不能把这一非顶层情况写成必定立即关闭。

所以正常顶层确认分支不能靠“确认框一直存在直到响应”证明串行保护。实际遮罩/输入还须看下述边界。

## 2. RPC关联ID不等于冻结页面字段

SpellLevelup716–724行把当时mCurId写入418；成功回调再次读取同一页面对象的mCurId。GameSession687–723行通过X0启动协程，先发包再yield WaitRPCPacketResp；只有transport err=0且正文结果value=0才执行成功回调。

RPCSession33–41、64–80行用独立序列号匹配等待项，断线会中断；WaitRPCPacketResp超时或错误即停止等待。这些门证明回复关联/成功条件，不捕获JinJiePage.mCurId。该发送与等待链没有创建WaitingBox、禁用学习页按钮或检查页面generation的代码。这里仅指所核链，不推断全应用绝无外部输入锁。

## 3. “换选”必须具体到会改字段的入口

JinJiePage533–558行切换lastWuGongData本身不写mCurId。因此仅点击另一个已学、暂不执行升级的技能，不能据此推导旧回复错用ID。

可写字段的正式入口是UprgideSpell、StudySpellNoBox和StudySpell（620、657、681行）。例如：

1. 技能A普通升级确认，发送418(A)，成功回复暂未到。
2. 页面仍可接受输入的条件下，首次选择一个可学习的B，OnClickItem560–562调用StudySpell(B)，在弹出B确认之前已写mCurId=B；也可通过明确点击另一个技能的升级入口写B。
3. 即使B尚未确认，若A的成功回复此时进入原callback，该callback会用当前mCurId调用LevelupOneSpellLearnInfo。

这是按源码成立的条件序列，不是运行结论。它不要求先发送第二个RPC；也不能扩张成所有换选都会改变字段。首次学习419与OneKey升级418捕获参数ID，不能与普通升级混为同一问题。

## 4. 关闭/重开并未补成已证安全或已证漏洞

JinJiePage.OnClose326–332行关闭两个子窗、清m_itemInst，没有本地取消RPC或清mCurId；OnOpen292–310行重置lastWuGongData并重新查询。协程由X0而非该页面启动，不是页面自带协程。

但本项没有核完FormManager.RemoveForm的销毁/缓存策略、热更新对象复用及X0生命周期，不能因此断言关闭再开一定复用原对象或旧回调一定可操作新页。这个分支留作独立生命周期检查，不能用它替代上面的同页条件路径。

## 最小仍缺闭包与下一可测行为

尚缺真实JinJie页/MessageBox预制体的遮罩与输入命中、全局网络等待期间是否另有输入锁，以及实际同页事件/回执调度顺序。没有执行这些环节，不能给出“用户必然能错升”的判断。GS GetLearningSkill设置者也没有由本调查补齐；418不是其已证协议桥。

后续若获准测试，仅观察三个明确时序：

- A确认后，仅换选已学B但不打开学习/升级入口，核字段是否仍A。
- A确认后，打开B学习或升级确认但不确认B，再交付A成功回执，记录发包ID、当前字段、回调所用ID；必须走真实输入门，不能直接改字段冒充可达性。
- A确认后关页再重开，分别记录页面对象身份、回执关联与新页显示；独立核复用/销毁，不能拿同页结果代替。

NEW现有明确offered skill、token、owner及版本关联继续保留。此处不建议复制原可变字段结构，不修改原/NEW事务，不推定退款、回滚或自动重发。所有上述场景均待执行。
