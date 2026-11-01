# 1009 原模型外观：最小真实闭环

基于7f346cbd首片，只增加Client已确认装备状态的原模型显示，不改Host/Store、伤害/属性或locomotion权限。完整B已装备终态正常Selector，未开NPC/装备页即后台Read一次并挂接；真实Move保持同一附件和当前右手骨跟随、不周期读；明确Unequip后移除，同件owned1保持；独立重连只读一次确认槽空无旧附件。

实际生产专用pin导入器的58顶点/46三角形、ShaderMaterial参数、原PNG解码RGBA、骨挂接均由实际Main GET观察验证。另19项标准Godot导入仅隔离资源能力，不能替代生产证据；GPU/屏幕像素/完整动画验收仍HOLD。

完整Client编译111.27秒0警告错误。重编Shared与旧HostShared不同SHA；原same-bytes后置FAIL保留。262同源文件、87项目配置及除MVID外metadata/21312方法/16初始化FieldRVA/嵌入资源等价，再以新Client→旧Host真实协议闭环验证，绝不称DLL字节相同。

本包无rawsave、角色名/私身份、token/nonce/capability。未重领、未重复未知事务，未扩大31地图或XP测试。
