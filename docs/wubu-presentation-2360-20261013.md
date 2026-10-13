# 无怖刀法2360：原动作与四层Hit兼容呈现

## 原规则与范围

已有NEW单目标代理继续使用，catalog主动敌方DamageType0/range144/weaponmask8（3类刀）。服务端只补准确Unity11027身份和男1011表现能力，不改伤害、费用、冷却、学习/武器/距离/CAS/save/nonce/replay权威。派生2364及原连招未恢复。

原skill_sl_01_m1为123轨/922keys/1秒；原stage[0,500,500,0]，Channel0原zmdf，Attack effect30在500ms。原AutoCast goTime100单独保留，不凭猜测修成1000。NEW代理反馈使用默认500ms，非原服务器数值或网络命中公式。

## 原Hit来源

sfx_ks_hit|1由原GameSessionHandler.HandleUnitStrike取spellHurtSfx传HealthComponent.OnNetDamage；非零伤害分支按字面挂$hit/1，socket与特效世界旋转归一。SfxMgr经AddressableManager在该父节点下实例化。本批仅支持已验证monster10019和10025的真实$hit/1，不移用其他动物挂点或生成替代模型。

四活层使用原GeoSphere001_14（170顶点/864索引）和四套原材质/PNG；禁用根renderer与emission保持禁用。原EffectInstance非循环、根寿命1.5秒。已保存正伤害在500ms先创建Hit再执行同目标受伤/死亡/飘字；Miss不创建Hit。目标有效同life死亡可完成Hit；取消、切图、actor替换、新generation回收旧owner。

四材质真实shader GUID90273…为官方Unlit/Transparent：SrcAlpha/OneMinusSrcAlpha、CullOff、ZWriteOff，仅texture×_Color。粒子StartColor/ColorModule留作原数据，shader不消费COLOR，不能擅加渐隐/染色；材质名add及遗留Blend/Edge字段不改变真实shader。PNG和JSON运行按文件名及合理有限上限读取，hash仅开发QA。

## 明确NEW兼容边界

前三层Gsphere/flash01/flash02原ShapeModule启用Sprite(type19)，却没有Sprite引用。有限查找原客户端挂载管线及288份本地C#（252独立内容）未发现动态赋值，不能证明全仓不存在。官方恢复项目配置为2021.3.45f2c1，不等于证明历史商业运行版本。公开Shape文档未定义nullSprite的原生出生行为。

因此本批前三层采用明确NEW_NULL_SPRITE_POINT_ORIGIN兼容：不造Sprite，保留原shape字段，在发射器局部原点出生。原startSpeed全0，仅证明出生后不移动，不能证明原版在原点出生；Sprite模式保存radius1不作球/圆半径。该差异可能影响出生位置、可见性与重叠。

火花保留原Sphere半径.22、厚度1、速度2和burst10；随机、发射时刻边界、billboard/stretch及屏幕尺寸限制属于有界Godot兼容，不声称Unity随机序列、native拉伸或逐像素等价。Gsphere UV保留原4×3、Lifetime、SingleRow/row0及frame曲线，不误用保存的6fps或12帧全表。粒子按原Local空间随原socket，不把World/Local混用。

不增加原游戏范围规则，不还原未闭合的原脚本/连招，也不把原动作与原资源兼容渲染称作整招原版完整恢复。客户端和Host需同时更新。

## 最终验证

Host20、Wubu原生350、韦陀160、踏影124及三目标同步133项全部通过；最终客户端/Host构建0警告0错误。Wubu实际节点验证包括两类原$hit/1、170顶点/864索引、4PNG/材质/alpha shader、.1秒四层14粒子、size/UV参数、Local移动跟随、Saved hit/miss/致死500ms、同life死亡后的完整1.5秒Hit、旧generation/替换/离图回收及粗帧余量。

这是实际Godot节点与生产adapter检查，非逐像素、可听音量、2360真实TCP或完整UI输入验收。原挂点经矩阵重算后10019的误差为5.96e-8，探针采用生产1e-5容差，没有补偿偏移；generation用例使用合法legacy同代快照，未改变任何production gate。
