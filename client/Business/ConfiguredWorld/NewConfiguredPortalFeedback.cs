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
        "target_not_navigable" => "目标地图或到达坐标未通过当前导航检查（不代表原版资源不存在）",
        "source_not_navigable" => "入口地图或坐标未通过当前导航检查",
        "target_map_unknown" => "当前配置未识别目标地图，或来源目的地尚未恢复",
        "source_map_unknown" => "当前配置未识别入口地图",
        "source_instance_type_unsupported" => "当前重建尚不支持此入口的地图实例类型",
        "target_instance_type_unsupported" => "当前重建尚不支持目标地图的实例类型",
        "" => "当前不可用：服务端未提供原因",
        _ => "当前不可用：" + code
    };
    // NEW explanation only. The View retains its own disabled/request gates.
    // Availability diagnostics take priority over local scope or map position.
    public static string WorldMapActionHint(bool available, string code, bool scopeAllowed,
        bool currentMap, string? scopeReason)
    {
        if (!available) return Blocked(code) + "\n诊断码：" + code;
        if (!scopeAllowed) return "NEW：当前范围未开放此传送入口。" +
            (string.IsNullOrWhiteSpace(scopeReason) ? "" : "\n" + scopeReason);
        if (!currentMap) return "需先到达此图；此按钮不能跨图寻路或远程传送。";
        return "请求步行至本图传送NPC。地图切换仍需服务器验证；不是远程传送。";
    }
    private static string BlockedLabel(string code) => code switch
    {
        "target_not_navigable" => "目标地图/到达点导航未通过",
        "source_not_navigable" => "入口地图/坐标导航未通过",
        "target_map_unknown" => "目标地图未识别/目的地待恢复",
        "source_map_unknown" => "入口地图未识别",
        "source_instance_type_unsupported" => "入口地图实例类型未支持",
        "target_instance_type_unsupported" => "目标地图实例类型未支持",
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
