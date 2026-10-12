# 复现与证据边界

本次工具为 .NET8.0.425、Godot4.6.3 stable mono。基于正式39源码完整重编 Client 和 Shared；双向核编译输入与Portable PDB，共541非生成源、547编译项、5物理DLL/PDB对和2程序集。不能用旧客户端DLL代替。

1. 按 docs/combat-skill-source-identity-20261012/REPRODUCTION.md 生成并验证真实 Host26页/1245技能、地图及movement来源。保留其实际manifest与SHA、实际Host身份。本次历史manifest SHA为05039a2d66ee01847c21ca6b7d1f913d22ae449338b6d07b374730cf7362dcb5；新运行须绑定新原件，不伪造历史SHA。
2. 设置 JIANXIA_LUOHAN_JIAYE_HUMANOID_INPUT 为该manifest绝对路径，JIANXIA_LUOHAN_JIAYE_HUMANOID_INPUT_SHA256 为实际SHA，JIANXIA_LUOHAN_JIAYE_HUMANOID_OUTPUT 为全新输出目录。启动 Godot --headless --path <repo/client> --audio-driver Dummy res://QA/LuohanJiayeHumanoidProbe.tscn。
3. 须自然exit0、完整104条有序PASS、20组清理完成、62观察和82检查点。用 tests/CombatTestLuohanJiayeHumanoid/validate_luohan_jiaye.py 消费原result，传 --input-sha256 及 --producer。producer须由实际DLL/PE/MVID独立核得，不从报告自抄。检查点完整、自然退出和源/程序集身份另由执行父核验。
4. 在同次客户端DLL上运行已发布 WenshuHumanoidProbe.tscn（MODE=main），要求61项；再运行 CombatSourceIdentityProbe.tscn，要求30项，依各已发布复现说明。三场输入SHA及DLL SHA/MVID必须一致。本次不重跑39缺失/损坏音频9/9组；那些仍是此前独立实测。
5. tests/CombatTestLuohanJiayeHumanoid 中运行 python -m unittest -v test_luohan_jiaye_result.py，五个方法使用人工消费者反例，不增加游戏验收数。

本次预算为编译600秒、各native300秒；全源SHA/工具/资源/进程/RSS/自然退出门持续生效，阶段间30秒从完整后验结束后起算。输入/输出不含在此公开包的私有Host原页，必须自行真实生成和验证；本包没有替换为人工页的捷径。
