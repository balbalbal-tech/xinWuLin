# 原版目标选中地圈

基准正式版本：edc416ee7a5519ebce82333b6b2312d67179cf01。本包添加原 sfx_ty1003 两层地圈，接当前战斗怪物的选择/换目标/取消/死亡/重生/视图退出。没有攻击包、伤害、目标自动选择或服务端规则变化。

## 原来源与展示

原 jian2Code PlayerController.ShowChoosedEffect 将唯一 sfx_ty1003 置于被选对象根部，localPosition=0、localRotation=identity；死亡/移除经 ResetTargetNew 清空。原 EffectInstance 的 loop=true，不按 prefab 根1.5秒自动结束。

两可见层是 xuanzhong_0 原72顶点/96索引 mesh 与 local-aligned billboard aureole。white_01 32×32、aureole_01 64×64 PNG保持原字节。材质引用原 Unlit/Transparent：SrcAlpha/OneMinusSrcAlpha、Cull Off、ZWrite Off、默认深度测试、白色 tint，不读取顶点 COLOR。aureole_01_add 文件名并不改变实际混合方式。第三层禁用，不增加替代美术。

源配置中的单粒子上限、原加权size曲线得到保留。Godot采用显式有界展示调度：首次0.1秒、单粒子1.2秒循环，shape没有sprite引用时保持emitter原点。此处是记录在案的展示适配，不声称Unity内部随机/发射帧与GPU逐像素等价。完整来源身份见 SOURCE_PROVENANCE.json；客户端使用现有有界读取和解析，不新增运行时文件SHA校验。

一个场景只保留一个组件、两个MeshInstance3D，切目标继续当前呼吸相位。组件逐帧复制真实目标根GlobalTransform，不重挂已初始化Actor。完整view/角色/session/map/combat epoch/entity/generation、Actor实例与parent绑定，旧TreeExiting回调不能影响新目标。目标死亡或新代次会清选中；重生后需要再次选择。

非UI区域右键取消为NEW桌面手势，复用原清选择语义；点击HUD保留目标，已Saved技能展示不因此被取消。该右键输入单hunk已编译/静审，本轮节点QA没有发送鼠标坐标来验完整正常HUD。

## 本次实际范围

2026-10-12 16:33:46 UTC，两阶段自然通过：新Client/Shared编译；原66条headless节点检查。使用实际40个原Actor和AdventureView方法，快照为显式合成，无Host/TCP。实际证明两层节点、变换/曲线、40次切换复用、死亡/重生/旧引用拒绝、取消、隐藏/恢复及退出清理。5个PE/PDB对、545手写来源与输入前后同。

没有PNG，也没有实际画面或遮挡像素验收。深度测试仅核shader/material与geometry配置；用户运行画面的可见性仍需真实截图确认。可选68像素分支及四图严格消费器保留为后续工具，本次没有执行，不能将其计作通过。既有35/36/39技能、装备几何以及待开发GS24时序不在本次回归内。
