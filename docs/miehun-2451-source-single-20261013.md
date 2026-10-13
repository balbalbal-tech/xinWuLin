# 灭魂印2451：数据条目复用验证

## 原身份与已恢复部分

GS2451→client12076→level12094→cast12076→Attack1988。GS武器mask2048/type11，原客户端spellLimitWeapons4096是不同表的掩码。保留既有NEW单目标代理、学习/装备/伤害/CAS/save/replay规则；Host仅补12076与男1011原表现元数据。

男1011原skill_mj_3003_m1为126轨/1103keys，42路径含原Unicode节点。默认stage[0,400,600,0]，原Attack反馈为Cast400ms；nominal1000ms、原AutoCast go1000ms、keyextent1秒、serializedStop1秒分别留作来源字段。NEW默认表时钟、原曲线1倍速，未恢复原服务器phase/castSpeed。

原Channel为空；正Saved Damage+Hurt在400ms播放原catalog dgz一次，Miss不播。原dgz7195字节、Ogg容器granule10304/22050Hz，约467.301587ms，正常容器时长对应声尾约867.301587ms早于动作尾；FFmpeg实际输出10176个float样本，数量差原因未作额外已证结论，运行寿命以Godot解码长度为准。声音仍独立使用自然Finished/实际墙钟长度+.5秒超时，粗帧不得截刚启动音。

原Hit sfx_mj_skr3003_01sf|0有6个启用renderer，其中5个mesh层的真实mesh缺失，另1个为billboard，保持Unresolved，无占位、替代或ks_hit。女性动作、原范围/脚本/状态未恢复。

## 数据范围

仅给有限registry增加第二条描述、原曲线JSON与dgz资源；通用SourceSingle player、adapter和SourceData解析/采样算法不改，也不迁移旧技能。Host/UI按准确身份更新；2336原探针只更新registry项数检查，原2336行为用同一测试回归。第二条目仍走统一Saved反馈、life/owner、取消/互替与音尾路径。

运行按固定资源路径、有界格式/语义/骨架检查读取，hash/精确bytes仅QA。原文件可按用户要求替换，不以内容哈希阻断播放。

## 验证边界

最终结果冻结时补充；headless/Dummy验证真实节点与音频生命周期，不等同像素/可听音量、真实2451 TCP或完整UI验收。

## 最终验证

原资产离线675项、真实Host decorator/codec/武器门30项、灭魂native189项、穷途2336回归229项全部通过，最终客户端及Host编译0 warning/0 error。126轨真实Hermite采样、400ms前后Saved反馈、非零Damage音/无声Miss、致死与反击致死、2336↔2451复用同player互替和完整音尾均验证。

首轮探针在音频Playing变false时立即检查Finished计数，存在回调尚未派发的竞态；仅探针改为等待明确Finished计数递增且音停，再验证动作仍活，最终通过。通用runtime算法无改动。音频格式/null/超限和timeout使用QA反射，未注入磁盘缺声I/O。最终两个native日志无warning/error；不据此声称像素或可听音量验收。

data-only-proof.json记录6个通用算法文件与2336冻结版本逐字节一致，且不在本批payload。原675项来源证明同时核registry除新增Miehun描述与Entries外旧代码未改。
