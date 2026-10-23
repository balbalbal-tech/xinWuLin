# SourceSingle 通用末帧保持策略

新增 HoldLastKeyUntilPlaybackEnd 配置策略；旧 ReleaseAtLastSourceKey 仍要求播放时长与末关键帧相等，现有 3 个 profile JSON 不变。

新策略只允许有限、正数、至多 60 秒的末关键帧/播放时长，且播放时长不得短于末关键帧。未知策略拒绝。底层采样器原本已按 min(Age, SourceKeyExtent) 采样并在 PlaybackDurationSeconds 释放，因此无需新增任何按技能 ID 的采样分支。

此策略不会缩短/跳过关键帧，不改变 1x 播放速度，不按伤害阶段时间扭曲动画，不改变演员 lease、取消或重入释放逻辑。

只改 3 个生产文件：注册模型增加策略方法、配置载入调用同一方法、实际原始动作解析器使用同一约束。依赖上一批 SourceSingle 配置读取器；不改项目资源项或原条目数据。

这提供了可用于“末关键帧之后保持姿态”的通用能力，尚未把屠魔/基础棍资源改写为 SourceSingle 格式，也未迁移它们的其他机制。

仅 Python 静态/边界模型检查；没有 C# 编译、Godot 或实机验收。由用户实机验收。
