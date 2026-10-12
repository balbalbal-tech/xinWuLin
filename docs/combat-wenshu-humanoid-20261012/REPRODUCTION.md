# 复现说明

使用.NET8.0.425、Godot4.6.3 stable mono及官方NuGet包。保留已发布40客户端与衣片坐标修复，应用本包后完整重编Debug Client及Shared；核实际PE/PDB双向源码与Shared副本，不能借旧DLL结果。

1. 按 docs/combat-skill-source-identity-20261012/REPRODUCTION.md，运行已发布tests/CombatTestSourceIdentityHost。两个参数为仓库绝对路径和尚不存在的输出目录。先验原49项有序检查、26页/1245项、105状态/movement及真实Host身份，不手写sourceID，不公开私有页。
2. 本包NATIVE_CONTRACT锁本次历史manifest SHA05039a2d。新manifest含新的路径/时间/producer，SHA自然不同。须在独立测试目录保留新的可信输入验证记录和绑定；若调用本严格reader，可复制合同仅按已经验证的新manifest更新input.exactSha256。其余标签、模式、来源及producer门保留，不覆盖历史合同与本次结果，不把新输入冒作旧原件。
3. 设置JIANXIA_WENSHU_HUMANOID_INPUT为manifest绝对路径，JIANXIA_WENSHU_HUMANOID_INPUT_SHA256为其实际SHA，JIANXIA_WENSHU_HUMANOID_OUTPUT为尚不存在的绝对目录，JIANXIA_WENSHU_HUMANOID_MODE=main。启动Godot --headless --path <repo/client> --audio-driver Dummy res://QA/WenshuHumanoidProbe.tscn。主场要求61条有序检查、7组清理完成和43检查点。
4. 用tests/CombatTestWenshuHumanoid/runtime_variants.py的prepare函数从同次编译client复制两个全新目录，mode分别sound-missing和sound-invalid。只允许assets/audio/wscyt.ogg缺失或替换为11字节not-an-ogg加换行，其他源码/资源/DLL/PDB相同，主树不改。以各自path与MODE运行同场景，各9条和3检查点。坏Ogg本次出现一条预期解码错误，不意味着其他ERROR可忽略。
5. 同主树DLL运行既有res://QA/CombatSourceIdentityProbe.tscn，原30条/五组/13检查点仍必须通过。JIANXIA_SOURCE_IDENTITY_INPUT指同manifest，OUTPUT为另一尚不存在目录。35/36/39原白兔范围不扩充。
6. validate_result.validate消费原result bytes、模式、可信input SHA和从实际PE/程序集独立核得的producer，不能反抄报告自身producer作为权威。原stdout、精确标签、检查点与自然退出也需验。aggregate只接已验证三模式和原30摘要，要求同DLL SHA/MVID、同输入，部分失败不算通过。

在tests/CombatTestWenshuHumanoid运行python -m unittest -q test_validate_result.py可执行49个消费者反例方法；它们不增加游戏检查数。

本次编译600秒/native各300秒。守卫自进程reap后monotonic等待至少30秒，releasedUtc则写于后验之后；最后一对记录UTC差29.745353秒，不能宣称每对记录UTC均达30秒。五阶段均自然exit0/ECHILD，无SDK进程残留。私有原页/owner/request数据及绝对执行路径不随包发布。

早期准备文案曾误称坏音10字节，实际绑定、复制及测试始终为not-an-ogg加换行的11字节；本说明以真实字节为准。
