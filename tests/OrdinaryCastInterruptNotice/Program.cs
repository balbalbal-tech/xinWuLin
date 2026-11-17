using Jianxia2.Client.Business;

var cases = new Dictionary<string, string>
{
    ["movement"] = "移动导致施放中断",
    ["logout"] = "连接退出时施放结束",
    ["owner_dead"] = "角色倒地，施放中断",
    ["owner_changed"] = "角色状态变化，施放中断",
    ["map_changed"] = "场景切换，施放中断",
    ["target_despawned"] = "目标离场，施放中断",
    ["target_changed"] = "目标已更换，施放中断",
    ["target_out_of_range"] = "目标离开技能距离，施放中断",
    ["external_target_death"] = "目标已倒地，施放中断",
    ["explicit_interrupt"] = "施放已取消",
    ["child_target_rejected"] = "后续技能目标未获确认",
    ["resolved"] = "施放已结束"
};

foreach (var (reason, expected) in cases)
    if (OrdinaryCastInterruptNotice.ForReason(reason) != expected)
        throw new InvalidOperationException($"reason mapping failed: {reason}");

if (OrdinaryCastInterruptNotice.ForReason("unrecognized") != "施放已中断")
    throw new InvalidOperationException("unknown terminal reasons use the generic fallback");

Console.WriteLine($"PASS terminal cast feedback ({cases.Count + 1} assertions)");
