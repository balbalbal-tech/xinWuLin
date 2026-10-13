# NEW WorldSync v1：库存与怪物低频同步

借鉴原客户端初始化全量、后续按变化维护的分层思路；这是NEW适配，不是原Unity/native GS wire复刻。既有500ms世界请求、独立技能协议、战斗规则、库存账本与存档事务均保留。

## 范围与边界

仅显式协商后的StateRequest，Items/Monsters分别使用snapshot或unchanged。unchanged的空数组引用同所有者已应用的缓存，不代表删除。库存hash含完整动态Can*/UnavailableCode/绝对药冷却期限及库存摘要；怪物hash含完整行、generation/revision、epoch、规则/来源/部署与地图。每次仍发送实时资源、ServerTimeMs、事件、回执等标量；事件尾不是恢复日志。

Command/Open/业务拒绝/replay保持完整；未保存状态不发布cursor。复用现有身份、选角、movement/map scope与ticket写栅栏。地图切换清world缓存，保留独立技能。客户端先匹配pending/owner/view，再只读重建完整候选、执行原full/物品/装备/怪物校验，最后同时提交两域。坏cache关闭依赖交互并请求一次full；第二次坏full、拒绝或超时明确断线。恢复保留旧generation/revision水位，不放宽装备同revision冲突。

## 实际WireJson容量

真实已保存51物品、80怪物样本：完整47,986B，idle双unchanged为2,634B；额外metadata259B。独立保守数值压力样本完整最大55,461B。均通过实际FrameCodec往返。51为当前Host可达上界，69仅synthetic容器防御测试。

约94.5%的减少只针对该idle样本这一类消息的JSON payload；不代表全部网络流量、连续战斗或CPU收益。每轮仍构造完整View并做hash/编码；Command等仍full。每次实际full必须先满足payload≤65,531B、metadata≤512B，再允许省数组，不能靠unchanged隐藏超长full。

## 部署与测试

两端配套升级。旧client无WorldSync字段继续full；新client接已支持独立SkillSync但尚无WorldSync的server，必须显式启动参数（Godot的`--`之后）：`--combat-test-legacy-world-sync`。这不兼容更早的独立技能协议；无自动能力探测或legacy重试风暴。

纯合约/真实服务测试覆盖严格JSON、两域原子重建、身份/生命周期、保存失败与重放、ticket撤销、药品自然到期同revision更新、怪死/复活generation及上述wire预算。真实TCP/Godot探针覆盖snapshot/idle unchanged、坏cache一次full、装备、1245技能及快捷栏、目标选择保持、城野往返。headless与程序化UI信号不等同物理鼠标、可见画面或音频验收；用户本地视觉验收另行进行。
