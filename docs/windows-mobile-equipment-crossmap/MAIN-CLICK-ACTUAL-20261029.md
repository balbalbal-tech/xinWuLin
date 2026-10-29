# 2026-10-29：真实 Main 左键接近攻击验收增量

此前文档里的“Main 未验证”保留作为当时历史。现在新增一项真实通过证据，而非覆盖旧失败或扩大结果范围。

- 真实 BusinessMain→ConfiguredMain、headless SubViewport InputEvent、真实 Host/TCP、原 14 项输入检查与 36 项 wire 断言全部通过；总 50.067 秒。
- 地图1源 spawn13186/entity100013186/prototype1087，源位置/出生位置未修改。实际使用原标签框内可见点 `(639.08527,28.708904)`，原 picker 精确命中，NPC/Portal 优先路径均未命中。
- 点击前服务器权威距离 `2.00000024049m`；点击后新 Move 序号176，接近到 `1.19999982614m` 才发 Attack 序号188；同生命 generation1 的 HP100→75、targetRevision1→2；ESC 后无第二击。
- 12页 roster 全部真实 ACK 先于攻击；10次 Move 含9段真实地面预接近+1段目标点击接近；仅1次 Attack。没有 Travel，没有手动注入伤害/位置。
- Host/engine/proxy/audit 全部退出0，子进程组和两锁全部释放。20981份原资源及独立私有副本前后 SHA/大小一致，私有文件不同 inode、无软链。

**产品绑定**：Host `afdafc89627dbf1fc6e643ab2014127439cc035fe5ff30d75bec7cd954a5661a`；Client `631aa12a618793ba583375f4552d575347a4db89985ed55d521d2efa8081b6b2`；客户端Shared `8949b4909e916ef8b93dae66e3dffd8c3123eb2c6e51ed0880b0a0f23e33de93`。不是随后新的 Bag 客户端/Main 验收。

测试环境修正而非削弱产品：原 assets 软链触发 AssetFile 的安全拒绝，使角色降级为空模型；改独立资源复制后原健康门禁自然通过。原 probe 使用投影前猜测目标等停步、只选屏幕外标签中心，分别改为观察真实已发 Move 端点和可见源图形/标签候选。没有删除血量、模型、范围或资源校验。

限制：这是 Linux headless 真实输入路由和网络链验证，不是 Windows 桌面鼠标、GPU 像素截图、所有地图/NPC任务、怪物AI、背包或技能的全量验收。`tests/ConfiguredWorldMainClickQa` 保存小型原 probe/observer；完整资源、产物、token 和旧失败工作目录不入库。
