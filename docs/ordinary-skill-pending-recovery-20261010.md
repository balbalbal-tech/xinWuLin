# 普通技能 35/36：有界等待与结果未确认恢复

## 行为与范围

本次只改变客户端普通主动技能状态读 / 施放的等待，以及其专属恢复链。没有新增技能、服务端协议、扣气、奖励或 GS39 修改；少林不能因此绕过普通技能地图门禁。

以下均为明确的 **NEW 可调整规则**，不是对原版超时机制的复刻承诺：

1. 当前 owner 的普通主动技能请求等待 10 秒后退休。收包前与 `_Process` 都检查同一个单调时钟，覆盖同帧截止时间竞态。
2. 超时表示结果未确认，先前施放可能已提交。不会自动重发 Cast，也不在客户端补扣气、退气、发奖或判定原请求成功 / 失败。
3. 清除本地选择与过期操作权限，执行一次只读恢复：World → Ordinary State → Active State。整个恢复另有一个固定 10 秒总窗，各读只发一次；周期刷新不能绕过额度。现有较早 World 读可以结束，但不是新的恢复屏障。
4. 只消费精确关联、已保存、停止移动且活着的当前权威状态。允许安全的后继位置 revision；重复 World 不更换恢复 ID、不重置起点。实际移动使旧位置回包无效，但不能重新开启总预算。
5. 恢复失败则关闭连接，提示正常登录核对。恢复链不存凭证，不自动重复施放，也不通过旅行意图自动重连。
6. 迟到原回复不能恢复旧操作权限或重放其结果。当前连接、身份、角色、地图、epoch 与 life fence 必须匹配。有效 fatal 仍优先；旧连接 tombstone 不影响新连接。死亡锁优先于重复 World 保护分支。

正常教学 State / Open / Learn 原有 pending 行为不在本次修复范围。显式关闭、移动、地图 / 身份生命周期的既有退休行为保留。

## 原业务核查

检查过 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` 中 HeroController.CastSpell、GameSession.SendSpellCast、HandleSpellCastResp 与 SpellCasting 的 foreground SN / instance 生命周期。这些已查路径没有本次 10 秒恢复链。此结论仅限已查路径，不推断原版全部请求都没有超时。

## 合成与基线

候选基于真实提交 `bfac1cadd918171d0f1b0af1efce795ee1d70ae6`，树 `333d23d29c3d696a051ebe139cd637213792f92f`。已发布的玄慈 283 与玄明三 NPC 改动保留，不含新增 293 overlay。

只有六个生产文件：五个已有文件的 15 个原 pending 文本块，加一个新恢复 partial。五个改动文件逆向撤销后逐字等于 bfac 前像。518 个现有 Client / Shared 源码、项目或场景前像已核，其中 513 个继承不变、五个为这些 pending 改动；另增一个生产文件和九个实际 QA 文件。未复制资产或产物。

主收包顺序保留 283 当前 owner fatal 优先，再检查普通技能截止时间；World 保留两个 observer，死亡、朝向、音频、技能反馈和三 NPC Ready 门禁均不回退。

## 实测结论

共 **4,615 个通过断言，39 个独立 runtime scope**，来自两个 Client producer 与三个独立 portable producer，不是单个二进制全绿：

- r2：43 阶段，41 通过，两个 held 用例在一个错误的 QA 后置条件失败。4,399 个通过断言；失败前 154 个 PASS 行不计入总数。
- r3：全新构建零警告 / 零错误，只修改一个 QA 文件的 held 检查。两个 held 顺序各 108 通过。3,299 个输入中 3,298 个逐字一致，生产与资源零差异。
- 实际 r3 诊断显示原 Commit owner 与 held slot 已退役、完成状态已消费、成功一次；完整 `_Process` 同帧已建立新的当前 owner 只读 2450 State。测试验证其不同请求 ID，实际消费后再检查无 pending。保留 r2 原失败，不补造当时未输出的内部值。
- 14 个新交互用例 1,263；既有技能 / 283 回归 2,737；朝向 142；portable 391；九段资源缺失 / 恢复矩阵 82。

新 14 用例实际走完整 `_Process`、正常 Native Apply、真实 TCP framing 和 Story / Growth / Combat / Events / 283 启动读，未写 fresh 标记或 max polling 绕过启动链。旧 500 / 658 组保留其较窄的合成夹具范围。

两次 Client / Shared 均核过 PE ↔ portable PDB 关联及 413 个手写源文档；portable 各自独立构建绑定。所有受控进程已终态。3 GiB owned-RSS 采样和 1 GiB 磁盘下限保持，r2 / r3 峰值分别约 2,774.11 / 2,166.66 MiB，不作为性能改善结论。

## 未验证边界

Linux headless；合成服务端权威，不是真实 Host 交易、鼠标 UI 整链、可见画面、实际听感或 Windows 运行。单调时钟由 QA 控制，未真实等待每个 10 秒超时。旧 ID 由重连后的新 peer 注入，未复现物理旧 reader 竞态。Path fatal 是已设置物理 latch 的回归，不是完整 Path 网络故障建立流程。r3 未重跑 r2 的其余用例。

精确源码、输入 hash、每阶段计数 / producer / 日志 hash 与原失败记录见 [验证证据](ordinary-skill-pending-recovery-validation-20261010/validation.json)。复现步骤见 [README](ordinary-skill-pending-recovery-validation-20261010/README.md)。
