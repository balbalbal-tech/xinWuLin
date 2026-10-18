# 女10212原资源元数据同步

本批只同步现有官方女模型的版本元数据：AdventureAvatarAssets中的两个尺寸/SHA常量，以及female-characters-manifest中缓冲长度和已存在的原动作别名。模型、bin和四张纹理本身没有改字节，没有增加角色创建或移动准入。

## 当前规则

现SourceModelLoader.HasExactLoadedSource按已加载的实际来源路径/文件存在判断，已经不使用tuple中的Bytes/Hash作运行准入。旧值是陈旧元数据，不是当前必然拒载的原因。本批不恢复历史hash闸，依旧按文件名加载原资源；本批SHA/OID只用于离线来源和恢复核对。

## 已完成离线验证

固定xinWuLin beea1d03的女glTF为281449B、bin为576344B。保留的原几何buffer前292788字节精确等旧SHA902fc2…；移除追加动作对应记录并恢复原buffer长度，可重建122811B的原glTF，SHA精确等旧d97fd625…。nodes/skins/meshes/materials/images全部保持。原四纹理逐PNG chunk CRC通过，当前所有bufferView均在真实bin范围内。

当前locomotion_idle(k_stand2_w1)及locomotion_run(k_walk_w1)各123轨，全部float32时间/变换值与固定原.anim经现有convert_characters导出器逐字节一致，无未绑定路径。原Legacy=1、wrap=2保留。Run按实际末键0.6333334；Idle现导出声明duration1，原部分键末端1.2666668，两者分别记录，本批不改既有动画时序。旧idle/run与历史已追加的buffer前缀保留。

原女模型126个节点全可达且名称唯一，四skin joints全可达；$youshou/$zuoshou为真实独立原挂点。Unity10212的size2→Woman_1→skeleton_w1关系由原CreateConfig与FashionComponet闭合，不由文件名或GS Body推测。

## 不变范围

保存创建policy/hash仍只引用原female-visual-identity，不引用本客户端manifest。Gender=female、SourceSex2、创建receipt原样；Host/client现mobile1011准入门、普通技能/伤害、旧peer处理均未修改。琴笛灵枝未接入，当前覆盖仍12/15类。后续女mobile身份、Walk2、装备及战斗能力需独立接线。

本次实际检查是轻量Python原数据/元数据验证，不包含SDK、TCP、headless节点或用户视觉验收。六个官方既有模型/纹理blob单列本地prerequisite，不新增到本批payload。SOURCE_PROOF.json保存精确来源和离线结果；完整原读取receipt、重建/曲线复核脚本在本批本地恢复资料中。
