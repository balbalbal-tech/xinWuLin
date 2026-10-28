# 普通世界 25 → 134：原资源加载失败后的显式恢复

## 实际范围

2026-10-27，当前 `5766c7f` 组合的真实普通世界 Main / GameConnection，通过只读透明帧记录代理连接真实 Host。客户端为 `28bdde16…`，Shared 为 `94cd1be5…`；Host 当前完整重编 `e28db948…`，依赖新的 Generic `c88cda1e…` / Store `dc9d3316…`，实际 ALC 验证118程序集、565引用。未启用实验野外AI或玩家HP。

这是 Linux Godot headless 的原始地图资源、场景、相机、输入和网络组合测试；不是 Windows/GPU像素验收。代理逐方向保持原帧字节与顺序，但有额外观测开销，不声称直连TCP延迟等价。

## 71项实际检查

- 泉州25：真实地形6965批/5475源Sprite、68来源实体（65 NPC展示）、3页完整roster ACK、合法0目标健康快照、唯一当前相机。
- 实际 M 键与鼠标选择武林盟134只显示详情，未发Travel。实际点击“四海传送使”，滚轮将目标按钮滚入完整裁剪区域，再用鼠标选择。
- 对134独占的855字节PNG **私有副本** 修改一个IDAT字节，保留签名、尺寸和长度。真实MapLoader解码失败；不是直接调用Fail。旧世界71个原生节点ID全部释放，旧Actor/相机/地图选择器不残留。
- 1280×720下真实错误正文和重连按钮可见，原生悬停tooltip完整显示实际错误。恢复私有PNG原字节后，通过真实鼠标点击重新连接，未自动重试。
- 武林盟134：329来源实体，328 NPC/怪物展示，5912地形批/4506源Sprite；新epoch4、14页完整roster ACK，再收到10页/292行完整权威健康快照，只有一个当前相机。
- 通过实际传送使返回25，新epoch5、3页ACK、完整0目标快照；所有旧134 Actor/相机/选择器原生节点释放。
- 全程恰好2次Join、2次显式Travel；原始资源只读，故障PNG私有副本与源文件最终均为855字节、相同SHA256，私有副本不是硬链。

总用时25.793秒，Host和Godot均退出0；私有磁盘峰值20,619,264字节，合计RSS观测峰值2,799,636,480字节，均在固定预算内。1420个stage输入与1408份原资产最终重核未变。

## 失败历史与严格错误分类

首次全图运行在目标按钮尚未滚入裁剪区时失败：300次四分之一滚轮事件只移动1106像素，目标仍在屏幕下方；没有发Travel或尝试目的地图解码，已修改的私有PNG在finally恢复。它不是已证产品滚动缺陷。第二版改用真实完整滚轮事件、记录scroll max/page/value/hover与停滞检测，115步到达按钮完整区域，未直接赋ScrollVertical。

最终Godot业务夹具为 **71项唯一检查全部通过**。外层原始 `runner-result.json` 仍保留 `FAILED_PRESERVED / unexpected_native_error`：旧分类器只看ERROR首行，漏掉上下文中的PNG来源。

独立派生审计仅接受本次注入窗口内的精确三条链：`png_to_image:118` 的 `ERR_FILE_CORRUPT` → `load_mem_png:60` 的空图像 → `image.cpp:4542` 的 `ERR_PARSE_ERROR`；每条都必须带真实 `Image.LoadPngFromBuffer → MapLoader.LoadMapOwnedCore → Main.Mount/AcceptRoster` 堆栈。额外错误、错误来源、缺失PNG堆栈、错误签名/阶段均拒绝，5个负例通过。修复后的错误和警告为0。原始FAIL记录与日志没有改写，不泛化允许其他ERROR。

证据：`world-travel-25134-preparation-r3-20261027/run-once`；严格派生回执及可重跑只读审计：`world-travel-25134-actual-r3-independent-review-20261027`。

本次没有新增产品补丁：先前发布的响应式错误头部已使实际资源错误后的手动重连可操作。本次只证实上述有界故障恢复路径，不声称所有地图、所有资源故障或任意长度诊断均已验收。
