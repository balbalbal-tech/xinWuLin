# 普通任务奖励与手动逐级升级：历史运行证据

本目录仅发布安全证据，不修改产品源码或存档。相邻原10文件逐字保留该次运行的测量与失败边界；`MANIFEST.json`只覆盖其中9个原payload，不含本README。

## 该批次实际结果

E1 301项、E2 35项、E3R 17项、E4 40项、E5 17项通过。原E3为282项后FAIL：合法Travel已提交到map25，但旧后台Read造成入场断线；不能概括为“E1–E5全部通过”。独立存档验证后，E3R仅重新连接读取已提交结果，没有盲目重发Travel或奖励。

真实来源1204对白后显式Submit，奖励恰为70XP；随后E4原升级入口取得新权限并显式Confirm一次，花费10，派生等级2、剩余60；E5重连保持同一持久结果。HP100不变、升级回执恰1，无额外装备、药品、技能或属性成长声明。

重复旧/禁用按钮只证明本次UI不会多发：wire Confirm恰1。**这不是同一capability直接重放到服务端的测试。** 本包未验证正向升级能力10秒过期/取消；另批NPC只读页30秒过期也不能替代该验证。图形/GPU renderer仍HOLD。

## 后续Travel修复已独立发布

原payload内`UNFIXED_IN_TESTED_BYTES`、`KNOWN_TRAVEL_BUG`及旧Host哈希描述的是本批次测试时使用的历史字节，不是当前main仍未修复。后续Host-only重试仍FAIL，最终Host+Client修复及新的实际Main285项通过已独立发布于提交 `232aea14245b1d93bdf87deb8ea3d5b0affaa98b`，证据在相邻 `../ordinary-travel-read-retirement/`。该后续成功不回写或覆盖原E3 FAIL，也不改变本包E3R→E4→E5的历史分支。

## 旧manifest注释与源码关联

`source-and-binary-closure.json`嵌入的`uiOverlay.pureTest`保留旧注释`FINALPASS 26`。其5个产品源哈希与已发布NPC footer V2全部一致；不是产品源错配。后续测试扩充后的实际Program与已发布Program逐字一致，执行日志为31项；31项证据在既有 `../ordinary-npc-test-shortcuts-v2.evidence.json`，不能把本包旧26注释直接改写为31或当作新的执行证明。本包自己的各episode计数以原始安全汇总为准。

原10文件不含真实角色名/ID、token、capability值或原始存档；部分运行命令保留工作区路径作为历史定位信息，而非可访问资源链接。没有发布原始引擎日志。
