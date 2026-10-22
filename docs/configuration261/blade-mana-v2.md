# 七刀根原GS耗蓝的独立 v2 域

基线现绑定正式260 commit 43c6100bb1a42cf5fc7e968de64983fbbed49bdd、tree cf12c6ee5152dc88f8cf54647a7ab5cdc4d111de（原已验证47文件候选来源不变）。原GS权威独立固定为balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c。没有读取worlddb替代服务器公式，没有启动原GS程序。

## 真正闭合的范围

仅现有2359、2360、24、27、25、28、31的L1 MP成本。原GS Lua与helper原始字节经Git blob/SHA256/长度验证，再使用既有受限2MiB/100000指令解释器查询SKILL_LEVEL_COST_ATTRIB。只允许明确的bounded-mp-l1-v1机制、精确7项身份、一个正整数cost_mana_point。未知/重复/缺项/其他机制不开放。

唯一可编辑来源清单是config/blade-mana-v2-sources.json，里面没有成本数值。tests/ExportBladeManaV2不引用Host，先直接读原来源，输出generated JSON，再同一次生成shared成本表和私有sealed token表，最后完整构建Host并运行实际Host定义一致性测试。因此没有先要求新成本等于旧Host常量的循环。两个生成表不是两个手工事实源。新的同机制成本调整不需要增加逐技能代码分支，但新增未知技能身份仍明确拒绝，绝不是任意JSON业务授权。

原GS可证成本与NEW兼容层分开：Catalog45、world51/52/53、cost-v2身份/摘要/成本准入属于NEW；装备要求、时机、伤害、追击、特效、health、协议字段和MP最大110未扩展。两棍枪116/722的MP3与no-damage demo MP1仍走原域；其他已有mana能力仍走原18项legacy表，不称全技能/全原GS机制完成配置化。

## 版本与存档

- 所有既有Catalog9..44的完整定义、顺序、成本、摘要不改；现行44的world48/49/50继续识别并可施放v1。
- 新建七刀根成本域用Catalog45；single/field/endurance分别world51/52/53。旧存档打开不自动升级。
- 新定义ID带cost-v2后缀，摘要包含原兼容定义摘要和来源投影摘要；新世界摘要同样绑定来源。Host定义、shared准入、sealed debit和客户端成本校验共同使用生成成本。
- 旧收据按旧ID/定义解码；新收据不能重贴到旧v1世界。prepare→完整durable replace→live apply的事务顺序不改，失败/重复不得再次扣蓝。
- 后续调整v2成本不是热更新或自动存档迁移：已经写入的旧v2来源摘要不得静默按新成本解释。需要显式保留旧域或实现另行审查的迁移/新世界。本批没有实现迁移器。
- 历史原Lua快照继续不可变。接入新GS版本应新增来源快照并更新v2清单的路径和pin，不直接覆盖仍供v1校验的旧Lua文件。

## 认证与客户端

复用现有PlayerRootCatalogVersion握手字段，不新增Protocol结构。旧44世界允许44/45客户端；新45世界仅允许声明45。Authenticate/Register与Resume在修改账号/存档、下发新域状态之前返回现有受控升级错误。当前新客户端可消费44/v1或45/v2，不能交叉配对。没有把旧客户端盲收新45后抛InvalidDataException称为兼容。

## 可复验命令

设置官方dotnet8路径、LD_LIBRARY_PATH到已核原生Lua桥目录，HOME/DOTNET_CLI_HOME/XDG_DATA_HOME/XDG_CACHE_HOME均指向本路可写隔离目录。

- python3 tools/update_blade_mana_v2.py --dotnet /absolute/dotnet
- 同命令加--check仅核对生成物，仍构建/验证实际Host；不覆写源或生成物。
- dotnet build tests/BladeManaV2/BladeManaV2.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false
- tests/BladeManaV2Transaction接受“只读的既有测试生成存档”和source-root，运行真实BusinessStore持久化/失败注入/冷读与实际Registry prepare/apply，不是TCP战斗场景模拟。
- tests/BladeManaV2Handshake接受source-root、已核原maps_s.pak、只读测试存档，真实loopback TCP测试Auth/Register/Resume配对、受控拒绝、未发状态及未写保存。
- python3 tools/test_blade_mana_v2_pipeline.py --root /complete/source --workspace /fresh/isolated/path --dotnet /absolute/dotnet --fixture /readonly/generated-test-save

传播测试只在隔离副本生成明确标记的synthetic源快照，绝不宣称它是原GS真实新commit。把24成本2改9，经同一正式updater、完整Host和真实事务验证v2扣9、v1仍2；同时逐字比较旧catalog黄金。生产来源与成本完全未改。

测试存档可能含随机测试账号凭据，禁止打包、上传或复制到正式项目；只允许隔离临时副本，原文件只读。交付只含源/配置/文档与无凭据的结果摘要。此批未Git提交或推送。

## 认证预检的无副作用边界

PreflightTumoAuthentication(AuthResult) 仅校验并返回不可变 TumoAuthenticationDecision，包括无相观察者在内的15个accepted字段均不写入。CommitTumoAuthentication(decision) 只在全feature预检通过后一次提交。主 MobileBootstrapClient.cs 的全feature编排由本批整合补丁提供，不能只应用本路hook而保留旧调用。本路不更改主文件，也不把认证清理放进跨图RetireScope。

新增BladeManaV2ClientAuthentication小测试直接编译真实Networking源：从空/既有accepted状态分别预检44/45，随后真实FemaleEquipment认证失败而不commit，全部accepted字段保持原值；错误目录、末尾camp版本和无相能力拒绝也无写入；显式commit后逐项检查15字段，并拒绝44/v2和45/v1目录混配。独立测试副本主调用仅接hook用于编译，不冒充整合后的全feature原子性验证。最终全feature流程、清理、完整Godot编译以root整合验收为准，旧完整Client编译记录不等于这次最终组合已通过。

## 真TCP见证失败与修复（不能用早期事务测试替代）

整合真TCP已实际复现：187请求提交MP20→18、damage48和HP1440→1392后，见证发布抛blade_root_witness_domain，最后下行195，缺176/197。早期162结构/136事务测试没有覆盖见证发布，所以不能证明战斗全链完成；失败证据保留。跨路独立验证失败存档冷启cancel及不重复扣蓝/伤害。

修正只让generated Entries中的七个完整v2 ID精确映射回对应legacy ID：ContainsDefinitionId、HasFollowup、CooldownFor使用封闭映射，RequirementFor仍返回新生成成本，绝不通用删除-cost-v2后缀。旧Rows、旧ID、旧摘要、旧二段和伤害时机不变。独立BladeManaV2Witness直接编译当前生产shared源，443项覆盖七技能v1/v2完整single/field/endurance/camp见证，尤其无常/达摩二段、首段致死强制skip及非法ordinal/伪造ID；这不是只检查Contains。

见证报文本身没有来源摘要或成本，不能假装shape校验可验证不存在的字段。成本、来源ID与ConfigurationDigest的权威拒绝仍由实际StageAccept的RequireDefinition在提交前执行；BladeManaV2Transaction新增这三类伪造的负测及proposal/liveMP不变断言。所有旧catalog配对限制仍保留。最终完整Host/Client和187→176/197网络回归必须由整合使用本修正重新构建，独立shared通过不代表最终真TCP已通过。
