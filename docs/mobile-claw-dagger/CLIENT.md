# 黑铁爪 / 新手匕首客户端原外观

仅男 1011。1013 → model4218/wea_claw_3、1015 → model4542/wea_sword_23，原 mobile handType 均为 3，沿已验双刀加载器各自独立实例挂到 $youshou/$zuoshou。原 PlayerController 与 FashionComponet 的 PartInfo 分别 Instantiate，挂载根归零/单位缩放。匕首模型表 defaultScale=0 不参与该手部加载路径；不会据此把合法武器缩没。保留 glTF 原子节点变换。Actor 加载/清退代码本批零改。

## 动作

- 爪：11200 z_stand2_m1（123 轨/2.6666667 秒）；11202 z_move_m1（复用已有 123 轨/.9333334 秒）；11203 z_walk_m1（126 轨/.6333334 秒）。
- 匕首：11500 renxia_stand2_m1（129 轨/1.8666668 秒）；11502 z_move_m1；11503 renxia_walk_m1（123 轨/.7666667 秒）。
- 新四原片共 501 轨；全量 key/value/inSlope/outSlope 保留，沿既有 30 Hz Hermite/坐标转换与 legacy wrap2 循环。循环尾取真实 key extent，不用序列化 StopTime=1 裁切。raw anim 各固定 Git blob/SHA，deterministic gzip 65932 字节、解压 311332 字节，未放大运行读取上限。
- 静态核对 501 轨 basename 均唯一绑定原男 glTF 可达节点（121/121 节点可达），不是节点实跑或视觉验收。

## 范围与检查

实际 slot10 仍为真实武器，Basic 空手准入和库存权威均不改；目录/GS 实例由同批服务端另负责。GS 新手匕首耐久 50 与 mobile 表 70 的差异不影响此原外观绑定，客户端不推断装备属性。琴/笛/灵枝的男动作空行不在本批。

LOCAL_PREREQUISITES 独立列 13 件官方已有运行资源（男 actor6、新模型各3、现 z_move bundle1），它们因云恢复需要物化，不是新增 Git payload。图标两 atlas 由目录作者合入总闭包。

实测完成（2026-10-18）：原资源 OID/SHA、PNG 完整解码、501轨静态绑定与导出 --check 通过。同批 Host/Networking 首编 0 warning / 0 error，真实 TCP 47 项自然 exit0。Godot 首编 exit0 但 QA:47 有 CS8620 空性警告，保留原日志；只改 QA 为先显式拒绝空挂点再做非空 Node 集合比较，生产零修改。第二 Godot 编译 0 warning / 0 error（1:25.83），实际节点 ClawDaggerEquipmentProbe 首轮 35 项自然 exit0。

35 项只覆盖两个独立手实例、原挂点/身份根、相互换装及 hand0 清退、两类六行真实曲线与循环、重复快照保持实例/phase、当前动画 owner、卸下/退役。模型和导出动画均由实际 Godot 节点加载；未做 GUI 或用户视觉验收。服务端库存/TCP47与客户端节点35是分别运行的检查，不把 node probe 称为联机换装视觉验收。
