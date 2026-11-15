# NEW 单次技能预输入

- 普通角色显式 Shift+1 / Shift+2，为当前确认目标预输入一次已有35/36技能；普通1/2与按钮不排队。
- 本地最多一个意图，3秒单调时限；新预输入替换旧意图。不能保证在期限内施放。
- 发前复核同连接、角色代、地图、位置和完整目标身份；仅以最新已接纳状态走原施放门，先清意图再调用原施放入口。
- 新手动施放、0、移动/停止、换目标、死亡、离场、断线、未确认操作、模态或文字焦点等均取消。未确认网络请求不会补发。
- HUD只展示本地等待/取消，不替代权威结果。不改Gas、32次总额度、冷却、学习、目标权限或服务器数据；不是原版排队机制。

## 验证边界

当前：入口、身份、移动取消、未知与UI回调围栏已作有限源码交叉审查。
联合客户端类型编译已通过（2026-11-15 UTC，65.401秒）：8份生产源与实际输入逐字匹配，1904项输入稳定；12条既有提示、0警告/错误，输出未执行。生产TTL辅助方法的6个边界值检查亦已编译并运行通过（0.733秒），173项输入稳定、无诊断；不是完整预输入执行验收。
原生Shift键传播、焦点切换、实际HUD布局和联机施放未验；未执行客户端/服务端、Host或Store。

## 最小检查复跑

在仓库根目录、已安装.NET 8 SDK的shell中，可把实际生产TTL辅助方法与检查程序单独编译运行，不加载游戏：

```sh
scratch=$(mktemp -d)
dotnet new console --framework net8.0 --output "$scratch" --no-restore
cp client/Business/OrdinarySkillPreinputWindow.cs "$scratch/OrdinarySkillPreinputWindow.cs"
cp tests/ordinary-skill-preinput/Checks.cs "$scratch/Program.cs"
dotnet run --project "$scratch"
```

该公开复跑命令未在本批执行；检查只涵盖TTL起点、临界前/临界、倒退及大数边界，不覆盖owner、网络、UI或游戏事务。
