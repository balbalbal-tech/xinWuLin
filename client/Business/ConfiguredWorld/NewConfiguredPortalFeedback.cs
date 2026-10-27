namespace Jianxia2.Client.Business.ConfiguredWorld;

// NEW UI only. This never selects an original effect address or authorizes travel.
public sealed record NewConfiguredPortalFeedbackView(string Text, string Color, bool CanConfirm);
public sealed record NewConfiguredPortalFeedbackOption(string Key, bool Available, string BlockedReason);
public static class NewConfiguredPortalFeedback
{
    public const string OriginalEffectStatus = "UNBOUND_NOT_ABSENT";
    public const string PlaceholderCaption = "NEW 占位光环（非原版特效）";
    public static string Blocked(string code) => code switch
    {
        "target_not_navigable" => "目标尚未接入当前31图导航/资源集（不代表原版资源不存在）",
        "target_map_unknown" => "来源记录未恢复目标地图/到达点，无法确认目的地",
        "" => "当前不可用：服务端未提供原因",
        _ => "当前不可用：" + code
    };
    private static string BlockedLabel(string code) => code switch
    {
        "target_not_navigable" => "目标未接入当前31图",
        "target_map_unknown" => "目标地图/到达点待恢复",
        _ => "点击查看不可用原因"
    };
    // Only queued local intent can be canceled. In-flight walk/travel remains
    // owned by the server; callers must not clear commandRevision or travelSent.
    public static bool CanCancelIntent(bool selected, bool sent) => selected && !sent;

    // All options share one source NPC carrier. Selection resolves by exact key;
    // otherwise only aggregate availability is meaningful, not the first row.
    public static NewConfiguredPortalFeedbackView ReadGroup(bool current,
        IEnumerable<NewConfiguredPortalFeedbackOption> options, string? selected, bool sent)
    {
        if (!current) return Read(false, false, "", false, sent, false);
        var rows = options.ToArray();
        if (rows.Length == 0) return new("", "ffffff", false);
        var chosen = rows.FirstOrDefault(x => x.Key == selected);
        if (chosen is not null)
            return Read(true, chosen.Available, chosen.BlockedReason, true, sent, rows.Length > 1);
        if (sent) return Read(true, false, "", false, true, rows.Length > 1);
        bool available = rows.Any(x => x.Available);
        if (rows.Length > 1 && !available)
            return new("[不可通行] 所有目的地均不可用", "e1b36b", false);
        return Read(true, available, rows.Length == 1 ? rows[0].BlockedReason : "", false, false, rows.Length > 1);
    }

    // Derived snapshot, not an async callback owner. Retired epochs render no
    // state. A pending travel locks all carriers, without selecting another one.
    public static NewConfiguredPortalFeedbackView Read(bool current, bool available,
        string code, bool selected, bool sent, bool multiple)
    {
        if (!current) return new("", "ffffff", false);
        if (sent) return new(selected ? "[已请求] 等待服务器切图" : "[等待] 已有传送请求处理中", "ffffff", false);
        if (!available) return new("[不可通行] " + BlockedLabel(code), "e1b36b", false);
        if (selected) return new("[靠近中] Esc取消传送意图", "a8ffbb", false);
        return new(multiple ? "[可交互] 点击选择目的地" : "[可通行] 点击靠近后请求传送", "72dfff", true);
    }
}
