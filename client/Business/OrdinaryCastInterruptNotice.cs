namespace Jianxia2.Client.Business;

internal static class OrdinaryCastInterruptNotice
{
    // These labels describe the validated host terminal reason. They do not
    // alter whether a cast is interrupted or claim original-game wording.
    internal static string ForReason(string reason) => reason switch
    {
        "movement" => "移动导致施放中断",
        "logout" => "连接退出时施放结束",
        "owner_dead" => "角色倒地，施放中断",
        "owner_changed" => "角色状态变化，施放中断",
        "map_changed" => "场景切换，施放中断",
        "target_despawned" => "目标离场，施放中断",
        "target_changed" => "目标已更换，施放中断",
        "target_out_of_range" => "目标离开技能距离，施放中断",
        "external_target_death" or "target_dead" => "目标已倒地，施放中断",
        "explicit_interrupt" => "施放已取消",
        "child_target_rejected" => "后续技能目标未获确认",
        "resolved" => "施放已结束",
        _ => "施放已中断"
    };
}
