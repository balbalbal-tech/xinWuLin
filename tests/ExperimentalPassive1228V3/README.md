# Passive 1228 v3：隔离受测源快照

此目录保存一次已完成的原 Host 类型、原执行器、真实文件与冷读桥测试。它不是公开 v3 功能入口，也不是开箱可启动的独立工程。

## 布局与主分支安全边界

- 基础提交固定为 `8492e0c99c82856e42878de6df4faaafe5804d4a`。
- `overlay/` 中 48 项逐字来自本次实际编译、运行的源树，路径保持原仓库布局。包括 40 项 Host 差异、1 项 Shared 协议与 7 项 QA/项目文件。
- 这些文件没有覆盖仓库生产目录。没有修改主分支的 Host、Shared、Client 或默认启动行为。
- `SOURCE_CLOSURE.json` 列出 14 个项目的 385 个源代码/项目/Content 输入：287 个 C#、14 个项目、84 个 Content，来自基础提交的 337 项与本隔离 overlay 的 48 项。
- HostFixture、BoundaryCases 和 CodecCases 内的 DRAFT／未执行注释保留受测原字节；最终执行状态以 `EXECUTION.json` 及上述 f570 结果为准。
- 快照保留历史 v2 依赖及其原始注释。实验 v2 已知容量问题没有因本次 v3 桥测试而消失；不要将其中旧 v2 启动选项当作 v3 功能入口。
- 没有新包装器或自动合并脚本。主分支加 overlay 的静态闭包核对不等于已运行这份公开目录的新组合。

## 实际结果

2026-10-11 UTC，固定一次执行完成：

| 阶段 | 结果 | 实际时长 |
| --- | --- | ---: |
| Host 编译 | 0 警告、0 错误 | 27.62 秒 |
| Fixture 编译 | 0 警告、0 错误 | 7.88 秒 |
| 原执行器与文件/cold 桥 | 269 项通过 | 212.20 秒 |

运行阶段保留原 300 秒硬限。269 个业务 PASS 加唯一 suite terminal，对应父守卫 270 行，不能相加为 539。三个阶段均自然退出 0、无 hard-log 错误；最后释放时间为 `2026-10-11T22:19:00.835061+00:00`，ECHILD 且无剩余身份。

实际 RESULT/release SHA-256：
`f57052469937a4fe05408ce34927567418f4a32c1bd364cc0dbbf45b007fb4c8`

16 个程序集、55 个 DLL/PDB 物理配对、765 个实际编译 C#、775 个绑定 C# 完成前后身份核对。Host 和 fixture 本次重编 211 个手写来源；其余 14 个程序集精确复用。Host/fixture 自身的项目闭包为上面的 14 项目/385 输入；更大的 16/765 身份图还包含历史 Client/decoder，不能当作新 v3 Client 测试。

`ACTUAL_ASSERTIONS.json` 是实际公开形状结果的原字节；`EXECUTION.json` 给出阶段、源/产物身份、采样与范围。原 BUILD 文件在运行前生成，其 `actualHostRunCompleted=false` 保留原值，完成事实来自后续上述 RESULT。

## 本次实际证明

- 新 v3 空文件、真实原类型下的两次显式选择候选及 actor/player 修订连接，原 Store 保存和冷验证。
- 原 travel-out intent/receipt/OperationId、HP 游标、原战斗 ledger 的关联与反例。
- 原 MoveAdmission 和原 movement batch 的保存；没有把本次当成有实际 MovementCheckpoint 位移的场景。
- 第一位 owner 的 117 条封存前缀是：1 次 Select、1 次 travel-out、1 次 MoveAdmission、114 条 Clock。Clock 从 180 到 20520，全部为 HP3000 的零治疗。
- 根据真实编码候选与所有 owner 预留空间，本次由 SourceBytes 触发提前关闭：SafetyStop 的已保存 owner 帧 20520，Close 的真实 frontier 20700。普通上限 252 没有被改大；本次没有达到 252。
- definite-before-replace 失败没有发布或清路线；已失效旧 capture token 被拒，仍活动的同一 core admission 可对真实 Saved 重新验证。原 movement 的完整 pending candidate/Commit Action 被保留用于重试，没有重新发未知请求。
- Close 后原唯一 travel-return 作为第 6 条 combat receipt 进入原 ledger，实际回到 map100；固定 LatestSession 槽、cold 连接与篡改拒绝通过。
- 18Hz 轻 token 保留全部 admission、false/throw pending 与 token 到期规则。小场景实际走过 181 帧，其中 180 个无 source 帧不做 snapshot 指纹或 Saved 读取。真正 capture 仍做原真实盘/live 核验，后续使用仍比较完整指纹。
- 写尝试 epoch 只是不持久化的内存身份辅助。成功、确定失败、写中重入、溢出永久闩、替换后未知恢复闩、无 Write 的原地 HP/修订/source 变更及 guard 回调变更均有实际反例。

CloseInput 保存的前置 whole SHA、被拒 candidate SHA/大小属于历史引用。原始前置 whole 与 rejected candidate buffer 没有另行保留，因此独立事后审计不能声称重新哈希这些缺失字节；当次实际 Encode/Evaluate 和关联校验确实执行。

## 必须保留的未完成边界

最终另一个在线且尚未 Close 的 owner 源尾仍是 180，world 最高已保存帧是 20700。最终文件的 cold 一致性验证通过；直接用这份最终状态建立新的全局 Clock，会按已有齐帧启动门 fail-closed。此处没有完成所有 owner 的协调推进或完整重启 Pump 恢复，也没有自动补疗、跳过缺失 due 帧或抹去另一 owner 的状态。

本次没有证明：新 v3 受伤后正治疗、真实登录/认证/TCP、Client 指针/UI、公开 CLI、原请求触发 Close 的完整准入、全 owner coordinator，或全部 v1 游戏回归。历史 v2 存档的正治疗与编码回归单独测试，不能升级为 v3 受伤治疗证据。

## 复现依赖与限制

`DEPENDENCIES.json` 精确列出受测 SDK、构建控制、外部 maps/native 库和私有历史 v2 fixture 的身份。基础提交中原位置 `global.json` 与 `tests/NuGet.Config` 均不存在；后者虽有同字节的 `tests/CombatTestFeedbackNuGet.Config`，路径仍不同。两项作为未附的受测外部构建控制列出，不能假定 checkout 后自动具有原布局。

原项目文件保持字节不变；其默认 `ProductionRoot` 是原执行布局中的 `../tree`。任何未来新组合都必须显式指定正确的、完整组成的 ProductionRoot，重新验证项目/Content、程序集/PDB 和运行结果，才能宣称新包装器可运行。

本包不含 SDK、DLL/PDB、外部 maps/native 包或私有 v2 存档。原测试入口要求四个实参，第四项是已有历史 v2 存档；只公布它的哈希与大小，没有公布凭据或存档内容。用新的 synthetic 文件代替它不属于同一次测试复现。

前次 R5 的 300 秒 timeout、136 项局部通过与强制清理结果保持为 false。R6 是新的独立执行，新增 41 项检查，工作量不同；212.20 秒完成不能作为同工作量吞吐基准或公开游戏延迟保证。
