# Region接收者顺序：有限原流程组件

本批不接Host、不扩大可见范围、不造82/83集合差。当前双人仍固定同图可见。

依据既有 `docs` 研究对应原GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf：64844a的已解析world/current-region尾段，6d1478普通c8/辅助f8接收链；6ce6a4内6ced99..6cee0f独立Player阶段。完整证据见原aoi-entry-exit-source-study（本批不复制旧大证据）。

- 当前区后八邻区；负邻区跳过，第二次邻接读取保留，目标array先于第二次当前区array读取。区域数组slot不是地图ID排序。
- 每区普通链后aux链；普通资格 `(link>=0&&!flag4)||sameNpcReference`，aux资格 `link>=0 && field198!=0`。每已遍历节点扣共享预算，过滤也扣；发送抛出时该节点未扣，next也未读。
- dispatch仍mandatory：普通modifier后必须fresh sender/link；aux无modifier。组件没有跳过这些工作的默认sender，也不声称正常回调等于送达。
- Player阶段一次捕获signed64 time(NULL)，先保存next，再读node+18/解析真实Player/index并调用4dc0c2。该入口不在每NPC更新末尾调用，不做去重。

Host接入仍缺：真实world/region数组slot与8邻接、每链节点顺序/池索引、普通/aux字段、源modifier与sender、源移动提交后成员迁移。当前metric X/Z与business mirror不是这些数据，未知不得填零/当空链。Host receiver编号也不是Player pool槽。地址/全局pool解析由mandatory provider提供；本模块不冒充完整原指针内存模型。

原普通region迁移未证移动端create/remove集合差。以后若建立NEW已知对象进入/离开政策须另行明确，不能将本组件作为原版AOI已闭合的证明。

验证：Debug编译零警告/错误，12项顺序/共享预算/异常前缀检查通过。测试覆盖负link自身例外、过滤仍扣预算、aux顺序、预算耗尽仍读取链头、邻区二次读取值、发送抛出不扣当前节点、Player先取next及一次signed64时间。未执行原GS，无Host行为变化。Player阶段的update回调必须接完整原Player生命周期，不能直接跳到checker。
