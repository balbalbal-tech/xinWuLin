# GS 服务器权威审计：NPC 与任务阶段清单

基准：`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`。本阶段只读配置、脚本和已有 ELF，**没有运行 GS、Lua、原库或上传的可执行程序**；没有读取 worlddb 或用其导出/缓存补全 GS 语义。当前仓库的旧 Unity NPC/1201–1203 任务和 CSV 是被撤去服务器来源地位的历史参考夹具，不是 GS 服务端事实。

## 已完成

1. **真实来源链**：启动的脚本数据中心 → 已启用 `old_sys` 模块 → `event_server_start` → `autoexec.handle_event/main` → `Addsh` / `Addtj`。行脚与捕头都有直接 `CreateNpc` 和 `SetNpcScript` 证据，无需把 `npc_search.ini` 误当出生表
2. **行脚**：`挑担的` / `行脚商人` / GS地图100 / `(1462,2922)`；明确挂汴京的行脚脚本。模板资源链到 `076.mesh`。但收集任务的 `createCollectTalk` 有无条件提前返回，交付/领奖代码不可由此入口到达
3. **野叟、武器店**：野叟 `main` 首句提前返回；泉州武器店 `main` 只调用 `Sale(33)`。未把 dormant 教学代码接活，也未从同名推导服务器任务。两者静态出生/绑定仍等待 PAK 内容核验
4. **捕头条件闭环**：已证直接出生/绑定、接取槽1100、地图/时间触发器、目标脚本绑定、归属校验、死亡/不战而胜、交付奖励、日计数与持久化数据结构。它是可继续逆向的 GS 候选，不是已经运行通过的实现，细节和旧代码风险见 [QUEST_FLOW.md](QUEST_FLOW.md)
5. **地图真实读取**：`map_list.ini` → `worldset_%d.ini` → `\maps\%s.wor` → `v_%03d\%03d_Region_S.dat`；另有地图 `.ini` 和 `Npc_S.dat` 随机出生路径。ELF 固定 NPC 记录80字节、随机 NPC 记录72字节，均携带原脚本路径
6. **来源和静态验证**：38 个源文件的原始 Git blob 逐个核对，记录原 SHA-256、来源编码和行号；41 条 ELF 字节/调用见证；另保存247字节原始罗浮山出生样本的精确 blob。完整来源见 [evidence/source-provenance.json](evidence/source-provenance.json)

## 必须保留的缺项

- 松散 `maps` 树完整9705项、未截断，没有“泉州”命名路径；**这不等于 GS 没有泉州**。包清单明确列出 `maps_s.pak`，独立 PAK 审计已经命中泉州 `.wor`；具体区域/NPC记录继续由包解析阶段验证
- PAK 与松散文件哪个先读由原全局开关决定，不能只看 Git 松散文本就断言最终有效值。原始启动配置、包索引、解压和路径 hash 是下一层权威
- 旧脚本语义和本机 ELF 属于同一仓库交付的证据，但未证明所有功能被该次启动激活、所有传递依赖可加载、或外部 Goddess 数据库完成提交
- 不存在已验证的 GS→Unity 模型/地图/坐标/任务ID映射。`076.mesh/003.mesh/011.mesh` 不转换成任何 Unity model ID；原生显示表和同名不能补这个缺口
- 捕头旧代码没有原子领奖保证：奖励失败返回未被调用者检查。时间/等级注释亦与执行语句矛盾，不能以注释重建规则

## 建议下一步顺序

按用户指定的基础顺序推进：配置/包文件系统 → 网络连接/会话/池/消息分发 → 世界/地图管理与NPC/玩家心跳 → 脚本上下文/持久化 → 最小玩法模块。只有原符号、RTTI或日志支持的名字才标原名；反汇编“最近符号+偏移”不当函数名。

此审计不改任何运行代码、不改已冻结 CSV，不恢复或发布任务玩法。自写服务器以后应先读出确证的 GS 配置，再建立明确协议/显示适配边界。

## 复核

```sh
python -B docs/gs-server-authority/npc-quest/verify_audit.py
python -B docs/gs-server-authority/npc-quest/verify_audit.py \
  --elf ../analysis-inputs/SO2GameSvrD.static-derived.elf
```

第一条只检查随报告保存的证据与有界数据转写；第二条逐字节核对同 hash ELF。两者均不执行原 GS，不构成服务器游戏运行验收。
