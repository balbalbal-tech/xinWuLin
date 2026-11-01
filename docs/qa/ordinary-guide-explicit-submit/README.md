# 1206 原显式提交：独立实际补证

零产品源码变更。本包补充已发布 Guide 导航后的原任务收尾证据，不回写前一发布“Ready 1、尚无 650 奖励”的历史结论。

## 两个独立窗口

- G8：完整成功 186 的独立分支，Main 43 项/33.868 秒 FAIL；等待来源 NPC 菜单超时，完整 observer 中没有 Guide1206 63061/63062。Store 至 190 仅 Resume 与位置写，仍 Ready 1、XP 270，无提交奖励。原窗没有实际按下时的投影/拾取证据，不认定唯一失败原因。
- G8B：仍从原成功完整 186 开始，**不继承失败 190**。Main 69 项/28.944 秒、联合门 35 项及 Host 退出 0 通过。先由原 Ready 日志显式导航到地图 1 的真实 verifier 13548 停靠，再独立真实 NPC 点击、Inspect 和一次原 Submit 按钮；零对白页、零 ACK。来源奖励 650，最终总 XP 920、等级 1、已花费 0，三个任务 Completed 且奖励回执已核验。独立 Store 186→190 为两次 Resume、位置提交与唯一 Submit650；6 个标记为 188×2、189×2、190×2。原 Visit、三条 Kill 死亡记账与既有两张回执保持，本窗无 Respawn。两分支都编号 190，但历史和根哈希不同。

QA 仅等待原显示追平/移动队列空，在实际按下前按同一已选来源 seed 重新投影，并以原 picker 验证 exact 13548、无 portal/GUI 遮挡；失败即停止，不改相机、射线、产品，不换 seed 或自动重复点击。原 G8 FAIL 保留。旧标签和 Inspect 捕根错误门稿是运行前撤回草稿，不冒称实际失败或运行覆盖。

导航本身不提交任务，也不授予提交权限。这里的 Submit 来自后续独立用户输入和原 NPC capability/Host 校验。Inspect 使用原捕根哨兵 `(-1, "")`，Execute 绑定实际返回的 capability 根，成功提交根版本加 1。公开 token 是否存在不等于私有 token 相等证明。

实际二进制沿前一功能组合：Client `25bec442…` / Shared `42f03179…`，固定 Host `f05b2e33…` / Shared `5f757851…`；原 Shared 严格 Compare FAIL 和固定依赖构建缓存后置 FAIL 的限定解释仍适用，不称 DLL 同字节。原导航 60 秒、接近 45 秒、Main 85 秒预算未变。

本窗是正常 Resume/Move 与显式奖励提交的合法写操作，不是零根写；没有 Travel、Attack、Revive、装备操作或自动升级。完整 Store 分支、精确 source/binary、输入和结果 SHA 以 evidence 为准。

不发布私有角色、存档、nonce/token、原始 Main probe 或归档元数据。不证明 GPU 像素、Windows、全部职业或全部任务。此补证不新增玩法范围，也不把手动提交描述为自动任务完成。
