# Guide 地点按钮：服务端兼容与包边界补充

产品 Host 复用生命周期 hotfix 的闭包：`6d996d90fa31bb87c58ae308131243270c4aeb817c075d2b294d702954930b02`。本包 **零产品修改**。

## 合约
客户端 planner 只从经过编译校验的唯一1206绑定读取地图/landmark/坐标，不接受按钮提供任意目标。要求同地图、native导航、源终点可精确表达、有效分段，最多256长度/4096拐点；失败不发送。

Main 只将该目标交给已有 queuedMove/FlushMove，最终仍是普通 Move(MapEpoch,Revision,X,Z)。服务器不识别按钮或新特权；其他正常手动移动依旧允许。客户端到达提示不授予 Visit 或经验，真正 GuideVisit 仍须实际已落盘位置、当前map owner/完整ACK、生命、Active实例和源3D1.5m范围同时成立。Visit只Ready、0XP；650只原NPC显式Submit。

Esc/新输入退休的是本地地点意图，不撤回已经发出的服务器移动；若旧普通移动确实合法到达，GuideVisit正常发生，不能称作伪奖励。本地界面必须保持此文案区分。

## 新增测试范围
真实Host TCP、合法Main07 Active根逐字节副本，故意注入首Roster ACK前的当前epoch goal Move，随后完整ACK重连验证旧epoch和旧revision Move拒绝，最后合法Move作连接仍可用正对照。本测试是 **defensive packet fixture，不代表正常Main自然会发送这些包**。

死亡Move拒绝、Ready重复到达、实际650唯一提交由先前生命周期32和paired Main证据负责，本包不重复计数、不虚报新增覆盖。

测试工程引用本地已编译Host闭包绝对路径，并依赖31地图navigation和合法同版本角色存档；不是仓库任意环境直接可跑的项目。复现先建立这些输入、调整Reference到同源闭包，用串行runtime.lock与120秒/2GiB预算运行 `Program(stage, copied-character-root, maps-directory)`。不得伪造前置或修改存档；凭据仅私有复制、不发布。
