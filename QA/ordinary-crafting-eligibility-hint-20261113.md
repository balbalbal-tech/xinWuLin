# 普通制作：显示当前不可制作原因

唯一生产改动是 GameUi.OrdinaryCrafting.cs 中 17 行提示逻辑。新鲜、非等待、无当前制造且 CanStart=false 时，显示已知的行囊已满、精力不足、记录上限、负重超限或物品编号上限原因。既有结果和队列提示保留；按钮资格、数量控制、制作/取消请求及服务器规则不变。已发布 Life66 的旧面板回调保护保留。

受控结果：2 组原缺口观察；12 组候选测试、428 条组内断言通过。27 行前后矩阵比较按钮禁用、数量锁定、标题、输入、订阅、填充、提示和零请求事件；重复 Show 不累计提示。真实 UI 方法、DTO 和 Queue.Known 配显式 managed doubles，不是原生 UI 验收。

累计 API 编译基线为 80cbb1f5f4d79bb29203e0c0b8a7c24015ae287d，包含 Overview2、Prepared1、NPC footer2、Map Incoming3 已发布源码变化及本次唯一候选。csc 用时 36.133 秒，整体 36.431 秒；12 info、0 warning/error。纯字节 PE/PDB 检验确认 4017 个精确嵌入文档、23 个方法绑定，其中 8 个来自上述已发布源码。输出 DLL 未执行。较早固定 4a58 的编译仅是历史证据，不替代累计验证。

未验证原生布局/换行、渲染、原始 Prefab/GetImage、TCP/Auth/Store、完整资源构建或 loaded-memory 身份；未处理 cancelled receipt 原因。保存结果复核及仅准备的可移植配方见 tests/OrdinaryCraftingEligibilityHint.Checks/README.md。
