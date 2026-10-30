# NEW 本地建角、选角与姓名显示

这组改动将原 Unity 建角/选角界面资源接入当前普通世界：同一本地角色目录可创建 NEW 职业 1/2 的具名角色，再选择角色进入泉州。姓名使用明确的 NEW Unicode/NFC、1–16 标量规则；不是恢复所有原职业或原账号系统。既有角色目录不迁移、不重标、不重置。管理凭据与角色根凭据分离；客户端不接收角色根 token。

服务器当前仍是本地 loopback、单活动角色所有权；目录中多个角色不等于多玩家共享世界。创建回执未知时必须核对原操作，不因关窗、刷新列表或网络失败再创建；选择结果未知不会被普通刷新清掉。姓名只取完整准入后的已选角色，用于原 HUD 和头顶标签，不是权限凭据。

## 已完成的不同层证据

- Store Named 91、Directory 93、Lobby wire 40（其中 5 项真实根 MemoryStream/过期、2 项纯形状，不是 40 项全 TCP）；原 UI adapter 实际 TCP 25 仍不代表 Main 完整 Join 准入。
- 实际原 Business/UI：创建英文名职业2 **31**；重连选择现有角色 **21**；中文名职业1 **31**，第一角色根前缀不变；最终姓名候选 **25**，原 Selector 实际静置 **31.005秒**后选择、完整 Join、原 HUD/头顶姓名和行走。
- 最终 readonly-flight 修补用原 Main 计时表和精确合成回复验证：已确认 Created 退休旧只读请求时主动移除其自己的计时；旧回复或任意 Ignored 不得结算新 Select。实际31秒静置未注入 Created 后迟 Outcome，不将两者混为同一 TCP 反例。
- 早期服务器候选使用私有增量工程和 84 个固定依赖 DLL，这些回执如实保留。随后 **同一完整源码树、原 Client/Host csproj 全 Rebuild**分别 **108.51秒/162.82秒，均0警告0错误**；两端 Shared DLL 完全相同。不是用私有临时 csproj 冒充完整构建。

最终同树已另以新 Client `fbd866bd` / Host `1bcfb4e7` 实际 Main **25项通过**：原 Selector 静置31秒后选择既有角色、显示原 HUD/头顶姓名并行走；该新组合独立于旧781a候选的同类证据。独立持久根审核确认另一角色和原目录前缀不变。

本发布包含两个原 BAT 的默认开关：仍只运行 `server.bat` / `client.bat`，它们在原参数后追加 `-CharacterDirectory`；未显式指定存档时使用新目录 `runtime/characters-ordinary-named-v1`。显式旧角色根不转换为目录，须使用新的目录路径。对应 Linux 原 Entry 等价参数26项通过（库存开启、NPC状态可选项关闭、出生泉州25）。**Windows BAT/PowerShell尚未实际运行**，Linux等价测试不冒称Windows验证；也没有GPU/像素表现验收。

## 合并约定

按 SOURCE_ORDER 顺序处理覆盖：Named16 显式升级旧 Creator 五个测试文件到 required NamePolicy/raw-name 语义；最新 draftfix 保留 IssuedName/IssuedCareer；最终 wire/Main/name 修补优先。历史组件回执不被重写或冒充最终语义。生产文件与 integration-character-lobby 的最终 87 项累计生产输入逐字节核对；本批新增/覆盖30个生产/资源路径，其余为已经发布的基线。GoTo 追踪靠近改动及地图扩展不在本组。
