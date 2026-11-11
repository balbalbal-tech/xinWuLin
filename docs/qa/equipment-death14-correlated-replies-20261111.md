# 默认 schema14 装备请求与死亡帧交错：关联拒绝修复

## 本批生产变更

仅修改两个现有生产文件：

- `client/Business/New_ConfiguredWorldMain.TrainingEquipment.cs`
- `server-business/Online/New_ConfiguredWorldHost.cs`

基于提交 `1a1a5d288a5a1f890e02173223e33e868efef794`。本批不包含任何 Client4 候选、schema22 客户端状态替换、协议结构变化或存档结构变化。

客户端发送装备/成长请求时，死亡帧可能已经在网络中传输。Host 处理请求时若玩家已死，旧外层死亡门会先返回通用世界拒绝，业务处理器收不到请求，也就无法返回带原 RequestId 的拒绝。装备 reducer 因此可能在截止时间后进入错误的 OutcomeUnknown；成长确认也可能进入 fault。这不是默认14的“复活锁”问题。

Host 现在让已协商且对应业务会话存在的默认14装备/成长请求进入原业务处理器，以原业务关联方式拒绝。既有显式 schema22 分支保持不变。成长接触前置增加死亡状态限制，避免为了返回关联拒绝而触及接触 save.Commit。

客户端将装备动作上下文与回复关联上下文分开。死亡仍使动作上下文为空，停止新动作、关闭视觉入口；回复关联上下文保留原有 transport、receive lease、角色、连接代次、地图、epoch、world admission 与会话门，只允许已经发出的请求按原 reducer 规则结算。

## 不变的安全边界

- 默认14身份、旧请求/回复 wire 字节不变；没有自动启用 schema22。
- 不放宽 owner、epoch、roster、flight、shape、序列或写入门。
- 不允许死亡玩家领取、装备、卸下、成长确认或新的接触提交。
- 真正超时、TransportFailed 或结果未知仍保持锁定，不因晚到回复自动解锁。
- 新 life、地图或 epoch 下的旧回复不能成为当前可见清单或 VerifiedSnapshot。
- schema22 仍需显式协商；既有死亡拒绝与手动接触规则保留。

## 已完成的真实测试

### 默认14组件与精确路由摘录驱动

基线、候选分别编译并运行18源驱动，四阶段进程退出码均为0。基线通过149条本批断言和397条真实 wire 断言；候选通过157条本批断言和397条真实 wire 断言。两者都在主断言之后通过额外 schema22 路由检查。

实际加载的 Shared 包核验271源、11资源；两份新驱动各核验18个 PDB 文档及嵌入源字节，运行时固定8.0.34且禁用 roll-forward。使用修正后的 Golden14 decoder-only 负例，不以 encoder 拒绝代替 decoder 验证。

覆盖包括：死亡后先 Refresh/Tick(null)关闭视觉，再收关联拒绝；Prepare/Confirm及成长Open/Confirm；超时/TransportFailed后锁定保持；新 life/map/epoch拒绝旧可见快照；旧视觉回调不能在死亡后再发请求；及时但关闭状态的提交结算后须重新读取权威状态。

驱动使用真实 reducer、codec及精确 Main/Host 路由摘录，但 handler、save、transport、UI和world含明确 doubles。它不证明完整 Main 编译、真实 Store 零写、Host运行或游戏闭环。两次驱动编译各有8条CS0649字段默认值警告，原日志保留。

### 新 Aggregate 与完整 Host 源编译

本批新编译 All31ManualLevelAggregate，包含已发布的 receipt2 源，共39个源/支持文档、2个公共嵌入资源。随后新编译本批 Host，完整890个源/支持文档、61个公共嵌入资源，实际消费本批新Aggregate reference。

两次 csc 退出码均为0，普通warning为0，compiler error为0；另各有1条CS9236信息诊断，共2条，不能称为“零诊断”。该信息出现在既有CombatTransactions.cs和OnlineSnapshotCapacity.cs的lambda绑定分析。

新输出独立检查通过：全部929个 PDB 源文档及源哈希、资源字节、PE/PDB链接、程序集及引用身份、新ref消费连续性。此编译配置没有嵌入源blob，文档身份由PDB校验和与冻结源字节对应证明。

| 产物 | SHA256 |
| --- | --- |
| Aggregate implementation | `3c6b15a746abfb6a92d5a7e13438e9121257ffc9372a34e907d5d414f5851476` |
| Aggregate reference | `b7d8cf5dead36a1f3d383503214e2a02d653c7f53dda9f2b156c44526358045f` |
| Aggregate PDB | `8d88984e3bb8aa5440e9bf4dd62b6cb2e972c856cd7bb1b54dee85dc45207972` |
| Host implementation | `496598a15d8f8cf55fa652909b03b866421687dd28dfbaa1ba623439204ceee6` |
| Host PDB | `ec122330a44ade0116e022ca64ca3e63d634375a28e567f47126f79b7cd79316` |

Host reference字节仍为`260f9ff5d88c49b1e086bb1fc912fab969a06a1ded88d799289d74e66a8e1423`，公共表面与此前相同，但为本次新路径/新inode产出，未复用旧Host产物冒充本批编译。Host EXE-reference的entry=0、resources=0及ReferenceAssembly标记仍经过核验。

本次编译窗口35.84秒，最终计费23,764,992字节，退出码0且最终收据完整、稳定。全部3019个保护文件、12个输出pin及SDK4704文件复核一致。旧失败结果未被改写。

## 仍未证明或补齐

- 完整客户端 Main/Godot 尚未编译通过；本批 Main 只获真实组件与精确摘录驱动证明。
- Host、Store、网络服务和游戏均未启动；没有真实玩家交互、持久化或部署成功结论。
- 45项Content输入仍缺失。
- 本批没有重跑此前失败的完整客户端窗口，也不将旧aa330567 Host编译证明用于新b059dae2源码。

## 源码与证据身份

- Main旧文件blob：`19043cbe398f666e800d826793ab138c7930af80`。
- Host旧文件blob：`4971c19b60f5b2850b6f3c1b2b218b36cceda060`。
- Main候选SHA256：`d49d89c9a703882f30fad04571121dc773eb7474fee153454e33704cd81e25de`。
- Host候选SHA256：`b059dae20781b393b5dd771933ba4337bfd7e60d4500a2e715d3fbbbdf879ac0`。
- 四阶段驱动最终收据SHA256：`92daf6d41cf78d52b9a87a58bbefe0bdf22c8778b9fcee2df3db5dc94ac9dc3a`。
- 两阶段新Host编译最终收据SHA256：`48a038f23884b51da8e385f47ce38ce66535e1a6d8e101e549d6a7d0dcb68f8c`。
