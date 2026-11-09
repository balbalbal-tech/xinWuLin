# 刷新最终写入与event0

恢复60877c内已到达6094ef的最终段：signed local94仅在大于local90时上限夹至local90，local9C同理对local98；不夹0。按原顺序对原函数this写7C、78、84、80。这不是A90所指NPC或当前宠物对象的字段。

此前捕获player非空才调用4b9edc，再以(type0,index,0)复用已恢复b101da实时vector分发。非空/空订阅均由明确的observed event owner提供，组件不默认现场为空。不误派speed事件1，不将找到的KPetObserver1/2/3注册套到event0。回调新加、删除handler时下一次size/索引读取使用实时结果。

测试覆盖四字段有序写、全部signed边界/负值、不发事件的null-player域、非空动态event0增加/移除订阅、writer和handler异常。测试数值为明确reached局部量，不冒称原真实计算已生成；未将缺失上游算术替换为常量，也未打通完整刷新/回收。

来源复用独立核验60877c完整3588bytes与既有b101da恢复组件。完整pins见../pet-refresh-reserve-execution-20261108/SOURCE_PINS.json。未执行或引入被冻结构造、脚本或提交，没有Host/网络接入。

原guard验证exit0，3.01秒，无警告/错误或guard触发；保留测试输出与资源结果JSON。
