# 原技能费用确认文本：字段角色已闭合，实际显示仍有限定

本项补充 [39/42费用映射](skill39-42-cost-mapping-20261112.md)，不改其固定来源或收费结论。代码固定 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`，资源固定 `jx2Res@80d85636b0cd82bd5f334a2a6a360f507f4abdb7` 的原 worlddb。两者取得了可核的键/格式对应，但没有同发布版本或原客户端实际加载这份资源的证明。逐行源码及六条原记录见 [证据](client-cost-text-evidence-20261112.json)。

## 确认框真实模板与参数

Text4UI.SkillUpgrad_Text_1 的值为309。TextMgr.GetText4UI选择CLIENT_TEXT=1；DBMgr按 `(type << 32) + id` 查 string_text_list，因此键为4294967605。StringDef根据实际langType选择EN/CN/VN列，不在这里猜用户运行语言。

该记录的中文原文是：

“你同意花费{0}和{1}经验以便学技能吗？”

越文原文是：

“Xác nhận sử dụng {0} đồng và {1} kinh nghiệm để học kỹ năng?”

EN列为空。所读StringDef没有在该列为空时自动回退CN/VN的逻辑；不据此推断真实英语界面结果。

JinJiePage的单次StudySpell与UprgideSpell都采用同一模板：在费用记录及对应UILabel引用存在时，把costMoney经MoneyFormatAllString放入{0}，costExp放入{1}；StringBuilderManager实际调用AppendFormat。两个数初值均0，字段引用为空时不会完成对应赋值，因此不能省略这些条件，把任意实际对话框都断言为表内金额。一键分支不显示这段确认框。

这已证明该客户端代码/资源组合的显示角色：**costMoney是货币格式参数，costExp是经验参数**。不是从字段名猜测，也不是419/418服务端实际收费证明。

## 货币单位与旁标签

同一CLIENT_TEXT表的3113/3114/3115分别为“{0}金{1}银{2}铜钱”“{0}银{1}铜钱”“{0}铜钱”。GameTools.MoneyFormat把原整数按10000、100、1拆为三个分量，选择相应模板。

确认框用的MoneyFormatAllString不直接使用这三个文字模板，而按分量拼接[es:71]、[es:73]、[es:72]标记。这里只确认分量和标记位置，不把未核的图标资源或真实像素当成已验单位显示。

旁标签键9501/9502分别为“需要消耗经验：”“需要消耗铜币：”。JinJiePage:970–995确有：

- m_NeedExp.text = 9501文本 + costExp十进制字符串。
- m_NeedMoney.text = 9502文本 + MoneyFormat(costMoney)结果。

但两者在该段赋text前仍调用SetActive(false)，不是SetActive(true)。本次只核到公开UILabel字段及代码赋值，未取得目标预制体的两字段对象引用、之后的显示链或原运行画面，不能宣称玩家已看见这些旁标签，也不能判定它们永久隐藏。确认框实参与标签可见性是两条证据边界。

## 保持的差异与最小后续

旧GS教师源码中needExp/ModifyExp与Pay的参数角色仍按原专题保留。此处显示角色明确，不会使不同仓库/版本自动成为同一事务，也不证明手续费、扣款原子性或退款。不能仅凭数值对应反向互换costMoney/costExp，或直接判定服务端bug。

下一项如要恢复可见费用，应只补目标预制体中两UILabel引用与显隐消费者，以及确认框图标标记的实际渲染；模板和这六条记录无需再猜或重取。当前39/L1、42授权及NEW费用规则均未修改。

本次仅对已保存的3607550B原对象作有界数据解析。string_text_list压缩段2179586B，内存展开11525512B；前缀容量130767与实际130767唯一行及EOF完全吻合。仅保留六条目标原记录，未再次下载或落盘大展开表，未执行原客户端/脚本、SDK、UI或GS。Utils0实现仍未取得；raw DEFLATE是对该固定数据段独立验证，不冒称已恢复该函数实现。

