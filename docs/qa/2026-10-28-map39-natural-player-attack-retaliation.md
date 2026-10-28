# 地图39：真实客户端输入、伤害与自然反击验收

日期：2026-10-28。实际生产源码对应 `08f17b245ff72f5128dbb6cd34c15f6aee5a1ba1`；测试固定使用下列程序集；不自动覆盖后续源码变更。没有修改生产代码。

## 实际组合

- Client `3f5cdbfb4b81674200c6a5c1167a110f49704d583703ca83f2ba8e405754d799`（1223源、167引用、7资源）。
- Shared `b15ebc2e7d996c8e5bd6d157ae26b44f7082491d1030f9fefafb1d4c09c98e3d`。
- Host `d6a7a8b306267335b63dc68f16b26c2eb757d74f5b61564df51c8f301103c07e`（118运行程序集、566引用边）。

全新当前存档，真实 Main / GameConnection / Host、地图39原生地形与完整254怪健康表。测试只选择源实体 **100027154**（原型1183、模型4058、原无赖 native/nonfallback）；没有移动其源坐标或注入 HP、pose、cue、ACK。

## 结果

**24个唯一客户端断言 + 6个唯一外围断言 PASS，22.246秒。**

1. 正常 viewport 地面点击，经真实导航与 portal/NPC/monster/GUI picker 排除，发一次 Move，真实到达当前战斗范围1.5m以内。
2. 实际当前蒙皮命中的怪物指针点击，恰好一次 Attack。Host 返回 Committed，健康100→75；同一根 journal 恰好一条 Damage25。
3. 实际服务器产生反击 cue；原生动画自然播放，`AnimationFinished("attack")` 在运行后9.416秒被观察到，没有手动 Play/Advance/完成回调。
4. 第二次正常地面 Move 回导游范围；实际服务器 pose 出现 `Moving=true`，源点X=64.1999969之外观察到X=66.3152026。13个当前pose样本中 render-root 与权威pose误差最大0；源身份/坐标未变。单纯新的idle frame不算移动。
5. 在实际可见 viewport 内点击导游，真实打开世界地图并按 Escape 关闭；没有 Travel 或 NPC Open 包。观察器对两方向内容逐字透明，无延时窗或数据改写。

5个新根提交的哈希链闭合；没有任务奖励、升级或物品变动。Host/engine退出0，无原生日志错误或监控异常。6153个独立输入/资源/产物pins复核；4个应用DLL为独立副本，1749个只读原资产为硬链。295次RSS采样、最大采样间隔140.6ms；进程峰值Host1.76GB、engine1.40GB，均低于各2GiB预算；合计3.09GB低于4GiB，私有磁盘26.90MB低于64MiB。

## 保留的夹具失败

- r1：真实攻击已提交，但健康目标revision更新使assembler退休旧pose；采样器直接解引用暂缺的pose，11项后失败。r2将该窗口单独记为“当前pose暂缺”，不沿用旧pose。
- r2：24+6业务断言完成，但RSS观察器时间变量与journal字典同名，最终仍记整体FAIL；没有把它改写为通过。
- r3：仅改观察器时间变量名；探针与r2字节相同，新的独立运行整体通过。

本次是一个真实源怪的自然反击闭环，不是254怪逐一自然AI或31图全玩法验收；未启用玩家受伤/跨图生命转移，也未注入旧cue重放。范围/伤害/反击为明确NEW规则，不宣称原版GS逻辑恢复。使用headless真实viewport输入，不代表Windows系统键鼠、GPU画面或用户设备FPS验收。

原始证据代号：`field-map39-natural-main-preparation-r3-20261028`；独审：`field-map39-natural-main-review-r3-20261028`。大日志、资源和存档不进入仓库。
