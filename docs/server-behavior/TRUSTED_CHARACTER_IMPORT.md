# 可信离线角色导入

原创建角色初值未证，因此不开放可由客户端提交等级/银两的建角捷径。先通过真实注册创建自己的本机测试账号，停服后由可信操作员导入。以下数值仅为NEW验收向量，不是原GS初值。

```json
{
  "Version": 1,
  "ProvenanceKind": "new-test-fixture",
  "ProvenanceDescription": "显式NPC学习验收向量，不是原新角色初值",
  "Characters": [{
    "Account": "your_registered_account",
    "Name": "学习验收角色",
    "AuthorizedBusinessNpcs": ["gs-script:100:1607:2970:li-feng-shou"],
    "Level": 20,
    "Map": 100,
    "X": 1607,
    "Y": 2970,
    "Skills": [],
    "Economy": {"Cash": 0, "ForgetTask1941": 0, "Skill3Recipes": []},
    "Travel": {"FightState": 1, "PartyId": null, "InteractionDomain": "owned-npc-only"}
  }]
}
```

```bash
dotnet server/bin/Release/net8.0/Jianxia2.Server.dll --business-runtime \
  --data-dir /your/new-business-save --import-characters /your/trusted-input.json
```

- 服务端分配唯一角色ID及自有代次1；账号必须已存在，用户名规范化身份不可由输入另建密码或票据
- 所列字段必须显式存在；没有证据时Economy/Travel或经济子字段使用null表示Unknown。空配方集合/现金0/无队伍不是缺失值的默认解释
- `AuthorizedBusinessNpcs`是NEW受限交互许可，不授予位置改写。没有许可或不在精确验收站点，NPC请求仍拒绝
- 整批先克隆并验证，账号/角色/名称/数量/总字节约束通过才一次替换同快照。失败不留下部分导入，不覆盖现有角色进度
- 当前最多100条/批、每账号4角色；线上已有组队不在本导入范围，非null PartyId拒绝
- ProvenanceKind只接受new-test-fixture或trusted-existing-state；后者仍要求操作员有可验证来源，标签本身不证明原等价
- 单一独占lease使运行中的服务器和导入工具不能同时写同一目录；从旧demo/其他业务档直接复制字段不是有效导入

账号登录/选角协议保持正常验证。此工具不接触外部账号、真实第三方凭据或源GS进程。
