# 实际Player的save-owner成员初始化

本批只补同一Player backing上的12字节：P+87128 DWORD timer、P+87130 QWORD owner。中间P+8712c四字节padding仍unknown，不清空整个成员。

复用原51eba8构造：timer=0，再owner=null；原Player构造4d9236调用此成员构造。实际Metric Player构造时接入此写序。registry默认没有frame provider时保持已构造但未绑定的owner0，兼容原调用者，不猜帧。

Host显式提供实际Core.Frame的延迟只读provider。registry创建不读取Core；Host Start在Accept任务之前调用Core.Init，实际Prepare才执行绑定。复用51ebd0：先51ed0e写owner=P，再fresh全局帧读取，最后写timer。原4daf8a在checker owner-reset4dafa4之前；本批NEW将该成员绑定映射到准入准备期，顺序为save-owner绑定→checker reset→NPC关联。该映射不等于执行了整4dacd6，也不证明原Player update资格。

原全局地址读取通过明确NEW只读alias映射到当前Host Core.Frame；没有构造伪全局内存或把墙钟/固定0当帧。provider失败发生在owner已写之后，不把失败转换成成功绑定。异常向外传播前新增NEW未发布分配清理，撤销该Player backing；尚未占用runtime槽，不恢复/伪装原reset成功。实际成员仍由同一个known-mask保护，退休沿现Player canonical撤销。

当前Host没有可供Player51ec10消费的原真实保存队列。本批不建立空fixture队列、不调用51ec10、不执行checker、不发属性包、不添加定时器。已有BusinessStore持久化保持原路径。

定向检查：默认构造0/null与padding不可读；实际两账号准备时owner对应各自真实Player地址、timer等于当时Core accepted frame；后入场者读取非零新帧；离开/槽复用不污染另一人的owner。

最终验证：session15278自然exit0，Debug0warnings/0errors，31项实际存储/两账号TCP检查PASS，包括provider异常传播、未发布分配清理后slot复用。原构造与绑定顺序已独立轻审。
