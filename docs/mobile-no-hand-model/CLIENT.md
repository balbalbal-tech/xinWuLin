# 原 hand0/model0 装备客户端外观

范围只含男1011的飞鱼手（Unity1005、GS0/0/3、第三类1）和柳叶刀暗器（Unity1007、GS0/1/42、第三类2）。原表两者 handType0、itemModeId0：装备身份仍存在，左右手没有模型是原配置的有效结果。

## 源与接线

固定 jian2Code `28a9d045635b830e32b03ef55364de13c1c4f6d8`：PlayerController918–933双loadID默认0，仅hand1/2/3赋值，随后均提交NeedMerge/Lweapon；FashionComponet368–375分别绑定`$youshou`、`$zuoshou`，PartInfo109–122在waitId0销毁旧实例。AnimationComponent353–359读取实际装备第三类，398按body×10000＋class×100＋state取动作，与模型存在与否无关。

原worlddb SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7` 中，男体型10100/2/3、10200/2/3均为`k_stand2_m1`、`z_move_m1`、`k_walk_m1`。站立/跑步复用当前原glTF已嵌入的locomotion别名；行走复用已有z_move原曲线。未添加新曲线或模型占位。

两个精确已登记的绑定通过非null外观投影保留装备identity与第三类；清退双手后成功保持零attachment，不调用空路径加载。未知item仍不映射；未经登记的外观记录仍拒绝。说明显示“原配置无手持模型，仍占武器槽”。

## 权威与测试边界

此客户端部分不改目录、领取、持久库存、装备包或BasicAttack准入。真实storage0/slot10的装备仍由MobileEquipmentState与服务器CurrentWeapon判定；无手持模型不表示空手。两个物品进入有限目录及真实领取链由配套装备候选负责。

实际首轮已完成：Host/Networking 编译0警告0错误；有限真实TCP 47项自然exit0，含两类真实slot10装备与既有Basic准入所依的权威占用事实；Godot C#编译0警告0错误（1:25.94）；NoHandModelEquipmentProbe真实节点24项自然exit0。节点覆盖双刀→1005→1007→卸下、双手清退、非空装备identity、原六动作行、重复快照不重启、当前动画lease与actor退役。客户端8叶运行期零修。

编前发现的z_move运行gzip云端缺件已按其官方既有blob精确恢复，原anim与运行bundle分别核身份；并非本批新建曲线。k_*两别名的glTF/bin实际闭包已复核。TCP/节点/编译分别记录，不称用户GUI视觉验收，也不称节点探针验证了攻击提交或伤害。源选表/源字节SHA由组合SOURCE_PINS记录。
