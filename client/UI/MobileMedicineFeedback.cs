using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

// Presentation only. The networking receiver remains the sole completion owner.
internal sealed class MobileMedicineFeedback
{
    private object? _owner, _hero;
    private FeedbackKey? _previous;
    private bool _failureVisible;
    private readonly record struct FeedbackKey(MobileMedicineLoadState State, bool Pending, string Error,
        string RequestId, int Generation, string Session, long Revision, long Attempt, long MpUse, long HpUse);

    internal void Reset() { _owner = _hero = null; _previous = null; _failureVisible = false; }

    internal string? Observe(object owner, object hero, MobileMedicineSnapshot snapshot)
    {
        if (!ReferenceEquals(owner, _owner) || !ReferenceEquals(hero, _hero))
        { Reset(); _owner = owner; _hero = hero; }
        var value = snapshot.Value;
        var key = new FeedbackKey(snapshot.State, snapshot.UsePending, snapshot.Error,
            value?.RequestId ?? "", value?.Generation ?? 0, value?.MovementSession ?? "", value?.Revision ?? 0,
            value?.UseAttemptSequence ?? 0, value?.LastUseSequence ?? 0, value?.HpLastUseSequence ?? 0);
        if (_previous == key) return null;
        _previous = key;
        if (!snapshot.UsePending && snapshot.State == MobileMedicineLoadState.Error)
        { _failureVisible = true; return FailureText(snapshot.Error); }
        if (!_failureVisible) return null;
        if (snapshot.UsePending) return "使用请求已提交，仍在等待服务器确认；请勿重复操作。";
        if (snapshot.State == MobileMedicineLoadState.Loading) return "正在重新查询服务器药品状态。";
        _failureVisible = false;
        if (snapshot.State == MobileMedicineLoadState.Ready && value is { Enabled: true, Saved: true })
            return "药品状态已同步，以服务器库存与HP/MP结果为准。";
        return "药品状态尚未确认，请等待服务器同步。";
    }

    // Same finite UI admission as before: a populated failed snapshot may be
    // explicitly queried again; pending, missing items and unknown bindings cannot click.
    internal static bool CanPress(MobileMedicineShortcutSnapshot shortcut, MobileMedicineSnapshot medicine, bool hp)
    {
        bool busy = shortcut.UseIntentPending || medicine.UsePending || medicine.State == MobileMedicineLoadState.Loading;
        return shortcut.Slots.Count == 33 && shortcut.Slots[hp ? 31 : 30] == (hp ? 34501u : 34511u) &&
            shortcut.State == MobileMedicineShortcutLoadState.Ready && !busy &&
            (hp ? medicine.HpItem is { Storage: 1, Slot: 7, Count: > 0 } : medicine.Item is { Storage: 1, Slot: 6, Count: > 0 });
    }

    internal static string FailureText(string code)
    {
        string reason = code switch
        {
            "mobile_medicine_use_unavailable" => "服务器当前不允许使用无常散，请查询实际药品与MP状态。",
            "mobile_hp_medicine_use_unavailable" => "服务器当前不允许使用续命丹，请查询实际药品与HP状态。",
            "mobile_medicine_cast_pending" => "当前施法仍待服务器结算，请稍候再用药。",
            "mobile_medicine_alive_no_pending_required" => "当前生命或待结算施法状态不允许用药。",
            "mobile_medicine_exhausted" => "该药品已耗尽。",
            "mobile_medicine_unclaimed" => "尚未领取该药品。",
            "mobile_medicine_mana_domain_or_full" => "MP已满或超出此药允许的状态。",
            "mobile_hp_medicine_health_domain_or_full" => "HP已满或不在可恢复的生命范围内。",
            "metric_health_recovery_unsupported_attr9b" => "当前生命附加状态不支持续命丹恢复。",
            "mobile_medicine_mana_stale" or "mobile_medicine_health_stale" => "角色资源状态已变化，请重新查询。",
            "mobile_medicine_contact_stale" or "mobile_medicine_claim_stale" => "领药交谈状态已变化，请重新交谈。",
            "mobile_medicine_disabled" or "mobile_hp_medicine_disabled" => "服务器未开放此药品功能。",
            "medicine_response_waiting_for_completion" => "仍在等待服务器确认，请勿重复操作。",
            _ => "药品操作未完成，请查询服务器状态。"
        };
        return reason + "\n诊断码：" + (code.Length == 0 ? "未提供" : code);
    }
}
