# 地图93：2006与2007的保留原模型呈现

## 本次范围

- 精确接入地图93的1个2006来源（模型1536、`monster_10189`，右手4410锤）和13个2007来源（模型1537、`monster_10190`，原配置左右均无道具）。与既有2008十一只、2009三十只合计55个怪物；不改实体、spawn、位置、领域规则、技能伤害、网络或存档身份。
- 使用仓库已存在的9个转换glTF/BIN/PNG，不新增资源。2006右手是真实皮肤骨骼上的 `BoneAttachment3D`；2007不补造武器。只在当前加载闭包、实际body/player/mesh/骨挂/道具引用和祖先关系成立时准入；失效的已绑定actor不能降格借用无赖，新actor缺资源仍可明确fallback。
- 本地呈现按configured地图93的精确来源绑定，并不靠v4开关改身份；本次实际验收是启用bundle的受控组件，不扩大为所有模式的Main实测。旧1184/1185/2009六个Bind/Has方法和已发布原无赖guard保留。
- 不增加原文件固定长度/SHA拒绝；仍检查路径、格式、预算、glTF实际buffer声明和同次加载闭包。

## 来源与hurt差异

已核 `balbalbal-tech/jianxia2` 的固定commit `10997606fbcb870f23762487239e6a5fa9f7db72`，并逐blob取得这两份原prefab与 `hit_70` / `hit_69` 等必要证据。此前未证repo归属的记录保持原状；这次核验不代表所有转换mesh数值或旧Unity运行行为已认证。

两份原hurt各有3条指向原prefab中不存在节点的恒定TRS曲线。2006原132轨道对应保留129通道，2007原96对应93；原prefab有效路径和有变化的匹配轨道未丢失。资源及原警告未修改，也未全局忽略warning。Godot中的有效五角色用于**NEW本地动画呈现**，不据此恢复原技能/伤害公式，也不宣称已运行Unity或证实其缺路径处理语义。

## 实际验证

- 291项纯policy检查通过；小型helper完整方法体编译通过，明确不是完整产品替身。
- 完整Client：1224显式源（含元数据1225）、167引用、7资源、7生成器、2218新生成输入、0旧生成输入，编译通过。实际Client：`c3eb656cc0937ec89bb7e9b56a7f04c5cfbb636ef6416767e2b4ff2ef7e5db57`；Shared：`b15ebc2e7d996c8e5bd6d157ae26b44f7082491d1030f9fefafb1d4c09c98e3d`。
- 最新Godot组件r4 **126项唯一断言全部通过**，15.486秒，engine退出0、日志干净、资源后验0。全55来源同场native；另核地图3既有47个1184与24个1185。
- 覆盖每类五动作自然完成、锤逐帧随骨挂、受控HP/死亡/复活与旧life/revision拒绝、真实mesh及完整picker、替换/foreign/reparent/伪元数据/不可逆witness、缺模型或锤/坏skin或hurt/错hurt来源的fallback，以及UTF-8 BOM/CRLF合法glTF。可变4份JSON均为独立副本并恢复，其他资源只读硬链。
- 独立characterization65/49分别核31/24个真实skin bind；实际五时长（idle/run/attack/hurt/death）约为2006：1.266667/1/1.033333/1/1.266667秒；2007：1/1/1.1/1/1.833333秒，不采用manifest统一1秒替代实际Length。

## 保留的三次失败与真实选择证据

1. r1在33项后失败：夹具把骨挂移到已有同名挂点的另一Skeleton，Godot将 `$youshou` 改名；仅还原parent/transform不够。r2实际记录了自动名、Owned=false，以及只还原捕获Name后Owned=true/HP100。产品门禁未放宽。
2. r2在49项后失败于完整picker；当时诊断写在失败断言之后，几何文件为空，不能记作124通过。
3. r3仍保原ray/124断言，先落证据，实际确认目标2006 body命中距离4.340739、真实三角形91相交约4.990；另一只合法2007鸟100035676更近（3.408127），所以完整picker正确选鸟。两者label均未命中，根节点也不在相机后方。

r4保留原124断言，另加每类一项有限可见body验证：最多4个真实变形三角形×8个固定上方视角，全部55演员的来源、位置、可见性和生命不变。两个模型均在首个视角 `(0,3,-5)` 找到未遮挡body像素，2006选三角形91/原实体100035602，2007选三角形237/原实体100035665；真实body命中、完整picker和死亡不可选三个条件仍成立。没有隐藏旁人、放大hitbox或改产品picker。

## API与验收边界

公开/保护API无移除，精确新增3个Godot `MethodName`：`HasConfiguredRetained2006Body`、`HasConfiguredRetained2007Body`、`Retained2006SocketCurrent`；7个嵌入资源相同。严格全等失败及初始只预期两项的失败保留，不声称ABI全等。冷图r1漏新source logical字段由独审在emit前发现，独立r2修正；产品源码未因此修改。

126项是实际原生节点/组件与受控状态，不是整图Main、真实Host伤害/TCP、GPU视觉握持校准、任意绑定前反射攻击或完整原版战斗。原始Unity/GS/Lua没有执行。r4两份app DLL已由root可恢复回收，canonical与运行结束时的成功postflight保留；重跑须先恢复。源、资源、日志和三份失败证据保留。
