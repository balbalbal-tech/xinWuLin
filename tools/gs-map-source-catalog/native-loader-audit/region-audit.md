# Region_S 固定 NPC 原 consumer 补证

本附录只增加证据，不改主 AUDIT.md / audit.json。使用同一经完整静态复原核验的原 GS 派生 ELF（SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf）；只反汇编三个有限范围并独立解码现有原包成员，未运行原程序。

## 结论

- 主审计抽出的 Region_S.dat **section2（零起始第三节）固定记录格式与原 consumer 一致**：12 字节节头，首个 uint32 为记录数，每条固定头 80 字节，后接 offset78 指定的脚本字节。
- 独立核对所有 48 条的原文件 SHA256、字段、record SHA256、记录偏移及节终点，全部 PASS：GS100 为 36 个非空 region 中 38 条，GS105 为 9 个非空 region 中 10 条。这里是记录/创建尝试数，不保证全部成功创建或在线存活。
- **x/512、y/1024 已有原消费代码证明**，不是根据客户端或文件名猜测。48 条正坐标均与各自原包路径中的 regionX/regionY 完全相符。
- raw72/raw74/raw76 的业务含义仍 UNKNOWN。创建 wrapper 不读取这六个字节，不能因其值为 0/3/1 等就命名为等级、方向、阵营。

## 1. Region 路径和第三节的原生选择

函数 0x6cdf44 的相关 rodata：
- 0x13ce147：`\%sv_%03d`
- 0x13ce151：`Region_S.dat`
- 0x13ce15e：`%s\%03d_%s`

0x6cdff1 通过原文件接口打开组合路径。0x6ce087 读取 4 字节 sectionCount；目录项为 offset/size 两个 uint32。数据区基址在 0x6ce109..0x6ce118 计算为 4 + sectionCount × 8。

从目录缓冲区起点 rbp-0x60 看，第三项 offset 在 rbp-0x50，size 在 rbp-0x4c。0x6ce1d1..0x6ce1e3 跳到 dataBase + section2.offset；0x6ce1e5 取 size，0x6ce20d 调 0x6ce4aa。这直接闭合“固定 NPC 来自 section2”，不是仅以记录长相判定。

本次 45 个含固定记录的原文件 sectionCount 均为 6；其 section2 头为 [1或2, 0, 0]，见 region-record-verification.json。

## 2. 80 字节记录的消费

0x6ce4aa 检查 section size>11，0x6ce510 读取 12 字节节头。0x6ce650 以节头首个 int32 控制循环；0x6ce539 指定 0x50 字节，0x6ce544 读取每条固定头。

字段与原消费对应：

|记录偏移|内容|原代码证据|
|---|---|---|
|0x00 / 0|模板 key，32 字节|原创建 0x4ca8b3 对首地址做名称哈希|
|0x20 / 32|显示名，32 字节|0x4ca955..0x4ca969 复制到 NPC 显示名|
|0x40 / 64|int32 x|0x4ca899 读取并传入创建坐标|
|0x44 / 68|int32 y|0x4ca891 读取并传入创建坐标|
|0x48 / 72|raw72|本审计按 uint16 保留原值；语义/内部拆分 UNKNOWN|
|0x4a / 74|raw74|同上|
|0x4c / 76|raw76|同上|
|0x4e / 78|uint16 scriptLength|0x6ce546 读取，0x6ce560 作为读取长度|
|0x50 / 80 起|scriptLength 个脚本字节|0x6ce582 读取，随后追加零终止|

脚本长度≤127 时读取并经 0x6ce5b0 验证，失败则清空。注意：此固定 loader 的 >127 分支只清空脚本，未像动态 loader 那样跳过超长数据；不要将宽松通用解析器自动认为完全等价。本次 GS100 的 scriptLength 为 33..41，GS105 为45，均不进入该分支。原脚本字节可能已含结尾 NUL；展示字符串取首个 NUL 之前，记录长度/hash仍计入原字节。

0x6ce5fc 调名称替换（0x4ce256），0x6ce626 调与动态刷怪共用的创建函数 0x4ca85e，传入 anchorIndex=-1。成功后 0x6ce647 调 0x5a9398，参数包含 mask 0x80000000 与值1；该标志业务名不推测。

每条记录最多在这里发起一次创建，没有固定记录数量补足的成功保证。当前原表关联得到 GS100 的 38 条 Npc类型原值均为6，GS105 的10条原值均为3；枚举业务名不由本段反汇编推断，不把这些固定记录统一称作怪物。

## 3. 原坐标转换闭合

完整调用顺序：

Region section2 记录 → 0x6ce626 → 0x4ca85e → 0x4cb242 → 0x4cb2a5 调 0x6d9ade → 0x4ca9f6 分配初始化。

0x6d9ade 的坐标分区：
- 0x6d9afc..0x6d9b0d：regionX = truncTowardZero(x/512)。负数先加511，再算术右移9位。
- 0x6d9b10..0x6d9b21：regionY = truncTowardZero(y/1024)。负数先加1023，再算术右移10位。
- 因为是向零截断，负坐标不能直接使用 Python `//` 的向下取整。本次48条均为非负，二者结果相同。
- 0x6d9b9f..0x6d9bb8 组合 uint16(regionX) | (regionY<<16)，再查已加载 region。
- 后续从 x/y 分别减去 region+0x168/+0x16c 原点；0x6d9c3d..0x6d9c67 将局部坐标除32得到格子坐标，剩余量左移10位。本结论不把这些单位擅自称作屏幕像素或米。

## 复核文件及限制

region-audit.json 保存字段/地址链、所有原包来源和23组主证据以外的三个新反汇编范围及机器码 SHA256。

region-record-verification.json 为独立记录复核结果；verify_region_records.py 是可重跑的有限数据验证脚本。region-loader.asm / region-coordinate.asm 保留原指令字节和地址。

原主文件 hash 保持不变：audit.json=96c5fad94ef316c9a3c65f9ef966caa14b50316957e8bf924370d5921e488d76；AUDIT.md=e3aa11b7c17658ce6753e739412106ed129f64e27a8d960749118b41bea526ed。

UNKNOWN：raw72..77 业务语义；实际分配/脚本装载成功率与在线数量；脚本后续行为；0x80000000 标志名。未运行服务器验证这些事项。
