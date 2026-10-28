# 便携 NEW proactive phase1 raw probe

离线守卫测试不需要游戏资源/服务器：

```console
python test_wire_guards.py
```

这5项只验证禁止Attack/Travel、真实Join payload不改但trace脱敏、缺metadata前置拒绝、13项oracle存在；不是实际Host测试。实际13项的原验证见 `docs/new-field-proactive/QA.md`。

## 真正 raw 测试前提

1. 一个匹配当前源码的**独立 fresh** map93 V4 + windup health10 + proactive enabled服务器；所有原资源、源registry、导航/角色数据齐备。
2. 由该实际程序集只读提取并独立校验的 protocol metadata：actualHost SHA/MVID、真实bundle/catalog/npc/registry/quest身份、map93完整55 roster/health/presentation、3地图 portal identities、原706精确身份、量化2段合法native前缀且其它29感知圈全段clearance>6、真实proactive/health bundle绑定。不要用手编示例冒充元数据。
3. 明确的 metadata SHA、Host SHA/MVID。仓库不包含原资源包、绝对云端路径、token或这份环境专属metadata，因此不声称clone即可执行。
4. 测试会真实移动该角色、让它死亡、复活并写fresh存档。别连接生产/重要角色。启动/资源监控/关闭服务器由外部测试runner负责；此脚本只连接已启动的本地端口，不启动Host。

```console
python phase1_probe.py --metadata verified-protocol.json --metadata-sha256 <sha256> --host-sha256 <actual-dll-sha256> --host-mvid <actual-mvid> --port 19261 --save-directory <fresh-server-directory> --evidence-out <new-output.json> --allow-fresh-live-test
```

入口拒绝缺失/错SHA，禁止63028和63004。真实 Join/完整ACK/HP协议守卫和13项 phase1 主体保留；默认40ms真实poll，不改游戏时钟。成功仅声明无先打获取+当前owner生命阶段，不声明expiry/闪避/转图/重开/WindowsGPU通过。输出保留nonce/HP等测试证据但Join token脱敏；不要公开真实存档/token。

`field_wire.py` 由已用协议类抽取，移除了未使用的先打/Travel/只读菜单辅助；保留的方法 AST 与已用实现相同。便携probe主体 AST相同，CLI/输入定位是新增适配，仅离线5项已跑，仍须在你的实际元数据与新fresh服务器上验证。
