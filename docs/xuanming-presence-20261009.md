# 玄明原始模型呈现：来源与验证

本候选以已发布 `9ac616e0a2b37b460eff3d8774ed387db5bd15c6`（tree `7cc4539d5187e7ff0b464d8c6cfb7532202d9201`）为唯一前像。2026-10-09 只读核验远端；尚未提交或上传此候选。

## 功能边界

4 个生产文件保持已测试、已复审的原字节：少林 World 追加玄明；客户端严校验原身份、模型、位置、朝向及两项 false 能力；模型加载闭包增加 `npc_10052`；World 上限容纳三个 NPC。原 GS 来源与 NEW inverse profile 分开记载。玄明 `CanContact=false`、`InteractionImplemented=false`，没有交互入口、293 任务或奖励能力。

原 Ready 逻辑未改，实际 World 中三个 NPC 的原生模型都成立后才 Ready。原模型/纹理未修改；main530 的4份反馈生产代码、audio3ef 的6份生产代码及283控制器/提交屏障保留。默认OFF的上游功能开关没有启用，源码候选不等于部署。

## 最终组合的真实执行范围

- 完整 client 与3个 portable 项目构建通过，0警告/错误；portable travel118、283239、玄明34。
- Headless native 独立进程：283controller565、技能反馈141、NPC朝向142、音频组件40、NPC交互音频84。音频为真实解码/播放器和受控TCP检查，不声称音响可听见。
- 玄明9个全新native进程82检查：baseline，以及 gltf/bin/png/manifest 各自缺失与全新进程恢复。Synthetic World、真实原模型，非实际Host GUI。
- 完整受影响Host：travel883、注册283 TCP799、travel/283兼容721。兼容事务在真实Host gate内执行，不把全部检查称为2450–2454注册TCP。
- client04输入918项；Host02补原数据后976项；529个client/shared输入逐字节不变。全部运行终止，准备本候选未运行SDK。

所有运行维持 owned-session 采样3GiB停止线及1GiB磁盘下限，不声称cgroup硬限额。Portable/Host回归managed heap256MiB；headless Godot1.5GiB；构建128MiB、csc2GiB。最终owned峰值：client04 2,473,799,680B，Host02 353,140,736B。旧真实GUI分别为Host1GiB/Godot1.5GiB，不与CLI256MiB混用。

## GUI与失败边界

本次最终组合没有重跑rendered GUI。旧分段真实GUI只关联未变的玄明生产字节、原模型资源和Ready：三NPC呈现；净圆返程；玄慈在真实282前史下由原283接受门槛拒绝；玄明无交互。正向283菜单属上游283独立证据，不能把这一段写成原两个NPC都正向菜单成功。

旧连续第三地图加载超过3GiB整轮仍失败；独立冷进少林→净圆返程31项通过，不能拼成连续往返通过。玄明近景与玩家重叠，提示挡胸，只证明场景呈现，不证明清楚完整外观。用户地图PNG未入包，与缺失原图的像素等同性未证。

准备失败/中间运行均列入 `xuanming-presence-validation-20261009/failure-ledger.json`。缺运行配置、缺技能原数据、缺Host原数据及此前容量OOM没有删除。QA容量修正只在完整边界断言后释放大clone；256MiB、边界数据和全部原Check保留。

## 精确来源与复现边界

该目录的source-provenance是976项路径/长度/哈希清单，没有源码大闭包。625份实际PDB源码均对应9ac原blob或本候选19份生产/QA后像。7份历史stage-only源码明确排除：4份旧283失败证据和3份earned280-only导出扩展；它们均未参与最终client04/Host02的50组PDB或执行命令。因此不声称整个976 staging tree与发布checkout一致。上游原fixture生成器保持9ac版。

私有前史是已赚得并校验的外部输入，未入包；重新生成随机前史需要独立校验。最终日志的本地运行根/私有导出目录仅作标注替换，原始和处理后SHA均列于evidence-index。无私存档、凭据、PNG、原资源、DLL/PDB、内部审查正文、缓存或大型原源码拷贝。

见 `xuanming-presence-validation-20261009/reproduction.md`、`result.json`、`test-source-bindings.json`、`resource-and-preservation.json` 和 `binary-provenance.json`。候选需独立release复审与获授权publisher逐项验证后才可发布。
