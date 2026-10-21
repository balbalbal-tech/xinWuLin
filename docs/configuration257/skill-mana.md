# 技能耗蓝配置化候选（云端重建，未提交）

基线：正式 256 / 81a39eacd1a712be0c3163daddf09d4bfdab67ed。

此前云端候选与日志丢失，本目录从已验证正式基线重建，验收只使用本轮实际结果，详见 VERIFICATION.json。

## 范围与唯一成本输入

Host 的18路耗蓝选择改为生成的私有构造 ConfiguredSkillManaDebit 能力。实际扣费仍调用原 PrepareMetricManaExact，保留事务顺序、owner/connection/revision/queue/world/存活与一次 Apply 限制。旧具名 API 与已发布存档 codec 不变。

唯一成本输入仍为现有 Host 完整技能定义。ExportSkillManaDefinitions 从实际付费根与 action-demo 定义导出 config/ordinary-skill-mana.generated.json，Python 再确定性生成 sealed 能力表。两份生成产物都不手改，exporter 不再维护另一张技能成本常量表。

在完整仓库运行 python3 tools/update_skill_mana.py --dotnet /path/to/dotnet 可重新生成，添加 --check 可验证当前 Host 定义、JSON、C# 三者一致；发现过期立即报错。工具显式串行 build 后执行 DLL，避免本环境隐式 dotnet run 并行构建失败。要求 Python 3 和 .NET 8 SDK。

## 权限与漂移检查

JSON 不是运行期授权入口，不能构造任意扣费 capability。生成 token 仅可按已注册 source/display/level、完整定义成本及 profile 取回，未知身份、错成本、错 profile 和伪造实例拒绝。根战斗及 action-demo 启动均校验定义与生成表；施法仍保留完整 shape 校验与事务先准备、整体持久提交、最后 Apply 的顺序。

## 边界

这只消除了耗蓝18分支及该能力层双成本手维护，不是整技能已配置化。原 Lua、完整技能定义、持久 marker 与客户端表现仍有逐技能实现；未知技能不会因 JSON 一行获得学习/执行权限。既有 demo 的 MP1 域限制未放宽。测试覆盖真实 registry/metric lifecycle 及原 Lua 来源一致性，不等于登录世界、客户端特效或完整持久事务实机验收。

仅云端操作，不访问 Windows，不提交或推送；备份不含用户存档或凭据。
