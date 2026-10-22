# 第262批候选说明

本批是尚未发布的源码候选，基于第261批 main：0790b4f4a88c6d994d50a6cbc62e802d8f4ba096。新增验收测试位于 tests/Configuration262；不承诺旧存档或旧客户端兼容。

- 技能成本配置：本批为源配置生成代码并编译后的成本域；不是九项技能成本的运行时启动配置。
- NEW 装备来源 V3：同一生产 DLL 可选受信任的完整来源表衍生配置；实际 TCP 装备与攻击验证来源、行、定义和授权边界。A/B 原始物理单元格 40;80 与 200;400 对应实测伤害 62 与 347。
- 配置药品 V3 与装备 owner5 共存，药品 owner3；统一实例 ID 的已消费 ID 不复用，配额耗尽不重复发物。
- TaskFlow2/experience2 在支持的独立档位验证真实任务来源和明确标记的 +37 EXP 合成内存目录。
- 普通 NPC 生命周期配置验证 540/180 严格原生帧边界、冷创建 HP、同帧伤害和原始 idle 回血链；未放宽断言容差。
- 正常 Program 与 Godot Business 场景支持配置战斗入口。默认关闭，需要 root-endurance、客户端前置能力以及服务端 admission；客户端开关不等于授权发物。失败入口停止 physics。

完整 Host/Client 构建均为 0 warnings / 0 errors。最终跨模块六场共1323断言退出0；正常入口33项验收通过。断言数包含逐帧边界，不代表1323个独立场景。测试是隔离 TCP、Store 和 headless Godot，不是 GUI 鼠标、导出 EXE 或完整实机战斗验收。

第263批的九项 runtime startup cost、24怪池、通用任务、物品背包仍不在本批完成或发布范围。原版差异、合成测试与授权边界见 evidence/cross-results.md 和 evidence/normal-entry-report.md。必要失败索引保留，旧失败不替代最终通过依据。
